# WinVM

[English](README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-TW.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Español](README.es.md) · **Français** · [Deutsch](README.de.md) · [Português](README.pt.md) · [Русский](README.ru.md)

Un gestionnaire de machines virtuelles Hyper-V pour Windows : créer, démarrer, se connecter et télécharger des ISO officielles.

WinVM est un gestionnaire Hyper-V pour Windows. La version **1.6.0** est indiquée dans le README existant. Ce dépôt ne contient pas d'installeurs. Vous avez besoin de Windows avec Hyper-V activé. Aucun fichier LICENSE n'était présent à la rédaction de ce document, donc la licence n'est pas spécifiée.

## Captures d'écran

![Gestionnaire WinVM Hyper-V : liste et détails des machines virtuelles](docs/screenshots/01-main.png)

*Gestionnaire WinVM Hyper-V : liste et détails des machines virtuelles*

![Boîte de dialogue Nouvelle machine virtuelle : nom, système d’exploitation, processeur, mémoire, disque et réseau](docs/screenshots/02-new-vm.png)

*Boîte de dialogue Nouvelle machine virtuelle : nom, système d’exploitation, processeur, mémoire, disque et réseau*

![Bibliothèque d’images système : distributions Linux et actions de téléchargement](docs/screenshots/03-image-gallery.png)

*Bibliothèque d’images système : distributions Linux et actions de téléchargement*

## Fonctionnalités

- Assistant pour créer des machines virtuelles de génération 2 (TPM + Démarrage sécurisé peuvent être activés pour Windows 11).
- Analyser et télécharger des ISO officielles (répertoires de sommes de contrôle Linux ; Windows préfère zh-CN), avec progression, pause, reprise et vérification.
- Connectez-vous via vmconnect / Session améliorée, RDP invité ou SSH ; les informations de connexion peuvent être copiées.
- Un assistant « environnement de base » pour RDP / OpenSSH, le nom d'hôte, le fuseau horaire et les scripts utilisateur locaux (les mots de passe ne sont écrits que dans le répertoire local des scripts, pas dans les journaux).
- Ligne de commande : `WinVM.exe --list-ready` et `--connect-info` produisent du JSON pour la découverte sur la même machine.

## Prérequis

Windows avec Hyper-V activé. Le projet est C# / .NET 8 (`net8.0`), `WinVM.csproj`.

## Installation

Les sources sont à la racine du dépôt. Ce dépôt ne contient pas d'installeurs.

```bash
dotnet build WinVM.csproj -c Release
dotnet run --project WinVM.csproj
```

## Pile technique

- C# / .NET 8
- Hyper-V

## Contribution

Les issues et les pull requests sont les bienvenues. Voir [CONTRIBUTING.md](CONTRIBUTING.md). Si [SECURITY.md](SECURITY.md) existe, signalez les problèmes de sécurité en privé selon ce document, et respectez [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md) lorsque vous participez.

## Licence

Ce dépôt n'inclut pas de fichier LICENSE ; la licence n'est donc pas spécifiée.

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

