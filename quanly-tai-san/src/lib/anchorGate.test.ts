import { expect, test } from "vitest";
import { createAnchorGate } from "./anchorGate";

const benThanh = { text: "chợ Bến Thành", travelMinutes: 15 };
const quan3 = { text: "Quận 3", travelMinutes: null };

test("bản đồ chưa sẵn sàng → giữ điểm neo lại, không bỏ qua", () => {
  const gate = createAnchorGate<typeof benThanh>();
  expect(gate.offer(benThanh, null)).toEqual({ kind: "defer" });
  // Bản đồ GL sẵn sàng ngay sau đó: điểm neo đã giữ được áp.
  expect(gate.engineReady("gl")).toEqual({ kind: "apply", anchor: benThanh });
});

test("điểm neo chỉ được áp một lần", () => {
  const gate = createAnchorGate<typeof benThanh>();
  gate.offer(benThanh, null);
  gate.engineReady("gl");
  expect(gate.engineReady("gl")).toBeNull();
});

test("bản đồ GL đã sẵn sàng → áp ngay", () => {
  const gate = createAnchorGate<typeof benThanh>();
  expect(gate.offer(benThanh, "gl")).toEqual({ kind: "apply", anchor: benThanh });
  expect(gate.engineReady("gl")).toBeNull();
});

test("bản đồ dự phòng Leaflet → báo chưa hỗ trợ", () => {
  const gate = createAnchorGate<typeof benThanh>();
  expect(gate.offer(benThanh, "leaflet")).toEqual({ kind: "unsupported", anchor: benThanh });
  gate.offer(benThanh, null);
  expect(gate.engineReady("leaflet")).toEqual({ kind: "unsupported", anchor: benThanh });
});

test("điểm neo mới thay điểm neo đang chờ", () => {
  const gate = createAnchorGate<{ text: string; travelMinutes: number | null }>();
  gate.offer(benThanh, null);
  gate.offer(quan3, null);
  expect(gate.engineReady("gl")).toEqual({ kind: "apply", anchor: quan3 });
});

test("lượt sau bỏ điểm neo → huỷ điểm neo đang chờ", () => {
  const gate = createAnchorGate<typeof benThanh>();
  gate.offer(benThanh, null);
  expect(gate.offer(null, null)).toEqual({ kind: "clear" });
  expect(gate.engineReady("gl")).toBeNull();
});
