# tw-hr-system

符合台灣勞動法規的人資系統（面試作品）；之後可接「問人資」RAG。

## 免責聲明

本專案為**學習／面試用 side project**，非正式商用人資系統，也**非正式法律諮詢**。

- 法規條文與解讀僅供示範；實務請以[全國法規資料庫](https://law.moj.gov.tw/)最新版本及主管機關／專業意見為準。
- 系統計算結果（特休、加班等）不保證完整涵蓋所有個案與例外。
- 請勿放入真實員工個資、公司內部機密或正式環境連線資訊。

## 技術

| 層 | 技術 |
|---|---|
| API | ASP.NET Core（本機 SDK 為 **.NET 11**；原訂 10，以本機可跑為準） |
| Domain / Infra | classlib，`net11.0`；EF Core + **SQL Server**（Repository 已接） |
| 測試 | xUnit（後端）、Vitest（Angular） |
| 前端 | Angular 21（`web/`） |
| CI | GitHub Actions：`dotnet build`／`dotnet test`／Vitest |

## 怎麼跑起來

```bash
# （可選）本機 SQL Server：Docker
docker compose up -d
# 連線字串見 src/Hr.Api/appsettings.Development.json
# 建表可暫時用：在有連線時呼叫 db.Database.EnsureCreated()（之後再改 Migration）

# 後端
dotnet restore Hr.slnx
dotnet run --project src/Hr.Api
# 瀏覽 GET http://localhost:5077/health

# 後端測試（Infrastructure 測用 SQLite 記憶體，不必開 Docker）
dotnet test Hr.slnx

# 前端
cd web && npm install && npm start
# 前端測試
cd web && npm test -- --watch=false
```

## 專案結構

```
tw-hr-system/
  src/Hr.Api/             # HTTP、JWT（之後）、組裝 DI
  src/Hr.Domain/          # 法規商業規則（LeaveCalculator 等）
  src/Hr.Infrastructure/  # EF／SQL Server、外部服務
  tests/Hr.Domain.Tests/
  tests/Hr.Api.Tests/
  web/                    # Angular + Vitest
  docs/handoff.md         # 學習進度
  docs/spec.md            # 系統規格
  docs/laws/              # 法規原文（RAG 知識庫）
  .github/workflows/ci.yml
```

## 模組進度

| 模組 | 狀態 |
|---|---|
| 0. 專案骨架（/health、CI） | 完成 |
| 規格＋法規 docs | 完成 |
| 1. 員工／部門／JWT | 未開始 |
| 2. 請假簽核 | 未開始 |
| 3. 排班出勤 | 未開始 |
| 4. 報表 | 未開始 |
| （之後）問人資 RAG | 先不做 |

## 課綱進度

> 節奏：分層多講、JWT 從零帶做、法規邊讀邊寫。

- [x] **0a.** 程度確認
- [x] **0b.** 選定 DB＝SQL Server
- [x] **1.** 專案骨架驗收
- [x] **2.** 規格＋法規 docs
- [ ] **3.** 模組 1：員工／部門／JWT
- [ ] **4.** 模組 2：請假簽核
- [ ] **5.** 模組 3：排班出勤
- [ ] **6.** 模組 4：報表

## 怎麼上課

- 一次一小步；先聽說明，說 OK 再寫碼
- 「提示」／「看答案」／「你寫」
- 過關＝能逐行解釋

進度：[`docs/handoff.md`](docs/handoff.md)　·　程式地圖：[`docs/code-map.md`](docs/code-map.md)
