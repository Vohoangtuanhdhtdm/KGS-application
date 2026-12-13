import { describe, expect, it } from "vitest";
import { addUsage, emptyStats, sessionReport, type SessionStats } from "./usage";

const stats = (s: Partial<SessionStats> = {}): SessionStats => ({ ...emptyStats(), ...s });

describe("addUsage", () => {
  it("cộng dồn token của từng lượt — Gemini Live báo số theo lượt, không luỹ kế", () => {
    expect(addUsage(addUsage(stats(), 100), 250).tokens).toBe(350);
  });

  it("không có số token thì giữ nguyên", () => {
    expect(addUsage(stats({ tokens: 40 }), undefined).tokens).toBe(40);
  });
});

describe("sessionReport", () => {
  it("làm tròn thời lượng ra giây", () => {
    const r = sessionReport(
      stats({ startedAt: 1_000, turns: 3, toolCalls: 2, tokens: 900 }),
      62_400,
      null,
    );
    expect(r).toEqual({
      durationSeconds: 61,
      turns: 3,
      toolCalls: 2,
      totalTokens: 900,
      error: null,
    });
  });

  it("phiên chưa kịp mở thì thời lượng 0", () => {
    expect(sessionReport(stats(), 62_400, "network").durationSeconds).toBe(0);
  });

  it("giữ nguyên mã lỗi", () => {
    expect(sessionReport(stats({ startedAt: 0 }), 1_000, "quota").error).toBe("quota");
  });
});
