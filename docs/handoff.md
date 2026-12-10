# tw-hr-system 學習交接

> 跨對話共用狀態。**新對話開場必讀本檔**，並讀 [`docs/code-map.md`](code-map.md)。

## 更新時間

2026-12-09 晚（複習 API 中；程度對照已寫入）

## 學生／節奏

- 背景：Laravel／PHP；C# 課＋**mini-admin-lab 421 已完成**（Controller、EF、Repository、JWT、`WebApplicationFactory`、Angular＋TDD）。程度對照以 lab 為準，路徑約 `~/Projects/mini-admin-lab`。
- 人資相對 lab：**分層更嚴**、DI 收到 extension、Minimal API 包裝新；JWT 語法做過，本專案「主管只看本部門」規則尚未做。法規邊做邊讀。
- 節奏：一次一小步；先說明 → 人說 OK 再寫；TDD；法規不確定標 TODO 問人。
- **熟的也要檢核**：標「熟／對 lab」仍用 1～2 短問確認真會，不直接跳過；答不出就當微新重講。
- 分支規則：功能在 `feature/*`（短名）；upstream 必須是 `origin/feature/<同名>`；合 main 前先問人。
- 目前分支：`feature/hr-emp` → 追蹤 `origin/feature/hr-emp`。

## 怎麼讀 code（依程度）

| 檔／概念 | 對學生 | 讀法 |
|---|---|---|
| Domain 實體、Repository 介面＋實作 | 熟 | 對 lab Member／Product＋`EfMemberRepository` |
| `Program.cs` 掛 endpoint／DI 呼叫 | 熟到微新 | lab 全寫在 `Program`；這裡改叫 `AddHrInfrastructure` |
| `DependencyInjection.cs` 兩 overload | 微新、該啃透 | ＝lab `Program` 的 AddDbContext／AddScoped 搬家；測用 SQLite＝lab Factory |
| `HrApiFactory` | 熟 | 幾乎同 `MembersApiFactory` |
| `*Endpoints` Minimal API | 新包裝 | 行為像 Controller；一次只追一條 HTTP |
| Domain 驗證 → Endpoint 轉 4xx | 需鞏固 | lab 較少「規則在 Domain、HTTP 只轉狀態碼」 |
| JWT（下一刀） | 語法熟、規則新 | 對 lab JWT；新人資授權規則 |

難啃時先問「這行對應 lab 哪一段？」對不上再講解。教法細節見 `.cursor/skills/hr-teacher`。

## 進度

### 已 push（`origin/feature/hr-emp` tip ≈ `3d91dc5`）

| 區塊 | 內容 |
|---|---|
| 骨架 | ASP.NET Core `net11.0`、Angular `web/`、CI、`GET /health` |
| 規格／法規 | `docs/spec.md`、`docs/laws/*.md`（已與 law.moj.gov.tw 對過） |
| Domain | `Department`／`Employee` + 單元測 |
| Infrastructure | `HrDbContext`、Repository、SQLite 整合測、`docker-compose` SQL Server |
| 角色拍板 | Admin＝超管；允許 HR+Manager 聯集；離職員工可被讀改、本人無權限 |

### 本機未 commit（API 刀，尚未 push）

```
M  src/Hr.Api/Program.cs
M  src/Hr.Infrastructure/DependencyInjection.cs
M  tests/Hr.Api.Tests/Hr.Api.Tests.csproj
?? src/Hr.Api/Endpoints/
?? tests/Hr.Api.Tests/DepartmentEndpointTests.cs
?? tests/Hr.Api.Tests/EmployeeEndpointTests.cs
?? tests/Hr.Api.Tests/HrApiFactory.cs
```

內容：Minimal API（部門／員工 CRUD 入口）＋ Api 測（`HrApiFactory` 用 SQLite）。**全測曾綠；尚無 JWT。**  
（handoff／code-map／README／hr-teacher 文件已另 commit。）

### 尚未做

- JWT 登入與角色授權（Manager 只看本部門等）
- EF Migration（測用 `EnsureCreated`／SQLite；正式 SQL Server 之後再 Migration）
- 請假／出勤／報表模組
- 合併 `feature/hr-emp` → `main`（需先問人）

## 明天建議順序

1. 開**新對話**；agent 讀 `docs/handoff.md` + `docs/code-map.md` + `git status -sb`。
2. 帶學生用 code-map **複習**（不必再寫新功能）。
3. 人 OK 後：**commit＋push** 未提交的 API 刀（中文訊息、author barron、清 Co-authored-by）。
4. 再說明下一刀 JWT，等 OK 才寫。

## 驗證指令

```bash
dotnet test Hr.slnx
# 或
dotnet test tests/Hr.Domain.Tests
dotnet test tests/Hr.Infrastructure.Tests
dotnet test tests/Hr.Api.Tests
```

## 學生卡過、需鞏固

- 三層各放什麼（Domain／Infrastructure／Api）
- Repository 為何同 Code 要丟例外
- `Assert.Equal`／Given-When-Then
- （明天）HTTP Endpoint 與 JWT

## 開場句（給下一個 agent）

你是資深後端導師。先讀本檔（含「怎麼讀 code」）與 `docs/code-map.md`；講解優先對照 mini-admin-lab。先幫學生理解現況與未 commit 的 API；不要急著開 JWT。commit／合 main 前先問人。用繁中、精簡。
