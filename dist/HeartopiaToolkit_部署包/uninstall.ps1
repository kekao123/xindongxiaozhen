# 心动小镇工具箱 —— 卸载脚本（只删除本部署包写入游戏目录的文件）
param([string]$GameDir = "")
$ErrorActionPreference = "Continue"
if (-not $GameDir) {
    foreach ($c in @("D:\TapTap\PC Games\Heartopia", "C:\TapTap\PC Games\Heartopia", "E:\TapTap\PC Games\Heartopia")) {
        if (Test-Path (Join-Path $c "xdt.exe")) { $GameDir = $c; break }
    }
}
if (-not $GameDir -or -not (Test-Path (Join-Path $GameDir "xdt.exe"))) {
    $GameDir = Read-Host "请粘贴 xdt.exe 所在文件夹的完整路径"
    $GameDir = $GameDir.Trim('"')
}
if (-not (Test-Path (Join-Path $GameDir "xdt.exe"))) { Write-Host "不是游戏目录，退出。" -ForegroundColor Red; exit 1 }
if (Get-Process -Name "xdt" -ErrorAction SilentlyContinue) { Write-Host "游戏正在运行，请先关闭。" -ForegroundColor Red; exit 2 }

$targets = @("version.dll", "MelonLoader", "dotnet", "Mods\HeartopiaToolkit.dll", "UserData\Loader.cfg", "UserData\HeartopiaToolkit.json")
foreach ($t in $targets) {
    $p = Join-Path $GameDir $t
    if (Test-Path $p) { Remove-Item -LiteralPath $p -Recurse -Force; Write-Host ("已删除 " + $t) -ForegroundColor Green }
}
Write-Host "卸载完成。Mods\ 里若有 HeartopiaWEALLUNKNOWCHEATS.dll.bak_* 可改回 .dll 原名恢复旧菜单。" -ForegroundColor Gray
if (-not [Console]::IsInputRedirected) { Read-Host "按回车退出" }
