$ErrorActionPreference = "Stop"

$toolsDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$repoRoot = Split-Path -Parent $toolsDir

$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path $csc)) {
    $csc = "$env:WINDIR\Microsoft.NET\Framework\v4.0.30319\csc.exe"
}
if (-not (Test-Path $csc)) {
    throw "csc.exe not found. .NET Framework 4 is required (it is usually preinstalled with Windows)."
}

$genExe = Join-Path $toolsDir "IconGen.exe"
& $csc /nologo /target:exe /out:"$genExe" /reference:System.Drawing.dll (Join-Path $toolsDir "IconGen.cs")
if ($LASTEXITCODE -ne 0) {
    throw "Failed to compile the icon generator."
}

$assetsDir = Join-Path $repoRoot "assets"
New-Item -ItemType Directory -Force -Path $assetsDir | Out-Null
$icoPath = Join-Path $assetsDir "app.ico"

& $genExe "$icoPath"
if ($LASTEXITCODE -ne 0) {
    throw "Failed to generate the icon."
}

Write-Host "Icon created: $icoPath"
