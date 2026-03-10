# HappyShop-Sys 電商平台

## 專案概述
全端電商平台，包含用戶系統、商品管理、購物車與訂單、管理後台，支援多語系（繁體中文、簡體中文、英文、泰文）。

## 技術棧
- **後端**: .NET 8 Web API, Entity Framework Core 8, JWT 認證
- **前端**: Vue 3 (Composition API + `<script setup>`), Element Plus, Pinia, Vue Router 4, Vite, Axios, vue-i18n 9
- **資料庫**: PostgreSQL (透過 Npgsql EF Core Provider)
- **語言**: 後端 C#, 前端 JavaScript
- **國際化**: 前端 vue-i18n, 後端 MessageService (Accept-Language header)

## 專案結構
```
HappyShop-Sys/
├── HappyShop.Api/              # .NET 8 Web API
│   ├── Controllers/            # API 控制器
│   ├── Data/                   # DbContext
│   ├── Models/
│   │   ├── Entities/           # 資料庫實體
│   │   └── DTOs/               # 資料傳輸物件
│   ├── Services/               # 業務邏輯層
│   │   └── MessageService.cs   # 多語系訊息服務
│   ├── Program.cs              # 應用程式進入點與設定
│   └── appsettings.json        # 組態設定
├── database/
│   └── init.sql                # 資料庫初始化腳本
└── happyshop-web/              # Vue 3 前端
    ├── src/
    │   ├── api/                # Axios API 封裝
    │   ├── i18n/               # 國際化設定
    │   │   ├── index.js        # vue-i18n 設定
    │   │   └── locales/        # 翻譯檔案
    │   │       ├── zh-TW.json  # 繁體中文
    │   │       ├── zh-CN.json  # 簡體中文
    │   │       ├── en.json     # 英文
    │   │       └── th.json     # 泰文
    │   ├── router/             # Vue Router 路由設定
    │   ├── stores/             # Pinia 狀態管理
    │   ├── views/              # 頁面元件
    │   │   └── admin/          # 管理後台頁面
    │   ├── layouts/            # 佈局元件
    │   ├── components/         # 通用元件
    │   │   └── LanguageSwitcher.vue  # 語言切換元件
    │   ├── App.vue
    │   └── main.js
    ├── index.html
    ├── vite.config.js
    └── package.json
```

## 核心功能模組

### 用戶系統
- 註冊、登入、登出
- 角色區分（普通用戶 / 管理員）
- 個人資料管理
- 修改密碼

### 商品管理
- 商品的 CRUD 操作
- 商品分類（樹狀結構，支援子分類）
- 商品搜尋與篩選（關鍵字、分類、價格區間）
- 商品排序（最新、價格、銷量）
- 商品圖片管理（ImageUrl + JSONB Images 陣列）
- 庫存管理（PostgreSQL 觸發器自動扣減/恢復）

### 購物車與訂單
- 加入/移除/清空購物車
- 結帳流程（訂單建立，自動清除購物車）
- 訂單狀態流轉：pending → paid → shipping → completed
- 訂單取消（pending 狀態可取消，觸發器自動恢復庫存）
- 訂單歷史查詢

### 管理後台
- 商品管理界面（CRUD、搜尋、分頁）
- 分類管理界面（樹狀展示、CRUD）
- 訂單管理界面（出貨、完成）
- 儀表板統計（總訂單、總營收、待處理訂單、今日訂單）

### 國際化 (i18n)
- 支援語言：繁體中文 (zh-TW)、簡體中文 (zh-CN)、英文 (en)、泰文 (th)
- 前端：使用 vue-i18n v9，翻譯檔案在 `src/i18n/locales/`
- 後端：MessageService 根據 `Accept-Language` header 返回對應語言的訊息
- 語言偏好存儲在 localStorage (`locale` key)
- 語言切換元件 (LanguageSwitcher) 位於頁面頂部導航欄

## 開發指引

### 後端慣例
- Controller 只做參數驗證與呼叫 Service，業務邏輯放 Service 層
- 使用 DTOs 進行資料傳輸，不直接暴露 Entity
- API 路由格式: `api/[controller]`，RESTful 風格
- 認證使用 JWT Bearer Token，放在 Authorization header
- 密碼使用 BCrypt 雜湊
- 統一回傳格式: `{ code, message, data }`
- 訊息本地化：透過注入 MessageService，使用 `_msg.T("key")` 翻譯訊息字串

### 前端慣例
- 使用 Composition API + `<script setup>` 語法
- Element Plus 全域引入，圖標全域註冊
- API 請求統一透過 `src/api/` 封裝，axios 攔截器自動附加 Token 和 Accept-Language
- 路由守衛處理認證與權限檢查
- Pinia store 管理用戶狀態與購物車狀態
- 所有用戶可見文字使用 `t('key')` 國際化函數
- 新增頁面時需同步更新四個語系檔案

### 資料庫
- 連線字串在 `appsettings.json` 的 `ConnectionStrings:DefaultConnection`
- 使用 EF Core Code First + Migrations
- 遷移指令: `dotnet ef migrations add <Name>` / `dotnet ef database update`
- PostgreSQL 觸發器：自動更新 updated_at、庫存扣減/恢復、銷量計算

### 啟動方式
- 後端: `cd HappyShop.Api && dotnet run` (預設 http://localhost:5000)
- 前端: `cd happyshop-web && npm install && npm run dev` (預設 http://localhost:5173)
- 前端 dev server 透過 Vite proxy 將 `/api` 請求轉發至後端

## API 文檔

### 認證 API
| 方法 | 路由 | 說明 | 認證 |
|------|------|------|------|
| POST | `/api/auth/login` | 登入 | 否 |
| POST | `/api/auth/register` | 註冊 | 否 |
| POST | `/api/auth/change-password` | 修改密碼 | 是 |

### 用戶 API
| 方法 | 路由 | 說明 | 認證 |
|------|------|------|------|
| GET | `/api/user/profile` | 取得個人資料 | 是 |
| PUT | `/api/user/profile` | 更新個人資料 | 是 |

### 分類 API
| 方法 | 路由 | 說明 | 認證 |
|------|------|------|------|
| GET | `/api/category` | 取得分類樹 | 否 |
| GET | `/api/category/{id}` | 取得單一分類 | 否 |
| POST | `/api/category` | 新增分類 | Admin |
| PUT | `/api/category/{id}` | 更新分類 | Admin |
| DELETE | `/api/category/{id}` | 刪除分類 | Admin |

### 商品 API
| 方法 | 路由 | 說明 | 認證 |
|------|------|------|------|
| GET | `/api/product` | 商品列表（分頁、篩選、排序） | 否 |
| GET | `/api/product/{id}` | 取得商品詳情 | 否 |
| POST | `/api/product` | 新增商品 | Admin |
| PUT | `/api/product/{id}` | 更新商品 | Admin |
| DELETE | `/api/product/{id}` | 刪除商品（軟刪除） | Admin |

### 購物車 API
| 方法 | 路由 | 說明 | 認證 |
|------|------|------|------|
| GET | `/api/cart` | 取得購物車 | 是 |
| POST | `/api/cart` | 加入購物車 | 是 |
| PUT | `/api/cart/{id}` | 更新數量 | 是 |
| DELETE | `/api/cart/{id}` | 移除單項 | 是 |
| DELETE | `/api/cart` | 清空購物車 | 是 |

### 訂單 API
| 方法 | 路由 | 說明 | 認證 |
|------|------|------|------|
| GET | `/api/order` | 我的訂單列表 | 是 |
| GET | `/api/order/{id}` | 訂單詳情 | 是 |
| POST | `/api/order` | 建立訂單 | 是 |
| PUT | `/api/order/{id}/pay` | 付款 | 是 |
| PUT | `/api/order/{id}/cancel` | 取消訂單 | 是 |
| GET | `/api/order/all` | 所有訂單（管理） | Admin |
| PUT | `/api/order/{id}/ship` | 出貨 | Admin |
| PUT | `/api/order/{id}/complete` | 完成訂單 | Admin |
| GET | `/api/order/stats` | 統計數據 | Admin |

### API 回應格式
```json
{
  "code": 200,
  "message": "Success",
  "data": { ... }
}
```
- `code`: 200 表示成功，400 表示失敗
- `message`: 根據 `Accept-Language` header 返回對應語言的訊息
- `data`: 回應資料

### 分頁回應格式
```json
{
  "code": 200,
  "message": "Success",
  "data": {
    "items": [...],
    "total": 100,
    "page": 1,
    "pageSize": 10,
    "totalPages": 10
  }
}
```

## 注意事項
- appsettings.json 中的 JWT Key 和資料庫密碼僅供開發用，生產環境需替換
- 前端 Vite proxy 設定在 `vite.config.js`
- NpgsqlDataSourceBuilder 需呼叫 `EnableDynamicJson()` 以支援 JSONB 序列化
- 新增/修改用戶可見文字時，需同步更新 4 個語系翻譯檔案
