# tw-hr-system 程式地圖（給人複習＋給 agent 接續）

> 對應分支 `feature/hr-emp`。讀完應能說出：請求從哪進、規則在哪、資料怎麼存。

## 1. 三層在幹嘛（一句話）

```text
瀏覽器／測試  →  Hr.Api（HTTP）
                    ↓ 呼叫介面
                 Hr.Domain（員工／部門長怎樣、Repository 合約）
                    ↑ 實作
                 Hr.Infrastructure（EF＋SQL Server／測用 SQLite）
```

| 專案 | 放什麼 | 不放什麼 |
|---|---|---|
| `Hr.Domain` | 實體、`Create` 驗證、Repository **介面** | EF、HTTP、連線字串 |
| `Hr.Infrastructure` | `HrDbContext`、Repository **實作**、`AddHrInfrastructure` | 商業規則細節（盡量留 Domain） |
| `Hr.Api` | Minimal API endpoints、組裝 DI | 直接寫 SQL |

## 2. 關鍵檔（建議閱讀順序）

### Domain（先懂「東西長怎樣」）

1. [`src/Hr.Domain/Department.cs`](../src/Hr.Domain/Department.cs)  
   - `Create(code, name)`：空白就丟 `ArgumentException`  
2. [`src/Hr.Domain/Employee.cs`](../src/Hr.Domain/Employee.cs)  
   - `Create(...)`：員編／姓名／部門／職稱；預設 `IsActive=true`  
   - `Deactivate()`：改成離職  
3. [`src/Hr.Domain/IDepartmentRepository.cs`](../src/Hr.Domain/IDepartmentRepository.cs)／[`IEmployeeRepository.cs`](../src/Hr.Domain/IEmployeeRepository.cs)  
   - 只定義「要能存／查／更新」，不管用哪個資料庫  

對應測試：`tests/Hr.Domain.Tests/DepartmentTests.cs`、`EmployeeTests.cs`

### Infrastructure（再懂「怎麼存」）

4. [`src/Hr.Infrastructure/Persistence/HrDbContext.cs`](../src/Hr.Infrastructure/Persistence/HrDbContext.cs)  
   - 表名、唯一索引（Code、EmployeeNumber）  
5. [`src/Hr.Infrastructure/Persistence/DepartmentRepository.cs`](../src/Hr.Infrastructure/Persistence/DepartmentRepository.cs)  
   - `AddAsync`：若 Code 已存在 → `InvalidOperationException("部門代碼已存在。")`  
6. [`src/Hr.Infrastructure/DependencyInjection.cs`](../src/Hr.Infrastructure/DependencyInjection.cs)  
   - `AddHrInfrastructure(connectionString)` → SQL Server  
   - `AddHrInfrastructure(Action<DbContextOptionsBuilder>)` → 測用可換 SQLite  

對應測試：`tests/Hr.Infrastructure.Tests/*RepositoryTests.cs`（記憶體 SQLite，不必開 Docker）

### Api（最後懂「外面怎麼打」）— 多數尚未 commit

7. [`src/Hr.Api/Program.cs`](../src/Hr.Api/Program.cs)  
   - 有連線字串才註冊 Infrastructure  
   - 掛 `/health`、部門／員工 endpoints  
8. [`src/Hr.Api/Endpoints/DepartmentEndpoints.cs`](../src/Hr.Api/Endpoints/DepartmentEndpoints.cs)  
   - `POST /api/departments` → 201；重複 → 409  
   - `GET /api/departments/{code}` → 200／404  
9. [`src/Hr.Api/Endpoints/EmployeeEndpoints.cs`](../src/Hr.Api/Endpoints/EmployeeEndpoints.cs)  
   - `POST /api/employees`（用 `departmentCode` 找部門）  
   - `GET /api/employees/{employeeNumber}`  

對應測試：`tests/Hr.Api.Tests/DepartmentEndpointTests.cs` 等；工廠 [`HrApiFactory.cs`](../tests/Hr.Api.Tests/HrApiFactory.cs) 把 DB 換成 SQLite。

**重要：** 目前 API **沒有 JWT**，任何人都能打。規格裡的角色要下一刀才做。

## 3. 一筆請求怎麼走（部門）

```text
POST /api/departments { "code":"HR", "name":"人資部" }
  → DepartmentEndpoints.CreateAsync
  → Department.Create(...)          // Domain 驗證
  → IDepartmentRepository.AddAsync  // 介面
  → DepartmentRepository            // EF SaveChanges
  → 201 + body
```

重複 Code：

```text
Repository 發現已存在 → InvalidOperationException
  → Endpoint catch → 409 Conflict
```

## 4. 規格與法規（別改亂）

- 行為契約：[`docs/spec.md`](spec.md)  
- 法條原文（RAG 用）：[`docs/laws/`](laws/)  
- 公開 repo 有免責：根目錄 `README.md`

## 5. 本機 SQL（選用）

```bash
docker compose up -d
# 連線字串：src/Hr.Api/appsettings.Development.json → ConnectionStrings:HrDb
```

測試**不需要** Docker（用 SQLite）。

## 6. 給下一個 agent 的硬約束

- 用繁中；一次一小步；先說明再等 OK。  
- 未 commit 的 API 先收尾，再 JWT。  
- commit：中文訊息、`--author="barron <wewececetw@gmail.com>"`、禁止 Co-authored-by、禁止 `git add -A`。  
- `feature/hr-emp` push 用 `origin HEAD:feature/hr-emp`；合 main 先問人。  
- 法規解讀不確定 → TODO 問人，勿自編。
