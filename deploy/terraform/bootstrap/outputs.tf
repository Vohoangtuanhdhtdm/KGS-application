output "nameservers" {
  description = "Thêm 4 bản ghi NS cho tên miền con ở PA Việt Nam, trỏ tới các giá trị này."
  value       = aws_route53_zone.app.name_servers
}

output "app_domain" {
  value = local.app_domain
}

output "tfstate_bucket" {
  description = "Dùng cho terraform init của phần app/ (-backend-config=bucket=...)."
  value       = aws_s3_bucket.tfstate.id
}

output "artifacts_bucket" {
  description = "Bucket mô hình (models/) và script máy chủ (deploy/). Biến GitHub ARTIFACTS_BUCKET."
  value       = aws_s3_bucket.artifacts.id
}

output "ecr_registry" {
  description = "Biến GitHub ECR_REGISTRY."
  value       = "${local.account_id}.dkr.ecr.${var.region}.amazonaws.com"
}

output "github_deploy_role_arn" {
  description = "Secret GitHub AWS_DEPLOY_ROLE_ARN."
  value       = aws_iam_role.github_deploy.arn
}
