# xindongxiaozhen — 心动小镇（Heartopia）IL2CPP 逆向 / MelonLoader 模组 / 离线部署

> 对象：TapTap PC 版《心动小镇》`xdt.exe`（开发商标 `xd`，Unity 2020.3.13f1，IL2CPP，metadata v27，用户态 Themis 3.8.0.2）。
> 起点是一份二次分发的 WEALLSKID Mod Menu 3.0 和一份 3.29 GB 的运行时 dump（`xxx.dmp`，不入库）。
> 产出是一套功能等价、结构重写、全中文界面的 MelonLoader 0.7.2 模组 **HeartopiaToolkit v1.0**，以及一个在无开发环境机器上一键部署的离线包。
> 全部研究笔记同步在 Notion「心动小镇」页（4 篇子页）。

## 一、项目分析（一句话版）

| 维度 | 结论 |
|---|---|
| 原版 WEALLSKID 3.0 | 未混淆 .NET 6 模组，7,897 行上帝类 + 钓鱼/绘画子系统 + 15 个 Harmony 补丁；无联网/持久化/凭据访问；启动器 DRM 在 IL 级已被架空；「鼠标逐点绘制」协程是 26 字节空壳，发布版从未工作 |
| 客户端 | 无壳标准 IL2CPP；磁盘上的 `global-metadata.dat` 明文；游戏有自研物理层 `XDT.Physics`（原版没处理）；UI 对象路径/prefab 名全部从 dmp 字节扫描验证 |
| 加载器 | MelonLoader 0.7.2 的难点全在 .NET 6 运行时与注入链：自带安装器要管理员且在本机崩、TapTap 清环境变量、`MelonGame` 精确匹配游戏名；另一台机器「没菜单」是装进了非 TapTap 实际运行的目录（数字 ID 目录 `45213`） |
| 自研模组 | 39 文件 / 9,200 行 C#，18 模块 12 标签页，双模式编译（真互操作 / Cpp2IL dummy）均 0 错误 0 警告；真机验证并修掉 RaycastResult NRE、AccessTools 全表枚举刷屏、侧栏重叠、GBK 控制台乱码 |
| 部署 | 80.7 MB 离线包：ML 本体 + 预生成互操作程序集 + 便携 .NET 6.0.36 + 模组 + 安装/卸载/诊断脚本；PS 5.1 免管理员；本机与另一台机器跑通 |

详细文档：
1. [`docs/00-WEALLSKID_Mod_Menu_3.0_分析报告.md`](docs/00-WEALLSKID_Mod_Menu_3.0_分析报告.md) — 原版二进制静态分析
2. [`docs/02-客户端逆向-dmp元数据与特征码.md`](docs/02-客户端逆向-dmp元数据与特征码.md) — dmp 解元数据 v27、XDT.Physics、UI/prefab 特征码、互操作怪癖
3. [`docs/03-MelonLoader落地与排障.md`](docs/03-MelonLoader落地与排障.md) — 启动链、.NET 6 四坑、注入排障决策表
4. [`docs/04-HeartopiaToolkit架构与补丁目标.md`](docs/04-HeartopiaToolkit架构与补丁目标.md) — 分层架构、补丁目标表、数据、运行时 bug
5. [`docs/05-经验与坑.md`](docs/05-经验与坑.md) — PowerShell / zip / 编码 / 工具链 / 工作流

## 二、特征码速查（客户端更新后先对这张表）

```
                          构建A（2026-12-06）                       构建B（2026-09-23）
app.info                 xd / 心动小镇                              xd / 心动小镇
Unity                    2020.3.13f1 (XD 1.1.1062b)                2020.3.13f1
xdt.exe                  681,912 B                                  681,912 B
UnityPlayer.dll          28,734,392 B  2020.3.13.10994487          28,724,152 B
GameAssembly.dll         52,976,568 B                               52,892,600 B
  SHA-512                F34F189009153CA7…                          D010C5B4B6AE3CEC…
global-metadata.dat      12,227,192 B  magic AF 1B B1 FA  v27       12,122,476 B
GameAssembly 节          .text .il2cpp .rdata .data .pdata .reloc
Cpp2IL                   codereg 0x182B101E0  metareg 0x182B13660

原版模组  HeartopiaWEALLUNKNOWCHEATS.dll  224,768 B
          SHA-256 644671BC8C87CBFA6AE2CA35E488178D0AF4CEB7FE4A9CDB2DDA6659B81293C1
          PE32 0x014C / CLR / netcoreapp6.0 / MelonInfo "Heartopia WEALLSKID" 3.0 / MelonGame("xd","Heartopia")
          IL：OnGUI 入口 ldc.i4.1; stsfld _isValidSession；关闭按钮 call Event.get_type; pop; ldc.i4.0
MelonLoader.x64.zip 官方 v0.7.2  17,710,480 B  SHA-256 5CEDB66DC5595DE1…07C9A1F7
自研模组  HeartopiaToolkit.dll  [MelonGame] 通用声明  SHA-256 见 Git 历史 / 发布页

游戏类型（互操作名 = Il2Cpp 前缀）
  Il2CppXDT.Physics.PhysicsManager   OverlapBoxNonAlloc / OverlapSphereNonAlloc（家具绕过）  MoveCharacterController / SimpleMoveCharacterController
  Il2CppXDT.Physics.XDCharacterController   Move / MoveReturnStatus
UI 路径根  GameApp/startup_root(Clone)/XDUIRoot   玩家 p_player_skeleton(Clone)
prefab    p_bubble_bubble_1..28  p_insect_insect<id>  p_rock_meteorite_1..6  p_vfx_fishing_struggling_01..04_H  ui_item_normal_p_*
不存在    p_ore / p_apple / p_mushroom / oyster / pennybun / quick_action@btn（只能靠坐标）
toast     "Tool durability depleted"  "No available throwing position"   按钮 "Use" / "Eat"
```

## 三、目录

```
HeartopiaToolkit/            模组源码（net6.0，MelonLoader 0.7.2，Il2CppInterop 1.5.1）
  Core/  UI/  Patches/  Features/  Fishing/  Data/  Compat/   CONTRACT.md  L10N.md  build.ps1  install_dotnet6_user.ps1
_analysis/                   逆向产物
  dump_scan.py dump_meta.py dump_names.py   从 xxx.dmp 解 minidump / Il2CPP metadata v27 / 名字扫描
  dump_index.json             模块与内存段索引
  re/il2cpp_types.txt         148 images / 14,780 typedefs / 105,062 methods（按程序集分组）
  re/string_literals.txt  re/dump_name_hits.txt  re/ui_strings.txt  re/images.txt
  il/HeartopiaWEALLUNKNOWCHEATS.il   原版 IL 反汇编（DRM/空壳证据）
  decompiled/                 原版 ILSpy 反编译（仅供分析）
  tools/hostfxr_test.c        复现 MelonLoader 启动器三步调用的预检程序
dist/HeartopiaToolkit_部署包/  部署脚本：deploy.ps1 install.cmd uninstall.* diagnose.ps1 诊断.cmd 使用说明.txt
dist/build-package.ps1        从游戏目录 + 便携运行时重新组装 80 MB 离线包
docs/                         分析与经验文档
xxx.dmp                       不入库（3.29 GB）
```

## 四、构建与部署

```powershell
# 真程序集构建（游戏至少用 MelonLoader 启动过一次，已生成 MelonLoader\Il2CppAssemblies）
cd HeartopiaToolkit; .\build.ps1                      # 编译 + 复制到 <游戏>\Mods\
.\build.ps1 -CheckOnly                                # 无游戏时用 Cpp2IL dummy DLL 做编译检查

# 离线部署到另一台机器：解压 dist 包，双击 install.cmd（或 install.cmd -GameDir "D:\TapTap\PC Games\45213"）
# 进游戏没菜单 → 双击 诊断.cmd，把 诊断结果_*.txt 发出来
```

热键：F12 菜单 · 小键盘5 雷达 · N 穿墙飞行 · M / = / − 变速 · F10 自动钓鱼 · F9 资源采集 · F7 雪雕（均可改）。

## 五、重要事实（省得再踩）

- TapTap 启动器实际运行的游戏目录通常是 **数字 ID 目录**（`PC Games\45213`），不是 `PC Games\Heartopia`。装错目录 = 没有任何反应。确认法：任务管理器 → 详细信息 → 右键 `xdt.exe` → 打开文件位置；或看进程模块里 `VERSION.dll` 是否来自游戏目录。
- `MelonLoader\Logs` 目录不存在 ⇒ `version.dll` 根本没被加载（引导层一进进程就建它）。
- MelonLoader 0.7.2 需要 **.NET 6**（9/10 不认）；TapTap 清环境变量，`DOTNET_ROOT` 无效；可靠路径是 `UserData\Loader.cfg` 的 `hostfxr_path_override` 指向便携运行时。
- `[MelonGame("xd","心动小镇")]` 是精确匹配，客户端产品名可能是 `Heartopia`；用通用 `[MelonGame]`。
- Il2CppInterop 把游戏命名空间加了 `Il2Cpp` 前缀（`Il2CppXDT.Physics.*`、`Il2CppTMPro`）；`RaycastResult` 是引用类型；不要用 `AccessTools.TypeByName` 找游戏类型。
- 装完运行时不要立刻硬重启（NTFS 没刷数据 → 全零文件）。

## 六、声明

注入 + 变速 + 传送类工具，游戏有 Themis 反作弊，封号风险由使用者自担。仓库只含源码、分析文本与脚本；不含游戏文件、dmp、原版二进制与第三方运行时。
