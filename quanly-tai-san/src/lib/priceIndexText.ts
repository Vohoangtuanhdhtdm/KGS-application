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
  // Tên nhãn chỉ nói về BIẾN ĐỘNG. Trước đây là "Ổn định", dễ bị đọc thành "đáng tin cậy" —
  // hai chuyện khác nhau: quận biến động mạnh vẫn có thể đủ dữ liệu.
  if (weeklyVolatility < 2) return { level: "on-dinh", label: "Ít biến động", hint };
  if (weeklyVolatility < 3) return { level: "trung-binh", label: "Biến động vừa", hint };
  return { level: "dao-dong", label: "Biến động mạnh", hint };
}

/** Mỗi tuần: thay đổi so với tuần đầu (điểm chỉ số ≈ %) và so với tuần liền trước (theo tỉ lệ). */
export function weekChanges(indexes: number[]): { vsBase: number; vsPrev: number | null }[] {
  return indexes.map((v, i) => ({
    vsBase: indexToPercent(v),
    vsPrev: i === 0 ? null : (v / indexes[i - 1] - 1) * 100,
  }));
}

/** Quy một căn trị giá `valueTy` tỷ ở đầu kỳ theo mức thay đổi của chỉ số. */
export function convertValue(valueTy: number, change: number): { after: number; delta: number } {
  const after = valueTy * (1 + change / 100);
  return { after, delta: after - valueTy };
}

/** "5,59 tỷ", "800 triệu"; `signed` thêm dấu: "+590 triệu", "−72 triệu". */
export function formatTy(ty: number, signed = false): string {
  const sign = signed ? (ty > 0 ? "+" : ty < 0 ? "−" : "") : ty < 0 ? "−" : "";
  const a = Math.abs(ty);
  const body =
    a >= 1
      ? `${(Math.round(a * 100) / 100).toLocaleString("vi-VN", { maximumFractionDigits: 2 })} tỷ`
      : `${Math.round(a * 1000).toLocaleString("vi-VN")} triệu`;
  return sign + body;
}

export interface AreaChange {
  name: string;
  change: number;
}

/** Bức tranh chung các khu vực có chỉ số riêng: bao nhiêu khu tăng, giảm; khu nào nhiều nhất. */
export function marketOverview(areas: AreaChange[]): {
  total: number;
  up: number;
  down: number;
  top: AreaChange;
  bottom: AreaChange;
} | null {
  if (areas.length === 0) return null;
  const sorted = [...areas].sort((a, b) => b.change - a.change);
  return {
    total: areas.length,
    up: areas.filter((a) => a.change > 0).length,
    down: areas.filter((a) => a.change < 0).length,
    top: sorted[0],
    bottom: sorted[sorted.length - 1],
  };
}

export interface Insight {
  title: string;
  detail: string;
}

/**
 * Điểm đáng chú ý của khu vực đang xem. Sinh bằng quy tắc từ đúng các con số trên trang, không
 * dùng AI, nên mọi câu đều kiểm chứng được và không có nhận định thị trường ngoài dữ liệu.
 */
export function insights(p: {
  area: string;
  change: number;
  weeklyVolatility: number | null;
  n: number | null;
  rank?: number;
  total?: number;
}): Insight[] {
  const out: Insight[] = [];
  const flat = Math.abs(p.change) < FLAT;
  out.push({
    title: flat
      ? "Giá rao gần như không đổi trong kỳ"
      : `Giá rao ${p.change > 0 ? "tăng" : "giảm"} ${vi1(Math.abs(p.change))}% trong kỳ`,
    detail: "So sánh cùng một kiểu nhà giữa tuần đầu và tuần cuối của giai đoạn thống kê.",
  });
  if (p.rank != null && p.total != null) {
    out.push({
      title: `Đứng thứ ${p.rank}/${p.total} khu vực về mức tăng`,
      detail: `Xếp hạng trong ${p.total} khu vực đủ dữ liệu để có chỉ số riêng.`,
    });
  }
  if (p.weeklyVolatility != null) {
    const st = stability(p.weeklyVolatility);
    const what =
      st.level === "on-dinh"
        ? "ít biến động"
        : st.level === "trung-binh"
          ? "biến động vừa"
          : "biến động mạnh";
    out.push({
      title: `Giá rao ${what} giữa các tuần`,
      detail:
        st.level === "dao-dong"
          ? `${st.hint}. Nên xem diễn biến từng tuần thay vì chỉ dựa vào mức thay đổi cuối kỳ.`
          : `${st.hint}.`,
    });
  }
  if (p.n != null) {
    out.push({
      title: `${p.n.toLocaleString("vi-VN")} tin dùng để tính`,
      detail: "Đây là giá rao trong giai đoạn thống kê, không phải giá giao dịch thực tế.",
    });
  }
  return out;
}
