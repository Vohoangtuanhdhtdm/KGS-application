# Số đo truy vấn trên dữ liệu mô phỏng

Nguồn: dữ liệu mô phỏng (`SeedCorpusController`), CSDL `bigfortune_eval` (23.926 tin đăng, 4.000 tài sản), đã chạy `ANALYZE` trước khi đo. Mỗi truy vấn: lấy câu SQL do EF Core sinh ra từ log `Microsoft.EntityFrameworkCore.Database.Command`, thay tham số bằng giá trị thật rồi chạy `EXPLAIN (ANALYZE, BUFFERS)`; sau đó gọi HTTP tuần tự 5 lần khởi động và 50 lần đo, thời gian tính từ lúc gửi yêu cầu đến khi nhận đủ phản hồi (cùng máy, kết nối `localhost`).

## Cấu hình máy

- CPU: Intel(R) Core(TM) i5-10300H CPU @ 2.50GHz
- RAM: 23,8 GB
- Hệ điều hành: Windows-11-10.0.26300-SP0
- PostgreSQL: 18.1 (cùng máy với API); API chạy cấu hình `Release`, .NET 8, môi trường `Development`
- Chỉ mục không gian: `CREATE INDEX "IX_Assets_Location" ON public."Assets" USING gist ("Location")`

## Kết quả độ trễ (ms)

| Truy vấn | p50 | p95 | Dùng `IX_Assets_Location` |
|---|---|---|---|
| Bán kính 2 km quanh tâm Quận 1 | 48,2 | 68,9 | có |
| Vùng isochrone 15 phút quanh tâm Quận 1 (tham số `within`) | 367,6 | 488,2 | không |
| Vùng isochrone kèm vòng tròn bao ngoài (cách giao diện gửi: `within` + `radiusMeters`) | 324,4 | 348,9 | có |
| Lớp giá/m² một khung nhìn (`price-grid`, loại Thuê, zoom 13) | 53,0 | 77,8 | không |

## Nhận xét (chỉ dựa trên số đo)

- Truy vấn bán kính dùng `IX_Assets_Location` (Bitmap Index Scan với điều kiện `&&` trên cột `Location`).
- Truy vấn chỉ có tham số `within`: bộ lập kế hoạch không dùng `IX_Assets_Location` mà quét tuần tự `Listings` rồi tra `PK_Assets` và lọc `st_intersects`; khi gửi kèm vòng tròn bao ngoài (cách giao diện gọi), kế hoạch dùng lại chỉ mục không gian.
- `price-grid` không có điều kiện không gian trong SQL (khung nhìn được lọc ở phía ứng dụng sau khi đọc tối đa 50.000 dòng), nên không dùng chỉ mục không gian.
- p50/p95 là độ trễ đầu-cuối của HTTP trên một máy, một người dùng, không phải thông lượng dưới tải.


## Bán kính 2 km quanh tâm Quận 1

Yêu cầu: `/api/listings/search?latitude=10.7756&longitude=106.7019&radiusMeters=2000`

Câu SQL do EF Core sinh (tham số giữ nguyên tên):

```sql
SELECT t."Id", t."Slug", t."Title", t."Type", t."Price", t."RentPaymentCycle", t."City", t."District", t."Bedrooms", t."Bathrooms", CASE
    WHEN a0."Id" IS NOT NULL THEN a0."Area"
    ELSE t."Area"
END, a0."Name", (
    SELECT l0."File_Url"
    FROM "ListingImages" AS l0
    WHERE t."Id" = l0."ListingId"
    ORDER BY l0."SortOrder"
    LIMIT 1), t."Location", ST_Distance(t."Location", @__origin_6), t."PublishedAt", t."Price" + COALESCE(t."Terms_ServiceFee", 0.0) + COALESCE(t."Terms_ParkingFee", 0.0) + COALESCE(t."Terms_InternetFee", 0.0), t."Terms_DepositMonths", t."Terms_PetsAllowed", t."Amenities", t."BuildingModelPublished" AND t."FootprintJson" IS NOT NULL, t."Id0", a0."Id", t0."File_Url", t0."Id", (
    SELECT count(*)::int
    FROM "ListingImages" AS l2
    WHERE t."Id" = l2."ListingId"), t."TypeProperty", t."PosterType"
FROM (
    SELECT l."Id", l."Amenities", l."AssetUnitId", l."PosterType", l."Price", l."PublishedAt", l."RentPaymentCycle", l."Slug", l."Title", l."Type", a."Id" AS "Id0", a."Area", a."Bathrooms", a."Bedrooms", a."BuildingModelPublished", a."FootprintJson", a."Location", a."TypeProperty", ST_Distance(a."Location", @__origin_3) AS c, a."City", a."District", l."Terms_DepositMonths", l."Terms_InternetFee", l."Terms_ParkingFee", l."Terms_PetsAllowed", l."Terms_ServiceFee"
    FROM "Listings" AS l
    INNER JOIN "Assets" AS a ON l."AssetId" = a."Id"
    WHERE l."Status" = 2 AND a."Location" IS NOT NULL AND ST_DWithin(a."Location", @__origin_1, @__query_RadiusMeters_Value_2, TRUE)
    ORDER BY ST_Distance(a."Location", @__origin_3), l."Id"
    LIMIT @__p_5 OFFSET @__p_4
) AS t
LEFT JOIN "AssetUnits" AS a0 ON t."AssetUnitId" = a0."Id"
LEFT JOIN (
    SELECT t1."File_Url", t1."Id", t1."ListingId", t1."SortOrder"
    FROM (
        SELECT l1."File_Url", l1."Id", l1."ListingId", ROW_NUMBER() OVER(PARTITION BY l1."ListingId" ORDER BY l1."SortOrder") AS row, l1."SortOrder"
        FROM "ListingImages" AS l1
    ) AS t1
    WHERE t1.row <= 5
) AS t0 ON t."Id" = t0."ListingId"
ORDER BY t.c, t."Id", t."Id0", a0."Id", t0."ListingId", t0."SortOrder"
```

Kế hoạch thực thi (`EXPLAIN (ANALYZE, BUFFERS)`):

```text
Sort  (cost=13379.27..13379.29 rows=6 width=1063) (actual time=63.535..63.539 rows=20.00 loops=1)
  Sort Key: t.c, t."Id", t."Id0", a0."Id", l1."ListingId", l1."SortOrder"
  Sort Method: quicksort  Memory: 37kB
  Buffers: shared hit=5642
  ->  Nested Loop Left Join  (cost=12401.08..13379.20 rows=6 width=1063) (actual time=53.352..63.498 rows=20.00 loops=1)
        Buffers: shared hit=5636
        ->  Merge Right Join  (cost=12400.80..13178.48 rows=6 width=536) (actual time=53.217..62.971 rows=20.00 loops=1)
              Merge Cond: (l1."ListingId" = t."Id")
              Buffers: shared hit=5475
              ->  WindowAgg  (cost=2683.43..3161.95 rows=23926 width=110) (actual time=9.233..18.025 rows=23563.00 loops=1)
                    Window: w1 AS (PARTITION BY l1."ListingId" ORDER BY l1."SortOrder" ROWS UNBOUNDED PRECEDING)
                    Run Condition: (row_number() OVER w1 <= 5)
                    Storage: Memory  Maximum Storage: 17kB
                    Buffers: shared hit=704
                    ->  Sort  (cost=2683.43..2743.25 rows=23926 width=102) (actual time=9.222..11.098 rows=23563.00 loops=1)
                          Sort Key: l1."ListingId", l1."SortOrder"
                          Sort Method: quicksort  Memory: 3487kB
                          Buffers: shared hit=704
                          ->  Seq Scan on "ListingImages" l1  (cost=0.00..943.26 rows=23926 width=102) (actual time=0.021..3.811 rows=23926.00 loops=1)
                                Buffers: shared hit=704
              ->  Sort  (cost=9717.36..9717.38 rows=6 width=434) (actual time=43.928..43.932 rows=20.00 loops=1)
                    Sort Key: t."Id"
                    Sort Method: quicksort  Memory: 33kB
                    Buffers: shared hit=4771
                    ->  Subquery Scan on t  (cost=9717.21..9717.29 rows=6 width=434) (actual time=43.902..43.911 rows=20.00 loops=1)
                          Buffers: shared hit=4771
                          ->  Limit  (cost=9717.21..9717.23 rows=6 width=434) (actual time=43.900..43.903 rows=20.00 loops=1)
                                Buffers: shared hit=4771
                                ->  Sort  (cost=9717.21..9717.23 rows=6 width=434) (actual time=43.899..43.901 rows=20.00 loops=1)
                                      Sort Key: (st_distance(a."Location", '0101000020E6100000FE43FAEDEBAC5A40228E75711B8D2540'::geography, true)), l."Id"
                                      Sort Method: top-N heapsort  Memory: 42kB
                                      Buffers: shared hit=4771
                                      ->  Nested Loop  (cost=36.07..9717.13 rows=6 width=434) (actual time=23.310..42.224 rows=3374.00 loops=1)
                                            Buffers: shared hit=4771
                                            ->  Bitmap Heap Scan on "Assets" a  (cost=31.73..9614.19 rows=1 width=143) (actual time=23.255..24.793 rows=563.00 loops=1)
                                                  Recheck Cond: ("Location" IS NOT NULL)
                                                  Filter: st_dwithin("Location", '0101000020E6100000FE43FAEDEBAC5A40228E75711B8D2540'::geography, '2000'::double precision, true)
                                                  Rows Removed by Filter: 190
                                                  Heap Blocks: exact=239
                                                  Buffers: shared hit=313
                                                  ->  Bitmap Index Scan on "IX_Assets_Location"  (cost=0.00..31.73 rows=746 width=0) (actual time=0.183..0.184 rows=753.00 loops=1)
                                                        Index Cond: (("Location" IS NOT NULL) AND ("Location" && _st_expand('0101000020E6100000FE43FAEDEBAC5A40228E75711B8D2540'::geography, '2000'::double precision)))
                                                        Index Searches: 1
                                                        Buffers: shared hit=16
                                            ->  Bitmap Heap Scan on "Listings" l  (cost=4.33..27.88 rows=6 width=299) (actual time=0.007..0.016 rows=5.99 loops=563)
                                                  Recheck Cond: ((a."Id" = "AssetId") AND ("Status" = ANY ('{1,2}'::integer[])))
                                                  Filter: ("Status" = 2)
                                                  Heap Blocks: exact=3332
                                                  Buffers: shared hit=4458
                                                  ->  Bitmap Index Scan on "UX_Listings_OneLivePerSlot"  (cost=0.00..4.33 rows=6 width=0) (actual time=0.004..0.004 rows=5.99 loops=563)
                                                        Index Cond: ("AssetId" = a."Id")
                                                        Index Searches: 563
                                                        Buffers: shared hit=1126
        ->  Index Scan using "PK_AssetUnits" on "AssetUnits" a0  (cost=0.29..8.30 rows=1 width=35) (actual time=0.007..0.007 rows=1.00 loops=20)
              Index Cond: ("Id" = t."AssetUnitId")
              Index Searches: 20
              Buffers: shared hit=60
        SubPlan 1
          ->  Limit  (cost=8.31..8.32 rows=1 width=70) (actual time=0.007..0.007 rows=1.00 loops=20)
                Buffers: shared hit=60
                ->  Sort  (cost=8.31..8.32 rows=1 width=70) (actual time=0.006..0.006 rows=1.00 loops=20)
                      Sort Key: l0."SortOrder"
                      Sort Method: quicksort  Memory: 25kB
                      Buffers: shared hit=60
                      ->  Index Scan using "IX_ListingImages_ListingId" on "ListingImages" l0  (cost=0.29..8.30 rows=1 width=70) (actual time=0.004..0.005 rows=1.00 loops=20)
                            Index Cond: ("ListingId" = t."Id")
                            Index Searches: 20
                            Buffers: shared hit=60
        SubPlan 2
          ->  Aggregate  (cost=4.31..4.32 rows=1 width=4) (actual time=0.008..0.008 rows=1.00 loops=20)
                Buffers: shared hit=41
                ->  Index Only Scan using "IX_ListingImages_ListingId" on "ListingImages" l2  (cost=0.29..4.30 rows=1 width=0) (actual time=0.007..0.007 rows=1.00 loops=20)
                      Index Cond: ("ListingId" = t."Id")
                      Heap Fetches: 0
                      Index Searches: 20
                      Buffers: shared hit=41
Planning:
  Buffers: shared hit=638
Planning Time: 14.565 ms
Execution Time: 64.999 ms
```


## Vùng isochrone 15 phút quanh tâm Quận 1 (tham số `within`)

Yêu cầu: `/api/listings/search?within=<đa giác 244 đỉnh>`

Câu SQL do EF Core sinh (tham số giữ nguyên tên):

```sql
SELECT t."Id", t."Slug", t."Title", t."Type", t."Price", t."RentPaymentCycle", t."City", t."District", t."Bedrooms", t."Bathrooms", CASE
    WHEN a0."Id" IS NOT NULL THEN a0."Area"
    ELSE t."Area"
END, a0."Name", (
    SELECT l0."File_Url"
    FROM "ListingImages" AS l0
    WHERE t."Id" = l0."ListingId"
    ORDER BY l0."SortOrder"
    LIMIT 1), t."Location", t."PublishedAt", t."Price" + COALESCE(t."Terms_ServiceFee", 0.0) + COALESCE(t."Terms_ParkingFee", 0.0) + COALESCE(t."Terms_InternetFee", 0.0), t."Terms_DepositMonths", t."Terms_PetsAllowed", t."Amenities", t."BuildingModelPublished" AND t."FootprintJson" IS NOT NULL, t."Id0", a0."Id", t0."File_Url", t0."Id", (
    SELECT count(*)::int
    FROM "ListingImages" AS l2
    WHERE t."Id" = l2."ListingId"), t."TypeProperty", t."PosterType"
FROM (
    SELECT l."Id", l."Amenities", l."AssetUnitId", l."PosterType", l."Price", l."PublishedAt", l."RentPaymentCycle", l."Slug", l."Title", l."Type", a."Id" AS "Id0", a."Area", a."Bathrooms", a."Bedrooms", a."BuildingModelPublished", a."FootprintJson", a."Location", a."TypeProperty", COALESCE(l."BumpedAt", l."PublishedAt", l."CreatedAt") AS c, a."City", a."District", l."Terms_DepositMonths", l."Terms_InternetFee", l."Terms_ParkingFee", l."Terms_PetsAllowed", l."Terms_ServiceFee"
    FROM "Listings" AS l
    INNER JOIN "Assets" AS a ON l."AssetId" = a."Id"
    WHERE l."Status" = 2 AND a."Location" IS NOT NULL AND ST_Intersects(a."Location", @__area_0)
    ORDER BY COALESCE(l."BumpedAt", l."PublishedAt", l."CreatedAt") DESC, l."Id"
    LIMIT @__p_2 OFFSET @__p_1
) AS t
LEFT JOIN "AssetUnits" AS a0 ON t."AssetUnitId" = a0."Id"
LEFT JOIN (
    SELECT t1."File_Url", t1."Id", t1."ListingId", t1."SortOrder"
    FROM (
        SELECT l1."File_Url", l1."Id", l1."ListingId", ROW_NUMBER() OVER(PARTITION BY l1."ListingId" ORDER BY l1."SortOrder") AS row, l1."SortOrder"
        FROM "ListingImages" AS l1
    ) AS t1
    WHERE t1.row <= 5
) AS t0 ON t."Id" = t0."ListingId"
ORDER BY t.c DESC, t."Id", t."Id0", a0."Id", t0."ListingId", t0."SortOrder"
```

Kế hoạch thực thi (`EXPLAIN (ANALYZE, BUFFERS)`):

```text
Sort  (cost=12318.27..12318.32 rows=20 width=1055) (actual time=116.047..121.077 rows=20.00 loops=1)
  Sort Key: t.c DESC, t."Id", t."Id0", a0."Id", l1."ListingId", l1."SortOrder"
  Sort Method: quicksort  Memory: 36kB
  Buffers: shared hit=7827, temp read=331 written=933
  ->  Nested Loop Left Join  (cost=11125.18..12317.84 rows=20 width=1055) (actual time=105.943..121.035 rows=20.00 loops=1)
        Buffers: shared hit=7824, temp read=331 written=933
        ->  Merge Right Join  (cost=11124.90..11902.79 rows=20 width=536) (actual time=105.784..120.549 rows=20.00 loops=1)
              Merge Cond: (l1."ListingId" = t."Id")
              Buffers: shared hit=7663, temp read=331 written=933
              ->  WindowAgg  (cost=2683.43..3161.95 rows=23926 width=110) (actual time=9.132..18.387 rows=23135.00 loops=1)
                    Window: w1 AS (PARTITION BY l1."ListingId" ORDER BY l1."SortOrder" ROWS UNBOUNDED PRECEDING)
                    Run Condition: (row_number() OVER w1 <= 5)
                    Storage: Memory  Maximum Storage: 17kB
                    Buffers: shared hit=704
                    ->  Sort  (cost=2683.43..2743.25 rows=23926 width=102) (actual time=9.122..11.008 rows=23135.00 loops=1)
                          Sort Key: l1."ListingId", l1."SortOrder"
                          Sort Method: quicksort  Memory: 3487kB
                          Buffers: shared hit=704
                          ->  Seq Scan on "ListingImages" l1  (cost=0.00..943.26 rows=23926 width=102) (actual time=0.013..3.834 rows=23926.00 loops=1)
                                Buffers: shared hit=704
              ->  Sort  (cost=8441.46..8441.51 rows=20 width=434) (actual time=96.133..101.161 rows=20.00 loops=1)
                    Sort Key: t."Id"
                    Sort Method: quicksort  Memory: 33kB
                    Buffers: shared hit=6959, temp read=331 written=933
                    ->  Subquery Scan on t  (cost=8371.03..8441.03 rows=20 width=434) (actual time=85.430..101.115 rows=20.00 loops=1)
                          Buffers: shared hit=6959, temp read=331 written=933
                          ->  Limit  (cost=8371.03..8440.83 rows=20 width=434) (actual time=85.428..101.103 rows=20.00 loops=1)
                                Buffers: shared hit=6959, temp read=331 written=933
                                ->  Nested Loop  (cost=8371.03..63125.37 rows=15689 width=434) (actual time=85.427..101.097 rows=20.00 loops=1)
                                      Buffers: shared hit=6959, temp read=331 written=933
                                      ->  Gather Merge  (cost=8370.74..11157.32 rows=23926 width=315) (actual time=60.655..65.790 rows=75.00 loops=1)
                                            Workers Planned: 2
                                            Workers Launched: 2
                                            Buffers: shared hit=6676, temp read=331 written=933
                                            ->  Sort  (cost=7370.72..7395.64 rows=9969 width=315) (actual time=21.528..21.545 rows=137.00 loops=3)
                                                  Sort Key: (COALESCE(l."BumpedAt", l."PublishedAt", l."CreatedAt")) DESC, l."Id"
                                                  Sort Method: external merge  Disk: 7456kB
                                                  Buffers: shared hit=6676, temp read=331 written=933
                                                  Worker 0:  Sort Method: quicksort  Memory: 665kB
                                                  Worker 1:  Sort Method: quicksort  Memory: 89kB
                                                  ->  Parallel Seq Scan on "Listings" l  (cost=0.00..6708.61 rows=9969 width=315) (actual time=0.034..8.958 rows=7975.33 loops=3)
                                                        Filter: ("Status" = 2)
                                                        Buffers: shared hit=6584
                                      ->  Memoize  (cost=0.29..12.85 rows=1 width=143) (actual time=0.470..0.470 rows=0.27 loops=75)
                                            Cache Key: l."AssetId"
                                            Cache Mode: logical
                                            Hits: 0  Misses: 75  Evictions: 0  Overflows: 0  Memory Usage: 9kB
                                            Buffers: shared hit=283
                                            ->  Index Scan using "PK_Assets" on "Assets" a  (cost=0.28..12.84 rows=1 width=143) (actual time=0.467..0.467 rows=0.27 loops=75)
                                                  Index Cond: ("Id" = l."AssetId")
                                                  Filter: (("Location" IS NOT NULL) AND st_intersects("Location", '0103000020E610000001000000F40000006F8104C58FAD5A40CBF78C44689C2540312592E865AD5A40962 …
                                                  Rows Removed by Filter: 1
                                                  Index Searches: 75
                                                  Buffers: shared hit=283
        ->  Index Scan using "PK_AssetUnits" on "AssetUnits" a0  (cost=0.29..8.10 rows=1 width=35) (actual time=0.007..0.007 rows=1.00 loops=20)
              Index Cond: ("Id" = t."AssetUnitId")
              Index Searches: 20
              Buffers: shared hit=60
        SubPlan 1
          ->  Limit  (cost=8.31..8.32 rows=1 width=70) (actual time=0.007..0.007 rows=1.00 loops=20)
                Buffers: shared hit=60
                ->  Sort  (cost=8.31..8.32 rows=1 width=70) (actual time=0.007..0.007 rows=1.00 loops=20)
                      Sort Key: l0."SortOrder"
                      Sort Method: quicksort  Memory: 25kB
                      Buffers: shared hit=60
                      ->  Index Scan using "IX_ListingImages_ListingId" on "ListingImages" l0  (cost=0.29..8.30 rows=1 width=70) (actual time=0.005..0.005 rows=1.00 loops=20)
                            Index Cond: ("ListingId" = t."Id")
                            Index Searches: 20
                            Buffers: shared hit=60
        SubPlan 2
          ->  Aggregate  (cost=4.31..4.32 rows=1 width=4) (actual time=0.007..0.007 rows=1.00 loops=20)
                Buffers: shared hit=41
                ->  Index Only Scan using "IX_ListingImages_ListingId" on "ListingImages" l2  (cost=0.29..4.30 rows=1 width=0) (actual time=0.006..0.006 rows=1.00 loops=20)
                      Index Cond: ("ListingId" = t."Id")
                      Heap Fetches: 0
                      Index Searches: 20
                      Buffers: shared hit=41
Planning:
  Buffers: shared hit=636
Planning Time: 15.464 ms
Execution Time: 128.906 ms
```


## Vùng isochrone kèm vòng tròn bao ngoài (cách giao diện gửi: `within` + `radiusMeters`)

Yêu cầu: `/api/listings/search?latitude=10.7756&longitude=106.7019&radiusMeters=3387&within=<đa giác 244 đỉnh>`

Câu SQL do EF Core sinh (tham số giữ nguyên tên):

```sql
SELECT t."Id", t."Slug", t."Title", t."Type", t."Price", t."RentPaymentCycle", t."City", t."District", t."Bedrooms", t."Bathrooms", CASE
    WHEN a0."Id" IS NOT NULL THEN a0."Area"
    ELSE t."Area"
END, a0."Name", (
    SELECT l0."File_Url"
    FROM "ListingImages" AS l0
    WHERE t."Id" = l0."ListingId"
    ORDER BY l0."SortOrder"
    LIMIT 1), t."Location", ST_Distance(t."Location", @__origin_7), t."PublishedAt", t."Price" + COALESCE(t."Terms_ServiceFee", 0.0) + COALESCE(t."Terms_ParkingFee", 0.0) + COALESCE(t."Terms_InternetFee", 0.0), t."Terms_DepositMonths", t."Terms_PetsAllowed", t."Amenities", t."BuildingModelPublished" AND t."FootprintJson" IS NOT NULL, t."Id0", a0."Id", t0."File_Url", t0."Id", (
    SELECT count(*)::int
    FROM "ListingImages" AS l2
    WHERE t."Id" = l2."ListingId"), t."TypeProperty", t."PosterType"
FROM (
    SELECT l."Id", l."Amenities", l."AssetUnitId", l."PosterType", l."Price", l."PublishedAt", l."RentPaymentCycle", l."Slug", l."Title", l."Type", a."Id" AS "Id0", a."Area", a."Bathrooms", a."Bedrooms", a."BuildingModelPublished", a."FootprintJson", a."Location", a."TypeProperty", ST_Distance(a."Location", @__origin_4) AS c, a."City", a."District", l."Terms_DepositMonths", l."Terms_InternetFee", l."Terms_ParkingFee", l."Terms_PetsAllowed", l."Terms_ServiceFee"
    FROM "Listings" AS l
    INNER JOIN "Assets" AS a ON l."AssetId" = a."Id"
    WHERE l."Status" = 2 AND a."Location" IS NOT NULL AND ST_DWithin(a."Location", @__origin_1, @__query_RadiusMeters_Value_2, TRUE) AND ST_Intersects(a."Location", @__area_3)
    ORDER BY ST_Distance(a."Location", @__origin_4), l."Id"
    LIMIT @__p_6 OFFSET @__p_5
) AS t
LEFT JOIN "AssetUnits" AS a0 ON t."AssetUnitId" = a0."Id"
LEFT JOIN (
    SELECT t1."File_Url", t1."Id", t1."ListingId", t1."SortOrder"
    FROM (
        SELECT l1."File_Url", l1."Id", l1."ListingId", ROW_NUMBER() OVER(PARTITION BY l1."ListingId" ORDER BY l1."SortOrder") AS row, l1."SortOrder"
        FROM "ListingImages" AS l1
    ) AS t1
    WHERE t1.row <= 5
) AS t0 ON t."Id" = t0."ListingId"
ORDER BY t.c, t."Id", t."Id0", a0."Id", t0."ListingId", t0."SortOrder"
```

Kế hoạch thực thi (`EXPLAIN (ANALYZE, BUFFERS)`):

```text
Sort  (cost=24057.35..24057.37 rows=6 width=1063) (actual time=206.227..206.231 rows=20.00 loops=1)
  Sort Key: t.c, t."Id", t."Id0", a0."Id", l1."ListingId", l1."SortOrder"
  Sort Method: quicksort  Memory: 37kB
  Buffers: shared hit=10150
  ->  Nested Loop Left Join  (cost=23079.16..24057.28 rows=6 width=1063) (actual time=195.135..206.196 rows=20.00 loops=1)
        Buffers: shared hit=10144
        ->  Merge Right Join  (cost=23078.88..23856.56 rows=6 width=536) (actual time=195.001..205.617 rows=20.00 loops=1)
              Merge Cond: (l1."ListingId" = t."Id")
              Buffers: shared hit=9983
              ->  WindowAgg  (cost=2683.43..3161.95 rows=23926 width=110) (actual time=9.043..18.628 rows=23563.00 loops=1)
                    Window: w1 AS (PARTITION BY l1."ListingId" ORDER BY l1."SortOrder" ROWS UNBOUNDED PRECEDING)
                    Run Condition: (row_number() OVER w1 <= 5)
                    Storage: Memory  Maximum Storage: 17kB
                    Buffers: shared hit=704
                    ->  Sort  (cost=2683.43..2743.25 rows=23926 width=102) (actual time=9.037..11.120 rows=23563.00 loops=1)
                          Sort Key: l1."ListingId", l1."SortOrder"
                          Sort Method: quicksort  Memory: 3487kB
                          Buffers: shared hit=704
                          ->  Seq Scan on "ListingImages" l1  (cost=0.00..943.26 rows=23926 width=102) (actual time=0.012..3.803 rows=23926.00 loops=1)
                                Buffers: shared hit=704
              ->  Sort  (cost=20395.44..20395.46 rows=6 width=434) (actual time=185.906..185.910 rows=20.00 loops=1)
                    Sort Key: t."Id"
                    Sort Method: quicksort  Memory: 33kB
                    Buffers: shared hit=9279
                    ->  Subquery Scan on t  (cost=20395.29..20395.37 rows=6 width=434) (actual time=185.879..185.887 rows=20.00 loops=1)
                          Buffers: shared hit=9279
                          ->  Limit  (cost=20395.29..20395.31 rows=6 width=434) (actual time=185.877..185.880 rows=20.00 loops=1)
                                Buffers: shared hit=9279
                                ->  Sort  (cost=20395.29..20395.31 rows=6 width=434) (actual time=185.876..185.878 rows=20.00 loops=1)
                                      Sort Key: (st_distance(a."Location", '0101000020E6100000FE43FAEDEBAC5A40228E75711B8D2540'::geography, true)), l."Id"
                                      Sort Method: top-N heapsort  Memory: 44kB
                                      Buffers: shared hit=9279
                                      ->  Nested Loop  (cost=38.61..20395.21 rows=6 width=434) (actual time=23.867..182.708 rows=6769.00 loops=1)
                                            Buffers: shared hit=9279
                                            ->  Bitmap Heap Scan on "Assets" a  (cost=34.27..20292.27 rows=1 width=143) (actual time=23.813..150.950 rows=1132.00 loops=1)
                                                  Recheck Cond: ("Location" IS NOT NULL)
                                                  Filter: (st_dwithin("Location", '0101000020E6100000FE43FAEDEBAC5A40228E75711B8D2540'::geography, '3387'::double precision, true) AND st_intersects("Lo …
                                                  Rows Removed by Filter: 470
                                                  Heap Blocks: exact=250
                                                  Buffers: shared hit=332
                                                  ->  Bitmap Index Scan on "IX_Assets_Location"  (cost=0.00..34.27 rows=800 width=0) (actual time=0.329..0.329 rows=1602.00 loops=1)
                                                        Index Cond: (("Location" IS NOT NULL) AND ("Location" && _st_expand('0101000020E6100000FE43FAEDEBAC5A40228E75711B8D2540'::geography, '3387'::dou …
                                                        Index Searches: 1
                                                        Buffers: shared hit=24
                                            ->  Bitmap Heap Scan on "Listings" l  (cost=4.33..27.88 rows=6 width=299) (actual time=0.006..0.013 rows=5.98 loops=1132)
                                                  Recheck Cond: ((a."Id" = "AssetId") AND ("Status" = ANY ('{1,2}'::integer[])))
                                                  Filter: ("Status" = 2)
                                                  Heap Blocks: exact=6683
                                                  Buffers: shared hit=8947
                                                  ->  Bitmap Index Scan on "UX_Listings_OneLivePerSlot"  (cost=0.00..4.33 rows=6 width=0) (actual time=0.003..0.003 rows=5.98 loops=1132)
                                                        Index Cond: ("AssetId" = a."Id")
                                                        Index Searches: 1132
                                                        Buffers: shared hit=2264
        ->  Index Scan using "PK_AssetUnits" on "AssetUnits" a0  (cost=0.29..8.30 rows=1 width=35) (actual time=0.007..0.007 rows=1.00 loops=20)
              Index Cond: ("Id" = t."AssetUnitId")
              Index Searches: 20
              Buffers: shared hit=60
        SubPlan 1
          ->  Limit  (cost=8.31..8.32 rows=1 width=70) (actual time=0.008..0.008 rows=1.00 loops=20)
                Buffers: shared hit=60
                ->  Sort  (cost=8.31..8.32 rows=1 width=70) (actual time=0.006..0.006 rows=1.00 loops=20)
                      Sort Key: l0."SortOrder"
                      Sort Method: quicksort  Memory: 25kB
                      Buffers: shared hit=60
                      ->  Index Scan using "IX_ListingImages_ListingId" on "ListingImages" l0  (cost=0.29..8.30 rows=1 width=70) (actual time=0.004..0.005 rows=1.00 loops=20)
                            Index Cond: ("ListingId" = t."Id")
                            Index Searches: 20
                            Buffers: shared hit=60
        SubPlan 2
          ->  Aggregate  (cost=4.31..4.32 rows=1 width=4) (actual time=0.007..0.007 rows=1.00 loops=20)
                Buffers: shared hit=41
                ->  Index Only Scan using "IX_ListingImages_ListingId" on "ListingImages" l2  (cost=0.29..4.30 rows=1 width=0) (actual time=0.006..0.006 rows=1.00 loops=20)
                      Index Cond: ("ListingId" = t."Id")
                      Heap Fetches: 0
                      Index Searches: 20
                      Buffers: shared hit=41
Planning:
  Buffers: shared hit=638
Planning Time: 15.373 ms
Execution Time: 207.780 ms
```


## Lớp giá/m² một khung nhìn (`price-grid`, loại Thuê, zoom 13)

Yêu cầu: `/api/listings/price-grid?type=2&west=106.6&south=10.72&east=106.8&north=10.87&zoom=13`

Câu SQL do EF Core sinh (tham số giữ nguyên tên):

```sql
SELECT t."Location", t."Price", CASE
    WHEN a0."Id" IS NOT NULL THEN a0."Area"
    ELSE t."Area"
END AS "Area"
FROM (
    SELECT l."AssetUnitId", l."Price", a."Area", a."Location"
    FROM "Listings" AS l
    INNER JOIN "Assets" AS a ON l."AssetId" = a."Id"
    WHERE l."Status" = 2 AND l."Type" = @__query_Type_0 AND a."Location" IS NOT NULL
    LIMIT @__p_1
) AS t
LEFT JOIN "AssetUnits" AS a0 ON t."AssetUnitId" = a0."Id"
```

Kế hoạch thực thi (`EXPLAIN (ANALYZE, BUFFERS)`):

```text
Hash Left Join  (cost=1314.34..8622.17 rows=23926 width=45) (actual time=7.344..32.412 rows=23926.00 loops=1)
  Hash Cond: (l."AssetUnitId" = a0."Id")
  Buffers: shared hit=7270
  ->  Limit  (cost=340.00..7345.76 rows=23926 width=61) (actual time=1.845..22.200 rows=23926.00 loops=1)
        Buffers: shared hit=6834
        ->  Hash Join  (cost=340.00..7345.76 rows=23926 width=61) (actual time=1.845..21.152 rows=23926.00 loops=1)
              Hash Cond: (l."AssetId" = a."Id")
              Buffers: shared hit=6834
              ->  Seq Scan on "Listings" l  (cost=0.00..6942.89 rows=23926 width=37) (actual time=0.068..15.676 rows=23926.00 loops=1)
                    Filter: (("Status" = 2) AND ("Type" = 2))
                    Buffers: shared hit=6584
              ->  Hash  (cost=290.00..290.00 rows=4000 width=56) (actual time=1.760..1.761 rows=4000.00 loops=1)
                    Buckets: 4096  Batches: 1  Memory Usage: 365kB
                    Buffers: shared hit=250
                    ->  Seq Scan on "Assets" a  (cost=0.00..290.00 rows=4000 width=56) (actual time=0.008..1.216 rows=4000.00 loops=1)
                          Filter: ("Location" IS NOT NULL)
                          Buffers: shared hit=250
  ->  Hash  (cost=675.26..675.26 rows=23926 width=24) (actual time=5.398..5.399 rows=23926.00 loops=1)
        Buckets: 32768  Batches: 1  Memory Usage: 1565kB
        Buffers: shared hit=436
        ->  Seq Scan on "AssetUnits" a0  (cost=0.00..675.26 rows=23926 width=24) (actual time=0.011..2.735 rows=23926.00 loops=1)
              Buffers: shared hit=436
Planning:
  Buffers: shared hit=573
Planning Time: 8.907 ms
Execution Time: 33.226 ms
```

## Cách chạy lại

Yêu cầu: PostgreSQL 18 có PostGIS cục bộ (đường dẫn `psql` đặt qua biến `PSQL` trong `dung_csdl_danh_gia.py`, và hằng `PSQL` trong `do_truy_van.py`), .NET 8, token Mapbox (`VITE_MAPBOX_TOKEN`) trong `quanly-tai-san/.env.local` hoặc `.env` (script đọc `.env.local` trước). Không có bí mật nào được ghi vào tệp.

1. `dotnet build -c Release kgs-api/kgs-api/kgs-api.csproj`.
2. `python docs/bao-cao/tools/dung_csdl_danh_gia.py <tệp_log_api>`: tạo CSDL `bigfortune_eval` và `CREATE EXTENSION postgis`; chạy API trên cổng 5298 với `ASPNETCORE_ENVIRONMENT=Development`, `RunMigrations=true`, `ConnectionStrings__PostgresDb` trỏ `bigfortune_eval` (đọc từ cấu hình cục bộ lúc chạy), `SeedAdmin__Email/Password/Name` (mật khẩu ngẫu nhiên tự sinh), log `Microsoft.EntityFrameworkCore.Database.Command` mức Information; đăng nhập; `POST /api/dev/corpus?houses=200&seed=<s>` cho s từ 20260903 đến 20260922; `UPDATE "Listings" SET "Status"=2` (chỉ trên `bigfortune_eval`); `ANALYZE`.
3. `python docs/bao-cao/tools/do_truy_van.py iso` rồi `python docs/bao-cao/tools/do_truy_van.py do <tệp_log_api>`.
4. Dừng đúng tiến trình API đã chạy (PID do bước 2 in ra).

Chạy lại bước 2 an toàn: không xoá CSDL; nếu `Listings` đã có dòng thì bỏ qua sinh corpus và duyệt tin (chỉ chạy `ANALYZE`), mỗi lần dùng email quản trị riêng; script từ chối chạy khi cổng 5298 đang bị chiếm, kiểm API thật sự kết nối `bigfortune_eval` qua `pg_stat_activity` (tên ứng dụng `bigfortune-eval`), và khi lỗi chỉ dừng tiến trình API do chính nó khởi động. `price-grid` được đo với `type=2` (Thuê) vì corpus chỉ gồm tin cho thuê.

Bước `iso` gọi Mapbox thật nên kết quả có thể khác `so-sanh-isochrone.json` đã lưu; để tái lập chính xác số đếm, dùng lại tệp JSON đã lưu thay vì gọi lại Mapbox. Độ trễ phụ thuộc máy và lệch vài mili giây giữa các lần chạy.
