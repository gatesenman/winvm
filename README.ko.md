# WinVM

[English](README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-TW.md) · [日本語](README.ja.md) · **한국어** · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Русский](README.ru.md)

Windows용 Hyper-V 가상 컴퓨터 관리자: 만들기, 시작, 연결, 공식 ISO 다운로드.

WinVM은 Windows용 Hyper-V 관리자입니다. 기존 README는 버전 **1.6.0**이라고 명시합니다. 이 저장소에는 설치 프로그램이 포함되지 않습니다. Hyper-V가 켜진 Windows가 필요합니다. 이 문서를 작성할 때 LICENSE 파일이 없었으므로 라이선스는 지정되지 않았습니다.

## 스크린샷

![WinVM Hyper-V 관리자: 가상 머신 목록과 상세](docs/screenshots/01-main.png)

*WinVM Hyper-V 관리자: 가상 머신 목록과 상세*

![새 가상 머신 대화 상자: 이름, 운영 체제, CPU, 메모리, 디스크 및 네트워크](docs/screenshots/02-new-vm.png)

*새 가상 머신 대화 상자: 이름, 운영 체제, CPU, 메모리, 디스크 및 네트워크*

![시스템 이미지 라이브러리: Linux 배포판과 다운로드 작업](docs/screenshots/03-image-gallery.png)

*시스템 이미지 라이브러리: Linux 배포판과 다운로드 작업*

## 기능

- 2세대 가상 컴퓨터를 만드는 마법사(Windows 11을 위해 TPM + 보안 부팅을 켤 수 있음).
- 공식 ISO의 구문 분석과 다운로드(Linux 검사합 디렉터리. Windows는 zh-CN을 우선). 진행률, 일시 중지, 재개, 검증이 있습니다.
- vmconnect / 향상된 세션, 게스트 RDP, 또는 SSH로 연결합니다. 연결 정보는 복사할 수 있습니다.
- RDP / OpenSSH, 호스트 이름, 시간대, 로컬 사용자 스크립트를 위한 '기본 환경' 마법사(암호는 로그가 아니라 로컬 스크립트 디렉터리에만 기록됩니다).
- 명령줄: `WinVM.exe --list-ready`와 `--connect-info`는 동일 머신 검색을 위해 JSON을 출력합니다.

## 요구 사항

Hyper-V가 켜진 Windows. 프로젝트는 C# / .NET 8(`net8.0`), `WinVM.csproj`.

## 설치

소스는 저장소 루트에 있습니다. 이 저장소에는 설치 프로그램이 포함되지 않습니다.

```bash
dotnet build WinVM.csproj -c Release
dotnet run --project WinVM.csproj
```

## 기술 스택

- C# / .NET 8
- Hyper-V

## 기여

이슈와 풀 리퀘스트를 환영합니다. 자세한 내용은 [CONTRIBUTING.md](CONTRIBUTING.md)를 참고하세요. [SECURITY.md](SECURITY.md)가 있으면 그 안내에 따라 보안 문제를 비공개로 보고하고, 참여 시 [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md)를 지켜 주세요.

## 라이선스

이 저장소에는 LICENSE 파일이 없어 라이선스가 지정되지 않았습니다.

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

