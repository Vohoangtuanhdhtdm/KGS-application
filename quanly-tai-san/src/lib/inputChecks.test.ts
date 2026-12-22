import { describe, expect, test } from "vitest";
import {
  pastDateError,
  propertyProblems,
  rangeError,
  toLocalInput,
  valuationAreaError,
  viewingTimeError,
} from "./inputChecks";

const now = new Date(2026, 11, 22, 10, 0);

describe("rangeError", () => {
  test("khoảng ngược thì báo lỗi, khoảng đúng hoặc để trống thì không", () => {
    expect(rangeError(9_000_000, 1_000_000, "Giá")).toMatch(/Giá.*lớn hơn/);
    expect(rangeError(1, 9, "Giá")).toBeNull();
    expect(rangeError(5, 5, "Giá")).toBeNull();
    expect(rangeError(null, 9, "Giá")).toBeNull();
    expect(rangeError(9, undefined, "Giá")).toBeNull();
  });
});

describe("viewingTimeError", () => {
  test("không nhận giờ đã qua hoặc quá xa", () => {
    expect(viewingTimeError("2020-01-01T09:00", now)).toMatch(/đã qua/);
    expect(viewingTimeError("2030-01-01T09:00", now)).toMatch(/một năm/);
  });
  test("để trống, giờ tương lai và phút hiện tại đều hợp lệ", () => {
    expect(viewingTimeError("", now)).toBeNull();
    expect(viewingTimeError("2026-12-28T10:00", now)).toBeNull();
    expect(viewingTimeError(toLocalInput(now), now)).toBeNull();
  });
});

describe("pastDateError", () => {
  test("hôm nay còn hợp lệ, hôm qua thì không", () => {
    expect(pastDateError("2026-12-22", now)).toBeNull();
    expect(pastDateError("", now)).toBeNull();
    expect(pastDateError("2026-12-21", now)).toMatch(/đã qua/);
  });
});

describe("propertyProblems", () => {
  const ok = { area: 25, price: 5_000_000 };
  test("giá trị thường gặp không có lỗi", () => {
    expect(propertyProblems({ ...ok, bedrooms: 2, floors: 5, frontage: 4.5 })).toEqual([]);
    expect(propertyProblems({ ...ok, bedrooms: null })).toEqual([]);
  });
  test("nói rõ ô nào sai", () => {
    expect(propertyProblems({ ...ok, bedrooms: 500 })[0]).toMatch(/phòng ngủ/);
    expect(propertyProblems({ ...ok, floors: 999 })[0]).toMatch(/số tầng/);
    expect(propertyProblems({ ...ok, area: 5_000_000 })[0]).toMatch(/diện tích/);
    expect(propertyProblems({ ...ok, price: 1e28 })[0]).toMatch(/giá/);
    expect(propertyProblems({ ...ok, frontage: 5000 })[0]).toMatch(/mặt tiền/);
  });
  test("để trống diện tích hoặc giá thì nhắc nhập", () => {
    expect(propertyProblems({ area: null, price: null })).toEqual(["nhập diện tích", "nhập giá"]);
  });
});

describe("valuationAreaError", () => {
  test("chỉ nhận 1 đến 10.000 m²", () => {
    expect(valuationAreaError("")).toBeNull();
    expect(valuationAreaError("80")).toBeNull();
    expect(valuationAreaError("0.5")).toMatch(/1 đến 10\.000/);
    expect(valuationAreaError("20000")).toMatch(/1 đến 10\.000/);
    expect(valuationAreaError("1.2.3")).toMatch(/1 đến 10\.000/);
  });
});
