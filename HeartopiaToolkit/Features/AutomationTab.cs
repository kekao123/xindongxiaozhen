using System;
using UnityEngine;
using HeartopiaToolkit.Core;
using HeartopiaToolkit.UI;

namespace HeartopiaToolkit.Features
{
    /// <summary>
    /// "自动化"页（第一个标签）。两栏布局：左栏 = 自动采集（浆果/蘑菇）+ 状态栏，
    /// 右栏 = 其他（隐藏 UI、穿墙飞行）、手动变速、自动修理、自动进食。
    /// </summary>
    public sealed class AutomationTab : Feature
    {
        public AutomationTab() : base("自动化") { }

        public override void DrawColumn(float x, float w, ref float y)
        {
            float colW = w / 2f - 20f;
            float lx = x, rx = x + w / 2f + 10f;
            float ly = y, ry = y;

            var farm = Kernel.Get<AutoFarmFeature>();
            if (farm != null) farm.DrawColumn(lx, colW, ref ly);

            // ---- 右栏 ----
            Widgets.Header(new Rect(rx, ry, colW, 30f), "其他功能"); ry += 40f;
            Kernel.Get<HideUiFeature>()?.DrawColumn(rx, colW, ref ry);
            Kernel.Get<NoclipFeature>()?.DrawColumn(rx, colW, ref ry);
            ry += 5f;
            Kernel.Get<SpeedFeature>()?.DrawColumn(rx, colW, ref ry);
            ry += 5f;
            Widgets.Header(new Rect(rx, ry, colW, 30f), "自动修理"); ry += 40f;
            Kernel.Get<AutoRepairFeature>()?.DrawColumn(rx, colW, ref ry);
            ry += 5f;
            Widgets.Header(new Rect(rx, ry, colW, 30f), "自动进食"); ry += 40f;
            Kernel.Get<AutoEatFeature>()?.DrawColumn(rx, colW, ref ry);

            float bottom = Mathf.Max(ly, ry) + 10f;
            var farm2 = Kernel.Get<AutoFarmFeature>();
            if (farm2 != null) farm2.DrawStatusBar(new Rect(x, bottom, w, 40f));
            y = bottom + 50f;
        }
    }
}
