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

# Kho đang bật "immutable subject" của GitHub OIDC: subject gắn kèm mã số của chủ kho và của kho
# (repo:<owner>@<owner_id>/<repo>@<repo_id>:...). Kho bị đổi tên hoặc kho trùng tên tạo lại sau
# này có mã số khác, nên không giả danh được. Lấy mã số bằng:
#   gh api repos/<owner>/<repo> --jq '.owner.id, .id'
variable "github_owner_id" {
  description = "Mã số tài khoản chủ kho GitHub (owner.id)."
  type        = number
  default     = 121412803
}

variable "github_repository_id" {
  description = "Mã số kho GitHub (id)."
  type        = number
  default     = 1353085000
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
