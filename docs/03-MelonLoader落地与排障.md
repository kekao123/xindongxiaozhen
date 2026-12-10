# MelonLoader 0.7.2 落地全记录：启动链、.NET 6、注入排障

> 目标：在心动小镇（TapTap 版，带 Themis）上把 MelonLoader 0.7.2 从零跑到「模组加载成功」，并在两台不同环境的机器上离线复现。
> 结论先行：真正的拦路虎不是游戏也不是反作弊，是 .NET 6 运行时 —— ML 自带的安装器要管理员权限且在这台机上 0xC0000005，TapTap 拉起游戏时会清掉环境变量，所以 `DOTNET_ROOT` 对游戏进程无效；唯一可靠路径 = `UserData\Loader.cfg` 里的 `hostfxr_path_override` 指向一份便携 .NET 6。另一台机器没菜单则是装错了目录（TapTap 实际运行的是数字 ID 目录 `45213`）。

一句话方法论：ML 启动链 = `version.dll` 代理 → `LoaderConfig`（`UserData\Loader.cfg`）→ hostfxr → `MelonLoader.dll` → `Il2CppAssemblyGenerator` → Mods。每一级的失败症状不同：「没有 `MelonLoader\Logs` 目录」= 第一级没发生；「Failed to initialize a .NET domain」= hostfxr 那级；「is incompatible」= 游戏名精确匹配；排除法从下往上看日志，从上往下看文件。写了个 C 小程序复现启动器的三步调用，不进游戏就能验运行时。

## 一、启动链与每级的特征（排障看这里）

```
级   组件                     成功特征                                           失败特征 / 原因
1    version.dll 代理          游戏进程模块列表里 VERSION.dll ← 游戏目录     无 MelonLoader\Logs 目录、无控制台：代理根本没被加载
     (UnityPlayer 导入 VERSION.dll)                                              ← 装错目录 / 被 AV 隔离 / KnownDLLs / SAC / 内核反作弊
2    Bootstrap 日志            控制台出现 MelonLoader v0.7.2 横幅              只有 [MelonLoader.Bootstrap] 几行 → 卡在 .NET
3    hostfxr                   HostFXR Path: …（debug_mode 才打）              Downloading the .NET Runtime installer → Failed to initialize a .NET domain
                                                                                 = get_hostfxr_path 失败（无 .NET 6 / DOTNET_ROOT 被 TapTap 清掉）
4    Il2CppAssemblyGenerator    Assembly is up to date / Interop Generation Complete   Executing Cpp2IL 卡住 = 在为该客户端重新生成（1–3 分钟正常）
5    Mods                      Melon Assembly loaded + SHA256                    'xxx' is incompatible: only compatible with Games… = MelonGame 精确匹配失败
6    模组 OnInitialize          心动小镇工具箱 已就绪 — 18 个模块             红色异常 = 类型/方法找不到（客户端版本不同）
```

ML 源码依据（`MelonLoader.Bootstrap/RuntimeHandlers/Il2Cpp/`）：`Core.cs` → `LoaderConfig.Initialize()` 读 `<游戏目录>\UserData\Loader.cfg`（TOML，Tomlet）→ `Il2CppHandler.InitializeManaged()` → `Dotnet.LoadHostfxr()`（`Loader.HostFXRPathOverride` 优先，否则 `get_hostfxr_path`）→ `hostfxr_initialize_for_runtime_config(MelonLoader\net6\MelonLoader.runtimeconfig.json)` → `hostfxr_get_runtime_delegate(hdt_load_assembly_and_get_function_pointer)` → 加载 `MelonLoader.NativeHost.dll` 的 `NativeEntryPoint.NativeEntry`。`LogsConfig.Initialize()` 在读配置阶段就建 `MelonLoader\Logs`，所以「目录不存在」只能是代理没加载。

## 二、.NET 6 运行时：四个坑串成一条线

1. ML 0.7.2 要 `Microsoft.NETCore.App` 6.x（`MelonLoader.runtimeconfig.json`: 6.0.0 + `rollForward LatestMinor`，9.0/10.0 不认）。机器只有 .NET 9/10 → Bootstrap 自己去下安装器。
2. 它的安装器要管理员权限；用 winget 装官方 `dotnet-runtime-6.0.36-win-x64.exe` 直接 0xC0000005（3221225477）崩掉（Themis 环境下）→ 改走免管理员路线：官方 `dotnet-install.ps1` 装到 `%USERPROFILE%\.dotnet`，再用目录联接把 9.0/10.0 挂进去，不影响其他程序；设用户级 `DOTNET_ROOT`。
3. hostfxr 能找到了但 `Failed to initialize a .NET domain`：解压完立刻硬重启，NTFS 分配了大小没刷数据 → 228 个文件里 126 个全 0x00（`Microsoft.NETCore.App.runtimeconfig.json` 159 字节全零，hostfxr 报「A JSON parsing exception occurred… The document is empty」）。修法：重下 zip 逐个 SHA-256 比对覆盖。装完运行时不要马上重启。
4. `DOTNET_ROOT` 对游戏进程无效：TapTap 拉起 `xdt.exe` 时剥掉环境变量（读游戏进程 PEB 确认过，连句柄都被 Themis 保护）。可靠路径 = `UserData\Loader.cfg`：
   ```toml
   [loader]
   hostfxr_path_override = 'D:\TapTap\PC Games\Heartopia\dotnet\host\fxr\6.0.36\hostfxr.dll'
   ```
   （TOML 字面串）。`Loader.cfg` 相对游戏目录（`Path.GetDirectoryName(Environment.ProcessPath)`），ML 启动后会重写成完整默认配置并保留这一行。

📌 hostfxr 从自己所在位置推 dotnet root（`host\fxr\<ver>\..\..`），所以便携布局放在 `游戏目录\dotnet\` 下就能找到 `shared\Microsoft.NETCore.App\6.0.36`；不需要注册表、不需要环境变量。「自包含（`includedFrameworks`）」路线走不通：`hostfxr_initialize_for_runtime_config` 对自包含组件报 `0x80008093 Initialization for self-contained components is not supported`。

## 三、预检工具：不进游戏验证运行时（`_analysis/tools/hostfxr_test.c`）

```c
// 复现 MelonLoader.Bootstrap/RuntimeHandlers/Il2Cpp/Dotnet.cs 的三步：
init = GetProcAddress(h, "hostfxr_initialize_for_runtime_config");  st = init(runtimeconfig, NULL, &ctx);
getdel = GetProcAddress(h, "hostfxr_get_runtime_delegate");        st = getdel(ctx, 5 /*hdt_load_assembly_and_get_function_pointer*/, &fn);
st = fn(nativeHostPath, L"MelonLoader.NativeHost.NativeEntryPoint, MelonLoader.NativeHost", L"NativeEntry", (void*)-1, NULL, &ptr);
// 三步都 status=0x00000000 就说明这份 hostfxr + 运行时 + runtimeconfig 在游戏外能用；清空 DOTNET_ROOT 跑才算数。
// 编译：clang -O2 -municode -o hostfxr_test.exe hostfxr_test.c    （llvm-mingw 在 WinGet 包里）
hostfxr_test.exe <游戏>\dotnet\host\fxr\6.0.36\hostfxr.dll <游戏>\MelonLoader\net6\MelonLoader.runtimeconfig.json <游戏>\MelonLoader\net6\MelonLoader.NativeHost.dll
```

## 四、MelonGame 精确匹配坑

```
ML 0.7.2 MelonGameAttribute.IsCompatible(developer, gameName) = Universal || Developer==developer && Name==gameName（区分大小写、精确）。
游戏名来自 xdt_Data\app.info 第二行：本机 = 心动小镇；不同地区/版本客户端可能是 Heartopia。原版写 [MelonGame("xd","Heartopia")] 在本机直接被判不兼容。
模组只认本游戏的 UI 路径，改成通用声明 [MelonGame]（Developer/Name 空 → Universal=true）最稳。
```

## 五、另一台机器「进游戏没菜单」的定位过程（可复用）

```
诊断脚本 v3 各节 → 结论：
  A 进程路径/模块     xdt.exe 路径 = D:\TapTap\PC Games\45213\xdt.exe（命令行 … from=launcher）
                      VERSION.dll ← C:\WINDOWS\SYSTEM32\VERSION.dll   ← 决定性证据：代理不在 exe 目录，Windows 用了系统版
  B KnownDLLs         37 项，无 version.dll（26200 与 26300 两个 Insider 构建都一样）
  C UnityPlayer 导入  VERSION.dll / WINHTTP.dll / WINMM.dll 都在（代理机制可用）
  D LoadLibraryEx      version.dll / hostfxr / MelonLoader.dll 都能加载；Smart App Control 状态 0（VerifiedAndReputablePolicyState）
  E AV/反作弊          Defender 无相关检测；ACE-* 驱动是腾讯别的游戏的且 Stopped；Themis 用户态
  F 重定向             无 .local / .manifest
  H 日志               MelonLoader\Logs 不存在 → 第 1 级就没发生
  错误码字典：577 = 代码完整性策略拦未签名 DLL（SAC/WDAC）；126 = 依赖缺失；5 = 拒绝访问
修法：install.cmd -GameDir "D:\TapTap\PC Games\45213"。安装器改为优先取正在运行的 xdt.exe 目录、扫 PC Games\*\xdt.exe、多候选列表让用户选、记住上次选择。
```

诊断脚本能读进程路径/模块是因为 xdt.exe 当时没被完全保护（`Get-Process xdt | % Path` 与 `.Modules` 在那台机器可读；本机 OpenProcess 被拒，读取 PEB 环境块也要 fallback）。两种情况都做了容错。

## 六、其它坑（按踩到的顺序）

```
• 游戏运行时 Mods\*.dll 被锁，部署要么等解锁（后台轮询复制），要么让用户先关游戏。
• Il2CppAssemblyGenerator\Config.cfg 存 GameAssemblyHash（SHA-512）；相同 → Assembly is up to date，离线可用；不同 → 重新生成
  （Cpp2IL + UnityDependencies 已随包，RemoteAPI "Game Not Found" 是正常的）。
• Cpp2IL 2022.0.7 的参数是 --exe-name xdt（不带 .exe，它自己加）--output-as dummydll --skip-analysis；
  ML 内置的是 2022.1.0-pre-release.21（--output-as dummydll --use-processor attributeanalyzer attributeinjector）。
• ilspycmd 最新版要新 SDK；用 8.2.0.7535 + DOTNET_ROLL_FORWARD=Major 跑在 .NET 9/10 宿主上。Cpp2IL 同理。
• 从 GBK 控制台看 UTF-8 日志会是「蹇冨姩灏忛晣」这种乱码，那是显示问题，文件本身是对的。
```

🧠 **通用规则**：遇到「进游戏什么都没发生」先看 `MelonLoader\Logs` 目录是否存在，再读游戏进程的模块列表里 `VERSION.dll` 的路径 —— 两个事实定 90% 的注入问题，比看安装器输出有用得多。
