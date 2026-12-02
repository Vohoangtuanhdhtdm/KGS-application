# -----------------------------------------------------------------------------
# Script chạy trên máy: Terraform đẩy bản trong kho mã lên S3 để máy đầu tiên khởi động được;
# mỗi lần triển khai, GitHub Actions đẩy lại bản mới nhất.
# -----------------------------------------------------------------------------
locals {
  deploy_files = {
    "start.sh"           = "${path.module}/../../start.sh"
    "fetch-models.sh"    = "${path.module}/../../fetch-models.sh"
    "docker-compose.yml" = "${path.module}/../../docker-compose.prod.yml"
  }
}

resource "aws_s3_object" "deploy" {
  for_each = local.deploy_files
  bucket   = data.aws_s3_bucket.artifacts.id
  key      = "deploy/${each.key}"
  source   = each.value
  etag     = filemd5(each.value)
}

# -----------------------------------------------------------------------------
# Quyền của máy EC2 — chỉ đọc đúng thứ nó cần
# -----------------------------------------------------------------------------
data "aws_iam_policy_document" "ec2_trust" {
  statement {
    actions = ["sts:AssumeRole"]
    principals {
      type        = "Service"
      identifiers = ["ec2.amazonaws.com"]
    }
  }
}

resource "aws_iam_role" "app" {
  name               = "kgs-app-instance"
  assume_role_policy = data.aws_iam_policy_document.ec2_trust.json
}

data "aws_iam_policy_document" "app" {
  statement {
    sid       = "EcrLogin"
    actions   = ["ecr:GetAuthorizationToken"]
    resources = ["*"]
  }
  statement {
    sid       = "EcrPull"
    actions   = ["ecr:BatchGetImage", "ecr:GetDownloadUrlForLayer", "ecr:BatchCheckLayerAvailability"]
    resources = ["arn:aws:ecr:${var.region}:${local.account_id}:repository/kgs-*"]
  }
  statement {
    sid     = "Config"
    actions = ["ssm:GetParametersByPath", "ssm:GetParameter"]
    resources = [
      "arn:aws:ssm:${var.region}:${local.account_id}:parameter/kgs/prod",
      "arn:aws:ssm:${var.region}:${local.account_id}:parameter/kgs/prod/*",
      "arn:aws:ssm:${var.region}:${local.account_id}:parameter/kgs/deploy/image_tag",
    ]
  }
  statement {
    sid       = "Artifacts"
    actions   = ["s3:GetObject"]
    resources = ["${data.aws_s3_bucket.artifacts.arn}/models/*", "${data.aws_s3_bucket.artifacts.arn}/deploy/*"]
  }
  statement {
    sid       = "ArtifactsList"
    actions   = ["s3:ListBucket"]
    resources = [data.aws_s3_bucket.artifacts.arn]
  }
  statement {
    sid       = "Logs"
    actions   = ["logs:CreateLogStream", "logs:PutLogEvents"]
    resources = ["${aws_cloudwatch_log_group.app.arn}:*"]
  }
}

resource "aws_iam_role_policy" "app" {
  name   = "app"
  role   = aws_iam_role.app.id
  policy = data.aws_iam_policy_document.app.json
}

resource "aws_iam_instance_profile" "app" {
  name = "kgs-app-instance"
  role = aws_iam_role.app.name
}

# -----------------------------------------------------------------------------
# Launch template + Auto Scaling group
# -----------------------------------------------------------------------------
resource "aws_key_pair" "admin" {
  key_name   = "kgs-admin"
  public_key = var.ssh_public_key
}

data "aws_ssm_parameter" "al2023" {
  name = "/aws/service/ami-amazon-linux-latest/al2023-ami-kernel-default-x86_64"
}

resource "aws_launch_template" "app" {
  name                   = "kgs-app"
  image_id               = data.aws_ssm_parameter.al2023.insecure_value
  instance_type          = var.instance_type
  key_name               = aws_key_pair.admin.key_name
  vpc_security_group_ids = [aws_security_group.app.id]
  update_default_version = true

  # Không theo AMI mới nhất ở mỗi lần plan: AWS ra AMI mới là mọi lần apply (kể cả chỉ để bật
  # Multi-AZ) đều đổi launch template và tự thay cả hai máy, có thể đụng lượt triển khai của CI.
  # Muốn cập nhật AMI: terraform apply -replace=aws_launch_template.app
  lifecycle {
    ignore_changes = [image_id]
  }

  iam_instance_profile { arn = aws_iam_instance_profile.app.arn }

  # Standard: không trả thêm phí khi dùng quá CPU tích luỹ (Unlimited thì có).
  credit_specification { cpu_credits = "standard" }

  # IMDSv2 bắt buộc; hop limit 1 vì chỉ máy chủ (không phải container) gọi AWS API.
  metadata_options {
    http_tokens                 = "required"
    http_put_response_hop_limit = 1
    http_endpoint               = "enabled"
  }

  block_device_mappings {
    device_name = "/dev/xvda"
    ebs {
      volume_size           = 16
      volume_type           = "gp3"
      encrypted             = true
      delete_on_termination = true
    }
  }

  user_data = base64encode(templatefile("${path.module}/user-data.sh.tftpl", {
    region           = var.region
    ecr_registry     = local.ecr_registry
    artifacts_bucket = data.aws_s3_bucket.artifacts.id
    log_group        = aws_cloudwatch_log_group.app.name
  }))

  tag_specifications {
    resource_type = "instance"
    tags          = { Name = "kgs-app", Project = "kgs" }
  }
}

resource "aws_autoscaling_group" "app" {
  name                      = "kgs-app"
  min_size                  = var.asg_min
  max_size                  = var.asg_max
  desired_capacity          = var.asg_min
  vpc_zone_identifier       = aws_subnet.public[*].id
  target_group_arns         = [aws_lb_target_group.web.arn, aws_lb_target_group.api.arn]
  health_check_type         = "ELB" # máy còn chạy nhưng ứng dụng chết cũng bị thay
  health_check_grace_period = 420   # cài Docker + kéo ảnh + tải mô hình + migrate

  launch_template {
    id      = aws_launch_template.app.id
    version = aws_launch_template.app.latest_version
  }

  # Đổi launch template (qua Terraform) cũng thay lần lượt từng máy như CI.
  instance_refresh {
    strategy = "Rolling"
    preferences {
      min_healthy_percentage = 50
      instance_warmup        = 420
    }
  }

  # Chờ máy khoẻ sau ALB trước khi coi apply là xong. Lần đầu máy phải cài Docker, tạo swap,
  # kéo 3 ảnh, tải mô hình và migrate cơ sở dữ liệu trống — 10 phút mặc định là không đủ.
  wait_for_elb_capacity     = var.asg_min
  wait_for_capacity_timeout = "25m"

  lifecycle {
    ignore_changes = [desired_capacity] # chính sách co giãn tự đổi số này
  }

  # Máy chỉ được dựng khi mọi thứ start.sh cần đã có: script trên S3, chuỗi kết nối (tức RDS
  # đã xong — mất 5–15 phút) và tuyến ra Internet (thiếu thì dnf/ECR đều hỏng).
  depends_on = [
    aws_s3_object.deploy,
    aws_ssm_parameter.connection_string,
    aws_route_table_association.public,
  ]
}

# Co giãn theo CPU trung bình của nhóm.
resource "aws_autoscaling_policy" "cpu" {
  name                   = "kgs-cpu-60"
  autoscaling_group_name = aws_autoscaling_group.app.name
  policy_type            = "TargetTrackingScaling"
  target_tracking_configuration {
    predefined_metric_specification {
      predefined_metric_type = "ASGAverageCPUUtilization"
    }
    target_value = 60
  }
}
