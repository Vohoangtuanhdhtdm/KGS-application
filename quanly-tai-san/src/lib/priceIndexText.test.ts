import { describe, expect, test } from "vitest";
import {
  formatPercent,
  fullWeek,
  indexToPercent,
  convertValue,
  formatTy,
  insights,
  marketOverview,
  stability,
  summarySentence,
  weekChanges,
} from "./priceIndexText";

describe("đổi chỉ số sang phần trăm", () => {
  test("mốc 100 là 0%, 106 là +6%, 97,5 là -2,5%", () => {
    expect(indexToPercent(100)).toBe(0);
    expect(indexToPercent(106)).toBeCloseTo(6);
    expect(indexToPercent(97.5)).toBeCloseTo(-2.5);
  });

  test("ghi phần trăm kiểu Việt Nam: dấu phẩy thập phân, luôn có dấu", () => {
    expect(formatPercent(6)).toBe("+6,0%");
    expect(formatPercent(-2.345)).toBe("−2,3%");
    expect(formatPercent(0)).toBe("0,0%");
  });
});

describe("câu tóm tắt bằng lời thường", () => {
  test("ghi rõ khoảng thời gian, khu vực, chiều tăng và nói đây là giá rao bán", () => {
    const s = summarySentence({
      change: 6,
      fromWeek: "2025-06-02",
      toWeek: "2025-09-22",
      area: "toàn quốc",
    });
    expect(s).toBe(
      "Từ 02/06/2025 đến 22/09/2025, giá rao bán của cùng một kiểu nhà trên toàn quốc tăng khoảng 6,0%.",
    );
  });

  test("quận thì dùng chữ ở", () => {
    const s = summarySentence({
      change: 2,
      fromWeek: "2025-06-02",
      toWeek: "2025-09-22",
      area: "Quận 7",
    });
    expect(s).toContain("cùng một kiểu nhà ở Quận 7 tăng");
  });

  test("giá giảm thì nói giảm, không ghi dấu âm trong câu", () => {
    const s = summarySentence({
      change: -3.2,
      fromWeek: "2025-06-02",
      toWeek: "2025-09-22",
      area: "Quận 7",
    });
    expect(s).toContain("giảm khoảng 3,2%");
    expect(s).not.toContain("−");
  });

  test("thay đổi dưới 0,5% thì nói gần như không đổi", () => {
    const s = summarySentence({
      change: 0.3,
      fromWeek: "2025-06-02",
      toWeek: "2025-09-22",
      area: "Quận 7",
    });
    expect(s).toContain("gần như không đổi");
  });
});

describe("ngày tháng", () => {
  test("ghi ngày đủ năm", () => {
    expect(fullWeek("2025-09-22")).toBe("22/09/2025");
  });
});

describe("mức ổn định từ độ lên xuống mỗi tuần", () => {
  test("chia ba mức biến động, không dùng chữ dễ hiểu nhầm là độ tin cậy", () => {
    expect(stability(1.5).label).toBe("Ít biến động");
    expect(stability(2.4).label).toBe("Biến động vừa");
    expect(stability(3.9).label).toBe("Biến động mạnh");
    for (const v of [1.5, 2.4, 3.9]) expect(stability(v).label).not.toMatch(/ổn định|tin cậy/i);
    expect(stability(2.9).hint).toBe("Giá lên xuống trung bình khoảng 2,9% mỗi tuần");
  });
});

describe("thay đổi theo tuần cho tooltip", () => {
  test("so với tuần đầu và so với tuần liền trước", () => {
    const w = weekChanges([100, 102, 101.5]);
    expect(w[0]).toEqual({ vsBase: 0, vsPrev: null });
    expect(w[1].vsBase).toBeCloseTo(2);
    expect(w[1].vsPrev).toBeCloseTo(2);
    // 101,5 so với 102 là giảm khoảng 0,49% (tính theo tỉ lệ, không trừ điểm).
    expect(w[2].vsPrev).toBeCloseTo(-0.49, 2);
  });
});

describe("quy đổi giá trị căn nhà theo chỉ số", () => {
  test("5 tỷ, tăng 11,8% thì thành 5,59 tỷ, chênh 590 triệu", () => {
    const r = convertValue(5, 11.8);
    expect(r.after).toBeCloseTo(5.59);
    expect(formatTy(r.after)).toBe("5,59 tỷ");
    expect(formatTy(r.delta, true)).toBe("+590 triệu");
  });

  test("giảm giá thì chênh lệch âm, ghi bằng dấu trừ thật", () => {
    const r = convertValue(3, -2.4);
    expect(formatTy(r.delta, true)).toBe("−72 triệu");
  });

  test("số tiền dưới 1 tỷ ghi bằng triệu", () => {
    expect(formatTy(0.8)).toBe("800 triệu");
  });
});

const areas = [
  { name: "Quận Ba Đình", change: 12 },
  { name: "Quận Hai Bà Trưng", change: 11.8 },
  { name: "Quận 7", change: -0.3 },
  { name: "Quận Tân Bình", change: -2.4 },
];

describe("bức tranh chung các khu vực", () => {
  test("đếm số khu vực tăng, giảm và chỉ ra khu tăng, giảm nhiều nhất", () => {
    const o = marketOverview(areas);
    expect(o).toMatchObject({ total: 4, up: 2, down: 2 });
    expect(o?.top).toEqual({ name: "Quận Ba Đình", change: 12 });
    expect(o?.bottom).toEqual({ name: "Quận Tân Bình", change: -2.4 });
  });

  test("có khu vực giảm thì ô cuối ghi 'Giảm nhiều nhất'", () => {
    expect(marketOverview(areas)?.bottomLabel).toBe("Giảm nhiều nhất");
  });

  test("không khu vực nào giảm thì ô cuối ghi 'Tăng ít nhất', không ghi sai là giảm", () => {
    const o = marketOverview([
      { name: "A", change: 5 },
      { name: "B", change: 1.2 },
    ]);
    expect(o?.bottomLabel).toBe("Tăng ít nhất");
  });

  test("không có khu vực nào thì trả về null", () => {
    expect(marketOverview([])).toBeNull();
  });
});

describe("điểm đáng chú ý sinh theo quy tắc", () => {
  test("quận: nêu thứ hạng, mức biến động và số tin", () => {
    const list = insights({
      area: "Quận Hai Bà Trưng",
      change: 11.8,
      rank: 2,
      total: 20,
      weeklyVolatility: 3.7,
      n: 12962,
    });
    expect(list.map((x) => x.title)).toEqual([
      "Giá rao tăng 11,8% trong kỳ",
      "Đứng thứ 2/20 khu vực về mức tăng",
      "Giá rao biến động mạnh giữa các tuần",
      "12.962 tin dùng để tính",
    ]);
  });

  test("toàn quốc: không có thứ hạng; giá đi ngang thì nói gần như không đổi", () => {
    const list = insights({ area: "toàn quốc", change: 0.2, weeklyVolatility: 1.2, n: 637598 });
    expect(list[0].title).toBe("Giá rao gần như không đổi trong kỳ");
    expect(list.some((x) => x.title.startsWith("Đứng thứ"))).toBe(false);
    expect(list.some((x) => x.title.includes("ít biến động"))).toBe(true);
  });
});
