# WinVM

[English](README.md) · **简体中文** · [繁體中文](README.zh-TW.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Русский](README.ru.md)

Windows 上的 Hyper-V 虚拟机管理器：创建、启动、连接，并从官方源下载 ISO 安装系统。

WinVM 是 Windows 上的 Hyper-V 虚拟机管理器。现有说明中的版本为 **1.6.0**。本仓库不包含安装包。需要已启用 Hyper-V 的 Windows。本项目使用 MIT 许可证。详见 [LICENSE](LICENSE) 文件。

## 界面截图

![WinVM Hyper-V 管理器：虚拟机列表与详情](docs/screenshots/01-main.png)

*WinVM Hyper-V 管理器：虚拟机列表与详情*

![新建虚拟机对话框：名称、操作系统、处理器、内存、磁盘与网络](docs/screenshots/02-new-vm.png)

*新建虚拟机对话框：名称、操作系统、处理器、内存、磁盘与网络*

![系统镜像库：Linux 发行版与下载操作](docs/screenshots/03-image-gallery.png)

*系统镜像库：Linux 发行版与下载操作*

## 功能特性

- 向导式创建 Generation 2 虚拟机（Windows 11 可启用 TPM + Secure Boot）。
- 解析并下载官方 ISO（Linux 校验和目录；Windows 优先 zh-CN），支持进度、暂停、断点续传与校验。
- 连接方式：vmconnect / Enhanced Session、来宾 RDP、SSH；可复制连接信息。
- 「基础环境」向导：RDP / OpenSSH、主机名、时区、本地用户脚本（密码只写入本机脚本目录，不写日志）。
- 命令行：`WinVM.exe --list-ready`、`--connect-info` 输出 JSON，便于同机发现。

## 运行环境

需要已启用 Hyper-V 的 Windows。项目为 C# / .NET 8（`net8.0`），`WinVM.csproj`。

## 安装

源码在仓库根目录。本仓库不包含安装包。需要 Windows，并已启用 Hyper-V。

```bash
dotnet build WinVM.csproj -c Release
dotnet run --project WinVM.csproj
```

## 技术栈

- C# / .NET 8
- Hyper-V

## 贡献

欢迎通过 Issue 和 Pull Request 参与，详见 [CONTRIBUTING.md](CONTRIBUTING.md)。安全问题请按 [SECURITY.md](SECURITY.md) 私下报告。参与时请遵守 [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md)。

## 安全

请通过 [GitHub Security Advisories](https://github.com/gatesenman/winvm/security/advisories/new) 私下报告安全漏洞，不要在公开 Issue 中报告。详见 [SECURITY.md](SECURITY.md)。

## 许可证

本项目使用 MIT 许可证。详见 [LICENSE](LICENSE) 文件。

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

