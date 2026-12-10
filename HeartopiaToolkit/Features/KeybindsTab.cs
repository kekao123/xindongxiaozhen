using System;
using UnityEngine;
using HeartopiaToolkit.Core;
using HeartopiaToolkit.UI;

namespace HeartopiaToolkit.Features
{
    /// <summary>按键设置页：集中列出所有热键，点击后按下新键即可改绑。</summary>
    public class KeybindsTab : Feature
    {
        private static readonly string[] Actions =
        {
            "MenuKey", "RadarKey", "NoclipToggle", "SpeedToggle", "SpeedUp", "SpeedDown", "AutoFish", "ResourceFarm", "AutoSnow",
        };
        private static readonly string[] Labels =
        {
            "开关菜单", "开关雷达 / 透视", "穿墙开关", "手动变速开关", "变速 +", "变速 −", "自动钓鱼开关", "资源采集开关", "雪雕开关",
        };

        public KeybindsTab() : base("按键设置") { }

        public static KeyCode GetKey(string action)
        {
            var kb = Kernel.Settings.Keybinds;
            switch (action)
            {
                case "MenuKey": return kb.MenuKey;
                case "RadarKey": return kb.RadarKey;
                case "NoclipToggle": return kb.NoclipToggle;
                case "SpeedToggle": return kb.SpeedToggle;
                case "SpeedUp": return kb.SpeedUp;
                case "SpeedDown": return kb.SpeedDown;
                case "AutoFish": return kb.AutoFish;
                case "ResourceFarm": return kb.ResourceFarm;
                case "AutoSnow": return kb.AutoSnow;
                default: return KeyCode.None;
            }
        }

        public static void SetKey(string action, KeyCode key)
        {
            var kb = Kernel.Settings.Keybinds;
            switch (action)
            {
                case "MenuKey": kb.MenuKey = key; break;
                case "RadarKey": kb.RadarKey = key; break;
                case "NoclipToggle": kb.NoclipToggle = key; break;
                case "SpeedToggle": kb.SpeedToggle = key; break;
                case "SpeedUp": kb.SpeedUp = key; break;
                case "SpeedDown": kb.SpeedDown = key; break;
                case "AutoFish": kb.AutoFish = key; break;
                case "ResourceFarm": kb.ResourceFarm = key; break;
                case "AutoSnow": kb.AutoSnow = key; break;
            }
            Kernel.SaveSettings();
        }

        public static void ResetToDefaults()
        {
            Kernel.Settings.Keybinds = new KeybindsSection();
            Kernel.SaveSettings();
            Kernel.Log("[按键设置] 已恢复默认按键");
        }

        public override void DrawColumn(float x, float w, ref float y)
        {
            Widgets.Header(new Rect(x, y, w, 30f), "按键设置"); y += 40f;
            Widgets.Label(new Rect(x, y, w, 20f), "点击右侧按键后按下新键即可改绑，按 Esc 取消。改动会自动保存。"); y += 28f;
            float bw = (w - 10f) / 2f;
            for (int i = 0; i < Actions.Length; i++)
            {
                float bx = (i % 2 == 0) ? x : x + bw + 10f;
                if (i % 2 == 0 && i > 0) y += 36f;
                string action = Actions[i];
                if (Widgets.KeybindRow(new Rect(bx, y, bw, 30f), Labels[i], GetKey(action), Hotkeys.PendingAction == action))
                {
                    if (Hotkeys.PendingAction == action) Hotkeys.Cancel(); else Hotkeys.Begin(action);
                }
            }
            y += 46f;
            if (Widgets.Button(new Rect(x, y, w, 32f), "全部恢复默认")) ResetToDefaults();
            y += 42f;
        }
    }
}
