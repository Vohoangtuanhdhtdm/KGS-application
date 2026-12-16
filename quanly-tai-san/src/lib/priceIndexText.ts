/**
 * Diễn giải chỉ số giá bằng lời thường.
 *
 * Chỉ số "mốc 100" đúng về phương pháp nhưng người mới vào trang không biết 106 là gì. Ở đây
 * mọi con số được nói lại theo cách người đi mua, đi thuê hiểu ngay: tăng hay giảm bao nhiêu
 * phần trăm, trong khoảng thời gian nào, và quy ra tiền cho một căn cụ thể. Câu chữ luôn nói
 * rõ đây là GIÁ RAO BÁN của một giai đoạn đã qua, không phải giá hiện tại hay giá giao dịch.
 */

/** Chỉ số (tuần gốc = 100) → phần trăm thay đổi so với tuần gốc. */
export function indexToPercent(index: number): number {
  return index - 100;
}

const vi1 = (x: number) => x.toFixed(1).replace(".", ",");

/** "+6,0%", "−2,3%", "0,0%" — dùng dấu trừ thật để không lẫn với gạch nối. */
export function formatPercent(x: number): string {
  const r = Math.round(x * 10) / 10;
  if (r === 0) return "0,0%";
  return `${r > 0 ? "+" : "−"}${vi1(Math.abs(r))}%`;
}

/** "22/09/2025". */
export function fullWeek(iso: string): string {
  const [y, m, d] = iso.slice(0, 10).split("-");
  return `${d}/${m}/${y}`;
}

/** Dưới mức này coi là đi ngang: chênh lệch nhỏ hơn cả độ lên xuống thường thấy giữa hai tuần. */
const FLAT = 0.5;

export function summarySentence(p: {
  change: number;
  fromWeek: string;
  toWeek: string;
  area: string;
}): string {
  const head = `Từ ${fullWeek(p.fromWeek)} đến ${fullWeek(p.toWeek)}, giá rao bán của cùng một kiểu nhà ${p.area === "toàn quốc" ? "trên" : "ở"} ${p.area}`;
  if (Math.abs(p.change) < FLAT) return `${head} gần như không đổi.`;
  return `${head} ${p.change > 0 ? "tăng" : "giảm"} khoảng ${vi1(Math.abs(p.change))}%.`;
}

/** Quy mức thay đổi ra tiền cho một căn 3 tỷ — mức giá dễ hình dung với người đi mua. */
export function exampleSentence(change: number, fromWeek: string, toWeek: string): string {
  const after = 3 * (1 + change / 100);
  const ty = after.toFixed(2).replace(".", ",");
  return `Ví dụ: một căn rao 3 tỷ vào tuần ${fullWeek(fromWeek)} thì tới tuần ${fullWeek(toWeek)}, căn tương tự được rao khoảng ${ty} tỷ.`;
}

export type StabilityLevel = "on-dinh" | "trung-binh" | "dao-dong";

/**
 * Độ lên xuống mỗi tuần (độ lệch chuẩn của mức thay đổi giữa hai tuần liền nhau, tính bằng
 * điểm chỉ số ≈ %) → ba mức dễ đọc. Ngưỡng chọn theo dải giá trị thực tế của các quận (khoảng
 * 1,5 đến 4): dưới 2 là đều, từ 3 trở lên là thất thường.
 */
export function stability(weeklyVolatility: number): {
  level: StabilityLevel;
  label: string;
  hint: string;
} {
  const hint = `Giá lên xuống trung bình khoảng ${vi1(weeklyVolatility)}% mỗi tuần`;
  if (weeklyVolatility < 2) return { level: "on-dinh", label: "Ổn định", hint };
  if (weeklyVolatility < 3) return { level: "trung-binh", label: "Trung bình", hint };
  return { level: "dao-dong", label: "Dao động mạnh", hint };
}
