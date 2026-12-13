# NumLock Utility

A tiny Windows tray app that keeps NumLock on.

NumLock Utility turns NumLock on when it starts, then watches it from the system tray and turns it
back on whenever something switches it off.

It is a single executable of about 30 KB with no third-party dependencies. It runs on .NET Framework 4,
which is included with Windows 10 and 11, and you can build it without installing an SDK.

## Features

- **Always on:** checks NumLock every 1.5 seconds and restores it if it is off.
- **Tray only:** no main window, just an icon with a menu and a status tooltip.
- **Start with Windows:** optional, one click in the menu, no administrator rights needed.
- **Pausable:** turn monitoring off when you need NumLock off; the choice is remembered.
- **Single instance:** launching it twice does not add a second tray icon.

## Getting started

Clone the repository and build the app in PowerShell:

```powershell
git clone https://github.com/Profesor08/numlock.git
cd numlock
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

Then run it:

```powershell
.\bin\NumLockUtility.exe
```

The icon appears in the system tray. If you don't see it, click the arrow next to the clock to show
hidden icons.

## Usage

Right-click the tray icon to open the menu. The interface is currently in Russian only:

| Menu item | Meaning | What it does |
| --- | --- | --- |
| Статус: … | Status | Shows whether NumLock is on and whether monitoring is active |
| Мониторинг NumLock | Monitor NumLock | Turns automatic restoring on or off (on by default) |
| Запуск вместе с Windows | Start with Windows | Turns launch at sign-in on or off (off by default) |
| Включить NumLock сейчас | Turn NumLock on now | Turns NumLock on once, even if monitoring is off |
| Выход | Exit | Closes the app |

Double-clicking the icon also turns NumLock on.

> [!NOTE]
> NumLock is always turned on at launch, even if monitoring is off.

> [!TIP]
> Put the executable in its permanent location before enabling **Start with Windows**. If you move it
> later, turn the option off and on again to update the saved path.

## Building

`build.ps1` compiles the sources in `src` with the `csc.exe` compiler that ships with .NET Framework 4
and writes the result to `bin\NumLockUtility.exe`. Exit the app before rebuilding, because Windows
locks the executable while it is running.

The icon is drawn by code. To change it, edit `tools\IconGen.cs`, regenerate `assets\app.ico`, and
build again:

```powershell
powershell -ExecutionPolicy Bypass -File .\tools\generate-icon.ps1
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

### Versioning

The project uses [Semantic Versioning](https://semver.org/). The version is set in one place, the
`Number` constant in `src\AssemblyInfo.cs`, and appears in the executable's **Properties > Details**
tab. Release tags use the same number with a `v` prefix, such as `v1.0.0`.

### Project structure

```text
assets/app.ico            Application icon
src/Program.cs            Application source
src/AssemblyInfo.cs       Version and executable metadata
tools/IconGen.cs          Icon generator source
tools/generate-icon.ps1   Builds and runs the icon generator
build.ps1                 Builds the application
```

## How it works

A timer reads the NumLock state. If it is off, the app simulates a NumLock key press through the
Windows `keybd_event` function, retrying up to three times per check.

Settings are stored in the registry for the current user only:

| Registry key | Value | Purpose |
| --- | --- | --- |
| `HKCU\Software\NumLockUtility` | `Monitoring` | Whether monitoring is on |
| `HKCU\Software\Microsoft\Windows\CurrentVersion\Run` | `NumLockUtility` | Path used to start with Windows |

## Uninstalling

1. Turn off **Запуск вместе с Windows** (Start with Windows) in the tray menu.
2. Choose **Выход** (Exit).
3. Delete the executable.
4. Optionally, remove the saved settings:

   ```powershell
   Remove-Item HKCU:\Software\NumLockUtility
   ```

## License

Released under the [MIT License](LICENSE).
