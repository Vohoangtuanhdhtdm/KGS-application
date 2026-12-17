import type { ListingTermsDto } from "@/lib/api/listings";

/**
 * Kiểm tra các ô số nguyên của điều kiện thuê theo đúng khoảng API chấp nhận
 * (ListingTermsDto phía backend: cọc 0–12, thuê tối thiểu 1–60, ở tối đa 1–20).
 *
 * Thuộc tính min/max của ô nhập chỉ giới hạn nút tăng giảm, không chặn gõ tay. Trước đây
 * người đăng gõ nhầm số TIỀN cọc vào ô số THÁNG cọc, API trả 400 và form chỉ báo chung
 * "Không gửi được tin". Kiểm tra ở đây để báo đúng ô ngay khi nhập.
 */
type IntField = "depositMonths" | "minLeaseMonths" | "maxOccupants";

const RULES: { field: IntField; min: number; max: number; message: string; short: string }[] = [
  {
    field: "depositMonths",
    min: 0,
    max: 12,
    message: "Nhập số tháng cọc từ 0 đến 12 (ví dụ 1), không nhập số tiền.",
    short: "số tháng cọc từ 0 đến 12",
  },
  {
    field: "minLeaseMonths",
    min: 1,
    max: 60,
    message: "Nhập số tháng thuê tối thiểu từ 1 đến 60.",
    short: "số tháng thuê tối thiểu từ 1 đến 60",
  },
  {
    field: "maxOccupants",
    min: 1,
    max: 20,
    message: "Nhập số người ở tối đa từ 1 đến 20.",
    short: "số người ở tối đa từ 1 đến 20",
  },
];

const invalid = (v: number | null, min: number, max: number) =>
  v != null && (!Number.isInteger(v) || v < min || v > max);

/** Câu báo lỗi đặt ngay dưới từng ô sai. Ô để trống không bị coi là lỗi. */
export function termsFieldErrors(terms: ListingTermsDto): Partial<Record<IntField, string>> {
  const out: Partial<Record<IntField, string>> = {};
  for (const r of RULES) if (invalid(terms[r.field], r.min, r.max)) out[r.field] = r.message;
  return out;
}

/** Danh sách ngắn các ô sai, dùng trong thông báo "Bước 4: còn thiếu …". */
export function termsProblems(terms: ListingTermsDto): string[] {
  return RULES.filter((r) => invalid(terms[r.field], r.min, r.max)).map((r) => r.short);
}
