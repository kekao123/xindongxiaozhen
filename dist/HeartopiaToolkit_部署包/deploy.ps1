# 心动小镇工具箱 —— 一键部署脚本（兼容 Windows PowerShell 5.1，无需管理员权限）
# 用法：  powershell -NoProfile -ExecutionPolicy Bypass -File deploy.ps1 [-GameDir "D:\TapTap\PC Games\Heartopia"] [-DryRun]
# 不带参数时会自动寻找游戏目录（xdt.exe），找不到就提示你粘贴路径。
param(
    [string]$GameDir = "",
    [switch]$DryRun
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$payload = Join-Path $root "payload"

function Say($msg, $color = "Gray") { Write-Host $msg -ForegroundColor $color }
function Section($title) { Write-Host ""; Write-Host ("==== " + $title + " ====") -ForegroundColor Cyan }

# ------------------------------------------------------------------ 工具函数
function Test-IsGameDir([string]$dir) {
    if ([string]::IsNullOrWhiteSpace($dir)) { return $false }
    return (Test-Path (Join-Path $dir "xdt.exe")) -and
           (Test-Path (Join-Path $dir "GameAssembly.dll")) -and
           (Test-Path (Join-Path $dir "xdt_Data\il2cpp_data\Metadata\global-metadata.dat"))
}

function Find-GameDir() {
    $cands = New-Object System.Collections.Generic.List[string]
    $seen = @{}
    function Add-Cand([string]$dir) {
        if ([string]::IsNullOrWhiteSpace($dir)) { return }
        $dir = $dir.TrimEnd('\')
        if ($seen.ContainsKey($dir.ToLower())) { return }
        if (Test-IsGameDir $dir) { $seen[$dir.ToLower()] = 1; $cands.Add($dir) }
    }
    # 0) 正在运行的 xdt.exe 所在目录 —— TapTap 真正启动的那份游戏（最可靠）
    $running = Get-Process -Name "xdt" -ErrorAction SilentlyContinue | Select-Object -First 1
    $runningDir = $null
    if ($running) { try { $runningDir = Split-Path -Parent $running.Path; Add-Cand $runningDir } catch { } }
    # 1) 上次记住的目录
    $hint = Join-Path $root "_last_game_dir.txt"
    if (Test-Path $hint) { Add-Cand ((Get-Content $hint -Raw).Trim()) }
    # 2) 各硬盘 TapTap 目录下的所有 xdt.exe（含数字 ID 目录，如 PC Games\45213）
    $drives = Get-PSDrive -PSProvider FileSystem | Where-Object { $_.Free -ne $null -and $_.Root } | Select-Object -ExpandProperty Root
    foreach ($d in $drives) {
        Get-ChildItem -Path (Join-Path $d "TapTap\PC Games\*\xdt.exe") -ErrorAction SilentlyContinue | ForEach-Object { Add-Cand $_.DirectoryName }
        Get-ChildItem -Path (Join-Path $d "TapTap\*\*\xdt.exe") -ErrorAction SilentlyContinue | ForEach-Object { Add-Cand $_.DirectoryName }
    }
    # 3) 全盘浅扫（最多 5 层）
    if ($cands.Count -eq 0) {
        Say "正在扫描硬盘寻找 xdt.exe（最多 5 层目录）..." "Yellow"
        foreach ($d in $drives) {
            Get-ChildItem -Path $d -Recurse -Depth 5 -Filter "xdt.exe" -File -ErrorAction SilentlyContinue | ForEach-Object { Add-Cand $_.DirectoryName }
        }
    }
    if ($cands.Count -eq 0) {
        # 4) 手动输入
        for ($i = 0; $i -lt 5; $i++) {
            $manual = Read-Host "没有自动找到游戏目录。请粘贴 xdt.exe 所在文件夹的完整路径（直接回车退出）"
            if ([string]::IsNullOrWhiteSpace($manual)) { return $null }
            $manual = $manual.Trim('"')
            if (Test-IsGameDir $manual) { return $manual }
            Say "这个路径不像游戏目录（需要同时有 xdt.exe / GameAssembly.dll / xdt_Data\il2cpp_data\Metadata\global-metadata.dat）" "Red"
        }
        return $null
    }
    if ($cands.Count -eq 1) { return $cands[0] }
    # 多个候选：列出来让用户选。TapTap 启动器通常运行数字 ID 目录（如 PC Games\45213），
    # 同名目录（如 PC Games\Heartopia）可能是旧版本或残留，装错了 MelonLoader 就不会加载。
    Say "找到多份游戏目录。TapTap 实际启动的通常是【数字 ID 目录】（例如 PC Games\45213）。" "Yellow"
    Say "不确定的话：任务管理器 → 详细信息 → 右键 xdt.exe → 打开所在的位置。" "Yellow"
    for ($i = 0; $i -lt $cands.Count; $i++) {
        $c = $cands[$i]
        $note = ""
        if ($runningDir -and $c -eq $runningDir.TrimEnd('\')) { $note += "  <== 游戏正在从这里运行" }
        elseif ((Split-Path -Leaf $c) -match '^\d+$') { $note += "  (数字 ID 目录，TapTap 启动器通常用这个)" }
        $ga = Join-Path $c "GameAssembly.dll"
        if (Test-Path $ga) { $note += "  GameAssembly: " + (Get-Item $ga).LastWriteTime.ToString("yyyy-MM-dd") }
        Say ("  [" + ($i + 1) + "] " + $c + $note) "White"
    }
    $pick = 1
    if ($runningDir) { for ($i = 0; $i -lt $cands.Count; $i++) { if ($cands[$i] -eq $runningDir.TrimEnd('\')) { $pick = $i + 1 } } }
    if (-not [Console]::IsInputRedirected) {
        $ans = Read-Host ("请输入编号 [默认 " + $pick + "]")
        if ($ans) { $n = 0; if ([int]::TryParse($ans, [ref]$n) -and $n -ge 1 -and $n -le $cands.Count) { $pick = $n } }
    }
    return $cands[$pick - 1]
}

function Copy-Tree([string]$src, [string]$dst) {
    if (-not (Test-Path $dst)) { New-Item -ItemType Directory -Force -Path $dst | Out-Null }
    Get-ChildItem -LiteralPath $src -Force | ForEach-Object {
        $target = Join-Path $dst $_.Name
        if ($_.PSIsContainer) { Copy-Tree $_.FullName $target } else { Copy-Item -LiteralPath $_.FullName -Destination $target -Force }
    }
}

# ------------------------------------------------------------------ 正文
Say "======================================================" "Magenta"
Say "   心动小镇工具箱 v1.0  一键部署（MelonLoader 0.7.2 + .NET 6 便携运行时）" "Magenta"
Say "======================================================" "Magenta"

if (-not (Test-Path (Join-Path $payload "version.dll"))) { Say "部署包不完整：找不到 payload\version.dll，请重新解压。" "Red"; exit 1 }

Section "1. 定位游戏目录"
if ($GameDir) { $GameDir = $GameDir.Trim('"') }
if (-not (Test-IsGameDir $GameDir)) { $GameDir = Find-GameDir }
if (-not $GameDir) { Say "未找到游戏目录，退出。" "Red"; exit 1 }
$GameDir = $GameDir.TrimEnd('\')
Say "游戏目录: $GameDir" "Green"
# 记住这次用的目录，下次自动优先
try { [System.IO.File]::WriteAllText((Join-Path $root "_last_game_dir.txt"), $GameDir) } catch { }

Section "2. 环境检查"
$runningNow = Get-Process -Name "xdt" -ErrorAction SilentlyContinue | Select-Object -First 1
if ($runningNow) {
    try {
        $runDir = (Split-Path -Parent $runningNow.Path).TrimEnd('\')
        if ($runDir -ne $GameDir) { Say ("注意：当前运行的游戏在 " + $runDir + "，和你选的目录不同！MelonLoader 只会从游戏实际运行的目录加载。") "Red" }
    } catch { }
    Say "游戏正在运行！请先完全关闭心动小镇（以及 TapTap 启动器），再重新运行本脚本。" "Red"; exit 2
}
$ga = Get-FileHash (Join-Path $GameDir "GameAssembly.dll") -Algorithm SHA512
Say ("GameAssembly.dll SHA-512: " + $ga.Hash.Substring(0, 16) + "...")
$cfg = Join-Path $payload "MelonLoader\Dependencies\Il2CppAssemblyGenerator\Config.cfg"
if (Test-Path $cfg) {
    $expected = ((Select-String -Path $cfg -Pattern 'GameAssemblyHash = "([0-9A-F]+)').Matches[0].Groups[1].Value)
    if ($ga.Hash -eq $expected) { Say "客户端版本与打包时一致，互操作程序集可直接复用，首次启动不需要联网。" "Green" }
    else { Say "客户端版本与打包时不同，首次启动 MelonLoader 会重新生成互操作程序集（约 1-3 分钟，建议联网）。" "Yellow" }
}
Say "此操作不需要管理员权限；只写入游戏目录，不碰注册表和系统目录。" "Gray"

Section "3. 部署文件"
if ($DryRun) { Say "[试运行] 跳过实际复制。" "Yellow" }
else {
    # 3a) MelonLoader 本体 + version.dll 代理
    Copy-Item -LiteralPath (Join-Path $payload "version.dll") -Destination (Join-Path $GameDir "version.dll") -Force
    Copy-Tree (Join-Path $payload "MelonLoader") (Join-Path $GameDir "MelonLoader")
    Say "已安装 MelonLoader 0.7.2（version.dll + MelonLoader\）" "Green"

    # 3b) 便携 .NET 6 运行时（放到游戏目录下的 dotnet\，不依赖系统安装）
    Copy-Tree (Join-Path $payload "dotnet") (Join-Path $GameDir "dotnet")
    $hostfxr = Join-Path $GameDir "dotnet\host\fxr\6.0.36\hostfxr.dll"
    if (-not (Test-Path $hostfxr)) { Say "便携运行时不完整：缺少 $hostfxr" "Red"; exit 3 }
    Say "已安装便携 .NET 6.0.36 运行时（游戏目录\dotnet\）" "Green"

    # 3c) MelonLoader 配置：让它用我们的 hostfxr（避免 TapTap 清环境变量 / 没装 .NET 6 的问题）
    $ud = Join-Path $GameDir "UserData"
    New-Item -ItemType Directory -Force -Path $ud | Out-Null
    $loaderCfg = Join-Path $ud "Loader.cfg"
    $line = "hostfxr_path_override = '" + $hostfxr + "'"
    if (Test-Path $loaderCfg) {
        $txt = Get-Content -LiteralPath $loaderCfg -Raw
        if ($txt -match "(?m)^\s*hostfxr_path_override\s*=") { $txt = [regex]::Replace($txt, "(?m)^\s*hostfxr_path_override\s*=.*$", $line) }
        elseif ($txt -match "(?m)^\s*\[loader\]") { $txt = [regex]::Replace($txt, "(?m)^(\s*\[loader\]\s*)$", "`$1`r`n" + $line, 1) }
        else { $txt = "[loader]`r`n" + $line + "`r`n" + $txt }
        [System.IO.File]::WriteAllText($loaderCfg, $txt, (New-Object System.Text.UTF8Encoding($false)))
    } else {
        [System.IO.File]::WriteAllText($loaderCfg, "[loader]`r`n# portable .NET 6 runtime shipped inside the game folder (written by deploy.ps1)`r`n" + $line + "`r`n", (New-Object System.Text.UTF8Encoding($false)))
    }
    Say "已写入 UserData\Loader.cfg（hostfxr_path_override）" "Green"

    # 3d) 模组
    $mods = Join-Path $GameDir "Mods"
    New-Item -ItemType Directory -Force -Path $mods | Out-Null
    foreach ($d in "Plugins", "UserLibs") { New-Item -ItemType Directory -Force -Path (Join-Path $GameDir $d) | Out-Null }
    $old = Join-Path $mods "HeartopiaWEALLUNKNOWCHEATS.dll"
    if (Test-Path $old) { Rename-Item $old ("HeartopiaWEALLUNKNOWCHEATS.dll.bak_" + (Get-Date -Format "yyyyMMdd_HHmmss")) -Force; Say "已把旧的 WEALLSKID Mod Menu 停用（改名 .bak，避免两个菜单冲突）" "Yellow" }
    Copy-Item -LiteralPath (Join-Path $payload "Mods\HeartopiaToolkit.dll") -Destination (Join-Path $mods "HeartopiaToolkit.dll") -Force
    Say "已安装模组 Mods\HeartopiaToolkit.dll" "Green"
}

Section "4. 完成"
Say "已部署到: $GameDir" "White"
Say ('如果 TapTap 实际运行的是另一个目录（任务管理器 → 详细信息 → 右键 xdt.exe → 打开文件位置 可确认），请对那个目录再运行一次：install.cmd -GameDir "<那个目录>"') "Gray"
Say "现在从 TapTap 启动心动小镇。第一次会弹出 MelonLoader 控制台，进入游戏后按 F12 打开菜单。" "White"
Say "热键：F12 菜单 | 小键盘5 雷达 | N 穿墙飞行 | M / = / - 变速 | F10 自动钓鱼 | F9 资源采集 | F7 雪雕" "Gray"
Say "卸载：运行 uninstall.cmd（或删除 version.dll、MelonLoader\、dotnet\、Mods\HeartopiaToolkit.dll、UserData\Loader.cfg）" "Gray"
if (-not $DryRun -and -not [Console]::IsInputRedirected) { Read-Host "按回车退出" }
