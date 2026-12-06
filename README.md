# Boot to Safe Mode Tool

> A Windows Forms application built with .NET Framework 4.8 to manage boot modes (Safe Mode / Normal Mode).

## 🎯 Overview

**Boot to Safe Mode Tool** is a lightweight desktop application that allows users to easily switch between Normal Mode and Safe Mode (minimal) on Windows systems. The application provides an intuitive GUI for managing boot configurations without manually editing system files.

### Key Highlights
- ✅ **Small executable** (framework-dependent, relies on the .NET Framework 4.8 runtime already on Windows)
- ✅ **No runtime to download** (.NET Framework 4.8 ships with/updates via Windows)
- ✅ **Windows 10+** tested and compatible
- ✅ **MIT Licensed** - Open source
- ✅ **Written in C# (latest language version)**

---

## ✨ Features

### 🔧 Boot Mode Detection
- Automatically detects current boot mode (Normal or Safe Mode)
- Real-time status display in the UI
- Updates on application startup

### 🚀 Safe Mode Activation
- One-click activation of Safe Mode (minimal configuration)
- Automatic system restart after configuration
- Proper UAC elevation handling

### 🔄 Normal Mode Recovery
- Easy switch back to Normal Mode
- Disables Safe Mode configuration
- Automatic system restart

### ⏱️ Real-time Clock Display
- Live date/time display in application title bar
- Updates every second
- Format: `DD/MM/YYYY HH:MM:SS`

---

## 🛠️ System Requirements

| Component | Requirement |
|-----------|-------------|
| **OS** | Windows 10 or later (Windows 11 recommended) |
| **Architecture** | x64 (64-bit) |
| **.NET Runtime** | .NET Framework 4.8 (pre-installed on most modern Windows systems) |
| **Administrator Rights** | Required (prompted via UAC) |
| **Disk Space** | A few hundred KB for the application itself |

---

## 📦 Installation & Quick Start

### Option 1: Direct Execution (Recommended)
```
1. Download frmboottosafemode.exe
2. Double-click the .exe file
3. Accept UAC prompt (Administrator required)
4. Application window appears
```

### Option 2: Command Line
```powershell
.\frmboottosafemode.exe
```

### Option 3: Batch Script
```batch
REM Windows Command Prompt
frmboottosafemode.exe
```

**No installation needed. No registry modifications.**

---

## 📖 Usage Guide

### Scenario 1: Normal Mode → Safe Mode

```
1. Application displays:
   ┌─────────────────────────────────────┐
   │ Máy tính đang ở chế độ bình thường. │
   │ [Boot to Safe Mode]                 │
   └─────────────────────────────────────┘

2. Click "Boot to Safe Mode" button
3. UAC prompt appears - select "Yes"
4. System restarts into Safe Mode (minimal)
```

### Scenario 2: Safe Mode → Normal Mode

```
1. Application displays:
   ┌─────────────────────────────────────┐
   │ Máy tính đang ở chế độ Safe Mode.   │
   │ [Boot to Normal Mode]               │
   └─────────────────────────────────────┘

2. Click "Boot to Normal Mode" button
3. UAC prompt appears - select "Yes"
4. System restarts into Normal Mode
```

### Title Bar Display
```
┌──────────────────────────────────────────────┐
│ Boot to Safe Mode - 19/03/2025 14:35:42     │
│                    └─ Updates every second ─┘
└──────────────────────────────────────────────┘
```

---

## ⚙️ Technical Architecture

### Application Flow
```
Program.cs (Entry Point)
    ↓
Form1.cs (Main Window)
    ├── Form1_Load()
    │   ├── Check BootMode (SystemInformation)
    │   ├── Update UI Labels
    │   └── Initialize Timer (1000ms)
    │
    ├── Timer_Tick() [Every 1 second]
    │   └── UpdateTimeDisplay()
    │
    ├── btnboot_Click() [Button Click Handler]
    │   ├── Read BootMode
    │   ├── Call RunElevated("bcdedit", ...)
    │   └── If success → Restart system
    │
    └── RunElevated(filename, args)
        ├── Create ProcessStartInfo with "runas" verb
        ├── Handle UAC elevation
        └── Return bool (success/failure)
```

### Core Technologies
| Technology | Version | Usage |
|-----------|---------|-------|
| **.NET Framework** | 4.8 | Runtime |
| **C#** | Latest (LangVersion=latest) | Programming Language |
| **Windows Forms** | .NET Framework 4.8 | UI Framework |
| **Windows API** | Win32 | Boot Mode Detection |
| **ILRepack.Lib.MSBuild.Task** | 2.0.45 | Merges all output DLLs into a single .exe on Release builds |

### Key Methods

#### `RunElevated(string fileName, string arguments)`
```csharp
- Purpose: Execute commands with administrator privileges
- Parameters: 
  * fileName: "bcdedit" or "shutdown"
  * arguments: Command-line arguments
- Returns: bool (success=true, failure=false)
- Exception Handling: Win32Exception (UAC denied)
```

#### `UpdateTimeDisplay()`
```csharp
- Purpose: Update title bar with current date/time
- Triggered: Every 1 second by Timer
- Format: "Boot to Safe Mode - DD/MM/YYYY HH:MM:SS"
```

### System Commands Used
```batch
# Enable Safe Mode
bcdedit /set {current} safeboot minimal

# Disable Safe Mode
bcdedit /deletevalue {current} safeboot

# Restart immediately (0 seconds delay)
shutdown /r /t 0
```

---

## 🔒 Security & Permissions

### UAC (User Account Control)
- ✅ Application runs as standard user initially
- ✅ Elevated privileges requested only for `bcdedit` and `shutdown`
- ✅ User must explicitly approve via UAC dialog
- ✅ No automatic privilege escalation

### Data Privacy
- ✅ No network connections
- ✅ No external API calls
- ✅ No data collection or telemetry
- ✅ No disk caching
- ✅ No registry modifications (except boot config)

### Code Security
- ✅ Input validation on command execution
- ✅ No command injection vulnerabilities
- ✅ Safe string interpolation (no dynamic SQL)
- ✅ Proper resource disposal (using statements)

---

## ⚠️ Important Warnings

### Before Using Safe Mode

1. **Save Your Work**
   - All unsaved documents will be lost
   - Close all applications before clicking the button

2. **No Interruption Possible**
   - Once you click "Boot to Safe Mode", the system will restart immediately
   - There is **NO "Cancel" button**
   - System will restart after 0 seconds (`shutdown /r /t 0`)

3. **Limited Driver/Application Support**
   - Safe Mode loads only essential drivers
   - Most third-party applications won't run
   - Antivirus software is typically disabled
   - Network may be unavailable

4. **Data Safety**
   - Some system services are stopped
   - Some background tasks don't run
   - File operations may be affected

---

## 🔧 Troubleshooting

### Error: "Không thể chạy lệnh với quyền admin" (Cannot run command with admin rights)

**Cause**: User clicked "No" on UAC prompt

**Solution**:
```
1. Run application again
2. Click the boot button
3. When UAC dialog appears, click "Yes"
```

---

### Error: "Không thể thay đổi chế độ boot" (Cannot change boot mode)

**Cause**: 
- Insufficient permissions
- System file corruption
- `bcdedit` failure

**Solution**:
```powershell
# Option 1: Run Command Prompt as Administrator
# Then execute:
bcdedit /set {current} safeboot minimal

# Option 2: Check if bcdedit is available
bcdedit /?

# Option 3: Try manual system restart and retry
```

---

### Error: Application won't start

**Cause**: 
- .NET Framework 4.8 not installed on the machine
- Corrupted download

**Solution**:
```
1. Install/update .NET Framework 4.8:
   https://dotnet.microsoft.com/download/dotnet-framework/net48
2. Re-download the official .exe
3. Check Windows Event Viewer for errors:
   Settings → System → Event Viewer → Windows Logs → System
```

---

## 📊 Technical Specifications

### Build Configuration
```xml
<PropertyGroup>
  <OutputType>WinExe</OutputType>                    <!-- Windows Application -->
  <TargetFramework>net48</TargetFramework>            <!-- .NET Framework 4.8 -->
  <LangVersion>latest</LangVersion>                  <!-- Modern C# syntax on Framework -->
  <UseWindowsForms>true</UseWindowsForms>            <!-- Windows Forms UI -->
  <GenerateResourceUsePreserializedResources>true</GenerateResourceUsePreserializedResources>
  <DebugType>none</DebugType>                        <!-- No debug symbols -->
  <Nullable>enable</Nullable>                        <!-- Nullable reference types -->
</PropertyGroup>
```

### Project Structure
```
frmboottosafemode/
├── Form1.cs                           (Main logic)
├── Form1.Designer.cs                  (UI design)
├── Form1.resx                         (Resources)
├── Program.cs                         (Entry point)
├── app.manifest                       (UAC configuration)
├── frmboottosafemode.csproj           (Project file)
├── frmboottosafemode.sln              (Solution file)
├── README.md                          (This file)
├── LICENSE                            (MIT License)
└── bin/Release/net48/
    ├── BOOT TO SAFE MODE.exe          (Single merged executable — all deps ILRepacked in)
    └── BOOT TO SAFE MODE.exe.config   (Runtime version config, not a code dependency)
```

> Debug builds keep separate DLLs for easier debugging; ILRepack merging only runs for `-c Release` builds.

### Application Manifest
```xml
<!-- UAC Configuration -->
<requestedExecutionLevel level="asInvoker" uiAccess="false" />

<!-- OS Compatibility -->
<supportedOS Id="{8e0f7a12-bfb3-4fe8-b9a5-48fd50a15a9a}" />
<!-- Windows 10+ -->

<!-- Display Settings -->
<dpiAware>true/PM</dpiAware>
<dpiAwareness>PerMonitorV2</dpiAwareness>
<longPathAware>true</longPathAware>
```

---

## 📦 Building from Source

### Prerequisites
```
- Visual Studio 2022+ (with .NET desktop development workload) or Visual Studio Code
- .NET Framework 4.8 Developer Pack (https://dotnet.microsoft.com/download/dotnet-framework/net48)
- .NET SDK (for the `dotnet` CLI build tooling)
- Windows 10+ development machine
```

### Build Steps

#### Using Command Line
```powershell
# Clone or download the project
cd frmboottosafemode

# Restore dependencies
dotnet restore

# Build Release
dotnet build -c Release

# Output location:
# bin\Release\net48\BOOT TO SAFE MODE.exe
```

#### Using Visual Studio
```
1. Open frmboottosafemode.sln
2. Build → Build Solution (Ctrl+Shift+B)
3. Output: bin\Release\net48\BOOT TO SAFE MODE.exe
```

---

## 🧪 Testing

### Manual Test Cases

| Test | Steps | Expected Result |
|------|-------|-----------------|
| **Detect Normal Mode** | 1. Start app in normal mode | UI shows "chế độ bình thường" |
| **Detect Safe Mode** | 1. Boot into safe mode<br>2. Run app | UI shows "chế độ Safe Mode" |
| **Timer Update** | 1. Observe title bar<br>2. Wait 5 seconds | Time increments every second |
| **UAC Acceptance** | 1. Click boot button<br>2. Accept UAC | System restarts into requested mode |
| **UAC Rejection** | 1. Click boot button<br>2. Deny UAC | Error message appears, no restart |

---

## 📝 Release History

### Version 1.0 (March 19, 2025)
- ✅ Initial release
- ✅ Boot to Safe Mode functionality
- ✅ Boot to Normal Mode functionality
- ✅ Real-time clock display
- ✅ UAC elevation handling
- ✅ Error handling and user feedback

### Version 1.1
- 🔄 Downgraded target framework from .NET 8 to .NET Framework 4.8 for wider Windows compatibility (no runtime download required)

---

## ❓ FAQ

**Q: Can I use this on Windows 7 or 8?**
A: Not officially supported. Tested on Windows 10+. Some components may be incompatible with older versions.

**Q: Does the application collect any data?**
A: No. Zero telemetry, zero analytics, zero data collection. Source code is open for inspection.

**Q: What happens if I unplug the computer during boot?**
A: Data may be lost. This is a limitation of the restart process itself, not the application.

**Q: Can I schedule automatic reboots to Safe Mode?**
A: Not in this version. This is on the feature roadmap for v2.0.

**Q: Will this work on domain-joined computers?**
A: Likely not without proper group policy configuration. Domain policies may restrict `bcdedit` usage.

**Q: How large is the executable?**
A: A few hundred KB — it's framework-dependent and relies on the .NET Framework 4.8 already present on the OS, rather than bundling a runtime.

**Q: Can I compress the .exe file?**
A: Yes, but decompression will be required before execution. Runtime compression tools like UPX may work.

**Q: Is the source code available?**
A: Yes, the source code is included in this repository and fully documented.

---

## 🤝 Contributing

Contributions are welcome! Areas for improvement:
- [ ] Command-line argument support
- [ ] Scheduler integration
- [ ] Settings persistence
- [ ] Internationalization (i18n)
- [ ] Dark mode support
- [ ] Logging/Event tracking

---

## 📄 License

This project is licensed under the **MIT License** - see below:

```
MIT License

Copyright (c) 2025 Boot to Safe Mode Tool

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

---

## 📞 Support & Contact

For issues, questions, or suggestions:

1. **Check Troubleshooting Section** above
2. **Review Technical Specifications** for system requirements
3. **Inspect Source Code** - everything is open and documented
4. **Windows Event Viewer** - System logs often contain helpful error messages

---

## 🙏 Acknowledgments

- Built with [.NET Framework 4.8](https://dotnet.microsoft.com/download/dotnet-framework/net48)
- Windows Forms for UI framework
- Microsoft for Windows API documentation

---

**Project**: Boot to Safe Mode Tool  
**Latest Update**: July 2, 2026  
**Version**: 1.1  
**License**: MIT  
**Language**: C# (latest)  
**Target Platform**: Windows 10+  
**Architecture**: x64
