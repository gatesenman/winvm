# WinVM

[English](README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-TW.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · **Português** · [Русский](README.ru.md)

Um gestor de máquinas virtuais Hyper-V para Windows: criar, iniciar, ligar e transferir ISO oficiais.

O WinVM é um gestor Hyper-V para Windows. A versão **1.6.0** é indicada no README existente. Este repositório não inclui instaladores. Precisa do Windows com Hyper-V ativado. Não havia um ficheiro LICENSE quando este documento foi escrito, pelo que a licença não está especificada.

## Capturas de ecrã

![Gestor WinVM Hyper-V: lista e detalhes das máquinas virtuais](docs/screenshots/01-main.png)

*Gestor WinVM Hyper-V: lista e detalhes das máquinas virtuais*

![Caixa de diálogo de nova máquina virtual: nome, sistema operativo, CPU, memória, disco e rede](docs/screenshots/02-new-vm.png)

*Caixa de diálogo de nova máquina virtual: nome, sistema operativo, CPU, memória, disco e rede*

![Biblioteca de imagens do sistema: distribuições Linux e ações de transferência](docs/screenshots/03-image-gallery.png)

*Biblioteca de imagens do sistema: distribuições Linux e ações de transferência*

## Funcionalidades

- Assistente para criar máquinas virtuais de Geração 2 (TPM + Arranque seguro podem ser ativados para o Windows 11).
- Analisar e transferir ISO oficiais (diretórios de somas de verificação Linux; o Windows prefere zh-CN), com progresso, pausa, retoma e verificação.
- Ligue-se através de vmconnect / Sessão melhorada, RDP de convidado ou SSH; as informações de ligação podem ser copiadas.
- Um assistente de «ambiente de base» para RDP / OpenSSH, nome do anfitrião, fuso horário e scripts de utilizador locais (as palavras-passe são escritas apenas no diretório local de scripts, não nos registos).
- Linha de comandos: `WinVM.exe --list-ready` e `--connect-info` emitem JSON para a descoberta na mesma máquina.

## Requisitos

Windows com Hyper-V ativado. O projeto é C# / .NET 8 (`net8.0`), `WinVM.csproj`.

## Instalação

O código está na raiz do repositório. Este repositório não inclui instaladores.

```bash
dotnet build WinVM.csproj -c Release
dotnet run --project WinVM.csproj
```

## Stack tecnológica

- C# / .NET 8
- Hyper-V

## Contribuir

Issues e pull requests são bem-vindos. Consulte [CONTRIBUTING.md](CONTRIBUTING.md). Se existir [SECURITY.md](SECURITY.md), reporte problemas de segurança em privado conforme esse ficheiro, e siga [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md) ao participar.

## Licença

Este repositório não inclui um ficheiro LICENSE, pelo que a licença não está especificada.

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

