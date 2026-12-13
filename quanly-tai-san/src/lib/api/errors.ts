import { ApiError } from "@/lib/auth/types";

export const NETWORK_ERROR_TEXT = "Không kết nối được máy chủ. Vui lòng kiểm tra mạng và thử lại.";
const RATE_LIMIT_TEXT = "Bạn thao tác hơi nhanh. Vui lòng thử lại sau ít phút.";

/**
 * Câu báo lỗi để hiện cho người dùng.
 *
 * Chỉ đưa ra câu máy chủ viết sẵn cho người dùng: `detail` của lỗi nghiệp vụ 4xx (backend viết
 * tiếng Việt). Mọi thứ khác dùng câu dự phòng của nơi gọi — tiêu đề mặc định tiếng Anh của
 * ASP.NET ("Bad Request", "One or more validation errors occurred."), chi tiết của lỗi máy chủ
 * 5xx (có thể nhắc tên dịch vụ, khoá cấu hình) và thông điệp thô của lỗi JavaScript.
 */
export function getErrorMessage(
  err: unknown,
  fallback = "Đã có lỗi xảy ra. Vui lòng thử lại.",
): string {
  if (err instanceof ApiError) {
    if (err.status === 429) return RATE_LIMIT_TEXT;
    if (err.status >= 500) return fallback;
    return err.problem?.detail || fallback;
  }
  // fetch() hỏng vì mạng ném TypeError ("Failed to fetch", "Load failed", "NetworkError…").
  if (err instanceof TypeError && /fetch|network|load failed/i.test(err.message))
    return NETWORK_ERROR_TEXT;
  if (typeof err === "string") return err;
  return fallback;
}

/**
 * Trả về map { field -> messages[] } từ ProblemDetails.errors (nếu có).
 */
export function getFieldErrors(err: unknown): Record<string, string[]> | null {
  if (err instanceof ApiError && err.problem?.errors) return err.problem.errors;
  return null;
}

export function isConflict(err: unknown): boolean {
  return err instanceof ApiError && err.status === 409;
}
