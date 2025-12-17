# Build Instructions

## Prerequisites
- **.NET 8 SDK**: Download from [dotnet.microsoft.com](https://dotnet.microsoft.com/download/dotnet/8.0).

## Building via Command Line

1. Open a terminal (PowerShell or Command Prompt).
2. Navigate to the solution directory:
   ```powershell
   cd c:\Users\jboyn\OneDrive\Desktop\Tools\port-killer
   ```
3. Run the build command:
   ```powershell
   dotnet build --configuration Release
   ```
4. The executable will be located in:
   `src/PortKillerWin/bin/Release/net8.0-windows/PortKillerWin.exe`

## building a Self-Contained Single File
To create a single .exe that does not require the user to install .NET runtime separately:

```powershell
cd src/PortKillerWin
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true
```

The output will be in `src/PortKillerWin/bin/Release/net8.0-windows/win-x64/publish/`.

## Running
Simply double-click `PortKillerWin.exe`.
If nothing appears, check your Notification Area (System Tray) near the clock!
