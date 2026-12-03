variable "region" {
  type    = string
  default = "ap-southeast-1"
}

variable "domain" {
  description = "Tên miền gốc ở PA Việt Nam (giống bootstrap)."
  type        = string
}

variable "subdomain" {
  type    = string
  default = "app"
}

variable "ssh_public_key" {
  description = "Khoá SSH công khai ed25519 của quản trị viên (nội dung tệp .pub)."
  type        = string
}

variable "admin_cidr" {
  description = "IP được phép SSH, dạng a.b.c.d/32."
  type        = string
  validation {
    condition     = can(cidrhost(var.admin_cidr, 0)) && endswith(var.admin_cidr, "/32")
    error_message = "admin_cidr phải là đúng một địa chỉ IP dạng a.b.c.d/32 — không bao giờ mở SSH cho cả Internet."
  }
}

variable "alert_email" {
  description = "Email nhận cảnh báo CloudWatch qua SNS (phải bấm xác nhận trong thư AWS gửi)."
  type        = string
}

variable "instance_type" {
  description = "Loại máy EC2. t3.small nằm trong danh sách gói Free."
  type        = string
  default     = "t3.small"
}

variable "asg_min" {
  type    = number
  default = 2
}

variable "asg_max" {
  description = "Muốn lên 4 máy thật cần hạn mức vCPU (L-1216C47A) ≥ 8."
  type        = number
  default     = 4
}

variable "rds_multi_az" {
  description = "Bật Multi-AZ cho RDS — chỉ bật khi demo."
  type        = bool
  default     = false
}

variable "rds_snapshot_id" {
  description = "Khôi phục RDS từ snapshot này (để trống = cơ sở dữ liệu mới). Xem README."
  type        = string
  default     = ""
}
