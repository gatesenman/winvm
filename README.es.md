# WinVM

[English](README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-TW.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · **Español** · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Русский](README.ru.md)

Un administrador de máquinas virtuales Hyper-V para Windows: crear, iniciar, conectar y descargar ISO oficiales.

WinVM es un administrador Hyper-V para Windows. La versión **1.6.0** se indica en el README existente. Este repositorio no incluye instaladores. Necesita Windows con Hyper-V habilitado. No había un archivo LICENSE cuando se redactó este documento, así que la licencia no está especificada.

## Capturas de pantalla

![Administrador WinVM Hyper-V: lista y detalles de máquinas virtuales](docs/screenshots/01-main.png)

*Administrador WinVM Hyper-V: lista y detalles de máquinas virtuales*

![Diálogo de nueva máquina virtual: nombre, sistema operativo, CPU, memoria, disco y red](docs/screenshots/02-new-vm.png)

*Diálogo de nueva máquina virtual: nombre, sistema operativo, CPU, memoria, disco y red*

![Biblioteca de imágenes del sistema: distribuciones de Linux y acciones de descarga](docs/screenshots/03-image-gallery.png)

*Biblioteca de imágenes del sistema: distribuciones de Linux y acciones de descarga*

## Funciones

- Asistente para crear máquinas virtuales de Generación 2 (TPM + Arranque seguro se pueden activar para Windows 11).
- Analizar y descargar ISO oficiales (directorios de sumas de comprobación de Linux; Windows prefiere zh-CN), con progreso, pausa, reanudación y verificación.
- Conéctese mediante vmconnect / Sesión mejorada, RDP de invitado o SSH; la información de conexión se puede copiar.
- Un asistente de «entorno base» para RDP / OpenSSH, nombre de host, zona horaria y scripts de usuario locales (las contraseñas se escriben solo en el directorio local de scripts, no en los registros).
- Línea de comandos: `WinVM.exe --list-ready` y `--connect-info` emiten JSON para el descubrimiento en la misma máquina.

## Requisitos

Windows con Hyper-V habilitado. El proyecto es C# / .NET 8 (`net8.0`), `WinVM.csproj`.

## Instalación

El código está en la raíz del repositorio. Este repositorio no incluye instaladores.

```bash
dotnet build WinVM.csproj -c Release
dotnet run --project WinVM.csproj
```

## Stack tecnológico

- C# / .NET 8
- Hyper-V

## Contribuir

Se aceptan incidencias y solicitudes de incorporación. Consulte [CONTRIBUTING.md](CONTRIBUTING.md). Si existe [SECURITY.md](SECURITY.md), informe los problemas de seguridad en privado según ese documento, y siga [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md) al participar.

## Licencia

Este repositorio no incluye un archivo LICENSE, por lo que la licencia no está especificada.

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

