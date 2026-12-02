# =============================================================================
# KGS — phần hạ tầng DỰNG/XOÁ THEO NHU CẦU
# =============================================================================
#
# VPC 2 AZ · ALB · Auto Scaling group (2 × t3.small) · RDS PostgreSQL + PostGIS.
# `terraform destroy` ở đây khi không dùng để tiết kiệm credit; phần ../bootstrap giữ nguyên.
#
# State nằm trên S3 (bucket do bootstrap tạo):
#   terraform init -backend-config="bucket=<đầu ra tfstate_bucket của bootstrap>"

terraform {
  required_version = ">= 1.10"
  required_providers {
    aws = {
      source  = "hashicorp/aws"
      version = "~> 6.0"
    }
    random = {
      source  = "hashicorp/random"
      version = "~> 3.6"
    }
  }
  backend "s3" {
    key          = "app/terraform.tfstate"
    region       = "ap-southeast-1"
    encrypt      = true
    use_lockfile = true # khoá state bằng chính S3, không cần bảng DynamoDB
  }
}

provider "aws" {
  region = var.region
  default_tags {
    tags = { Project = "kgs", Stack = "app", ManagedBy = "terraform" }
  }
}

data "aws_caller_identity" "current" {}
data "aws_availability_zones" "available" { state = "available" }

locals {
  account_id   = data.aws_caller_identity.current.account_id
  app_domain   = "${var.subdomain}.${var.domain}"
  azs          = slice(data.aws_availability_zones.available.names, 0, 2)
  ecr_registry = "${local.account_id}.dkr.ecr.${var.region}.amazonaws.com"
}

# -----------------------------------------------------------------------------
# Tài nguyên của bootstrap — tra theo tên, không phụ thuộc state của phần kia
# -----------------------------------------------------------------------------
data "aws_route53_zone" "app" {
  name = local.app_domain
}

data "aws_acm_certificate" "app" {
  domain   = local.app_domain
  statuses = ["ISSUED"]
}

data "aws_s3_bucket" "artifacts" {
  bucket = "kgs-artifacts-${local.account_id}"
}
