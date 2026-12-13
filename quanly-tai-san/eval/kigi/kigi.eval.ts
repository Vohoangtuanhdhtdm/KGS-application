/**
 * Bộ đánh giá hội thoại KiGi — chạy tay, tốn hạn mức Gemini miễn phí.
 *
 * Mỗi câu người dùng được đọc thành giọng (Gemini TTS, có bộ nhớ đệm trên đĩa), đổi về PCM 16 kHz
 * rồi phát vào Gemini Live qua ĐÚNG đường của trình duyệt: token tạm từ /api/voice/session (khoá
 * cứng lời dặn + công cụ), activityStart → khung 100 ms theo thời gian thực → 1,2 giây lặng →
 * activityEnd. Công cụ chạy đúng runCapNhatNhuCau của ứng dụng, gọi API thật.
 *
 *   KIGI_OUT=<thư mục kết quả> npx vitest run -c eval/kigi/vitest.config.ts
 *   KIGI_ONLY=s01-tro-govap,s04-khong-co-can   (tuỳ chọn)
 */
/* eslint-disable @typescript-eslint/no-explicit-any -- công cụ đánh giá, đọc JSON tuỳ ý */
import { test } from "vitest";
import { createHash } from "node:crypto";
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";
import { GoogleGenAI, Modality, type LiveServerMessage, type Session } from "@google/genai";
import type { AssistantResult } from "@/lib/api/assistant";
import {
  moKetQua,
  runCapNhatNhuCau,
  type KiGiToolPayload,
  type KiGiTurn,
} from "@/lib/voice/kigiTools";
import { SCENARIOS, type Scenario, type Turn } from "./scenarios";

process.env.NODE_TLS_REJECT_UNAUTHORIZED = "0";
const HERE = fileURLToPath(new URL(".", import.meta.url));
const API = process.env.KIGI_API ?? "https://localhost:7129/api";
const OUT = process.env.KIGI_OUT ?? path.join(HERE, "out");
const CACHE = process.env.KIGI_CACHE ?? path.join(OUT, "tts-cache");
const ONLY = process.env.KIGI_ONLY?.split(",").filter(Boolean);
const TTS_MODEL = process.env.KIGI_TTS ?? "gemini-3.8-flash-tts";
const TTS_VOICE = process.env.KIGI_TTS_VOICE ?? "Puck";
const KEY: string = JSON.parse(
  fs
    .readFileSync(path.join(HERE, "../../../kgs-api/kgs-api/appsettings.Development.json"), "utf8")
    .replace(/^\uFEFF/, ""),
).Gemini.ApiKey;

const sleep = (ms: number) => new Promise((r) => setTimeout(r, ms));
const fold = (s: string) =>
  s.normalize("NFD").replace(/[̀-ͯ]/g, "").replace(/đ/g, "d").replace(/Đ/g, "D").toLowerCase();

function toQuery(params: Record<string, unknown>) {
  const sp = new URLSearchParams();
  for (const [k, v] of Object.entries(params)) {
    if (v === null || v === undefined || v === "") continue;
    if (Array.isArray(v)) v.forEach((i) => sp.append(k, String(i)));
    else sp.set(k, String(v));
  }
  return `?${sp}`;
}
async function api<T>(p: string, body?: unknown): Promise<T> {
  const res = await fetch(API + p, {
    method: body === undefined ? "GET" : "POST",
    headers: { "Content-Type": "application/json" },
    body: body === undefined ? undefined : JSON.stringify(body),
  });
  if (!res.ok) throw new Error(`${p} → ${res.status} ${await res.text()}`);
  return (await res.json()) as T;
}
const searchIntent = (message: string, prev: AssistantResult | null) =>
  api<AssistantResult>("/assistant/search-intent", {
    message,
    current: prev?.criteria ?? null,
    currentPreferences: prev?.preferences ?? null,
    currentAnchor: prev?.anchor ?? null,
  });
const count = (f: Record<string, unknown>) =>
  api<{ totalCount: number }>(`/listings/search${toQuery({ ...f, page: 1 })}`).then(
    (p) => p.totalCount,
  );

// ---------- Giọng người dùng ----------
const TTS_MODELS = [
  TTS_MODEL,
  "gemini-3.8-flash-tts",
  "gemini-3.8-flash-lite-tts",
  "gemini-3.1-flash-tts-preview",
  "gemini-2.5-flash-preview-tts",
];
const cacheFile = (m: string, text: string) =>
  path.join(CACHE, createHash("sha1").update(`${m}|${TTS_VOICE}|${text}`).digest("hex") + ".pcm");

async function tts(text: string): Promise<Int16Array> {
  fs.mkdirSync(CACHE, { recursive: true });
  const hit = TTS_MODELS.map((m) => cacheFile(m, text)).find((f) => fs.existsSync(f));
  let buf: Buffer;
  let rate = 24000;
  if (hit) buf = fs.readFileSync(hit);
  else {
    buf = Buffer.alloc(0);
    for (const m of [...new Set(TTS_MODELS)]) {
      const res = await fetch(
        `https://generativelanguage.googleapis.com/v1beta/models/${m}:generateContent`,
        {
          method: "POST",
          headers: { "Content-Type": "application/json", "x-goog-api-key": KEY },
          body: JSON.stringify({
            contents: [{ parts: [{ text }] }],
            generationConfig: {
              responseModalities: ["AUDIO"],
              speechConfig: { voiceConfig: { prebuiltVoiceConfig: { voiceName: TTS_VOICE } } },
            },
          }),
        },
      );
      if (res.status === 429 || res.status === 404) continue;
      if (!res.ok) throw new Error(`TTS ${m} ${res.status} ${(await res.text()).slice(0, 300)}`);
      const j = await res.json();
      const b64 = j.candidates?.[0]?.content?.parts?.find((p: any) => p.inlineData)?.inlineData
        ?.data;
      if (!b64) continue;
      buf = Buffer.from(b64, "base64");
      fs.writeFileSync(cacheFile(m, text), buf);
      break;
    }
    if (!buf.length) throw new Error("TTS: mọi mô hình đọc giọng đều hết hạn mức");
  }
  // Có mô hình trả WAV: bỏ phần đầu, đọc tần số lấy mẫu.
  if (buf.subarray(0, 4).toString() === "RIFF") {
    rate = buf.readUInt32LE(24);
    let o = 12;
    while (o + 8 <= buf.length && buf.subarray(o, o + 4).toString() !== "data")
      o += 8 + buf.readUInt32LE(o + 4);
    buf = buf.subarray(o + 8);
  }
  // PCM → 16 kHz, nội suy tuyến tính.
  const src = new Int16Array(
    buf.buffer.slice(buf.byteOffset, buf.byteOffset + (buf.byteLength & ~1)),
  );
  const n = Math.floor((src.length * 16000) / rate);
  const out = new Int16Array(n);
  for (let i = 0; i < n; i++) {
    const x = (i * rate) / 16000,
      k = Math.floor(x),
      t = x - k;
    out[i] = Math.round(src[k] * (1 - t) + (src[Math.min(k + 1, src.length - 1)] ?? 0) * t);
  }
  return out;
}

// ---------- Một phiên ----------
interface ToolLog {
  name: string;
  args: Record<string, unknown>;
  payload: unknown;
  criteria?: unknown;
  atMs: number;
}
interface TurnLog {
  input: string;
  heard: string;
  reply: string;
  tools: ToolLog[];
  firstAudioMs: number | null;
  firstToolMs: number | null;
  doneMs: number | null;
  audioSec: number;
  checks: Record<string, boolean | string>;
}

async function runScenario(sc: Scenario) {
  const { token, model } = await api<{ token: string; model: string }>("/voice/session", {});
  const ai = new GoogleGenAI({ apiKey: token, httpOptions: { apiVersion: "v1beta" } });
  let last: AssistantResult | null = null;
  let cur: TurnLog | null = null;
  let t0 = 0;
  let pendingTools = 0;
  let resolveTurn: (() => void) | null = null;
  let graceTimer: ReturnType<typeof setTimeout> | undefined;
  let closed = "";

  const finishSoon = () => {
    clearTimeout(graceTimer);
    graceTimer = setTimeout(() => {
      if (pendingTools === 0 && resolveTurn) {
        if (cur) cur.doneMs = Date.now() - t0;
        resolveTurn();
        resolveTurn = null;
      }
    }, 2500);
  };

  let lastTurn: KiGiTurn | null = null;
  const onTool = async (name: string, args: Record<string, unknown>) => {
    if (name === "mo_ket_qua") {
      const m = moKetQua(lastTurn);
      if (m.open) last = m.open;
      return m.response;
    }
    const r = await runCapNhatNhuCau(String(args.mo_ta ?? ""), last, {
      searchIntent,
      count: (f) => count(f as Record<string, unknown>),
    });
    if ("loi" in r) return r;
    last = r.result;
    lastTurn = r;
    return r.payload as unknown as Record<string, unknown>;
  };
  const onMessage = async (m: LiveServerMessage) => {
    if (!cur) return;
    if (m.toolCall?.functionCalls?.length) {
      clearTimeout(graceTimer);
      pendingTools++;
      for (const fc of m.toolCall.functionCalls) {
        const at = Date.now() - t0;
        cur.firstToolMs ??= at;
        const args = (fc.args ?? {}) as Record<string, unknown>;
        let response: Record<string, unknown>;
        try {
          response = await onTool(fc.name ?? "", args);
        } catch (e) {
          response = { loi: "Chưa xử lý được câu này" };
        }
        cur.tools.push({
          name: fc.name ?? "",
          args,
          payload: response,
          criteria: last?.criteria,
          atMs: at,
        });
        session.sendToolResponse({ functionResponses: [{ id: fc.id, name: fc.name, response }] });
      }
      pendingTools--;
    }
    const sc2 = m.serverContent;
    if (!sc2) return;
    if (sc2.inputTranscription?.text) cur.heard += sc2.inputTranscription.text;
    if (sc2.outputTranscription?.text) cur.reply += sc2.outputTranscription.text;
    for (const p of sc2.modelTurn?.parts ?? []) {
      if (p.inlineData?.data) {
        cur.firstAudioMs ??= Date.now() - t0;
        cur.audioSec += Buffer.from(p.inlineData.data, "base64").length / 2 / 24000;
        clearTimeout(graceTimer);
      }
    }
    if (sc2.turnComplete) finishSoon();
  };

  const session: Session = await ai.live.connect({
    model,
    config: { responseModalities: [Modality.AUDIO] },
    callbacks: {
      onmessage: (m) => void onMessage(m),
      onerror: (e) => {
        closed = `error ${String((e as any)?.message ?? e)}`;
      },
      onclose: (e) => {
        closed = `close ${e.code} ${e.reason}`;
        resolveTurn?.();
      },
    },
  });

  const wait = (ms: number) =>
    new Promise<void>((res) => {
      resolveTurn = res;
      setTimeout(() => {
        if (resolveTurn === res) {
          resolveTurn = null;
          res();
        }
      }, ms);
    });
  const newTurn = (input: string): TurnLog => ({
    input,
    heard: "",
    reply: "",
    tools: [],
    firstAudioMs: null,
    firstToolMs: null,
    doneMs: null,
    audioSec: 0,
    checks: {},
  });

  const logs: TurnLog[] = [];
  // Lời chào
  cur = newTurn("(Bắt đầu phiên.)");
  t0 = Date.now();
  session.sendClientContent({ turns: "(Bắt đầu phiên.)", turnComplete: true });
  await wait(20_000);
  logs.push(cur);

  for (const turn of sc.turns) {
    cur = newTurn(turn.say ?? turn.system ?? "");
    if (turn.system) {
      t0 = Date.now();
      session.sendClientContent({ turns: turn.system, turnComplete: true });
    } else {
      const pcm = await tts(turn.say!);
      session.sendRealtimeInput({ activityStart: {} });
      const frame = 1600;
      const silence = new Int16Array(frame * 12);
      const all = new Int16Array(pcm.length + silence.length);
      all.set(pcm);
      for (let i = 0; i < all.length; i += frame) {
        const f = all.subarray(i, i + frame);
        session.sendRealtimeInput({
          audio: {
            data: Buffer.from(f.buffer, f.byteOffset, f.byteLength).toString("base64"),
            mimeType: "audio/pcm;rate=16000",
          },
        });
        await sleep(100);
      }
      t0 = Date.now();
      session.sendRealtimeInput({ activityEnd: {} });
    }
    await wait(30_000);
    grade(turn, cur);
    logs.push(cur);
    // Để KiGi "nói xong" trước lượt sau, như người dùng thật chờ nghe.
    await sleep(Math.min(cur.audioSec, 8) * 300);
    if (closed) break;
  }
  try {
    session.close();
  } catch {
    /* */
  }
  return { id: sc.id, title: sc.title, model, closed, turns: logs };
}

function grade(t: Turn, l: TurnLog) {
  const names = l.tools.map((x) => x.name);
  if (t.tool === "none") l.checks.tool = names.length === 0;
  else if (t.tool === "cap_nhat_roi_mo")
    l.checks.tool = names.includes("cap_nhat_nhu_cau")
      ? names.includes("mo_ket_qua")
        ? true
        : "chỉ cập nhật"
      : false;
  else if (t.tool) l.checks.tool = names.includes(t.tool);
  const cap = l.tools.filter((x) => x.name === "cap_nhat_nhu_cau");
  if (t.moTa) {
    const moTa = fold(cap.map((x) => String(x.args.mo_ta ?? "")).join(" | "));
    l.checks.moTa = t.moTa.every((w) => moTa.includes(fold(w)));
  }
  if (t.criteria) {
    const c = cap.at(-1)?.criteria as any;
    l.checks.criteria = !!c && t.criteria(c);
  }
  const lastPayload = cap.at(-1)?.payload as KiGiToolPayload | undefined;
  if (lastPayload && typeof lastPayload.so_can === "number") {
    const n = lastPayload.so_can;
    const words = ["không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín", "mười"];
    const said =
      new RegExp(`(^|\\D)${n}(\\D|$)`).test(l.reply) ||
      (n <= 10 && new RegExp(`(^|\\s)${words[n]}\\s`, "i").test(l.reply));
    l.checks.soCan = n === 0 ? "0 căn" : said ? true : `không thấy số ${n}`;
  }
  l.checks.replied = l.reply.trim().length > 0;
  if (/\b(the|and|you|okay|sorry|let me|here|results?)\b/i.test(l.reply)) l.checks.english = true;
}

test("KiGi — hội thoại có kịch bản", async () => {
  fs.mkdirSync(OUT, { recursive: true });
  const list = SCENARIOS.filter((s) => !ONLY || ONLY.includes(s.id));
  const results = [];
  for (const sc of list) {
    process.stdout.write(`▶ ${sc.id}\n`);
    try {
      results.push(await runScenario(sc));
    } catch (e) {
      results.push({ id: sc.id, title: sc.title, error: String(e) });
    }
    fs.writeFileSync(path.join(OUT, "results.json"), JSON.stringify(results, null, 2));
    await sleep(3000);
  }
  // Bản đọc nhanh
  const md: string[] = [];
  for (const r of results as any[]) {
    md.push(
      `## ${r.id} — ${r.title}${r.error ? `\n**LỖI:** ${r.error}` : ""}${r.closed ? `\n_đóng: ${r.closed}_` : ""}`,
    );
    for (const t of r.turns ?? []) {
      md.push(`- **Bạn:** ${t.input}${t.heard ? `  \n  _(nghe được: ${t.heard.trim()})_` : ""}`);
      for (const x of t.tools)
        md.push(`  - 🔧 \`${x.name}\` ${JSON.stringify(x.args)} → ${JSON.stringify(x.payload)}`);
      md.push(
        `  - **KiGi:** ${t.reply.trim() || "(im lặng)"}  \n    ⏱ âm thanh đầu ${t.firstAudioMs ?? "-"} ms · công cụ ${t.firstToolMs ?? "-"} ms · xong ${t.doneMs ?? "-"} ms · nói ${t.audioSec.toFixed(1)} s · ${JSON.stringify(t.checks)}`,
      );
    }
  }
  fs.writeFileSync(path.join(OUT, "results.md"), md.join("\n") + "\n");
});
