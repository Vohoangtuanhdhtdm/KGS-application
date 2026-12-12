import { Link, useRouterState } from "@tanstack/react-router";
import { Building2, LogIn, Plus, ShieldCheck } from "lucide-react";
import { useAuth } from "@/lib/auth/AuthContext";
import { Button } from "@/components/ui/button";
import { UserMenu } from "@/components/layout/UserMenu";
import { NotificationBell } from "@/components/notifications/NotificationBell";
import { WorkspaceBadge } from "@/components/workspace/WorkspaceBadge";
import { publicHeaderItems } from "./publicNav";

/**
 * Header của không gian **Tìm nhà** — khung mà khách và người đi tìm nhà nhìn thấy.
 *
 * Trên màn hình hẹp, điều hướng nằm ở thanh nổi dưới đáy. Trên màn hình rộng thì thanh
 * nổi đó vừa che nội dung vừa nằm sai chỗ theo thói quen của người dùng desktop, nên nó
 * bị ẩn — và phần điều hướng chuyển lên đây. Danh sách mục: xem `publicNav.ts`.
 */
export function PublicHeader() {
  const { isAuthenticated, isAdmin } = useAuth();
  const pathname = useRouterState({ select: (s) => s.location.pathname });
  const { badge, nav } = publicHeaderItems(isAuthenticated);

  return (
    <header className="sticky top-0 z-30 border-b bg-card/90 backdrop-blur">
      <div className="mx-auto flex h-14 max-w-[1200px] items-center gap-3 px-4">
        <Link to="/" className="flex shrink-0 items-center gap-2.5">
          {/* Biểu tượng của logo BigFortune (cùng nguồn với favicon). alt rỗng: tên thương hiệu đã
              có ngay bên cạnh, đọc hai lần là thừa với trình đọc màn hình. */}
          <img src="/logo-mark.png" alt="" width={32} height={32} className="h-8 w-8 shrink-0" />
          <span className="flex flex-col leading-none">
            <span className="text-sm font-semibold">BigFortune</span>
            <span className="hidden text-[11px] text-muted-foreground sm:block">
              Tìm nhà theo tổng chi phí
            </span>
          </span>
        </Link>

        {/* Không gian Tìm nhà không hiện nhãn — lý do ở `publicHeaderItems`. */}
        {badge && <WorkspaceBadge ws={badge} className="hidden lg:inline-flex" />}

        <nav className="hidden flex-1 items-center gap-1 pl-2 md:flex" aria-label="Điều hướng">
          {nav.map((n) => {
            const active = pathname.startsWith(n.to);
            return (
              <Link
                key={n.to}
                to={n.to}
                aria-current={active ? "page" : undefined}
                className={`inline-flex items-center gap-1.5 rounded-md px-3 py-1.5 text-sm font-medium whitespace-nowrap transition-colors ${
                  active
                    ? "bg-accent text-accent-foreground"
                    : "text-muted-foreground hover:bg-accent/60 hover:text-foreground"
                }`}
              >
                <n.icon className="h-4 w-4" />
                {n.label}
              </Link>
            );
          })}
        </nav>

        <div className="ml-auto flex items-center gap-2">
          {isAuthenticated ? (
            <>
              {/* Lối sang không gian Chủ nhà, mang màu của chính không gian đó — người dùng
                  thấy trước rằng bấm vào là sang một nơi khác, không phải thêm một trang. */}
              {isAdmin ? (
                /* Tài khoản quản trị không đăng tin — lối ra duy nhất là về khu quản trị. */
                <Link
                  to="/admin/overview"
                  className="hidden shrink-0 items-center gap-1.5 whitespace-nowrap rounded-md border border-ws-admin/40 px-3 py-1.5 text-sm font-medium text-ws-admin transition-colors hover:bg-ws-admin-soft sm:inline-flex"
                >
                  <ShieldCheck className="h-4 w-4" />
                  Quản trị
                </Link>
              ) : (
                <>
                  <Link
                    to="/tin-cua-toi"
                    className="hidden shrink-0 items-center gap-1.5 whitespace-nowrap rounded-md border border-ws-owner/40 px-3 py-1.5 text-sm font-medium text-ws-owner transition-colors hover:bg-ws-owner-soft lg:inline-flex"
                  >
                    <Building2 className="h-4 w-4" />
                    Chủ nhà
                  </Link>
                  <Button size="sm" asChild>
                    <Link to="/dang-tin">
                      <Plus className="mr-1.5 h-4 w-4" />
                      Đăng tin
                    </Link>
                  </Button>
                </>
              )}
              <NotificationBell />
              <UserMenu />
            </>
          ) : (
            <Button size="sm" asChild>
              <Link to="/login">
                <LogIn className="mr-1.5 h-4 w-4" />
                Đăng nhập
              </Link>
            </Button>
          )}
        </div>
      </div>
    </header>
  );
}
