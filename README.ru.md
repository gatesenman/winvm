# WinVM

[English](README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-TW.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · **Русский**

Диспетчер виртуальных машин Hyper-V для Windows: создание, запуск, подключение и загрузка официальных ISO.

WinVM — диспетчер Hyper-V для Windows. Версия **1.6.0** указана в существующем README. В этом репозитории установщиков нет. Нужен Windows с включённым Hyper-V. На момент написания этого документа файла LICENSE не было, поэтому лицензия не указана.

## Снимки экрана

![Диспетчер WinVM Hyper-V: список и сведения о виртуальных машинах](docs/screenshots/01-main.png)

*Диспетчер WinVM Hyper-V: список и сведения о виртуальных машинах*

![Диалог создания виртуальной машины: имя, операционная система, процессор, память, диск и сеть](docs/screenshots/02-new-vm.png)

*Диалог создания виртуальной машины: имя, операционная система, процессор, память, диск и сеть*

![Библиотека системных образов: дистрибутивы Linux и действия загрузки](docs/screenshots/03-image-gallery.png)

*Библиотека системных образов: дистрибутивы Linux и действия загрузки*

## Возможности

- Мастер создания виртуальных машин поколения 2 (для Windows 11 можно включить TPM + безопасную загрузку).
- Разбор и загрузка официальных ISO (каталоги контрольных сумм Linux; Windows предпочитает zh-CN), с прогрессом, паузой, возобновлением и проверкой.
- Подключайтесь через vmconnect / расширенную сессию, гостевой RDP или SSH; сведения о подключении можно копировать.
- Мастер «базовой среды» для RDP / OpenSSH, имени узла, часового пояса и локальных пользовательских сценариев (пароли записываются только в локальный каталог сценариев, не в журналы).
- Командная строка: `WinVM.exe --list-ready` и `--connect-info` выводят JSON для обнаружения на той же машине.

## Требования

Windows с включённым Hyper-V. Проект — C# / .NET 8 (`net8.0`), `WinVM.csproj`.

## Установка

Исходный код в корне репозитория. В этом репозитории установщиков нет.

```bash
dotnet build WinVM.csproj -c Release
dotnet run --project WinVM.csproj
```

## Технологии

- C# / .NET 8
- Hyper-V

## Участие

Приветствуются обращения и запросы на слияние. См. [CONTRIBUTING.md](CONTRIBUTING.md). Если есть [SECURITY.md](SECURITY.md), сообщайте о проблемах безопасности конфиденциально по описанной там процедуре и соблюдайте [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md).

## Лицензия

В этом репозитории нет файла LICENSE, поэтому лицензия не указана.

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

