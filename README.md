# NOVA PC

**Dark Gold Edition** · Windows 10/11 · x64

NOVA PC is a modular Windows utility suite focused on transparent, read-only diagnostics: CPU and memory usage, storage capacity, running processes, network connectivity and Windows information.

## Projects
- `NOVA`: WPF desktop interface.
- `Nova.Core`: shared models.
- `Nova.System`: Windows diagnostics.
- `installer`: Inno Setup definition.

## Requirements
- Windows 10/11 x64
- .NET 8 SDK to build
- Inno Setup 6 to produce the installer

## Build
```powershell
dotnet restore .\NOVA-PC.sln
dotnet publish .\src\NOVA\NOVA.csproj -c Release -r win-x64 --self-contained true
```

The publish output is the application payload. To generate the installer, open `installer\NOVA-PC.iss` with Inno Setup 6 after publishing. The script expects the published files in `publish\`.

## Installation
The installer targets `{autopf}\NOVA PC` (64-bit Program Files), creates a Start Menu shortcut and an optional desktop shortcut, registers the Windows uninstaller, and supports a custom install directory.

## Safety
The initial diagnostics are read-only. NOVA PC does not claim magical performance boosts and does not terminate processes, clean the registry, change drivers, or install hidden background services.

## Status
Early development. Source files are committed, but the application has not yet been compiled or tested on Windows. No installer binary is published yet.
