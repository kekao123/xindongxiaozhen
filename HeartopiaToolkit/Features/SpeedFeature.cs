using System;
using UnityEngine;
using HeartopiaToolkit.Core;
using HeartopiaToolkit.UI;

namespace HeartopiaToolkit.Features
{
    /// <summary>手动游戏速度（Time.timeScale），带热键加减。</summary>
    public class SpeedFeature : Feature
    {
        public override int TimeScalePriority => 1;
        public override float? TimeScale => Kernel.Settings.Speed.Manual;

        public override void OnUpdate()
        {
            var kb = Kernel.Settings.Keybinds;
            bool menu = Kernel.IsMenuOpen;
            if (Hotkeys.IsListening) return;
            if (!menu && Input.GetKeyDown(kb.SpeedToggle)) { Enabled = !Enabled; Kernel.Log("[变速] " + (Enabled ? "已开启 " + Kernel.Settings.Speed.Manual.ToString("F1") + "x" : "已关闭")); }
            if (!menu && Input.GetKeyDown(kb.SpeedUp)) { Kernel.Settings.Speed.Manual = Mathf.Clamp(Kernel.Settings.Speed.Manual + 0.5f, 0.1f, 10f); Kernel.SaveSettings(); Kernel.Log($"[变速] {Kernel.Settings.Speed.Manual:F1}x"); }
            if (!menu && Input.GetKeyDown(kb.SpeedDown)) { Kernel.Settings.Speed.Manual = Mathf.Clamp(Kernel.Settings.Speed.Manual - 0.5f, 0.1f, 10f); Kernel.SaveSettings(); Kernel.Log($"[变速] {Kernel.Settings.Speed.Manual:F1}x"); }
        }

        public override void DrawColumn(float x, float w, ref float y)
        {
            Widgets.Header(new Rect(x, y, w, 30f), "手动变速"); y += 40f;
            Enabled = Widgets.Toggle(new Rect(x, y, w, 30f), Enabled, "启用手动变速"); y += 35f;
            if (!Enabled) GUI.enabled = false;
            Widgets.Label(new Rect(x, y, w, 20f), $"速度: {Kernel.Settings.Speed.Manual:F1}x"); y += 20f;
            var s = Widgets.Slider(new Rect(x, y, w, 20f), Kernel.Settings.Speed.Manual, 0.1f, 10f);
            if (Math.Abs(s - Kernel.Settings.Speed.Manual) > 0.001f) { Kernel.Settings.Speed.Manual = Mathf.Round(s * 10f) / 10f; Kernel.SaveSettings(); }
            GUI.enabled = true;
            y += 30f;
        }
    }
}
