# -----------------------------------------------------------------------------
# CloudTrail — ghi lại mọi lời gọi API quản trị (ai làm gì, lúc nào)
# -----------------------------------------------------------------------------
# Bản sao sự kiện quản trị đầu tiên của trail là miễn phí; chỉ tốn vài cent lưu trữ S3.
resource "aws_s3_bucket" "trail" {
  bucket = "kgs-cloudtrail-${local.account_id}"
}

resource "aws_s3_bucket_lifecycle_configuration" "trail" {
  bucket = aws_s3_bucket.trail.id
  rule {
    id     = "xoa-sau-90-ngay"
    status = "Enabled"
    filter {}
    expiration { days = 90 }
  }
}

data "aws_iam_policy_document" "trail_bucket" {
  statement {
    sid       = "AclCheck"
    actions   = ["s3:GetBucketAcl"]
    resources = [aws_s3_bucket.trail.arn]
    principals {
      type        = "Service"
      identifiers = ["cloudtrail.amazonaws.com"]
    }
  }
  statement {
    sid       = "Write"
    actions   = ["s3:PutObject"]
    resources = ["${aws_s3_bucket.trail.arn}/AWSLogs/${local.account_id}/*"]
    principals {
      type        = "Service"
      identifiers = ["cloudtrail.amazonaws.com"]
    }
    condition {
      test     = "StringEquals"
      variable = "s3:x-amz-acl"
      values   = ["bucket-owner-full-control"]
    }
  }
}

resource "aws_s3_bucket_policy" "trail" {
  bucket = aws_s3_bucket.trail.id
  policy = data.aws_iam_policy_document.trail_bucket.json
}

resource "aws_cloudtrail" "main" {
  name                          = "kgs-trail"
  s3_bucket_name                = aws_s3_bucket.trail.id
  is_multi_region_trail         = true # IAM, Route 53 ghi sự kiện ở us-east-1
  include_global_service_events = true
  enable_log_file_validation    = true
  depends_on                    = [aws_s3_bucket_policy.trail]
}

# -----------------------------------------------------------------------------
# Budgets — cảnh báo chi phí qua email
# -----------------------------------------------------------------------------
# Gói Free tự đóng tài khoản khi hết credit, nên cảnh báo này là bắt buộc.
# include_credit = false: mặc định ngân sách tính SAU khi trừ credit, tức luôn gần $0 và không
# bao giờ báo — phải tính chi phí gốc mới thấy credit đang cạn nhanh tới đâu.
resource "aws_budgets_budget" "monthly" {
  name         = "kgs-monthly"
  budget_type  = "COST"
  limit_amount = tostring(var.budget_usd)
  limit_unit   = "USD"
  time_unit    = "MONTHLY"

  cost_types {
    include_credit = false
    include_refund = false
  }

  dynamic "notification" {
    for_each = [50, 80, 100]
    content {
      comparison_operator        = "GREATER_THAN"
      threshold                  = notification.value
      threshold_type             = "PERCENTAGE"
      notification_type          = "ACTUAL"
      subscriber_email_addresses = [var.budget_email]
    }
  }

  notification {
    comparison_operator        = "GREATER_THAN"
    threshold                  = 100
    threshold_type             = "PERCENTAGE"
    notification_type          = "FORECASTED"
    subscriber_email_addresses = [var.budget_email]
  }
}
