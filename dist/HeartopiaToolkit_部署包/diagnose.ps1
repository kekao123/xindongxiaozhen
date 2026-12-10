# 心动小镇工具箱 —— 诊断脚本 v3：重点判断 version.dll 为什么没被游戏加载
param([string]$GameDir = "")
$ErrorActionPreference = "Continue"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$out = Join-Path $root ("诊断结果_" + (Get-Date -Format "yyyyMMdd_HHmmss") + ".txt")
$sb = New-Object System.Text.StringBuilder
function W($s = "") { [void]$sb.AppendLine([string]$s) }

if (-not $GameDir) {
    foreach ($c in @("D:\TapTap\PC Games\Heartopia", "C:\TapTap\PC Games\Heartopia", "E:\TapTap\PC Games\Heartopia")) {
        if (Test-Path (Join-Path $c "xdt.exe")) { $GameDir = $c; break }
    }
}
if (-not $GameDir) { $GameDir = Read-Host "请粘贴 xdt.exe 所在文件夹的完整路径"; $GameDir = $GameDir.Trim('"') }

W "==================== 心动小镇工具箱 诊断 v3 ===================="
W ("时间: " + (Get-Date -Format "yyyy-MM-dd HH:mm:ss"))
W ("系统: " + [System.Environment]::OSVersion.VersionString + "  64位=" + [Environment]::Is64BitOperatingSystem)
W ("PowerShell: " + $PSVersionTable.PSVersion)
W ("游戏目录: " + $GameDir)
W ""
W "---- A. 正在运行的游戏进程（路径必须和游戏目录一致）----"
$procs = Get-Process -Name xdt -ErrorAction SilentlyContinue
if ($procs) {
    foreach ($p in $procs) {
        W ("  xdt.exe PID=" + $p.Id + " 启动于 " + $p.StartTime)
        try { W ("    路径: " + $p.Path) } catch { W ("    路径: (读不到，进程受保护: " + $_.Exception.Message + ")") }
        try {
            $mods = $p.Modules | Where-Object { $_.ModuleName -match '^(version|UnityPlayer|GameAssembly|themis|TapTap)' }
            foreach ($m in $mods) { W ("    已加载模块: " + $m.ModuleName + "  <-  " + $m.FileName) }
        } catch { W ("    模块列表读不到（进程受保护）: " + $_.Exception.Message) }
        try { W ("    命令行: " + (Get-CimInstance Win32_Process -Filter ("ProcessId=" + $p.Id)).CommandLine) } catch { }
    }
} else { W "  (游戏没在运行。建议：启动游戏并进入主界面后，再运行一次本脚本，A 节会显示 version.dll 实际从哪里加载)" }
W ""
W "---- B. KnownDLLs（如果里面有 version.dll，Windows 会强制用 System32 的版本，代理 DLL 就永远不生效）----"
try {
    $k = Get-ItemProperty "HKLM:\SYSTEM\CurrentControlSet\Control\Session Manager\KnownDLLs"
    $names = $k.PSObject.Properties | Where-Object { $_.Name -notmatch "^PS" } | ForEach-Object { $_.Value }
    W ("  共 " + $names.Count + " 项: " + ($names -join ", "))
    W ("  version.dll 在 KnownDLLs 里: " + ($names -contains "version.dll"))
} catch { W ("  读取失败: " + $_.Exception.Message) }
W ""
W "---- C. UnityPlayer.dll 的导入表里有没有 VERSION.dll ----"
$up = Join-Path $GameDir "UnityPlayer.dll"
if (Test-Path $up) {
    $b = [System.IO.File]::ReadAllBytes($up)
    $a = [System.Text.Encoding]::ASCII.GetString($b)
    W ("  UnityPlayer.dll 大小 " + $b.Length + " B  版本 " + (Get-Item $up).VersionInfo.FileVersion)
    foreach ($n in "VERSION.dll", "WINHTTP.dll", "WINMM.dll", "HID.DLL") { W ("  导入 " + $n + ": " + ($a.Contains($n))) }
} else { W "  (找不到 UnityPlayer.dll)" }
W ""
W "---- D. 这个 version.dll 文件在本机能否被加载（排除 Smart App Control / WDAC / 杀软拦截）----"
Add-Type -TypeDefinition @"
using System; using System.Runtime.InteropServices;
public static class Ldr {
  [DllImport("kernel32.dll", SetLastError=true, CharSet=CharSet.Unicode)] public static extern IntPtr LoadLibraryEx(string p, IntPtr h, uint f);
  [DllImport("kernel32.dll")] public static extern bool FreeLibrary(IntPtr h);
  [DllImport("kernel32.dll", CharSet=CharSet.Ansi)] public static extern IntPtr GetProcAddress(IntPtr h, string n);
}
"@
foreach ($f in "version.dll", "dotnet\host\fxr\6.0.36\hostfxr.dll", "MelonLoader\net6\MelonLoader.dll") {
    $p = Join-Path $GameDir $f
    if (-not (Test-Path $p)) { W ("  [缺] " + $f); continue }
    $h = [Ldr]::LoadLibraryEx($p, [IntPtr]::Zero, 8)   # LOAD_WITH_ALTERED_SEARCH_PATH
    if ($h -eq [IntPtr]::Zero) { W ("  [加载失败] " + $f + "  Win32 错误码=" + [Runtime.InteropServices.Marshal]::GetLastWin32Error() + "  (577=系统代码完整性策略阻止未签名DLL；126=依赖缺失；5=拒绝访问)") }
    else {
        $proc = [Ldr]::GetProcAddress($h, "GetFileVersionInfoW")
        W ("  [可加载] " + $f + "  导出 GetFileVersionInfoW=" + ($proc -ne [IntPtr]::Zero))
        [void][Ldr]::FreeLibrary($h)
    }
}
try {
    $sac = (Get-ItemProperty "HKLM:\SYSTEM\CurrentControlSet\Control\CI\Policy" -ErrorAction Stop).VerifiedAndReputablePolicyState
    W ("  Smart App Control 状态: " + $sac + "  (0=关 1=强制开启 2=评估模式)")
} catch { W "  Smart App Control: 未配置（正常）" }
W ""
W "---- E. 杀毒/反作弊相关 ----"
try { Get-MpThreatDetection -ErrorAction Stop | Sort-Object InitialDetectionTime -Descending | Select-Object -First 5 | ForEach-Object { W ("  Defender 最近检测: " + $_.InitialDetectionTime + "  " + ($_.Resources -join "; ")) } } catch { W "  Defender 检测记录读不到（可能未启用 Defender）" }
try { W ("  Defender 受控文件夹访问(勒索防护): " + (Get-MpPreference).EnableControlledFolderAccess + "  (1=开启 可能影响写入)") } catch { }
Get-Service -ErrorAction SilentlyContinue | Where-Object { $_.Name -match "themis|taptap|tesafe|ace_|anticheat|sguard|tbsvc" -or $_.DisplayName -match "Themis|TapTap|AntiCheat|ACE" } | ForEach-Object { W ("  服务: " + $_.Name + " (" + $_.DisplayName + ") 状态=" + $_.Status) }
try { driverquery /fo csv /nh 2>$null | ConvertFrom-Csv -Header Module,File,Type,LinkDate | Where-Object { $_.Module -match "themis|taptap|tesafe|ace|sguard|anticheat|TesSafe" } | ForEach-Object { W ("  驱动: " + $_.Module + "  " + $_.File) } } catch { }
W "  (上面没有服务/驱动行 = 没有内核级反作弊驱动)"
W ""
W "---- F. 游戏目录里的 DLL 重定向/清单文件（会影响 DLL 搜索）----"
Get-ChildItem $GameDir -Force -ErrorAction SilentlyContinue | Where-Object { $_.Name -match "\.local$|\.manifest$" } | ForEach-Object { W ("  " + $_.Name) }
W "  (没有输出 = 没有 .local / .manifest 重定向)"
W ""
W "---- G. 关键文件 ----"
foreach ($f in "xdt.exe", "GameAssembly.dll", "version.dll", "MelonLoader\net6\MelonLoader.dll", "dotnet\host\fxr\6.0.36\hostfxr.dll", "Mods\HeartopiaToolkit.dll", "UserData\Loader.cfg") {
    $p = Join-Path $GameDir $f
    if (Test-Path $p) { W ("  [有] " + $f + "  " + (Get-Item $p).Length + " B") } else { W ("  [缺] " + $f) }
}
$appInfo = Join-Path $GameDir "xdt_Data\app.info"
if (Test-Path $appInfo) { W ("  app.info: " + ((Get-Content $appInfo -Raw) -replace "`r?`n", " / ").Trim()) }
$ggm = Join-Path $GameDir "xdt_Data\globalgamemanagers"
if (Test-Path $ggm) { $a = [System.Text.Encoding]::ASCII.GetString([System.IO.File]::ReadAllBytes($ggm), 0, 256); $m = [regex]::Match($a, '\d{4}\.\d+\.\d+[fpb]\d+'); if ($m.Success) { W ("  客户端 Unity 版本: " + $m.Value + "  (打包时 2020.3.13f1)") } }
W ""
W "---- H. MelonLoader 日志 ----"
$logs = Join-Path $GameDir "MelonLoader\Logs"
if (Test-Path $logs) {
    $latest = Get-ChildItem $logs -Filter *.log | Sort-Object LastWriteTime -Descending | Select-Object -First 1
    if ($latest) { W ("文件: " + $latest.Name); Get-Content $latest.FullName -Tail 300 | ForEach-Object { W $_ } } else { W "(Logs 为空)" }
} else { W "(MelonLoader\Logs 不存在 => version.dll 没有被加载)" }

[System.IO.File]::WriteAllText($out, $sb.ToString(), (New-Object System.Text.UTF8Encoding($true)))
Write-Host ""
Write-Host ("诊断结果已保存: " + $out) -ForegroundColor Green
if (-not [Console]::IsInputRedirected) { Read-Host "按回车退出" }
