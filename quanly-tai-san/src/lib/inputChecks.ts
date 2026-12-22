/**
 * Kiểm tra ô nhập ngay trên giao diện, theo đúng giới hạn API đang áp
 * (InputRules và các DTO phía backend), để báo đúng ô sai thay vì một câu lỗi chung sau khi gửi.
 */

/** Khoảng "từ – đến" bị ngược. Để trống một đầu là hợp lệ. */
export function rangeError(
  min: number | null | undefined,
  max: number | null | undefined,
  label: string,
): string | null {
  return min != null && max != null && min > max
    ? `${label} "từ" đang lớn hơn ${label.toLowerCase()} "đến". Hãy đổi lại hai ô này.`
    : null;
}

const pad = (n: number) => String(n).padStart(2, "0");

/** Giá trị cho ô datetime-local, theo giờ của máy người dùng. */
export function toLocalInput(d: Date): string {
  return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}T${pad(d.getHours())}:${pad(d.getMinutes())}`;
}

/** Giờ hẹn xem nhà: không ở quá khứ, không quá một năm. */
export function viewingTimeError(value: string, now = new Date()): string | null {
  if (!value) return null;
  if (value < toLocalInput(now)) return "Thời gian này đã qua. Hãy chọn thời gian khác.";
  const limit = new Date(now);
  limit.setFullYear(limit.getFullYear() + 1);
  return new Date(value) > limit ? "Hãy chọn thời gian trong vòng một năm tới." : null;
}

/** Ngày dọn vào (ô type="date"): hôm nay trở đi. */
export function pastDateError(value: string, now = new Date()): string | null {
  return value && value < toLocalInput(now).slice(0, 10)
    ? "Ngày này đã qua. Hãy chọn ngày khác."
    : null;
}

const MAX_PRICE = 10_000_000_000_000;
const MAX_AREA = 1_000_000;

/** Các ô sai ở bước "Thông số & giá", viết để nối sau "Bước 2: cần …". */
export function propertyProblems(p: {
  area: number | null;
  price: number | null;
  bedrooms?: number | null;
  bathrooms?: number | null;
  floors?: number | null;
  frontage?: number | null;
}): string[] {
  const out: string[] = [];
  if (!((p.area ?? 0) > 0)) out.push("nhập diện tích");
  else if (p.area! > MAX_AREA) out.push("diện tích không quá 1.000.000 m²");
  if (!((p.price ?? 0) > 0)) out.push("nhập giá");
  else if (p.price! > MAX_PRICE) out.push("giá không quá 10.000 tỷ đồng");
  if ((p.bedrooms ?? 0) > 100) out.push("phòng ngủ từ 0 đến 100");
  if ((p.bathrooms ?? 0) > 100) out.push("phòng tắm từ 0 đến 100");
  if ((p.floors ?? 0) > 200) out.push("số tầng từ 0 đến 200");
  if ((p.frontage ?? 0) < 0 || (p.frontage ?? 0) > 1000) out.push("mặt tiền từ 0 đến 1.000 m");
  return out;
}

/** Ước tính giá chỉ nhận 1–10.000 m². */
export function valuationAreaError(value: string): string | null {
  if (!value) return null;
  const n = Number(value);
  return n >= 1 && n <= 10_000 ? null : "Nhập diện tích từ 1 đến 10.000 m².";
}
