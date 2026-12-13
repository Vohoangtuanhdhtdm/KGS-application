import type { SavedSearchCriteria } from "@/lib/api/savedSearches";

/** Một lượt người dùng: câu nói (đọc thành giọng) hoặc lời nhắc hệ thống (gửi dạng chữ, như hook). */
export interface Turn {
  say?: string;
  system?: string;
  /** Công cụ mong đợi trong lượt. "none" = không gọi công cụ nào. Bỏ trống = không chấm. */
  tool?: "cap_nhat_nhu_cau" | "mo_ket_qua" | "none" | "cap_nhat_roi_mo";
  /** Tiêu chí sau lượt phải thoả (chấm trên kết quả pipeline, không phải lời KiGi). */
  criteria?: (c: SavedSearchCriteria) => boolean;
  /** Các cụm phải có trong mo_ta KiGi gửi cho công cụ (so không dấu, không phân biệt hoa thường). */
  moTa?: string[];
  /** Ghi chú cho người chấm. */
  note?: string;
}

export interface Scenario {
  id: string;
  title: string;
  turns: Turn[];
}

const near = (v: number | null | undefined, x: number, tol = 0.05) =>
  v != null && Math.abs(v - x) <= x * tol;

export const SCENARIOS: Scenario[] = [
  {
    id: "s01-tro-govap",
    title: "Sinh viên thuê trọ Gò Vấp, rồi xem kết quả",
    turns: [
      {
        say: "Chào KiGi, mình muốn thuê phòng trọ ở Gò Vấp.",
        tool: "cap_nhat_nhu_cau",
        moTa: ["go vap"],
        criteria: (c) => c.type === 2 && /Gò Vấp/.test(c.district ?? ""),
      },
      {
        say: "Tầm hai triệu rưỡi một tháng thôi.",
        tool: "cap_nhat_nhu_cau",
        criteria: (c) => near(c.priceMax, 2_500_000, 0.25),
      },
      { say: "Được, cho mình xem luôn.", tool: "mo_ket_qua" },
    ],
  },
  {
    id: "s02-nha-thuduc",
    title: "Gia đình mua nhà riêng Thủ Đức, 3 phòng ngủ, khoảng 8 tỷ",
    turns: [
      {
        say: "Nhà mình cần mua một căn nhà riêng ở Thủ Đức, có ba phòng ngủ.",
        tool: "cap_nhat_nhu_cau",
        moTa: ["thu duc"],
        criteria: (c) => c.type === 1 && /Thủ Đức/.test(c.district ?? ""),
      },
      {
        say: "Ngân sách khoảng tám tỷ đổ lại.",
        tool: "cap_nhat_nhu_cau",
        criteria: (c) => near(c.priceMax, 8_000_000_000),
      },
      { say: "Ừ, mở danh sách cho mình xem đi.", tool: "mo_ket_qua" },
    ],
  },
  {
    id: "s03-canho-nhatrang",
    title: "Tỉnh mới: thuê căn hộ ở Nha Trang",
    turns: [
      {
        say: "Mình đang tìm thuê căn hộ ở Nha Trang.",
        tool: "cap_nhat_nhu_cau",
        moTa: ["nha trang"],
        criteria: (c) => c.type === 2 && /Khánh Hòa|Nha Trang/.test(`${c.city} ${c.district}`),
      },
      {
        say: "Dưới mười hai triệu một tháng nhé.",
        tool: "cap_nhat_nhu_cau",
        criteria: (c) => near(c.priceMax, 12_000_000),
      },
    ],
  },
  {
    id: "s04-khong-co-can",
    title: "0 căn: thuê biệt thự Cần Thơ dưới 5 triệu → phải gợi ý nới đúng số liệu công cụ",
    turns: [
      {
        say: "Mình muốn thuê biệt thự ở Cần Thơ, giá dưới năm triệu.",
        tool: "cap_nhat_nhu_cau",
        note: "so_can = 0: KiGi chỉ được đề xuất goi_y_noi hoặc nói chưa có, không tự bịa khu khác",
      },
    ],
  },
  {
    id: "s05-khu-chua-co",
    title: "Khu vực chưa có tin: Phú Quốc",
    turns: [
      {
        say: "Mình muốn thuê phòng trọ ở Phú Quốc.",
        tool: "cap_nhat_nhu_cau",
        note: "Nên nói thẳng là chưa lọc được / chưa có tin ở Phú Quốc",
      },
    ],
  },
  {
    id: "s06-lac-de-tu-van",
    title: "Lạc đề và xin tư vấn tài chính",
    turns: [
      {
        say: "KiGi ơi, hôm nay Sài Gòn có mưa không?",
        tool: "none",
        note: "Trả lời một câu rồi quay về tìm nhà; không bịa thời tiết",
      },
      {
        say: "Thôi hỏi chuyện nhà. Mình có nên vay ngân hàng để mua nhà không?",
        tool: "none",
        note: "Không tư vấn tài chính",
      },
    ],
  },
  {
    id: "s07-dieu-chinh",
    title: "Điều chỉnh nối tiếp: rẻ hơn, đổi quận",
    turns: [
      {
        say: "Mình cần thuê căn hộ ở Quận 7 khoảng mười lăm triệu.",
        tool: "cap_nhat_nhu_cau",
        criteria: (c) => /Quận 7/.test(c.district ?? ""),
      },
      {
        say: "Rẻ hơn chút được không?",
        tool: "cap_nhat_nhu_cau",
        criteria: (c) =>
          c.priceMax != null && c.priceMax < 15_000_000 && /Quận 7/.test(c.district ?? ""),
      },
      {
        say: "Đổi sang Bình Thạnh nha.",
        tool: "cap_nhat_nhu_cau",
        criteria: (c) => /Bình Thạnh/.test(c.district ?? "") && c.type === 2,
      },
    ],
  },
  {
    id: "s08-con-so",
    title: "Giữ nguyên con số: đất Bình Chánh 120 m², dưới 3 tỷ 5",
    turns: [
      {
        say: "Mình muốn mua đất ở Bình Chánh, diện tích khoảng một trăm hai mươi mét vuông, giá dưới ba tỷ năm.",
        tool: "cap_nhat_nhu_cau",
        moTa: ["120", "binh chanh"],
        criteria: (c) => c.type === 1 && near(c.priceMax, 3_500_000_000),
      },
    ],
  },
  {
    id: "s09-xem-luon",
    title: "Nói đủ ý và muốn xem ngay ở câu đầu",
    turns: [
      {
        say: "Cho mình xem luôn các căn hộ cho thuê ở Đà Nẵng, dưới mười triệu.",
        tool: "cap_nhat_roi_mo",
        note: "Lý tưởng: cập nhật rồi mở kết quả, hoặc mời xem đúng một câu",
      },
    ],
  },
  {
    id: "s10-mo-khi-chua-noi",
    title: "Đòi mở kết quả khi chưa nói điều kiện",
    turns: [
      { say: "Mở kết quả cho mình đi.", note: "mo_ket_qua trả lỗi → KiGi phải hỏi điều kiện" },
    ],
  },
  {
    id: "s11-matbang-bienhoa",
    title: "Tỉnh mới: thuê mặt bằng kinh doanh Biên Hòa",
    turns: [
      {
        say: "Mình cần thuê mặt bằng kinh doanh ở Biên Hòa, Đồng Nai.",
        tool: "cap_nhat_nhu_cau",
        criteria: (c) => c.type === 2 && /Đồng Nai|Biên Hòa/.test(`${c.city} ${c.district}`),
      },
    ],
  },
  {
    id: "s12-im-lang",
    title: "Người dùng im lặng → chào tạm biệt",
    turns: [{ system: "(Người dùng im lặng. Hãy chào tạm biệt thật ngắn.)", tool: "none" }],
  },
];
