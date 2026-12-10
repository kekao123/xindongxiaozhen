using System;
using MelonLoader;
using UnityEngine;
using HeartopiaToolkit.Core;
using HeartopiaToolkit.Features;
using HeartopiaToolkit.Patches;

namespace HeartopiaToolkit
{
    /// <summary>MelonMod entry point. Owns lifecycle ordering: hotkeys → features → time scale → patches → menu.</summary>
    public class Toolkit : MelonMod
    {
        public static Toolkit Instance { get; private set; }

        public override void OnInitializeMelon()
        {
            Instance = this;
            MelonLogger.Msg("心动小镇工具箱 正在初始化...");

            // 1. tabs in sidebar order
            Kernel.Register(new AutomationTab());
            Kernel.Register(new AutoCookFeature());
            Kernel.Register(new ResourceFarmFeature());
            Kernel.Register(new FishingFeature());
            Kernel.Register(new BuildBypassFeature());
            Kernel.Register(new TeleportFeature());
            Kernel.Register(new RadarFeature());
            Kernel.Register(new AutoBubbleFeature());
            Kernel.Register(new AutoSnowFeature());
            Kernel.Register(new KeybindsTab());
            Kernel.Register(new BulkAddFeature());
            Kernel.Register(new AutoDrawFeature());

            // 2. column features (drawn inside the Automation tab)
            Kernel.Register(new AutoFarmFeature());
            Kernel.Register(new HideUiFeature());
            Kernel.Register(new NoclipFeature());
            Kernel.Register(new SpeedFeature());
            Kernel.Register(new AutoRepairFeature());
            Kernel.Register(new AutoEatFeature());

            // 3. central hotkey dispatch
            Hotkeys.Bound += OnHotkeyBound;

            // 4. Harmony
            Patcher.ApplyAll();
            MelonLogger.Msg($"心动小镇工具箱 已就绪 — 共 {Kernel.Features.Count} 个模块、{Kernel.Menu.TabCount} 个标签页。按 {Hotkeys.KeyName(Kernel.Settings.Keybinds.MenuKey)} 打开菜单。");
        }

        private void OnHotkeyBound(string action, KeyCode key)
        {
            if (key == KeyCode.None) return;
            KeybindsTab.SetKey(action, key);
            Kernel.Log($"[按键设置] {action} → {Hotkeys.KeyName(key)}");
        }

        public override void OnUpdate()
        {
            if (Kernel.PlayerRoot != null) Kernel.PlayerFound = true;
            Hotkeys.Tick();
            while (Hotkeys.Poll(out var action, out var key)) Hotkeys.RaiseBound(action, key);

            // menu toggle
            if (!Hotkeys.IsListening && Input.GetKeyDown(Kernel.Settings.Keybinds.MenuKey))
            {
                Kernel.Menu.Open = !Kernel.Menu.Open;
                if (!Kernel.Menu.Open) Kernel.Menu.ReleaseInputBlock();
            }
            Kernel.Menu.UpdateInputBlock();

            Patcher.Tick();
            Teleport.Tick();
            Teleport.TickHold();

            var features = Kernel.Features;
            for (int i = 0; i < features.Count; i++) { try { features[i].OnUpdate(); } catch (Exception e) { Kernel.LogError($"[{features[i].Name}] OnUpdate 出错: {e}"); } }

            Kernel.ApplyTimeScale();
            Kernel.TickSave();
        }

        public override void OnLateUpdate()
        {
            var features = Kernel.Features;
            for (int i = 0; i < features.Count; i++) { try { features[i].OnLateUpdate(); } catch (Exception e) { Kernel.LogError($"[{features[i].Name}] OnLateUpdate 出错: {e}"); } }
        }

        public override void OnGUI() => Kernel.Menu.Draw();

        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            var features = Kernel.Features;
            for (int i = 0; i < features.Count; i++) { try { features[i].OnSceneLoaded(sceneName); } catch (Exception e) { Kernel.LogError($"[{features[i].Name}] OnSceneLoaded 出错: {e}"); } }
        }

        public override void OnDeinitializeMelon()
        {
            try { Time.timeScale = 1f; } catch { }
            Kernel.Menu.ReleaseInputBlock();
            InputSim.ClearAll();
            Kernel.Settings.Save();
            MelonLogger.Msg("心动小镇工具箱 已卸载");
        }
    }
}
