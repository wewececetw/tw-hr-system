# tw-hr-system 學習交接

> 這份檔是跨對話的共用狀態。  
> 每階段結束要更新；新對話開場先讀這份。

## 更新時間

2026-12-09

## 學生

有 C#／ASP.NET／Angular 基礎（mini-admin-lab 有帶過）；分層沒看過、JWT 沒實作過、勞基法沒實際讀過。DB：SQL Server。

## 進度

- **已完成：** 骨架／法規；規格拍板（Admin 超管、HR+Manager 聯集、離職規則）
- **進行中：** `feature/hr-emp` — Domain 實體已 commit（尚未 push／設 upstream）
- **下一步：** push 分支；下一刀 Infrastructure 或 API（先講再寫）

## 今天／本次

- 分支：`feature/hr-emp`
- Domain TDD 已綠並 commit：`Department`／`Employee`

## 學生卡過、需鞏固

- Clean Architecture 分層（剛開始碰 Domain）
- JWT 實作
- 法規閱讀與對條號寫測

## 開場句

先讀本檔。若在 `feature/hr-emp`：先確認 Domain 測綠與實體，再決定下一刀（EF／API 先講）。對話已長，建議新開對話接續。
