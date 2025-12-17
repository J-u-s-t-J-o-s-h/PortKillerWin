# PortKillerWin

A native Windows 10/11 system tray application to detect and kill processes listening on TCP ports. 
Inspired by the macOS tool [PortKiller](https://github.com/productdevbook/port-killer).

## Features
- **Native Performance**: Built with C# .NET 8 and WPF. No Electron, no webview overhead.
- **System Tray First**: Live in your tray, accessible when you need it.
- **Robust Detection**: Uses `netstat` and WMI to reliably gather port and process information.
- **Safe Killing**: Confirms before killing. Tries graceful kill, then forced kill (`taskkill /F`).
- **Zero Telemetry**: Runs completely locally. No internet connection required.

## Requirements
- Windows 10 or Windows 11
- .NET 8 Desktop Runtime (or SDK to build)

## Build Instructions
See [BUILD_INSTRUCTIONS.md](BUILD_INSTRUCTIONS.md) for details on how to compile from source.

## Troubleshooting
**"Access Denied" / Failed to Kill:**
Some processes (like System services or other users' processes) require Administrator privileges to terminate. Right-click PortKillerWin and select "Run as Administrator".
