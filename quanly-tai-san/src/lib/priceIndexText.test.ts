import { describe, expect, test } from "vitest";
import {
  exampleSentence,
  formatPercent,
  fullWeek,
  indexToPercent,
  stability,
  summarySentence,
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

describe("ví dụ quy ra tiền", () => {
  test("căn rao 3 tỷ, giá tăng 6% thì rao khoảng 3,18 tỷ", () => {
    expect(exampleSentence(6, "2025-06-02", "2025-09-22")).toBe(
      "Ví dụ: một căn rao 3 tỷ vào tuần 02/06/2025 thì tới tuần 22/09/2025, căn tương tự được rao khoảng 3,18 tỷ.",
    );
  });

  test("ghi ngày đủ năm", () => {
    expect(fullWeek("2025-09-22")).toBe("22/09/2025");
  });
});

describe("mức ổn định từ độ lên xuống mỗi tuần", () => {
  test("chia ba mức và kèm giải thích bằng phần trăm", () => {
    expect(stability(1.5).label).toBe("Ổn định");
    expect(stability(2.4).label).toBe("Trung bình");
    expect(stability(3.9).label).toBe("Dao động mạnh");
    expect(stability(2.9).hint).toBe("Giá lên xuống trung bình khoảng 2,9% mỗi tuần");
  });
});
