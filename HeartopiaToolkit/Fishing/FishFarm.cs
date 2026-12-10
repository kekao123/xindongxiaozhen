using System;
using MelonLoader;
using UnityEngine;
using HeartopiaToolkit.Core;

namespace HeartopiaToolkit.Fishing;

/// <summary>
/// Fish-spot farm (port of WEALLSKID <c>AutoFishFarm</c>).
/// Teleports through 74 hardcoded waterfront spots, lets <see cref="AutoFish"/> scan/fish each one,
/// and moves on after a catch, a scan timeout, or a 2-minute fishing timeout.
/// </summary>
public class FishFarm
{
    public enum FarmState
    {
        Idle,
        TeleportToSpot,
        WaitAfterTeleport,
        ScanningForFish,
        FishingAtSpot,
        PostCatch
    }

    private const float FISHING_TIMEOUT = 120f;

    /// <summary>Hardcoded fishing spots (x, y, z) walked in order, wrapping around.</summary>
    public static readonly Vector3[] Spots =
    {
        new Vector3(7.6f, 23.7f, 80.9f),
        new Vector3(-31f, 20.4f, 86.7f),
        new Vector3(-69.7f, 20.1f, 85.1f),
        new Vector3(-75.2f, 20.3f, 83.8f),
        new Vector3(-73.1f, 20f, 102.5f),
        new Vector3(-88.1f, 20f, 100.9f),
        new Vector3(-91.6f, 20.2f, 101.6f),
        new Vector3(-99.4f, 20f, 112.8f),
        new Vector3(-106.9f, 19.8f, 117.7f),
        new Vector3(-119.2f, 19.5f, 120f),
        new Vector3(-75.9f, 24.9f, 57.2f),
        new Vector3(-81.5f, 25.1f, 58f),
        new Vector3(-93.2f, 25f, 58.3f),
        new Vector3(-100.7f, 25.3f, 53.7f),
        new Vector3(-104.5f, 24.9f, 47.1f),
        new Vector3(-98f, 24.9f, 41.2f),
        new Vector3(-103.2f, 19.3f, -41.6f),
        new Vector3(-103.2f, 19.3f, -47.9f),
        new Vector3(-99f, 19.3f, -53.7f),
        new Vector3(-86f, 19.6f, -56.8f),
        new Vector3(-87.5f, 19.7f, -49.6f),
        new Vector3(-90.4f, 19.4f, -47.3f),
        new Vector3(-63.8f, 17.4f, -85.4f),
        new Vector3(-72.2f, 18.4f, -78.8f),
        new Vector3(-85.2f, 18.5f, -81.1f),
        new Vector3(-136f, 10.8f, -164.4f),
        new Vector3(80.3f, 21.7f, 2f),
        new Vector3(83.4f, 21.6f, 9.2f),
        new Vector3(83.2f, 21.6f, 14.3f),
        new Vector3(79f, 22f, 28.6f),
        new Vector3(81.1f, 22.2f, 33.5f),
        new Vector3(79.3f, 22.1f, 40.1f),
        new Vector3(78.9f, 21.8f, 47.1f),
        new Vector3(74.9f, 21.8f, 59.4f),
        new Vector3(74.8f, 21.5f, -22.9f),
        new Vector3(70.7f, 21.5f, -37.1f),
        new Vector3(65.2f, 21.5f, -33f),
        new Vector3(177.1f, 31.2f, 94.4f),
        new Vector3(181.8f, 31.2f, 89.2f),
        new Vector3(177.2f, 31.4f, 82.7f),
        new Vector3(158.5f, 21.1f, 19.7f),
        new Vector3(156.3f, 21.3f, 11.9f),
        new Vector3(166.4f, 21.2f, 3.1f),
        new Vector3(-34.8f, 10.6f, -142.6f),
        new Vector3(-30f, 11.3f, 154.9f),
        new Vector3(-39.6f, 11.3f, -161f),
        new Vector3(-30.5f, 10.8f, 130.2f),
        new Vector3(-23.7f, 11f, 131.1f),
        new Vector3(-17.9f, 11.1f, -134.8f),
        new Vector3(-11.2f, 10.7f, -134.6f),
        new Vector3(-5.4f, 11f, -148.6f),
        new Vector3(-3.9f, 10.9f, -155.1f),
        new Vector3(-2.6f, 10.9f, -158.5f),
        new Vector3(2.8f, 10.9f, -159.8f),
        new Vector3(11.1f, 10.7f, -154.1f),
        new Vector3(19.6f, 10.6f, -155.7f),
        new Vector3(25.1f, 10.7f, -155.8f),
        new Vector3(27.4f, 10.8f, -154f),
        new Vector3(42.5f, 11.1f, -166.9f),
        new Vector3(30f, 12.4f, -168.6f),
        new Vector3(17.1f, 11.5f, -173.7f),
        new Vector3(16f, 11.5f, -174.1f),
        new Vector3(15.3f, 11.5f, -175.9f),
        new Vector3(16.2f, 11.5f, -177.3f),
        new Vector3(22.5f, 10.5f, -178.1f),
        new Vector3(22.8f, 10.5f, -180f),
        new Vector3(22.7f, 10.6f, -182.6f),
        new Vector3(26.9f, 11.5f, -186.9f),
        new Vector3(23.5f, 11.5f, -187.6f),
        new Vector3(20.2f, 11.5f, -188.3f),
        new Vector3(18.2f, 11.5f, -189.6f),
        new Vector3(15.7f, 11.5f, -188.9f),
        new Vector3(16f, 11.5f, -186.6f),
        new Vector3(18f, 11.5f, -186.2f)
    };

    private readonly AutoFish fish;

    private float stateStartTime;
    private int caughtCountAtStart;

    // Tunable backing fields (loaded from Kernel.Settings in the ctor).
    private float scanTimeout;
    private float teleportDelay;
    private float postCatchDelay;

    // ------------------------------------------------------------------
    // Public surface
    // ------------------------------------------------------------------

    public bool Enabled { get; private set; }

    public FarmState State { get; private set; }

    public float StateTime => Time.unscaledTime - stateStartTime;

    public int CurrentSpotIndex { get; private set; }

    public int SpotsVisited { get; private set; }

    public int SpotsWithFish { get; private set; }

    public int TotalFishCaught { get; private set; }

    // Tunables — persisted to Kernel.Settings under "FishFarm.<name>" whenever they change.

    /// <summary>Seconds to wait for AutoFish to reach Casting/WaitingBite/Reeling before declaring a spot empty.</summary>
    public float ScanTimeout
    {
        get => scanTimeout;
        set { scanTimeout = value; Persist("FishFarm.ScanTimeout", value); }
    }

    /// <summary>Seconds to settle after a teleport before AutoFish is (re)started.</summary>
    public float TeleportDelay
    {
        get => teleportDelay;
        set { teleportDelay = value; Persist("FishFarm.TeleportDelay", value); }
    }

    /// <summary>Seconds to linger after a catch before moving to the next spot.</summary>
    public float PostCatchDelay
    {
        get => postCatchDelay;
        set { postCatchDelay = value; Persist("FishFarm.PostCatchDelay", value); }
    }

    public string StatusText
    {
        get
        {
            switch (State)
            {
                case FarmState.Idle:
                    return "空闲";
                case FarmState.TeleportToSpot:
                    return $"传送至钓点 #{CurrentSpotIndex + 1}";
                case FarmState.WaitAfterTeleport:
                    return $"到达中... {StateTime:F1}s";
                case FarmState.ScanningForFish:
                    return $"扫描钓点 #{CurrentSpotIndex + 1} ({StateTime:F0}s/{scanTimeout:F0}s)";
                case FarmState.FishingAtSpot:
                    return $"钓点 #{CurrentSpotIndex + 1} 钓鱼中...";
                case FarmState.PostCatch:
                    return "钓到鱼了! 前往下一处...";
                default:
                    return "?";
            }
        }
    }

    public FishFarm(AutoFish fishLogic)
    {
        fish = fishLogic;
        HeartopiaToolkit.Core.Settings s = Kernel.Settings;
        scanTimeout = s.GetFloat("FishFarm.ScanTimeout", 8f);
        teleportDelay = s.GetFloat("FishFarm.TeleportDelay", 2f);
        postCatchDelay = s.GetFloat("FishFarm.PostCatchDelay", 2f);
    }

    private static void Persist(string key, float value)
    {
        Kernel.Settings.Set(key, value);
        Kernel.SaveSettings();
    }

    // ------------------------------------------------------------------
    // Public API
    // ------------------------------------------------------------------

    /// <summary>Call once per frame; advances the farm state machine while enabled.</summary>
    public void Update()
    {
        if (!Enabled || fish == null)
            return;

        switch (State)
        {
            case FarmState.TeleportToSpot:
                DoTeleportToSpot();
                break;
            case FarmState.WaitAfterTeleport:
                UpdateWaitAfterTeleport();
                break;
            case FarmState.ScanningForFish:
                UpdateScanningForFish();
                break;
            case FarmState.FishingAtSpot:
                UpdateFishingAtSpot();
                break;
            case FarmState.PostCatch:
                UpdatePostCatch();
                break;
        }
    }

    /// <summary>Enable → resets counters and teleports to the current spot. Disable → Stop().</summary>
    public void Toggle()
    {
        Enabled = !Enabled;
        if (Enabled)
        {
            Kernel.Log("[钓点农场] 已启用 - 自动传送钓鱼已开始!");
            SpotsVisited = 0;
            SpotsWithFish = 0;
            TotalFishCaught = 0;
            TransitionTo(FarmState.TeleportToSpot);
        }
        else
        {
            Stop();
        }
    }

    /// <summary>Stops the farm and force-stops AutoFish if the farm left it running.</summary>
    public void Stop()
    {
        Enabled = false;
        State = FarmState.Idle;
        if (fish != null && fish.Enabled)
            fish.ForceStop();
        Kernel.Log("[钓点农场] 已停止");
    }

    // ------------------------------------------------------------------
    // State handlers
    // ------------------------------------------------------------------

    private void DoTeleportToSpot()
    {
        if (Spots.Length == 0)
            return;

        if (fish.Enabled)
            fish.ForceStop();

        Vector3 pos = Spots[CurrentSpotIndex];
        Kernel.Log($"[钓点农场] 传送至钓点 #{CurrentSpotIndex + 1}/{Spots.Length} ({pos.x:F1}, {pos.y:F1}, {pos.z:F1})");
        Teleport.To(pos);
        TransitionTo(FarmState.WaitAfterTeleport);
    }

    private void UpdateWaitAfterTeleport()
    {
        if (StateTime < TeleportDelay)
            return;

        caughtCountAtStart = fish.Caught;
        if (!fish.Enabled)
            fish.Toggle();
        Kernel.Log($"[钓点农场] 已到达钓点 #{CurrentSpotIndex + 1}, 正在扫描鱼群...");
        TransitionTo(FarmState.ScanningForFish);
    }

    private void UpdateScanningForFish()
    {
        if (fish.State == AutoFish.FishingState.Casting || fish.State == AutoFish.FishingState.WaitingBite || fish.State == AutoFish.FishingState.Reeling)
        {
            SpotsWithFish++;
            Kernel.Log($"[钓点农场] 钓点 #{CurrentSpotIndex + 1} 发现鱼! 开始钓鱼...");
            TransitionTo(FarmState.FishingAtSpot);
        }
        else if (StateTime >= ScanTimeout)
        {
            Kernel.Log($"[钓点农场] 钓点 #{CurrentSpotIndex + 1} 没有鱼, 前往下一处...");
            if (fish.Enabled)
                fish.ForceStop();
            MoveToNextSpot();
        }
    }

    private void UpdateFishingAtSpot()
    {
        if (fish.Caught > caughtCountAtStart)
        {
            TotalFishCaught++;
            Kernel.Log($"[钓点农场] 钓点 #{CurrentSpotIndex + 1} 钓到鱼! 合计: {TotalFishCaught}");
            if (fish.Enabled)
                fish.ForceStop();
            TransitionTo(FarmState.PostCatch);
        }
        else if (StateTime >= FISHING_TIMEOUT)
        {
            Kernel.Log("[钓点农场] 该钓点钓鱼超时, 前往下一处...");
            if (fish.Enabled)
                fish.ForceStop();
            MoveToNextSpot();
        }
    }

    private void UpdatePostCatch()
    {
        if (StateTime >= PostCatchDelay)
            MoveToNextSpot();
    }

    private void MoveToNextSpot()
    {
        CurrentSpotIndex = (CurrentSpotIndex + 1) % Spots.Length;
        SpotsVisited++;
        TransitionTo(FarmState.TeleportToSpot);
    }

    private void TransitionTo(FarmState newState)
    {
        State = newState;
        stateStartTime = Time.unscaledTime;
    }
}
