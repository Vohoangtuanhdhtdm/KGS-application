import { expect, test } from "vitest";
import { WORKSPACES } from "@/lib/workspace";
import { publicHeaderItems } from "./publicNav";

/** Mọi nhãn chữ người dùng đọc được trên thanh header, theo thứ tự từ trái sang phải. */
function visibleLabels(isAuthenticated: boolean): string[] {
  const { badge, nav } = publicHeaderItems(isAuthenticated);
  return [...(badge ? [WORKSPACES[badge].label] : []), ...nav.map((n) => n.label)];
}

test.each([false, true])("header Tìm nhà không lặp nhãn (đăng nhập: %s)", (auth) => {
  const labels = visibleLabels(auth);
  expect(labels.filter((l) => l === "Tìm nhà")).toHaveLength(1);
  expect(new Set(labels).size).toBe(labels.length);
});

test.each([false, true])("mỗi đích đến chỉ có một mục (đăng nhập: %s)", (auth) => {
  const targets = publicHeaderItems(auth).nav.map((n) => n.to);
  expect(new Set(targets).size).toBe(targets.length);
});

test("vẫn giữ lối vào trang tìm nhà và các mục riêng của người đã đăng nhập", () => {
  expect(publicHeaderItems(false).nav.map((n) => n.to)).toEqual([
    "/tin-dang",
    "/dinh-gia",
    "/chi-so-gia",
  ]);
  expect(publicHeaderItems(true).nav.map((n) => n.to)).toEqual([
    "/tin-dang",
    "/dinh-gia",
    "/chi-so-gia",
    "/da-luu",
    "/nhu-cau",
  ]);
});
