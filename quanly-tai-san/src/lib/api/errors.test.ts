import { describe, expect, test } from "vitest";
import { ApiError } from "@/lib/auth/types";
import { getErrorMessage } from "./errors";

/**
 * Thông báo lỗi hiện cho người dùng: chỉ đưa câu máy chủ viết sẵn cho người dùng (tiếng Việt, lỗi
 * 4xx). Lỗi máy chủ, tiêu đề mặc định tiếng Anh của ASP.NET và lỗi JavaScript thô không được lộ ra.
 */
const FB = "Không lưu được tin";

describe("getErrorMessage", () => {
  test("lỗi nghiệp vụ 4xx có câu tiếng Việt: hiện đúng câu đó", () => {
    const e = new ApiError(400, {
      status: 400,
      title: "Bad Request",
      detail: "Giá phải lớn hơn 0.",
    });
    expect(getErrorMessage(e, FB)).toBe("Giá phải lớn hơn 0.");
  });

  test("chỉ có tiêu đề mặc định tiếng Anh: dùng câu dự phòng", () => {
    const e = new ApiError(400, {
      status: 400,
      title: "One or more validation errors occurred.",
    });
    expect(getErrorMessage(e, FB)).toBe(FB);
  });

  test("lỗi máy chủ 5xx: không lộ chi tiết kỹ thuật, dùng câu dự phòng", () => {
    const e = new ApiError(503, {
      status: 503,
      title: "Trợ lý tạm thời không dùng được",
      detail: "Chưa cấu hình khoá Groq.",
    });
    expect(getErrorMessage(e, FB)).toBe(FB);
  });

  test("bị giới hạn tần suất 429: báo thử lại sau", () => {
    const e = new ApiError(429, { status: 429, title: "Too Many Requests" });
    expect(getErrorMessage(e, FB)).toBe("Bạn thao tác hơi nhanh. Vui lòng thử lại sau ít phút.");
  });

  test("mất mạng (fetch thất bại): báo kiểm tra kết nối", () => {
    expect(getErrorMessage(new TypeError("Failed to fetch"), FB)).toBe(
      "Không kết nối được máy chủ. Vui lòng kiểm tra mạng và thử lại.",
    );
  });

  test("lỗi JavaScript khác: không hiện thông điệp thô", () => {
    expect(getErrorMessage(new Error("Isochrone 422"), FB)).toBe(FB);
  });

  test("không truyền câu dự phòng: dùng câu chung", () => {
    expect(getErrorMessage(new Error("x"))).toBe("Đã có lỗi xảy ra. Vui lòng thử lại.");
  });
});
