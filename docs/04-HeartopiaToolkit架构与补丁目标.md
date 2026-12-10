# HeartopiaToolkit v1.0：架构、补丁目标、部署包与排障

> 目标：不抄原版二进制，用它的逻辑 + 当前客户端 dmp 重写一套功能等价、结构干净、全中文界面的 MelonLoader 模组，并打包成在无开发环境的机器上一键部署。
> 结果：HeartopiaToolkit v1.0 —— 39 个文件 / 9,200 行 C#，18 个模块 12 个标签页，Core / UI / Patches / Features / Fishing 分层，双模式编译（真互操作程序集 + Cpp2IL dummy）均 0 错误 0 警告；离线部署包 80.7 MB（MelonLoader + 预生成互操作 + 便携 .NET 6 + 模组 + 安装/卸载/诊断脚本），本机与另一台机器跑通。

一句话方法论：把 7,897 行的上帝类拆成「内核（Kernel / Feature / Settings / Player / Teleport / InputSim / UiClick）+ UI 层 + 补丁层 + 每个功能一个类」，四个子任务并行移植、我写内核和集成；游戏自有类型不直接引用，全部反射按 `"Il2Cpp"+原名` 找；所有能在游戏外验证的（运行时、安装、解压、互操作编译）都工具化地验，不靠进游戏猜。契约见 [`HeartopiaToolkit/CONTRACT.md`](../HeartopiaToolkit/CONTRACT.md)，中文化术语表见 [`HeartopiaToolkit/L10N.md`](../HeartopiaToolkit/L10N.md)。

## 一、架构（`HeartopiaToolkit/`）

```
Toolkit.cs            MelonMod 入口：注册 18 个模块 → 集中分发热键（Hotkeys.Bound）→ Patcher.ApplyAll → 每帧：
                      Hotkeys.Tick → 菜单开关 → Teleport.Tick/TickHold → 各功能 OnUpdate → ApplyTimeScale → OnLateUpdate
Core/Kernel.cs         静态中枢；Feature 基类（OwnTab 注册标签页、Enabled 触发 OnEnable/OnDisable、TimeScale 优先级 烹饪3 > 采集2 > 手动1）；
                      Settings（System.Text.Json → UserData\HeartopiaToolkit.json，延迟 1.5s 合并写）
Core/Player.cs        按 LocalPlayer / Player(Clone) / p_player(Clone) / p_player_skeleton(Clone) 等名字找玩家根；CharacterController self→parent→child
Core/Teleport.cs      OverridePosition + 10 帧钉位（补丁层配合）+ 碰撞体禁用/恢复 + FindGround（射线/球体投射）+ Hold/ReleaseHold
Core/InputSim.cs      伪造输入的静态标志（F / WASD / 鼠标），补丁层读取；ClearFishing / ClearFarm 分开清，别互相踩
Core/UiClick.cs       Find / ClickButtonIfExists / SimulatePointerClick / ExecutePointer* / 按名字找 GameObject & Image / 背包滚动 / PostKeyToGame(VK)
Core/Hotkeys.cs       Begin(action) → Tick → Poll → Toolkit 统一 RaiseBound；KeyName 把 Keypad5 / 左Shift / 空格 等翻成中文
Core/Compat.cs        Raycast / SphereCast / TextMesh 的包装（dummy 与真程序集签名不同，差异用 #if DUMMY 隔离）
Core/ItemScanner.cs   Image.set_sprite 被动收集 ui_item_normal_p_* 图标 → 格子 Transform（批量添加 / 自动进食用）
UI/Menu.cs Widgets.cs Theme.cs   侧栏 12 页 + 可滚动内容 + 常驻小横幅；悬停时禁用游戏 EventSystem 输入模块；微软雅黑动态字体；
                      RoundedRect 用 R8G8B8A8_UNorm 纹理缓存
Patches/Patches.cs    属性驱动的 Unity 补丁（PatchAll）+ 反射找 Il2CppXDT.Physics.* 打游戏类型补丁（30 次 × 2s 重试后安静放弃）
Features/              自动化页(两栏) / 采集 + AutoFarmData / 资源采集 / 烹饪 + 巡逻 / 修理 / 进食 / 气泡 / 雪雕 / 传送 / 雷达 / 建造绕过 /
                      批量 / 绘画 / 穿墙 / 变速 / 隐藏UI / 按键页
Fishing/               AutoFish 状态机（StateName 中文映射）/ FishFarm 74 钓点 / FishingFeature
Compat/                Il2CppShim.cs + UiStubs.cs（仅 DUMMY 模式）
Data/GameData.cs       NPC 坐标等
```

## 二、补丁目标与功能特征码（客户端更新后按这张表核对）

```
Harmony（Unity 引擎，属性驱动）
  CharacterController.Move         Prefix：Teleport.OverrideActive 时 motion=0 并跳过原函数
  Transform.set_position          Prefix：覆写期间把名字含 p_player_skeleton / LocalPlayer 的 transform 坐标改成 OverridePosition
  Input.GetKey/GetKeyDown/GetKeyUp(KeyCode & string) / GetAxisRaw / GetAxis / get_mousePosition / GetMouseButton(Up/Down)
                                  Postfix/Prefix 读 InputSim：F=102 W=119 A=97 S=115 D=100；轴名 horizontal/vertical
  Image.set_sprite                Postfix → ItemScanner.ObserveImage（名字含 ui_item_normal 的图标 + Image 父的父 = 格子）
游戏类型（反射，Il2Cpp 前缀）
  Il2CppXDT.Physics.XDCharacterController.Move / MoveReturnStatus            Prefix：覆写期间跳过
  Il2CppXDT.Physics.PhysicsManager.MoveCharacterController / SimpleMoveCharacterController   同上
  Il2CppXDT.Physics.PhysicsManager.OverlapBoxNonAlloc / OverlapSphereNonAlloc（全部重载）  Prefix：BuildBypassFeature.Active 时 __result=0
  程序集：MelonLoader\Il2CppAssemblies\Il2CppPhysicsManager.dll（找不到时 Assembly.LoadFrom，两种名字都试）
功能数据（原版作者 2026-03 手标，游戏改图就偏）
  蓝莓 72 / 树莓 17 / 黑松露 7 / 普通蘑菇 15 / 平菇 18 / 香菇 17 / 牛肝菌 18 / 岩石 20 / 矿石 20 / 树 17 / 稀有树 5 / 苹果树 16 / 橙树 16 / 钓点 74 / NPC 14
  冷却：浆果/蘑菇 125s，资源 300/600s（按类型）；采集 0.15s 轮询、6 次/4s 超时；资源 F 键 3s（延迟 0.5s）
热键（Settings.Keybinds，可改）：F12 菜单 · 小键盘5 雷达 · N 穿墙 · M/=/- 变速 · F10 钓鱼 · F9 资源 · F7 雪雕
```

## 三、运行时实测修掉的 bug

```
日志特征：资源采集「已到达！将按 F 键 3s」后连续 8 条「按钮点击失败: Object reference not set」
根因    ：移植时多加了 RaycastResult hit = default(RaycastResult); hit.gameObject = … —— 互操作里 RaycastResult 是引用类型，default = null。
          雪堆 DirectClickSnowWidget 和钓鱼 MakePointerData 里有同样的三处。原版 WEALLSKID 根本没设 pointerCurrentRaycast。
修法    ：删掉这几行；失败日志限频 2s 一条（不再每轮刷 8 条）。
日志特征：控制台 13,952 行 Could not load type 'UnityEngine.UIElements.UxmlFactory`2' + AccessTools.TypeByName: Could not find type named XDT.Physics.PhysicsManager
根因    ：AccessTools.TypeByName 枚举全部程序集类型（互操作 DLL 的泛型类型加载就炸），且类型实际叫 Il2CppXDT.Physics.*。
修法    ：FindGameType 按 "Il2Cpp"+原名 在已加载程序集 GetType()，不打全表；重试上限 30 次。
日志特征：侧栏图标压在文字上（截图）
根因    ：原版图标块 x=10 宽 34、文字从 x=20 画；重排后文字从 x=52 开始。
其他    ：MelonGame 精确匹配 → 通用声明；Ellipsis 字符在 GBK 控制台乱码 → 日志用 ASCII "..."；
          AutoDraw 的 StatusColor 按关键字配色，翻译 Status 后关键字要同步换成中文（出错/找不到 → 红，完成/已加载 → 绿）。
```

## 四、双模式编译与验证流程

```powershell
# 真程序集（需要游戏至少用 MelonLoader 启动一次生成 Il2CppAssemblies）
.\build.ps1                      # dotnet build -c Release + 复制到 <游戏>\Mods\；游戏运行时 DLL 被锁会失败，关游戏再跑
# 无游戏时的语法/语义检查（Cpp2IL dummy DLL；IMGUI 层被裁剪 → UI\Widgets.cs / Menu.cs 用 Compat\UiStubs.cs 替身）
.\build.ps1 -CheckOnly           # = dotnet build -p:UseDummyReferences=true（定义 DUMMY；引用 _analysis\cpp2il\*.dll，排除 mscorlib 与 UnityHelper.dll）
# csproj 要点：net6.0 / LangVersion 11 / AllowUnsafeBlocks / GenerateAssemblyInfo=false（AssemblyInfo 自己写 MelonInfo + MelonGame）
#             引用 <游戏>\MelonLoader\net6\*.dll + <游戏>\MelonLoader\Il2CppAssemblies\*.dll，Exclude UnityHelper.dll（CS0433）
```

## 五、离线部署包（`dist/`，由 `build-package.ps1` 组装）

```
payload\version.dll               MelonLoader 0.7.2 官方代理（SHA-256 8F329F10…）
payload\MelonLoader\              本体 + Dependencies（Cpp2IL 15 MB / UnityDependencies / Il2CppInterop）+ 针对打包客户端预生成的 Il2CppAssemblies（174 个 DLL，81 MB）
                                  Config.cfg 带 GameAssemblyHash：同版本客户端 → Assembly is up to date，首次启动不用联网
payload\dotnet\                   便携 .NET 6.0.36（dotnet.exe + host\fxr\6.0.36 + shared\Microsoft.NETCore.App\6.0.36，69 MB）
payload\Mods\HeartopiaToolkit.dll
deploy.ps1 / install.cmd          PS 5.1 兼容、免管理员：找游戏目录（运行中 xdt.exe 路径 > 上次记录 > PC Games\*\xdt.exe > 全盘 5 层 > 手输；多候选列表选）
                                  → 校验 xdt.exe / GameAssembly.dll / global-metadata.dat → 比对 GameAssembly SHA-512 → 复制
                                  → 写 Loader.cfg hostfxr_path_override（幂等替换该行）→ 旧 WEALLSKID DLL 改名 .bak
uninstall.ps1 / uninstall.cmd     只删自己写入的 6 项
diagnose.ps1 / 诊断.cmd           A 进程路径 + 模块 / B KnownDLLs / C UnityPlayer 导入 / D LoadLibraryEx 错误码 + SAC / E AV + 驱动 / F .local /
                                  G 文件 + Unity 版本 / H 日志 → 诊断结果_*.txt
验证    ：假游戏目录（空 xdt.exe + 真 GameAssembly.dll）上 PS 5.1 跑 装 → 再装 → 卸载；解压后再装一次；hostfxr_test 对部署后路径三步 status=0；zip 条目名用 / 重打
```

🧠 **教训**：给别人的包一定要带「诊断脚本」而不是「说明文档」—— 这次真正定位问题的是诊断文件里的一行 `VERSION.dll <- C:\WINDOWS\SYSTEM32\VERSION.dll`，而不是用户描述的「没菜单」。安装器永远优先相信正在运行的进程路径，其次才是目录名。
