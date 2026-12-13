$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path $csc)) {
    $csc = "$env:WINDIR\Microsoft.NET\Framework\v4.0.30319\csc.exe"
}
if (-not (Test-Path $csc)) {
    throw "csc.exe не найден. Требуется .NET Framework 4 (обычно уже установлен в Windows) или .NET SDK."
}

$outDir = Join-Path $root "bin"
New-Item -ItemType Directory -Force -Path $outDir | Out-Null

$src = @(
    (Join-Path $root "src\Program.cs"),
    (Join-Path $root "src\AssemblyInfo.cs")
)
$out = Join-Path $outDir "NumLockUtility.exe"
$icon = Join-Path $root "assets\app.ico"

$iconArg = @()
if (Test-Path $icon) {
    $iconArg = @("/win32icon:$icon")
} else {
    Write-Warning "assets\app.ico не найден (запустите tools\generate-icon.ps1) - сборка будет без значка."
}

& $csc /nologo /target:winexe /platform:anycpu /optimize+ $iconArg /out:"$out" `
    /reference:System.dll `
    /reference:System.Drawing.dll `
    /reference:System.Windows.Forms.dll `
    $src

if ($LASTEXITCODE -ne 0) {
    throw "Ошибка компиляции."
}

$version = (Get-Item $out).VersionInfo.ProductVersion
Write-Host "Собрано: $out (версия $version)"
