# WinVM

[English](README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-TW.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Español](README.es.md) · [Français](README.fr.md) · **Deutsch** · [Português](README.pt.md) · [Русский](README.ru.md)

Ein Hyper-V-Verwalter virtueller Maschinen für Windows: erstellen, starten, verbinden und offizielle ISOs herunterladen.

WinVM ist ein Hyper-V-Verwalter für Windows. Version **1.6.0** wird im vorhandenen README genannt. Dieses Repository enthält keine Installer. Sie benötigen Windows mit aktiviertem Hyper-V. Zum Zeitpunkt der Erstellung dieses Dokuments war keine LICENSE-Datei vorhanden, daher ist die Lizenz unbestimmt.

## Screenshots

![WinVM-Hyper-V-Manager: VM-Liste und Details](docs/screenshots/01-main.png)

*WinVM-Hyper-V-Manager: VM-Liste und Details*

![Dialog „Neue virtuelle Maschine“: Name, Betriebssystem, CPU, Arbeitsspeicher, Datenträger und Netzwerk](docs/screenshots/02-new-vm.png)

*Dialog „Neue virtuelle Maschine“: Name, Betriebssystem, CPU, Arbeitsspeicher, Datenträger und Netzwerk*

![Systemabbild-Bibliothek: Linux-Distributionen und Download-Aktionen](docs/screenshots/03-image-gallery.png)

*Systemabbild-Bibliothek: Linux-Distributionen und Download-Aktionen*

## Funktionen

- Assistent zum Erstellen von Generation-2-virtuellen Maschinen (TPM + Sicherer Start können für Windows 11 eingeschaltet werden).
- Offizielle ISOs auswerten und herunterladen (Linux-Prüfsummenverzeichnisse; Windows bevorzugt zh-CN), mit Fortschritt, Pause, Fortsetzen und Prüfung.
- Verbinden Sie sich über vmconnect / Erweiterte Sitzung, Gast-RDP oder SSH; Verbindungsinformationen können kopiert werden.
- Ein Assistent für die „Basisumgebung“ für RDP / OpenSSH, Hostname, Zeitzone und lokale Benutzerskripte (Passwörter werden nur in das lokale Skriptverzeichnis geschrieben, nicht in Protokolle).
- Befehlszeile: `WinVM.exe --list-ready` und `--connect-info` geben JSON für die Entdeckung auf demselben Rechner aus.

## Voraussetzungen

Windows mit aktiviertem Hyper-V. Das Projekt ist C# / .NET 8 (`net8.0`), `WinVM.csproj`.

## Installation

Der Quellcode liegt im Wurzelverzeichnis des Repositories. Dieses Repository enthält keine Installer.

```bash
dotnet build WinVM.csproj -c Release
dotnet run --project WinVM.csproj
```

## Technik

- C# / .NET 8
- Hyper-V

## Mitwirken

Issues und Pull Requests sind willkommen. Siehe [CONTRIBUTING.md](CONTRIBUTING.md). Falls [SECURITY.md](SECURITY.md) vorhanden ist, melden Sie Sicherheitsprobleme vertraulich gemäß dieser Datei, und halten Sie sich beim Mitwirken an [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md).

## Lizenz

Dieses Repository enthält keine LICENSE-Datei; die Lizenz ist daher nicht angegeben.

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

