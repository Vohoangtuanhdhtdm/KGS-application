import { useMutation, useQuery } from "@tanstack/react-query";
import { Loader2, Sparkles, TrendingDown, TrendingUp } from "lucide-react";
import { valuationApi, type ValuationRequest } from "@/lib/api/valuation";
import { formatCurrency } from "@/lib/format";
import { comparePriceToBand } from "@/lib/priceBand";
import { confidenceLabel } from "@/lib/confidenceLabel";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";

const CONFIDENCE_TONE: Record<string, string> = {
  cao: "bg-success/15 text-success border-success/30",
  "trung bình": "bg-warning/20 text-warning border-warning/40",
  thấp: "bg-muted text-muted-foreground border-border",
};

interface Props {
  /** Dữ liệu hiện có trên biểu mẫu. */
  input: ValuationRequest | null;
  /** Giá người dùng đang nhập, để đối chiếu. null hoặc 0 nghĩa là chưa nhập. */
  currentPrice: number | null;
}

/**
 * Ô giá tham khảo cạnh trường giá bán.
 *
 * Ba nguyên tắc, và cả ba đều là chuyện nói thật:
 *
 * 1. **Không tự chạy.** Người dùng phải chủ động bấm. Một con số tự nhảy ra trong lúc họ
 *    đang gõ sẽ neo suy nghĩ của họ vào đó, kể cả khi họ biết rõ căn nhà hơn mô hình.
 * 2. **Không bao giờ chỉ một con số.** Luôn kèm khoảng và mức tin cậy — một con số trần
 *    trụi khiến người đọc mặc định coi nó chính xác tới từng đồng.
 * 3. **Nói rõ sai số của chính mô hình.** Dòng cuối ghi thẳng MdAPE đo được, thay vì để
 *    người dùng tự đoán con số này đáng tin tới đâu.
 *
 * Dịch vụ định giá không chạy thì cả ô này biến mất, không hiện lỗi: đây là gợi ý thêm,
 * không phải thứ cần cho việc đăng tin.
 */
export function PriceSuggestion({ input, currentPrice }: Props) {
  const info = useQuery({
    queryKey: ["valuation-model-info"],
    queryFn: valuationApi.modelInfo,
    staleTime: 10 * 60_000,
    retry: false,
  });

  const estimate = useMutation({
    mutationFn: () => valuationApi.estimate(input!),
  });

  // Chưa biết dịch vụ có sống không, hoặc biết là không sống → không hiện gì.
  if (!info.data?.available) return null;

  const ready = input != null && input.area > 0 && !!input.city && !!input.district;
  const r = estimate.data;

  /* Đối chiếu giá người dùng nhập với KHOẢNG của mô hình, không phải với điểm giữa.
   *
   * Bản trước so với điểm giữa rồi cảnh báo khi lệch ≥15%. Hai vấn đề:
   *
   * 1. Ngưỡng đó nằm DƯỚI sai số của chính mô hình. Sai số trung vị đo được là 17,4%, và
   *    chỉ 31% dự đoán rơi trong ±10%. Nói cách khác, phân nửa số lần cảnh báo bật lên là
   *    do mô hình sai chứ không phải người dùng sai. Cảnh báo sai nhiều lần thì người dùng
   *    học được cách bỏ qua nó, kể cả lần nó đúng.
   *
   * 2. Nó bỏ qua `confidence`, trong khi mô hình đã tự nói nó chắc chắn tới đâu. Khoảng
   *    trả về là khoảng 80% đã hiệu chỉnh bằng split conformal (ml-service/training/
   *    calibrate_interval.py): khoảng -28%..+39% khi tin cậy cao, rộng hơn nhiều khi thấp.
   *    Lệch 20% vì thế là chuyện bình thường — không đáng một lời cảnh báo.
   *
   * Ở đây dùng đúng khoảng đó làm ngưỡng. Vượt ra ngoài khoảng mới nói, và nói mạnh hơn khi
   * vượt xa. Mô hình tự nhận độ tin cậy THẤP thì im lặng — nó đang nói rằng nó không biết,
   * và cảnh báo dựa trên một ước tính không đáng tin còn tệ hơn không cảnh báo. */
  // Quy tắc so sánh nằm ở lib/priceBand.ts — dùng chung với trang tra cứu /dinh-gia.
  const doLech = comparePriceToBand(r, currentPrice);

  return (
    <div className="rounded-md border bg-muted/30 p-3 space-y-2.5">
      <div className="flex items-center justify-between gap-2">
        <span className="text-sm font-medium inline-flex items-center gap-1.5">
          <Sparkles className="h-4 w-4 text-primary" />
          Giá tham khảo
        </span>
        <Button
          type="button"
          size="sm"
          variant="outline"
          disabled={!ready || estimate.isPending}
          onClick={() => estimate.mutate()}
        >
          {estimate.isPending && <Loader2 className="h-3.5 w-3.5 mr-1.5 animate-spin" />}
          {r ? "Ước tính lại" : "Xem giá tham khảo"}
        </Button>
      </div>

      {!ready && (
        <p className="text-xs text-muted-foreground">
          Nhập diện tích và chọn tỉnh/thành, quận/huyện để xem giá tham khảo.
        </p>
      )}

      {estimate.isError && (
        <p className="text-xs text-muted-foreground">
          Chưa lấy được giá tham khảo. Bạn vẫn đăng tin bình thường.
        </p>
      )}

      {r && (
        <div className="space-y-2">
          <div className="flex items-baseline gap-2 flex-wrap">
            <span className="text-xl font-semibold">
              {formatCurrency(r.price, { compact: true })}
            </span>
            <span className="text-sm text-muted-foreground">
              ({formatCurrency(r.priceLow, { compact: true })} –{" "}
              {formatCurrency(r.priceHigh, { compact: true })})
            </span>
            <Badge
              variant="outline"
              className={`font-normal ${CONFIDENCE_TONE[r.confidence] ?? ""}`}
            >
              Độ tin cậy {confidenceLabel(r.confidence)}
            </Badge>
          </div>

          <p className="text-xs text-muted-foreground">
            Khoảng {formatCurrency(r.pricePerM2, { compact: true })}/m².
            {r.areaMedianPricePerM2 != null && r.areaSampleSize > 0 && (
              <>
                {" "}
                Mặt bằng khu vực {formatCurrency(r.areaMedianPricePerM2, { compact: true })}/m² (từ{" "}
                {r.areaSampleSize.toLocaleString("vi-VN")} tin đăng).
              </>
            )}
          </p>

          {doLech && (
            <div
              className={`rounded-md border px-2.5 py-2 text-xs ${
                doLech.manh ? "border-warning/40 bg-warning/10" : "border-border bg-muted/40"
              }`}
            >
              <p className="inline-flex items-start gap-1.5 font-medium">
                {doLech.huong === "cao" ? (
                  <TrendingUp className="h-3.5 w-3.5 shrink-0 mt-0.5 text-warning" />
                ) : (
                  <TrendingDown className="h-3.5 w-3.5 shrink-0 mt-0.5 text-info" />
                )}
                <span>
                  Giá bạn nhập {doLech.huong === "cao" ? "cao hơn" : "thấp hơn"} giá ước tính{" "}
                  {doLech.phanTram}%, ngoài khoảng giá tham khảo.
                </span>
              </p>
              {/* Nói hậu quả, không chỉ nói con số. Người đăng cần biết điều này ảnh hưởng
                  gì tới tin của họ thì mới có lý do để cân nhắc lại. */}
              <p className="mt-1 text-muted-foreground">
                {doLech.manh
                  ? doLech.huong === "cao"
                    ? "Cao hơn khá nhiều so với mặt bằng khu vực. Tin có giá cao hơn hẳn thường ít người liên hệ và có thể bị trả về khi duyệt."
                    : "Thấp hơn hẳn mặt bằng khu vực. Nếu không cố ý, hãy kiểm tra lại đơn vị giá vì nhầm triệu với nghìn là lỗi thường gặp."
                  : "Mức giá này vẫn có thể hợp lý nếu căn nhà có ưu điểm riêng. Hãy nêu rõ ưu điểm đó trong phần mô tả."}
              </p>
            </div>
          )}

          {r.notes.map((n) => (
            <p key={n} className="text-xs text-muted-foreground">
              {n}
            </p>
          ))}

          {info.data.mdape != null && (
            <p className="text-[11px] text-muted-foreground border-t pt-2">
              Ước tính dựa trên hơn 600.000 tin rao bán và thường chênh khoảng{" "}
              {Math.round(info.data.mdape)}% so với giá rao thực tế. Kết quả chỉ để tham khảo, không
              thay thế thẩm định.
            </p>
          )}
        </div>
      )}
    </div>
  );
}
