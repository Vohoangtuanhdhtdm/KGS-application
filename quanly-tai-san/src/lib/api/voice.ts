import { API_BASE_URL } from "@/lib/auth/api";
import { api } from "./http";
import type { SessionReport } from "@/lib/voice/usage";

export interface VoiceSession {
  /** Mã lần xin phiên, để gửi tóm tắt khi phiên kết thúc. Null khi máy chủ không ghi được. */
  id: string | null;
  /** Token tạm "auth_tokens/…" — dùng một lần, khoá cứng mô hình và lời dặn của KiGi. */
  token: string;
  model: string;
  expiresAt: string;
}

export const voiceApi = {
  /** Có hiện nút micro không — không tốn hạn mức. */
  status: () => api<{ enabled: boolean }>("/voice/status", { skipAuth: true }),
  /** 503 khi chưa cấu hình / Gemini lỗi; 429 khi tạo quá nhiều phiên. */
  session: () => api<VoiceSession>("/voice/session", { method: "POST", skipAuth: true }),
  /**
   * Tóm tắt phiên cho trang quản trị — gửi kiểu "bắn rồi quên", kể cả khi đang rời trang.
   * Kiểu text/plain: sendBeacon kiểu application/json bị trình duyệt chặn khi web và API khác
   * nguồn (máy dev); máy chủ tự đọc JSON trong thân. Mọi lỗi bỏ qua: số liệu thiếu một phiên
   * không đáng làm phiền người dùng.
   */
  report: (id: string, body: SessionReport) => {
    const url = `${API_BASE_URL}/voice/session/${encodeURIComponent(id)}/report`;
    const json = JSON.stringify(body);
    try {
      if (navigator.sendBeacon?.(url, new Blob([json], { type: "text/plain" }))) return;
      void fetch(url, {
        method: "POST",
        body: json,
        headers: { "Content-Type": "text/plain" },
        keepalive: true,
      }).catch(() => {});
    } catch {
      /* bỏ qua */
    }
  },
};
