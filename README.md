# NumLock Utility

A tiny Windows tray app that keeps NumLock on.

NumLock Utility turns NumLock on when it starts, then watches it from the system tray and turns it
back on whenever something switches it off.

It is a single executable of about 35 KB with no third-party dependencies. It runs on .NET Framework 4,
which is included with Windows 10 and 11, and you can build it without installing an SDK.

## Features

- **Always on:** checks NumLock every 1.5 seconds and restores it if it is off.
- **Tray only:** no main window, just an icon with a menu and a status tooltip.
- **Start with Windows:** optional, one click in the menu, no administrator rights needed.
- **Pausable:** turn monitoring off when you need NumLock off; the choice is remembered.
- **Single instance:** launching it twice does not add a second tray icon.

## Installation

Install with [winget](https://learn.microsoft.com/windows/package-manager/winget/):

```powershell
winget install Profesor08.NumLockUtility
```

Then open a new terminal and start the app:

```powershell
numlock-utility
```

Exit the app before updating it with `winget upgrade Profesor08.NumLockUtility`.

### From source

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

Right-click the tray icon to open the menu. Available items:

| Menu item | What it does |
| --- | --- |
| Status: … | Shows whether NumLock is on and whether monitoring is active |
| Monitor NumLock | Turns automatic restoring on or off (on by default) |
| Start with Windows | Turns launch at sign-in on or off (off by default) |
| Turn NumLock on now | Turns NumLock on once, even if monitoring is off |
| Exit | Closes the app |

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

### Localization

All interface text is in `src\Resources\Strings.resx`. During the build, `tools\ResourceGen.cs` turns it
into an embedded resource and a strongly typed `Strings` class, so a missing or misspelled key is a
compile error. To add text, add an entry to the `.resx` file and use it in code as `Strings.YourKey`.

### Versioning

The project uses [Semantic Versioning](https://semver.org/). The version is set in one place, the
`Number` constant in `src\AssemblyInfo.cs`, and appears in the executable's **Properties > Details**
tab. Release tags use the same number with a `v` prefix, such as `v1.0.0`.

### Releasing

GitHub Actions builds every push to `main` and every pull request. Pushing a version tag also publishes
a GitHub release with the executable attached:

1. Update `Number` in `src\AssemblyInfo.cs`, then commit and push the change.
2. Create and push the matching tag:

   ```powershell
   git tag v1.0.0
   git push origin v1.0.0
   ```

If the tag does not match the version in the code, the build fails and nothing is published.

To publish the release to winget, copy the latest folder in `winget\manifests\p\Profesor08\NumLockUtility`
under the new version number. Update the version, release date, URLs and SHA-256 hash, check the result
with `winget validate --manifest <folder>`, and open a pull request with the new folder in
[microsoft/winget-pkgs](https://github.com/microsoft/winget-pkgs).

### Project structure

```text
assets/app.ico               Application icon
src/Program.cs               Application source
src/AssemblyInfo.cs          Version and executable metadata
src/Resources/Strings.resx   Interface text
tools/IconGen.cs             Icon generator source
tools/generate-icon.ps1      Builds and runs the icon generator
tools/ResourceGen.cs         Resource generator, run by the build
build.ps1                    Builds the application
.github/workflows/build.yml  Automated builds and releases
winget/manifests/            Package manifests for winget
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

1. Turn off **Start with Windows** in the tray menu.
2. Choose **Exit**.
3. Run `winget uninstall Profesor08.NumLockUtility`, or delete the executable if you built it yourself.
4. Optionally, remove the saved settings:

   ```powershell
   Remove-Item HKCU:\Software\NumLockUtility
   ```

## License

Released under the [MIT License](LICENSE).
