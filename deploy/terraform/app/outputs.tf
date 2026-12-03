output "app_url" {
  value = "https://${local.app_domain}"
}

output "asg_name" {
  description = "Biến GitHub ASG_NAME; dùng để tra IP máy khi SSH (xem README)."
  value       = aws_autoscaling_group.app.name
}

output "alb_dns_name" {
  value = aws_lb.main.dns_name
}

output "rds_endpoint" {
  value = aws_db_instance.main.address
}

output "rds_final_snapshot" {
  description = "Tên snapshot sẽ được tạo khi destroy — truyền vào rds_snapshot_id ở lần apply sau."
  value       = aws_db_instance.main.final_snapshot_identifier
}
