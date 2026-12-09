---
name: repo-secret-hygiene
description: >-
  禁止把真實姓名、token、.env、私鑰推進 git。Use when git add、commit、push、
  stage、機敏、個資、姓名、secret、清歷史、開新課填 handoff／README。
---

# Repo 機敏／個資衛生

**Canonical：** [`wewececetw/dotfiles`](https://github.com/wewececetw/dotfiles) `skills/common/repo-secret-hygiene`（三台 `./install.sh`）。  
本檔僅課務模板提醒；改規則只改 dotfiles 再 install。

## 絕對不要進 git

- **真實姓名**（含 README／handoff／teacher skill「學生叫…」）→ 用「學生」或暱稱
- `.env`、含密碼／token／API key 的設定（`.env.example` 只留空鍵名）
- 私鑰、`*.pem`（DH params 除外仍盡量別當秘密依賴）、`credentials*`、secrets 檔
- 看起來像真值的 `ghp_`／`github_pat_`／`sk-`／`sk-ant-`／`AKIA`／`xox`／`BEGIN PRIVATE KEY`

## stage／commit 前（必做）

1. 對**本次要 stage 的檔**掃：真實姓名、上列 token 形態、誤加的 `.env`
2. 命中 → **先警告並停下**；未獲使用者明確同意，不 `git add`／不 commit
3. 使用者說「清掉」→ 改工作區後再 commit；若還要清**歷史**，用 `git filter-repo --replace-text`／`--invert-paths`（或等價），有 remote 才 `push --force-with-lease`（main／共用分支先講後果）

## 開新課／改 handoff

- `{{STUDENT_BACKGROUND}}`、README 開頭、teacher skill：**禁止填真實姓名**
- 已寫進檔的姓名：當機敏清掉（含歷史，若使用者要求「都清」）

## 掃描範圍提醒

- 本機未追蹤檔、gist、搜尋快取、舊 clone **不在預設保證內**
- Laravel／說明文字裡的 `password`、`env('AWS_SECRET…')`、註解中的 `sk-ant-` **型態名**多半是誤報；有**完整真值**才當外洩

## 不要做的事

- 不在聊天貼出完整 secret
- 不擅自 force push 共用分支（除非使用者這次明確要清歷史）
- 不修改 `git config`
