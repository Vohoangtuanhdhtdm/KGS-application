import type { MapEngine } from "./mapEngine";

// Điểm neo của trợ lý ("15 phút tới chợ Bến Thành") chỉ áp được trên bản đồ Mapbox GL. Lúc mở
// trang, câu hỏi từ trang chủ hoặc lượt bàn giao từ KiGi có thể tới TRƯỚC khi bản đồ biết mình
// chạy GL hay Leaflet. Khi đó giữ điểm neo lại và áp ngay khi bản đồ sẵn sàng, thay vì bỏ qua.
export type AnchorAction<A> =
  | { kind: "apply"; anchor: A }
  | { kind: "unsupported"; anchor: A }
  | { kind: "defer" }
  | { kind: "clear" };

export function createAnchorGate<A>() {
  let pending: A | null = null;
  const decide = (anchor: A, engine: MapEngine): AnchorAction<A> =>
    engine === "gl" ? { kind: "apply", anchor } : { kind: "unsupported", anchor };

  return {
    // Trợ lý vừa trả điểm neo (hoặc bỏ điểm neo) với bản đồ đang ở trạng thái `engine`.
    offer(anchor: A | null, engine: MapEngine | null): AnchorAction<A> {
      if (anchor == null) {
        pending = null;
        return { kind: "clear" };
      }
      if (engine == null) {
        pending = anchor;
        return { kind: "defer" };
      }
      pending = null;
      return decide(anchor, engine);
    },
    // Bản đồ vừa biết mình chạy GL hay Leaflet: trả điểm neo đang chờ (nếu có), mỗi điểm một lần.
    engineReady(engine: MapEngine): AnchorAction<A> | null {
      if (pending == null) return null;
      const anchor = pending;
      pending = null;
      return decide(anchor, engine);
    },
  };
}
