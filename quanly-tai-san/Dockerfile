# Giao diện KGS — bản dựng SPA của TanStack Start, phát bằng nginx.
#
# Ngữ cảnh build là thư mục quanly-tai-san/:
#     docker build -t kgs-web --build-arg VITE_API_BASE_URL=/api ./quanly-tai-san
#
# Trên AWS, ALB gửi /api/*, /hubs/*, /health sang container api và mọi đường dẫn khác sang
# container này. Giao diện và API chung một tên miền, nên VITE_API_BASE_URL là đường dẫn
# tương đối "/api" — không cần CORS và bản dựng không bị đóng đinh vào một tên miền.
#
# Biến VITE_* được nhúng thẳng vào tệp JS lúc dựng, nên chỉ truyền giá trị CÔNG KHAI
# (Google Client ID, Mapbox public token) — không bao giờ truyền bí mật vào đây.

FROM node:22-alpine AS build
WORKDIR /src

# Lớp cài phụ thuộc tách riêng: chỉ dựng lại khi package-lock.json đổi.
COPY package.json package-lock.json ./
RUN npm ci --no-audit --no-fund

COPY . .

ARG VITE_API_BASE_URL=/api
ARG VITE_GOOGLE_CLIENT_ID=""
ARG VITE_MAPBOX_TOKEN=""
ENV VITE_API_BASE_URL=$VITE_API_BASE_URL \
    VITE_GOOGLE_CLIENT_ID=$VITE_GOOGLE_CLIENT_ID \
    VITE_MAPBOX_TOKEN=$VITE_MAPBOX_TOKEN

# Chế độ SPA sinh ra trang vỏ _shell.html; đổi tên thành index.html để nginx dùng quy ước
# mặc định thay vì một ngoại lệ mà người sau không hiểu vì sao có.
RUN npm run build && cp dist/client/_shell.html dist/client/index.html


FROM nginx:1.27-alpine
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /src/dist/client /usr/share/nginx/html
EXPOSE 80

# ALB đã kiểm "/" từ bên ngoài; healthcheck này để `docker compose ps` trên máy cũng thấy.
HEALTHCHECK --interval=30s --timeout=5s --start-period=10s --retries=3 \
    CMD wget -q -O /dev/null http://127.0.0.1/ || exit 1
