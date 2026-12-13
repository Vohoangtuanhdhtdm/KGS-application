import type { AssistantResult } from "@/lib/api/assistant";
import type { PublicListingFilters } from "@/lib/api/listings";
import type { SavedSearchCriteria } from "@/lib/api/savedSearches";
import { describeDemand } from "@/lib/demandSummary";

/**
 * Công cụ của KiGi — phần "não" chạy ở trình duyệt khi Gemini gọi hàm.
 *
 * KiGi không tự trích bộ lọc: mọi câu nói đi qua đúng pipeline trợ lý gõ tay (search-intent, đã
 * đánh giá), rồi các hàm dưới đây biến kết quả thành thứ mô hình đọc lên được. "Còn thiếu gì" và
 * "nới điều kiện nào" tính bằng mã, có số đếm thật — không để mô hình đoán.
 */

export type MissingKey = "thuê hay mua" | "khu vực" | "ngân sách" | "loại nhà";

const has = (v: unknown) => v !== null && v !== undefined && v !== "";

/** Điều quan trọng còn thiếu, theo thứ tự KiGi nên hỏi. Có điểm neo ("gần chợ Bến Thành") là đã có
 *  khu vực — toạ độ của nó chỉ được tìm ở trang Tìm nhà, không nằm trong tiêu chí. */
export function missingInfo(c: SavedSearchCriteria, hasAnchor = false): MissingKey[] {
  const out: MissingKey[] = [];
  if (c.type !== 1 && c.type !== 2) out.push("thuê hay mua");
  if (!hasAnchor && ![c.city, c.district, c.newProvinceCode, c.newWardCode, c.latitude].some(has))
    out.push("khu vực");
  if (![c.priceMin, c.priceMax, c.totalCostMax].some(has)) out.push("ngân sách");
  if (!c.propertyTypes?.length) out.push("loại nhà");
  return out;
}

/** Tiêu chí (null = bỏ trống) → tham số tìm kiếm (bỏ hẳn trường). Chỉ cần tổng số nên pageSize 1. */
export function criteriaToFilters(c: SavedSearchCriteria): PublicListingFilters {
  const out: Record<string, unknown> = {};
  for (const [k, v] of Object.entries(c)) {
    if (v === null || v === undefined || v === "") continue;
    if (Array.isArray(v) && v.length === 0) continue;
    out[k] = v;
  }
  out.pageSize = 1;
  return out as PublicListingFilters;
}

/** Các cách nới khi 0 căn, theo thứ tự thử: giá trần → diện tích → loại hình → tiện nghi. */
export function relaxCandidates(
  c: SavedSearchCriteria,
): { bo: string; criteria: SavedSearchCriteria }[] {
  const out: { bo: string; criteria: SavedSearchCriteria }[] = [];
  if (has(c.priceMax) || has(c.totalCostMax)) {
    const removed = { priceMax: c.priceMax, totalCostMax: c.totalCostMax };
    out.push({
      bo: describeDemand(removed).join(", "),
      criteria: { ...c, priceMax: null, totalCostMax: null },
    });
  }
  if (has(c.areaMin) || has(c.areaMax))
    out.push({
      bo: describeDemand({ areaMin: c.areaMin, areaMax: c.areaMax }).join(", "),
      criteria: { ...c, areaMin: null, areaMax: null },
    });
  if (c.propertyTypes?.length)
    out.push({
      bo: describeDemand({ propertyTypes: c.propertyTypes }).join(", "),
      criteria: { ...c, propertyTypes: null },
    });
  if (c.amenities?.length)
    out.push({
      bo: describeDemand({ amenities: c.amenities }).join(", "),
      criteria: { ...c, amenities: null },
    });
  return out;
}

/** Kết quả công cụ trả cho Gemini — tên trường tiếng Việt, khớp lời dặn của KiGi. */
export interface KiGiToolPayload {
  dieu_kien_da_hieu: string[];
  chua_loc_duoc: string[];
  /** null khi người dùng có nói gì đó chưa lọc được mà bộ lọc vẫn không có khu vực (vd "Phú Quốc"):
   *  số đếm lúc đó là cả nước, mô hình từng đọc thành "có 33 căn ở Phú Quốc". */
  so_can: number | null;
  /** Có điểm neo (thời gian đi lại hoặc bán kính): số đếm chưa tính vùng quanh điểm neo — trang
   *  Tìm nhà mới tìm toạ độ của nó — nên KiGi phải nói "khoảng". */
  uoc_tinh: boolean;
  con_thieu: MissingKey[];
  /** Khi 0 căn: bỏ điều kiện nào thì có bao nhiêu căn. `cau_noi` là câu soạn sẵn để KiGi đọc
   *  nguyên văn — bài đánh giá giọng nói cho thấy mô hình từng đọc ngược {bo, so_can} thành
   *  "có 1 căn với giá đến 2,5 triệu". */
  goi_y_noi: { bo: string; so_can: number; cau_noi: string } | null;
}

export function buildToolPayload(
  r: AssistantResult,
  soCan: number,
  goiY: { bo: string; so_can: number } | null,
): KiGiToolPayload {
  const conThieu = missingInfo(r.criteria, r.anchor != null);
  const khuVucChuaLoc = r.unrecognized.length > 0 && conThieu.includes("khu vực");
  return {
    dieu_kien_da_hieu: [...describeDemand(r.criteria), ...r.preferences],
    chua_loc_duoc: r.unrecognized,
    so_can: khuVucChuaLoc ? null : soCan,
    uoc_tinh: r.anchor != null,
    con_thieu: conThieu,
    goi_y_noi: goiY && {
      ...goiY,
      cau_noi: `Nếu bỏ điều kiện "${goiY.bo}" thì có ${goiY.so_can} căn.`,
    },
  };
}

export interface KiGiDeps {
  searchIntent: (moTa: string, previous: AssistantResult | null) => Promise<AssistantResult>;
  count: (f: PublicListingFilters) => Promise<number>;
}

/** Kết quả một lần cap_nhat_nhu_cau: bộ lọc, thứ trả cho mô hình, và bộ lọc đã nới (khi 0 căn
 *  mà bỏ một điều kiện thì có căn). */
export interface KiGiTurn {
  result: AssistantResult;
  payload: KiGiToolPayload;
  relaxed: AssistantResult | null;
}

/** Thực thi mo_ket_qua. 0 căn mà có gợi ý nới: người dùng vừa nghe "nếu bỏ X thì có N căn" và
 *  đồng ý xem — mở bộ lọc đã nới thay vì một trang trống, và báo lại đã bỏ gì. 0 căn không có
 *  gợi ý: không mở. */
export function moKetQua(last: KiGiTurn | null): {
  open: AssistantResult | null;
  response: Record<string, unknown>;
} {
  if (!last) return { open: null, response: { loi: "Bạn chưa nói điều kiện nào" } };
  if (last.payload.so_can === null)
    return {
      open: null,
      response: { loi: "Mình chưa lọc được khu vực bạn nói. Mời bạn nói một khu vực khác." },
    };
  if (last.payload.so_can > 0) return { open: last.result, response: { ok: true } };
  const g = last.payload.goi_y_noi;
  if (last.relaxed && g)
    return { open: last.relaxed, response: { ok: true, da_bo: g.bo, so_can: g.so_can } };
  return {
    open: null,
    response: { loi: "Chưa có căn nào khớp để mở. Mời bạn đổi một điều kiện." },
  };
}

/** Thực thi cap_nhat_nhu_cau: cộng dồn bộ lọc, đếm, tìm gợi ý nới khi 0 căn. Không bao giờ ném. */
export async function runCapNhatNhuCau(
  moTa: string,
  previous: AssistantResult | null,
  deps: KiGiDeps,
): Promise<KiGiTurn | { loi: string }> {
  try {
    const result = await deps.searchIntent(moTa, previous);
    const soCan = await deps.count(criteriaToFilters(result.criteria));
    let goiY: { bo: string; so_can: number } | null = null;
    let relaxed: AssistantResult | null = null;
    if (soCan === 0) {
      for (const cand of relaxCandidates(result.criteria)) {
        const n = await deps.count(criteriaToFilters(cand.criteria));
        if (n > 0) {
          goiY = { bo: cand.bo, so_can: n };
          relaxed = { ...result, criteria: cand.criteria };
          break;
        }
      }
    }
    return { result, payload: buildToolPayload(result, soCan, goiY), relaxed };
  } catch {
    return { loi: "Chưa xử lý được câu này" };
  }
}
