import { describe, expect, test } from "vitest";
import { EMPTY_TERMS, type ListingTermsDto } from "@/lib/api/listings";
import { termsFieldErrors, termsProblems } from "./listingTermsCheck";

const terms = (patch: Partial<ListingTermsDto>): ListingTermsDto => ({ ...EMPTY_TERMS, ...patch });

describe("termsFieldErrors", () => {
  test("để trống mọi ô thì không có lỗi", () => {
    expect(termsFieldErrors(EMPTY_TERMS)).toEqual({});
  });

  test("số tháng cọc trong khoảng 0–12 là hợp lệ", () => {
    expect(termsFieldErrors(terms({ depositMonths: 0 }))).toEqual({});
    expect(termsFieldErrors(terms({ depositMonths: 1 }))).toEqual({});
    expect(termsFieldErrors(terms({ depositMonths: 12 }))).toEqual({});
  });

  test("gõ nhầm số tiền vào ô cọc thì báo lỗi ở ô cọc", () => {
    const loi = termsFieldErrors(terms({ depositMonths: 4500000 }));
    expect(loi.depositMonths).toMatch(/0 đến 12/);
    expect(loi.depositMonths).toMatch(/không nhập số tiền/);
  });

  test("số tháng cọc âm hoặc lẻ cũng là lỗi", () => {
    expect(termsFieldErrors(terms({ depositMonths: -1 })).depositMonths).toBeDefined();
    expect(termsFieldErrors(terms({ depositMonths: 1.5 })).depositMonths).toBeDefined();
  });

  test("thuê tối thiểu phải từ 1 đến 60 tháng", () => {
    expect(termsFieldErrors(terms({ minLeaseMonths: 6 }))).toEqual({});
    expect(termsFieldErrors(terms({ minLeaseMonths: 0 })).minLeaseMonths).toMatch(/1 đến 60/);
    expect(termsFieldErrors(terms({ minLeaseMonths: 61 })).minLeaseMonths).toBeDefined();
  });

  test("số người ở tối đa phải từ 1 đến 20", () => {
    expect(termsFieldErrors(terms({ maxOccupants: 2 }))).toEqual({});
    expect(termsFieldErrors(terms({ maxOccupants: 0 })).maxOccupants).toMatch(/1 đến 20/);
    expect(termsFieldErrors(terms({ maxOccupants: 21 })).maxOccupants).toBeDefined();
  });
});

describe("termsProblems", () => {
  test("không có lỗi thì danh sách rỗng", () => {
    expect(termsProblems(terms({ depositMonths: 1, minLeaseMonths: 6 }))).toEqual([]);
  });

  test("liệt kê ngắn gọn từng ô sai để hiện trong thông báo của bước", () => {
    expect(termsProblems(terms({ depositMonths: 4500000, maxOccupants: 50 }))).toEqual([
      "số tháng cọc từ 0 đến 12",
      "số người ở tối đa từ 1 đến 20",
    ]);
  });
});
