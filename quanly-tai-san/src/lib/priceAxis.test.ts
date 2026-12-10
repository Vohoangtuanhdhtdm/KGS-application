import { expect, test } from "vitest";
import { priceAxis } from "./priceAxis";

// Chuỗi chỉ số theo tuần toàn quốc: tuần gốc = 100, lên xuống quanh 100 (lệch thập phân).
const national = [100, 102.37, 99.41, 101.08, 104.9, 106.62, 98.13, 103.55, 105.27];

test("nhãn trục tung là số nguyên, tăng ngặt, không trùng nhau", () => {
  const { ticks } = priceAxis(national);
  const labels = ticks.map((t) => String(t));
  expect(new Set(labels).size).toBe(labels.length);
  for (const t of ticks) expect(Number.isInteger(t)).toBe(true);
  for (let i = 1; i < ticks.length; i++) expect(ticks[i]).toBeGreaterThan(ticks[i - 1]);
});

test("miền bao hết dữ liệu và nhãn nằm quanh 100", () => {
  const { ticks, domain } = priceAxis(national);
  expect(domain[0]).toBeLessThanOrEqual(Math.min(...national));
  expect(domain[1]).toBeGreaterThanOrEqual(Math.max(...national));
  expect(ticks[0]).toBeGreaterThanOrEqual(90);
  expect(ticks[ticks.length - 1]).toBeLessThanOrEqual(115);
  expect(ticks.length).toBeGreaterThanOrEqual(3);
  expect(ticks.length).toBeLessThanOrEqual(7);
});

test("chuỗi gần như phẳng vẫn cho ít nhất hai nhãn khác nhau", () => {
  const { ticks } = priceAxis([100, 100, 100.2]);
  expect(new Set(ticks).size).toBeGreaterThanOrEqual(2);
});

test("chuỗi rỗng không ném lỗi", () => {
  expect(priceAxis([]).ticks).toEqual([]);
});
