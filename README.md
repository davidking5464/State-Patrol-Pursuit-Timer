<p align="center">
  <img src="https://raw.githubusercontent.com/davidking5464/State-Patrol-Pursuit-Timer/main/PursuitTimer.png" width="150" alt="State Patrol Pursuit Timer Logo">
</p>

<h1 align="center">State Patrol Pursuit Timer</h1>

<p align="center">
  <strong>Precision. Professionalism. Accountability.</strong>
</p>

<p align="center">
  Developed by <strong>DavidKingTN | State Patrol Command</strong>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Version-2.0.0-713CA8">
  <img src="https://img.shields.io/badge/Platform-Windows_10%2F11-0078D6">
  <img src="https://img.shields.io/badge/Language-C%23-68217A">
  <img src="https://img.shields.io/badge/Application-Portable-2EA44F">
  <img src="https://img.shields.io/badge/Status-Pre--Release-orange">
</p>

<p align="center">
  <strong>DOWNLOAD THE APPLICATION</strong>
</p>

<p align="center">
  <a href="https://github.com/davidking5464/State-Patrol-Pursuit-Timer/releases/download/v2.0.0/StatePatrolPursuitTimer.exe">
    <img src="https://img.shields.io/badge/DOWNLOAD_WINDOWS_EXE-FF4D4D?style=for-the-badge&logo=windows&logoColor=white" alt="Download Windows EXE" height="45">
  </a>
  &nbsp;
  <a href="https://github.com/davidking5464/State-Patrol-Pursuit-Timer/releases/tag/v2.0.0">
    <img src="https://img.shields.io/badge/VIEW_RELEASE_NOTES-713CA8?style=for-the-badge&logo=github&logoColor=white" alt="View Release Notes" height="45">
  </a>
</p>

<p align="center">
  <strong>Windows 10/11 • Portable Application • No Installation Required</strong>
</p>

>**Pre-release:** This application is available for optional testing. Please review the [Security & Transparency](#security--transparency) section, including the antivirus notice, before downloading.

---

## Overview

The State Patrol Pursuit Timer is a lightweight, standalone Windows application designed specifically for FiveM law enforcement roleplay.

The application provides a customizable, always-on-top overlay that assists officers with tracking the mandatory two-minute pursuit requirement before conducting a PIT maneuver without interrupting gameplay or switching applications.

## Application Preview

<table align="center">
  <tr>
    <td align="center">
      <img src="https://raw.githubusercontent.com/davidking5464/State-Patrol-Pursuit-Timer/main/preview-ready.png" width="250" alt="Timer ready">
    </td>
    <td align="center">
      <img src="https://raw.githubusercontent.com/davidking5464/State-Patrol-Pursuit-Timer/main/preview-active.png" width="250" alt="Active pursuit countdown">
    </td>
    <td align="center">
      <img src="https://raw.githubusercontent.com/davidking5464/State-Patrol-Pursuit-Timer/main/preview-complete.png" width="250" alt="Completed pursuit countdown">
    </td>
  </tr>
  <tr>
    <td align="center"><strong>Ready</strong></td>
    <td align="center"><strong>Active Pursuit</strong></td>
    <td align="center"><strong>Time Requirement Met</strong></td>
  </tr>
</table>

## Features

### Pursuit Timing

- Automatic two-minute pursuit countdown.
- Always-on-top overlay.
- Visual countdown progress indicator.
- Red status indicator while the PIT timing restriction remains active.
- Green status indicator once the two-minute requirement has been met.
- Audible triple-beep completion notification.

### Customization

- Custom State Patrol purple theme and application icon.
- Adjustable overlay transparency from 30% to 100%.
- Adjustable overlay size from 60% to 200%.
- Drag-to-move and drag-to-resize functionality.
- Lockable overlay position and size.
- Optional completion notification sound.
- Automatically saved user preferences.
- Restore default appearance option.

### Application Controls

- Global keyboard shortcuts.
- Right-click customization menu.
- System tray controls.
- Standalone executable.
- No installation required.

## Keyboard Shortcuts

| Hotkey | Function |
| :---: | :--- |
| **F9** | Start pursuit countdown |
| **F10** | Reset pursuit countdown |
| **F11** | Hide or show overlay |

Global hotkeys allow users to control the pursuit timer without switching away from FiveM.

If a hotkey is already in use by another application, the corresponding timer function can be accessed through the system tray menu.

## Installation & Usage

1. Visit the [Releases page](https://github.com/davidking5464/State-Patrol-Pursuit-Timer/releases).
2. Review the release notes and security disclosure.
3. Download `StatePatrolPursuitTimer.exe` from the release assets.
4. Launch the application.
5. Ensure FiveM is running in Windowed Borderless mode.
6. Position the overlay in your preferred location.
7. Right-click the overlay to customize its appearance and settings.
8. Press **F9** when initiating a pursuit.

Once the two-minute countdown expires, the overlay will display **PIT TIME MET** in green and play an audible triple-beep notification, if enabled.

Press **F10** to reset the timer before initiating another pursuit.

No additional PowerShell scripts or batch files are required.

## System Requirements

| Requirement | Specification |
| :--- | :--- |
| Operating System | Windows 10 or Windows 11 |
| Runtime | Compatible Microsoft .NET Framework 4.x |
| Administrator Access | Not normally required |
| Internet Connection | Not required for timer functionality |
| Installation | Not required |
| Recommended Game Mode | Windowed Borderless |

## Security & Transparency

The State Patrol Pursuit Timer is written in C# using Windows Forms and compiled using Microsoft's C# compiler.

The supplied application source code contains:

- No intentional internet connectivity.
- No telemetry or personal data collection.
- No keylogging or keyboard activity recording.
- No process injection.
- No modification of FiveM game files.
- No automatic startup persistence.
- No administrator privilege requests.

The application uses standard Windows APIs to register its three global keyboard shortcuts.

### Local Data Storage

User preferences are stored locally at:

```
%LOCALAPPDATA%\StatePatrolPursuitTimer\settings-v2.txt
```

Stored preferences include:

- Overlay screen position.
- Overlay size.
- Transparency level.
- Notification sound preference.
- Position and size lock preference.

The application does not intentionally store pursuit history, keyboard activity, credentials, or personal information.

### Antivirus Notice

This application is currently digitally unsigned.

At the time of its initial release, 3 of 69 antivirus engines on VirusTotal reported generic detections.

A preliminary static security review found no malicious functionality in the supplied source code. These detections are suspected false positives but have not been independently resolved.

Full independent runtime testing and source-to-binary verification have not been completed.

Users are encouraged to inspect the publicly available source code and review the security report.

**Do not disable antivirus protection, create security exclusions, or bypass security warnings to run this application.**

<p align="center">
  <a href="https://www.virustotal.com/gui/file/e4681a0fdbd3c8c81f618b0c68a10123226164acc1c93c2878a6bd9fa060b493">
    <img src="https://img.shields.io/badge/VIEW_VIRUSTOTAL_REPORT-394EFF?style=for-the-badge&logo=virustotal&logoColor=white" alt="View VirusTotal Security Report">
  </a>
</p>

### File Integrity Verification

A SHA-256 checksum is provided alongside the executable in the release assets.

Users can independently verify the downloaded executable by running the following PowerShell command:

```powershell
Get-FileHash .\StatePatrolPursuitTimer.exe -Algorithm SHA256
```

The resulting hash should match the checksum provided with the corresponding release.

## Release Status

The State Patrol Pursuit Timer is currently available as a public pre-release for optional testing.

| Version | Status |
| :--- | :--- |
| v2.0.0 | Initial public pre-release |

Future releases may include bug fixes, compatibility improvements, additional customization options, and new features.

All official releases will be published through this GitHub repository.

## Bug Reports & Feature Suggestions

Users are encouraged to report:

- Application bugs.
- Overlay compatibility issues.
- Global hotkey conflicts.
- Notification sound issues.
- Feature suggestions.
- Security concerns.

Submit reports through the [GitHub Issues page](https://github.com/davidking5464/State-Patrol-Pursuit-Timer/issues).

When reporting an issue, please include your Windows version, application version, a description of the problem, and any relevant screenshots.

## Source Code

The application source code is publicly available for inspection and transparency.

<details>
<summary><strong>Developer Compilation Instructions</strong></summary>

### Compilation

The application can be compiled using Microsoft's .NET Framework C# compiler.

Ensure `PursuitTimer.cs` and `PursuitTimer.ico` are located within the same directory.

Open PowerShell in that directory and run:

```powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /target:winexe /optimize+ /win32icon:PursuitTimer.ico /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /out:StatePatrolPursuitTimer.exe PursuitTimer.cs
```

The resulting executable will be created in the current directory.

</details>

## Disclaimer

This application is an independent utility intended exclusively for FiveM roleplay.

It is not affiliated with Rockstar Games, Cfx.re, or any real-world law enforcement agency.

Completion of the two-minute countdown does not automatically authorize a PIT maneuver. All other applicable department policies and pursuit requirements must still be followed.

The application is provided as-is, without warranties regarding availability, compatibility, accuracy, or fitness for a particular purpose, to the extent permitted by applicable law.

---

<p align="center">
  <img src="https://raw.githubusercontent.com/davidking5464/State-Patrol-Pursuit-Timer/main/PursuitTimer.png" width="65" alt="State Patrol Pursuit Timer Logo">
</p>

<p align="center">
  <strong>Developed by DavidKingTN</strong>
  <br>
  State Patrol Command
</p>

<p align="center">
  <a href="https://github.com/davidking5464">
    <img src="https://img.shields.io/badge/GitHub-davidking5464-181717?style=flat-square&logo=github">
  </a>
</p>

<p align="center">
  Copyright © 2026 DavidKingTN. All rights reserved.
</p>

<p align="center">
  Unauthorized redistribution, modification, or rebranding is prohibited without prior permission, except as permitted by applicable law or GitHub's Terms of Service.
</p>

<p align="center">
  <strong>Precision. Professionalism. Accountability.</strong>
</p>
