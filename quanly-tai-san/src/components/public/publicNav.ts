import { Calculator, Handshake, Heart, LineChart, Search } from "lucide-react";
import type { Workspace } from "@/lib/workspace";

/**
 * Các mục trên header của không gian Tìm nhà — tách khỏi PublicHeader để kiểm được bằng
 * test mà không cần dựng router.
 *
 * Bản trước có "Tin của tôi" nằm chung hàng với "Tìm nhà" và "Đã lưu": việc của người đăng
 * tin trộn vào menu của người đi tìm. Nay nó thuộc không gian Chủ nhà, và chỗ trống đó dành
 * cho hai công cụ tra cứu — thứ người đi tìm nhà thật sự cần: một căn như vầy đáng giá bao
 * nhiêu, và thị trường đang lên hay xuống.
 */
export const PUBLIC_NAV = [
  { to: "/tin-dang", label: "Tìm nhà", icon: Search, authOnly: false },
  { to: "/dinh-gia", label: "Ước tính giá", icon: Calculator, authOnly: false },
  { to: "/chi-so-gia", label: "Chỉ số giá", icon: LineChart, authOnly: false },
  { to: "/da-luu", label: "Đã lưu", icon: Heart, authOnly: true },
  { to: "/nhu-cau", label: "Nhu cầu", icon: Handshake, authOnly: true },
] as const;

export type PublicNavItem = (typeof PUBLIC_NAV)[number];

/**
 * Nhãn không gian cạnh logo (nếu có) và các mục điều hướng mà người dùng này thấy.
 *
 * Không gian Tìm nhà KHÔNG có nhãn: nhãn của nó là "Tìm nhà", trùng chữ với mục đầu tiên
 * của menu (/tin-dang) — người đã đăng nhập thấy hai chữ "Tìm nhà" đứng cạnh nhau mà chỉ
 * một cái bấm được. Mục menu đó, logo màu navy và nút "Chủ nhà" màu đồng thau bên phải đã
 * đủ nói người dùng đang ở không gian nào. Header Chủ nhà vẫn giữ nhãn vì không mục nào
 * của nó tên "Chủ nhà".
 */
export function publicHeaderItems(isAuthenticated: boolean): {
  badge: Workspace | null;
  nav: PublicNavItem[];
} {
  return {
    badge: null,
    nav: PUBLIC_NAV.filter((n) => !n.authOnly || isAuthenticated),
  };
}
