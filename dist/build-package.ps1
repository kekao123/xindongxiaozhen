# 从游戏目录 + 便携 .NET 6 重新组装离线部署包（payload + zip），不需要管理员。
# 前提：本机游戏已用 MelonLoader 0.7.2 启动过至少一次（MelonLoader\Il2CppAssemblies 已生成），HeartopiaToolkit\bin\HeartopiaToolkit.dll 已编译。
# 用法：.\build-package.ps1 -GameDir "D:\TapTap\PC Games\Heartopia" [-DotNetDir "$env:USERPROFILE\.dotnet"] [-ModDll "..\HeartopiaToolkit\bin\HeartopiaToolkit.dll"]
param(
    [string]$GameDir = "D:\TapTap\PC Games\Heartopia",
    [string]$DotNetDir = (Join-Path $env:USERPROFILE ".dotnet"),
    [string]$ModDll = (Join-Path $PSScriptRoot "..\HeartopiaToolkit\bin\HeartopiaToolkit.dll"),
    [string]$RuntimeVersion = "6.0.36"
)
$ErrorActionPreference = "Stop"
$pk = $PSScriptRoot
$pl = Join-Path $pk "payload"

function Copy-Tree([string]$src, [string]$dst) {
    if (-not (Test-Path $dst)) { New-Item -ItemType Directory -Force -Path $dst | Out-Null }
    Get-ChildItem -LiteralPath $src -Force | ForEach-Object {
        $t = Join-Path $dst $_.Name
        if ($_.PSIsContainer) { Copy-Tree $_.FullName $t } else { Copy-Item -LiteralPath $_.FullName -Destination $t -Force }
    }
}

foreach ($f in @((Join-Path $GameDir "version.dll"), (Join-Path $GameDir "MelonLoader\net6\MelonLoader.dll"), (Join-Path $GameDir "MelonLoader\Il2CppAssemblies\UnityEngine.CoreModule.dll"), $ModDll)) {
    if (-not (Test-Path $f)) { Write-Host ("缺少: " + $f) -ForegroundColor Red; exit 1 }
}
$hostfxr = Join-Path $DotNetDir ("host\fxr\" + $RuntimeVersion + "\hostfxr.dll")
$coreclr = Join-Path $DotNetDir ("shared\Microsoft.NETCore.App\" + $RuntimeVersion + "\coreclr.dll")
if (-not (Test-Path $hostfxr) -or -not (Test-Path $coreclr)) { Write-Host ("便携运行时不完整: " + $DotNetDir) -ForegroundColor Red; exit 1 }

if (Test-Path $pl) { Remove-Item $pl -Recurse -Force }
New-Item -ItemType Directory -Force -Path (Join-Path $pl "Mods") | Out-Null
Copy-Item (Join-Path $GameDir "version.dll") (Join-Path $pl "version.dll")
Copy-Tree (Join-Path $GameDir "MelonLoader") (Join-Path $pl "MelonLoader") ; Remove-Item (Join-Path $pl "MelonLoader\Logs") -Recurse -Force -ErrorAction SilentlyContinue ; Remove-Item (Join-Path $pl "MelonLoader\Latest.log") -Force -ErrorAction SilentlyContinue
Copy-Item $ModDll (Join-Path $pl "Mods\HeartopiaToolkit.dll")
$dst = Join-Path $pl "dotnet"
New-Item -ItemType Directory -Force -Path (Join-Path $dst "host\fxr"), (Join-Path $dst "shared\Microsoft.NETCore.App") | Out-Null
Copy-Item (Join-Path $DotNetDir "dotnet.exe") $dst
Copy-Item (Join-Path $DotNetDir "LICENSE.txt") $dst -ErrorAction SilentlyContinue ; Copy-Item (Join-Path $DotNetDir "ThirdPartyNotices.txt") $dst -ErrorAction SilentlyContinue
Copy-Item (Join-Path $DotNetDir ("host\fxr\" + $RuntimeVersion)) (Join-Path $dst ("host\fxr\" + $RuntimeVersion)) -Recurse
Copy-Item (Join-Path $DotNetDir ("shared\Microsoft.NETCore.App\" + $RuntimeVersion)) (Join-Path $dst ("shared\Microsoft.NETCore.App\" + $RuntimeVersion)) -Recurse

Get-ChildItem $pk -Filter "诊断结果_*.txt" | Remove-Item -Force -ErrorAction SilentlyContinue
Remove-Item (Join-Path $pk "_last_game_dir.txt") -Force -ErrorAction SilentlyContinue

# zip：条目名一律用 /（.NET Framework 的 CreateFromDirectory 会用反斜杠）
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem
$zip = Join-Path (Split-Path -Parent $pk) "HeartopiaToolkit_v1.0_离线部署包.zip"
if (Test-Path $zip) { Remove-Item $zip -Force }
$base = (Get-Item $pk).FullName
$fs = [System.IO.File]::Open($zip, [System.IO.FileMode]::CreateNew)
$za = New-Object System.IO.Compression.ZipArchive($fs, [System.IO.Compression.ZipArchiveMode]::Create, $false, [System.Text.Encoding]::UTF8)
Get-ChildItem $pk -Recurse -File -Force | ForEach-Object {
    $name = "HeartopiaToolkit_部署包/" + $_.FullName.Substring($base.Length + 1).Replace("\", "/")
    [void][System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($za, $_.FullName, $name, [System.IO.Compression.CompressionLevel]::Optimal)
}
$za.Dispose(); $fs.Dispose()
Write-Host ("已生成 " + $zip + "  " + [math]::Round((Get-Item $zip).Length / 1MB, 1) + " MB") -ForegroundColor Green
Write-Host ("SHA-256 " + (Get-FileHash $zip -Algorithm SHA256).Hash)
