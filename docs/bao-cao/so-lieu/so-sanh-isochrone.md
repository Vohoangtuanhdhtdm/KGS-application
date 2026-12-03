# So sánh vùng đi lại (isochrone) và vòng tròn bán kính

Nguồn: dữ liệu mô phỏng (`SeedCorpusController`), CSDL `bigfortune_eval`; vùng isochrone từ Mapbox Isochrone API, hồ sơ `driving`, 15 phút. Vòng tròn có bán kính bằng khoảng cách trung bình từ điểm gốc đến các đỉnh đa giác isochrone. Đếm bằng `GET /api/listings/search` (tham số `radiusMeters`, `within`, hoặc cả hai) trên tin đã duyệt.

| Điểm gốc | Đỉnh đa giác (gốc / gửi) | Bán kính tương đương (m) | Trong vòng tròn | Trong isochrone | Trong cả hai | Chỉ vòng tròn | Chỉ isochrone |
|---|---|---|---|---|---|---|---|
| Trung tâm Quận 1 | 324 / 244 | 3.387 | 7.869 | 7.300 | 6.769 | 1.100 | 531 |
| Bình Thạnh | 392 / 296 | 3.327 | 4.004 | 4.357 | 3.813 | 191 | 544 |
| Thủ Đức | 439 / 257 | 4.654 | 1.993 | 1.993 | 1.993 | 0 | 0 |

## Nhận xét (chỉ dựa trên số đếm)

- Trung tâm Quận 1: vòng tròn có 7.869 tin, trong đó 1.100 tin (14,0%) nằm ngoài vùng isochrone; vùng isochrone có 7.300 tin, trong đó 531 tin (7,3%) nằm ngoài vòng tròn.
- Bình Thạnh: vòng tròn có 4.004 tin, trong đó 191 tin (4,8%) nằm ngoài vùng isochrone; vùng isochrone có 4.357 tin, trong đó 544 tin (12,5%) nằm ngoài vòng tròn.
- Thủ Đức: vòng tròn có 1.993 tin, trong đó 0 tin (0,0%) nằm ngoài vùng isochrone; vùng isochrone có 1.993 tin, trong đó 0 tin (0,0%) nằm ngoài vòng tròn.

Đa giác có hơn 300 đỉnh được đơn giản hoá (Douglas-Peucker, giữ hình dạng) trước khi gửi qua tham số `within` vì API giới hạn 300 điểm: Trung tâm Quận 1 từ 324 xuống 244 đỉnh; Bình Thạnh từ 392 xuống 296 đỉnh; Thủ Đức từ 439 xuống 257 đỉnh.

Hạn chế: dữ liệu mô phỏng rải trong ô vuông ±0,018° quanh tâm quận (`SeedCorpusController.cs`), nên số đếm phản ánh cách sinh dữ liệu, không phải phân bố thật của thị trường.
