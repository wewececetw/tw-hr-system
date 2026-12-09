# tw-hr-system 規格

> 本文件為學習／面試作品規格。非正式法律諮詢；免責見根目錄 [README.md](../README.md)。  
> 法規原文見 [docs/laws/](laws/)。

## 1. 系統目標

- 做出**可對台灣勞動法規寫測試**的人資系統（作品集），規則盡量對到條號。
- 技術：ASP.NET Core Web API + Angular；DB＝SQL Server；測試 xUnit／Vitest；CI 綠燈。
- **不做**：薪資計算與發放。
- **預留（先不做）**：「問人資」RAG——知識庫用 `docs/laws/*.md`；請假／加班計算做成 Domain service（如 `LeaveCalculator`、`OvertimeCalculator`）供之後當工具呼叫。

## 2. 角色與權限

角色：`Admin`、`HR`、`Manager`、`Employee`。一人一帳號；**允許同時擁有 `HR` + `Manager`**（實務上人資也可能兼部門主管）。其他組合模組 1 暫不開放（例如不與 `Employee`／`Admin` 混搭，除非之後另定）。

| 資源／動作 | Admin | HR | Manager | Employee |
|---|---|---|---|---|
| 登入／取得 JWT | ✓ | ✓ | ✓ | ✓ |
| 維護帳號與角色指派 | ✓ | — | — | — |
| 部門 CRUD | ✓ | ✓ | 讀本部門 | — |
| 員工 CRUD（全公司） | ✓ | ✓ | — | — |
| 員工讀取（本部門） | ✓ | ✓ | ✓ | — |
| 員工讀取／改本人 | ✓ | ✓ | ✓ | ✓（限本人） |
| 請假申請（本人） | ✓ | ✓ | ✓ | ✓ |
| 請假簽核（本部門） | ✓ | ✓ | ✓ | — |
| 請假維護（全公司） | ✓ | ✓ | — | — |
| 打卡／出勤（本人） | ✓ | ✓ | ✓ | ✓ |
| 出勤維護（全公司） | ✓ | ✓ | 本部門讀 | — |
| 報表匯出 | ✓ | ✓ | 本部門 | 本人 |

**範圍規則（模組 1 必做）**

- `Admin`＝**超管**：不綁部門、全公司可視／可維護（權限表已列者皆可）。
- `Manager`＝**部門主管**（權限角色，不是職稱「經理」）：員工列表／詳情**只能**看到本部門；跨部門回 403（預設）。
- `Employee`：**不能**讀其他員工資料。
- **`HR` + `Manager` 同時存在時**：權限取**聯集**（HR 的全公司維護能力仍在；Manager 的本部門簽核能力也在）。可見範圍以較寬者為準（有 HR 即可看全公司員工）。
- **離職員工**（`IsActive=false`）：
  - 其他角色（Admin／HR／Manager 在其可見範圍內）**可讀、可改**該筆員工資料。
  - 離職員工帳號本身：**不可有任何權限**（不可登入成功後當授權主體；實作時登入應拒絕或發不出可用角色）。

## 3. 模組 1：員工資料與權限

### 3.1 資料欄位

**Department**

| 欄位 | 說明 |
|---|---|
| Id | 主鍵 |
| Code | 部門代碼（唯一） |
| Name | 部門名稱 |

**Employee**

| 欄位 | 說明 |
|---|---|
| Id | 主鍵 |
| EmployeeNumber | 員工編號（唯一） |
| Name | 姓名 |
| HireDate | 到職日 |
| DepartmentId | 所屬部門 |
| Title | 職稱 |
| IsActive | 在職狀態 |
| （帳號） | 登入用識別與密碼雜湊、Role；細節實作時再定，不預埋半套欄位 |

### 3.2 User stories 與驗收

#### US-1.1 建立部門

**一句話**：HR／Admin 可建立部門。

**驗收**

1. Given 我是 HR 或 Admin，When 送出有效的 Code＋Name，Then 部門建立成功且可被查詢。
2. Given Code 已存在，When 再建立同 Code，Then 失敗（衝突），不覆蓋舊資料。

#### US-1.2 建立／維護員工

**一句話**：HR／Admin 可建立員工並指定部門、到職日、職稱、在職狀態。

**驗收**

1. Given 部門已存在，When HR 建立含員編／姓名／到職日／部門／職稱／在職的員工，Then 可依員編查到完整欄位。
2. Given 員編已存在，When 再建立同員編，Then 失敗（衝突）。
3. Given 員工在職，When HR 將 `IsActive` 改為 false，Then 之後查詢仍看得到該筆且狀態為否（刪除策略：模組 1 採軟狀態，不做硬刪）。

#### US-1.3 JWT 登入與角色

**一句話**：使用者以帳密登入取得 JWT，後續 API 依角色授權（寫法概念對照 mini-admin-lab，本專案重寫）。

**驗收**

1. Given 有效帳密，When POST 登入，Then 回傳 JWT，payload 含角色與（若有）員工／部門識別。
2. Given 無效帳密，When 登入，Then 401，不發 token。
3. Given 未帶 token，When 呼叫需授權的員工 API，Then 401。
4. Given Employee 角色 token，When 呼叫「全公司員工列表」或「建立員工」，Then 403。

#### US-1.4 Manager 只看本部門

**一句話**：主管只能看到自己部門的員工。

**驗收**

1. Given Manager 屬於部門 A，When 列出員工，Then 結果皆為部門 A。
2. Given Manager 屬於部門 A，When 讀取部門 B 員工 Id，Then 403（或等同「不可見」的約定，與上表一致）。
3. Given HR 或 Admin，When 列出員工，Then 可見全部部門。

#### US-1.5 Employee 本人資料

**一句話**：一般員工可讀（必要時改）本人基本資料，不可看別人。

**驗收**

1. Given Employee，When 讀本人資料，Then 200 且欄位正確。
2. Given Employee，When 讀其他員工 Id，Then 403。

## 4. 後續模組（僅索引，本步不展開）

| 模組 | 一句話 |
|---|---|
| 2. 請假與簽核 | 假別與特休／上限對法規；送出→主管簽核／駁回；餘額扣回 |
| 3. 排班與出勤 | 班別、打卡、遲到早退、加班倍率與一例一休檢查 |
| 4. 報表 | 出勤月報、請假統計、CSV 匯出 |
| （之後）問人資 RAG | 以 `docs/laws` + Domain calculator 為工具 |

## 5. 相關文件

- 法規原文：`docs/laws/*.md`
- 學習進度：`docs/handoff.md`
