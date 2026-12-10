using System;
using System.Collections;
using System.Collections.Generic;
using MelonLoader;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;
using HeartopiaToolkit.Core;

namespace HeartopiaToolkit.Fishing;

/// <summary>
/// Auto-fishing state machine (port of WEALLSKID <c>AutoFishLogic</c>).
/// Idle → Scanning → Casting → WaitingBite → Reeling → Cooldown → Scanning …
/// All simulated input goes through <see cref="InputSim"/> (read by the lead's Input patches);
/// all timings use unscaled time so speed-hacks don't distort the machine.
/// </summary>
public class AutoFish
{
    public enum FishingState
    {
        Idle,
        Scanning,
        Casting,
        WaitingBite,
        Reeling,
        Cooldown
    }

    /// <summary>Chinese display name for <see cref="FishingState"/>; the enum members themselves stay in English.</summary>
    public static string StateName(FishingState state)
    {
        switch (state)
        {
            case FishingState.Idle: return "空闲";
            case FishingState.Scanning: return "扫描中";
            case FishingState.Casting: return "甩竿中";
            case FishingState.WaitingBite: return "等待咬钩";
            case FishingState.Reeling: return "收线中";
            case FishingState.Cooldown: return "冷却";
            default: return state.ToString();
        }
    }

    // ------------------------------------------------------------------
    // Constants
    // ------------------------------------------------------------------

    private const string HotkeyAction = "AutoFish";

    private const int BITE_CONFIRM_THRESHOLD = 2;
    private const float MIN_WAIT_BEFORE_VFX_CHECK = 1f;
    private const float STALE_VFX_RESET_TIME = 8f;
    private const float SCAN_INTERVAL = 1.5f;
    private const float AIM_DURATION = 0.5f;
    private const float CAST_KEY_HOLD = 0.15f;
    private const float CAST_VERIFY_DELAY = 1.5f;
    private const float CAST_TIMEOUT_PANEL_WAS_ACTIVE = 2f;
    private const float CAST_TIMEOUT_PANEL_NOT_ACTIVE = 5f;
    private const float CATCH_SIGNAL_MIN_TIME = 3f;

    private static readonly string[] StrugglingVfxNames =
    {
        "p_vfx_fishing_struggling_01_H(Clone)",
        "p_vfx_fishing_struggling_02_H(Clone)",
        "p_vfx_fishing_struggling_03_H(Clone)",
        "p_vfx_fishing_struggling_04_H(Clone)",
        "p_vfx_fishing_bite_01(Clone)",
        "p_vfx_fishing_bite_02(Clone)",
        "p_vfx_fishing_bite_03(Clone)",
        "p_vfx_fishing_bite_01_H(Clone)",
        "p_vfx_fishing_bite_02_H(Clone)",
        "p_vfx_fishing_bite_03_H(Clone)"
    };

    // FishingPanel path comes from the shared contract; the remaining UI paths are local to this feature.
    private static readonly string FishingPanelPath = UiPaths.FishingPanel;
    private const string StatusRootPath = "GameApp/startup_root(Clone)/XDUIRoot/Status";
    private const string UiRootPath = "GameApp/startup_root(Clone)/XDUIRoot";

    private static readonly string[] CastButtonPaths =
    {
        "GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation/right_layout@ani/middle_right_layout@go/skill_bar@w@go/skill_bar@go/main_joy@go@w/Joy@ani",
        "GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation/right_layout@ani/middle_right_layout@go/skill_bar@w@go/skill_bar@go/main_joy@go@w/Joy@ani/stick@frame/normal",
        "GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation/right_layout@ani/middle_right_layout@go/skill_bar@w@go/skill_bar@go/main_joy@go@w",
        "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_fish@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn",
        "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_common@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn"
    };

    private static readonly string[] ReelButtonPaths =
    {
        FishingPanelPath + "/skill_main_hold@go@w/Joy@ani",
        FishingPanelPath + "/skill_main_hold@go@w/Joy@ani/stick@frame/normal",
        FishingPanelPath + "/skill_main_hold@go@w/Joy@ani/joyAniRoot@ani/Icon",
        FishingPanelPath + "/skill_main_hold@go@w"
    };

    // ------------------------------------------------------------------
    // Runtime state
    // ------------------------------------------------------------------

    private float stateStartTime;
    private float lastScanTime;
    private GameObject targetFishShadow;
    private readonly List<GameObject> nearbyFishShadows = new List<GameObject>();
    private bool holdSent;
    private float cycleTimer;
    private bool isHolding = true;
    private readonly List<GameObject> heldButtons = new List<GameObject>();
    private readonly List<PointerEventData> heldPointerDatas = new List<PointerEventData>();
    private bool castClickDone;
    private bool vfxActiveAtCastStart;
    private bool vfxBecameInactive;
    private int biteConfirmCount;
    private bool fishingPanelWasActive;

    // Tunable backing fields (loaded from Kernel.Settings in the ctor).
    private float waitBiteTimeout;
    private float reelMaxDuration;
    private float cooldownDuration;
    private float fishShadowDetectRange;
    private float reelHoldDuration;
    private float reelPauseDuration;
    private bool autoAimEnabled;

    // ------------------------------------------------------------------
    // Public surface
    // ------------------------------------------------------------------

    /// <summary>Master switch (toggle hotkey / UI). While false, Update() only watches the hotkey.</summary>
    public bool Enabled { get; set; }

    public FishingState State { get; private set; }

    /// <summary>Seconds spent in the current state (unscaled).</summary>
    public float StateTime => Time.unscaledTime - stateStartTime;

    /// <summary>Updated whenever the state machine probes the bite VFX (see IsStrugglingVfxActive).</summary>
    public bool StrugglingVfxVisible { get; private set; }

    /// <summary>Updated whenever the state machine probes the FishingPanel (see IsFishingPanelActive).</summary>
    public bool FishingPanelVisible { get; private set; }

    /// <summary>Number of fish shadows found by the last scan.</summary>
    public int NearbyFishCount { get; private set; }

    public int Attempts { get; private set; }

    public int Caught { get; private set; }

    // Tunables — persisted to Kernel.Settings under "AutoFish.<name>" whenever they change.

    public float WaitBiteTimeout
    {
        get => waitBiteTimeout;
        set { waitBiteTimeout = value; Persist("AutoFish.WaitBiteTimeout", value); }
    }

    public float ReelMaxDuration
    {
        get => reelMaxDuration;
        set { reelMaxDuration = value; Persist("AutoFish.ReelMaxDuration", value); }
    }

    public float CooldownDuration
    {
        get => cooldownDuration;
        set { cooldownDuration = value; Persist("AutoFish.CooldownDuration", value); }
    }

    public float DetectRange
    {
        get => fishShadowDetectRange;
        set { fishShadowDetectRange = value; Persist("AutoFish.DetectRange", value); }
    }

    public float ReelHoldDuration
    {
        get => reelHoldDuration;
        set { reelHoldDuration = value; Persist("AutoFish.ReelHoldDuration", value); }
    }

    public float ReelPauseDuration
    {
        get => reelPauseDuration;
        set { reelPauseDuration = value; Persist("AutoFish.ReelPauseDuration", value); }
    }

    public bool AutoAim
    {
        get => autoAimEnabled;
        set { autoAimEnabled = value; Kernel.Settings.Set("AutoFish.AutoAim", value); Kernel.SaveSettings(); }
    }

    /// <summary>Human readable status for the UI ("Scanning (3)", "REEL HOLD 2.1s (0.4s)", "Cooldown 1.2s" …).</summary>
    public string StatusText
    {
        get
        {
            switch (State)
            {
                case FishingState.Idle:
                    return "空闲";
                case FishingState.Scanning:
                    return $"扫描中 ({NearbyFishCount})";
                case FishingState.Casting:
                    return "甩竿!";
                case FishingState.WaitingBite:
                {
                    string tag = StrugglingVfxVisible ? " [特效!]" : (FishingPanelVisible ? " [面板!]" : "");
                    return $"等待咬钩 {StateTime:F0}s{tag}";
                }
                case FishingState.Reeling:
                {
                    string phase = isHolding ? "按住" : "暂停";
                    return $"收线 {phase} {StateTime:F1}s ({cycleTimer:F1}s)";
                }
                case FishingState.Cooldown:
                    return $"冷却 {cooldownDuration - StateTime:F1}s";
                default:
                    return "?";
            }
        }
    }

    /// <summary>"Searching…" / "Locked (3.2m)" / "Locked".</summary>
    public string TargetInfo
    {
        get
        {
            if (targetFishShadow == null || !targetFishShadow.activeInHierarchy)
                return "搜索中...";
            GameObject root = Player.FindRoot();
            if (root != null)
            {
                float dist = Vector3.Distance(root.transform.position, targetFishShadow.transform.position);
                return $"已锁定 ({dist:F1}m)";
            }
            return "已锁定";
        }
    }

    public AutoFish()
    {
        HeartopiaToolkit.Core.Settings s = Kernel.Settings;
        waitBiteTimeout = s.GetFloat("AutoFish.WaitBiteTimeout", 30f);
        reelMaxDuration = s.GetFloat("AutoFish.ReelMaxDuration", 45f);
        cooldownDuration = s.GetFloat("AutoFish.CooldownDuration", 3f);
        fishShadowDetectRange = s.GetFloat("AutoFish.DetectRange", 5f);
        reelHoldDuration = s.GetFloat("AutoFish.ReelHoldDuration", 2.5f);
        reelPauseDuration = s.GetFloat("AutoFish.ReelPauseDuration", 0.5f);
        autoAimEnabled = s.GetBool("AutoFish.AutoAim", true);
    }

    private static void Persist(string key, float value)
    {
        Kernel.Settings.Set(key, value);
        Kernel.SaveSettings();
    }

    // ------------------------------------------------------------------
    // Public API
    // ------------------------------------------------------------------

    /// <summary>Call once per frame. Watches the toggle hotkey, then advances the state machine while enabled.</summary>
    public void Update()
    {
        HandleHotkey();
        if (!Enabled)
            return;

        switch (State)
        {
            case FishingState.Idle:
                TransitionTo(FishingState.Scanning);
                break;
            case FishingState.Scanning:
                UpdateScanning();
                break;
            case FishingState.Casting:
                UpdateCasting();
                break;
            case FishingState.WaitingBite:
                UpdateWaitingBite();
                break;
            case FishingState.Reeling:
                UpdateReeling();
                break;
            case FishingState.Cooldown:
                UpdateCooldown();
                break;
        }
    }

    /// <summary>Enable → starts a new round in Scanning. Disable → ForceStop().</summary>
    public void Toggle()
    {
        Enabled = !Enabled;
        if (Enabled)
        {
            Kernel.Log("[自动钓鱼] 已开启");
            TransitionTo(FishingState.Scanning);
        }
        else
        {
            Kernel.Log("[自动钓鱼] 已关闭");
            ForceStop();
        }
    }

    /// <summary>Disables the machine, releases every held UI button, clears all fishing input flags and resets edge-detect state.</summary>
    public void ForceStop()
    {
        Enabled = false;
        DoRelease();
        ClearAllFlags();
        State = FishingState.Idle;
        targetFishShadow = null;
        nearbyFishShadows.Clear();
        biteConfirmCount = 0;
        holdSent = false;
        castClickDone = false;
        fishingPanelWasActive = false;
        vfxActiveAtCastStart = false;
        vfxBecameInactive = false;
    }

    public void ResetStats()
    {
        Attempts = 0;
        Caught = 0;
    }

    private void HandleHotkey()
    {
        // While a key is being rebound (any action) the press belongs to the rebinding flow, not to toggling.
        if (Hotkeys.IsListening)
            return;
        if (Input.GetKeyDown(Kernel.Settings.Keybinds.AutoFish))
            Toggle();
    }

    // ------------------------------------------------------------------
    // State handlers
    // ------------------------------------------------------------------

    private void UpdateScanning()
    {
        if (Time.unscaledTime - lastScanTime < SCAN_INTERVAL)
            return;
        lastScanTime = Time.unscaledTime;
        ScanForFishShadows();
        if (NearbyFishCount > 0)
        {
            Attempts++;
            TransitionTo(FishingState.Casting);
        }
    }

    private void UpdateCasting()
    {
        float t = StateTime;

        if (AutoAim && targetFishShadow == null)
        {
            ClearAllFlags();
            TransitionTo(FishingState.Scanning);
            return;
        }

        if (AutoAim && targetFishShadow != null && t < AIM_DURATION)
            AimPlayerAtFish();

        float delay = AutoAim ? AIM_DURATION : 0f;

        if (!castClickDone && t >= delay)
        {
            castClickDone = true;
            // Cast: F press (held ~0.15s) + click every plausible cast button.
            InputSim.FishFDown = true;
            foreach (GameObject btn in FindCastButtons())
            {
                try { ClickButtonOnce(btn); }
                catch { }
            }
        }

        if (castClickDone && t >= delay + CAST_KEY_HOLD && InputSim.FishFDown)
            InputSim.FishFDown = false;

        if (castClickDone && t >= delay + CAST_VERIFY_DELAY)
        {
            bool panel = IsFishingPanelActive();
            if (panel && !fishingPanelWasActive)
            {
                Kernel.Log("[自动钓鱼] 甩竿成功 - 钓鱼面板已出现 (边缘检测), 等待咬钩...");
                ClearAllFlags();
                TransitionTo(FishingState.WaitingBite);
                return;
            }
        }

        float castTimeout = fishingPanelWasActive ? CAST_TIMEOUT_PANEL_WAS_ACTIVE : CAST_TIMEOUT_PANEL_NOT_ACTIVE;
        if (!castClickDone || t < delay + castTimeout)
            return;

        bool panelNow = IsFishingPanelActive();
        float targetDist = -1f;
        if (targetFishShadow != null)
        {
            GameObject root = Player.FindRoot();
            if (root != null)
                targetDist = Vector3.Distance(root.transform.position, targetFishShadow.transform.position);
        }

        if (!panelNow)
        {
            Kernel.Log($"[自动钓鱼] 甩竿失败 - 未出现钓鱼面板 (鱼距离: {targetDist:F1}m), 进入冷却.");
            ClearAllFlags();
            TransitionTo(FishingState.Cooldown);
        }
        else
        {
            Kernel.Log("[自动钓鱼] 甩竿 → 等待咬钩 (面板已激活)");
            ClearAllFlags();
            TransitionTo(FishingState.WaitingBite);
        }
    }

    private void AimPlayerAtFish()
    {
        if (targetFishShadow == null || !targetFishShadow.activeInHierarchy)
            return;
        try
        {
            GameObject root = Player.FindRoot();
            if (root == null)
                return;
            Vector3 dir = targetFishShadow.transform.position - root.transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.1f)
                root.transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
        }
        catch { }
    }

    private void UpdateWaitingBite()
    {
        float t = StateTime;
        bool panel = IsFishingPanelActive();

        // Strongest signal: the FishingPanel appearing where there was none → instant reel.
        if (panel && !fishingPanelWasActive)
        {
            Kernel.Log($"[自动钓鱼] 钓鱼面板在 {t:F2}s 出现 - 立即收线!");
            biteConfirmCount = 0;
            TransitionTo(FishingState.Reeling);
            return;
        }

        if (t >= MIN_WAIT_BEFORE_VFX_CHECK)
        {
            if (t >= STALE_VFX_RESET_TIME && vfxActiveAtCastStart && !vfxBecameInactive)
            {
                Kernel.Log("[自动钓鱼] 特效 8s 未变化 - 重置边缘检测");
                vfxActiveAtCastStart = false;
                vfxBecameInactive = true;
            }

            if (IsFishBitingEdgeDetect())
            {
                biteConfirmCount++;
                if (biteConfirmCount >= BITE_CONFIRM_THRESHOLD)
                {
                    Kernel.Log($"[自动钓鱼] 咬钩特效已确认 ({biteConfirmCount}x) 于 {t:F2}s - 收线!");
                    biteConfirmCount = 0;
                    TransitionTo(FishingState.Reeling);
                    return;
                }
            }
            else if (biteConfirmCount > 0)
            {
                biteConfirmCount = 0;
            }
        }

        if (t >= WaitBiteTimeout)
        {
            biteConfirmCount = 0;
            if (IsFishingPanelActive())
            {
                Kernel.Log("[自动钓鱼] 咬钩超时, 但钓鱼面板仍激活 - 尝试收线!");
                TransitionTo(FishingState.Reeling);
            }
            else
            {
                Kernel.Log("[自动钓鱼] 咬钩超时, 未检测到面板. 进入冷却.");
                TransitionTo(FishingState.Cooldown);
            }
        }
    }

    private void UpdateReeling()
    {
        float t = StateTime;
        float dt = Time.unscaledDeltaTime;

        if (t >= ReelMaxDuration)
        {
            DoRelease();
            ClearAllFlags();
            Caught++;
            Kernel.Log($"[自动钓鱼] 收线时长已达上限. 钓获: {Caught}");
            TransitionTo(FishingState.Cooldown);
            return;
        }

        bool fishGone = targetFishShadow == null || !targetFishShadow.activeInHierarchy;
        bool panel = IsFishingPanelActive();

        // Fish shadow gone or panel closed after >3s of reeling == caught.
        if ((fishGone || !panel) && t > CATCH_SIGNAL_MIN_TIME)
        {
            DoRelease();
            ClearAllFlags();
            Caught++;
            targetFishShadow = null;
            nearbyFishShadows.Clear();
            biteConfirmCount = 0;
            holdSent = false;
            castClickDone = false;
            fishingPanelWasActive = false;
            vfxActiveAtCastStart = false;
            vfxBecameInactive = false;
            Kernel.Log($"[自动钓鱼] ==== 钓到鱼了! 冷却后重新扫描 ==== 合计: {Caught}");
            TransitionTo(FishingState.Cooldown);
            return;
        }

        if (fishGone)
        {
            DoRelease();
            ClearAllFlags();
            return;
        }

        // Hold / pause duty cycle.
        cycleTimer += dt;
        if (isHolding && cycleTimer >= ReelHoldDuration)
        {
            isHolding = false;
            cycleTimer = 0f;
            DoRelease();
            ClearAllFlags();
            holdSent = false;
            return;
        }
        if (!isHolding && cycleTimer >= ReelPauseDuration)
        {
            isHolding = true;
            cycleTimer = 0f;
            holdSent = false;
        }
        if (!isHolding)
            return;

        // Reel combo: F held + mouse button 0 held, plus UI pointer-down on every reel button for the first frame.
        InputSim.Mouse0 = true;
        if (!holdSent)
        {
            InputSim.FishFDown = true;
            InputSim.Mouse0Down = true;
            List<GameObject> reelButtons = FindReelButtons();
            if (reelButtons.Count > 0)
                DoHoldDown(reelButtons);
            holdSent = true;
        }
        else
        {
            InputSim.FishFDown = false;
            InputSim.Mouse0Down = false;
        }
    }

    private void UpdateCooldown()
    {
        if (StateTime < CooldownDuration)
            return;

        DoRelease();
        ClearAllFlags();
        targetFishShadow = null;
        nearbyFishShadows.Clear();
        biteConfirmCount = 0;
        holdSent = false;
        castClickDone = false;
        fishingPanelWasActive = false;
        vfxActiveAtCastStart = false;
        vfxBecameInactive = false;
        IsFishingPanelActive(); // refresh the public FishingPanelVisible flag
        Kernel.Log("[自动钓鱼] ==== 新一轮: 所有状态已重置 ====");
        TransitionTo(FishingState.Scanning);
    }

    private void TransitionTo(FishingState newState)
    {
        FishingState prev = State;
        State = newState;
        stateStartTime = Time.unscaledTime;

        switch (newState)
        {
            case FishingState.Reeling:
                holdSent = false;
                cycleTimer = 0f;
                isHolding = true;
                break;
            case FishingState.Scanning:
                targetFishShadow = null;
                nearbyFishShadows.Clear();
                lastScanTime = 0f;
                break;
            case FishingState.Casting:
                castClickDone = false;
                vfxActiveAtCastStart = IsStrugglingVfxActiveRaw();
                vfxBecameInactive = !vfxActiveAtCastStart;
                fishingPanelWasActive = IsFishingPanelActive();
                break;
            case FishingState.WaitingBite:
                fishingPanelWasActive = IsFishingPanelActive();
                vfxActiveAtCastStart = IsStrugglingVfxActiveRaw();
                vfxBecameInactive = !vfxActiveAtCastStart;
                biteConfirmCount = 0;
                Kernel.Log($"[自动钓鱼] 开始等待咬钩: 面板先前激活={fishingPanelWasActive}, 起始时特效={vfxActiveAtCastStart}");
                break;
        }

        if (newState == FishingState.Cooldown || newState == FishingState.Idle)
        {
            DoRelease();
            ClearAllFlags();
        }

        Kernel.Log($"[自动钓鱼] {StateName(prev)} -> {StateName(newState)}");
    }

    // ------------------------------------------------------------------
    // Detection helpers
    // ------------------------------------------------------------------

    private bool IsFishingPanelActive()
    {
        GameObject panel = GameObject.Find(FishingPanelPath);
        if (panel != null && panel.activeInHierarchy)
        {
            FishingPanelVisible = true;
            return true;
        }
        try
        {
            GameObject status = GameObject.Find(StatusRootPath);
            if (status != null)
            {
                for (int i = 0; i < status.transform.childCount; i++)
                {
                    Transform child = status.transform.GetChild(i);
                    if (child == null || !child.gameObject.activeInHierarchy)
                        continue;
                    string name = child.name.ToLower();
                    if (name.Contains("fishing") && name.Contains("panel"))
                    {
                        FishingPanelVisible = true;
                        return true;
                    }
                }
            }
        }
        catch { }
        FishingPanelVisible = false;
        return false;
    }

    private static bool HasNonZeroPosition(GameObject go)
    {
        Vector3 p = go.transform.position;
        return p.x != 0f || p.y != 0f || p.z != 0f;
    }

    /// <summary>Named VFX lookup first, then a fallback sweep over every active GameObject.</summary>
    private static bool ScanStrugglingVfx()
    {
        for (int i = 0; i < StrugglingVfxNames.Length; i++)
        {
            GameObject go = GameObject.Find(StrugglingVfxNames[i]);
            if (go != null && go.activeInHierarchy && HasNonZeroPosition(go))
                return true;
        }
        try
        {
            foreach (GameObject go in UnityEngine.Object.FindObjectsOfType<GameObject>())
            {
                if (go == null || !go.activeInHierarchy)
                    continue;
                string name = go.name.ToLower();
                if (name.StartsWith("p_vfx_fishing_") && (name.Contains("struggling") || name.Contains("bite")) && HasNonZeroPosition(go))
                    return true;
            }
        }
        catch { }
        return false;
    }

    /// <summary>Raw probe: does not touch <see cref="StrugglingVfxVisible"/>.</summary>
    private static bool IsStrugglingVfxActiveRaw() => ScanStrugglingVfx();

    /// <summary>Probe that also refreshes <see cref="StrugglingVfxVisible"/>.</summary>
    private bool IsStrugglingVfxActive()
    {
        StrugglingVfxVisible = ScanStrugglingVfx();
        return StrugglingVfxVisible;
    }

    /// <summary>Bite edge detection: panel appearance, or a VFX that was NOT already active when we cast.</summary>
    private bool IsFishBitingEdgeDetect()
    {
        bool panel = IsFishingPanelActive();
        if (!fishingPanelWasActive && panel)
        {
            Kernel.Log("[自动钓鱼] 通过钓鱼面板的出现检测到咬钩!");
            return true;
        }
        if (!IsStrugglingVfxActive())
        {
            if (vfxActiveAtCastStart && !vfxBecameInactive)
                vfxBecameInactive = true;
            return false;
        }
        if (vfxActiveAtCastStart && !vfxBecameInactive)
            return false;
        return true;
    }

    private void ScanForFishShadows()
    {
        nearbyFishShadows.Clear();
        targetFishShadow = null;

        GameObject root = Player.FindRoot();
        if (root == null)
        {
            // (Original returned here with a stale count, which made Scanning re-enter Casting forever.)
            NearbyFishCount = 0;
            return;
        }

        Vector3 playerPos = root.transform.position;
        try
        {
            foreach (GameObject go in UnityEngine.Object.FindObjectsOfType<GameObject>())
            {
                if (go == null || !go.activeInHierarchy)
                    continue;
                string name = go.name;
                if (name.StartsWith("p_fishshadow_shadow_") && name.EndsWith("(Clone)") && Vector3.Distance(playerPos, go.transform.position) <= fishShadowDetectRange)
                    nearbyFishShadows.Add(go);
            }
        }
        catch (Exception ex)
        {
            Kernel.LogWarn("[自动钓鱼] 扫描: " + ex.Message);
        }

        NearbyFishCount = nearbyFishShadows.Count;
        if (nearbyFishShadows.Count == 0)
            return;

        float best = float.MaxValue;
        foreach (GameObject fish in nearbyFishShadows)
        {
            if (fish == null)
                continue;
            float d = Vector3.Distance(playerPos, fish.transform.position);
            if (d < best)
            {
                best = d;
                targetFishShadow = fish;
            }
        }
    }

    // ------------------------------------------------------------------
    // Input flag management
    // ------------------------------------------------------------------

    /// <summary>
    /// Clears only the fishing-owned InputSim flags (never InputSim.ClearAll(), which would stomp on the
    /// resource-farm F flags). FHold/FDown/FUp are deliberately left alone.
    /// </summary>
    private static void ClearAllFlags()
    {
        InputSim.FishFDown = false;
        InputSim.Mouse0 = false;
        InputSim.Mouse0Down = false;
        InputSim.Mouse0Up = false;
        InputSim.OverrideMouse = false;
        InputSim.MousePos = Vector3.zero;
        InputSim.WHold = false;
        InputSim.AHold = false;
        InputSim.SHold = false;
        InputSim.DHold = false;
        InputSim.WDown = false;
        InputSim.ADown = false;
        InputSim.SDown = false;
        InputSim.DDown = false;
    }

    // ------------------------------------------------------------------
    // UI interaction helpers (ExecuteEvents based, 1:1 with the original)
    // ------------------------------------------------------------------

    private static List<GameObject> FindActiveByPaths(string[] paths)
    {
        List<GameObject> list = new List<GameObject>();
        for (int i = 0; i < paths.Length; i++)
        {
            GameObject go = GameObject.Find(paths[i]);
            if (go != null && go.activeInHierarchy)
                list.Add(go);
        }
        return list;
    }

    private static List<GameObject> FindCastButtons() => FindActiveByPaths(CastButtonPaths);

    private static List<GameObject> FindReelButtons()
    {
        List<GameObject> list = FindActiveByPaths(ReelButtonPaths);

        try
        {
            GameObject panel = GameObject.Find(FishingPanelPath);
            if (panel != null)
                ScanPanelForButtons(panel, list);
        }
        catch { }

        if (list.Count == 0)
        {
            try
            {
                GameObject status = GameObject.Find(StatusRootPath);
                if (status != null)
                {
                    for (int i = 0; i < status.transform.childCount; i++)
                    {
                        Transform child = status.transform.GetChild(i);
                        if (child == null || !child.gameObject.activeInHierarchy)
                            continue;
                        string name = child.name.ToLower();
                        if (name.Contains("fishing") || name.Contains("reel") || name.Contains("pull") || name.Contains("skill_main"))
                            ScanPanelForButtons(child.gameObject, list);
                    }
                }
            }
            catch { }
        }

        if (list.Count == 0)
        {
            try
            {
                GameObject uiRoot = GameObject.Find(UiRootPath);
                if (uiRoot != null)
                {
                    foreach (Transform tr in uiRoot.GetComponentsInChildren<Transform>(false))
                    {
                        if (tr == null || !tr.gameObject.activeInHierarchy)
                            continue;
                        string name = tr.name.ToLower();
                        if (name.Contains("skill_main_hold") || (name.Contains("fishing") && (name.Contains("hold") || name.Contains("reel") || name.Contains("joy"))))
                        {
                            if (!list.Contains(tr.gameObject))
                                list.Add(tr.gameObject);
                            ScanPanelForButtons(tr.gameObject, list);
                        }
                    }
                }
            }
            catch { }
        }

        return list;
    }

    private static void ScanPanelForButtons(GameObject panel, List<GameObject> btns)
    {
        try
        {
            foreach (Selectable sel in panel.GetComponentsInChildren<Selectable>(false))
            {
                if (sel != null && sel.gameObject.activeInHierarchy && !btns.Contains(sel.gameObject))
                    btns.Add(sel.gameObject);
            }
            foreach (EventTrigger trigger in panel.GetComponentsInChildren<EventTrigger>(false))
            {
                if (trigger != null && trigger.gameObject.activeInHierarchy && !btns.Contains(trigger.gameObject))
                    btns.Add(trigger.gameObject);
            }
            foreach (Transform tr in panel.GetComponentsInChildren<Transform>(false))
            {
                if (tr == null || !tr.gameObject.activeInHierarchy)
                    continue;
                string name = tr.name.ToLower();
                if ((name.Contains("joy") || name.Contains("hold") || name.Contains("skill") || name.Contains("normal") || name.Contains("icon")) && !btns.Contains(tr.gameObject))
                    btns.Add(tr.gameObject);
            }
        }
        catch { }
    }

    /// <summary>Full click sequence on one target: enter → down → up → click (target + hierarchy) → Button.onClick.</summary>
    private static void ClickButtonOnce(GameObject target)
    {
        PointerEventData data = MakePointerData(target);
        ExecuteEvents.Execute<IPointerEnterHandler>(target, data, ExecuteEvents.pointerEnterHandler);
        ExecuteEvents.Execute<IPointerDownHandler>(target, data, ExecuteEvents.pointerDownHandler);
        ExecuteEvents.Execute<IPointerUpHandler>(target, data, ExecuteEvents.pointerUpHandler);
        ExecuteEvents.Execute<IPointerClickHandler>(target, data, ExecuteEvents.pointerClickHandler);
        ExecuteEvents.ExecuteHierarchy<IPointerDownHandler>(target, data, ExecuteEvents.pointerDownHandler);
        ExecuteEvents.ExecuteHierarchy<IPointerUpHandler>(target, data, ExecuteEvents.pointerUpHandler);
        ExecuteEvents.ExecuteHierarchy<IPointerClickHandler>(target, data, ExecuteEvents.pointerClickHandler);
        Button button = target.GetComponent<Button>();
        if (button != null && button.interactable)
            button.onClick.Invoke();
    }

    /// <summary>Pointer-down (plus begin-drag) on every target; remembers what was pressed so DoRelease can lift it.</summary>
    private void DoHoldDown(List<GameObject> targets)
    {
        DoRelease();
        foreach (GameObject target in targets)
        {
            try
            {
                PointerEventData data = MakePointerData(target);
                ExecuteEvents.Execute<IPointerEnterHandler>(target, data, ExecuteEvents.pointerEnterHandler);
                if (ExecuteEvents.Execute<IPointerDownHandler>(target, data, ExecuteEvents.pointerDownHandler))
                {
                    heldButtons.Add(target);
                    heldPointerDatas.Add(data);
                }
                GameObject hierarchyTarget = ExecuteEvents.ExecuteHierarchy<IPointerDownHandler>(target, data, ExecuteEvents.pointerDownHandler);
                if (hierarchyTarget != null && hierarchyTarget != target)
                {
                    heldButtons.Add(hierarchyTarget);
                    heldPointerDatas.Add(data);
                }
                ExecuteEvents.Execute<IBeginDragHandler>(target, data, ExecuteEvents.beginDragHandler);
            }
            catch { }
        }
    }

    /// <summary>Releases every button pressed by DoHoldDown (up → end-drag → exit).</summary>
    private void DoRelease()
    {
        for (int i = 0; i < heldButtons.Count; i++)
        {
            try
            {
                if (heldButtons[i] == null)
                    continue;
                PointerEventData data = i < heldPointerDatas.Count ? heldPointerDatas[i] : MakePointerData(heldButtons[i]);
                ExecuteEvents.Execute<IPointerUpHandler>(heldButtons[i], data, ExecuteEvents.pointerUpHandler);
                ExecuteEvents.Execute<IEndDragHandler>(heldButtons[i], data, ExecuteEvents.endDragHandler);
                ExecuteEvents.Execute<IPointerExitHandler>(heldButtons[i], data, ExecuteEvents.pointerExitHandler);
            }
            catch { }
        }
        heldButtons.Clear();
        heldPointerDatas.Clear();
    }

    private static PointerEventData MakePointerData(GameObject target)
    {
        Vector2 pos = Vector2.zero;
        RectTransform rectTransform = target.GetComponent<RectTransform>();
        if (rectTransform != null)
            pos = new Vector2(rectTransform.position.x, rectTransform.position.y);

        PointerEventData data = new PointerEventData(EventSystem.current);
        data.button = PointerEventData.InputButton.Left;
        data.position = pos;
        data.pressPosition = pos;
        data.pointerPress = target;
        data.rawPointerPress = target;
        data.pointerEnter = target;
        data.clickCount = 1;
        data.eligibleForClick = true;
        // 不设置 pointerCurrentRaycast / pointerPressRaycast：互操作程序集里 RaycastResult 是引用类型，
        // new/default 出来的对象在 Il2Cpp 侧不是有效结构体，原版 WEALLSKID 同样没有设置。
        return data;
    }
}
