using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using MelonLoader;
using HeartopiaToolkit.Core;
using HeartopiaToolkit.UI;

namespace HeartopiaToolkit.Features
{
    /// <summary>
    /// Auto Resource Farm — rocks / ores / trees / rare trees / apple + orange trees.
    /// Random-order teleports to the available spawn points (per-type cooldowns + 10 s hide), on arrival simulates
    /// the F key (InputSim flags + a real WM_KEYDOWN/UP pair to the game window) and pointer-clicks the interact
    /// buttons for <see cref="ClickDuration"/> seconds, then marks the nearest resource as collected.
    /// Port of HeartopiaComplete.cs: ToggleResourceFarm … DirectClickGameButton (5387-5892), DrawResourceContent
    /// (3057-3276), hotkey (3869-3888). Teleport arrival is detected by watching Teleport.OverrideActive fall.
    /// </summary>
    public class ResourceFarmFeature : Feature
    {
        /// <summary>Hotkeys.Begin / KeybindsSection action id for the toggle key rebind.</summary>
        public const string HotkeyActionId = "ResourceFarm";
        private const int VK_F = 70;
        private const float HideDuration = 10f;     // marker stays hidden this long after a collect (even if cooldown reset)
        private const float MatchRadiusSqr = 25f;    // 5 m: nearest resource within this distance is marked collected

        // ------------------------------------------------------------------ spawn tables (original RockPositions … OrangeTreePositions)
        private static readonly Vector3[] RockPositions =
        {
            new Vector3(-31.7f, 20.1f, 115.2f), new Vector3(-10.3f, 21.4f, 107.6f), new Vector3(15.3f, 21.5f, 102.1f),
            new Vector3(47.9f, 21f, 96.7f), new Vector3(66.9f, 21.8f, 91.5f), new Vector3(66.7f, 20.5f, 138.9f),
            new Vector3(16.4f, 21.4f, 146.2f), new Vector3(-47.1f, 20f, 166.1f), new Vector3(-83.9f, 20.4f, 120.6f),
            new Vector3(-92f, 20.8f, 115.4f), new Vector3(-130.2f, 22.4f, 41.2f), new Vector3(-177f, 21.4f, 47.4f),
            new Vector3(-123.9f, 21.8f, -2f), new Vector3(-125.6f, 20f, -17.9f), new Vector3(-119.1f, 19.9f, -45.2f),
            new Vector3(-109.2f, 19.1f, -64f), new Vector3(-95.9f, 20f, -79.4f), new Vector3(95.9f, 23.4f, 70.6f),
            new Vector3(142.1f, 23f, 66f), new Vector3(97.4f, 22.7f, 50.6f)
        };

        private static readonly Vector3[] OrePositions =
        {
            new Vector3(-152.3f, 21f, -86.1f), new Vector3(-131.3f, 19.2f, -70.4f), new Vector3(-169.3f, 19.9f, -34.2f),
            new Vector3(-145.2f, 20.2f, -16.8f), new Vector3(-175f, 20.4f, 6.4f), new Vector3(-144.1f, 20.7f, 28f),
            new Vector3(-178.4f, 21.4f, 66.3f), new Vector3(-98.6f, 20.3f, 171f), new Vector3(-74.1f, 20.1f, 149.6f),
            new Vector3(-26.9f, 20f, 161.5f), new Vector3(-22.6f, 20.1f, 131.4f), new Vector3(21.2f, 21.6f, 146.2f),
            new Vector3(35.3f, 21.2f, 127.2f), new Vector3(80.8f, 20.5f, 135.8f), new Vector3(141.5f, 23.1f, 78.5f),
            new Vector3(142f, 23.2f, 27.8f), new Vector3(130.8f, 21.6f, -6.6f), new Vector3(141.6f, 21.9f, -37.9f),
            new Vector3(110.5f, 20.9f, -63.4f), new Vector3(115.4f, 20.6f, -106.7f)
        };

        private static readonly Vector3[] TreePositions =
        {
            new Vector3(139.7f, 21.7f, -44.3f), new Vector3(144.5f, 22.2f, -42.1f), new Vector3(145.2f, 22.3f, -44.1f),
            new Vector3(141.8f, 21.8f, -49.3f), new Vector3(152.2f, 21.2f, -50f), new Vector3(156.8f, 21f, -38.4f),
            new Vector3(161.7f, 21f, -35.7f), new Vector3(160.8f, 21.1f, -32.6f), new Vector3(178.4f, 21.7f, -6.1f),
            new Vector3(183.2f, 22.5f, -13.3f), new Vector3(198.2f, 17.5f, -23.4f), new Vector3(200.2f, 17.3f, -22f),
            new Vector3(198.9f, 17.6f, -17.1f), new Vector3(171.6f, 21.3f, 6.5f), new Vector3(183.9f, 24.2f, 16f),
            new Vector3(190.4f, 24.1f, 22.4f), new Vector3(190.4f, 25.9f, 30.1f)
        };

        private static readonly Vector3[] RareTreePositions =
        {
            new Vector3(-91.5f, 20.4f, -83.1f), new Vector3(-64.1f, 20.4f, -68.5f), new Vector3(-123.1f, 27.3f, 100.8f),
            new Vector3(56f, 23.7f, -70.4f), new Vector3(-106.8f, 25.4f, 60.7f)
        };

        private static readonly Vector3[] AppleTreePositions =
        {
            new Vector3(141.7f, 22.9f, 74.7f), new Vector3(113.1f, 22.9f, 40.1f), new Vector3(141.4f, 22.9f, 18f),
            new Vector3(106f, 22.9f, 0.9f), new Vector3(105.5f, 21.5f, -14.9f), new Vector3(92.8f, 21.8f, -20.3f),
            new Vector3(131.1f, 21.4f, -41.9f), new Vector3(92.4f, 21.7f, -44.3f), new Vector3(109.2f, 21.4f, -52.8f),
            new Vector3(95.1f, 20.6f, -85.7f), new Vector3(73.2f, 20.6f, -78f), new Vector3(75.1f, 20.6f, -90.3f),
            new Vector3(18.3f, 21.6f, 146.7f), new Vector3(36.3f, 20.6f, 115.9f), new Vector3(43.7f, 20.5f, 98.5f),
            new Vector3(67.2f, 20.9f, 94.4f)
        };

        private static readonly Vector3[] OrangeTreePositions =
        {
            new Vector3(-107.4f, 19.1f, -67f), new Vector3(-139.3f, 19.4f, -105.9f), new Vector3(-159.4f, 20.2f, -64.3f),
            new Vector3(-120.4f, 20.2f, -29.9f), new Vector3(-123.6f, 20.2f, -22.8f), new Vector3(-125.4f, 21.4f, -8.9f),
            new Vector3(-121.1f, 22.2f, -6.1f), new Vector3(-174f, 20.4f, 9.2f), new Vector3(-155.7f, 20.8f, 30.5f),
            new Vector3(-127.4f, 23f, 40.5f), new Vector3(-131.6f, 22f, 69.8f), new Vector3(-131.2f, 22.3f, 76.4f),
            new Vector3(-95.8f, 20.6f, 118.4f), new Vector3(-81.6f, 20.7f, 118.4f), new Vector3(-67.1f, 20.4f, 139.4f),
            new Vector3(-32.8f, 20.2f, 160.3f)
        };

        // ------------------------------------------------------------------ interact paths clicked while F is held (original list, original order)
        // UiPaths.TrackingHarvest stops at CommonIconForInteract(Clone); the original clicks its icon@img@btn child,
        // and ExecuteEvents only bubbles upwards — so the full path is built here.
        private const string TrackingHarvestIcon =
            UiPaths.Tracking + "/tracking_bar@w/tracking_harvest@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn";

        private static readonly string[] InteractPaths =
        {
            UiPaths.JoyAni, UiPaths.JoyStick, UiPaths.JoyRoot,
            UiPaths.TrackingChop, UiPaths.TrackingMine, UiPaths.InteractBtn,
            UiPaths.QuickAction, TrackingHarvestIcon
        };

        // ------------------------------------------------------------------ targets
        public bool FarmRocks = true;
        public bool FarmOres = true;
        public bool FarmTrees = true;
        public bool FarmRareTrees = true;
        public bool FarmAppleTrees = true;
        public bool FarmOrangeTrees = true;

        // ------------------------------------------------------------------ per-type cooldowns: index -> Time.time when available again
        public readonly Dictionary<int, float> RockCooldowns = new Dictionary<int, float>();
        public readonly Dictionary<int, float> RockHideUntil = new Dictionary<int, float>();
        public float RockCooldownDuration = 300f;

        public readonly Dictionary<int, float> OreCooldowns = new Dictionary<int, float>();
        public readonly Dictionary<int, float> OreHideUntil = new Dictionary<int, float>();
        public float OreCooldownDuration = 300f;

        public readonly Dictionary<int, float> TreeCooldowns = new Dictionary<int, float>();
        public readonly Dictionary<int, float> TreeHideUntil = new Dictionary<int, float>();
        public float TreeCooldownDuration = 300f;

        public readonly Dictionary<int, float> RareTreeCooldowns = new Dictionary<int, float>();
        public readonly Dictionary<int, float> RareTreeHideUntil = new Dictionary<int, float>();
        public float RareTreeCooldownDuration = 600f;

        public readonly Dictionary<int, float> AppleTreeCooldowns = new Dictionary<int, float>();
        public readonly Dictionary<int, float> AppleTreeHideUntil = new Dictionary<int, float>();
        public float AppleTreeCooldownDuration = 300f;

        public readonly Dictionary<int, float> OrangeTreeCooldowns = new Dictionary<int, float>();
        public readonly Dictionary<int, float> OrangeTreeHideUntil = new Dictionary<int, float>();
        public float OrangeTreeCooldownDuration = 300f;

        // ------------------------------------------------------------------ tuning (persisted under "Resource.*")
        private float teleportDelay;
        /// <summary>Real seconds between teleports. Slider 2–15.</summary>
        public float TeleportDelay
        {
            get => teleportDelay;
            set { teleportDelay = Mathf.Clamp(value, 2f, 15f); Kernel.Settings.Set("Resource.TeleportDelay", teleportDelay); }
        }

        private float clickDuration;
        /// <summary>Real seconds the F key is pressed at each resource. Slider 1–10.</summary>
        public float ClickDuration
        {
            get => clickDuration;
            set { clickDuration = Mathf.Clamp(value, 1f, 10f); Kernel.Settings.Set("Resource.ClickDuration", clickDuration); }
        }

        private float arrivalDelay;
        /// <summary>Real seconds to wait after arrival before the first F press.</summary>
        public float ArrivalDelay
        {
            get => arrivalDelay;
            set { arrivalDelay = Mathf.Max(0f, value); Kernel.Settings.Set("Resource.ArrivalDelay", arrivalDelay); }
        }

        private float clickInterval;
        /// <summary>Kept for parity with the original (it never consumed this value; the F pattern is frame-based).</summary>
        public float ClickInterval
        {
            get => clickInterval;
            set { clickInterval = Mathf.Max(0f, value); Kernel.Settings.Set("Resource.ClickInterval", clickInterval); }
        }

        // ------------------------------------------------------------------ loop state
        private readonly System.Random rng = new System.Random();   // qualified: UnityEngine.Random is in scope too
        public readonly List<Vector3> MarkerPositions = new List<Vector3>();
        public readonly HashSet<int> VisitedMarkerIndices = new HashSet<int>();
        public int CurrentMarkerIndex { get; set; }
        private bool markersNeedShuffle = true;
        private int lastMarkerCount;

        private bool hasStartPosition;
        private Vector3 startPosition;
        private bool isReturningToStart;
        public Vector3? StartPosition => hasStartPosition ? startPosition : (Vector3?)null;

        /// <summary>A resource-farm teleport is in flight (Teleport.To frames still running).</summary>
        public bool IsTeleporting { get; private set; }
        /// <summary>Arrived; F is being pressed for ClickDuration seconds.</summary>
        public bool JustArrived { get; private set; }
        private float arrivalTime;
        private int fKeySimFrame;
        private float lastTeleportTime;
        private bool wasOverride;

        public int ClickCount { get; set; }
        public bool IsReturningToStart => isReturningToStart;

        public ResourceFarmFeature()
        {
            OwnTab("资源采集");
            Hotkeys.Bound += OnHotkeyBound;   // Toolkit dispatches finished rebinds centrally
            teleportDelay = Kernel.Settings.GetFloat("Resource.TeleportDelay", 3f);
            clickDuration = Kernel.Settings.GetFloat("Resource.ClickDuration", 3f);
            arrivalDelay = Kernel.Settings.GetFloat("Resource.ArrivalDelay", 0.5f);
            clickInterval = Kernel.Settings.GetFloat("Resource.ClickInterval", 0.1f);
        }

        // ================================================================== lifecycle
        public void Toggle() => Enabled = !Enabled;

        public override void OnEnable()
        {
            Kernel.Log("[资源采集] 已启用！请确保手持斧头/镐子!");
            ResetState();
        }

        public override void OnDisable()
        {
            Kernel.Log("[资源采集] 已关闭!");
            ResetState();
            JustArrived = false;
            IsTeleporting = false;
            ClearFKey();
            fKeySimFrame = 0;
        }

        private void ResetState()
        {
            hasStartPosition = false;
            CurrentMarkerIndex = 0;
            isReturningToStart = false;
            VisitedMarkerIndices.Clear();
            markersNeedShuffle = true;
        }

        private void ClearFKey()
        {
            InputSim.FHold = false;
            InputSim.FDown = false;
            InputSim.FUp = false;
        }

        /// <summary>Clears every resource cooldown / hide timer (and the Auto Farm mushroom cooldowns, as the original did).</summary>
        public void ResetAllCooldowns()
        {
            RockCooldowns.Clear(); RockHideUntil.Clear();
            OreCooldowns.Clear(); OreHideUntil.Clear();
            TreeCooldowns.Clear(); TreeHideUntil.Clear();
            RareTreeCooldowns.Clear(); RareTreeHideUntil.Clear();
            AppleTreeCooldowns.Clear(); AppleTreeHideUntil.Clear();
            OrangeTreeCooldowns.Clear(); OrangeTreeHideUntil.Clear();
            AutoFarmFeature farm = Kernel.Get<AutoFarmFeature>();
            if (farm != null) farm.ClearMushroomCooldowns();
            markersNeedShuffle = true;
            VisitedMarkerIndices.Clear();
            Kernel.Log("[资源采集] 所有冷却已重置!");
        }

        // ================================================================== per frame
        public override void OnUpdate()
        {
            HandleHotkey();

            // Arrival: the lead's frame override just finished for a teleport we started.
            bool overrideNow = Teleport.OverrideActive;
            if (wasOverride && !overrideNow && IsTeleporting)
            {
                IsTeleporting = false;
                OnTeleportArrived();
            }
            wasOverride = overrideNow;

            if (!Enabled) return;

            UpdateMarkerPositions();

            if (!overrideNow && !JustArrived && Time.unscaledTime - lastTeleportTime > TeleportDelay && MarkerPositions.Count > 0)
            {
                TeleportToNext();
                lastTeleportTime = Time.unscaledTime;
            }

            if (JustArrived)
            {
                float elapsed = Time.unscaledTime - arrivalTime;
                if (elapsed > ClickDuration)
                {
                    JustArrived = false;
                    ClearFKey();
                    fKeySimFrame = 0;
                    Vector3? pos = Player.Position;
                    if (pos.HasValue)
                    {
                        MarkResourceCollected(pos.Value);
                    }
                    Kernel.Log("[资源采集] F 键按压完成，准备前往下一个资源点");
                }
                else if (elapsed > ArrivalDelay)
                {
                    // 6-frame key pattern: down (counted) → held ×3 → up → idle.
                    fKeySimFrame++;
                    int phase = fKeySimFrame % 6;
                    if (phase == 0)
                    {
                        InputSim.FDown = true;
                        InputSim.FHold = true;
                        InputSim.FUp = false;
                        ClickCount++;
                    }
                    else if (phase <= 3)
                    {
                        InputSim.FDown = false;
                        InputSim.FHold = true;
                        InputSim.FUp = false;
                    }
                    else if (phase == 4)
                    {
                        InputSim.FDown = false;
                        InputSim.FHold = false;
                        InputSim.FUp = true;
                    }
                    else
                    {
                        ClearFKey();
                    }
                    DirectClickInteractButton();
                }
            }
            else if (InputSim.FHold || InputSim.FDown)
            {
                ClearFKey();
                fKeySimFrame = 0;
            }
        }

        private void HandleHotkey()
        {
            // Fallback only: Toolkit normally consumes Hotkeys.Poll and raises Hotkeys.Bound. If nobody has
            // consumed this frame's result yet, take it here so the rebind never gets lost.
            if (Hotkeys.IsListening && Hotkeys.PendingAction == HotkeyActionId)
            {
                if (Hotkeys.Poll(out string id, out KeyCode key)) ApplyHotkey(key);
                return;
            }
            if (!Hotkeys.IsListening && Input.GetKeyDown(Kernel.Settings.Keybinds.ResourceFarm))
            {
                Toggle();
            }
        }

        /// <summary>Toolkit → feature: a rebind started with Hotkeys.Begin(HotkeyActionId) finished.</summary>
        private void OnHotkeyBound(string actionId, KeyCode key)
        {
            if (actionId != HotkeyActionId) return;
            ApplyHotkey(key);
        }

        private void ApplyHotkey(KeyCode key)
        {
            if (key == KeyCode.None) return;   // ESC = cancel
            Kernel.Settings.Keybinds.ResourceFarm = key;
            Kernel.SaveSettings();
            Kernel.Log($"[资源采集] 热键已设置为: {key}");
        }

        /// <summary>Called once the teleport override frames have run out.</summary>
        public void OnTeleportArrived()
        {
            IsTeleporting = false;
            JustArrived = true;
            arrivalTime = Time.unscaledTime;
            Kernel.Log($"[资源采集] 已到达！将按 F 键 {ClickDuration}s（延迟 {ArrivalDelay}s 后）");
        }

        // ================================================================== markers
        /// <summary>Picks a random unvisited marker (or the start position once all were visited) and teleports there.</summary>
        private void TeleportToNext()
        {
            if (MarkerPositions.Count == 0 || Teleport.OverrideActive) return;
            if (!Player.TryGet(out GameObject root) || root == null)
            {
                Kernel.LogWarn("[资源采集] 未找到玩家!");
                return;
            }
            Vector3 position = root.transform.position;
            if (!hasStartPosition)
            {
                startPosition = position;
                hasStartPosition = true;
            }

            Vector3 targetPos;
            if (isReturningToStart)
            {
                targetPos = startPosition;
                isReturningToStart = false;
                VisitedMarkerIndices.Clear();
                markersNeedShuffle = true;
                CurrentMarkerIndex = -1;
                Kernel.Log("[资源采集] 正在返回起始位置...");
            }
            else
            {
                List<int> unvisited = new List<int>();
                for (int i = 0; i < MarkerPositions.Count; i++)
                {
                    if (!VisitedMarkerIndices.Contains(i)) unvisited.Add(i);
                }
                if (unvisited.Count == 0)
                {
                    isReturningToStart = true;
                    VisitedMarkerIndices.Clear();
                    markersNeedShuffle = true;
                    CurrentMarkerIndex = -1;
                    Kernel.Log($"[资源采集] 已访问全部 {MarkerPositions.Count} 个资源点！正在返回起点...");
                    return;
                }
                int idx = unvisited[rng.Next(0, unvisited.Count)];
                VisitedMarkerIndices.Add(idx);
                CurrentMarkerIndex = idx;
                targetPos = MarkerPositions[idx];
                isReturningToStart = false;
                Kernel.Log($"[资源采集] 正在传送到资源 {VisitedMarkerIndices.Count}/{MarkerPositions.Count} (索引:{idx})");
            }

            IsTeleporting = true;
            Teleport.To(targetPos);
        }

        /// <summary>Rebuilds the marker list from the enabled types (cooldown + hide filters); reshuffles when the set changes.</summary>
        public void UpdateMarkerPositions()
        {
            List<Vector3> list = new List<Vector3>();
            float time = Time.time;
            if (FarmRocks) AddAvailable(RockPositions, RockCooldowns, RockHideUntil, time, list);
            if (FarmOres) AddAvailable(OrePositions, OreCooldowns, OreHideUntil, time, list);
            if (FarmTrees) AddAvailable(TreePositions, TreeCooldowns, TreeHideUntil, time, list);
            if (FarmRareTrees) AddAvailable(RareTreePositions, RareTreeCooldowns, RareTreeHideUntil, time, list);
            if (FarmAppleTrees) AddAvailable(AppleTreePositions, AppleTreeCooldowns, AppleTreeHideUntil, time, list);
            if (FarmOrangeTrees) AddAvailable(OrangeTreePositions, OrangeTreeCooldowns, OrangeTreeHideUntil, time, list);

            if (list.Count != lastMarkerCount || markersNeedShuffle)
            {
                MarkerPositions.Clear();
                MarkerPositions.AddRange(list);
                lastMarkerCount = MarkerPositions.Count;

                // Fisher–Yates
                int n = MarkerPositions.Count;
                while (n > 1)
                {
                    n--;
                    int k = rng.Next(n + 1);
                    (MarkerPositions[k], MarkerPositions[n]) = (MarkerPositions[n], MarkerPositions[k]);
                }
                if (MarkerPositions.Count > 0 && CurrentMarkerIndex <= 0)
                {
                    CurrentMarkerIndex = rng.Next(0, MarkerPositions.Count) - 1;
                }
                markersNeedShuffle = false;
                VisitedMarkerIndices.Clear();
                Kernel.Log($"[资源采集] 已打乱标记顺序: {MarkerPositions.Count} 个可用");
            }
        }

        private static void AddAvailable(Vector3[] positions, Dictionary<int, float> cooldowns, Dictionary<int, float> hideUntil, float time, List<Vector3> list)
        {
            for (int i = 0; i < positions.Length; i++)
            {
                if ((!cooldowns.TryGetValue(i, out float until) || until <= time) &&
                    (!hideUntil.TryGetValue(i, out float hide) || hide <= time))
                {
                    list.Add(positions[i]);
                }
            }
        }

        public int GetResourceAvailableCount(Dictionary<int, float> cooldowns, int total)
        {
            int count = 0;
            float time = Time.time;
            for (int i = 0; i < total; i++)
            {
                if (!cooldowns.TryGetValue(i, out float until) || until <= time) count++;
            }
            return count;
        }

        public int GetTotalAvailableResources()
        {
            return GetResourceAvailableCount(RockCooldowns, RockPositions.Length)
                   + GetResourceAvailableCount(OreCooldowns, OrePositions.Length)
                   + GetResourceAvailableCount(TreeCooldowns, TreePositions.Length)
                   + GetResourceAvailableCount(RareTreeCooldowns, RareTreePositions.Length)
                   + GetResourceAvailableCount(AppleTreeCooldowns, AppleTreePositions.Length)
                   + GetResourceAvailableCount(OrangeTreeCooldowns, OrangeTreePositions.Length);
        }

        public string GetStatus()
        {
            if (!Enabled) return "已关闭";
            if (JustArrived) return "采集中...";
            if (IsTeleporting) return "传送中...";
            return "空闲";
        }

        // ================================================================== collecting
        /// <summary>Puts the nearest (≤ 5 m) index of every enabled type on cooldown and hides it for 10 s.</summary>
        private void MarkResourceCollected(Vector3 playerPos)
        {
            if (FarmRocks)
            {
                int i = FindClosestItemIndex(playerPos, RockPositions);
                if (i >= 0)
                {
                    RockCooldowns[i] = Time.time + RockCooldownDuration;
                    RockHideUntil[i] = Time.time + HideDuration;
                    Kernel.Log($"[资源采集] 岩石 #{i} 已采集，冷却 {RockCooldownDuration}s");
                }
            }
            if (FarmOres)
            {
                int i = FindClosestItemIndex(playerPos, OrePositions);
                if (i >= 0)
                {
                    OreCooldowns[i] = Time.time + OreCooldownDuration;
                    OreHideUntil[i] = Time.time + HideDuration;
                    Kernel.Log($"[资源采集] 矿石 #{i} 已采集，冷却 {OreCooldownDuration}s");
                }
            }
            if (FarmTrees)
            {
                int i = FindClosestItemIndex(playerPos, TreePositions);
                if (i >= 0)
                {
                    TreeCooldowns[i] = Time.time + TreeCooldownDuration;
                    TreeHideUntil[i] = Time.time + HideDuration;
                    Kernel.Log($"[资源采集] 树木 #{i} 已采集，冷却 {TreeCooldownDuration}s");
                }
            }
            if (FarmRareTrees)
            {
                int i = FindClosestItemIndex(playerPos, RareTreePositions);
                if (i >= 0)
                {
                    RareTreeCooldowns[i] = Time.time + RareTreeCooldownDuration;
                    RareTreeHideUntil[i] = Time.time + HideDuration;
                    Kernel.Log($"[资源采集] 稀有树 #{i} 已采集，冷却 {RareTreeCooldownDuration}s");
                }
            }
            if (FarmAppleTrees)
            {
                int i = FindClosestItemIndex(playerPos, AppleTreePositions);
                if (i >= 0)
                {
                    AppleTreeCooldowns[i] = Time.time + AppleTreeCooldownDuration;
                    AppleTreeHideUntil[i] = Time.time + HideDuration;
                    Kernel.Log($"[资源采集] 苹果树 #{i} 已采集，冷却 {AppleTreeCooldownDuration}s");
                }
            }
            if (FarmOrangeTrees)
            {
                int i = FindClosestItemIndex(playerPos, OrangeTreePositions);
                if (i >= 0)
                {
                    OrangeTreeCooldowns[i] = Time.time + OrangeTreeCooldownDuration;
                    OrangeTreeHideUntil[i] = Time.time + HideDuration;
                    Kernel.Log($"[资源采集] 橙子树 #{i} 已采集，冷却 {OrangeTreeCooldownDuration}s");
                }
            }
        }

        private static int FindClosestItemIndex(Vector3 playerPos, Vector3[] positions)
        {
            int result = -1;
            float best = MatchRadiusSqr;
            for (int i = 0; i < positions.Length; i++)
            {
                float sqr = (positions[i] - playerPos).sqrMagnitude;
                if (sqr < best) { best = sqr; result = i; }
            }
            return result;
        }

        /// <summary>Posts a real F down/up to the game window and pointer-clicks every active interact widget.</summary>
        private void DirectClickInteractButton()
        {
            try
            {
                try
                {
                    UiClick.PostKeyToGame(VK_F, true);
                    UiClick.PostKeyToGame(VK_F, false);
                }
                catch (Exception ex)
                {
                    Kernel.LogWarn("[资源采集] PostKey(F) 失败: " + ex.Message);
                }
                for (int i = 0; i < InteractPaths.Length; i++)
                {
                    if (string.IsNullOrEmpty(InteractPaths[i])) continue;
                    GameObject go = GameObject.Find(InteractPaths[i]);
                    if (go != null && go.activeInHierarchy) DirectClickGameButton(go);
                }
            }
            catch (Exception ex)
            {
                Kernel.LogWarn("[资源采集] 交互按钮点击失败: " + ex.Message);
            }
        }

        /// <summary>Full synthetic click on a UI widget: enter → down → up → click via ExecuteEvents, then Button.onClick.</summary>
        private static void DirectClickGameButton(GameObject buttonObj)
        {
            try
            {
                Vector2 pos = Vector2.zero;
                RectTransform rt = buttonObj.GetComponent<RectTransform>();
                if (rt != null)
                {
                    Vector3 p = rt.position;
                    pos = new Vector2(p.x, p.y);
                }
                PointerEventData pd = new PointerEventData(EventSystem.current);
                pd.button = PointerEventData.InputButton.Left;
                pd.position = pos;
                pd.pressPosition = pos;
                pd.pointerPress = buttonObj;
                pd.rawPointerPress = buttonObj;
                pd.pointerEnter = buttonObj;
                pd.clickCount = 1;
                pd.eligibleForClick = true;
                // 注意：不要碰 pd.pointerCurrentRaycast / pointerPressRaycast —— 互操作程序集里 RaycastResult 是引用类型，
                // default 得到 null，赋值字段会 NullReferenceException（原版 WEALLSKID 也没有设置这两项）。

                ExecuteEvents.Execute<IPointerEnterHandler>(buttonObj, (BaseEventData)pd, ExecuteEvents.pointerEnterHandler);
                ExecuteEvents.Execute<IPointerDownHandler>(buttonObj, (BaseEventData)pd, ExecuteEvents.pointerDownHandler);
                ExecuteEvents.Execute<IPointerUpHandler>(buttonObj, (BaseEventData)pd, ExecuteEvents.pointerUpHandler);
                ExecuteEvents.Execute<IPointerClickHandler>(buttonObj, (BaseEventData)pd, ExecuteEvents.pointerClickHandler);

                Button button = buttonObj.GetComponent<Button>();
                if (button != null && button.interactable) button.onClick.Invoke();
            }
            catch (Exception ex)
            {
                // 每个采集周期最多报一次，避免 8 个交互控件各刷一条
                if (Time.unscaledTime - _lastClickErrorAt > 2f)
                {
                    _lastClickErrorAt = Time.unscaledTime;
                    Kernel.LogWarn("[资源采集] 按钮点击失败: " + ex.Message);
                }
            }
        }
        private static float _lastClickErrorAt = -10f;

        // ================================================================== UI
        public override void DrawColumn(float x, float w, ref float y)
        {
            Widgets.Header(new Rect(x, y, w, 30f), "自动资源采集");
            y += 40f;

            if (IsTeleporting)
            {
                Widgets.Label(new Rect(x, y, w, 20f), $"传送中... 剩余帧数: {Teleport.FramesRemaining}", Theme.Warn);
                y += 25f;
            }

            // Warning box
            Widgets.Card(new Rect(x, y, w, 60f), new Color(0.3f, 0.1f, 0.1f, 0.4f));
            Widgets.Border(new Rect(x, y, w, 60f), Color.red, 1f);
            Widgets.Label(new Rect(x + 10f, y + 5f, w - 20f, 50f),
                "警告: 启用前请手持斧头/镐子!\n工具损坏后需手动修理。本功能会自动传送并按 F 键。",
                12, FontStyle.Normal, new Color(1f, 0.3f, 0.3f), TextAnchor.UpperLeft);
            y += 70f;

            // Start / Stop
            if (Widgets.Button(new Rect(x, y, w, 40f), Enabled ? "[停止] 资源采集" : "[开始] 资源采集", Enabled))
            {
                Toggle();
            }
            y += 50f;

            // Status box
            Widgets.Card(new Rect(x, y, w, 100f), new Color(0f, 0f, 0f, 0.3f));
            Widgets.Border(new Rect(x, y, w, 100f), new Color(0.3f, 0.6f, 0.8f, 0.5f), 1f);
            string status = GetStatus();
            Color statusColor = !Enabled ? Theme.Muted : (JustArrived ? Theme.Good : (IsTeleporting ? Theme.Warn : Theme.Text));
            Widgets.Label(new Rect(x + 10f, y + 10f, w / 2f, 20f), "状态: " + status, statusColor);
            Widgets.Label(new Rect(x + w / 2f, y + 10f, w / 2f - 10f, 20f), $"资源: {VisitedMarkerIndices.Count}/{MarkerPositions.Count}");
            Widgets.Label(new Rect(x + 10f, y + 35f, w / 2f, 20f), $"F 键按压次数: {ClickCount}");
            Widgets.Label(new Rect(x + w / 2f, y + 35f, w / 2f - 10f, 20f), $"冷却: {TeleportDelay:F1}s");
            if (JustArrived)
            {
                float elapsed = Time.unscaledTime - arrivalTime;
                string line = elapsed < ArrivalDelay
                    ? $"等待中... {ArrivalDelay - elapsed:F1}s"
                    : $"正在按 F... {ClickDuration - elapsed:F1}s";
                Widgets.Label(new Rect(x + 10f, y + 60f, w - 20f, 20f), line, Theme.Accent);
            }
            y += 110f;

            // Settings
            Widgets.Header(new Rect(x, y, w, 30f), "设置");
            y += 40f;
            float half = w / 2f;
            Widgets.Label(new Rect(x, y, half, 20f), $"传送延迟: {TeleportDelay:F1}s");
            Widgets.Label(new Rect(x + half, y, half, 20f), $"点击时长: {ClickDuration:F1}s");
            float newTp = Widgets.Slider(new Rect(x, y + 25f, half - 10f, 20f), TeleportDelay, 2f, 15f);
            float newClick = Widgets.Slider(new Rect(x + half, y + 25f, half - 30f, 20f), ClickDuration, 1f, 10f);
            if (Math.Abs(newTp - TeleportDelay) > 0.0001f) { TeleportDelay = newTp; Kernel.SaveSettings(); }
            if (Math.Abs(newClick - ClickDuration) > 0.0001f) { ClickDuration = newClick; Kernel.SaveSettings(); }
            y += 50f;

            // Resources to farm (2-column grid)
            Widgets.Header(new Rect(x, y, w, 30f), "采集资源类型");
            y += 40f;
            float colW = (w - 10f) / 2f;
            float col2 = x + colW + 10f;

            FarmRocks = Widgets.Toggle(new Rect(x, y, colW, 30f), FarmRocks,
                $"岩石 ({GetResourceAvailableCount(RockCooldowns, RockPositions.Length)})");
            FarmOres = Widgets.Toggle(new Rect(col2, y, colW, 30f), FarmOres,
                $"矿石 ({GetResourceAvailableCount(OreCooldowns, OrePositions.Length)})");
            y += 35f;
            FarmTrees = Widgets.Toggle(new Rect(x, y, colW, 30f), FarmTrees,
                $"树木 ({GetResourceAvailableCount(TreeCooldowns, TreePositions.Length)})");
            FarmRareTrees = Widgets.Toggle(new Rect(col2, y, colW, 30f), FarmRareTrees,
                $"稀有树 ({GetResourceAvailableCount(RareTreeCooldowns, RareTreePositions.Length)})");
            y += 35f;
            FarmAppleTrees = Widgets.Toggle(new Rect(x, y, colW, 30f), FarmAppleTrees,
                $"苹果树 ({GetResourceAvailableCount(AppleTreeCooldowns, AppleTreePositions.Length)})");
            FarmOrangeTrees = Widgets.Toggle(new Rect(col2, y, colW, 30f), FarmOrangeTrees,
                $"橙子树 ({GetResourceAvailableCount(OrangeTreeCooldowns, OrangeTreePositions.Length)})");
            y += 40f;

            // Presets
            float third = (w - 20f) / 3f;
            if (Widgets.Button(new Rect(x, y, third, 30f), "全选"))
            {
                FarmRocks = FarmOres = FarmTrees = FarmRareTrees = FarmAppleTrees = FarmOrangeTrees = true;
                markersNeedShuffle = true;
                UpdateMarkerPositions();
            }
            if (Widgets.Button(new Rect(x + third + 10f, y, third, 30f), "仅挖矿"))
            {
                FarmRocks = FarmOres = true;
                FarmTrees = FarmRareTrees = FarmAppleTrees = FarmOrangeTrees = false;
                markersNeedShuffle = true;
                UpdateMarkerPositions();
            }
            if (Widgets.Button(new Rect(x + third * 2f + 20f, y, third, 30f), "仅砍树"))
            {
                FarmTrees = FarmRareTrees = FarmAppleTrees = FarmOrangeTrees = true;
                FarmRocks = FarmOres = false;
                markersNeedShuffle = true;
                UpdateMarkerPositions();
            }
            y += 40f;

            if (Widgets.Button(new Rect(x, y, w, 30f), "重置所有冷却"))
            {
                ResetAllCooldowns();
            }
            y += 40f;

            // Hotkey
            Widgets.Header(new Rect(x, y, w, 30f), "热键");
            y += 40f;
            bool listening = Hotkeys.IsListening && Hotkeys.PendingAction == HotkeyActionId;
            if (Widgets.KeybindRow(new Rect(x, y, w, 30f), "开关按键", Kernel.Settings.Keybinds.ResourceFarm, listening))
            {
                Hotkeys.Begin(HotkeyActionId);
            }
            y += 40f;
        }
    }
}
