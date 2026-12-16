import { createFileRoute, Link, useNavigate } from "@tanstack/react-router";
import { useQuery } from "@tanstack/react-query";
import { useMemo } from "react";
import { ArrowRight, Calculator, Database, TrendingDown, TrendingUp } from "lucide-react";
import { priceIndexApi, type PriceIndexAreaDto } from "@/lib/api/priceIndex";
import { resolveAreaName, shortProvince } from "@/lib/areaNames";
import { normDistrict, normProvince } from "@/lib/areaKey";
import { formatPercent, fullWeek, stability, type StabilityLevel } from "@/lib/priceIndexText";
import { PublicHeader } from "@/components/public/PublicHeader";
import { MarketTrendCard } from "@/components/public/MarketTrendCard";
import { Skeleton } from "@/components/ui/skeleton";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import BlurText from "@/components/reactbits/BlurText";

export const Route = createFileRoute("/chi-so-gia")({
  head: () => ({ meta: [{ title: "Giá rao bán thay đổi thế nào — BigFortune" }] }),
  // Khu vực nằm trên URL: trang định giá dẫn thẳng sang đúng quận vừa tra, và người dùng
  // chia sẻ được đường dẫn tới đúng biểu đồ họ đang xem.
  validateSearch: (s: Record<string, unknown>): { province?: string; district?: string } => ({
    province: typeof s.province === "string" && s.province ? s.province : undefined,
    district: typeof s.district === "string" && s.district ? s.district : undefined,
  }),
  component: PriceIndexPage,
});

const NATIONAL = "__national__";

const STABILITY_CLASS: Record<StabilityLevel, string> = {
  "on-dinh": "bg-success/10 text-success",
  "trung-binh": "bg-muted text-muted-foreground",
  "dao-dong": "bg-warning/15 text-warning",
};

interface AreaRow extends PriceIndexAreaDto {
  key: string;
  provinceName: string;
  districtName: string;
}

/**
 * Tra cứu chỉ số giá theo tuần — trước đây chỉ thấy được ở cuối trang chi tiết một tin.
 *
 * Trang này trả lời câu hỏi mà người đi tìm nhà và người định bán đều đặt ra trước khi
 * quyết: "giá ở đây đang lên hay xuống?". Nó dùng lại đúng thẻ biểu đồ của trang chi tiết
 * (một nguồn sự thật cho cách vẽ và cách nói về dự báo), và thêm hai thứ chỉ có ý nghĩa khi
 * đứng riêng: bộ chọn quận, và bảng so sánh các quận với nhau.
 */
function PriceIndexPage() {
  const { province, district } = Route.useSearch();
  const navigate = useNavigate({ from: Route.fullPath });

  // Cùng khoá với thẻ biểu đồ toàn quốc, nên không gọi thêm API: chỉ để lấy khoảng thời gian
  // và số tin, ghi ngay dưới tiêu đề rằng đây là dữ liệu của giai đoạn nào.
  const nationalQ = useQuery({
    queryKey: ["price-index", "", ""],
    queryFn: () => priceIndexApi.get("", ""),
    staleTime: 30 * 60_000,
    retry: false,
  });
  const nat = nationalQ.data?.available ? nationalQ.data : undefined;
  const period =
    nat && nat.points.length > 0
      ? `${fullWeek(nat.baseWeek ?? nat.points[0].weekStart)} – ${fullWeek(nat.points[nat.points.length - 1].weekStart)}`
      : null;

  const areasQ = useQuery({
    queryKey: ["price-index-areas"],
    queryFn: priceIndexApi.areas,
    staleTime: 30 * 60_000,
    retry: false,
  });

  const rows: AreaRow[] = useMemo(
    () =>
      (areasQ.data ?? [])
        .map((a) => {
          const name = resolveAreaName(a.province, a.district);
          return {
            ...a,
            key: `${a.province}|${a.district}`,
            provinceName: name?.province ?? a.province,
            districtName: name?.district ?? a.district,
          };
        })
        .sort((a, b) => b.changePoints - a.changePoints),
    [areasQ.data],
  );

  // Khu vực trên URL có thể đến từ trang định giá dưới dạng tên đầy đủ ("Quận 3"), chưa chắc
  // là một quận có chuỗi riêng. Chuẩn hoá rồi so khớp; không khớp thì hiện chuỗi toàn quốc
  // và NÓI RÕ điều đó, thay vì để người dùng tưởng biểu đồ toàn quốc là của quận mình.
  const selectedKey =
    province && district ? `${normProvince(province)}|${normDistrict(district)}` : null;
  const selected = selectedKey ? rows.find((r) => r.key === selectedKey) : undefined;
  const fellBack = !!selectedKey && areasQ.isSuccess && !selected;

  const pick = (key: string) => {
    if (key === NATIONAL) {
      navigate({ search: {}, replace: true });
      return;
    }
    const r = rows.find((x) => x.key === key);
    if (r)
      navigate({ search: { province: r.provinceName, district: r.districtName }, replace: true });
  };

  return (
    <div className="min-h-screen bg-background pb-28">
      <PublicHeader />

      <div className="mx-auto max-w-[1200px] px-4 pt-8 lg:pt-12">
        <p className="mb-3 text-xs font-semibold tracking-[0.12em] text-ws-seeker uppercase">
          Biến động giá rao bán
        </p>
        <BlurText
          as="h1"
          text="Giá rao bán đã tăng hay giảm bao nhiêu?"
          className="text-3xl font-semibold tracking-tight text-balance sm:text-4xl"
        />
        <p className="mt-3 max-w-[64ch] text-muted-foreground">
          Chọn một khu vực để xem giá rao của <em>cùng một kiểu nhà</em> (cùng khu vực, loại nhà,
          diện tích và số phòng) đã thay đổi bao nhiêu phần trăm qua từng tuần.
        </p>
        <p className="mt-3 inline-flex flex-wrap items-center gap-x-2 gap-y-1 rounded-lg border bg-card px-3 py-2 text-sm">
          <Database className="h-4 w-4 text-ws-seeker" />
          <span>
            Dữ liệu
            {nat?.rows ? <> {nat.rows.toLocaleString("vi-VN")} tin rao bán</> : null}
            {period ? <>, giai đoạn {period}</> : null}
          </span>
          <span className="text-muted-foreground">
            · Giá rao, không phải giá giao dịch · Không cập nhật theo thời gian thực
          </span>
        </p>

        <div className="mt-8 grid items-start gap-6 lg:grid-cols-[minmax(0,1fr)_360px]">
          <div className="space-y-4">
            <div className="flex flex-wrap items-center gap-3">
              <label htmlFor="csg-area" className="text-sm font-medium">
                Khu vực
              </label>
              <Select value={selected?.key ?? NATIONAL} onValueChange={pick}>
                <SelectTrigger id="csg-area" className="w-72">
                  <SelectValue />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value={NATIONAL}>Toàn quốc</SelectItem>
                  {rows.map((r) => (
                    <SelectItem key={r.key} value={r.key}>
                      {r.districtName} · {shortProvince(r.provinceName)}
                    </SelectItem>
                  ))}
                </SelectContent>
              </Select>
              {areasQ.isSuccess && (
                <span className="text-xs text-muted-foreground">
                  {rows.length} quận đủ tin để có chỉ số riêng
                </span>
              )}
            </div>

            {fellBack && (
              <p className="rounded-lg border border-warning/40 bg-warning/10 px-4 py-2.5 text-sm">
                {district} chưa đủ tin mỗi tuần để có chỉ số riêng. Biểu đồ dưới đây là chỉ số{" "}
                <span className="font-medium">toàn quốc</span>.
              </p>
            )}

            <MarketTrendCard
              key={selected?.key ?? NATIONAL}
              city={selected?.provinceName ?? ""}
              district={selected?.districtName ?? ""}
              chartHeight={300}
              detailed
            />
          </div>

          <aside className="space-y-4">
            <div className="rounded-xl border bg-card p-5">
              <h2 className="text-sm font-semibold">Hiểu nhanh</h2>
              <dl className="mt-3 space-y-3 text-sm">
                <div>
                  <dt className="font-medium">+6% nghĩa là gì?</dt>
                  <dd className="text-muted-foreground">
                    Cùng một kiểu nhà, tuần gần nhất được rao cao hơn tuần đầu khoảng 6%. Đây là mức
                    thay đổi, không phải giá mỗi m².
                  </dd>
                </div>
                <div>
                  <dt className="font-medium">Dùng thông tin này để làm gì?</dt>
                  <dd className="text-muted-foreground">
                    Biết khu vực nào giá rao tăng nhanh, khu nào đi ngang, để cân nhắc khi chọn khu
                    và khi thương lượng. Muốn biết giá một căn cụ thể, dùng Ước tính giá bên dưới.
                  </dd>
                </div>
                <div>
                  <dt className="font-medium">Sao không lấy giá trung bình các tin?</dt>
                  <dd className="text-muted-foreground">
                    Tuần nào có nhiều tin ở khu đắt thì giá trung bình tự tăng dù không căn nào đổi
                    giá. So cùng một kiểu nhà thì tránh được sai lệch này.
                  </dd>
                </div>
                <div>
                  <dt className="font-medium">Có dự báo giá sắp tới không?</dt>
                  <dd className="text-muted-foreground">
                    Không. Dữ liệu chỉ có vài tháng nên trang chỉ mô tả những gì đã xảy ra.
                  </dd>
                </div>
              </dl>
            </div>

            <Link
              to="/dinh-gia"
              className="flex items-center justify-between gap-3 rounded-xl border bg-card p-5 transition-colors hover:bg-accent/50"
            >
              <span>
                <span className="flex items-center gap-2 text-sm font-semibold">
                  <Calculator className="h-4 w-4 text-ws-seeker" />
                  Ước tính giá một căn cụ thể
                </span>
                <span className="mt-1 block text-sm text-muted-foreground">
                  Chỉ số cho biết xu hướng chung. Ước tính giá cho biết giá tham khảo của từng căn.
                </span>
              </span>
              <ArrowRight className="h-4 w-4 shrink-0 text-muted-foreground" />
            </Link>
          </aside>
        </div>

        {/* ---------------- Bảng so sánh các quận ---------------- */}
        <section className="mt-12" aria-labelledby="csg-bang">
          <h2 id="csg-bang" className="text-lg font-semibold tracking-tight">
            Quận nào giá rao tăng nhiều nhất?
          </h2>
          <p className="mt-1 max-w-[70ch] text-sm text-muted-foreground">
            Xếp theo mức thay đổi giá rao từ tuần đầu tới tuần cuối. Quận <em>dao động mạnh</em> có
            giá lên xuống thất thường giữa các tuần, nên mức thay đổi ở đó chỉ nên xem là tham khảo.
            Bấm tên quận để xem biểu đồ.
          </p>

          <div className="mt-4 overflow-x-auto rounded-xl border bg-card">
            {areasQ.isLoading ? (
              <div className="space-y-2 p-4">
                {Array.from({ length: 6 }).map((_, i) => (
                  <Skeleton key={i} className="h-8 w-full" />
                ))}
              </div>
            ) : rows.length === 0 ? (
              <p className="p-6 text-sm text-muted-foreground">
                Chưa có chỉ số theo quận. Vui lòng quay lại sau.
              </p>
            ) : (
              <table className="w-full min-w-[640px] text-sm">
                <thead>
                  <tr className="border-b text-left text-xs tracking-wide text-muted-foreground uppercase">
                    <th className="px-4 py-2.5 font-medium">#</th>
                    <th className="px-4 py-2.5 font-medium">Quận</th>
                    <th className="px-4 py-2.5 text-right font-medium">Thay đổi giá rao</th>
                    <th className="px-4 py-2.5 font-medium">Mức ổn định</th>
                    <th className="px-4 py-2.5 text-right font-medium">Số tin dùng để tính</th>
                  </tr>
                </thead>
                <tbody>
                  {rows.map((r, i) => {
                    const up = r.changePoints >= 0;
                    const here = r.key === selected?.key;
                    const st = stability(r.weeklyVolatility);
                    return (
                      <tr
                        key={r.key}
                        className={`border-b last:border-0 ${here ? "bg-ws-seeker-soft" : "hover:bg-muted/40"}`}
                      >
                        <td className="px-4 py-2.5 text-muted-foreground tabular-nums">{i + 1}</td>
                        <td className="px-4 py-2.5">
                          <button
                            type="button"
                            onClick={() => pick(r.key)}
                            className="text-left font-medium hover:underline focus-visible:underline focus-visible:outline-none"
                          >
                            {r.districtName}
                          </button>
                          <span className="ml-1.5 text-xs text-muted-foreground">
                            {shortProvince(r.provinceName)}
                          </span>
                        </td>
                        <td
                          className={`px-4 py-2.5 text-right font-medium tabular-nums ${up ? "text-success" : "text-destructive"}`}
                        >
                          <span className="inline-flex items-center gap-1">
                            {up ? (
                              <TrendingUp className="h-3.5 w-3.5" />
                            ) : (
                              <TrendingDown className="h-3.5 w-3.5" />
                            )}
                            {formatPercent(r.changePoints)}
                          </span>
                        </td>
                        <td className="px-4 py-2.5">
                          <span
                            title={st.hint}
                            className={`inline-block rounded-full px-2.5 py-0.5 text-xs font-medium ${STABILITY_CLASS[st.level]}`}
                          >
                            {st.label}
                          </span>
                        </td>
                        <td className="px-4 py-2.5 text-right text-muted-foreground tabular-nums">
                          {r.n.toLocaleString("vi-VN")}
                        </td>
                      </tr>
                    );
                  })}
                </tbody>
              </table>
            )}
          </div>
        </section>
      </div>
    </div>
  );
}
