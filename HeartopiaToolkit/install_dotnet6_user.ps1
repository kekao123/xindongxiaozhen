# Plan B — no-admin install of the .NET 6 runtime that MelonLoader 0.7.x needs (its bootstrap's auto-installer
# requires elevation and fails silently on a non-elevated launch). Installs into %USERPROFILE%\.dotnet and sets
# the user-level DOTNET_ROOT so the bootstrap's hostfxr resolver finds it (it honours DOTNET_ROOT).
# After running: close TapTap completely (tray icon too) and start it again so the game inherits the new variable.
$ErrorActionPreference = 'Stop'
$installDir = Join-Path $env:USERPROFILE '.dotnet'
$script = Join-Path $env:TEMP 'dotnet-install.ps1'
if (-not (Test-Path $script)) {
    Invoke-WebRequest -Uri 'https://dot.net/v1/dotnet-install.ps1' -OutFile $script -UseBasicParsing
}
& $script -Channel 6.0 -Runtime dotnet -InstallDir $installDir -NoPath
[Environment]::SetEnvironmentVariable('DOTNET_ROOT', $installDir, 'User')
[Environment]::SetEnvironmentVariable('DOTNET_ROOT(x86)', $installDir, 'User')
Write-Host "Installed .NET 6 runtime to $installDir and set DOTNET_ROOT (user). Restart TapTap, then launch the game."
Get-ChildItem (Join-Path $installDir 'host\fxr') | Select-Object Name
