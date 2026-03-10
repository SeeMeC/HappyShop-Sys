# HappyShop-Sys 電商平台

全端電商平台，包含用戶管理、商品目錄、購物車、訂單處理與管理後台，支援多語系介面（繁體中文、簡體中文、英文、泰文）。

## 技術棧

| 層級 | 技術 |
|------|------|
| 後端 | .NET 9, ASP.NET Core Web API, Entity Framework Core 9, JWT 認證 |
| 前端 | Vue 3 (Composition API), Element Plus, Pinia, Vue Router 4, Vite, Axios, vue-i18n 9 |
| 資料庫 | PostgreSQL (Npgsql EF Core Provider) |
| 國際化 | 前端: vue-i18n / 後端: MessageService (Accept-Language header) |

## 專案結構

```
HappyShop-Sys/
├── HappyShop.Api/              # .NET 9 Web API
│   ├── Controllers/            # API 控制器
│   ├── Data/                   # DbContext
│   ├── Models/
│   │   ├── Entities/           # 資料庫實體
│   │   └── DTOs/               # 資料傳輸物件
│   ├── Services/               # 業務邏輯層
│   ├── Program.cs              # 應用程式進入點
│   └── appsettings.json        # 組態設定
├── database/
│   └── init.sql                # 資料庫初始化腳本
└── happyshop-web/              # Vue 3 前端
    ├── src/
    │   ├── api/                # Axios API 封裝
    │   ├── i18n/locales/       # 翻譯檔案 (zh-TW, zh-CN, en, th)
    │   ├── router/             # Vue Router 路由設定
    │   ├── stores/             # Pinia 狀態管理
    │   ├── views/              # 頁面元件
    │   │   └── admin/          # 管理後台頁面
    │   ├── layouts/            # 佈局元件
    │   └── components/         # 通用元件
    ├── vite.config.js
    └── package.json
```

## 環境需求

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Node.js](https://nodejs.org/)（建議使用 LTS 版本）
- [PostgreSQL](https://www.postgresql.org/)

## 快速開始

### 1. 資料庫設定

建立 PostgreSQL 資料庫並執行初始化腳本：

```bash
psql -U postgres -f database/init.sql
```

如需修改連線字串，請編輯 `HappyShop.Api/appsettings.json`：

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=happyshop;Username=postgres;Password=yourpassword"
  }
}
```

執行 EF Core 資料庫遷移：

```bash
cd HappyShop.Api
dotnet ef database update
```

### 2. 啟動後端

```bash
cd HappyShop.Api
dotnet run
```

API 伺服器啟動於 **http://localhost:5000**，Swagger UI 可於 `/swagger` 存取。

### 3. 啟動前端

```bash
cd happyshop-web
npm install
npm run dev
```

開發伺服器啟動於 **http://localhost:5173**，`/api` 請求透過 Vite 代理轉發至後端。

## 功能模組

### 用戶系統
- 註冊、登入、登出
- 角色區分（普通用戶 / 管理員）
- 個人資料管理與修改密碼

### 商品管理
- 商品 CRUD 操作（支援軟刪除）
- 商品分類（樹狀結構，支援子分類）
- 搜尋與篩選（關鍵字、分類、價格區間）
- 排序（最新、價格、銷量）
- 圖片管理（ImageUrl + JSONB 圖片陣列）
- 庫存管理（PostgreSQL 觸發器自動扣減/恢復）

### 購物車與訂單
- 加入 / 更新 / 移除購物車商品，清空購物車
- 結帳流程（自動清除購物車）
- 訂單狀態流轉：`pending` → `paid` → `shipping` → `completed`
- 訂單取消（僅限 pending 狀態，觸發器自動恢復庫存）
- 訂單歷史查詢

### 管理後台
- 商品管理（CRUD、搜尋、分頁）
- 分類管理（樹狀展示、CRUD）
- 訂單管理（出貨、完成）
- 儀表板統計（總訂單數、總營收、待處理訂單、今日訂單）

### 國際化 (i18n)
- 支援語言：繁體中文 (zh-TW)、簡體中文 (zh-CN)、English (en)、ไทย (th)
- 語言偏好存儲於 `localStorage`
- 後端訊息透過 `Accept-Language` header 回傳對應語言

## API 總覽

| 模組 | 端點 | 認證 |
|------|------|------|
| 認證 | `POST /api/auth/login`、`register`、`change-password` | 公開（修改密碼需認證） |
| 用戶 | `GET/PUT /api/user/profile` | 用戶 |
| 分類 | `GET /api/category`、`GET /{id}`、`POST`、`PUT /{id}`、`DELETE /{id}` | 公開讀取 / 管理員寫入 |
| 商品 | `GET /api/product`、`GET /{id}`、`POST`、`PUT /{id}`、`DELETE /{id}` | 公開讀取 / 管理員寫入 |
| 購物車 | `GET/POST/DELETE /api/cart`、`PUT/DELETE /{id}` | 用戶 |
| 訂單 | `GET/POST /api/order`、`PUT /{id}/pay`、`PUT /{id}/cancel` | 用戶 |
| 訂單（管理） | `GET /api/order/all`、`PUT /{id}/ship`、`PUT /{id}/complete`、`GET /api/order/stats` | 管理員 |

### 回應格式

```json
{
  "code": 200,
  "message": "Success",
  "data": { ... }
}
```

分頁回應的 `data` 中包含 `items`、`total`、`page`、`pageSize` 和 `totalPages` 欄位。

## 開發備註

- **認證方式**：JWT Bearer Token，放在 `Authorization` header
- **密碼雜湊**：BCrypt
- **資料庫遷移**：`dotnet ef migrations add <Name>` / `dotnet ef database update`
- **PostgreSQL 觸發器**：自動更新 `updated_at`、庫存扣減/恢復、銷量計算
- **前端代理**：Vite 開發伺服器將 `/api` 請求代理至後端（設定於 `vite.config.js`）
- **新增翻譯**：需同步更新 `happyshop-web/src/i18n/locales/` 下的 4 個語系檔案

## 授權

本專案僅供學習與開發用途。
