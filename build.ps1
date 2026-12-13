$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path $csc)) {
    $csc = "$env:WINDIR\Microsoft.NET\Framework\v4.0.30319\csc.exe"
}
if (-not (Test-Path $csc)) {
    throw "csc.exe not found. .NET Framework 4 is required (it is usually preinstalled with Windows)."
}

$outDir = Join-Path $root "bin"
New-Item -ItemType Directory -Force -Path $outDir | Out-Null

$objDir = Join-Path $root "obj"
New-Item -ItemType Directory -Force -Path $objDir | Out-Null

$resourceGen = Join-Path $objDir "ResourceGen.exe"
& $csc /nologo /target:exe /out:"$resourceGen" `
    /reference:System.Design.dll `
    /reference:System.Windows.Forms.dll `
    (Join-Path $root "tools\ResourceGen.cs")
if ($LASTEXITCODE -ne 0) {
    throw "Failed to compile the resource generator."
}

$resources = Join-Path $objDir "Strings.resources"
$resourcesCode = Join-Path $objDir "Strings.Designer.cs"
& $resourceGen (Join-Path $root "src\Resources\Strings.resx") "NumLockUtility.Resources" $resources $resourcesCode
if ($LASTEXITCODE -ne 0) {
    throw "Failed to generate resources."
}

$src = @(
    (Join-Path $root "src\Program.cs"),
    (Join-Path $root "src\AssemblyInfo.cs"),
    $resourcesCode
)
$out = Join-Path $outDir "NumLockUtility.exe"
$icon = Join-Path $root "assets\app.ico"

$iconArg = @()
if (Test-Path $icon) {
    $iconArg = @("/win32icon:$icon")
} else {
    Write-Warning "assets\app.ico not found (run tools\generate-icon.ps1) - building without an icon."
}

& $csc /nologo /target:winexe /platform:anycpu /optimize+ $iconArg /out:"$out" `
    "/resource:$resources,NumLockUtility.Resources.Strings.resources" `
    /reference:System.dll `
    /reference:System.Drawing.dll `
    /reference:System.Windows.Forms.dll `
    $src

if ($LASTEXITCODE -ne 0) {
    throw "Compilation failed."
}

$version = (Get-Item $out).VersionInfo.ProductVersion
Write-Host "Built: $out (version $version)"
