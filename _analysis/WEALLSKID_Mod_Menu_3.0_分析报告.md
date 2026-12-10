# WEALLSKID Mod Menu 3.0 — 静态分析报告

> 分析对象：`D:\project\xindongxiaozhen\WEALLSKID Mod Menu_3.0\`
> 分析方式：纯静态（PE/CLR 头解析、.NET 反编译 + IL 核对、ZIP 清单与哈希比对）。**未运行任何样本。**
> 反编译产物：`_analysis\decompiled\`（ilspycmd 8.2 输出的 C# 工程）、`_analysis\il\`（IL 反汇编）、`_analysis\melonloader_zip\`（MelonLoader 解包）

---

## 1. 包结构

| 文件 | 大小 | SHA-256 | 说明 |
|---|---|---|---|
| `WEALLSKID Mod Menu\HeartopiaWEALLUNKNOWCHEATS.dll` | 224,768 B | `644671BC…B81293C1` | 作弊主体，.NET 6 程序集（MelonMod） |
| `WEALLSKID Mod Menu\MelonLoader.x64.zip` | 17,710,480 B | `5CEDB66D…07C9A1F7` | **与 GitHub 官方 MelonLoader v0.7.2 发行包完全一致**（大小 + SHA-256 均匹配 [官方 release 资产](https://github.com/LavaGang/MelonLoader/releases/tag/v0.7.2)） |
| `README.txt`（两份） | 64 B | — | 仅两行：`TG秋月资源分享社：@qiuyuezt` / `秋月社区：www.qiuyw.cn`（二次分发渠道广告） |

MelonLoader 包内 `version.dll`（0.7.2.0，MelonLoader.Bootstrap）、`MelonLoader.dll`（0.7.2+e1ad3a0）、`Il2Cpp.dll`、`Il2CppAssemblyGenerator.dll` 版本信息一致，均未签名（官方也不签名）。**加载器本身未被篡改。**

## 2. 身份信息（来自 AssemblyInfo / MelonInfo）

```
[assembly: MelonInfo(typeof(HeartopiaComplete), "Heartopia WEALLSKID", "3.0", "WEALLSKID", null)]
[assembly: MelonGame("xd", "Heartopia")]
TargetFramework: netcoreapp6.0   LangVersion: 11   AllowUnsafeBlocks: true
AssemblyVersion: 0.0.0.0（未维护）
```

- 目标游戏：**Heartopia（心动小镇）**，Unity IL2CPP，开发者标识 `xd`。
- 代码**未混淆**：类名、方法名、字段名、字符串全部明文，ILSpy 可完整还原为约 500 KB 可编译风格 C#。
- 整体规模：`HeartopiaComplete.cs` 7,897 行（主类，IMGUI 菜单 + 大部分逻辑）、`AutoDrawLogic.cs` 1,661 行、`AutoFishLogic.cs` 1,171 行、`AutoFishUI.cs`、`AutoFishFarm.cs`、15 个 Harmony 补丁类。
- 依赖：MelonLoader、0Harmony、UnityEngine.* 模块、Il2CppInterop.Runtime、Il2Cppmscorlib。

## 3. 功能清单（按菜单 12 个标签）

`menuTabs`：Automation / Auto Cook / Resource / Fishing / Build / Teleport / ESP / Bubble / Snow / Keybinds / Bulk / Auto Draw。

| 标签 | 功能 | 实现要点 |
|---|---|---|
| **Automation** | 自动采集（蓝莓、树莓、5 种蘑菇）、传送延迟、游戏速度 x1–x10、"Hide UI/Char (Bypass)"、**NoClip 飞行**（WASD+Space/Ctrl，Shift ×2.5）、手动变速、**自动修理**（耐久耗尽→开背包→用修理包）、**自动吃东西**（能量阈值 5–50） | 采集靠固定坐标表（`blueberryPositions` 等）+ 传送 + 点击交互按钮；能量值直接读 UI 文本 `energy_progress@txt` |
| **Auto Cook** | 每 0.5 s 轮询点击 `CookPanel/confirm@swapbtn`、交互按钮、危险烹饪按钮、关闭对话框 | `workPaths[4]` → `Button.onClick.Invoke()` |
| **Resource** | 资源农场：岩石(20)/矿石(20)/树(17)/稀有树(5)/苹果树(16)/橙树(16) 固定坐标；传送→模拟按住 F→冷却(300/600 s)→下一处；"Furniture Placement Bypass" | `TeleportTo()` + `SimulateFKeyHeld` + Harmony 补丁 |
| **Fishing** | 自动钓鱼（扫描鱼影→对准→甩竿→检测咬钩→收线）+ **FishFarm**（74 个钓点自动巡游） | 详见 §4.3 |
| **Build** | 家具摆放碰撞绕过 | Harmony Prefix 置空 `XDT.Physics.PhysicsManager.OverlapBoxNonAlloc / OverlapSphereNonAlloc` 返回 0 |
| **Teleport** | 自定义传送点（保存/前往/删除）、14 个 NPC 坐标一键传送 | `TeleportTo()` |
| **ESP** | 雷达/透视：蓝莓、树莓、蘑菇(5 类)、气泡、昆虫、陨石（`p_rock_meteorite*`）、ESP 连线；热键 `Keypad5 (261)` | `FindObjectsOfType<GameObject>()` 按名字过滤，自建 Material 画方块标记 |
| **Bubble** | 自动收集气泡（`p_bubble_bubble_*`），自动开启 NoClip | 每 0.5 s 扫描，顺序传送 |
| **Snow** | 自动雪雕小游戏（`SnowSculptureButtonWidget` 亮灯即点），热键 F7 | 直接派发 Pointer 事件 |
| **Keybinds** | 改键：NoClip 切换、手动速度 +/−/切换 | 默认 N / − / = / M |
| **Bulk** | 批量"添加"物品：扫描背包 `ui_item_normal*` 图标，对每个格子的 `Root/add@w` **连点 200 次** | `ExecuteEvents.Execute<IPointerClickHandler>` |
| **Auto Draw** | 从本地磁盘加载 PNG/JPG，写进游戏绘画画布（直接写 Texture2D / Blit 到 RenderTexture），或用**真实鼠标点击**逐点"手绘" | `user32!SetCursorPos + mouse_event`；还会把画布/Lua 桥接 API dump 到桌面 |

固定热键：`Insert (277)` 开关菜单；`F10` 自动钓鱼；`F9` 资源农场；`F7` 雪雕；`Keypad5` 雷达。

## 4. 技术机制

### 4.1 Harmony 补丁（`new Harmony("HeartopiaWEALLUNKNOWCHEATS").PatchAll()`）
- `CharacterController.Move` Prefix：传送期间 `motion = 0` 并跳过原函数。
- `Transform.set_position` Prefix：传送期间把名为 `p_player_skeleton*` / `LocalPlayer*` 的 transform 坐标强制改为 `OverridePosition`。
- `Input.GetKey/GetKeyDown/GetKeyUp/GetAxisRaw/GetAxis/mousePosition/GetMouseButton*`（KeyCode 与 string 两套重载）Postfix/Prefix：全局伪造 F 键、WASD、鼠标位置/按键（给资源农场、钓鱼用）。
- `Image.set_sprite` Postfix：被动收集背包物品名 → `discoveredItems / slotCache`（供 Auto Eat / Bulk 用）。
- `XDT.Physics.PhysicsManager.OverlapBoxNonAlloc / OverlapSphereNonAlloc` Prefix：`BuildBypassActive` 时返回 0（找不到类型时手动 `Assembly.LoadFrom("MelonLoader/Il2CppAssemblies/Il2CppPhysicsManager.dll")`）。

### 4.2 传送
`TeleportTo()`：置 `OverridePlayerPosition=true`、`teleportFramesRemaining=10`，临时禁用 `CharacterController`，直接改 transform，并 `Physics.SyncTransforms()`；Noclip 时禁用 CapsuleCollider、Rigidbody 设 kinematic，每帧用相机朝向移动 `OverridePosition`。

### 4.3 钓鱼状态机
`AutoFishLogic`：Idle→Scanning(1.5 s 找鱼影)→Casting(转向鱼影、模拟 F、等 `FishingPanel(Clone)` 出现)→WaitingBite(监听 `p_vfx_fishing_struggling_*` / `p_vfx_fishing_bite_*` VFX 与面板边沿，需连续 2 帧确认)→Reeling(按住收线按钮、检测鱼影消失)→Cooldown。
`AutoFishFarm`：74 个钓点，Idle→TeleportToSpot→WaitAfterTeleport→ScanningForFish→FishingAtSpot→PostCatch。

### 4.4 游戏速度
`Time.timeScale = farmGameSpeed(5) / cookGameSpeed(5) / manualGameSpeed`，每帧写入。

### 4.5 Win32 互操作（全部 `user32.dll`）
- `PostMessageA/PostMessage`：向游戏窗口发 `WM_KEYDOWN/UP VK_F(70)`（模拟交互键），`VK_ESCAPE` 取消放置模式。
- `FindWindow("UnityWndClass")`、`GetForegroundWindow`、`GetClientRect/GetWindowRect/ClientToScreen`：AutoDraw 坐标换算。
- `SetCursorPos` + `mouse_event(LEFTDOWN/LEFTUP)`：AutoDraw"真实点击"模式会**移动你的系统鼠标**。
- `Process.GetProcessById / GetCurrentProcess().Kill()`：仅用于启动器存活检查（见 §5）。

### 4.6 文件系统写入（仅以下几处）
- `%UserProfile%\Downloads\Heartopia_Patrol.json`（巡逻点存档）
- `%Desktop%\DrawingDataDump.txt / DrawingPanelDump.txt / TouchComponentsDump.txt / LuaBridgeAPIDump.txt`（AutoDraw 调试 dump）
- `d:\SRC\exedll\.cursor\debug.log`（AutoFish 调试日志，**作者开发机残留路径**，目录不存在时静默失败）
- MelonLoader 自身日志（游戏目录）

**未发现**：任何网络代码（HttpClient/WebClient/Socket/DNS）、`Process.Start`、注册表、剪贴板、键盘钩子、凭据/浏览器数据访问、Base64 载荷、额外 Assembly 加载（除上述 Il2Cpp 互操作程序集）、持久化。

## 5. 授权 / 启动器保护（本版本已被架空）

代码保留了启动器 DRM 框架：`SetSessionKey("Heartopia…|LPID=<pid>")` → `EnforceLauncherAlive()` 每秒检查启动器进程，不存在则 `Application.Quit()` + 杀掉游戏进程；`OnUpdate` 开头 `if (!_isValidSession) return;`。

但本构建的 IL 中：
- `OnGUI` 第一条指令就是 `ldc.i4.1; stsfld _isValidSession`（每帧无条件置真）；
- 常驻横幅 `SKIDCHEAT TOOL 3.0` 的关闭按钮判定被编译为 `call Event.get_type; pop; ldc.i4.0; and`（恒假，横幅无法关闭）。

结论：这份 3.0 不需要外部启动器即可运行，横幅水印强制显示。属于作者"放开版"还是分发者 IL 改补丁无法从二进制单独判定，但效果等价。

## 6. 风险评估

| 维度 | 结论 |
|---|---|
| 恶意软件 / 窃密 | **未发现**。无联网、无持久化、无凭据访问；MelonLoader 为官方原版 |
| 系统副作用 | AutoDraw 点击模式会接管鼠标；会向桌面/下载目录写少量文本；`Time.timeScale`、传送、碰撞补丁均在游戏进程内 |
| 游戏账号 | **高封禁风险**：注入 MelonLoader、客户端变速、传送、家具碰撞绕过、UI 自动化都易被服务端/反作弊识别 |
| 来源信任 | 二次分发包（秋月资源社），无签名、无校验；DLL 本身干净 ≠ 后续版本干净 |
| 代码质量 | 大量 AI 辅助开发痕迹（hypothesisId 调试日志、`.cursor` 工程路径、硬编码坐标与 UI 路径），UI 路径随游戏版本变动即失效 |

## 7. 关键证据位置（反编译源）
- 会话/启动器：[HeartopiaComplete.cs:827-900](_analysis/decompiled/HeartopiaWEALLUNKNOWCHEATS/HeartopiaComplete.cs#L827)
- OnGUI 强制置真：[HeartopiaComplete.cs:1667-1685](_analysis/decompiled/HeartopiaWEALLUNKNOWCHEATS/HeartopiaComplete.cs#L1667)
- OnInitializeMelon / PatchAll：[HeartopiaComplete.cs:3636-3663](_analysis/decompiled/HeartopiaWEALLUNKNOWCHEATS/HeartopiaComplete.cs#L3636)
- OnUpdate 主管线：[HeartopiaComplete.cs:3670-4176](_analysis/decompiled/HeartopiaWEALLUNKNOWCHEATS/HeartopiaComplete.cs#L3670)
- TeleportTo：[HeartopiaComplete.cs:4188-4229](_analysis/decompiled/HeartopiaWEALLUNKNOWCHEATS/HeartopiaComplete.cs#L4188)
- OnLateUpdate / NoClip：[HeartopiaComplete.cs:5893-6071](_analysis/decompiled/HeartopiaWEALLUNKNOWCHEATS/HeartopiaComplete.cs#L5893)
- BuildBypass 补丁：[HeartopiaComplete.cs:6874-6974](_analysis/decompiled/HeartopiaWEALLUNKNOWCHEATS/HeartopiaComplete.cs#L6874)
- Bulk 连点：[HeartopiaComplete.cs:7053-7080](_analysis/decompiled/HeartopiaWEALLUNKNOWCHEATS/HeartopiaComplete.cs#L7053)
- AutoDraw Win32 调用：[AutoDrawLogic.cs:168-211](_analysis/decompiled/HeartopiaWEALLUNKNOWCHEATS/AutoDrawLogic.cs#L168)
- AutoFish 调试日志路径：[AutoFishLogic.cs:129-143](_analysis/decompiled/AutoFishLogic.cs#L129)
