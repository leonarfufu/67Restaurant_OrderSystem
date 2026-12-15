/*
    便當店自助點餐系統 ── 示範訂單產生腳本(選用)
    ------------------------------------------------------------
    功能:產生「近 6 個月 ~ 執行當下」的隨機訂單,讓 POS 與報表有資料可看
    前提:先執行過 BentoPOS.sql(需要 productID 1~33 的商品)
    注意:會先清空 orders 與 orderDetails 的所有資料!

    產生規則
    - 每天 50~80 筆:平日 60~80 筆、週末 50~65 筆
    - 營業時間 10:30~20:30,午餐(11:30~13:30)與晚餐(17:30~18:30)最多
    - 每筆 1~4 個品項:第一項多為便當,加點多為小菜、白飯、滷蛋
    - 數量多為 1 份;便當類飯量:正常 80%、少飯 15%、無飯 5%
    - 狀態:約 4% 已取消,其餘已取餐;最近 30 分鐘內的訂單依時間為審核中/製作中/待取餐
    - 每次執行的結果都不同(隨機),日期以執行當天往回推算
*/

USE BentoPOS;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;   -- 任何一步出錯就整批撤銷

DECLARE @now      datetime = GETDATE();
DECLARE @today    date     = CAST(@now AS date);
DECLARE @startDay date     = DATEADD(MONTH, -6, @today);

/* ========== 1. 準備隨機資料(暫存表) ========== */

-- 數字表 0~9999,用來「一天產生 N 筆」「一筆產生 N 個品項」
SELECT TOP (10000) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) - 1 AS n
INTO #Num
FROM sys.all_objects a CROSS JOIN sys.all_objects b;

-- 時段與權重(權重合計 100,數字越大該時段訂單越多)
CREATE TABLE #Slot (startMin int, lenMin int, weight int, cumFrom int, cumTo int);
INSERT INTO #Slot (startMin, lenMin, weight) VALUES
(10*60+30, 60,  8),   -- 10:30~11:30
(11*60+30, 60, 25),   -- 11:30~12:30 午餐尖峰
(12*60+30, 60, 20),   -- 12:30~13:30
(13*60+30, 180, 10),  -- 13:30~16:30 下午離峰
(16*60+30, 60, 10),   -- 16:30~17:30
(17*60+30, 60, 15),   -- 17:30~18:30 晚餐尖峰
(18*60+30, 60,  9),   -- 18:30~19:30
(19*60+30, 60,  3);   -- 19:30~20:30
UPDATE s SET cumFrom = c.cum - s.weight, cumTo = c.cum - 1
FROM #Slot s
JOIN (SELECT startMin, SUM(weight) OVER (ORDER BY startMin ROWS UNBOUNDED PRECEDING) AS cum FROM #Slot) c ON c.startMin = s.startMin;

-- 商品被點的機率權重:w1 = 第一個品項(主餐)、w2 = 加點的品項
CREATE TABLE #W (productID int, w1 int, w2 int, cum1From int, cum1To int, cum2From int, cum2To int);
INSERT INTO #W (productID, w1, w2) VALUES
-- 單品便當
( 1, 14, 3), ( 2, 16, 3), ( 3,  5, 1), ( 4,  8, 2), ( 5,  7, 2),
(17, 12, 3), (18,  9, 2), (19,  7, 2), (20, 10, 3),
-- 雙拼便當
( 6,  6, 2), ( 7,  9, 2), ( 8,  4, 1), ( 9,  5, 1),
(21,  6, 2), (22,  5, 1), (23,  7, 2),
-- 主菜單點
(10,  2, 5), (11,  2, 6), (12,  1, 4), (13,  1, 3), (14,  1, 3),
(24,  1, 4), (25,  1, 4), (26,  1, 3), (27,  2, 5),
-- 小菜單點(只會被加點)
(15,  0, 10), (16, 0, 6), (28, 0, 8), (29, 0, 14),
(30,  0, 8),  (31, 0, 7), (32, 0, 6), (33, 0, 5);
UPDATE w SET cum1From = c.c1 - w.w1, cum1To = c.c1 - 1,
             cum2From = c.c2 - w.w2, cum2To = c.c2 - 1
FROM #W w
JOIN (SELECT productID,
             SUM(w1) OVER (ORDER BY productID ROWS UNBOUNDED PRECEDING) AS c1,
             SUM(w2) OVER (ORDER BY productID ROWS UNBOUNDED PRECEDING) AS c2
      FROM #W) c ON c.productID = w.productID;
DECLARE @total1 int = (SELECT SUM(w1) FROM #W);
DECLARE @total2 int = (SELECT SUM(w2) FROM #W);

-- 每天的訂單數(1900-01-01 是星期一,餘數 5、6 = 週六、週日)
SELECT d.day,
       CASE WHEN DATEDIFF(DAY, '19000101', d.day) % 7 >= 5
            THEN 50 + ABS(CHECKSUM(NEWID()) % 16)     -- 週末 50~65
            ELSE 60 + ABS(CHECKSUM(NEWID()) % 21)     -- 平日 60~80
       END AS orderCount
INTO #Day
FROM (SELECT DATEADD(DAY, n, @startDay) AS day FROM #Num WHERE n <= DATEDIFF(DAY, @startDay, @today)) d;

-- 每筆訂單的亂數(先存起來,確保每一列都有自己的亂數)
SELECT d.day,
       ABS(CHECKSUM(NEWID()) % 100) AS rSlot,     -- 決定時段
       ABS(CHECKSUM(NEWID()) % 100000) AS rMinute,   -- 決定時段內的分鐘
       ABS(CHECKSUM(NEWID()) % 60)  AS rSecond,
       ABS(CHECKSUM(NEWID()) % 100) AS rLines,    -- 決定品項數
       ABS(CHECKSUM(NEWID()) % 100) AS rCancel    -- 決定是否取消
INTO #RawOrder
FROM #Day d
JOIN #Num k ON k.n < d.orderCount;

-- 算出下單時間;今天只保留「現在以前」的訂單
SELECT t.*
INTO #TimedOrder
FROM (
    SELECT DATEADD(SECOND, (s.startMin + r.rMinute % s.lenMin) * 60 + r.rSecond, CAST(r.day AS datetime)) AS orderTime,
           r.rLines, r.rCancel
    FROM #RawOrder r
    JOIN #Slot s ON r.rSlot BETWEEN s.cumFrom AND s.cumTo
) t
WHERE t.orderTime < @now;

-- 依時間排序編號(訂單編號越大越新),並決定品項數與狀態
SELECT ROW_NUMBER() OVER (ORDER BY orderTime) AS orderID,
       orderTime,
       CASE WHEN rLines < 30 THEN 1 WHEN rLines < 65 THEN 2 WHEN rLines < 90 THEN 3 ELSE 4 END AS lineCount,
       CASE
           WHEN rCancel < 4                                   THEN 10   -- 已取消
           WHEN orderTime >= DATEADD(MINUTE,  -5, @now)       THEN 0    -- 審核中
           WHEN orderTime >= DATEADD(MINUTE, -15, @now)       THEN 1    -- 製作中
           WHEN orderTime >= DATEADD(MINUTE, -30, @now)       THEN 2    -- 待取餐
           ELSE 3                                                       -- 已取餐
       END AS orderStatus
INTO #Order
FROM #TimedOrder;

-- 每個品項的亂數
SELECT o.orderID, k.n AS lineIdx,
       ABS(CHECKSUM(NEWID()) % 1000000) AS rProduct,
       ABS(CHECKSUM(NEWID()) % 100) AS rQty,
       ABS(CHECKSUM(NEWID()) % 100) AS rRice
INTO #RawLine
FROM #Order o
JOIN #Num k ON k.n < o.lineCount;

-- 依權重挑商品、決定數量與飯量;同一筆訂單挑到相同商品+飯量就合併數量
SELECT l.orderID, p.productID, p.unitPrice,
       SUM(CASE WHEN l.rQty < 80 THEN 1 WHEN l.rQty < 95 THEN 2 ELSE 3 END) AS quantity,
       CASE WHEN p.classID IN (1, 2)
            THEN CASE WHEN l.rRice < 80 THEN 1 WHEN l.rRice < 95 THEN 2 ELSE 3 END
       END AS customizeDetail
INTO #Line
FROM #RawLine l
JOIN #W w ON (l.lineIdx = 0 AND l.rProduct % @total1 BETWEEN w.cum1From AND w.cum1To AND w.w1 > 0)
          OR (l.lineIdx > 0 AND l.rProduct % @total2 BETWEEN w.cum2From AND w.cum2To AND w.w2 > 0)
JOIN dbo.products p ON p.productID = w.productID
GROUP BY l.orderID, p.productID, p.unitPrice, p.classID,
         CASE WHEN p.classID IN (1, 2)
              THEN CASE WHEN l.rRice < 80 THEN 1 WHEN l.rRice < 95 THEN 2 ELSE 3 END
         END;

/* ========== 2. 清空舊訂單並寫入 ========== */
BEGIN TRANSACTION;

DELETE FROM dbo.orderDetails;
DELETE FROM dbo.orders;

-- 寫入訂單(指定編號,從 1 開始);總價 = 明細小計加總
SET IDENTITY_INSERT dbo.orders ON;
INSERT INTO dbo.orders (orderID, totalPrice, orderStatus, orderTime)
SELECT o.orderID,
       (SELECT SUM(l.unitPrice * l.quantity) FROM #Line l WHERE l.orderID = o.orderID),
       o.orderStatus, o.orderTime
FROM #Order o
ORDER BY o.orderID;
SET IDENTITY_INSERT dbo.orders OFF;

-- 寫入明細(指定編號,從 1 開始)
SET IDENTITY_INSERT dbo.orderDetails ON;
INSERT INTO dbo.orderDetails (detailID, orderID, productID, unitPrice, quantity, discount, subTotal, customizeDetail)
SELECT ROW_NUMBER() OVER (ORDER BY l.orderID, l.productID, l.customizeDetail),
       l.orderID, l.productID, l.unitPrice, l.quantity, 1, l.unitPrice * l.quantity, l.customizeDetail
FROM #Line l;
SET IDENTITY_INSERT dbo.orderDetails OFF;

-- 讓之後新增的訂單/明細編號接在最後一筆後面
DECLARE @maxOrder int  = ISNULL((SELECT MAX(orderID)  FROM dbo.orders), 0);
DECLARE @maxDetail int = ISNULL((SELECT MAX(detailID) FROM dbo.orderDetails), 0);
DBCC CHECKIDENT ('dbo.orders',       RESEED, @maxOrder)  WITH NO_INFOMSGS;
DBCC CHECKIDENT ('dbo.orderDetails', RESEED, @maxDetail) WITH NO_INFOMSGS;

COMMIT;

/* ========== 3. 結果摘要 ========== */
SELECT COUNT(*)                                         AS 訂單數,
       MIN(orderTime)                                   AS 最早,
       MAX(orderTime)                                   AS 最新,
       SUM(CASE WHEN orderStatus = 3  THEN 1 ELSE 0 END) AS 已取餐,
       SUM(CASE WHEN orderStatus = 10 THEN 1 ELSE 0 END) AS 已取消,
       SUM(CASE WHEN orderStatus IN (0, 1, 2) THEN 1 ELSE 0 END) AS 處理中
FROM dbo.orders;

DROP TABLE #Num, #Slot, #W, #Day, #RawOrder, #TimedOrder, #Order, #RawLine, #Line;
GO
