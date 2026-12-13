import { fileURLToPath } from "node:url";
import { defineConfig } from "vitest/config";

// Bộ đánh giá KiGi: gọi Gemini Live và API thật, chạy tay — không nằm trong bộ test thường.
export default defineConfig({
  resolve: { alias: { "@": fileURLToPath(new URL("../../src", import.meta.url)) } },
  test: {
    environment: "node",
    root: fileURLToPath(new URL(".", import.meta.url)),
    include: ["*.eval.ts"],
    testTimeout: 30 * 60_000,
    hookTimeout: 60_000,
  },
});
