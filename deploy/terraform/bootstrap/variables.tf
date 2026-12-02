variable "region" {
  description = "Vùng AWS chạy ứng dụng."
  type        = string
  default     = "ap-southeast-1"
}

variable "domain" {
  description = "Tên miền gốc đang quản lý ở PA Việt Nam, ví dụ example.vn."
  type        = string
}

variable "subdomain" {
  description = "Tên miền con uỷ quyền sang Route 53 cho ứng dụng."
  type        = string
  default     = "app"
}

variable "github_repository" {
  description = "Kho mã GitHub được phép triển khai, dạng owner/repo."
  type        = string
  default     = "Vohoangtuanhdhtdm/KGS-application"
}

variable "deploy_branch" {
  description = "Nhánh duy nhất được phép triển khai (trust policy của role GitHub)."
  type        = string
  default     = "final_bctn_bigfortune"
}

variable "budget_email" {
  description = "Email nhận cảnh báo chi phí."
  type        = string
}

variable "budget_usd" {
  description = "Hạn mức chi phí mỗi tháng (USD, chưa trừ credit)."
  type        = number
  default     = 60
}
