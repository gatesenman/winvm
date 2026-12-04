# WinVM

**English** · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-TW.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Русский](README.ru.md)

A Hyper-V virtual machine manager for Windows: create, start, connect, and download official ISOs.

WinVM is a Hyper-V manager for Windows. Version **1.6.0** is stated in the existing README. This repository does not include installers. You need Windows with Hyper-V enabled. This project is licensed under the MIT license. See the [LICENSE](LICENSE) file for details.

## Screenshots

![WinVM Hyper-V manager: virtual machine list and details](docs/screenshots/01-main.png)

*WinVM Hyper-V manager: virtual machine list and details*

![New virtual machine dialog: name, operating system, CPU, memory, disk, and network](docs/screenshots/02-new-vm.png)

*New virtual machine dialog: name, operating system, CPU, memory, disk, and network*

![System image library: Linux distributions and download actions](docs/screenshots/03-image-gallery.png)

*System image library: Linux distributions and download actions*

## Features

- Wizard for creating Generation 2 virtual machines (TPM + Secure Boot can be enabled for Windows 11).
- Parse and download official ISOs (Linux checksum directories; Windows prefers zh-CN), with progress, pause, resume, and verification.
- Connect via vmconnect / Enhanced Session, guest RDP, or SSH; connection info can be copied.
- A “base environment” wizard for RDP / OpenSSH, hostname, time zone, and local user scripts (passwords are written only to the local script directory, not to logs).
- Command line: `WinVM.exe --list-ready` and `--connect-info` output JSON for same-machine discovery.

## Requirements

Windows with Hyper-V enabled. The project is C# / .NET 8 (`net8.0`), `WinVM.csproj`.

## Installation

Source is at the repository root. This repository does not include installers.

```bash
dotnet build WinVM.csproj -c Release
dotnet run --project WinVM.csproj
```

## Tech stack

- C# / .NET 8
- Hyper-V

## Contributing

Issues and pull requests are welcome. See [CONTRIBUTING.md](CONTRIBUTING.md). Please report security issues privately as described in [SECURITY.md](SECURITY.md), and follow [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md) when participating.

## Security

Please report vulnerabilities privately via [GitHub Security Advisories](https://github.com/gatesenman/winvm/security/advisories/new). Do not open public issues for security reports. See [SECURITY.md](SECURITY.md).

## License

This project is licensed under the MIT license. See the [LICENSE](LICENSE) file for details.
