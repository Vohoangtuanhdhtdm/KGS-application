import { createFileRoute, Link, useNavigate } from "@tanstack/react-router";
import { useQuery } from "@tanstack/react-query";
import { useMemo, useState } from "react";
import {
  ArrowDownUp,
  ArrowRight,
  Calculator,
  History,
  Lightbulb,
  Search,
  TrendingDown,
  TrendingUp,
} from "lucide-react";
import { priceIndexApi, type PriceIndexAreaDto } from "@/lib/api/priceIndex";
import { resolveAreaName, shortProvince } from "@/lib/areaNames";
import { normDistrict, normProvince } from "@/lib/areaKey";
import {
  convertValue,
  formatPercent,
  formatTy,
  fullWeek,
  insights,
  marketOverview,
  stability,
  type StabilityLevel,
} from "@/lib/priceIndexText";
import { PublicHeader } from "@/components/public/PublicHeader";
import { MarketTrendCard } from "@/components/public/MarketTrendCard";
import { HowCalculated } from "@/components/common/HowCalculated";
import { Input } from "@/components/ui/input";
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
  head: () => ({ meta: [{ title: "Chỉ số giá bất động sản — BigFortune" }] }),
  // Khu vực nằm trên URL: trang định giá dẫn thẳng sang đúng quận vừa tra, và người dùng
  // chia sẻ được đường dẫn tới đúng biểu đồ họ đang xem.
  validateSearch: (s: Record<string, unknown>): { province?: string; district?: string } => ({
    province: typeof s.province === "string" && s.province ? s.province : undefined,
    district: typeof s.district === "string" && s.district ? s.district : undefined,
  }),
  component: PriceIndexPage,
});

const NATIONAL = "__national__";
const ALL_CITIES = "__all__";

const STABILITY_CLASS: Record<StabilityLevel, string> = {
  "on-dinh": "bg-success/10 text-success",
  "trung-binh": "bg-muted text-muted-foreground",
  "dao-dong": "bg-warning/15 text-warning",
};

interface AreaRow extends PriceIndexAreaDto {
  key: string;
  provinceName: string;
  districtName: string;
  /** Thứ hạng theo mức tăng, 1 = tăng nhiều nhất. Không đổi khi người dùng lọc hay sắp xếp. */
  rank: number;
}

/**
 * Chỉ số giá bất động sản — biến động giá rao bán theo tuần.
 *
 * Thứ tự trang theo thứ tự người xem cần: biết đây là dữ liệu giai đoạn nào (không phải giá
 * hiện tại), nhìn bức tranh chung các khu vực, chọn khu vực để xem mức thay đổi và biểu đồ,
 * đọc vài điểm đáng chú ý, quy ra giá trị căn nhà của mình, rồi mới tới bảng so sánh đầy đủ.
 * Mọi con số đều lấy từ hai API có sẵn (chuỗi chỉ số và danh sách quận); không đổi cách tính.
 */
function PriceIndexPage() {
  const { province, district } = Route.useSearch();
  const navigate = useNavigate({ from: Route.fullPath });

  // Cùng khoá với thẻ biểu đồ toàn quốc nên không gọi thêm API: lấy khoảng thời gian và số
  // tin để ghi rõ đây là dữ liệu của giai đoạn nào.
  const nationalQ = useQuery({
    queryKey: ["price-index", "", ""],
    queryFn: () => priceIndexApi.get("", ""),
    staleTime: 30 * 60_000,
    retry: false,
  });
  const nat = nationalQ.data?.available ? nationalQ.data : undefined;
  const fromWeek = nat ? (nat.baseWeek ?? nat.points[0]?.weekStart) : undefined;
  const toWeek = nat ? nat.points[nat.points.length - 1]?.weekStart : undefined;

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
            rank: 0,
          };
        })
        .sort((a, b) => b.changePoints - a.changePoints)
        .map((r, i) => ({ ...r, rank: i + 1 })),
    [areasQ.data],
  );

  // Khu vực trên URL có thể đến từ trang định giá dưới dạng tên đầy đủ ("Quận 3"), chưa chắc
  // là một quận có chuỗi riêng. Chuẩn hoá rồi so khớp; không khớp thì hiện chuỗi toàn quốc
  // và NÓI RÕ điều đó, thay vì để người dùng tưởng biểu đồ toàn quốc là của quận mình.
  const selectedKey =
    province && district ? `${normProvince(province)}|${normDistrict(district)}` : null;
  const selected = selectedKey ? rows.find((r) => r.key === selectedKey) : undefined;
  const fellBack = !!selectedKey && areasQ.isSuccess && !selected;

  // Cùng khoá với thẻ biểu đồ của khu vực đang chọn (React Query dùng chung, không gọi lại).
  const city = selected?.provinceName ?? "";
  const dist = selected?.districtName ?? "";
  const seriesQ = useQuery({
    queryKey: ["price-index", city, dist],
    queryFn: () => priceIndexApi.get(city, dist),
    staleTime: 30 * 60_000,
    retry: false,
  });
  const series = seriesQ.data?.available ? seriesQ.data : undefined;
  const change = series?.changePoints ?? null;

  const overview = useMemo(
    () => marketOverview(rows.map((r) => ({ name: r.districtName, change: r.changePoints }))),
    [rows],
  );

  const pick = (key: string) => {
    if (key === NATIONAL) {
      navigate({ search: {}, replace: true });
      return;
    }
    const r = rows.find((x) => x.key === key);
    if (r) {
      navigate({ search: { province: r.provinceName, district: r.districtName }, replace: true });
      window.scrollTo({ top: 0, behavior: "smooth" });
    }
  };

  const pickByName = (name: string) => {
    const r = rows.find((x) => x.districtName === name);
    if (r) pick(r.key);
  };

  return (
    <div className="min-h-screen bg-background pb-28">
      <PublicHeader />

      <div className="mx-auto max-w-[1200px] px-4 pt-8 lg:pt-12">
        {/* 01 · Tiêu đề và trạng thái dữ liệu */}
        <p className="mb-3 text-xs font-semibold tracking-[0.12em] text-ws-seeker uppercase">
          Giá rao bán đã tăng hay giảm bao nhiêu?
        </p>
        <BlurText
          as="h1"
          text="Chỉ số giá bất động sản"
          className="text-3xl font-semibold tracking-tight text-balance sm:text-4xl"
        />
        <p className="mt-3 max-w-[64ch] text-muted-foreground">
          Theo dõi biến động giá rao của <em>cùng một kiểu nhà</em> (cùng khu vực, loại nhà, diện
          tích và số phòng) qua từng tuần, và so sánh xu hướng giữa các khu vực.
        </p>

        <div className="mt-5 flex max-w-[860px] items-start gap-3 rounded-xl border border-warning/40 bg-warning/10 px-4 py-3 text-sm">
          <History className="mt-0.5 h-5 w-5 shrink-0 text-warning" />
          <div>
            <p className="font-semibold">Dữ liệu lịch sử, không phải giá hiện tại</p>
            <p className="mt-0.5 text-muted-foreground">
              Chỉ số phản ánh giá rao bán
              {fromWeek && toWeek ? (
                <>
                  {" "}
                  từ <span className="font-medium text-foreground">
                    {fullWeek(fromWeek)}
                  </span> đến{" "}
                  <span className="font-medium text-foreground">{fullWeek(toWeek)}</span>
                </>
              ) : null}
              {nat?.rows ? <>, tính trên {nat.rows.toLocaleString("vi-VN")} tin</> : null}. Đây là
              giá rao, không phải giá giao dịch, và dữ liệu không cập nhật theo thời gian thực.
            </p>
          </div>
        </div>

        {/* 02 · Bức tranh chung các khu vực */}
        {overview && (
          <section aria-labelledby="csg-tong-quan" className="mt-8 rounded-xl border bg-card p-5">
            <div className="flex flex-wrap items-baseline justify-between gap-2">
              <h2 id="csg-tong-quan" className="text-sm font-semibold">
                Bức tranh chung
              </h2>
              <p className="text-xs text-muted-foreground">
                {overview.total} khu vực đủ dữ liệu để có chỉ số riêng, không đại diện cho toàn thị
                trường
              </p>
            </div>
            <dl className="mt-4 grid grid-cols-2 gap-4 sm:grid-cols-4">
              <div>
                <dt className="text-xs text-muted-foreground">Khu vực giá rao tăng</dt>
                <dd className="text-2xl font-semibold text-success tabular-nums">
                  {overview.up}/{overview.total}
                </dd>
              </div>
              <div>
                <dt className="text-xs text-muted-foreground">Khu vực giá rao giảm</dt>
                <dd className="text-2xl font-semibold text-destructive tabular-nums">
                  {overview.down}/{overview.total}
                </dd>
              </div>
              <div>
                <dt className="text-xs text-muted-foreground">Tăng nhiều nhất</dt>
                <dd>
                  <button
                    type="button"
                    onClick={() => pickByName(overview.top.name)}
                    className="text-left font-medium hover:underline"
                  >
                    {overview.top.name}
                  </button>
                  <span className="ml-1.5 text-sm font-medium text-success tabular-nums">
                    {formatPercent(overview.top.change)}
                  </span>
                </dd>
              </div>
              <div>
                <dt className="text-xs text-muted-foreground">Giảm nhiều nhất</dt>
                <dd>
                  <button
                    type="button"
                    onClick={() => pickByName(overview.bottom.name)}
                    className="text-left font-medium hover:underline"
                  >
                    {overview.bottom.name}
                  </button>
                  <span
                    className={`ml-1.5 text-sm font-medium tabular-nums ${overview.bottom.change < 0 ? "text-destructive" : "text-success"}`}
                  >
                    {formatPercent(overview.bottom.change)}
                  </span>
                </dd>
              </div>
            </dl>
            <div
              className="mt-4 flex h-2 overflow-hidden rounded-full bg-muted"
              role="img"
              aria-label={`${overview.up} khu vực tăng, ${overview.down} khu vực giảm`}
            >
              <div
                className="bg-success"
                style={{ width: `${(overview.up / overview.total) * 100}%` }}
              />
              <div
                className="ml-auto bg-destructive"
                style={{ width: `${(overview.down / overview.total) * 100}%` }}
              />
            </div>
          </section>
        )}

        <div className="mt-8 grid items-start gap-6 lg:grid-cols-[minmax(0,1fr)_360px]">
          {/* 03–04 · Chọn khu vực, số liệu chính và biểu đồ */}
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
            </div>

            {fellBack && (
              <p className="rounded-lg border border-warning/40 bg-warning/10 px-4 py-2.5 text-sm">
                {district} chưa đủ tin mỗi tuần để có chỉ số riêng. Biểu đồ dưới đây là chỉ số{" "}
                <span className="font-medium">toàn quốc</span>.
              </p>
            )}

            <MarketTrendCard
              key={selected?.key ?? NATIONAL}
              city={city}
              district={dist}
              chartHeight={300}
              detailed
              sampleSize={selected ? selected.n : (nat?.rows ?? undefined)}
            />
          </div>

          <aside className="space-y-4">
            {/* 05 · Điểm đáng chú ý, sinh theo quy tắc từ số liệu đang xem */}
            {series && change != null && (
              <div className="rounded-xl border bg-card p-5">
                <h2 className="flex items-center gap-2 text-sm font-semibold">
                  <Lightbulb className="h-4 w-4 text-ws-seeker" />
                  Điểm đáng chú ý
                </h2>
                <ul className="mt-3 space-y-3 text-sm">
                  {insights({
                    area: selected ? selected.districtName : "toàn quốc",
                    change,
                    weeklyVolatility: selected
                      ? selected.weeklyVolatility
                      : (series.weeklyVolatility ?? null),
                    n: selected ? selected.n : (nat?.rows ?? null),
                    rank: selected?.rank,
                    total: selected ? rows.length : undefined,
                  }).map((it) => (
                    <li key={it.title}>
                      <p className="font-medium">{it.title}</p>
                      <p className="text-muted-foreground">{it.detail}</p>
                    </li>
                  ))}
                </ul>
                <HowCalculated className="mt-4 border-t pt-3" title="Câu hỏi thường gặp">
                  <p>
                    <span className="font-medium text-foreground">+6% nghĩa là gì?</span> Cùng một
                    kiểu nhà, tuần cuối được rao cao hơn tuần đầu khoảng 6%. Đây là mức thay đổi,
                    không phải giá mỗi m².
                  </p>
                  <p>
                    <span className="font-medium text-foreground">
                      Sao không lấy giá trung bình các tin?
                    </span>{" "}
                    Tuần nào có nhiều tin ở khu đắt thì giá trung bình tự tăng dù không căn nào đổi
                    giá. So cùng một kiểu nhà thì tránh được sai lệch này.
                  </p>
                  <p>
                    <span className="font-medium text-foreground">Mức biến động giá là gì?</span>{" "}
                    Giá rao lên xuống nhiều hay ít giữa các tuần. Đây không phải độ tin cậy của chỉ
                    số.
                  </p>
                  <p>
                    <span className="font-medium text-foreground">
                      Có dự báo giá sắp tới không?
                    </span>{" "}
                    Không. Dữ liệu chỉ có vài tháng nên trang chỉ mô tả những gì đã xảy ra.
                  </p>
                </HowCalculated>
              </div>
            )}

            {/* 06 · Quy đổi giá trị căn nhà theo chỉ số */}
            {change != null && fromWeek && toWeek && (
              <ValueConverter
                change={change}
                area={selected ? selected.districtName : "toàn quốc"}
                fromWeek={fromWeek}
                toWeek={toWeek}
              />
            )}
          </aside>
        </div>

        {/* 07 · Bảng so sánh các khu vực */}
        <AreaTable
          rows={rows}
          loading={areasQ.isLoading}
          selectedKey={selected?.key}
          onPick={pick}
        />
      </div>
    </div>
  );
}

/** Người dùng tự nhập giá căn nhà ở đầu kỳ, thay cho một ví dụ cố định. */
function ValueConverter({
  change,
  area,
  fromWeek,
  toWeek,
}: {
  change: number;
  area: string;
  fromWeek: string;
  toWeek: string;
}) {
  const [raw, setRaw] = useState("5");
  const value = Number(raw.replace(",", "."));
  const valid = Number.isFinite(value) && value > 0 && value <= 1000;
  const r = valid ? convertValue(value, change) : null;

  return (
    <div className="rounded-xl border bg-card p-5">
      <h2 className="text-sm font-semibold">Quy đổi giá trị căn nhà theo chỉ số</h2>
      <p className="mt-1 text-xs text-muted-foreground">
        Khu vực: {area} · {fullWeek(fromWeek)} – {fullWeek(toWeek)}
      </p>
      <label htmlFor="csg-gia" className="mt-4 block text-sm font-medium">
        Giá căn nhà ở đầu kỳ
      </label>
      <div className="mt-1.5 flex items-center gap-2">
        <Input
          id="csg-gia"
          inputMode="decimal"
          value={raw}
          onChange={(e) => setRaw(e.target.value)}
          className="w-28 tabular-nums"
        />
        <span className="text-sm text-muted-foreground">tỷ đồng</span>
      </div>
      {r ? (
        <div className="mt-4 rounded-lg bg-muted/50 p-3">
          <p className="text-xs text-muted-foreground">Quy đổi theo chỉ số cuối kỳ</p>
          <p className="text-2xl font-semibold tabular-nums">{formatTy(r.after)}</p>
          <p
            className={`text-sm font-medium tabular-nums ${r.delta >= 0 ? "text-success" : "text-destructive"}`}
          >
            {formatTy(r.delta, true)} ({formatPercent(change)})
          </p>
        </div>
      ) : (
        <p className="mt-3 text-sm text-destructive">Nhập một số tiền lớn hơn 0, tính bằng tỷ.</p>
      )}
      <p className="mt-3 text-xs text-muted-foreground">
        Đây là phép quy đổi theo chỉ số giá rao của khu vực, không phải định giá căn nhà hay dự báo
        giá tương lai.
      </p>
      <Link
        to="/dinh-gia"
        className="mt-4 flex items-center justify-between gap-3 rounded-lg border p-3 text-sm transition-colors hover:bg-accent/50"
      >
        <span className="flex items-center gap-2 font-medium">
          <Calculator className="h-4 w-4 text-ws-seeker" />
          Ước tính giá căn nhà của bạn
        </span>
        <ArrowRight className="h-4 w-4 shrink-0 text-muted-foreground" />
      </Link>
    </div>
  );
}

type SortKey = "change-desc" | "change-asc" | "n-desc";

/** Bảng so sánh: tìm theo tên, lọc theo thành phố, sắp xếp; thứ hạng giữ theo mức tăng. */
function AreaTable({
  rows,
  loading,
  selectedKey,
  onPick,
}: {
  rows: AreaRow[];
  loading: boolean;
  selectedKey?: string;
  onPick: (key: string) => void;
}) {
  const [q, setQ] = useState("");
  const [cityFilter, setCityFilter] = useState(ALL_CITIES);
  const [sort, setSort] = useState<SortKey>("change-desc");

  const cities = useMemo(
    () => [...new Set(rows.map((r) => r.provinceName))].sort((a, b) => a.localeCompare(b, "vi")),
    [rows],
  );

  const shown = useMemo(() => {
    const needle = q.trim().toLocaleLowerCase("vi");
    const list = rows.filter(
      (r) =>
        (cityFilter === ALL_CITIES || r.provinceName === cityFilter) &&
        (!needle || r.districtName.toLocaleLowerCase("vi").includes(needle)),
    );
    const by: Record<SortKey, (a: AreaRow, b: AreaRow) => number> = {
      "change-desc": (a, b) => b.changePoints - a.changePoints,
      "change-asc": (a, b) => a.changePoints - b.changePoints,
      "n-desc": (a, b) => b.n - a.n,
    };
    return [...list].sort(by[sort]);
  }, [rows, q, cityFilter, sort]);

  const maxAbs = Math.max(1, ...rows.map((r) => Math.abs(r.changePoints)));

  return (
    <section className="mt-12" aria-labelledby="csg-bang">
      <h2 id="csg-bang" className="text-lg font-semibold tracking-tight">
        So sánh biến động giá theo khu vực
      </h2>
      <p className="mt-1 max-w-[70ch] text-sm text-muted-foreground">
        Mức thay đổi giá rao từ tuần đầu tới tuần cuối. Khu vực <em>biến động mạnh</em> có giá lên
        xuống thất thường giữa các tuần, nên mức thay đổi ở đó chỉ nên xem là tham khảo. Bấm tên khu
        vực để xem biểu đồ.
      </p>

      <div className="mt-4 flex flex-wrap items-center gap-3">
        <div className="relative">
          <Search className="pointer-events-none absolute top-1/2 left-2.5 h-4 w-4 -translate-y-1/2 text-muted-foreground" />
          <Input
            value={q}
            onChange={(e) => setQ(e.target.value)}
            placeholder="Tìm khu vực"
            aria-label="Tìm khu vực"
            className="w-56 pl-8"
          />
        </div>
        <Select value={cityFilter} onValueChange={setCityFilter}>
          <SelectTrigger className="w-52" aria-label="Lọc theo thành phố">
            <SelectValue />
          </SelectTrigger>
          <SelectContent>
            <SelectItem value={ALL_CITIES}>Tất cả thành phố</SelectItem>
            {cities.map((c) => (
              <SelectItem key={c} value={c}>
                {shortProvince(c)}
              </SelectItem>
            ))}
          </SelectContent>
        </Select>
        <Select value={sort} onValueChange={(v) => setSort(v as SortKey)}>
          <SelectTrigger className="w-52" aria-label="Sắp xếp">
            <ArrowDownUp className="mr-1.5 h-4 w-4 text-muted-foreground" />
            <SelectValue />
          </SelectTrigger>
          <SelectContent>
            <SelectItem value="change-desc">Tăng nhiều nhất</SelectItem>
            <SelectItem value="change-asc">Giảm nhiều nhất</SelectItem>
            <SelectItem value="n-desc">Nhiều tin nhất</SelectItem>
          </SelectContent>
        </Select>
      </div>

      <div className="mt-4 overflow-x-auto rounded-xl border bg-card">
        {loading ? (
          <div className="space-y-2 p-4">
            {Array.from({ length: 6 }).map((_, i) => (
              <Skeleton key={i} className="h-8 w-full" />
            ))}
          </div>
        ) : rows.length === 0 ? (
          <p className="p-6 text-sm text-muted-foreground">
            Chưa có chỉ số theo khu vực. Vui lòng quay lại sau.
          </p>
        ) : shown.length === 0 ? (
          <p className="p-6 text-sm text-muted-foreground">Không có khu vực nào khớp.</p>
        ) : (
          <table className="w-full min-w-[720px] text-sm">
            <thead>
              <tr className="border-b text-left text-xs tracking-wide text-muted-foreground uppercase">
                <th className="px-4 py-2.5 font-medium">Hạng</th>
                <th className="px-4 py-2.5 font-medium">Khu vực</th>
                <th className="px-4 py-2.5 font-medium">Thay đổi giá rao</th>
                <th className="px-4 py-2.5 font-medium">Mức biến động giá</th>
                <th className="px-4 py-2.5 text-right font-medium">Số tin dùng tính chỉ số</th>
              </tr>
            </thead>
            <tbody>
              {shown.map((r) => {
                const up = r.changePoints >= 0;
                const here = r.key === selectedKey;
                const st = stability(r.weeklyVolatility);
                return (
                  <tr
                    key={r.key}
                    className={`border-b last:border-0 ${here ? "bg-ws-seeker-soft" : "hover:bg-muted/40"}`}
                  >
                    <td className="px-4 py-2.5 text-muted-foreground tabular-nums">{r.rank}</td>
                    <td className="px-4 py-2.5">
                      <button
                        type="button"
                        onClick={() => onPick(r.key)}
                        className="text-left font-medium hover:underline focus-visible:underline focus-visible:outline-none"
                      >
                        {r.districtName}
                      </button>
                      <span className="ml-1.5 text-xs text-muted-foreground">
                        {shortProvince(r.provinceName)}
                      </span>
                    </td>
                    <td className="px-4 py-2.5">
                      <div className="flex items-center gap-3">
                        <span
                          className={`inline-flex w-20 items-center gap-1 font-medium tabular-nums ${up ? "text-success" : "text-destructive"}`}
                        >
                          {up ? (
                            <TrendingUp className="h-3.5 w-3.5" />
                          ) : (
                            <TrendingDown className="h-3.5 w-3.5" />
                          )}
                          {formatPercent(r.changePoints)}
                        </span>
                        <span className="h-1.5 w-28 overflow-hidden rounded-full bg-muted">
                          <span
                            className={`block h-full rounded-full ${up ? "bg-success" : "bg-destructive"}`}
                            style={{ width: `${(Math.abs(r.changePoints) / maxAbs) * 100}%` }}
                          />
                        </span>
                      </div>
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
  );
}
