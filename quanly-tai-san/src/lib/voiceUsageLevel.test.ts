import { describe, expect, it } from "vitest";
import { formatTokens, hasLimit, usageLevel } from "./voiceUsageLevel";

describe("usageLevel", () => {
  it("dưới 80% giới hạn là bình thường", () => expect(usageLevel(79, 100)).toBe("ok"));
  it("từ 80% là cảnh báo", () => expect(usageLevel(80, 100)).toBe("warn"));
  it("từ 100% là vượt", () => expect(usageLevel(100, 100)).toBe("over"));
  it("không cấu hình giới hạn thì không so", () => {
    expect(usageLevel(5, null)).toBeNull();
    expect(usageLevel(5, undefined)).toBeNull();
  });
  it("giới hạn 0 hoặc âm coi như không cấu hình, không chia cho 0", () => {
    expect(usageLevel(5, 0)).toBeNull();
    expect(usageLevel(5, -1)).toBeNull();
  });
});

describe("formatTokens", () => {
  it("dưới một nghìn giữ nguyên", () => expect(formatTokens(950)).toBe("950"));
  it("hàng nghìn làm tròn", () => expect(formatTokens(210_400)).toBe("210 nghìn"));
  it("hàng triệu một chữ số thập phân", () => expect(formatTokens(1_250_000)).toBe("1,3 triệu"));
});

describe("hasLimit", () => {
  // Trả boolean thật: dùng trong JSX `cond && <p/>`, số 0 sẽ bị React in ra màn hình.
  it("chỉ đúng khi giới hạn dương", () => {
    expect(hasLimit(40)).toBe(true);
    expect(hasLimit(0)).toBe(false);
    expect(hasLimit(-1)).toBe(false);
    expect(hasLimit(null)).toBe(false);
    expect(hasLimit(undefined)).toBe(false);
  });
});
