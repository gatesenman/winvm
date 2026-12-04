# WinVM

[English](README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-TW.md) · **日本語** · [한국어](README.ko.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Русский](README.ru.md)

Windows 向け Hyper-V 仮想マシン管理：作成、起動、接続、公式 ISO のダウンロード。

WinVM は Windows 向けの Hyper-V 管理ツールです。既存の README では版 **1.6.0** と述べられています。本リポジトリにインストーラーは含まれません。Hyper-V が有効な Windows が必要です。本稿執筆時点で LICENSE ファイルはなかったため、ライセンスは未指定です。

## スクリーンショット

![WinVM Hyper-V マネージャー：仮想マシン一覧と詳細](docs/screenshots/01-main.png)

*WinVM Hyper-V マネージャー：仮想マシン一覧と詳細*

![新しい仮想マシンのダイアログ：名前、オペレーティングシステム、CPU、メモリ、ディスク、ネットワーク](docs/screenshots/02-new-vm.png)

*新しい仮想マシンのダイアログ：名前、オペレーティングシステム、CPU、メモリ、ディスク、ネットワーク*

![システムイメージライブラリ：Linux ディストリビューションとダウンロード操作](docs/screenshots/03-image-gallery.png)

*システムイメージライブラリ：Linux ディストリビューションとダウンロード操作*

## 機能

- 第 2 世代仮想マシンを作るウィザード（Windows 11 向けに TPM + セキュアブートを有効にできます）。
- 公式 ISO の解析とダウンロード（Linux のチェックサムディレクトリ。Windows は zh-CN を優先）。進捗、一時停止、再開、検証付き。
- vmconnect / 拡張セッション、ゲスト RDP、または SSH で接続します。接続情報はコピーできます。
- RDP / OpenSSH、ホスト名、タイムゾーン、ローカルユーザースクリプト向けの「ベース環境」ウィザード（パスワードはログではなく、ローカルのスクリプトディレクトリにのみ書き込まれます）。
- コマンドライン：`WinVM.exe --list-ready` と `--connect-info` は、同一マシンの発見向けに JSON を出力します。

## 動作環境

Hyper-V が有効な Windows。プロジェクトは C# / .NET 8（`net8.0`）、`WinVM.csproj`。

## インストール

ソースはリポジトリのルートにあります。本リポジトリにインストーラーは含まれません。

```bash
dotnet build WinVM.csproj -c Release
dotnet run --project WinVM.csproj
```

## 技術スタック

- C# / .NET 8
- Hyper-V

## 貢献

Issue とプルリクエストを歓迎します。詳細は [CONTRIBUTING.md](CONTRIBUTING.md) を参照してください。 [SECURITY.md](SECURITY.md) がある場合は、その手順に従ってセキュリティ問題を非公開で報告し、参加時は [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md) を守ってください。

## ライセンス

このリポジトリには LICENSE ファイルがなく、ライセンスは未指定です。
