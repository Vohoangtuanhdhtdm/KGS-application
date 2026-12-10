/**
 * Thang trục tung cho biểu đồ chỉ số giá.
 *
 * Trước đây trục dùng miền ["dataMin - 3", "dataMax + 3"]: hai đầu miền là số lẻ nên Recharts
 * chia ra các nhãn thập phân (vd. 100,11), và trục lại bị đẩy lệch trái (margin âm) nên chỉ lộ
 * hai ký tự cuối của mỗi nhãn — trên trang chỉ thấy "9, 11, 11, 11". Ở đây ta tự chọn bước
 * "đẹp" (1, 2, 5 × 10^k) và trả về nhãn nguyên, tăng ngặt, bao trọn dữ liệu.
 */
export interface PriceAxis {
  domain: [number, number];
  ticks: number[];
}

const NICE = [1, 2, 5, 10, 20, 50];

export function priceAxis(values: number[], maxTicks = 6): PriceAxis {
  const v = values.filter((x) => Number.isFinite(x));
  if (v.length === 0) return { domain: [0, 0], ticks: [] };

  const lo = Math.min(...v);
  const hi = Math.max(...v);
  // Chừa một khoảng đệm nhỏ để đường không dính mép; chuỗi phẳng vẫn có biên độ tối thiểu.
  const pad = Math.max((hi - lo) * 0.1, 1);
  const rawStep = (hi - lo + 2 * pad) / Math.max(maxTicks - 1, 1);
  const step = NICE.find((s) => s >= rawStep) ?? Math.ceil(rawStep / 10) * 10;

  const start = Math.floor((lo - pad) / step) * step;
  const end = Math.ceil((hi + pad) / step) * step;
  const ticks: number[] = [];
  for (let t = start; t <= end + 1e-9; t += step) ticks.push(Math.round(t));
  return { domain: [start, end], ticks };
}
