# -----------------------------------------------------------------------------
# Route 53 — chỉ tên miền con app.<tên-miền>; tên miền gốc và mail vẫn ở PA Việt Nam
# -----------------------------------------------------------------------------
resource "aws_route53_zone" "app" {
  name    = local.app_domain
  comment = "KGS - uy quyen tu DNS PA Viet Nam (ban ghi NS)"
}

# -----------------------------------------------------------------------------
# Chứng chỉ ACM cho ALB (cùng vùng với ALB), xác thực bằng DNS
# -----------------------------------------------------------------------------
resource "aws_acm_certificate" "app" {
  domain_name       = local.app_domain
  validation_method = "DNS"
  lifecycle { create_before_destroy = true }
}

resource "aws_route53_record" "cert_validation" {
  for_each = {
    for o in aws_acm_certificate.app.domain_validation_options : o.domain_name => o
  }
  zone_id = aws_route53_zone.app.zone_id
  name    = each.value.resource_record_name
  type    = each.value.resource_record_type
  records = [each.value.resource_record_value]
  ttl     = 300
}

# Chờ ACM cấp chứng chỉ. Chỉ xong được SAU KHI đã thêm bản ghi NS ở PA Việt Nam — nếu apply
# dừng lâu ở đây, làm bước uỷ quyền trong README rồi để nó chạy tiếp (tối đa 45 phút).
resource "aws_acm_certificate_validation" "app" {
  certificate_arn         = aws_acm_certificate.app.arn
  validation_record_fqdns = [for r in aws_route53_record.cert_validation : r.fqdn]
  timeouts { create = "45m" }
}
