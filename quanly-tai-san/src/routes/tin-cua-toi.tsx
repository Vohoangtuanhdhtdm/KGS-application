import { useEffect, useMemo, useRef, useState } from "react";
import { createFileRoute, Link, useNavigate } from "@tanstack/react-router";
import { Input } from "@/components/ui/input";
import { Button } from "@/components/ui/button";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { toast } from "sonner";
import { listingsApi, formatListingPrice, type OwnerListingDto } from "@/lib/api/listings";
import { getErrorMessage } from "@/lib/api/errors";
import { api } from "@/lib/auth/api";
import type { AuthUser } from "@/lib/auth/types";
import { formatDate } from "@/lib/format";
import { matchmakingApi } from "@/lib/api/matchmaking";
import { ListingDemandsSheet } from "@/components/matchmaking/ListingDemandsSheet";
import {
  LISTING_CLOSE_REASON,
  LISTING_TYPE,
  LISTING_STATUS,
  LISTING_STATUS_CLASS,
  type ListingCloseReasonCode,
} from "@/constants/enums";
import { CloseListingDialog } from "@/components/listings/CloseListingDialog";
import { Card, CardContent } from "@/components/ui/card";
import { Badge } from "@/components/ui/badge";
import { Skeleton } from "@/components/ui/skeleton";
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import { Tooltip, TooltipContent, TooltipProvider, TooltipTrigger } from "@/components/ui/tooltip";
import {
  ArrowUp,
  Eye,
  BarChart3,
  Megaphone,
  MoreHorizontal,
  Pencil,
  RotateCcw,
  PhoneOff,
  Search,
  Trash2,
  XCircle,
  Users,
} from "lucide-react";
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu";

/** Số dòng dựng mỗi đợt. Đủ để lấp một màn hình mà không phải dựng cả trăm dòng một lúc. */
const PAGE_SIZE = 20;

/** Các trạng thái làm tab lọc, theo thứ tự việc-cần-làm chứ không theo thứ tự mã số. */
const STATUS_TABS: { value: number | "all"; label: string }[] = [
  { value: "all", label: "Tất cả" },
  // "Cần chỉnh sửa" đứng đầu: đây là tin admin trả về (hoặc bị phản ánh sai thông tin) —
  // việc chủ tin phải làm ngay, và tin đang ẩn cho tới khi họ sửa.
  { value: 6, label: LISTING_STATUS[6] },
  { value: 1, label: LISTING_STATUS[1] },
  { value: 2, label: LISTING_STATUS[2] },
  { value: 3, label: LISTING_STATUS[3] },
  { value: 5, label: LISTING_STATUS[5] },
  { value: 4, label: LISTING_STATUS[4] },
];

export const Route = createFileRoute("/tin-cua-toi")({
  head: () => ({ meta: [{ title: "Tin đăng của tôi — BigFortune" }] }),
  // `nhu_cau` = mã tin cần mở ngay danh sách người đang tìm — từ thông báo "Tin vừa duyệt khớp
  // N người đang tìm" (DemandMatchNotifyJob).
  validateSearch: (s: Record<string, unknown>): { nhu_cau?: string } =>
    typeof s.nhu_cau === "string" && s.nhu_cau ? { nhu_cau: s.nhu_cau } : {},
  component: MyListingsPage,
});

/** `embedded` = đang render bên trong FeatureSheet: bỏ padding/tiêu đề trùng lặp. */
/**
 * Thanh độ đầy đủ dữ kiện.
 *
 * Đây là động lực thay cho việc bắt buộc nhập: tin khai đủ cọc, điện nước, nội quy thì lọt
 * được vào các bộ lọc mà người thuê dùng — và sắp tới là vào cả điều kiện tìm kiếm của
 * AI Agent. Tin bỏ trống sẽ bị loại khỏi mọi truy vấn có ràng buộc, dù thực tế có phù hợp.
 */
function Completeness({ percent }: { percent: number }) {
  const tone = percent >= 80 ? "bg-success" : percent >= 50 ? "bg-warning" : "bg-destructive";

  return (
    <div className="flex items-center gap-2 min-w-[112px]">
      <div className="h-1.5 flex-1 rounded-full bg-muted overflow-hidden">
        <div className={`h-full ${tone}`} style={{ width: `${percent}%` }} />
      </div>
      <span className="text-xs text-muted-foreground tabular-nums w-8 text-right">{percent}%</span>
    </div>
  );
}

function MyListingsPage({ embedded = false }: { embedded?: boolean } = {}) {
  const navigate = useNavigate();
  const qc = useQueryClient();

  const refresh = () => qc.invalidateQueries({ queryKey: ["my-listings"] });

  const bump = useMutation({
    mutationFn: (id: string) => listingsApi.bump(id),
    onSuccess: () => {
      refresh();
      toast.success("Đã đẩy tin lên đầu danh sách");
    },
    // Lỗi hay gặp nhất ở đây là chưa hết 24 giờ chờ — backend trả nguyên câu giải
    // thích kèm thời gian còn lại, nên hiện thẳng nó ra.
    onError: (e) => toast.error(getErrorMessage(e, "Không đẩy được tin")),
  });

  // Tin đang chờ chọn lý do đóng (hộp thoại mở khi khác null).
  const [closing, setClosing] = useState<OwnerListingDto | null>(null);
  const close = useMutation({
    mutationFn: ({ id, reason }: { id: string; reason: ListingCloseReasonCode }) =>
      listingsApi.close(id, reason),
    onSuccess: () => {
      setClosing(null);
      refresh();
      toast.success("Đã đóng tin", { description: "Bạn có thể mở lại bất cứ lúc nào." });
    },
    onError: (e) => toast.error(getErrorMessage(e, "Không đóng được tin")),
  });

  const reopen = useMutation({
    mutationFn: (id: string) => listingsApi.reopen(id),
    onSuccess: (l) => {
      refresh();
      toast.success("Đã mở lại", {
        description: "Tin đã chuyển về bản nháp. Hãy kiểm tra giá rồi gửi duyệt lại.",
      });
      navigate({ to: "/dang-tin", search: { id: l.id } });
    },
    onError: (e) => toast.error(getErrorMessage(e, "Không mở lại được tin")),
  });

  const removeDraft = useMutation({
    mutationFn: (id: string) => listingsApi.deleteDraft(id),
    onSuccess: () => {
      refresh();
      toast.success("Đã xoá bản nháp");
    },
    onError: (e) => toast.error(getErrorMessage(e, "Không xoá được bản nháp")),
  });

  const busy = bump.isPending || close.isPending || reopen.isPending || removeDraft.isPending;

  const query = useQuery({
    queryKey: ["my-listings"],
    queryFn: () => listingsApi.mine(),
    retry: 1,
  });

  // `?? []` sinh một mảng MỚI mỗi lần render, nên nếu để trần thì hai useMemo bên dưới
  // tính lại mọi lần dù dữ liệu không đổi. Bọc lại để tham chiếu ổn định.
  const all = useMemo(() => query.data ?? [], [query.data]);

  /**
   * Cảnh báo "tin của bạn không ai gọi được".
   *
   * Nút "Gọi" trên trang chi tiết dựng từ số điện thoại trong hồ sơ người đăng. Nếu hồ sơ
   * chưa có số thì tin vẫn được duyệt, vẫn hiển thị, vẫn có lượt xem — chỉ là không còn
   * cách nào liên hệ trực tiếp, và người đăng KHÔNG hề được báo. Họ ngồi nhìn lượt xem
   * tăng mà không hiểu vì sao chẳng ai gọi. Đây là chỗ duy nhất trong luồng của họ nói
   * ra chuyện đó.
   */
  const meQuery = useQuery({
    queryKey: ["account-me"],
    queryFn: () => api<AuthUser>("/account/me"),
    staleTime: 5 * 60_000,
    retry: 1,
  });
  const thieuSoDienThoai =
    meQuery.data != null && !meQuery.data.phoneNumber?.trim() && all.some((l) => l.status === 2);

  /**
   * Lọc theo trạng thái + tìm theo tiêu đề, và chỉ dựng dần từng đợt.
   *
   * Một người đăng nhiều tin — trong dữ liệu thử nghiệm là 68 — thì bảng không lọc trở
   * thành một bức tường: câu hỏi thật của họ luôn là "tin nào đang chờ duyệt", "tin nào
   * bị từ chối", chứ không phải "cho tôi xem tất cả". Trạng thái là trục phân loại đúng
   * vì nó quyết định việc cần làm tiếp theo.
   */
  const [statusFilter, setStatusFilter] = useState<number | "all">("all");
  const [keyword, setKeyword] = useState("");
  const [limit, setLimit] = useState(PAGE_SIZE);

  const counts = useMemo(() => {
    const m = new Map<number, number>();
    for (const l of all) m.set(l.status, (m.get(l.status) ?? 0) + 1);
    return m;
  }, [all]);

  const rows = useMemo(() => {
    const kw = keyword.trim().toLowerCase();
    return all.filter(
      (l) =>
        (statusFilter === "all" || l.status === statusFilter) &&
        (kw === "" || l.title.toLowerCase().includes(kw)),
    );
  }, [all, statusFilter, keyword]);

  // Đổi bộ lọc thì quay về đợt đầu — giữ nguyên limit cũ sẽ hiện một danh sách dài bất
  // thường ngay sau khi người dùng vừa thu hẹp phạm vi, tức là ngược với ý định của họ.
  useEffect(() => {
    setLimit(PAGE_SIZE);
  }, [statusFilter, keyword]);

  const visible = rows.slice(0, limit);

  // ---- Ghép đôi hai chiều: ai đang tìm đúng loại nhà của tôi ----
  // Đây là chiều ngược lại của sàn: thay vì chờ người tìm gõ cửa, chủ tin thấy những người
  // đã cho phép được mời (ẩn danh) và chủ động mời họ xem nhà.
  const demandQ = useQuery({
    queryKey: ["demand-counts"],
    queryFn: matchmakingApi.demandCounts,
    enabled: all.some((l) => l.status === 2),
    staleTime: 60_000,
    retry: 1,
  });
  const demandCount = useMemo(
    () => new Map((demandQ.data ?? []).map((d) => [d.listingId, d.count])),
    [demandQ.data],
  );
  const demandTotal = useMemo(
    () => (demandQ.data ?? []).reduce((n, d) => n + d.count, 0),
    [demandQ.data],
  );
  const [demandListing, setDemandListing] = useState<OwnerListingDto | null>(null);
  const { nhu_cau: openDemandsFor } = Route.useSearch();
  const openedFromLink = useRef(false);
  useEffect(() => {
    if (!openDemandsFor || openedFromLink.current) return;
    const target = all.find((l) => l.id === openDemandsFor);
    if (!target) return;
    openedFromLink.current = true;
    setDemandListing(target);
  }, [openDemandsFor, all]);

  const demandBadge = (l: OwnerListingDto) => {
    const n = demandCount.get(l.id) ?? 0;
    if (l.status !== 2) return null;
    // Luôn hiện, kể cả khi chưa có ai: chủ tin biết chức năng có tồn tại, và biết sẽ được báo.
    if (n === 0)
      return (
        <span className="mt-1 inline-flex items-center gap-1 text-xs text-muted-foreground">
          <Users className="h-3.5 w-3.5" />
          Chưa có ai. Số người quan tâm sẽ hiện ở đây khi có nhu cầu phù hợp.
        </span>
      );
    return (
      <button
        type="button"
        onClick={(e) => {
          e.stopPropagation();
          setDemandListing(l);
        }}
        className="mt-1 inline-flex items-center gap-1 rounded-full bg-primary/10 px-2 py-0.5 text-xs font-medium text-primary hover:bg-primary/15"
      >
        <Users className="h-3.5 w-3.5" />
        {n} người đang tìm căn như thế này
      </button>
    );
  };

  const openListing = (l: OwnerListingDto) => {
    // Chỉ tin đã duyệt mới có trang công khai; tin khác không điều hướng
    if (l.status === 2 && l.slug) navigate({ to: "/tin-dang/$slug", params: { slug: l.slug } });
  };

  return (
    <div className={embedded ? "space-y-5" : "p-6 space-y-5 max-w-[1200px]"}>
      <div className="flex items-start justify-between gap-3">
        <div>
          {!embedded && <h1 className="text-2xl font-semibold tracking-tight">Tin đăng của tôi</h1>}
          <p className="text-sm text-muted-foreground mt-1">
            Theo dõi trạng thái duyệt và lượt xem các tin đăng bạn đã gửi lên marketplace.
          </p>
        </div>
        <Button variant="outline" size="sm" className="shrink-0 gap-1.5" asChild>
          <Link to="/thong-ke-tin">
            <BarChart3 className="h-4 w-4" />
            Thống kê
          </Link>
        </Button>
      </div>

      {thieuSoDienThoai && (
        <div className="flex flex-wrap items-start gap-3 rounded-md border border-warning/40 bg-warning/10 px-4 py-3">
          <PhoneOff className="mt-0.5 h-4 w-4 shrink-0 text-warning" />
          <div className="min-w-0 flex-1 space-y-1">
            <p className="text-sm font-medium">Tin của bạn đang hiển thị nhưng không ai gọi được</p>
            <p className="text-sm text-muted-foreground">
              Hồ sơ của bạn chưa có số điện thoại, nên trang tin không hiện nút gọi. Người tìm nhà
              chỉ còn cách gửi yêu cầu xem nhà và chờ bạn trả lời.
            </p>
          </div>
          <Button size="sm" variant="outline" className="shrink-0" asChild>
            <Link to="/profile">Thêm số điện thoại</Link>
          </Button>
        </div>
      )}

      {demandTotal > 0 && (
        <div className="flex flex-wrap items-start gap-3 rounded-md border border-primary/30 bg-primary/5 px-4 py-3">
          <Users className="mt-0.5 h-4 w-4 shrink-0 text-primary" />
          <div className="min-w-0 flex-1 space-y-1">
            <p className="text-sm font-medium">
              Có {demandTotal} lượt người đang tìm đúng loại nhà bạn đăng
            </p>
            <p className="text-sm text-muted-foreground">
              Họ đã cho phép chủ nhà phù hợp mời xem nhà. Bấm dòng “… người đang tìm” dưới tin để
              xem nhu cầu (ẩn danh) và gửi lời mời.
            </p>
          </div>
        </div>
      )}

      {demandListing && (
        <ListingDemandsSheet
          listing={demandListing}
          open={!!demandListing}
          onOpenChange={(o) => {
            if (!o) {
              setDemandListing(null);
              void demandQ.refetch();
            }
          }}
        />
      )}

      {all.length > 0 && (
        <div className="flex flex-wrap items-center gap-2">
          <div className="inline-flex flex-wrap gap-1 rounded-md border p-0.5">
            {STATUS_TABS.map((t) => {
              const n = t.value === "all" ? all.length : (counts.get(t.value as number) ?? 0);
              return (
                <Button
                  key={String(t.value)}
                  size="sm"
                  variant={statusFilter === t.value ? "default" : "ghost"}
                  className="h-8 rounded-sm"
                  onClick={() => setStatusFilter(t.value)}
                >
                  {t.label}
                  <span className="ml-1.5 text-xs opacity-70 tabular-nums">{n}</span>
                </Button>
              );
            })}
          </div>
          <div className="relative min-w-[200px] flex-1 max-w-xs">
            <Search className="absolute left-2.5 top-1/2 h-3.5 w-3.5 -translate-y-1/2 text-muted-foreground" />
            <Input
              value={keyword}
              onChange={(e) => setKeyword(e.target.value)}
              placeholder="Tìm trong tin của bạn"
              aria-label="Tìm trong tin đăng của bạn"
              className="h-8 pl-8"
            />
          </div>
        </div>
      )}

      <Card>
        <CardContent className="p-0">
          {query.isLoading ? (
            <div className="p-4 space-y-2">
              {Array.from({ length: 4 }).map((_, i) => (
                <Skeleton key={i} className="h-10 w-full" />
              ))}
            </div>
          ) : query.isError ? (
            <div className="py-10 text-center text-sm text-destructive">
              {getErrorMessage(query.error, "Không tải được danh sách tin đăng")}
            </div>
          ) : all.length === 0 ? (
            <div className="py-14 text-center text-sm text-muted-foreground space-y-3">
              <Megaphone className="h-10 w-10 mx-auto text-muted-foreground/40" />
              <p>Bạn chưa đăng tin nào.</p>
              <Button asChild>
                <Link to="/dang-tin">Đăng tin đầu tiên</Link>
              </Button>
            </div>
          ) : rows.length === 0 ? (
            // Trống vì bộ lọc, không phải vì chưa có tin — hai chuyện khác nhau và cần
            // hai câu trả lời khác nhau, kèm lối thoát.
            <div className="py-14 text-center text-sm text-muted-foreground space-y-3">
              <p>Không có tin phù hợp với bộ lọc hiện tại.</p>
              <Button
                variant="outline"
                size="sm"
                onClick={() => {
                  setStatusFilter("all");
                  setKeyword("");
                }}
              >
                Xoá bộ lọc
              </Button>
            </div>
          ) : (
            <TooltipProvider>
              {/* Bản dành cho màn hình hẹp.
                  Bảng tám cột trên điện thoại buộc người dùng cuộn ngang để đọc hết một
                  dòng, mà cuộn ngang lại giấu đi chính cột trạng thái và cột thao tác —
                  hai thứ họ mở trang này để xem. Trên màn hẹp mỗi tin là một thẻ đọc dọc. */}
              <ul className="divide-y md:hidden">
                {visible.map((l) => (
                  <li key={l.id} className="p-3 space-y-2">
                    <div className="flex items-start justify-between gap-2">
                      <div className="min-w-0 flex-1">
                        <button
                          type="button"
                          onClick={() => openListing(l)}
                          disabled={l.status !== 2}
                          className="block text-left text-sm font-medium leading-snug disabled:cursor-default"
                        >
                          {l.title}
                        </button>
                        {demandBadge(l)}
                      </div>
                      <RowActions
                        listing={l}
                        busy={busy}
                        onEdit={() => navigate({ to: "/dang-tin", search: { id: l.id } })}
                        onBump={() => bump.mutate(l.id)}
                        onClose={() => setClosing(l)}
                        onReopen={() => reopen.mutate(l.id)}
                        onDelete={() => removeDraft.mutate(l.id)}
                      />
                    </div>
                    <div className="flex flex-wrap items-center gap-2 text-sm">
                      <Badge variant="outline" className={LISTING_STATUS_CLASS[l.status]}>
                        {LISTING_STATUS[l.status]}
                        {l.status === 4 && l.closeReason
                          ? ` · ${LISTING_CLOSE_REASON[l.closeReason]}`
                          : ""}
                      </Badge>
                      <span className="font-medium">
                        {formatListingPrice(l.price, l.type, l.rentPaymentCycle)}
                      </span>
                      <span className="inline-flex items-center gap-1 text-xs text-muted-foreground">
                        <Eye className="h-3.5 w-3.5" />
                        {l.viewCount}
                        <span className="sr-only">lượt xem</span>
                      </span>
                      <span className="text-xs text-muted-foreground">
                        {formatDate(l.createdAt)}
                      </span>
                    </div>
                    <Completeness percent={l.completenessPercent} />
                  </li>
                ))}
              </ul>

              {/* Bọc trong div để ẩn cả khung cuộn ngang mà <Table> tự dựng, không chỉ
                  riêng thẻ <table>. */}
              <div className="hidden md:block">
                <Table>
                  <TableHeader>
                    <TableRow>
                      <TableHead>Tiêu đề</TableHead>
                      <TableHead>Loại</TableHead>
                      <TableHead>Trạng thái</TableHead>
                      <TableHead className="text-right">Giá</TableHead>
                      <TableHead className="text-center">Lượt xem</TableHead>
                      <TableHead>Độ đầy đủ</TableHead>
                      <TableHead>Ngày đăng</TableHead>
                      <TableHead className="w-12"></TableHead>
                    </TableRow>
                  </TableHeader>
                  <TableBody>
                    {visible.map((l) => {
                      const approved = l.status === 2;
                      const row = (
                        <TableRow
                          key={l.id}
                          className={approved ? "cursor-pointer" : "cursor-default"}
                          onClick={() => openListing(l)}
                        >
                          <TableCell className="font-medium">
                            {l.title}
                            {/* Lý do bị trả về / gỡ / đóng do phản ánh — trước đây chỉ nằm trong
                              email, chủ tin mở trang này không biết phải sửa gì. */}
                            {(l.status === 3 || l.status === 4 || l.status === 6) &&
                              l.moderationNote && (
                                <p
                                  className={`mt-0.5 max-w-md text-xs font-normal ${
                                    l.status === 3 ? "text-destructive" : "text-warning"
                                  }`}
                                >
                                  {l.moderationNote}
                                </p>
                              )}
                            {demandBadge(l) && <div>{demandBadge(l)}</div>}
                          </TableCell>
                          <TableCell className="text-sm">{LISTING_TYPE[l.type]}</TableCell>
                          <TableCell>
                            <Badge variant="outline" className={LISTING_STATUS_CLASS[l.status]}>
                              {LISTING_STATUS[l.status]}
                              {l.status === 4 && l.closeReason
                                ? ` · ${LISTING_CLOSE_REASON[l.closeReason]}`
                                : ""}
                            </Badge>
                          </TableCell>
                          <TableCell className="text-right font-medium">
                            {formatListingPrice(l.price, l.type, l.rentPaymentCycle)}
                          </TableCell>
                          <TableCell className="text-center">
                            <span className="inline-flex items-center gap-1 text-sm text-muted-foreground">
                              <Eye className="h-3.5 w-3.5" />
                              {l.viewCount}
                            </span>
                          </TableCell>
                          <TableCell>
                            <Completeness percent={l.completenessPercent} />
                          </TableCell>
                          <TableCell className="text-sm text-muted-foreground">
                            {formatDate(l.createdAt)}
                          </TableCell>
                          <TableCell onClick={(e) => e.stopPropagation()}>
                            <RowActions
                              listing={l}
                              busy={busy}
                              onEdit={() => navigate({ to: "/dang-tin", search: { id: l.id } })}
                              onBump={() => bump.mutate(l.id)}
                              onClose={() => setClosing(l)}
                              onReopen={() => reopen.mutate(l.id)}
                              onDelete={() => removeDraft.mutate(l.id)}
                            />
                          </TableCell>
                        </TableRow>
                      );
                      // Tin chờ duyệt: tooltip giải thích chưa hiển thị công khai
                      return l.status === 1 ? (
                        <Tooltip key={l.id}>
                          <TooltipTrigger asChild>{row}</TooltipTrigger>
                          <TooltipContent>Đang chờ duyệt, chưa hiển thị công khai.</TooltipContent>
                        </Tooltip>
                      ) : (
                        row
                      );
                    })}
                  </TableBody>
                </Table>
              </div>
            </TooltipProvider>
          )}
          {rows.length > visible.length && (
            <div className="border-t p-3 text-center">
              <Button variant="outline" size="sm" onClick={() => setLimit((n) => n + PAGE_SIZE)}>
                Xem thêm ({rows.length - visible.length} tin)
              </Button>
            </div>
          )}
        </CardContent>
      </Card>
      <CloseListingDialog
        title={closing?.title ?? null}
        open={closing != null}
        busy={close.isPending}
        onOpenChange={(o) => !o && setClosing(null)}
        onConfirm={(reason) => closing && close.mutate({ id: closing.id, reason })}
      />
    </div>
  );
}

/**
 * Thao tác theo trạng thái tin. Chỉ hiện những việc THỰC SỰ làm được ở trạng thái đó —
 * hiện nút rồi báo lỗi khi bấm là cách nhanh nhất làm người dùng mất tin tưởng.
 *
 *   Nháp        → sửa, xoá
 *   Chờ duyệt   → sửa (sẽ duyệt lại)
 *   Đang hiển thị → sửa, đẩy tin, đóng
 *   Bị từ chối  → sửa rồi gửi lại
 *   Đã đóng     → mở lại
 */
function RowActions({
  listing: l,
  busy,
  onEdit,
  onBump,
  onClose,
  onReopen,
  onDelete,
}: {
  listing: OwnerListingDto;
  busy: boolean;
  onEdit: () => void;
  onBump: () => void;
  onClose: () => void;
  onReopen: () => void;
  onDelete: () => void;
}) {
  const editable = l.status !== 4; // mọi trạng thái trừ Đã đóng

  return (
    <DropdownMenu>
      <DropdownMenuTrigger asChild>
        <Button variant="ghost" size="icon" disabled={busy} aria-label="Thao tác">
          <MoreHorizontal className="h-4 w-4" />
        </Button>
      </DropdownMenuTrigger>
      <DropdownMenuContent align="end">
        {editable && (
          <DropdownMenuItem onClick={onEdit}>
            <Pencil className="h-4 w-4 mr-2" />
            {l.status === 3 || l.status === 6 ? "Sửa và gửi lại" : "Sửa tin"}
          </DropdownMenuItem>
        )}
        {l.status === 2 && (
          <DropdownMenuItem onClick={onBump}>
            <ArrowUp className="h-4 w-4 mr-2" />
            Đẩy lên đầu
          </DropdownMenuItem>
        )}
        {l.status === 2 && (
          <DropdownMenuItem onClick={onClose}>
            <XCircle className="h-4 w-4 mr-2" />
            Đóng tin
          </DropdownMenuItem>
        )}
        {l.status === 4 && (
          <DropdownMenuItem onClick={onReopen}>
            <RotateCcw className="h-4 w-4 mr-2" />
            Mở lại
          </DropdownMenuItem>
        )}
        {l.status === 5 && (
          <DropdownMenuItem onClick={onDelete} className="text-destructive">
            <Trash2 className="h-4 w-4 mr-2" />
            Xoá bản nháp
          </DropdownMenuItem>
        )}
      </DropdownMenuContent>
    </DropdownMenu>
  );
}
