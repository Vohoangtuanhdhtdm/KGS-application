# =============================================================================
# KGS — phần hạ tầng LÂU DÀI (dựng một lần, giữ suốt dự án)
# =============================================================================
#
# Gồm những thứ mà xoá đi rồi dựng lại sẽ gây phiền:
#   • Route 53 hosted zone — dựng lại là ra 4 nameserver mới, phải sửa NS ở PA Việt Nam
#   • chứng chỉ ACM        — phải xác thực lại qua DNS
#   • ECR, bucket mô hình  — phải đẩy lại ảnh và tải lại mô hình
#   • bucket state         — chứa state của phần app/
#   • role GitHub OIDC, CloudTrail, Budgets
#
# Phần dựng/xoá theo nhu cầu (VPC, ALB, ASG, RDS) nằm ở ../app.
#
# State của phần này để CỤC BỘ (terraform.tfstate trong thư mục này, đã .gitignore): bucket
# state chưa tồn tại lúc phần này chạy lần đầu. Giữ tệp đó cẩn thận trên máy quản trị.

terraform {
  required_version = ">= 1.10"
  required_providers {
    aws = {
      source  = "hashicorp/aws"
      version = "~> 6.0"
    }
  }
}

provider "aws" {
  region = var.region
  default_tags {
    tags = { Project = "kgs", Stack = "bootstrap", ManagedBy = "terraform" }
  }
}

data "aws_caller_identity" "current" {}

locals {
  account_id = data.aws_caller_identity.current.account_id
  app_domain = "${var.subdomain}.${var.domain}"
}
