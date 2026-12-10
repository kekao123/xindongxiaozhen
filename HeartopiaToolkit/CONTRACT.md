# HeartopiaToolkit — 框架契约（所有模块必须严格遵守）

目标：用 MelonLoader 0.7.2（net6，Il2Cpp 互操作）为心动小镇（xdt.exe，Unity 2020.3.13f1，metadata v27）重写一套与
`_analysis/decompiled/` 中 WEALLSKID 3.0 功能等价、结构清晰的 C# 源码。参考实现：`_analysis/decompiled/**.cs`（ILSpy 输出，
含大量 `//IL_xxxx` 注释，可忽略；`(Object)(object)x != (Object)null` 这类 ILSpy 写法要改回正常 C#，例如 `x != null`，
但注意 Il2Cpp 互操作里 UnityEngine.Object 的 `==` 已重载，`x == null` 对已销毁对象也成立，可直接用）。

## 项目
- 路径 `D:\project\xindongxiaozhen\HeartopiaToolkit\`，`HeartopiaToolkit.csproj`（net6.0，LangVersion 11，AllowUnsafeBlocks）。
- 根命名空间 `HeartopiaToolkit`；子命名空间：`HeartopiaToolkit.Core`、`HeartopiaToolkit.UI`、`HeartopiaToolkit.Patches`、
  `HeartopiaToolkit.Data`、`HeartopiaToolkit.Features`、`HeartopiaToolkit.Fishing`。
- 文件级 `using` 必须完整；不要依赖 global using。所有类 `public`。
- 只能用 MelonLoader / 0Harmony / UnityEngine.* / Il2CppInterop.Runtime / Il2Cppmscorlib / System.* 的 API；
  游戏自有类型（`XDT.Physics.*`）只能通过 `AccessTools.TypeByName("...")` 反射取得后 Harmony 补丁，不要直接引用类型。
- 泛型集合：`Object.FindObjectsOfType<T>()` 返回 `Il2CppArrayBase<T>`（`using Il2CppInterop.Runtime.InteropTypes.Arrays;`），
  `Texture2D.SetPixels` 需要 `Il2CppStructArray<Color>`（`new Il2CppStructArray<Color>(array)` 或 `Il2CppStructArray<Color>.op_Implicit(array)`）。
- `Texture2D.SetPixels(Color[])` 在 Il2Cpp 下需转 `Il2CppStructArray<Color>`；`GetPixels()` 返回 `Il2CppStructArray<Color>`（可 foreach）。
- 日志统一 `Kernel.Log / LogWarn / LogError(string)`。禁止 File/Network/Registry/Process.Start。
- 协程：`MelonCoroutines.Start(IEnumerator)`（`using MelonLoader;`），返回 `Coroutine`，用 `MelonCoroutines.Stop(coroutine)` 停止。
- 时间：优先 `Time.unscaledTime / unscaledDeltaTime`（变速时仍正确）；与原实现一致处可沿用 `Time.time`。

## Core（由 lead 编写，勿改动；接口如下）

```csharp
namespace HeartopiaToolkit.Core
{
    public static class Kernel
    {
        public static Settings Settings { get; }            // 已加载的配置（见下）
        public static UI.Menu Menu { get; }
        public static ItemScanner Items { get; }
        public static IReadOnlyList<Feature> Features { get; }
        public static T Get<T>() where T : Feature;        // 取功能实例
        public static bool PlayerFound { get; }             // 本次会话是否至少找到过玩家根节点
        public static GameObject PlayerRoot { get; }        // 当前玩家根（可能为 null）
        public static Camera MainCamera { get; }
        public static void Log(string s); public static void LogWarn(string s); public static void LogError(string s);
        public static void SaveSettings();                  // 标记延迟保存
        public static bool IsMenuOpen { get; }
    }

    public abstract class Feature
    {
        public virtual string Name => GetType().Name;
        public string Tab { get; }                           // 所属标签页标题
        public bool Enabled { get; set; }                    // setter 调用 OnEnable/OnDisable
        public virtual int TimeScalePriority => 0;
        public virtual float? TimeScale => null;             // Enabled 时希望 Kernel 设置的 Time.timeScale
        protected Feature() { }                              // 构造时调用 OwnTab(title) 注册独占标签页
        protected void OwnTab(string title);                 // 把 DrawColumn 注册为独立标签页（内部留 20px 边距）
        public virtual void OnEnable() { } public virtual void OnDisable() { }
        public virtual void OnUpdate() { } public virtual void OnLateUpdate() { }
        public virtual void OnSceneLoaded(string sceneName) { }
        public virtual void DrawColumn(float x, float w, ref float y) { }   // 在标签页内绘制：x/w 为列区域，y 为游标，绘制后把 y 推进到用掉的底部
    }

    public static class Player
    {
        public static readonly string[] RootNames = { "LocalPlayer", "Player(Clone)", "p_player(Clone)", "PlayerController(Clone)", "Character(Clone)", "p_player_skeleton(Clone)" };
        public static GameObject FindRoot();                 // 依次按名字找；失败返回 null
        public static bool TryGet(out GameObject root);
        public static Vector3? Position { get; }
        public static CharacterController GetController(GameObject root = null); // self → parent → child
        public static Rigidbody GetRigidbody(GameObject root = null);
    }

    public static class Teleport
    {
        public static bool OverrideActive { get; }           // 位置覆写生效中（补丁会拦截 CharacterController.Move / Transform.set_position / XDCharacterController.Move）
        public static Vector3 OverridePosition { get; set; }
        public static int FramesRemaining { get; }
        public static void To(Vector3 target, int frames = 10);   // 传送：设覆写、临时禁用碰撞体、直接改 transform
        public static void SetOverride(Vector3 pos);         // 持续覆写（noclip 用），不改 frames
        public static void ClearOverride();                  // 解除覆写并 RestoreCollision
        public static void Hold(Vector3 pos);                // 钉住玩家（原 isHoldingPosition）
        public static void ReleaseHold();
        public static bool IsHolding { get; }
        public static void DisableControllerCollider();      // 原 OnLateUpdate 里禁用 CC/CapsuleCollider/Rigidbody 的逻辑
        public static void RestoreCollision();               // 恢复
        public static Vector3 FindGround(Vector3 pos);       // 向下射线找地面（原 FindGroundPosition）
        public static void SyncTransforms();
    }

    public static class InputSim                       // 静态标志，由 Patches 读取；用完务必清零
    {
        public static bool FHold, FDown, FUp;          // 资源农场用的 F 键
        public static bool WHold, AHold, SHold, DHold, WDown, ADown, SDown, DDown;   // 钓鱼用
        public static bool FishFDown;                   // 钓鱼甩竿用 F
        public static bool Mouse0, Mouse0Down, Mouse0Up;
        public static bool OverrideMouse; public static Vector3 MousePos;
        public static void ClearAll();
    }

    public static class Hotkeys
    {
        public static bool IsListening { get; }  public static string PendingAction { get; }
        public static void Begin(string actionId);         // 开始监听按键（actionId 任意字符串）
        public static void Cancel();
        public static bool Poll(out string actionId, out KeyCode key);  // 每帧调用；有结果时返回 true（ESC 取消时 key=None 且返回 true）
        public static KeyCode? DetectNewPress();          // 当前帧新按下的任意键（排除 Mouse0/1/2）
    }

    public static class UiClick
    {
        public static GameObject Find(string path);
        public static T FindComponent<T>(string path) where T : Il2CppSystem.Object;
        public static bool IsActive(string path);
        public static void SetActive(string path, bool active);
        public static bool ClickButtonIfExists(string path);        // Button 存在+激活+interactable → onClick.Invoke()
        public static void ClickButton(GameObject btn);             // onClick.Invoke()
        public static void SimulatePointerClick(GameObject target); // IPointerDownHandler/IPointerUpHandler
        public static void ExecutePointerClick(GameObject target);  // ExecuteEvents pointerClickHandler
        public static void ExecutePointerDown(GameObject target); ExecutePointerUp(GameObject target);
        public static void ExecutePointerDrag(GameObject target, Vector2 from, Vector2 to);
        public static void ExecuteHover(GameObject target, Vector2 pos);
        public static List<GameObject> FindByNameContains(string contains, bool activeOnly = true);
        public static List<GameObject> FindByNameStartsWith(string prefix, bool activeOnly = true);
        public static List<Image> FindImagesBySpriteName(string contains, bool activeOnly = true);
        public static Image FindImageBySpriteName(string contains);
        public static string GetText(string path);                  // Text/TMP_Text 内容，找不到返回 null
        public static int ParseFirstInt(string s);                  // 从 "12/30" 之类文本解析首个整数
        public static IntPtr GameWindowHandle { get; }
        public static void PostKey(IntPtr hwnd, int vk, bool down); // WM_KEYDOWN/UP
        public static void PostKeyToGame(int vk, bool down);
        public static void PostKeyToForeground(int vk, bool down);
        public static void ScrollBagDown();                          // 原 ForceScrollDown（BagPanel bag1@unbreakscroll/Content 下移）
    }

    public static class Win32
    {
        public static extern bool SetCursorPos(int X, int Y);
        public static extern void mouse_event(uint dwFlags, int dx, int dy, uint dwData, UIntPtr dwExtraInfo);
        public static extern IntPtr GetForegroundWindow();
        public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);
        public static extern bool GetClientRect(IntPtr hWnd, out RECT lpRect);
        public static extern bool ClientToScreen(IntPtr hWnd, ref POINT lpPoint);
        public struct RECT { public int Left, Top, Right, Bottom; }   // 实际为字段 Left/Top/Right/Bottom
        public struct POINT { public int X, Y; }
        public static (int x, int y) UnityToDesktop(Vector2 unityScreenPos);  // 与原 AutoDrawLogic 相同换算
        public static void HardwareClick(Vector2 unityScreenPos);              // SetCursorPos + LEFTDOWN/UP
    }

    public static class ItemScanner
    {
        public static readonly List<string> Discovered;                      // ui_item_normal_p_* 图标名
        public static readonly Dictionary<string, List<Transform>> Slots;    // 图标名 → 格子（Image 父的父）
        public static void Observe(Sprite sprite);                           // 由 Patch_ImageSetSprite 调用
        public static void Clear();
        public static List<string> Foods { get; }                             // 名字含 food 或 fruit 的子集
        public static int ClickSlotAddAll(string spriteName, int timesPerSlot);  // 原 ExecuteMultiClick：对每个格子 Root/add@w 执行 pointer click ×times
    }

    public class Settings   // System.Text.Json 持久化到 <UserData>/HeartopiaToolkit.json
    {
        public KeybindsSection Keybinds { get; set; } = new();
        public SpeedSection Speed { get; set; } = new();
        public Dictionary<string, float> Values { get; set; } = new();    // 功能私有参数：Get<float>("AutoFarm.TeleportDelay", 1.75f) / Set(key, value)
        public float GetFloat(string key, float def); public int GetInt(string key, int def); public bool GetBool(string key, bool def);
        public void Set(string key, float value); public void Set(string key, int value); public void Set(string key, bool value);
        public string Get(string key, string def); public void Set(string key, string value);
        public static Settings Load(); public void Save();
    }
    public class KeybindsSection { public KeyCode MenuKey = KeyCode.Insert, RadarKey = KeyCode.Keypad5, NoclipToggle = KeyCode.N, SpeedToggle = KeyCode.M, SpeedUp = KeyCode.Equals, SpeedDown = KeyCode.Minus, AutoFish = KeyCode.F10, ResourceFarm = KeyCode.F9, AutoSnow = KeyCode.F7; }
    public class SpeedSection { public float Manual = 1f, Farm = 5f, Cook = 5f, NoClip = 20f, NoClipBoost = 2.5f; }

    public static class UiPaths { ... 全部 GameObject 路径常量（FishingPanel, EnergyText, CookConfirm, InteractBtn, BagPanel, CookDangerBtn, DialogueExit, TrackingChop/Mine/Harvest/Common, QuickAction, StatusPanelAniRoot, SkeletonBody, RepairKitSprite="ui_item_normal_p_toolrestorer_toolrestorer_1", BagClose, BagContent, BottomDialog, SnowSculpturePanel, DrawingPaper/DrawingView/TouchCanvas/DrawingBg/DrawingCanvasRoot/PreviewView/PreviewCanvasView/BaseColorContent/ShadeScroll/ShadeColorContent/ShadeBackBtn, JoyAni ...） }
}
```

## UI（由 lead 编写）
```csharp
namespace HeartopiaToolkit.UI
{
    public static class Theme { public static readonly Color Accent, Bg, Card, CardAlt, Text, Muted, Good, Bad, Warn; public static Color WithAlpha(Color c, float a); }
    public static class Widgets
    {
        // 全部基于 Rect，与原实现布局代码一一对应（原 CustomButton/CustomToggle/CustomLabel/DrawCard/DrawSectionHeader/DrawStatusBadge）
        public static bool Button(Rect r, string text, bool active = false);
        public static bool Toggle(Rect r, bool value, string text);             // 返回新值
        public static float Slider(Rect r, float value, float min, float max);   // 纯滑条（原 GUI.HorizontalSlider）
        public static float SliderWithValue(Rect r, float value, float min, float max, string fmt = "F1"); // 带数值
        public static void Label(Rect r, string text); Label(Rect r, string text, Color color); Label(Rect r, string text, int fontSize, FontStyle style, Color color, TextAnchor anchor = TextAnchor.UpperLeft);
        public static void Header(Rect r, string title);  public static void Card(Rect r, Color? bg = null);  public static void Badge(Rect r, bool active);
        public static void RoundedRect(Rect r, Color c, int radius = 10); public static void Border(Rect r, Color c, float t = 1f); public static Texture2D WhiteTexture;
        public static Vector2 BeginScroll(Rect view, float contentHeight, Vector2 pos); public static void EndScroll();
        public static bool KeybindRow(Rect r, string label, KeyCode key, bool listening); // 点击返回 true（由调用方 Hotkeys.Begin）；显示 "label  [KEY]"；listening 时显示 "Press key..."
        public static void Dropdown<T>(...) 不提供——需要下拉的自行用 Button + 列表实现。
    }
    public sealed class Menu
    {
        public bool Open { get; set; }
        public void RegisterTab(string title, TabDraw draw);   // delegate void TabDraw(float w, float h, ref float contentHeight)
        public int TabCount { get; }  public int Selected { get; }
    }
}
```

## Patches（由 lead 编写，已存在，不要重复定义）
`CharacterController.Move`、`Transform.set_position`、`XDT.Physics.XDCharacterController.Move`、`XDT.Physics.PhysicsManager.MoveCharacterController/SimpleMoveCharacterController`（传送覆写期间跳过），
`XDT.Physics.PhysicsManager.OverlapBoxNonAlloc/OverlapSphereNonAlloc`（`BuildBypass.Active` 时返回 0 —— 用 `HeartopiaToolkit.Features.BuildBypassFeature.Active` 静态布尔），
`Input.GetKey/GetKeyDown/GetKeyUp(KeyCode)、GetAxisRaw(string)、GetAxis(string)、mousePosition、GetMouseButton/Up/Down(int)` 读取 `InputSim`，
`Image.set_sprite` → `ItemScanner.Observe`。
主入口 `Toolkit : MelonMod`（`OnUpdate` 顺序：Hotkeys → Features.OnUpdate → TimeScale → Features.OnLateUpdate）。

## 已由 lead 实现的功能（请勿重复）
`NoclipFeature`、`SpeedFeature`（手动变速）、`HideUiFeature`（Bypass）、`KeybindsTab`、`TeleportFeature`（自定义点 + NPC 列表，Data/GameData.Npcs）、`RadarFeature`（ESP/雷达）。

## 需要你实现的模块
见各自任务说明。所有功能的数值参数用 `Kernel.Settings.GetFloat/Set` 持久化（键名 "功能名.参数名"）。
