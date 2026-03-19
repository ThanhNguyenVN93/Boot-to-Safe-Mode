# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - 2025-03-19

### Added
- ✅ Boot Mode detection (Normal vs Safe Mode)
- ✅ Safe Mode activation (minimal configuration)
- ✅ Normal Mode recovery
- ✅ Real-time clock display in title bar
- ✅ UAC elevation handling for system commands
- ✅ Error handling and user-friendly messages
- ✅ Windows Forms UI with status display
- ✅ Self-contained .NET 8 deployment (.exe)
- ✅ MIT License
- ✅ Comprehensive README documentation
- ✅ Code of Conduct
- ✅ Contributing guidelines

### Technical Details
- Built with .NET 8
- C# 12.0
- Windows Forms
- Win32 API integration
- 173 MB single executable

### Tested On
- Windows 10 (version 21H2+)
- Windows 11 (version 22H2+)
- 64-bit systems

### Known Limitations
- Windows 7/8 not officially supported
- Requires administrator privileges
- No command-line arguments in v1.0
- No scheduling functionality
- No dark mode support
- UI not responsive/responsive design

---

## [Unreleased] - Features in Planning

### For v1.1
- [ ] Command-line arguments (`/safemode`, `/normal`, `/quiet`)
- [ ] Remember last action
- [ ] System tray icon
- [ ] Keyboard shortcuts
- [ ] Event logging

### For v1.2
- [ ] Internationalization (i18n)
- [ ] Multiple language support
- [ ] Configuration file
- [ ] User preferences saving

### For v2.0
- [ ] WinUI 3 modernization
- [ ] Dark mode theme
- [ ] Scheduled restarts
- [ ] Network awareness
- [ ] Performance monitoring
- [ ] Extended documentation

---

## Version History Reference

### v1.0 (Current)
```
- Release Date: March 19, 2025
- Status: STABLE
- Downloads: .exe (173 MB)
- Tested: Windows 10/11 x64
- License: MIT
```

### Pre-release Development
- Planning phase: January 2025
- Development phase: February 2025
- Beta testing: Early March 2025
- RC1: March 15, 2025
- Final: March 19, 2025

---

## Bug Fixes & Security

### v1.0.1 (If released)
- [ ] Fix: [Issue #XX - Bug description]
- [ ] Security: [CVE information]
- [ ] Improvement: [Enhancement]

---

## Deprecation Notices

None at this time.

---

## How to Report Issues

If you encounter a bug, please create an issue with:
1. Reproducible steps
2. Expected vs actual behavior
3. System information (OS, .NET version)
4. Error messages or screenshots

See [CONTRIBUTING.md](CONTRIBUTING.md) for details.

---

## Release Schedule

- **v1.0**: March 19, 2025 ✅
- **v1.1**: [TBD]
- **v1.2**: [TBD]
- **v2.0**: [Future]

---

For upgrade instructions, see [README.md](README.md#upgrading).
