import { useQuery } from "@tanstack/react-query";
import { Bar, BarChart, CartesianGrid, ResponsiveContainer, Tooltip, XAxis, YAxis } from "recharts";
import { Mic } from "lucide-react";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Skeleton } from "@/components/ui/skeleton";
import { adminVoiceUsageApi, type VoiceUsage } from "@/lib/api/admin";
import { getErrorMessage } from "@/lib/api/errors";
import { formatTokens, usageLevel } from "@/lib/voiceUsageLevel";

const LEVEL_CLASS = {
  ok: "",
  warn: "font-medium text-warning",
  over: "font-medium text-destructive",
} as const;

/** "dd/MM HH:mm" theo giờ Việt Nam. */
const vnTime = (iso: string) =>
  new Intl.DateTimeFormat("vi-VN", {
    timeZone: "Asia/Ho_Chi_Minh",
    day: "2-digit",
    month: "2-digit",
    hour: "2-digit",
    minute: "2-digit",
    hour12: false,
  }).format(new Date(iso));

/**
 * Thẻ "Trợ lý giọng nói KiGi" trên trang Tổng quan: số phiên, phút nói, token Gemini hôm nay và 7
 * ngày, so với giới hạn cấu hình (nếu có). Truy vấn riêng: thẻ lỗi thì phần còn lại của trang vẫn
 * chạy.
 */
export function VoiceUsageCard() {
  const q = useQuery({ queryKey: ["admin-voice-usage"], queryFn: adminVoiceUsageApi.get });

  return (
    <Card>
      <CardHeader className="pb-2">
        <CardTitle className="flex items-center gap-2 text-base">
          <Mic className="h-4 w-4" /> Trợ lý giọng nói KiGi
        </CardTitle>
        <p className="text-xs text-muted-foreground">
          Số do BigFortune tự đếm; hạn mức thật xem trên Google AI Studio.
        </p>
      </CardHeader>
      <CardContent>
        {q.isLoading && <Skeleton className="h-48 w-full" />}
        {q.error && <p className="text-sm text-destructive">{getErrorMessage(q.error)}</p>}
        {q.data && <VoiceUsageBody u={q.data} />}
      </CardContent>
    </Card>
  );
}

function VoiceUsageBody({ u }: { u: VoiceUsage }) {
  if (!u.trackingSince)
    return (
      <p className="text-sm text-muted-foreground">Chưa có phiên nào kể từ khi bắt đầu theo dõi.</p>
    );

  const sessionLevel = usageLevel(u.today.sessions, u.dailySessionLimit);
  const tokenLevel = usageLevel(u.today.tokens, u.dailyTokenLimit);
  const rows: { label: string; today: string; week: string; cls?: string }[] = [
    {
      label: "Phiên đã mở",
      today:
        u.dailySessionLimit && u.dailySessionLimit > 0
          ? `${u.today.sessions} / ${u.dailySessionLimit}`
          : String(u.today.sessions),
      week: String(u.last7Days.sessions),
      cls: sessionLevel ? LEVEL_CLASS[sessionLevel] : "",
    },
    {
      label: "Phút nói chuyện",
      today: String(u.today.minutes),
      week: String(u.last7Days.minutes),
    },
    {
      label: "Token Gemini",
      today:
        u.dailyTokenLimit && u.dailyTokenLimit > 0
          ? `${formatTokens(u.today.tokens)} / ${formatTokens(u.dailyTokenLimit)}`
          : formatTokens(u.today.tokens),
      week: formatTokens(u.last7Days.tokens),
      cls: tokenLevel ? LEVEL_CLASS[tokenLevel] : "",
    },
    {
      label: "Gemini từ chối (hết hạn mức)",
      today: String(u.today.geminiQuota),
      week: String(u.last7Days.geminiQuota),
      cls: u.today.geminiQuota > 0 ? LEVEL_CLASS.over : "",
    },
    {
      label: "Gemini lỗi khác",
      today: String(u.today.geminiErrors),
      week: String(u.last7Days.geminiErrors),
    },
    {
      label: "Bị chặn do mở quá nhiều phiên",
      today: String(u.today.rateLimited),
      week: String(u.last7Days.rateLimited),
    },
  ];
  const chart = u.daily.map((d) => ({
    label: `${d.date.slice(8, 10)}/${d.date.slice(5, 7)}`,
    v: d.sessions,
  }));

  return (
    <div className="grid gap-5 lg:grid-cols-[minmax(0,1fr)_minmax(0,1.2fr)]">
      <div>
        <table className="w-full text-sm">
          <thead>
            <tr className="text-xs text-muted-foreground">
              <th className="pb-1 text-left font-normal" />
              <th className="pb-1 text-right font-normal">Hôm nay</th>
              <th className="pb-1 text-right font-normal">7 ngày</th>
            </tr>
          </thead>
          <tbody>
            {rows.map((r) => (
              <tr key={r.label} className="border-t">
                <td className="py-1.5">{r.label}</td>
                <td className={`py-1.5 text-right tabular-nums ${r.cls ?? ""}`}>{r.today}</td>
                <td className="py-1.5 text-right tabular-nums">{r.week}</td>
              </tr>
            ))}
          </tbody>
        </table>
        {u.lastQuotaErrorAt && (
          <p className="mt-2 text-xs text-muted-foreground">
            Lần cuối Gemini báo hết hạn mức: {vnTime(u.lastQuotaErrorAt)}
          </p>
        )}
        {(u.dailySessionLimit || u.dailyTokenLimit) && (
          <p className="mt-1 text-xs text-muted-foreground">
            Giới hạn ngày theo cấu hình máy chủ; từ 80% đổi màu cảnh báo.
          </p>
        )}
      </div>
      <div>
        <p className="mb-1 text-xs text-muted-foreground">Số phiên mỗi ngày, 14 ngày gần nhất</p>
        <ResponsiveContainer width="100%" height={180}>
          <BarChart
            data={chart}
            margin={{ top: 4, right: 4, left: 0, bottom: 0 }}
            barCategoryGap={2}
          >
            <CartesianGrid strokeDasharray="3 3" vertical={false} className="stroke-border" />
            <XAxis
              dataKey="label"
              tick={{ fontSize: 11, fill: "var(--color-muted-foreground)" }}
              tickLine={false}
              axisLine={{ stroke: "var(--color-border)" }}
              interval="preserveStartEnd"
              minTickGap={24}
            />
            <YAxis
              allowDecimals={false}
              tick={{ fontSize: 11, fill: "var(--color-muted-foreground)" }}
              tickLine={false}
              axisLine={false}
              width={28}
            />
            <Tooltip
              contentStyle={{
                background: "var(--color-popover)",
                border: "1px solid var(--color-border)",
                borderRadius: 8,
                fontSize: 12,
                color: "var(--color-popover-foreground)",
              }}
              cursor={{ fill: "var(--color-muted)", opacity: 0.6 }}
              formatter={(v: number) => [`${v} phiên`, ""]}
              separator=""
            />
            <Bar dataKey="v" fill="var(--color-chart-1)" radius={[4, 4, 0, 0]} maxBarSize={22} />
          </BarChart>
        </ResponsiveContainer>
      </div>
    </div>
  );
}
