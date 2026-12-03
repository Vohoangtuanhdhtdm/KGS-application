import { createFileRoute, Link, redirect, useNavigate } from "@tanstack/react-router";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { toast } from "sonner";
import {
  INQUIRY_STATUS,
  INQUIRY_STATUS_CLASS,
  inquiriesApi,
  type InquiryStatusCode,
  type ReceivedInquiryDto,
} from "@/lib/api/engagement";
import { getErrorMessage } from "@/lib/api/errors";
import { formatCurrency, formatDateTime } from "@/lib/format";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";
import { Skeleton } from "@/components/ui/skeleton";
import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs";
import { CalendarClock, Gift, Inbox, Mail, Phone, Send } from "lucide-react";

export const Route = createFileRoute("/yeu-cau/")({
  head: () => ({ meta: [{ title: "Yêu cầu xem nhà — BigFortune" }] }),
  // Tab nằm trên URL chứ không trong state của trang: người tìm nhà bấm "Yêu cầu đã gửi"
  // phải mở thẳng tab đó, và không gian hiện trên khung (Tìm nhà hay Chủ nhà) đọc từ chính
  // tham số này — xem resolveWorkspace() trong lib/workspace.ts.
  validateSearch: (s: Record<string, unknown>): { tab?: "received" | "sent" | "invites" } =>
    s.tab === "sent" || s.tab === "invites" ? { tab: s.tab } : {},
  // Lời mời xem nhà đã chuyển sang trang "Nhu cầu của tôi" — liên kết cũ (email, thông báo đã
  // gửi) vẫn dẫn đúng chỗ.
  beforeLoad: ({ search }) => {
    if (search.tab === "invites") throw redirect({ to: "/nhu-cau" });
  },
  component: InquiriesPage,
});

/** `embedded` = đang render bên trong FeatureSheet: bỏ padding/tiêu đề trùng lặp. */
function InquiriesPage({ embedded = false }: { embedded?: boolean } = {}) {
  const { tab = "received" } = Route.useSearch();
  const navigate = useNavigate({ from: Route.fullPath });
  return (
    <div className={embedded ? "space-y-5" : "p-6 space-y-5 max-w-[1000px]"}>
      <div>
        {!embedded && <h1 className="text-2xl font-semibold tracking-tight">Yêu cầu xem nhà</h1>}
        <p className="text-sm text-muted-foreground mt-1">
          Người quan tâm tin của bạn gửi yêu cầu xem nhà ở đây. Liên hệ, hẹn giờ xem và cập nhật
          trạng thái để họ biết bạn đã nhận.
        </p>
      </div>

      <Tabs
        value={tab}
        onValueChange={(v) =>
          navigate({
            search: v === "sent" ? { tab: v } : {},
            replace: true,
          })
        }
      >
        <TabsList>
          <TabsTrigger value="received">Nhận được</TabsTrigger>
          <TabsTrigger value="sent">Đã gửi</TabsTrigger>
        </TabsList>

        <TabsContent value="received" className="pt-4">
          <ReceivedList />
        </TabsContent>
        <TabsContent value="sent" className="pt-4">
          <SentList />
        </TabsContent>
      </Tabs>
    </div>
  );
}

/** Ưu đãi riêng chủ nhà đã hứa trong lời mời — chép cứng vào yêu cầu khi người tìm nhận lời. */
function OfferLine({
  offerPrice,
  offerNote,
}: {
  offerPrice?: number | null;
  offerNote?: string | null;
}) {
  if (offerPrice == null && !offerNote) return null;
  return (
    <p className="inline-flex items-start gap-1.5 rounded-md bg-primary/[0.06] px-3 py-1.5 text-sm">
      <Gift className="mt-0.5 h-3.5 w-3.5 shrink-0 text-primary" />
      <span>
        <span className="font-medium">Ưu đãi đã hứa:</span>{" "}
        {[offerPrice != null ? `giá ${formatCurrency(offerPrice)}` : null, offerNote]
          .filter(Boolean)
          .join(" · ")}
      </span>
    </p>
  );
}

function ReceivedList() {
  const qc = useQueryClient();
  const navigate = useNavigate();

  const query = useQuery({
    queryKey: ["inquiries", "received"],
    queryFn: () => inquiriesApi.received(),
    retry: 1,
  });

  const invalidate = () => qc.invalidateQueries({ queryKey: ["inquiries", "received"] });

  const setStatus = useMutation({
    mutationFn: ({ id, status }: { id: string; status: InquiryStatusCode }) =>
      inquiriesApi.updateStatus(id, status),
    onSuccess: () => {
      invalidate();
      toast.success("Đã cập nhật trạng thái");
    },
    onError: (e) => toast.error(getErrorMessage(e, "Không cập nhật được trạng thái")),
  });

  const rows = query.data ?? [];

  if (query.isLoading) {
    return (
      <div className="space-y-3">
        {Array.from({ length: 3 }).map((_, i) => (
          <Skeleton key={i} className="h-28 w-full" />
        ))}
      </div>
    );
  }

  if (query.isError) {
    return (
      <Card>
        <CardContent className="py-10 text-center text-sm text-destructive">
          {getErrorMessage(query.error, "Không tải được danh sách yêu cầu")}
        </CardContent>
      </Card>
    );
  }

  if (rows.length === 0) {
    return (
      <Card>
        <CardContent className="py-14 text-center text-sm text-muted-foreground">
          <Inbox className="h-10 w-10 mx-auto text-muted-foreground/40 mb-2" />
          Chưa có ai gửi yêu cầu xem nhà. Yêu cầu sẽ xuất hiện ở đây khi có người quan tâm tin đăng
          của bạn.
        </CardContent>
      </Card>
    );
  }

  return (
    <div className="space-y-3">
      {rows.map((q) => (
        <InquiryCard
          key={q.id}
          inquiry={q}
          busy={setStatus.isPending}
          onStatus={(status) => setStatus.mutate({ id: q.id, status })}
        />
      ))}
    </div>
  );
}

function InquiryCard({
  inquiry: q,
  busy,
  onStatus,
}: {
  inquiry: ReceivedInquiryDto;
  busy: boolean;
  onStatus: (status: InquiryStatusCode) => void;
}) {
  // 4 = "đã chuyển thành khách thuê" của khu quản lý tài sản cũ (đã gỡ) — coi như đã xong.
  const done = q.status === 4 || q.status === 5;

  return (
    <Card>
      <CardContent className="p-4 space-y-3">
        <div className="flex items-start justify-between gap-3 flex-wrap">
          <div className="min-w-0">
            <p className="font-medium">{q.fromUserName}</p>
            <p className="text-xs text-muted-foreground flex items-center gap-3 flex-wrap mt-0.5">
              {q.fromUserPhone && (
                <a
                  href={`tel:${q.fromUserPhone}`}
                  className="inline-flex items-center gap-1 hover:underline"
                >
                  <Phone className="h-3 w-3" />
                  {q.fromUserPhone}
                </a>
              )}
              {q.fromUserEmail && (
                <span className="inline-flex items-center gap-1">
                  <Mail className="h-3 w-3" />
                  {q.fromUserEmail}
                </span>
              )}
            </p>
          </div>
          <Badge variant="outline" className={INQUIRY_STATUS_CLASS[q.status]}>
            {INQUIRY_STATUS[q.status]}
          </Badge>
        </div>

        <p className="text-sm">
          Hỏi về{" "}
          <Link
            to="/tin-dang/$slug"
            params={{ slug: q.listingSlug }}
            className="text-primary hover:underline"
          >
            {q.listingTitle}
          </Link>
        </p>

        {q.message && (
          <p className="text-sm text-muted-foreground bg-muted/50 rounded-md px-3 py-2 whitespace-pre-wrap">
            {q.message}
          </p>
        )}
        <OfferLine offerPrice={q.offerPrice} offerNote={q.offerNote} />

        {q.preferredViewingAt && (
          <p className="text-xs text-muted-foreground inline-flex items-center gap-1">
            <CalendarClock className="h-3.5 w-3.5" />
            Muốn xem nhà: {formatDateTime(q.preferredViewingAt)}
          </p>
        )}

        <div className="flex items-center gap-2 flex-wrap pt-1">
          {!done && (
            <>
              {q.status === 1 && (
                <Button size="sm" variant="outline" disabled={busy} onClick={() => onStatus(2)}>
                  Đã liên hệ
                </Button>
              )}
              {q.status === 2 && (
                <Button size="sm" variant="outline" disabled={busy} onClick={() => onStatus(3)}>
                  Đã dẫn xem nhà
                </Button>
              )}
              <Button size="sm" variant="ghost" disabled={busy} onClick={() => onStatus(5)}>
                Đóng
              </Button>
            </>
          )}
        </div>

        <p className="text-xs text-muted-foreground">Gửi lúc {formatDateTime(q.createdAt)}</p>
      </CardContent>
    </Card>
  );
}

function SentList() {
  const query = useQuery({
    queryKey: ["inquiries", "sent"],
    queryFn: () => inquiriesApi.sent(),
    retry: 1,
  });

  const rows = query.data ?? [];

  if (query.isLoading) {
    return (
      <div className="space-y-3">
        {Array.from({ length: 3 }).map((_, i) => (
          <Skeleton key={i} className="h-20 w-full" />
        ))}
      </div>
    );
  }

  if (query.isError) {
    return (
      <Card>
        <CardContent className="py-10 text-center text-sm text-destructive">
          {getErrorMessage(query.error, "Không tải được danh sách yêu cầu đã gửi")}
        </CardContent>
      </Card>
    );
  }

  if (rows.length === 0) {
    return (
      <Card>
        <CardContent className="py-14 text-center text-sm text-muted-foreground">
          <Send className="h-10 w-10 mx-auto text-muted-foreground/40 mb-2" />
          <p>Bạn chưa gửi yêu cầu xem nhà nào.</p>
          <Link to="/tin-dang" className="text-primary hover:underline mt-2 inline-block">
            Tìm bất động sản cho thuê
          </Link>
        </CardContent>
      </Card>
    );
  }

  return (
    <div className="space-y-3">
      {rows.map((q) => (
        <Card key={q.id}>
          <CardContent className="p-4 flex items-start justify-between gap-3 flex-wrap">
            <div className="min-w-0 space-y-1">
              <Link
                to="/tin-dang/$slug"
                params={{ slug: q.listingSlug }}
                className="font-medium hover:underline"
              >
                {q.listingTitle}
              </Link>
              {q.message && (
                <p className="text-sm text-muted-foreground line-clamp-2">{q.message}</p>
              )}
              <OfferLine offerPrice={q.offerPrice} offerNote={q.offerNote} />
              <p className="text-xs text-muted-foreground">Gửi lúc {formatDateTime(q.createdAt)}</p>
            </div>
            <Badge variant="outline" className={INQUIRY_STATUS_CLASS[q.status]}>
              {INQUIRY_STATUS[q.status]}
            </Badge>
          </CardContent>
        </Card>
      ))}
    </div>
  );
}
