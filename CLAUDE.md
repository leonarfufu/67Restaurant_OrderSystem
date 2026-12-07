# CLAUDE.md

資策會期中個人專題：**便當店自助點餐系統**（WinForms）。這份資料夾 `Project_OrderSystem(FontAwsomeUI)` 是主版本；上一層的 `Project_OrderSystem` 是較舊的版本，不再修改。

## 工作目標
1. 提升專案完整度：修 bug、補完報表、重構、補資料庫腳本。
2. 整理好後上傳到 GitHub：要能在別台電腦 clone 下來，照 README 就能建好資料庫並執行。

## 技術環境
| 項目 | 內容 |
|---|---|
| 框架 | .NET Framework 4.7.2，C#，WinForms |
| 資料庫 | 本機 SQL Server，資料庫 `BentoPOS`，Windows 整合驗證，ADO.NET（`SqlDataReader`、`SqlDataAdapter` + `DataTable`） |
| 套件 | NuGet：FontAwesome.Sharp 6.6.0（圖示按鈕） |
| 圖表 | `System.Windows.Forms.DataVisualization`（報表 Chart） |
| 解決方案 | `Project_OrderSystem.slnx` → `Project_OrderSystem\Project_OrderSystem.csproj` |
| 商品圖片 | `..\productImages\p001.png`～`p016.png`，**目前在本資料夾外面** |

## 畫面流程
```
FormMain ─┬─ 顧客 → FormMenu → FormProductDetail →（放入購物車）
          │              └→ FormCart → 送出訂單（寫入 orders / orderDetails）
          └─ 店家 → FormPOS（查詢、推進狀態、取消）→ FormReport（只有介面）
```

| 表單 | 功能 | 狀態 |
|---|---|---|
| FormMain | 顧客／店家入口 | ✅ |
| FormMenu | 讀 products，依 classID 分到 4 個分頁（單品便當、雙拼便當、主菜單點、小菜單點），動態產生商品卡片 | ✅ |
| FormProductDetail | 數量、即時小計，便當類（classID 1、2）可選飯量，加入購物車 | ✅ |
| FormCart | 列表含 ＋／－／刪除，總金額，送出訂單（orders → SCOPE_IDENTITY → orderDetails） | ✅ |
| FormPOS | 預設列出今天訂單，ID／狀態／日期查詢，明細，狀態推進與取消 | 🟡 有 bug |
| FormReport | 介面已有（日報／周報／月報／季報、起訖日期、總營業額、訂單筆數、平均客單價、Chart） | 🔴 無邏輯，POS 的「報表統計」按鈕也沒綁事件 |

## 資料庫結構（從程式中的 SQL 反推，尚無建表腳本）
- **products**：productID、productName、unitPrice、classID（1～4）、imageName
- **orders**：orderID（IDENTITY）、totalPrice、orderStatus（int）、orderTime
- **orderDetails**：orderID、productID、unitPrice、quantity、discount（目前固定寫 1）、subTotal、customizeDetail（飯量 int，可為 NULL）
- 列舉（`Enum.cs`）：`RiceAmount` 正常 1／少飯 2／無飯 3；`OrderStatus` 審核中 0／製作中 1／待取餐 2／已取餐 3／已取消 10

## 已知 Bug（依嚴重程度）
1. **POS 搜尋預設無法使用**：`dtpStart >= dtpEnd` 就擋下，兩者預設都是今天，連只用 ID 或狀態查詢也被擋；也無法查同一天。
2. **POS 輸入非數字訂單 ID 會當掉**：SQL 已加入 `@SearchID`，但轉換失敗時沒給參數值 → SqlException。
3. **POS 未選訂單就按取消**：對 orderID 0 執行 UPDATE，之後 `CurrentRow` 為 null → NullReferenceException；取消前也沒有確認視窗。
4. **推進狀態／取消後只重新載入今天的訂單**：搜尋結果消失；若操作的不是今天的訂單，會選錯列或當掉。
5. **POS 明細「客製」欄顯示 1／2／3**，不是「正常／少飯／無飯」。
6. **送出訂單沒有 Transaction**：寫到一半失敗會留下沒有明細的訂單。
7. 商品卡片只有點圖片才有反應，點名稱或價格沒作用。
8. 同商品同飯量加入購物車會變成兩筆，不會合併數量。

## 程式碼品質問題
- 連線字串在 4 個表單各建立一次；圖片路徑寫死為 `C:\Users\USER\Desktop\...\productImages`。
- 沒有 try-catch；`SqlConnection`、`SqlDataReader`、`FileStream` 沒有用 `using`。
- 狀態的文字／數字對照散在三處：SQL 的 `CASE`、`statusMap` 字典、`switch`。
- 殘留：`Enum.cs` 中空的 `class Enum`（與 `System.Enum` 同名）、空的事件處理器、FormMenu 未使用的 `imageListProduct`、0 byte 的 `商品對照ID.txt`、表單標題仍是 `FormMain` 等預設值。
- 配色常數（主色 `(200,37,30)`、背景 `(245,232,231)`、文字 `(61,61,61)`）在每個表單的 Load 中重複寫。

## 高 DPI 問題
開發機是 Parallels 虛擬機，主螢幕 3840×2160、Windows 縮放 200%。
- `FormCart.Designer.cs` 的 `AutoScaleDimensions` 是 `13F, 24F`，其他 5 個表單是 `6F, 12F`，縮放基準不一致。
- 動態產生的元件使用固定像素（卡片 `250×220`、購物車列高 `70`、圖片高 `160`），不會被自動縮放。
- `app.manifest` 有宣告 PerMonitorV2，但 `App.config` 沒有對應的 `DpiAwareness` 設定。
- 預定修法：統一 `AutoScaleDimensions`、App.config 加 `<System.Windows.Forms.ApplicationConfigurationSection><add key="DpiAwareness" value="PerMonitorV2" /></...>`、動態尺寸改用 `LogicalToDeviceUnits()`；之後一律在 VS 的 100% 模式下開設計工具。

## 補完順序（待逐項確認）
1. 修正 POS bug（上方 1～5）。
2. 完成 FormReport：日／周／月／季的營業額、訂單數、客單價，加上 Chart（每日營收、熱銷商品）。
3. 重構：新增 `DBHelper`，連線字串移到 App.config，圖片改相對路徑，加上例外處理與 `using`。
4. 高 DPI 修正（見上節）。
5. 新增 `BentoPOS` 建表與種子資料 SQL 腳本。
6. 細節：整張卡片可點、購物車合併同品項、取消前確認、送單使用 Transaction、表單標題。
7. （加分）人氣品項區塊、商品管理（新增／修改／下架）。

## 上 GitHub 前的準備
- 目前**沒有 git**，需要 `git init`。
- `.gitignore`：排除 `bin/`、`obj/`、`.vs/`、`packages/`、`*.user`。
- 把 `productImages` 搬進專案內（建議設為「複製到輸出目錄」），程式改用相對路徑。
- 把 DB 建表／種子資料腳本放進 repo，例如 `Database/BentoPOS.sql`。
- 撰寫 `README.md`：功能介紹、截圖、環境需求、建置與執行步驟。
- 檢查 repo 內沒有個人資訊（例如寫死的使用者路徑）。

## 工作約定
- 所有修改都在本資料夾進行。
- 使用者是學員，說明以繁體中文為主，程式註解延續現有的中文註解風格。
- 不要用 VS 設計工具以外的方式大幅改動 `*.Designer.cs` 的版面；必要的小修改要確認 VS 仍能開啟設計畫面。
