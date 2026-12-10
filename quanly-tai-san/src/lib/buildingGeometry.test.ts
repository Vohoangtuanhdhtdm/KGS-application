import { expect, test } from "vitest";
import type { BuildingUnit, LngLat } from "@/lib/api/buildingModel";
import {
  buildCells,
  centroid,
  makeProjection,
  rectangleFootprint,
  subdivide,
} from "./buildingGeometry";

// Toà văn phòng Lê Thánh Tôn trong dữ liệu mẫu: khung 30 × 20 m xoay -12°, 12 tầng, mỗi tầng
// từ tầng 2 có hai sàn (A, B). Đây là toà trong ảnh lỗi "khối xanh tràn ra ngoài toà nhà".
const footprint = rectangleFootprint([106.703, 10.7769], 30, 20, -12);
const units: BuildingUnit[] = [
  { id: "sanh", name: "Sảnh lễ tân", floor: 1, area: 200, status: 2, listing: null },
  ...Array.from({ length: 11 }, (_, i) => i + 2).flatMap((f) => [
    { id: `${f}a`, name: `Sàn ${f}A`, floor: f, area: 140, status: 1 as const, listing: null },
    { id: `${f}b`, name: `Sàn ${f}B`, floor: f, area: 110, status: 3 as const, listing: null },
  ]),
];

const proj = makeProjection(centroid(footprint));
const dist = (a: LngLat, b: LngLat) => {
  const [x1, y1] = proj.toXY(a);
  const [x2, y2] = proj.toXY(b);
  return Math.hypot(x2 - x1, y2 - y1);
};

/** Cạnh dài 0 làm phép bo mép khối (fill-extrusion-edge-radius) của Mapbox kéo một đỉnh ra xa. */
function shortestEdge(ring: LngLat[]): number {
  let min = Infinity;
  for (let i = 0; i < ring.length - 1; i++) min = Math.min(min, dist(ring[i], ring[i + 1]));
  return min;
}

test("ô chia mặt bằng là vòng mở, không có đỉnh lặp liền nhau", () => {
  for (const n of [1, 2, 3, 4, 5, 6]) {
    for (const cell of subdivide(footprint, n)) {
      if (cell.length === 0) continue;
      expect(shortestEdge([...cell, cell[0]]), `n=${n}`).toBeGreaterThan(0.01);
    }
  }
});

test("khối căn GeoJSON không có cạnh dài 0 và nằm gọn trong khung toà nhà", () => {
  const cells = buildCells({ footprint, floors: 12, floorHeightMeters: 3.8, units });
  const fp = footprint.map(proj.toXY);
  const minX = Math.min(...fp.map((p) => p[0])) - 0.01;
  const maxX = Math.max(...fp.map((p) => p[0])) + 0.01;
  const minY = Math.min(...fp.map((p) => p[1])) - 0.01;
  const maxY = Math.max(...fp.map((p) => p[1])) + 0.01;
  for (const f of cells.features) {
    const ring = f.geometry.coordinates[0] as LngLat[];
    expect(ring[0]).toEqual(ring[ring.length - 1]);
    expect(shortestEdge(ring), f.properties.name).toBeGreaterThan(0.01);
    for (const p of ring) {
      const [x, y] = proj.toXY(p);
      expect(x).toBeGreaterThanOrEqual(minX);
      expect(x).toBeLessThanOrEqual(maxX);
      expect(y).toBeGreaterThanOrEqual(minY);
      expect(y).toBeLessThanOrEqual(maxY);
    }
  }
});
