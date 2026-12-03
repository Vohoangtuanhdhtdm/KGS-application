# -----------------------------------------------------------------------------
# RDS PostgreSQL + PostGIS — private subnet, Single-AZ thường ngày, Multi-AZ khi demo
# -----------------------------------------------------------------------------
resource "aws_db_subnet_group" "main" {
  name       = "kgs-db"
  subnet_ids = aws_subnet.private[*].id
}

# Không dùng ký tự đặc biệt: mật khẩu nằm trong chuỗi kết nối, mà ";" và "=" ở đó có nghĩa.
resource "random_password" "db" {
  length  = 32
  special = false
}

# Mỗi vòng apply/destroy một tên snapshot cuối mới — tên cố định thì lần destroy thứ hai lỗi
# vì snapshot cùng tên đã có.
resource "random_id" "final_snapshot" {
  byte_length = 4
}

locals {
  restoring = var.rds_snapshot_id != ""
}

resource "aws_db_instance" "main" {
  identifier          = "kgs-db"
  engine              = "postgres"
  engine_version      = "16"
  instance_class      = "db.t4g.micro"
  allocated_storage   = 20
  storage_type        = "gp2"
  storage_encrypted   = true
  snapshot_identifier = local.restoring ? var.rds_snapshot_id : null

  # Khi khôi phục từ snapshot, tên CSDL và người dùng chính lấy từ snapshot.
  db_name  = local.restoring ? null : "kgs"
  username = local.restoring ? null : "kgsadmin"
  password = random_password.db.result

  db_subnet_group_name   = aws_db_subnet_group.main.name
  vpc_security_group_ids = [aws_security_group.db.id]
  publicly_accessible    = false

  multi_az          = var.rds_multi_az
  apply_immediately = true # bật/tắt Multi-AZ ngay, không chờ cửa sổ bảo trì

  backup_retention_period    = 1
  auto_minor_version_upgrade = true
  deletion_protection        = false # phải destroy được để tiết kiệm credit
  skip_final_snapshot        = false
  final_snapshot_identifier  = "kgs-final-${random_id.final_snapshot.hex}"

  lifecycle {
    ignore_changes = [snapshot_identifier]
  }
}

# Chuỗi kết nối do Terraform ghi thẳng vào Parameter Store — endpoint và mật khẩu đổi mỗi lần
# dựng lại, không ai phải chép tay. Dùng người dùng chính (rds_superuser) vì migration chạy
# CREATE EXTENSION postgis.
resource "aws_ssm_parameter" "connection_string" {
  name = "/kgs/prod/ConnectionStrings__PostgresDb"
  type = "SecureString"
  value = join(";", [
    "Host=${aws_db_instance.main.address}",
    "Port=${aws_db_instance.main.port}",
    "Database=kgs",
    "Username=${aws_db_instance.main.username}",
    "Password=${random_password.db.result}",
    "SSL Mode=Require",
    # db.t4g.micro chỉ chịu ~80 kết nối; 2–4 máy × pool mặc định 100 sẽ vượt.
    "Maximum Pool Size=20",
  ])
}
