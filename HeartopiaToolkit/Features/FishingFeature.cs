using System;
using UnityEngine;
using HeartopiaToolkit.Core;
using HeartopiaToolkit.UI;
using HeartopiaToolkit.Fishing;
using FishingState = HeartopiaToolkit.Fishing.AutoFish.FishingState;

namespace HeartopiaToolkit.Features;

/// <summary>
/// "Fishing" tab: owns the <see cref="AutoFish"/> state machine and the <see cref="FishFarm"/> spot walker,
/// drives them from OnUpdate and renders the ported AutoFishUI layout via <see cref="Widgets"/>.
/// </summary>
public class FishingFeature : Feature
{
    private const string HotkeyAction = "AutoFish";

    private static readonly Color ScanColor = new Color(0.4f, 0.65f, 1f, 1f);
    private static readonly Color WaitBiteColor = new Color(0.5f, 0.8f, 1f, 1f);

    public AutoFish AutoFish { get; }

    public FishFarm Farm { get; }

    public FishingFeature()
    {
        // Children first so DrawColumn can never observe a half-built feature.
        AutoFish = new AutoFish();
        Farm = new FishFarm(AutoFish);
        OwnTab("钓鱼");
    }

    public override void OnUpdate()
    {
        AutoFish.Update();
        Farm.Update();

        // Rebind result for the AutoFish toggle hotkey. Polled *after* the updates on purpose: on the frame
        // the new key is captured, IsListening is still true during AutoFish.Update(), so that very key
        // press cannot also toggle the feature.
        if (Hotkeys.PendingAction == HotkeyAction && Hotkeys.Poll(out _, out KeyCode key))
        {
            if (key != KeyCode.None)
            {
                Kernel.Settings.Keybinds.AutoFish = key;
                Kernel.SaveSettings();
            }
        }
    }

    public override void OnDisable()
    {
        AutoFish.ForceStop();
        if (Farm.Enabled)
            Farm.Stop();
    }

    public override void DrawColumn(float x, float w, ref float y)
    {
        DrawFarmSection(x, w, ref y);

        Widgets.RoundedRect(new Rect(x, y, w, 1f), Theme.Muted, 0);
        y += 11f;

        DrawAutoFishSection(x, w, ref y);
    }

    // ------------------------------------------------------------------
    // Fish Farm
    // ------------------------------------------------------------------

    private void DrawFarmSection(float x, float w, ref float y)
    {
        Widgets.Header(new Rect(x, y, w, 20f), "钓点农场 (自动传送)");
        y += 26f;

        bool farmOn = Widgets.Toggle(new Rect(x, y, w, 22f), Farm.Enabled, "启用 (自动传送并钓鱼)");
        if (farmOn != Farm.Enabled)
            Farm.Toggle();
        y += 26f;

        if (Farm.Enabled)
        {
            Widgets.Label(new Rect(x, y, w, 16f), Farm.StatusText, Theme.Good);
            y += 20f;

            Widgets.Card(new Rect(x, y, w, 60f));
            float cx = x + 8f;
            float cy = y + 6f;
            float half = w / 2f;
            Widgets.Label(new Rect(cx, cy, 80f, 16f), "钓点");
            Widgets.Label(new Rect(cx + 80f, cy, half - 90f, 16f), $"{Farm.CurrentSpotIndex + 1} / {FishFarm.Spots.Length}", Theme.Accent);
            Widgets.Label(new Rect(cx + half, cy, 80f, 16f), "已访问");
            Widgets.Label(new Rect(cx + half + 80f, cy, half - 90f, 16f), Farm.SpotsVisited.ToString(), Theme.Text);
            cy += 20f;
            Widgets.Label(new Rect(cx, cy, 80f, 16f), "有鱼");
            Widgets.Label(new Rect(cx + 80f, cy, half - 90f, 16f), Farm.SpotsWithFish.ToString(), Theme.Good);
            Widgets.Label(new Rect(cx + half, cy, 80f, 16f), "钓获");
            Widgets.Label(new Rect(cx + half + 80f, cy, half - 90f, 16f), Farm.TotalFishCaught.ToString(), Theme.Good);
            y += 68f;
        }

        DrawSliderRow(x, w, ref y, "扫描超时", 100f, Farm.ScanTimeout, 3f, 20f, "F0", v => Farm.ScanTimeout = v);
        DrawSliderRow(x, w, ref y, "传送延迟", 100f, Farm.TeleportDelay, 1f, 5f, "F1", v => Farm.TeleportDelay = v);
        DrawSliderRow(x, w, ref y, "钓后延迟", 100f, Farm.PostCatchDelay, 0.5f, 10f, "F1", v => Farm.PostCatchDelay = v);
    }

    // ------------------------------------------------------------------
    // Manual fishing
    // ------------------------------------------------------------------

    private void DrawAutoFishSection(float x, float w, ref float y)
    {
        Widgets.Header(new Rect(x, y, w, 20f), "手动钓鱼");
        y += 24f;

        Widgets.Label(new Rect(x, y, w, 16f), "装备鱼竿并站在水边.", Theme.Warn);
        y += 16f;
        Widgets.Label(new Rect(x, y, w, 16f), "按 F 甩竿 -> 检测到钓鱼面板 -> 按住收线按钮", Theme.Warn);
        y += 22f;

        bool fishOn = Widgets.Toggle(new Rect(x, y, w, 22f), AutoFish.Enabled, "自动钓鱼");
        if (fishOn != AutoFish.Enabled)
            AutoFish.Toggle();
        y += 26f;

        // Status card: State | Status / Nearby | Struggle / Attempts | Caught / Aim
        Widgets.Card(new Rect(x, y, w, 100f));
        Color stateColor = StateColor(AutoFish.State);
        float cx = x + 8f;
        float cy = y + 6f;
        float half = w / 2f;

        Widgets.Label(new Rect(cx, cy, 50f, 16f), "阶段");
        Widgets.Label(new Rect(cx + 50f, cy, half - 60f, 16f), AutoFish.StateName(AutoFish.State), stateColor);
        Widgets.Label(new Rect(cx + half, cy, 50f, 16f), "状态");
        Widgets.Label(new Rect(cx + half + 50f, cy, half - 60f, 16f), AutoFish.StatusText, stateColor);
        cy += 20f;

        Widgets.Label(new Rect(cx, cy, 80f, 16f), "附近鱼");
        Widgets.Label(new Rect(cx + 80f, cy, half - 90f, 16f), AutoFish.NearbyFishCount.ToString(), Theme.Text);
        Widgets.Label(new Rect(cx + half, cy, 70f, 16f), "挣扎");
        Color biteColor = AutoFish.StrugglingVfxVisible ? Theme.Good : (AutoFish.FishingPanelVisible ? Theme.Warn : Theme.Bad);
        string biteText = AutoFish.StrugglingVfxVisible ? "咬钩!" : (AutoFish.FishingPanelVisible ? "面板" : "-");
        Widgets.Label(new Rect(cx + half + 70f, cy, half - 80f, 16f), biteText, biteColor);
        cy += 20f;

        Widgets.Label(new Rect(cx, cy, 80f, 16f), "尝试次数");
        Widgets.Label(new Rect(cx + 80f, cy, half - 90f, 16f), AutoFish.Attempts.ToString(), Theme.Text);
        Widgets.Label(new Rect(cx + half, cy, 70f, 16f), "钓获");
        Widgets.Label(new Rect(cx + half + 70f, cy, half - 80f, 16f), AutoFish.Caught.ToString(), Theme.Good);
        cy += 20f;

        Widgets.Label(new Rect(cx, cy, 50f, 16f), "瞄准");
        Widgets.Label(new Rect(cx + 50f, cy, w - 66f, 16f), AutoFish.TargetInfo, Theme.Text);
        y += 108f;

        Widgets.Header(new Rect(x, y, w, 16f), "设置");
        y += 22f;

        bool aim = Widgets.Toggle(new Rect(x, y, w, 22f), AutoFish.AutoAim, "自动瞄准 (朝最近的鱼甩竿)");
        if (aim != AutoFish.AutoAim)
            AutoFish.AutoAim = aim;
        y += 28f;

        DrawSliderRow(x, w, ref y, "咬钩超时", 90f, AutoFish.WaitBiteTimeout, 5f, 60f, "F0", v => AutoFish.WaitBiteTimeout = v);
        DrawSliderRow(x, w, ref y, "最长收线", 90f, AutoFish.ReelMaxDuration, 10f, 60f, "F0", v => AutoFish.ReelMaxDuration = v);

        // Hold / Pause share one row (two half-width sliders), exactly like the original.
        float half2 = (w - 10f) / 2f;
        Widgets.Label(new Rect(x, y, 80f, 16f), "按住时长");
        float hold = Widgets.SliderWithValue(new Rect(x + 80f, y, half2 - 80f, 16f), AutoFish.ReelHoldDuration, 1f, 8f, "F1");
        if (Changed(hold, AutoFish.ReelHoldDuration))
            AutoFish.ReelHoldDuration = hold;
        Widgets.Label(new Rect(x + half2, y, 80f, 16f), "暂停");
        float pause = Widgets.SliderWithValue(new Rect(x + half2 + 50f, y, half2 - 50f, 16f), AutoFish.ReelPauseDuration, 0.2f, 2f, "F1");
        if (Changed(pause, AutoFish.ReelPauseDuration))
            AutoFish.ReelPauseDuration = pause;
        y += 22f;

        DrawSliderRow(x, w, ref y, "冷却", 80f, AutoFish.CooldownDuration, 0.5f, 10f, "F1", v => AutoFish.CooldownDuration = v);
        DrawSliderRow(x, w, ref y, "检测范围", 100f, AutoFish.DetectRange, 2f, 30f, "F0", v => AutoFish.DetectRange = v);

        bool listening = Hotkeys.IsListening && Hotkeys.PendingAction == HotkeyAction;
        if (Widgets.KeybindRow(new Rect(x, y, w, 22f), "自动钓鱼开关", Kernel.Settings.Keybinds.AutoFish, listening))
            Hotkeys.Begin(HotkeyAction);
        y += 28f;

        if (Widgets.Button(new Rect(x, y, w, 22f), "重置统计"))
            AutoFish.ResetStats();
        y += 24f;
    }

    // ------------------------------------------------------------------
    // Helpers
    // ------------------------------------------------------------------

    private static bool Changed(float a, float b) => Math.Abs(a - b) > 1e-4f;

    /// <summary>Label on the left, value-bearing slider on the right; advances the cursor by one row.</summary>
    private static void DrawSliderRow(float x, float w, ref float y, string label, float labelWidth, float value, float min, float max, string fmt, Action<float> apply)
    {
        Widgets.Label(new Rect(x, y, labelWidth, 16f), label);
        float nv = Widgets.SliderWithValue(new Rect(x + labelWidth, y, w - labelWidth, 16f), value, min, max, fmt);
        if (Changed(nv, value))
            apply(nv);
        y += 22f;
    }

    private static Color StateColor(FishingState state)
    {
        switch (state)
        {
            case FishingState.Idle:
            case FishingState.Cooldown:
                return Theme.Muted;
            case FishingState.Scanning:
                return ScanColor;
            case FishingState.Casting:
                return Theme.Warn;
            case FishingState.WaitingBite:
                return WaitBiteColor;
            case FishingState.Reeling:
                return Theme.Good;
            default:
                return Theme.Text;
        }
    }
}
