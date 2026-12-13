/** Mức dùng so với giới hạn ngày của KiGi: từ 80% cảnh báo, từ 100% là vượt. Null khi không cấu
 *  hình giới hạn (hoặc giới hạn ≤ 0) — thẻ chỉ hiện số đếm, không chia cho 0. */
export function usageLevel(
  used: number,
  limit: number | null | undefined,
): "ok" | "warn" | "over" | null {
  if (limit === null || limit === undefined || limit <= 0) return null;
  const ratio = used / limit;
  if (ratio >= 1) return "over";
  if (ratio >= 0.8) return "warn";
  return "ok";
}

/** Số token dạng dễ đọc: "950", "210 nghìn", "1,3 triệu". */
export function formatTokens(n: number): string {
  if (n < 1000) return n.toLocaleString("vi-VN");
  if (n < 1_000_000) return `${Math.round(n / 1000).toLocaleString("vi-VN")} nghìn`;
  return `${(n / 1_000_000).toLocaleString("vi-VN", { maximumFractionDigits: 1 })} triệu`;
}

/** Có cấu hình giới hạn (số dương) hay không — luôn trả boolean để dùng an toàn trong JSX. */
export const hasLimit = (limit: number | null | undefined): limit is number =>
  typeof limit === "number" && limit > 0;
