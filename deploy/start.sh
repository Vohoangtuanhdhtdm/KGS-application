#!/usr/bin/env bash
#
# Khởi động ứng dụng trên một máy EC2. User data gọi script này lúc máy mới được Auto Scaling
# group dựng lên; quản trị viên cũng có thể chạy lại bằng tay qua SSH:  sudo /opt/kgs/start.sh
#
# Không có bước "cập nhật máy đang chạy": triển khai bản mới = ghi tag mới vào Parameter Store
# rồi để ASG thay máy (instance refresh). Máy mới chạy script này và tự lấy đúng bản.
#
# Cần các biến trong /etc/kgs.env (user data ghi ra): AWS_REGION, ECR_REGISTRY,
# ARTIFACTS_BUCKET, LOG_GROUP.

set -euo pipefail

# shellcheck disable=SC1091
source /etc/kgs.env
export AWS_REGION AWS_DEFAULT_REGION="${AWS_REGION}"

APP_DIR=/opt/kgs
cd "${APP_DIR}"

TOKEN="$(curl -fsS -X PUT http://169.254.169.254/latest/api/token \
  -H 'X-aws-ec2-metadata-token-ttl-seconds: 60')"
INSTANCE_ID="$(curl -fsS -H "X-aws-ec2-metadata-token: ${TOKEN}" \
  http://169.254.169.254/latest/meta-data/instance-id)"

# ---------------------------------------------------------------------------
# 1. Bản cần chạy
# ---------------------------------------------------------------------------
TAG="$(aws ssm get-parameter --name /kgs/deploy/image_tag --query Parameter.Value --output text)"
echo "==> Máy ${INSTANCE_ID} khởi động bản ${TAG}"

umask 077
cat > "${APP_DIR}/.env.new" <<EOF
WEB_IMAGE=${ECR_REGISTRY}/kgs-web:${TAG}
API_IMAGE=${ECR_REGISTRY}/kgs-api:${TAG}
ML_IMAGE=${ECR_REGISTRY}/kgs-ml:${TAG}
AWS_REGION=${AWS_REGION}
LOG_GROUP=${LOG_GROUP}
INSTANCE_ID=${INSTANCE_ID}
EOF
mv "${APP_DIR}/.env.new" "${APP_DIR}/.env"

# ---------------------------------------------------------------------------
# 2. Bí mật từ Parameter Store → app.env
# ---------------------------------------------------------------------------
# --with-decryption giải mã SecureString bằng khoá KMS mặc định aws/ssm.
echo "==> Nạp cấu hình từ /kgs/prod"
aws ssm get-parameters-by-path --path /kgs/prod --recursive --with-decryption \
  --query "Parameters[].[Name,Value]" --output text \
  | while IFS=$'\t' read -r name value; do
      # Bọc nháy đơn: compose đọc giá trị trong nháy đơn đúng nguyên văn. Không bọc thì mật khẩu
      # "Abc$xyz" bị nội suy thành "Abc" và " #..." bị coi là chú thích — hỏng trong im lặng.
      # Nháy đơn bên trong giá trị không thoát được trong định dạng env_file → từ chối rõ ràng.
      if [[ "${value}" == *"'"* ]]; then
        echo "LỖI: tham số ${name} chứa dấu nháy đơn — hãy đổi giá trị." >&2
        exit 1
      fi
      # /kgs/prod/ConnectionStrings__PostgresDb  ->  ConnectionStrings__PostgresDb='...'
      echo "${name##*/}='${value}'"
    done > "${APP_DIR}/app.env.new"

if [[ ! -s "${APP_DIR}/app.env.new" ]]; then
  echo "LỖI: không đọc được tham số nào từ /kgs/prod — dừng để không chạy với cấu hình rỗng." >&2
  rm -f "${APP_DIR}/app.env.new"
  exit 1
fi
if ! grep -q '^ConnectionStrings__PostgresDb=' "${APP_DIR}/app.env.new"; then
  echo "LỖI: thiếu /kgs/prod/ConnectionStrings__PostgresDb (Terraform app/ ghi khi RDS xong)." >&2
  rm -f "${APP_DIR}/app.env.new"
  exit 1
fi
mv "${APP_DIR}/app.env.new" "${APP_DIR}/app.env"

# ---------------------------------------------------------------------------
# 3. Mô hình định giá từ S3
# ---------------------------------------------------------------------------
KGS_MODELS_BUCKET="${ARTIFACTS_BUCKET}" "${APP_DIR}/fetch-models.sh"

# ---------------------------------------------------------------------------
# 4. Kéo ảnh và chạy
# ---------------------------------------------------------------------------
echo "==> Đăng nhập ECR"
aws ecr get-login-password | docker login --username AWS --password-stdin "${ECR_REGISTRY}"

docker compose pull --quiet
docker compose up -d --remove-orphans

# ---------------------------------------------------------------------------
# 5. Chờ ứng dụng lành
# ---------------------------------------------------------------------------
# ALB mới là trọng tài thật (health check /health và /); bước này chỉ để log của máy nói rõ
# máy đã sẵn sàng hay hỏng ở đâu — rất có ích khi đọc lại bằng SSH.
for i in $(seq 1 60); do
  if curl -fsS -o /dev/null http://127.0.0.1:8080/health && curl -fsS -o /dev/null http://127.0.0.1/; then
    echo "==> Sẵn sàng sau $((i * 5)) giây"
    docker compose ps
    exit 0
  fi
  sleep 5
done

echo "LỖI: ứng dụng chưa lành sau 5 phút. Trạng thái và log gần nhất:" >&2
docker compose ps >&2
docker compose logs --tail 80 api ml >&2 || true
exit 1
