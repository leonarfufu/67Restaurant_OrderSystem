/*
    便當店自助點餐系統 ── 資料庫建置腳本
    ------------------------------------------------------------
    功能:建立 BentoPOS 資料庫、4 張資料表,並寫入商品分類與 33 項商品
    執行:在 SSMS 開啟本檔 → 按「執行」(F5)
    注意:資料表已存在時會先刪除再重建,原有的訂單資料會全部清除!
    之後可再執行 SampleOrders.sql 產生示範訂單(選用)
*/

SET NOCOUNT ON;
GO

/* 1. 建立資料庫(已存在就略過) */
IF DB_ID(N'BentoPOS') IS NULL
    CREATE DATABASE BentoPOS COLLATE Chinese_Taiwan_Stroke_CI_AS;
GO

USE BentoPOS;
GO

/* 2. 刪除舊資料表(依外鍵相依順序:先刪明細,最後刪分類) */
IF OBJECT_ID(N'dbo.orderDetails', N'U')   IS NOT NULL DROP TABLE dbo.orderDetails;
IF OBJECT_ID(N'dbo.orders', N'U')         IS NOT NULL DROP TABLE dbo.orders;
IF OBJECT_ID(N'dbo.products', N'U')       IS NOT NULL DROP TABLE dbo.products;
IF OBJECT_ID(N'dbo.productClasses', N'U') IS NOT NULL DROP TABLE dbo.productClasses;
GO

/* 3. 建立資料表 */

-- 商品分類
CREATE TABLE dbo.productClasses (
    classID   int IDENTITY(1,1) NOT NULL CONSTRAINT PK_productClasses PRIMARY KEY,
    className nvarchar(50)      NOT NULL
);

-- 商品
CREATE TABLE dbo.products (
    productID   int IDENTITY(1,1) NOT NULL CONSTRAINT PK_products PRIMARY KEY,
    productName nvarchar(50)      NOT NULL,
    unitPrice   int               NOT NULL,
    classID     int               NOT NULL CONSTRAINT FK_products_productClasses REFERENCES dbo.productClasses (classID),
    imageName   nvarchar(150)     NULL          -- 圖檔名稱,對應專案內 productImages 資料夾
);

-- 訂單
-- orderStatus:0 審核中、1 製作中、2 待取餐、3 已取餐、10 已取消(對應程式的 OrderStatus 列舉)
CREATE TABLE dbo.orders (
    orderID     int IDENTITY(1,1) NOT NULL CONSTRAINT PK_orders PRIMARY KEY,
    totalPrice  int               NOT NULL,
    orderStatus int               NOT NULL,
    orderTime   datetime          NOT NULL CONSTRAINT DF_orders_orderTime DEFAULT (GETDATE())
);

-- 訂單明細
-- customizeDetail:飯量 1 正常、2 少飯、3 無飯(對應 RiceAmount 列舉);非便當類為 NULL
CREATE TABLE dbo.orderDetails (
    detailID        int IDENTITY(1,1) NOT NULL CONSTRAINT PK_orderDetails PRIMARY KEY,
    orderID         int               NOT NULL CONSTRAINT FK_orderDetails_orders   REFERENCES dbo.orders (orderID),
    productID       int               NOT NULL CONSTRAINT FK_orderDetails_products REFERENCES dbo.products (productID),
    unitPrice       int               NOT NULL,
    quantity        int               NOT NULL,
    discount        decimal(3,2)      NOT NULL CONSTRAINT DF_orderDetails_discount DEFAULT (1),
    subTotal        int               NOT NULL,
    customizeDetail int               NULL
);
GO

/* 4. 寫入商品分類(指定編號,讓 classID 固定為 1~4) */
SET IDENTITY_INSERT dbo.productClasses ON;
INSERT INTO dbo.productClasses (classID, className) VALUES
(1, N'單品便當'),
(2, N'雙拼便當'),
(3, N'主菜單點'),
(4, N'小菜單點');
SET IDENTITY_INSERT dbo.productClasses OFF;
GO

/* 5. 寫入商品(指定編號,讓 productID 與圖檔編號一致,例如 17 → p017.png) */
SET IDENTITY_INSERT dbo.products ON;
INSERT INTO dbo.products (productID, productName, unitPrice, classID, imageName) VALUES
-- 單品便當
( 1, N'叉燒便當',         120, 1, N'p001.png'),
( 2, N'烤雞腿便當',       130, 1, N'p002.png'),
( 3, N'蔬菜便當',          95, 1, N'p003.png'),
( 4, N'蒜香烤雞便當',     120, 1, N'p004.png'),
( 5, N'鹽烤挪威鯖魚便當', 150, 1, N'p005.png'),
(17, N'炭烤排骨便當',     120, 1, N'p017.png'),
(18, N'紅燒控肉便當',     125, 1, N'p018.png'),
(19, N'蜜汁烤鴨便當',     140, 1, N'p019.png'),
(20, N'椒鹽雞排便當',     115, 1, N'p020.png'),
-- 雙拼便當
( 6, N'油雞鹹豬便當',     130, 2, N'p006.png'),
( 7, N'烤雞叉燒便當',     130, 2, N'p007.png'),
( 8, N'烤雞鯖魚便當',     140, 2, N'p008.png'),
( 9, N'蒜香烤雞叉燒便當', 140, 2, N'p009.png'),
(21, N'叉燒鹹豬便當',     140, 2, N'p021.png'),
(22, N'烤鴨叉燒便當',     150, 2, N'p022.png'),
(23, N'雞腿排骨便當',     145, 2, N'p023.png'),
-- 主菜單點
(10, N'叉燒肉',            75, 3, N'p010.png'),
(11, N'烤雞腿',            75, 3, N'p011.png'),
(12, N'鹹豬肉',           100, 3, N'p012.png'),
(13, N'橄欖油嫩雞',       100, 3, N'p013.png'),
(14, N'鹽烤挪威鯖魚',     110, 3, N'p014.png'),
(24, N'炭烤排骨',          70, 3, N'p024.png'),
(25, N'紅燒控肉',          75, 3, N'p025.png'),
(26, N'蜜汁烤鴨',          95, 3, N'p026.png'),
(27, N'椒鹽雞排',          65, 3, N'p027.png'),
-- 小菜單點
(15, N'時蔬',              30, 4, N'p015.png'),
(16, N'辣菜餔',            30, 4, N'p016.png'),
(28, N'白飯',              10, 4, N'p028.png'),
(29, N'滷蛋',              15, 4, N'p029.png'),
(30, N'滷豆干',            20, 4, N'p030.png'),
(31, N'滷海帶',            20, 4, N'p031.png'),
(32, N'涼拌小黃瓜',        30, 4, N'p032.png'),
(33, N'皮蛋豆腐',          35, 4, N'p033.png');
SET IDENTITY_INSERT dbo.products OFF;
GO

PRINT N'BentoPOS 建置完成:商品分類 4 筆、商品 33 筆。';
GO
