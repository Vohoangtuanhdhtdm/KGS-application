# -----------------------------------------------------------------------------
# Bucket state cho phần app/
# -----------------------------------------------------------------------------
resource "aws_s3_bucket" "tfstate" {
  bucket = "kgs-tfstate-${local.account_id}"
}

resource "aws_s3_bucket_versioning" "tfstate" {
  bucket = aws_s3_bucket.tfstate.id
  # State là bản đồ duy nhất từ mã tới tài nguyên thật; giữ lịch sử để lỡ ghi hỏng còn lùi được.
  versioning_configuration { status = "Enabled" }
}

# -----------------------------------------------------------------------------
# Bucket hiện vật: mô hình ML (models/) và script chạy trên máy (deploy/)
# -----------------------------------------------------------------------------
resource "aws_s3_bucket" "artifacts" {
  bucket = "kgs-artifacts-${local.account_id}"
}

# Mã hoá mặc định + chặn mọi đường công khai cho tất cả bucket của dự án.
locals {
  private_buckets = {
    tfstate   = aws_s3_bucket.tfstate.id
    artifacts = aws_s3_bucket.artifacts.id
    trail     = aws_s3_bucket.trail.id
  }
}

resource "aws_s3_bucket_server_side_encryption_configuration" "private" {
  for_each = local.private_buckets
  bucket   = each.value
  rule {
    apply_server_side_encryption_by_default { sse_algorithm = "AES256" }
  }
}

resource "aws_s3_bucket_public_access_block" "private" {
  for_each                = local.private_buckets
  bucket                  = each.value
  block_public_acls       = true
  block_public_policy     = true
  ignore_public_acls      = true
  restrict_public_buckets = true
}

# -----------------------------------------------------------------------------
# ECR — một kho cho mỗi ảnh
# -----------------------------------------------------------------------------
resource "aws_ecr_repository" "app" {
  for_each             = toset(["kgs-web", "kgs-api", "kgs-ml"])
  name                 = each.key
  image_tag_mutability = "IMMUTABLE" # một SHA chỉ trỏ tới đúng một bản dựng
  image_scanning_configuration { scan_on_push = true }
}

resource "aws_ecr_lifecycle_policy" "app" {
  for_each   = aws_ecr_repository.app
  repository = each.value.name
  # Mỗi lần đẩy mã thêm một ảnh theo SHA; không dọn thì phí lưu trữ tăng mãi. Giữ 15 bản gần
  # nhất là đủ để quay lui.
  policy = jsonencode({
    rules = [{
      rulePriority = 1
      description  = "Giữ 15 ảnh gần nhất"
      selection    = { tagStatus = "any", countType = "imageCountMoreThan", countNumber = 15 }
      action       = { type = "expire" }
    }]
  })
}

# -----------------------------------------------------------------------------
# Tag ảnh đang chạy — CI ghi, máy EC2 đọc lúc khởi động (deploy/start.sh)
# -----------------------------------------------------------------------------
resource "aws_ssm_parameter" "image_tag" {
  name  = "/kgs/deploy/image_tag"
  type  = "String"
  value = "chua-co-ban-dung" # CI ghi đè bằng SHA ở lần triển khai đầu tiên
  lifecycle { ignore_changes = [value] }
}
