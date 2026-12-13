import type { VoiceError } from "./useGeminiLive";

/**
 * Số liệu một phiên KiGi, gửi về máy chủ một lần khi phiên kết thúc để quản trị viên theo dõi hạn
 * mức Gemini. Không có nội dung lời nói.
 */
export interface SessionStats {
  /** Lúc phiên Gemini mở (Date.now()); null khi chưa kịp mở. */
  startedAt: number | null;
  turns: number;
  toolCalls: number;
  tokens: number;
}

export const emptyStats = (): SessionStats => ({
  startedAt: null,
  turns: 0,
  toolCalls: 0,
  tokens: 0,
});

/**
 * Gemini Live gửi `usageMetadata` kèm mỗi lượt trả lời, và `totalTokenCount` là số của RIÊNG lượt
 * đó (mỗi lượt tính lại toàn bộ ngữ cảnh) — không luỹ kế. Kiểm chứng ngày 13/12/2026 bằng bộ đánh
 * giá eval/kigi: token chữ qua các lượt chỉ tăng vài chục (1028 → 1062 → 1160…), trong khi lời
 * dặn đã chiếm khoảng 1000 token. Vì vậy tổng của phiên là CỘNG các lượt.
 */
export const addUsage = (s: SessionStats, totalTokenCount: number | undefined): SessionStats =>
  totalTokenCount === undefined ? s : { ...s, tokens: s.tokens + totalTokenCount };

export interface SessionReport {
  durationSeconds: number;
  turns: number;
  toolCalls: number;
  totalTokens: number;
  error: string | null;
}

export const sessionReport = (
  s: SessionStats,
  nowMs: number,
  error: VoiceError | null,
): SessionReport => ({
  durationSeconds: s.startedAt === null ? 0 : Math.max(0, Math.round((nowMs - s.startedAt) / 1000)),
  turns: s.turns,
  toolCalls: s.toolCalls,
  totalTokens: s.tokens,
  error,
});
