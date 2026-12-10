# Build + deploy HeartopiaToolkit into the game's Mods folder.
# Usage:
#   .\build.ps1                       # build against <Game>\MelonLoader\Il2CppAssemblies (requires one MelonLoader launch) and copy to Mods
#   .\build.ps1 -CheckOnly           # syntax/semantic check against Cpp2IL dummy DLLs (no game launch needed, no deploy)
#   .\build.ps1 -GameDir "D:\TapTap\PC Games\Heartopia"
param(
    [string]$GameDir = 'D:\TapTap\PC Games\Heartopia',
    [string]$DummyDir = 'D:\project\xindongxiaozhen\_analysis\cpp2il',
    [switch]$CheckOnly
)
$ErrorActionPreference = 'Stop'
$proj = Join-Path $PSScriptRoot 'HeartopiaToolkit.csproj'
$interop = Join-Path $GameDir 'MelonLoader\Il2CppAssemblies'

if ($CheckOnly) {
    Write-Host "[build] compile check against dummy DLLs: $DummyDir"
    dotnet build $proj -c Release "-p:UseDummyReferences=true" "-p:DummyDir=$DummyDir" "-p:HeartopiaDir=$GameDir" --nologo -v q
    exit $LASTEXITCODE
}

if (-not (Test-Path $interop)) {
    Write-Warning "MelonLoader\Il2CppAssemblies not found. Launch the game once with MelonLoader installed so it generates them,"
    Write-Warning "or run: .\build.ps1 -CheckOnly"
    exit 2
}

Write-Host "[build] building against $interop"
dotnet build $proj -c Release "-p:HeartopiaDir=$GameDir" --nologo -v q
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

$dll = Join-Path $PSScriptRoot 'bin\HeartopiaToolkit.dll'
$mods = Join-Path $GameDir 'Mods'
New-Item -ItemType Directory -Force -Path $mods | Out-Null
Copy-Item -LiteralPath $dll -Destination (Join-Path $mods 'HeartopiaToolkit.dll') -Force
Write-Host "[build] deployed -> $mods\HeartopiaToolkit.dll"
