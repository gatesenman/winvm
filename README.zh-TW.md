# WinVM

[English](README.md) · [简体中文](README.zh-CN.md) · **繁體中文** · [日本語](README.ja.md) · [한국어](README.ko.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Русский](README.ru.md)

Windows 上的 Hyper-V 虛擬機管理器：創建、啓動、連接，並從官方源下載 ISO 安裝系統。

WinVM 是 Windows 上的 Hyper-V 虛擬機管理器。現有說明中的版本爲 **1.6.0**。本倉庫不包含安裝包。需要已啓用 Hyper-V 的 Windows。本專案使用 MIT 授權條款。詳見 [LICENSE](LICENSE) 檔案。

## 介面截圖

![WinVM Hyper-V 管理器：虛擬機列表與詳情](docs/screenshots/01-main.png)

*WinVM Hyper-V 管理器：虛擬機列表與詳情*

![新建虛擬機對話框：名稱、作業系統、處理器、記憶體、磁碟與網路](docs/screenshots/02-new-vm.png)

*新建虛擬機對話框：名稱、作業系統、處理器、記憶體、磁碟與網路*

![系統映像庫：Linux 發行版與下載操作](docs/screenshots/03-image-gallery.png)

*系統映像庫：Linux 發行版與下載操作*

## 功能特色

- 嚮導式創建 Generation 2 虛擬機（Windows 11 可啓用 TPM + Secure Boot）。
- 解析並下載官方 ISO（Linux 校驗和目錄；Windows 優先 zh-CN），支持進度、暫停、斷點續傳與校驗。
- 連接方式：vmconnect / Enhanced Session、來賓 RDP、SSH；可複製連接資訊。
- 「基礎環境」嚮導：RDP / OpenSSH、主機名、時區、本地使用者腳本（密碼只寫入本機腳本目錄，不寫日誌）。
- 命令行：`WinVM.exe --list-ready`、`--connect-info` 輸出 JSON，便於同機發現。

## 執行環境

需要已啓用 Hyper-V 的 Windows。項目爲 C# / .NET 8（`net8.0`），`WinVM.csproj`。

## 安裝

源碼在倉庫根目錄。本倉庫不包含安裝包。需要 Windows，並已啓用 Hyper-V。

```bash
dotnet build WinVM.csproj -c Release
dotnet run --project WinVM.csproj
```

## 技術棧

- C# / .NET 8
- Hyper-V

## 貢獻

歡迎透過 Issue 和 Pull Request 參與，詳見 [CONTRIBUTING.md](CONTRIBUTING.md)。安全問題請按 [SECURITY.md](SECURITY.md) 私下回報。參與時請遵守 [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md)。

## 安全性

請透過 [GitHub Security Advisories](https://github.com/gatesenman/winvm/security/advisories/new) 私下回報安全漏洞，不要在公開 Issue 中回報。詳見 [SECURITY.md](SECURITY.md)。

## 授權條款

本專案使用 MIT 授權條款。詳見 [LICENSE](LICENSE) 檔案。

## 版本检查与更新

- **当前版本**：见本仓库 `package.json` / `VERSION` / 应用关于对话框中的版本号。
- **检查最新版**：打开 [GitHub Releases](https://github.com/gatesenman/winvm/releases/latest)，或在桌面应用中使用 **帮助 → 检查更新…**（若提供）。
- **在线更新**：桌面安装版可从关于/帮助入口下载最新 Release 安装包并打开安装；库与 CLI 请使用对应包管理器或 `git pull` 后按文档重新安装。
- **命令行检查（可选）**：

```bash
curl -s https://api.github.com/repos/gatesenman/winvm/releases/latest | python3 -c "import sys,json; d=json.load(sys.stdin); print(d.get('tag_name'), d.get('html_url'))"
```

## 版权说明

Copyright © 2026 gaosichun540（ken · https://x.com/gaosichun540）

