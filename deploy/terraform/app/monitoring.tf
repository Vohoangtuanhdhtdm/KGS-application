# -----------------------------------------------------------------------------
# CloudWatch Logs — container đẩy log thẳng lên đây (driver awslogs)
# -----------------------------------------------------------------------------
resource "aws_cloudwatch_log_group" "app" {
  name              = "/kgs/app"
  retention_in_days = 7
}

# -----------------------------------------------------------------------------
# SNS + CloudWatch alarms
# -----------------------------------------------------------------------------
resource "aws_sns_topic" "alerts" {
  name = "kgs-alerts"
}

resource "aws_sns_topic_subscription" "email" {
  topic_arn = aws_sns_topic.alerts.arn
  protocol  = "email"
  endpoint  = var.alert_email # AWS gửi thư xác nhận; phải bấm link mới nhận được cảnh báo
}

locals {
  target_groups = {
    web = aws_lb_target_group.web.arn_suffix
    api = aws_lb_target_group.api.arn_suffix
  }
}

# Không còn máy khoẻ nào sau ALB quá 3 phút → người dùng thật sự không vào được → báo.
# Không báo khi chỉ MỘT máy hỏng: máy kia vẫn phục vụ và ASG tự thay máy hỏng; cảnh báo kiểu
# "có máy không khoẻ" kêu ở mọi lần instance refresh (máy mới đang khởi động) nên thành báo động giả.
resource "aws_cloudwatch_metric_alarm" "no_healthy_host" {
  for_each            = local.target_groups
  alarm_name          = "kgs-${each.key}-no-healthy-host"
  namespace           = "AWS/ApplicationELB"
  metric_name         = "HealthyHostCount"
  dimensions          = { LoadBalancer = aws_lb.main.arn_suffix, TargetGroup = each.value }
  statistic           = "Minimum"
  period              = 60
  evaluation_periods  = 3
  threshold           = 1
  comparison_operator = "LessThanThreshold"
  treat_missing_data  = "notBreaching"
  alarm_actions       = [aws_sns_topic.alerts.arn]
  ok_actions          = [aws_sns_topic.alerts.arn]
}

resource "aws_cloudwatch_metric_alarm" "alb_5xx" {
  alarm_name          = "kgs-alb-5xx"
  namespace           = "AWS/ApplicationELB"
  metric_name         = "HTTPCode_Target_5XX_Count"
  dimensions          = { LoadBalancer = aws_lb.main.arn_suffix }
  statistic           = "Sum"
  period              = 300
  evaluation_periods  = 1
  threshold           = 20
  comparison_operator = "GreaterThanThreshold"
  treat_missing_data  = "notBreaching"
  alarm_actions       = [aws_sns_topic.alerts.arn]
}

resource "aws_cloudwatch_metric_alarm" "db_storage" {
  alarm_name          = "kgs-db-storage-low"
  namespace           = "AWS/RDS"
  metric_name         = "FreeStorageSpace"
  dimensions          = { DBInstanceIdentifier = aws_db_instance.main.identifier }
  statistic           = "Minimum"
  period              = 300
  evaluation_periods  = 1
  threshold           = 2 * 1024 * 1024 * 1024 # 2 GB
  comparison_operator = "LessThanThreshold"
  alarm_actions       = [aws_sns_topic.alerts.arn]
}
