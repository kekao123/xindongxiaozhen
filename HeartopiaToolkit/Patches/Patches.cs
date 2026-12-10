using System;
using System.IO;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using MelonLoader.Utils;
using UnityEngine;
using UnityEngine.UI;
using HeartopiaToolkit.Core;
using HeartopiaToolkit.Features;

namespace HeartopiaToolkit.Patches
{
    /// <summary>
    /// Applies every Harmony patch. Attribute-driven ones via PatchAll; the game's own XDT physics types are looked
    /// up by reflection because they live in a generated interop assembly (Il2CppPhysicsManager.dll) that Il2CppInterop
    /// re-namespaces to Il2CppXDT.Physics.*.
    /// </summary>
    public static class Patcher
    {
        private static bool _applied;
        private static bool _movementPatched;
        private static int _overlapPatched;
        private static float _nextRetry;
        private static int _attempts;
        private const int MaxAttempts = 30; // ~60 s of 2 s retries, then give up quietly

        public static void ApplyAll()
        {
            if (_applied) return;
            try
            {
                var h = new HarmonyLib.Harmony("HeartopiaToolkit");
                h.PatchAll(Assembly.GetExecutingAssembly());
                _applied = true;
                Kernel.Log("[补丁] Unity 引擎补丁已应用");
            }
            catch (Exception e) { Kernel.LogError("[补丁] PatchAll 失败: " + e); }
            ApplyGamePatches();
        }

        /// <summary>每帧调用：互操作程序集可用前反复重试游戏类型补丁。</summary>
        public static void Tick()
        {
            if (_movementPatched && _overlapPatched > 0) return;
            if (_attempts >= MaxAttempts || Time.unscaledTime < _nextRetry) return;
            _nextRetry = Time.unscaledTime + 2f;
            ApplyGamePatches();
            if (_attempts >= MaxAttempts) Kernel.LogWarn("[补丁] 游戏类型补丁重试 " + MaxAttempts + " 次后放弃（找不到 XDCharacterController / PhysicsManager）");
        }

        /// <summary>Finds a game type without enumerating assembly types (enumeration throws on the generated interop DLLs).</summary>
        private static Type FindGameType(string fullName, string dllName)
        {
            string[] names = { "Il2Cpp" + fullName, fullName }; // Il2CppInterop prefixes game namespaces with "Il2Cpp"
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                for (int i = 0; i < names.Length; i++)
                {
                    try { var t = asm.GetType(names[i]); if (t != null) return t; }
                    catch { }
                }
            }
            string[] dlls = { "Il2Cpp" + dllName, dllName };
            for (int i = 0; i < dlls.Length; i++)
            {
                string path = Path.Combine(MelonEnvironment.MelonLoaderDirectory, "Il2CppAssemblies", dlls[i]);
                if (!File.Exists(path)) continue;
                try
                {
                    var asm = Assembly.LoadFrom(path);
                    for (int j = 0; j < names.Length; j++)
                    {
                        var t = asm.GetType(names[j]);
                        if (t != null) { Kernel.Log("[补丁] 已从 " + dlls[i] + " 解析 " + names[j]); return t; }
                    }
                }
                catch (Exception e) { Kernel.LogError("[补丁] 程序集加载失败 (" + dlls[i] + "): " + e.Message); }
            }
            return null;
        }

        private static void ApplyGamePatches()
        {
            _attempts++;
            try
            {
                var h = new HarmonyLib.Harmony("HeartopiaToolkit.Game");
                var flags = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

                // ---- movement: skip the game's own character controller move while a teleport/noclip override is active ----
                if (!_movementPatched)
                {
                    var ccType = FindGameType("XDT.Physics.XDCharacterController", "PhysicsManager.dll");
                    var pmType = FindGameType("XDT.Physics.PhysicsManager", "PhysicsManager.dll");
                    if (ccType != null || pmType != null)
                    {
                        int n = 0;
                        var skip = new HarmonyMethod(typeof(GamePatches), nameof(GamePatches.SkipWhenOverride));
                        if (ccType != null)
                            foreach (var m in ccType.GetMethods(flags))
                            {
                                if (m.Name != "Move" && m.Name != "MoveReturnStatus") continue;
                                try { h.Patch(m, skip); n++; }
                                catch (Exception e) { Kernel.LogWarn("[补丁] XDCharacterController." + m.Name + ": " + e.Message); }
                            }
                        if (pmType != null)
                            foreach (var m in pmType.GetMethods(flags))
                            {
                                if (m.Name != "MoveCharacterController" && m.Name != "SimpleMoveCharacterController") continue;
                                try { h.Patch(m, skip); n++; }
                                catch (Exception e) { Kernel.LogWarn("[补丁] PhysicsManager." + m.Name + ": " + e.Message); }
                            }
                        _movementPatched = true;
                        Kernel.Log("[补丁] 游戏移动补丁已应用 (" + n + " 个方法)");
                    }
                }

                // ---- build bypass: OverlapBoxNonAlloc / OverlapSphereNonAlloc return 0 while active ----
                if (_overlapPatched == 0)
                {
                    var pmType = FindGameType("XDT.Physics.PhysicsManager", "PhysicsManager.dll");
                    if (pmType == null) return; // not available yet
                    int n = 0;
                    foreach (var m in pmType.GetMethods(flags))
                    {
                        if (m.Name != "OverlapBoxNonAlloc" && m.Name != "OverlapSphereNonAlloc") continue;
                        try { h.Patch(m, new HarmonyMethod(typeof(GamePatches), nameof(GamePatches.OverlapPrefix))); n++; }
                        catch (Exception e) { Kernel.LogWarn("[建造绕过] 无法补丁 " + m.Name + ": " + e.Message); }
                    }
                    _overlapPatched = n;
                    if (n > 0) Kernel.Log("[建造绕过] 已补丁 " + n + " 个 Overlap 方法");
                    else Kernel.LogError("[建造绕过] PhysicsManager 上找不到 OverlapBoxNonAlloc/OverlapSphereNonAlloc");
                }
            }
            catch (Exception e) { Kernel.LogError("[补丁] 游戏类型补丁出错: " + e.Message); }
        }
    }

    internal static class GamePatches
    {
        /// <summary>Prefix for the game's movement methods: run original only when no override is active.</summary>
        public static bool SkipWhenOverride() => !Teleport.OverrideActive;

        /// <summary>Prefix for PhysicsManager.Overlap*NonAlloc: pretend nothing overlaps while the bypass is on.</summary>
        public static bool OverlapPrefix(ref int __result)
        {
            if (!BuildBypassFeature.Active) return true;
            __result = 0;
            return false;
        }
    }

    // ==========================================================================================
    //  Unity engine patches (attribute-driven)
    // ==========================================================================================
    [HarmonyPatch(typeof(CharacterController), "Move")]
    internal static class CharacterControllerMovePatch
    {
        public static bool Prefix(ref Vector3 motion)
        {
            if (!Teleport.OverrideActive) return true;
            motion = Vector3.zero;
            return false;
        }
    }

    [HarmonyPatch(typeof(Transform), "set_position")]
    internal static class TransformPositionPatch
    {
        public static bool Prefix(Transform __instance, ref Vector3 value)
        {
            if (!Teleport.OverrideActive || __instance == null) return true;
            string n = __instance.name;
            if (n == null) return true;
            if (n.Contains("p_player_skeleton") || n.Contains("LocalPlayer")) value = Teleport.OverridePosition;
            return true;
        }
    }

    internal static class InputRules
    {
        private const int KF = 102, KW = 119, KA = 97, KS = 115, KD = 100;

        /// <summary>True when our simulated state says the key is held.</summary>
        public static bool Held(KeyCode key)
        {
            switch ((int)key)
            {
                case KF: return InputSim.FHold;
                case KW: return InputSim.WHold;
                case KA: return InputSim.AHold;
                case KS: return InputSim.SHold;
                case KD: return InputSim.DHold;
                default: return false;
            }
        }

        public static bool Down(KeyCode key)
        {
            switch ((int)key)
            {
                case KF: return InputSim.FDown || InputSim.FishFDown;
                case KW: return InputSim.WDown;
                case KA: return InputSim.ADown;
                case KS: return InputSim.SDown;
                case KD: return InputSim.DDown;
                default: return false;
            }
        }

        public static bool Up(KeyCode key)
        {
            switch ((int)key)
            {
                case KF: return InputSim.FUp;
                default: return false;
            }
        }

        public static KeyCode? FromName(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            switch (name.ToLowerInvariant())
            {
                case "f": return KeyCode.F;
                case "w": return KeyCode.W;
                case "a": return KeyCode.A;
                case "s": return KeyCode.S;
                case "d": return KeyCode.D;
                default: return null;
            }
        }
    }

    [HarmonyPatch(typeof(Input), "GetKey", new[] { typeof(KeyCode) })]
    internal static class InputGetKeyPatch { public static void Postfix(KeyCode key, ref bool __result) { if (InputRules.Held(key)) __result = true; } }

    [HarmonyPatch(typeof(Input), "GetKeyDown", new[] { typeof(KeyCode) })]
    internal static class InputGetKeyDownPatch { public static void Postfix(KeyCode key, ref bool __result) { if (InputRules.Down(key)) __result = true; } }

    [HarmonyPatch(typeof(Input), "GetKeyUp", new[] { typeof(KeyCode) })]
    internal static class InputGetKeyUpPatch { public static void Postfix(KeyCode key, ref bool __result) { if (InputRules.Up(key)) __result = true; } }

    [HarmonyPatch(typeof(Input), "GetKey", new[] { typeof(string) })]
    internal static class InputGetKeyStringPatch { public static void Postfix(string name, ref bool __result) { var k = InputRules.FromName(name); if (k.HasValue && InputRules.Held(k.Value)) __result = true; } }

    [HarmonyPatch(typeof(Input), "GetKeyDown", new[] { typeof(string) })]
    internal static class InputGetKeyDownStringPatch { public static void Postfix(string name, ref bool __result) { var k = InputRules.FromName(name); if (k.HasValue && InputRules.Down(k.Value)) __result = true; } }

    [HarmonyPatch(typeof(Input), "GetKeyUp", new[] { typeof(string) })]
    internal static class InputGetKeyUpStringPatch { public static void Postfix(string name, ref bool __result) { var k = InputRules.FromName(name); if (k.HasValue && InputRules.Up(k.Value)) __result = true; } }

    [HarmonyPatch(typeof(Input), "GetAxisRaw", new[] { typeof(string) })]
    internal static class InputGetAxisRawPatch
    {
        public static void Postfix(string axisName, ref float __result)
        {
            if (string.IsNullOrEmpty(axisName)) return;
            string a = axisName.ToLowerInvariant();
            if (a == "horizontal") { if (InputSim.AHold) __result = -1f; else if (InputSim.DHold) __result = 1f; }
            else if (a == "vertical") { if (InputSim.SHold) __result = -1f; else if (InputSim.WHold) __result = 1f; }
        }
    }

    [HarmonyPatch(typeof(Input), "GetAxis", new[] { typeof(string) })]
    internal static class InputGetAxisPatch
    {
        public static void Postfix(string axisName, ref float __result)
        {
            if (string.IsNullOrEmpty(axisName)) return;
            string a = axisName.ToLowerInvariant();
            if (a == "horizontal") { if (InputSim.AHold) __result = -1f; else if (InputSim.DHold) __result = 1f; }
            else if (a == "vertical") { if (InputSim.SHold) __result = -1f; else if (InputSim.WHold) __result = 1f; }
        }
    }

    [HarmonyPatch(typeof(Input), "get_mousePosition")]
    internal static class InputMousePositionPatch
    {
        public static bool Prefix(ref Vector3 __result)
        {
            if (!InputSim.OverrideMouse) return true;
            __result = InputSim.MousePos;
            return false;
        }
    }

    [HarmonyPatch(typeof(Input), "GetMouseButton", new[] { typeof(int) })]
    internal static class InputGetMouseButtonPatch { public static void Postfix(int button, ref bool __result) { if (button == 0 && InputSim.Mouse0) __result = true; } }

    [HarmonyPatch(typeof(Input), "GetMouseButtonDown", new[] { typeof(int) })]
    internal static class InputGetMouseButtonDownPatch { public static void Postfix(int button, ref bool __result) { if (button == 0 && InputSim.Mouse0Down) __result = true; } }

    [HarmonyPatch(typeof(Input), "GetMouseButtonUp", new[] { typeof(int) })]
    internal static class InputGetMouseButtonUpPatch { public static void Postfix(int button, ref bool __result) { if (button == 0 && InputSim.Mouse0Up) __result = true; } }

    /// <summary>Passively records inventory item sprites (name contains ui_item_normal) for Auto Eat / Bulk.</summary>
    [HarmonyPatch(typeof(Image), "set_sprite")]
    internal static class ImageSetSpritePatch
    {
        public static void Postfix(Image __instance, Sprite value)
        {
            if (value == null || Kernel.Items == null) return;
            Kernel.Items.ObserveImage(__instance, value);
        }
    }
}
