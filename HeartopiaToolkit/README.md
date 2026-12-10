# HeartopiaToolkit

心动小镇（Heartopia / `xdt.exe`，Unity 2020.3.13f1，IL2CPP，metadata v27）的 MelonLoader 0.7.2 模组。
功能与 WEALLSKID Mod Menu 3.0 等价，但结构重写：`Core`（内核）/ `UI`（菜单）/ `Patches`（Harmony）/ `Data`（坐标）/ `Features`（功能）/ `Fishing`（钓鱼）。

## 安装
1. 游戏目录已安装官方 MelonLoader 0.7.2（`version.dll` + `MelonLoader\`，见 `_analysis` 中的哈希核对）。
2. **.NET 6 运行时**：MelonLoader 0.7.x 自己的安装器需要管理员权限且在这台机器上会崩（0xC0000005）。
   本机采用的是免管理员方案：官方 `dotnet-install.ps1` 装到 `%USERPROFILE%\.dotnet`（6.0.36，并用目录联接把 9.0/10.0 也挂进来，
   不影响其他 .NET 程序），然后在 `UserData\Loader.cfg` 里写 `hostfxr_path_override` 指向那边的 `host\fxr\6.0.36\hostfxr.dll`。
   （TapTap 拉起游戏时会清掉环境变量，所以 `DOTNET_ROOT` 对游戏进程无效，只能走 ML 自己的 override。）
3. **启动一次游戏**，MelonLoader 会生成 `MelonLoader\Il2CppAssemblies\*.dll`（编译所需），然后退出游戏。
4. 编译并部署：`.\build.ps1`（默认游戏目录 `D:\TapTap\PC Games\Heartopia`）。
5. 启动游戏，`F12` 开关菜单。

只想检查代码能否编译（无需启动游戏）：`.\build.ps1 -CheckOnly`（用 Cpp2IL 的 dummy DLL）。

## 热键（可在 Keybinds 页改）
| 键 | 功能 |
|---|---|
| F12 | 开关菜单 |
| 小键盘 5 | 开关雷达 / ESP |
| N | NoClip 飞行（WASD 移动，Space/Ctrl 升降，Shift 加速） |
| M / = / − | 手动变速 开关 / 加 / 减 |
| F10 | 自动钓鱼 |
| F9 | 资源农场 |
| F7 | 自动雪雕 |

## 功能一览（12 个标签页）
Automation（采浆果/蘑菇、传送延迟、变速、隐藏 UI、NoClip、手动变速、自动修理、自动吃东西）、Auto Cook（自动点烹饪 + 巡逻路线）、
Resource（岩石/矿/树/稀有树/苹果树/橙树 自动采集 + 冷却）、Fishing（自动钓鱼状态机 + 74 钓点农场）、Build（家具摆放碰撞绕过）、
Teleport（自定义点 / 坐标 / NPC 传送）、ESP（浆果/蘑菇/气泡/昆虫/陨石 标记 + 连线）、Bubble（自动收集气泡）、Snow（自动雪雕）、
Keybinds、Bulk（批量添加）、Auto Draw（把图片画到画布）。

## 配置
`<游戏目录>\UserData\HeartopiaToolkit.json`（热键、速度、各功能参数）。

## 卸载
删除 `<游戏目录>\Mods\HeartopiaToolkit.dll`；要完全移除加载器再删除 `version.dll` 与 `MelonLoader\` 文件夹。
