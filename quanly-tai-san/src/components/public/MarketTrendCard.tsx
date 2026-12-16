import { useState } from "react";
import { useQuery } from "@tanstack/react-query";
import {
  Area,
  AreaChart,
  CartesianGrid,
  Line,
  ReferenceLine,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from "recharts";
import { TrendingDown, TrendingUp } from "lucide-react";
import { priceIndexApi } from "@/lib/api/priceIndex";
import { priceAxis } from "@/lib/priceAxis";
import {
  formatPercent,
  fullWeek,
  indexToPercent,
  stability,
  summarySentence,
  weekChanges,
} from "@/lib/priceIndexText";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { HowCalculated } from "@/components/common/HowCalculated";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Skeleton } from "@/components/ui/skeleton";

/* Màu lấy từ token, không viết cứng.
   Trước đây là "#7c3aed" (tím) và "#94a3b8" — tím không có trong bảng màu của sản phẩm, và
   cả hai đều là giá trị cố định nên ở giao diện tối chúng không đổi theo nền. Chỉ số này nói
   về GIÁ, nên nó dùng đúng màu giá của hệ thống. */
const HEDONIC = "var(--color-price)";
const NAIVE = "var(--color-muted-foreground)";

/** Nhãn trục tung: "+4%", "−2%", "0%". */
function axisPercent(t: number) {
  const r = Math.round(t);
  return r === 0 ? "0%" : `${r > 0 ? "+" : "−"}${Math.abs(r)}%`;
}

/** "16/06" — 17 mốc tuần, ghi đủ năm thì nhãn chồng lên nhau. */
function shortWeek(iso: string) {
  const d = new Date(iso);
  return `${String(d.getDate()).padStart(2, "0")}/${String(d.getMonth() + 1).padStart(2, "0")}`;
}

function naiveValues(rows: { naive: number | null }[]) {
  return rows.flatMap((r) => (r.naive == null ? [] : [r.naive]));
}

/**
 * Xu hướng giá khu vực trên trang chi tiết tin đăng.
 *
 * Chỉ số này là **hedonic**, không phải trung vị giá theo tuần. Khác biệt quan trọng: trung
 * vị thô lên xuống theo việc tuần đó tình cờ có nhiều tin ở quận đắt hay quận rẻ, chứ không
 * theo giá thị trường. Chỉ số hedonic đã trừ đi ảnh hưởng của quận, diện tích, loại hình,
 * số phòng — nên nó trả lời đúng câu cần hỏi: "cùng một căn nhà như thế, tuần này đắt hơn
 * hay rẻ hơn?"
 *
 * Nút "Xem cách tính" bật đường trung vị thô lên để người xem thấy tận mắt khoảng cách giữa
 * hai đường. Khoảng cách đó chính là phần biến động giả do đổi cơ cấu tin đăng.
 *
 * Người xem không cần biết "mốc 100": biểu đồ vẽ PHẦN TRĂM thay đổi so với tuần đầu, và đầu
 * thẻ có một câu nói thẳng giá rao tăng hay giảm bao nhiêu, trong khoảng thời gian nào.
 */
export function MarketTrendCard({
  city,
  district,
  chartHeight = 200,
  detailed = false,
  sampleSize,
}: {
  city: string;
  district: string;
  /** Trang /chi-so-gia: thêm hàng số liệu chính (mức thay đổi, giai đoạn, số tin, mức biến
      động). Trang chi tiết tin chỉ cần câu tóm tắt và nhãn phần trăm nhỏ. */
  detailed?: boolean;
  /** Số tin dùng tính chỉ số của khu vực (bảng quận đã có). Trường `rows` của API là tổng số
      tin của cả lần dựng chỉ số, nên với một quận không dùng được. */
  sampleSize?: number;
  /** Trên trang chi tiết tin đây là thông tin phụ nên thấp; trang /chi-so-gia cho nó cao hơn. */
  chartHeight?: number;
}) {
  const [showNaive, setShowNaive] = useState(false);

  const query = useQuery({
    queryKey: ["price-index", city, district],
    queryFn: () => priceIndexApi.get(city, district),
    staleTime: 30 * 60_000,
    retry: false,
  });

  if (query.isLoading) {
    return (
      <Card>
        <CardHeader>
          <CardTitle className="text-base">Chỉ số giá rao bán</CardTitle>
        </CardHeader>
        <CardContent>
          <Skeleton className="h-48 w-full" />
        </CardContent>
      </Card>
    );
  }

  // Dịch vụ chỉ số không chạy hoặc chưa dựng chỉ số → ẩn hẳn thẻ này, không hiện lỗi.
  // Đây là thông tin thêm, không phải nội dung của tin đăng.
  if (query.isError || !query.data?.available || query.data.points.length < 4) return null;

  const d = query.data;
  const isDistrict = d.scope !== "toàn quốc";
  const change = d.changePoints ?? 0;
  const up = change >= 0;

  const fromWeek = d.baseWeek ?? d.points[0].weekStart;
  const toWeek = d.points[d.points.length - 1].weekStart;
  const area = isDistrict ? district : "toàn quốc";

  const naiveByWeek = new Map(d.naivePoints.map((p) => [p.weekStart, indexToPercent(p.index)]));
  const wc = weekChanges(d.points.map((p) => p.index));
  const rows = d.points.map((p, i) => ({
    label: shortWeek(p.weekStart),
    week: fullWeek(p.weekStart),
    hedonic: indexToPercent(p.index),
    vsPrev: wc[i].vsPrev,
    naive: naiveByWeek.get(p.weekStart) ?? null,
    n: p.count,
  }));
  type Row = (typeof rows)[number];
  const st = d.weeklyVolatility != null ? stability(d.weeklyVolatility) : null;

  const axis = priceAxis([...rows.map((r) => r.hedonic), ...(showNaive ? naiveValues(rows) : [])]);

  return (
    <Card>
      <CardHeader className="pb-3">
        <div className="flex items-start justify-between gap-3 flex-wrap">
          <CardTitle className="text-base">
            Chỉ số giá rao bán · {isDistrict ? district : "Toàn quốc"}
          </CardTitle>
          {!detailed && (
            <Badge
              variant="outline"
              className={`font-normal gap-1 ${
                up ? "text-success border-success/40" : "text-destructive border-destructive/40"
              }`}
            >
              {up ? (
                <TrendingUp className="h-3.5 w-3.5" />
              ) : (
                <TrendingDown className="h-3.5 w-3.5" />
              )}
              {formatPercent(change)}
            </Badge>
          )}
        </div>
        {/* Thông tin quan trọng nhất của trang phải thấy trong vài giây: mức thay đổi to,
            đặt cạnh giai đoạn, số tin và mức biến động. */}
        {detailed && (
          <dl className="mt-2 grid grid-cols-2 gap-x-6 gap-y-3 border-y py-3 sm:grid-cols-4">
            <div>
              <dt className="text-xs text-muted-foreground">Thay đổi trong kỳ</dt>
              <dd
                className={`mt-0.5 flex items-center gap-1.5 text-3xl font-semibold tabular-nums ${up ? "text-success" : "text-destructive"}`}
              >
                {up ? <TrendingUp className="h-6 w-6" /> : <TrendingDown className="h-6 w-6" />}
                {formatPercent(change)}
              </dd>
            </div>
            <div>
              <dt className="text-xs text-muted-foreground">Giai đoạn thống kê</dt>
              <dd className="mt-1 text-sm font-medium tabular-nums">
                {fullWeek(fromWeek)}
                <br />
                đến {fullWeek(toWeek)}
              </dd>
            </div>
            <div>
              <dt className="text-xs text-muted-foreground">Số tin dùng tính chỉ số</dt>
              <dd className="mt-1 text-xl font-semibold tabular-nums">
                {(sampleSize ?? d.points.reduce((t, p) => t + p.count, 0)).toLocaleString("vi-VN")}
              </dd>
            </div>
            <div>
              <dt className="text-xs text-muted-foreground">Mức biến động giá</dt>
              <dd className="mt-1 text-sm font-medium">{st ? st.label : "—"}</dd>
              {st && <dd className="text-xs text-muted-foreground">{st.hint}</dd>}
            </div>
          </dl>
        )}
        <p className="text-sm text-foreground">
          {summarySentence({ change, fromWeek, toWeek, area })}
        </p>
      </CardHeader>

      <CardContent className="space-y-3">
        <ResponsiveContainer width="100%" height={chartHeight}>
          <AreaChart data={rows} margin={{ top: 5, right: 8, left: 0, bottom: 0 }}>
            <defs>
              <linearGradient id="hedFill" x1="0" y1="0" x2="0" y2="1">
                <stop offset="0%" stopColor={HEDONIC} stopOpacity={0.25} />
                <stop offset="100%" stopColor={HEDONIC} stopOpacity={0} />
              </linearGradient>
            </defs>
            <CartesianGrid strokeDasharray="3 3" vertical={false} className="stroke-border" />
            {/* interval="preserveStartEnd" thay cho interval={2}: số nhãn tự giãn theo bề
                rộng thật, và luôn giữ mốc đầu/cuối — với interval cố định, khung hẹp vẫn cố
                vẽ đủ nhãn nên chúng chồng lên nhau. */}
            <XAxis
              dataKey="label"
              tick={{ fontSize: 11, fill: "var(--color-muted-foreground)" }}
              tickLine={false}
              axisLine={{ stroke: "var(--color-border)" }}
              interval="preserveStartEnd"
              minTickGap={28}
            />
            <YAxis
              tick={{ fontSize: 11, fill: "var(--color-muted-foreground)" }}
              tickLine={false}
              axisLine={false}
              width={44}
              domain={axis.domain}
              ticks={axis.ticks}
              allowDecimals={false}
              tickFormatter={axisPercent}
            />
            <ReferenceLine
              y={0}
              stroke="var(--color-muted-foreground)"
              strokeDasharray="2 4"
              label={{
                value: "Tuần đầu",
                position: "insideTopLeft",
                fontSize: 11,
                fill: "var(--color-muted-foreground)",
              }}
            />
            {/* Tooltip mặc định của Recharts là hộp trắng viền xám cứng — ở giao diện tối nó
                thành một mảng trắng chói giữa nền tối. Dựng lại bằng token. */}
            <Tooltip
              cursor={{ stroke: "var(--color-border)", strokeWidth: 1 }}
              content={({ active, payload }) => {
                const r = active && payload?.[0] ? (payload[0].payload as Row) : null;
                if (!r) return null;
                return (
                  <div
                    className="rounded-lg border px-3 py-2 text-xs"
                    style={{
                      background: "var(--color-popover)",
                      color: "var(--color-popover-foreground)",
                      boxShadow: "var(--shadow-e2)",
                    }}
                  >
                    <p className="mb-1 text-muted-foreground">Tuần {r.week}</p>
                    <p>
                      <span className="font-semibold tabular-nums">{formatPercent(r.hedonic)}</span>{" "}
                      so với tuần đầu
                    </p>
                    {r.vsPrev != null && (
                      <p>
                        <span className="tabular-nums">{formatPercent(r.vsPrev)}</span> so với tuần
                        trước
                      </p>
                    )}
                    {showNaive && r.naive != null && (
                      <p className="text-muted-foreground">
                        Giá phổ biến chưa so cùng loại: {formatPercent(r.naive)}
                      </p>
                    )}
                    <p className="text-muted-foreground">
                      {r.n.toLocaleString("vi-VN")} tin trong tuần
                    </p>
                  </div>
                );
              }}
            />
            {/* Nối thẳng giữa các tuần: mỗi chấm là một tuần có số liệu. Đường cong làm mượt
                gợi ý có giá ở giữa hai tuần trong khi không có. */}
            <Area
              type="linear"
              dataKey="hedonic"
              stroke={HEDONIC}
              strokeWidth={2}
              fill="url(#hedFill)"
              dot={{ r: 2.5, fill: HEDONIC, strokeWidth: 0 }}
              activeDot={{ r: 5 }}
            />
            {showNaive && (
              <Line
                type="linear"
                dataKey="naive"
                stroke={NAIVE}
                strokeWidth={1.5}
                strokeDasharray="4 3"
                dot={false}
              />
            )}
          </AreaChart>
        </ResponsiveContainer>

        {/* Dự báo. Chỉ hiện như một dự báo khi kiểm tra lùi cho thấy nó đáng tin; không thì
            nói thẳng là chưa đủ dữ liệu, thay vì trưng một con số trông chắc chắn. */}
        {d.forecast && (
          <div className="text-xs text-muted-foreground border-t pt-2.5">
            {d.forecast.reliable ? (
              <>
                Dự báo tham khảo tuần tới:{" "}
                <span className="font-medium">{d.forecast.nextIndex}</span> (
                {d.forecast.changePercent > 0 ? "+" : ""}
                {d.forecast.changePercent}%)
              </>
            ) : (
              <>
                Mới có số liệu {d.points.length} tuần nên chưa đủ cơ sở dự báo giá tuần tới. Biểu đồ
                trên thể hiện giá đã ghi nhận, không phải dự báo.
              </>
            )}
          </div>
        )}

        <HowCalculated className="border-t pt-2" title="Phương pháp tính chỉ số giá">
          <p>
            BigFortune so sánh các căn <strong>cùng loại, cùng diện tích, cùng khu vực</strong> qua
            từng tuần, nên con số chỉ tăng khi giá rao thực sự tăng. Về kỹ thuật đây là chỉ số giá
            hedonic, lấy tuần đầu làm mốc 100: mức {formatPercent(change)} ứng với chỉ số{" "}
            {(100 + change).toFixed(1).replace(".", ",")}.
          </p>
          {d.naivePoints.length > 0 && (
            <>
              <p>
                Nếu chỉ lấy mức giá ở giữa của mọi tin mỗi tuần (đường đứt nét), con số sẽ lên xuống
                tuỳ tuần đó có nhiều tin ở khu đắt hay khu rẻ, dù không căn nào đổi giá.
                {d.mixShiftMaxPoints != null && (
                  <>
                    {" "}
                    Ở đây hai đường có lúc chênh nhau tới{" "}
                    {d.mixShiftMaxPoints.toFixed(1).replace(".", ",")}% vì lý do đó.
                  </>
                )}
              </p>
              <Button
                variant="outline"
                size="sm"
                className="h-7 px-2 text-xs"
                onClick={() => setShowNaive((v) => !v)}
              >
                {showNaive ? "Ẩn đường giá chưa so cùng loại" : "Hiện đường giá chưa so cùng loại"}
              </Button>
            </>
          )}
          {d.forecast && !d.forecast.reliable && (
            <p>
              Khi thử dự báo lại các tuần đã qua, kết quả chênh khoảng{" "}
              {d.forecast.backtestMape.toFixed(1).replace(".", ",")}%, chưa đủ cơ sở để đưa ra con
              số cho tuần tới.
            </p>
          )}
          {d.caveats.length > 0 && (
            <ul className="list-disc space-y-1 pl-4">
              {d.caveats.map((c) => (
                <li key={c}>{c}</li>
              ))}
            </ul>
          )}
        </HowCalculated>
      </CardContent>
    </Card>
  );
}
