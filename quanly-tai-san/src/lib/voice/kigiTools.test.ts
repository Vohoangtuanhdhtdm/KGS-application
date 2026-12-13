import { describe, expect, test } from "vitest";
import type { AssistantResult } from "@/lib/api/assistant";
import type { PublicListingFilters } from "@/lib/api/listings";
import type { SavedSearchCriteria } from "@/lib/api/savedSearches";
import { describeDemand } from "@/lib/demandSummary";
import {
  buildToolPayload,
  criteriaToFilters,
  missingInfo,
  moKetQua,
  runCapNhatNhuCau,
  type KiGiDeps,
} from "./kigiTools";

const result = (
  criteria: SavedSearchCriteria,
  extra: Partial<AssistantResult> = {},
): AssistantResult => ({
  criteria,
  preferences: [],
  anchor: null,
  unrecognized: [],
  model: "test",
  latencyMs: 0,
  totalTokens: 0,
  ...extra,
});

describe("missingInfo", () => {
  test("thiếu hết thì trả đúng thứ tự ưu tiên", () =>
    expect(missingInfo({})).toEqual(["thuê hay mua", "khu vực", "ngân sách", "loại nhà"]));

  test("đủ thuê + quận + giá thì chỉ còn loại nhà", () =>
    expect(missingInfo({ type: 2, district: "Quận Bình Thạnh", priceMax: 4_000_000 })).toEqual([
      "loại nhà",
    ]));

  test("tổng chi phí cũng tính là ngân sách, toạ độ cũng tính là khu vực", () =>
    expect(missingInfo({ type: 2, latitude: 10.8, totalCostMax: 5e6, propertyTypes: [1] })).toEqual(
      [],
    ));
});

describe("criteriaToFilters", () => {
  test("bỏ null và mảng rỗng, đặt pageSize 1", () =>
    expect(
      criteriaToFilters({
        type: 2,
        district: null,
        priceMax: 4e6,
        amenities: [],
        petsAllowed: true,
      }),
    ).toEqual({ type: 2, priceMax: 4e6, petsAllowed: true, pageSize: 1 }));
});

describe("buildToolPayload", () => {
  test("điều kiện đã hiểu gồm mô tả bộ lọc và mong muốn mềm", () => {
    const r = result({ type: 2, district: "Quận Bình Thạnh" }, { preferences: ["yên tĩnh"] });
    const p = buildToolPayload(r, 14, null);
    expect(p.dieu_kien_da_hieu).toEqual([...describeDemand(r.criteria), "yên tĩnh"]);
    expect(p.so_can).toBe(14);
    expect(p.con_thieu).toEqual(["ngân sách", "loại nhà"]);
  });

  test('điểm neo bán kính ("gần chợ Bến Thành") cũng làm số căn thành ước tính và đủ khu vực', () => {
    const anchor = { text: "chợ Bến Thành", travelMinutes: null, travelMode: null, radiusKm: 3 };
    const p = buildToolPayload(
      result({ type: 2, priceMax: 4e6, propertyTypes: [1] }, { anchor }),
      120,
      null,
    );
    expect(p.uoc_tinh).toBe(true);
    expect(p.con_thieu).toEqual([]);
  });

  test("có điểm neo thời gian đi lại thì số căn là ước tính", () => {
    const anchor = { text: "Hàm Nghi", travelMinutes: 20, travelMode: "driving", radiusKm: null };
    expect(buildToolPayload(result({}, { anchor }), 5, null).uoc_tinh).toBe(true);
    expect(buildToolPayload(result({}), 5, null).uoc_tinh).toBe(false);
  });
});

describe("runCapNhatNhuCau", () => {
  const deps = (over: Partial<KiGiDeps> = {}): KiGiDeps => ({
    searchIntent: async () => result({ type: 2 }),
    count: async () => 3,
    ...over,
  });

  test("cộng dồn: lượt sau gửi kết quả lượt trước làm previous", async () => {
    const seen: (AssistantResult | null)[] = [];
    const d = deps({
      searchIntent: async (_m, prev) => {
        seen.push(prev);
        return result({ type: 2, district: prev ? "Quận 3" : null });
      },
    });
    const one = await runCapNhatNhuCau("thuê nhà", null, d);
    if ("loi" in one) throw new Error("không mong đợi lỗi");
    await runCapNhatNhuCau("ở quận 3", one.result, d);
    expect(seen).toEqual([null, one.result]);
  });

  test("0 căn thì gợi ý nới điều kiện đầu tiên có căn, kèm số đếm thật", async () => {
    const d = deps({
      searchIntent: async () => result({ type: 2, priceMax: 4e6, propertyTypes: [1] }),
      count: async (f: PublicListingFilters) => (f.priceMax == null ? 9 : 0),
    });
    const r = await runCapNhatNhuCau("dưới 4 triệu", null, d);
    if ("loi" in r) throw new Error("không mong đợi lỗi");
    expect(r.payload.so_can).toBe(0);
    const bo = describeDemand({ priceMax: 4e6 })[0];
    // Câu soạn sẵn để KiGi đọc nguyên văn: bài đánh giá giọng nói cho thấy mô hình từng đọc ngược
    // {bo, so_can} thành "có 9 căn với giá đến 4 triệu".
    expect(r.payload.goi_y_noi).toEqual({
      bo,
      so_can: 9,
      cau_noi: `Nếu bỏ điều kiện "${bo}" thì có 9 căn.`,
    });
    expect(r.relaxed?.criteria).toEqual({
      type: 2,
      priceMax: null,
      totalCostMax: null,
      propertyTypes: [1],
    });
  });

  test("0 căn vì diện tích thì gợi ý bỏ diện tích (sau giá)", async () => {
    const d = deps({
      searchIntent: async () =>
        result({ type: 1, district: "Huyện Bình Chánh", areaMin: 102, areaMax: 138 }),
      count: async (f: PublicListingFilters) => (f.areaMin == null ? 4 : 0),
    });
    const r = await runCapNhatNhuCau("đất 120 m2", null, d);
    if ("loi" in r) throw new Error("không mong đợi lỗi");
    expect(r.payload.goi_y_noi?.bo).toBe(describeDemand({ areaMin: 102, areaMax: 138 }).join(", "));
    expect(r.relaxed?.criteria.areaMin).toBeNull();
  });

  test("có căn thì không gợi ý nới", async () => {
    const r = await runCapNhatNhuCau("thuê", null, deps());
    if ("loi" in r) throw new Error("không mong đợi lỗi");
    expect(r.payload.goi_y_noi).toBeNull();
    expect(r.relaxed).toBeNull();
  });

  test("trợ lý lỗi (vd 429) thì trả loi, không ném", async () => {
    const r = await runCapNhatNhuCau(
      "thuê",
      null,
      deps({
        searchIntent: async () => {
          throw new Error("429");
        },
      }),
    );
    expect(r).toEqual({ loi: "Chưa xử lý được câu này" });
  });
});

describe("khu vực nói ra mà không lọc được", () => {
  // Bài đánh giá: "thuê trọ ở Phú Quốc" → khu vực bị bỏ, số đếm là cả nước (33), KiGi từng đọc
  // "có 33 căn ở Phú Quốc". Không trả số thì mô hình không có gì để đọc sai.
  const r = result({ type: 2, propertyTypes: [7] }, { unrecognized: ["Phú Quốc"] });

  test("không trả số căn", () => expect(buildToolPayload(r, 33, null).so_can).toBeNull());

  test("đã có khu vực thì vẫn trả số căn dù có điều khác chưa lọc được", () =>
    expect(
      buildToolPayload(
        result({ type: 2, district: "Quận 3" }, { unrecognized: ["view sông"] }),
        5,
        null,
      ).so_can,
    ).toBe(5));

  test("mo_ket_qua không mở, mời nói khu vực khác", () => {
    const m = moKetQua({ result: r, payload: buildToolPayload(r, 33, null), relaxed: null });
    expect(m.open).toBeNull();
    expect(String(m.response.loi)).toMatch(/khu vực/);
  });
});

describe("moKetQua", () => {
  const base = result({ type: 2, priceMax: 4e6 });
  const relaxed = result({ type: 2, priceMax: null });
  const payload = (so_can: number, goi: boolean) =>
    buildToolPayload(base, so_can, goi ? { bo: "Giá đến 4 triệu", so_can: 9 } : null);

  test("chưa nói điều kiện nào thì không mở", () =>
    expect(moKetQua(null)).toEqual({
      open: null,
      response: { loi: "Bạn chưa nói điều kiện nào" },
    }));

  test("có căn thì mở đúng bộ lọc hiện tại", () =>
    expect(moKetQua({ result: base, payload: payload(3, false), relaxed: null })).toEqual({
      open: base,
      response: { ok: true },
    }));

  test("0 căn nhưng có gợi ý nới: người dùng đồng ý xem thì mở bộ lọc đã nới và báo đã bỏ gì", () =>
    expect(moKetQua({ result: base, payload: payload(0, true), relaxed })).toEqual({
      open: relaxed,
      response: { ok: true, da_bo: "Giá đến 4 triệu", so_can: 9 },
    }));

  test("0 căn và không có gợi ý: không mở trang trống", () => {
    const r = moKetQua({ result: base, payload: payload(0, false), relaxed: null });
    expect(r.open).toBeNull();
    expect(r.response).toHaveProperty("loi");
  });
});
