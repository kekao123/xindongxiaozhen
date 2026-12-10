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
    /// Auto Farm — berries / mushrooms. Sequentially teleports to the known spawn points of the selected sets,
    /// clicks the interact button for up to 6 attempts (or 4 s), keeps clicking for 2 s after the first pickup,
    /// then moves on. Each set has its own 125 s per-index cooldown. When every marker has been visited the
    /// cycle restarts from position 1.
    /// Port of HeartopiaComplete.cs: farm loop (3989-4045), TeleportToNextMarker (4231-4293),
    /// UpdateMarkerPositionsList (4411-4457), SetCooldownForNearest (4591-4654 / 7844-7873),
    /// TryCollectItem (4656-4678). Has no tab of its own: drawn by the Automation tab via DrawColumn.
    /// </summary>
    public class AutoFarmFeature : Feature
    {
        private const float RESPAWN_TIME = 125f;        // per-index cooldown after a successful collect (scaled time)
        private const int MAX_COLLECT_ATTEMPTS = 6;     // give up after this many clicks ...
        private const float COLLECT_TIMEOUT = 4f;       // ... or this many seconds without an interact button
        private const float POST_COLLECT_DELAY = 2f;    // keep clicking this long after the first pickup
        private const float RECHECK_PERIOD = 0.1f;      // click period during the post-collect window
        private readonly float farmPeriod = 0.15f;      // click period while waiting for the first pickup

        // Interact-button paths that have no matching UiPaths constant (kept verbatim from the original list).
        // UiPaths.TrackingHarvest stops at CommonIconForInteract(Clone); the original clicks its icon@img@btn child.
        private const string TrackingHarvestIcon =
            UiPaths.Tracking + "/tracking_bar@w/tracking_harvest@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn";
        private const string TrackingCookNormalIcon =
            "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_cook_normal@list/CommonIconForCookNormal(Clone)/root_visible@go/icon@img@btn";
        private const string TrackingCookNormalInteract =
            "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_cook_normal@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn";
        private const string TrackingCommonIcon1 =
            "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_common@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone) (1)/root_visible@go/icon@img@btn";
        private const string TrackingCommonIcon2 =
            "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_common@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone) (2)/root_visible@go/icon@img@btn";
        private const string TrackingPickupIcon =
            "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_pickup@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn";

        private static readonly string[] collectPaths = BuildCollectPaths();

        private static string[] BuildCollectPaths()
        {
            // Original order (tracking_common icon == UiPaths.InteractBtn); duplicates are skipped so a button is
            // never invoked twice in one attempt.
            string[] raw =
            {
                UiPaths.InteractBtn, TrackingCookNormalIcon, TrackingCookNormalInteract,
                TrackingCommonIcon1, TrackingCommonIcon2, TrackingHarvestIcon, TrackingPickupIcon
            };
            List<string> unique = new List<string>();
            for (int i = 0; i < raw.Length; i++)
            {
                if (string.IsNullOrEmpty(raw[i])) continue;
                bool dup = false;
                for (int j = 0; j < unique.Count; j++)
                {
                    if (string.Equals(unique[j], raw[i], StringComparison.OrdinalIgnoreCase)) { dup = true; break; }
                }
                if (!dup) unique.Add(raw[i]);
            }
            return unique.ToArray();
        }

        // ------------------------------------------------------------------ target selection (UI)
        public bool TargetBlueberries { get; set; }
        public bool TargetRaspberries { get; set; }
        public bool TargetMushrooms { get; set; } = true;
        /// <summary>0 Black Truffle, 1 Button Mushroom, 2 Oyster Mushroom, 3 Shiitake, 4 Penny Bun, 5 All Mushrooms.</summary>
        public int SelectedMushroomType { get; set; }
        public bool ShowMushroomDropdown { get; set; }
        public static readonly string[] MushroomTypeNames = AutoFarmData.MushroomTypeNames;

        // ------------------------------------------------------------------ tuning (persisted)
        private float teleportDelay;
        /// <summary>Seconds (scaled) to wait after a teleport / before the next marker. Slider 0.25–3.</summary>
        public float TeleportDelay
        {
            get => teleportDelay;
            set
            {
                teleportDelay = UnityEngine.Mathf.Clamp(value, 0.25f, 3f);
                Kernel.Settings.Set("AutoFarm.TeleportDelay", teleportDelay);
            }
        }

        // ------------------------------------------------------------------ per-set cooldowns: index -> Time.time when it respawns again
        private readonly Dictionary<int, float> blueberryCooldowns = new Dictionary<int, float>();
        private readonly Dictionary<int, float> raspberryCooldowns = new Dictionary<int, float>();
        private readonly Dictionary<int, float> blackTruffleCooldowns = new Dictionary<int, float>();
        private readonly Dictionary<int, float> buttonMushroomCooldowns = new Dictionary<int, float>();
        private readonly Dictionary<int, float> oysterMushroomCooldowns = new Dictionary<int, float>();
        private readonly Dictionary<int, float> shiitakeCooldowns = new Dictionary<int, float>();
        private readonly Dictionary<int, float> pennyBunCooldowns = new Dictionary<int, float>();

        public IReadOnlyDictionary<int, float> BlueberryCooldowns => blueberryCooldowns;
        public IReadOnlyDictionary<int, float> RaspberryCooldowns => raspberryCooldowns;
        public IReadOnlyDictionary<int, float> BlackTruffleCooldowns => blackTruffleCooldowns;
        public IReadOnlyDictionary<int, float> ButtonMushroomCooldowns => buttonMushroomCooldowns;
        public IReadOnlyDictionary<int, float> OysterMushroomCooldowns => oysterMushroomCooldowns;
        public IReadOnlyDictionary<int, float> ShiitakeCooldowns => shiitakeCooldowns;
        public IReadOnlyDictionary<int, float> PennyBunCooldowns => pennyBunCooldowns;

        // ------------------------------------------------------------------ loop state
        private readonly List<Vector3> markerPositions = new List<Vector3>();
        private readonly HashSet<int> visitedIndices = new HashSet<int>();
        private Vector3 startPosition;
        private bool hasStartPosition;
        private Vector3 lastTargetPos;

        private float lastTeleportTime;
        private float nextFarmTime;
        private bool isWaitingForCollection;
        private bool isWaitingAfterCollect;
        private float waitForCollectStartTime;
        private float postCollectWaitTime;
        private int collectAttempts;
        private int itemsCollectedAtSpot;

        public int MarkerCount => markerPositions.Count;
        public int CurrentMarkerIndex { get; private set; }
        public int VisitedCount => visitedIndices.Count;
        public Vector3? StartPosition => hasStartPosition ? startPosition : (Vector3?)null;
        public Vector3 LastTargetPos => lastTargetPos;
        public bool IsWaitingForCollection => isWaitingForCollection;
        public bool IsWaitingAfterCollect => isWaitingAfterCollect;
        public int ItemsCollectedAtSpot => itemsCollectedAtSpot;

        public override int TimeScalePriority => 2;
        public override float? TimeScale => Enabled ? Kernel.Settings.Speed.Farm : (float?)null;

        public AutoFarmFeature()
        {
            teleportDelay = Kernel.Settings.GetFloat("AutoFarm.TeleportDelay", 1.75f);
            TargetBlueberries = Kernel.Settings.GetBool("AutoFarm.Blueberries", false);
            TargetRaspberries = Kernel.Settings.GetBool("AutoFarm.Raspberries", false);
            TargetMushrooms = Kernel.Settings.GetBool("AutoFarm.Mushrooms", true);
            SelectedMushroomType = Mathf.Clamp(Kernel.Settings.GetInt("AutoFarm.MushroomType", 0), 0, MushroomTypeNames.Length - 1);
        }

        // ================================================================== lifecycle
        public void Start() => Enabled = true;
        public void Stop() => Enabled = false;
        public void Toggle() => Enabled = !Enabled;

        public override void OnEnable()
        {
            UpdateMarkerPositionsList();
            CurrentMarkerIndex = 0;
            hasStartPosition = false;
            visitedIndices.Clear();
            isWaitingForCollection = false;
            isWaitingAfterCollect = false;
            Kernel.Log("[自动采集] 已启动");
        }

        public override void OnDisable()
        {
            Teleport.ReleaseHold();
            isWaitingForCollection = false;
            isWaitingAfterCollect = false;
            Kernel.Log("[自动采集] 已停止");
        }

        // ================================================================== per frame
        public override void OnUpdate()
        {
            if (!Enabled) return;

            // Scaled time on purpose (matches the original): cooldowns are game-time respawns and the
            // click/timeout windows were tuned against the farm game-speed.
            if (isWaitingAfterCollect)
            {
                if (Time.time > nextFarmTime)
                {
                    nextFarmTime = Time.time + RECHECK_PERIOD;
                    if (TryCollectItem())
                    {
                        itemsCollectedAtSpot++;
                        postCollectWaitTime = Time.time;
                        Kernel.Log($"[自动采集] + 又发现一个物品！合计: {itemsCollectedAtSpot}");
                    }
                }
                if (Time.time - postCollectWaitTime > POST_COLLECT_DELAY)
                {
                    Kernel.Log($"[自动采集] 已采集 {itemsCollectedAtSpot} 个物品，前往下一个");
                    isWaitingAfterCollect = false;
                    lastTeleportTime = Time.time;
                }
            }
            else if (isWaitingForCollection)
            {
                if (Time.time > nextFarmTime)
                {
                    nextFarmTime = Time.time + farmPeriod;
                    collectAttempts++;
                    if (TryCollectItem())
                    {
                        Kernel.Log($"[自动采集] 第 {collectAttempts} 次尝试找到物品");
                        isWaitingForCollection = false;
                        isWaitingAfterCollect = true;
                        itemsCollectedAtSpot = 1;
                        postCollectWaitTime = Time.time;
                    }
                    else if (collectAttempts >= MAX_COLLECT_ATTEMPTS || Time.time - waitForCollectStartTime > COLLECT_TIMEOUT)
                    {
                        Kernel.Log($"[自动采集] {collectAttempts} 次尝试后仍无按钮，跳过");
                        isWaitingForCollection = false;
                        lastTeleportTime = Time.time;
                    }
                }
            }
            else if (!Teleport.IsHolding && Time.time - lastTeleportTime > TeleportDelay)
            {
                UpdateMarkerPositionsList();
                if (markerPositions.Count > 0)
                {
                    TeleportToNextMarker();
                    isWaitingForCollection = true;
                    waitForCollectStartTime = Time.time;
                    collectAttempts = 0;
                    itemsCollectedAtSpot = 0;
                    nextFarmTime = Time.time + 0.2f;
                }
            }
        }

        // ================================================================== markers
        /// <summary>Rebuilds the marker list from the selected sets, skipping indices still on cooldown.</summary>
        public void UpdateMarkerPositionsList()
        {
            markerPositions.Clear();
            float now = Time.time;
            if (TargetBlueberries) AddValid(AutoFarmData.Blueberries, blueberryCooldowns, now);
            if (TargetRaspberries) AddValid(AutoFarmData.Raspberries, raspberryCooldowns, now);
            if (TargetMushrooms)
            {
                switch (SelectedMushroomType)
                {
                    case 0: AddValid(AutoFarmData.BlackTruffle, blackTruffleCooldowns, now); break;
                    case 1: AddValid(AutoFarmData.ButtonMushroom, buttonMushroomCooldowns, now); break;
                    case 2: AddValid(AutoFarmData.OysterMushroom, oysterMushroomCooldowns, now); break;
                    case 3: AddValid(AutoFarmData.Shiitake, shiitakeCooldowns, now); break;
                    case 4: AddValid(AutoFarmData.PennyBun, pennyBunCooldowns, now); break;
                    case 5:
                        AddValid(AutoFarmData.BlackTruffle, blackTruffleCooldowns, now);
                        AddValid(AutoFarmData.ButtonMushroom, buttonMushroomCooldowns, now);
                        AddValid(AutoFarmData.OysterMushroom, oysterMushroomCooldowns, now);
                        AddValid(AutoFarmData.Shiitake, shiitakeCooldowns, now);
                        AddValid(AutoFarmData.PennyBun, pennyBunCooldowns, now);
                        break;
                    default:
                        AddValid(AutoFarmData.BlackTruffle, blackTruffleCooldowns, now);
                        break;
                }
            }
        }

        private void AddValid(Vector3[] positions, Dictionary<int, float> cooldowns, float now)
        {
            for (int i = 0; i < positions.Length; i++)
            {
                if (!cooldowns.TryGetValue(i, out float until) || now >= until) markerPositions.Add(positions[i]);
            }
        }

        /// <summary>Picks the next unvisited marker (cycling from the current index) and teleports to its ground position.</summary>
        private void TeleportToNextMarker()
        {
            if (markerPositions.Count == 0) return;
            if (!Player.TryGet(out GameObject root) || root == null)
            {
                Kernel.LogWarn("[自动采集+传送] 未找到玩家!");
                return;
            }
            Vector3 position = root.transform.position;
            if (!hasStartPosition)
            {
                startPosition = position;
                hasStartPosition = true;
                CurrentMarkerIndex = 0;
                visitedIndices.Clear();
                lastTargetPos = Vector3.zero;
                Kernel.Log($"[自动采集+传送] 已保存起始位置: ({startPosition.x:F1}, {startPosition.y:F1}, {startPosition.z:F1})");
            }

            int next = -1;
            int start = CurrentMarkerIndex;
            for (int i = 0; i < markerPositions.Count; i++)
            {
                int idx = (start + i) % markerPositions.Count;
                if (!visitedIndices.Contains(idx)) { next = idx; break; }
            }
            if (next == -1)
            {
                // Cycle complete: restart from position 1.
                visitedIndices.Clear();
                next = 0;
                Kernel.Log("[自动采集] 本轮完成！从位置 1 重新开始");
            }
            visitedIndices.Add(next);
            CurrentMarkerIndex = next;

            Vector3 markerPos = markerPositions[CurrentMarkerIndex];
            Vector3 targetPos = Teleport.FindGround(markerPos);
            Kernel.Log($"[自动采集+传送] 顺序: {CurrentMarkerIndex + 1}/{markerPositions.Count} (已访问: {visitedIndices.Count})");
            Teleport.To(targetPos);
            lastTargetPos = markerPos;
        }

        // ================================================================== collecting
        /// <summary>Invokes every interact / harvest / cook button that is currently active. Also closes dialogues.</summary>
        private bool TryCollectItem()
        {
            bool clicked = false;
            for (int i = 0; i < collectPaths.Length; i++)
            {
                if (UiClick.ClickButtonIfExists(collectPaths[i])) clicked = true;
            }
            UiClick.ClickButtonIfExists(UiPaths.DialogueExit);
            if (clicked) SetCooldownForNearest();
            return clicked;
        }

        /// <summary>Puts the nearest (≤ 5 m) index of every enabled set on cooldown for RESPAWN_TIME seconds.</summary>
        private void SetCooldownForNearest()
        {
            Vector3? pos = Player.Position;
            Vector3 playerPos = pos ?? lastTargetPos;
            float until = Time.time + RESPAWN_TIME;
            if (TargetBlueberries) CheckAndSet(AutoFarmData.Blueberries, blueberryCooldowns, playerPos, until);
            if (TargetRaspberries) CheckAndSet(AutoFarmData.Raspberries, raspberryCooldowns, playerPos, until);
            if (TargetMushrooms)
            {
                switch (SelectedMushroomType)
                {
                    case 0: CheckAndSet(AutoFarmData.BlackTruffle, blackTruffleCooldowns, playerPos, until); break;
                    case 1: CheckAndSet(AutoFarmData.ButtonMushroom, buttonMushroomCooldowns, playerPos, until); break;
                    case 2: CheckAndSet(AutoFarmData.OysterMushroom, oysterMushroomCooldowns, playerPos, until); break;
                    case 3: CheckAndSet(AutoFarmData.Shiitake, shiitakeCooldowns, playerPos, until); break;
                    case 4: CheckAndSet(AutoFarmData.PennyBun, pennyBunCooldowns, playerPos, until); break;
                    case 5:
                        CheckAndSet(AutoFarmData.BlackTruffle, blackTruffleCooldowns, playerPos, until);
                        CheckAndSet(AutoFarmData.ButtonMushroom, buttonMushroomCooldowns, playerPos, until);
                        CheckAndSet(AutoFarmData.OysterMushroom, oysterMushroomCooldowns, playerPos, until);
                        CheckAndSet(AutoFarmData.Shiitake, shiitakeCooldowns, playerPos, until);
                        CheckAndSet(AutoFarmData.PennyBun, pennyBunCooldowns, playerPos, until);
                        break;
                    default:
                        CheckAndSet(AutoFarmData.BlackTruffle, blackTruffleCooldowns, playerPos, until);
                        break;
                }
            }
        }

        private void CheckAndSet(Vector3[] positions, Dictionary<int, float> cooldowns, Vector3 playerPos, float until)
        {
            float best = 5f;
            int bestIdx = -1;
            for (int i = 0; i < positions.Length; i++)
            {
                float d = Vector3.Distance(positions[i], playerPos);
                if (d < best) { best = d; bestIdx = i; }
            }
            if (bestIdx == -1) return;
            cooldowns[bestIdx] = until;
            Kernel.Log($"[自动采集] 已采集物品索引 {bestIdx}。冷却至 {until:F1}");
        }

        /// <summary>Clears every berry + mushroom cooldown (also used by the Resource tab's "Reset All Cooldowns").</summary>
        public void ClearCooldowns()
        {
            blueberryCooldowns.Clear();
            raspberryCooldowns.Clear();
            ClearMushroomCooldowns();
        }

        public void ClearMushroomCooldowns()
        {
            blackTruffleCooldowns.Clear();
            buttonMushroomCooldowns.Clear();
            oysterMushroomCooldowns.Clear();
            shiitakeCooldowns.Clear();
            pennyBunCooldowns.Clear();
        }

        // ================================================================== UI (left column of the original Automation tab)
        public override void DrawColumn(float x, float w, ref float y)
        {
            Widgets.Header(new Rect(x, y, w, 30f), "自动采集");
            y += 40f;

            // --- Berry card
            const float berryCardH = 90f;
            Widgets.Card(new Rect(x, y, w, berryCardH));
            Widgets.Label(new Rect(x + 10f, y + 8f, w - 20f, 20f), "浆果采集");
            TargetBlueberries = Widgets.Toggle(new Rect(x + 10f, y + 30f, w - 20f, 24f), TargetBlueberries, "蓝莓");
            TargetRaspberries = Widgets.Toggle(new Rect(x + 10f, y + 58f, w - 20f, 24f), TargetRaspberries, "树莓");
            y += berryCardH + 15f;

            // --- Mushroom card (grows when the type dropdown is open)
            float listH = ShowMushroomDropdown ? MushroomTypeNames.Length * 26f + 10f : 0f;
            float cardH = 70f + (TargetMushrooms ? 35f : 0f) + listH;
            Widgets.Card(new Rect(x, y, w, cardH));
            Widgets.Label(new Rect(x + 10f, y + 8f, w - 20f, 20f), "蘑菇采集");
            TargetMushrooms = Widgets.Toggle(new Rect(x + 10f, y + 30f, w - 20f, 24f), TargetMushrooms, "启用蘑菇");
            float cy = y + 60f;
            if (TargetMushrooms)
            {
                string selected = (SelectedMushroomType >= 0 && SelectedMushroomType < MushroomTypeNames.Length)
                    ? MushroomTypeNames[SelectedMushroomType] : "选择类型";
                float bw = w - 20f;
                if (Widgets.Button(new Rect(x + 10f, cy, bw, 24f), "类型: " + selected + "   " + (ShowMushroomDropdown ? "[^]" : "[v]")))
                {
                    ShowMushroomDropdown = !ShowMushroomDropdown;
                }
                cy += 28f;
                if (ShowMushroomDropdown)
                {
                    Widgets.RoundedRect(new Rect(x + 15f, cy, bw - 10f, listH - 5f), Theme.CardAlt, 5);
                    for (int i = 0; i < MushroomTypeNames.Length; i++)
                    {
                        if (Widgets.Button(new Rect(x + 20f, cy + 2f, bw - 20f, 24f), MushroomTypeNames[i], i == SelectedMushroomType))
                        {
                            SelectedMushroomType = i;
                            ShowMushroomDropdown = false;
                            visitedIndices.Clear();
                            UpdateMarkerPositionsList();
                            Kernel.Settings.Set("AutoFarm.MushroomType", SelectedMushroomType);
                            Kernel.SaveSettings();
                        }
                        cy += 26f;
                    }
                    cy += 5f;
                }
            }
            y += cardH + 20f;

            // --- Start / Stop
            if (Widgets.Button(new Rect(x, y, w, 40f), Enabled ? "[停止] 采集" : "[开始] 采集", Enabled))
            {
                Toggle();
            }
            y += 50f;

            // --- Teleport delay
            Widgets.Label(new Rect(x, y, w, 20f), $"传送延迟: {TeleportDelay:F2}s");
            y += 22f;
            float newDelay = Widgets.Slider(new Rect(x, y, w, 20f), TeleportDelay, 0.25f, 3f);
            if (Math.Abs(newDelay - TeleportDelay) > 0.0001f)
            {
                TeleportDelay = newDelay;
                Kernel.SaveSettings();
            }
            y += 28f;

            // --- Game speed (edits the shared Speed.Farm setting)
            float speed = Kernel.Settings.Speed.Farm;
            Widgets.Label(new Rect(x, y, w, 20f), $"游戏速度: x{speed:F1}");
            y += 22f;
            float newSpeed = Widgets.Slider(new Rect(x, y, w, 20f), speed, 1f, 10f);
            if (Math.Abs(newSpeed - speed) > 0.0001f)
            {
                Kernel.Settings.Speed.Farm = newSpeed;
                Kernel.SaveSettings();
            }
            y += 28f;

            // Persist the target toggles when they change (the original did not persist them; cheap to keep).
            if (Kernel.Settings.GetBool("AutoFarm.Blueberries", false) != TargetBlueberries) Kernel.Settings.Set("AutoFarm.Blueberries", TargetBlueberries);
            if (Kernel.Settings.GetBool("AutoFarm.Raspberries", false) != TargetRaspberries) Kernel.Settings.Set("AutoFarm.Raspberries", TargetRaspberries);
            if (Kernel.Settings.GetBool("AutoFarm.Mushrooms", true) != TargetMushrooms) Kernel.Settings.Set("AutoFarm.Mushrooms", TargetMushrooms);
        }

        /// <summary>Bottom status line of the Automation tab. Refreshes the marker list while farming.</summary>
        public void DrawStatusBar(Rect r)
        {
            if (Enabled) UpdateMarkerPositionsList();
            Widgets.Card(r, new Color(0f, 0f, 0f, 0.5f));
            string text = $"状态: {(Enabled ? "采集中" : "空闲")} | 标记: {markerPositions.Count} | 索引: {CurrentMarkerIndex}";
            Widgets.Label(new Rect(r.x + 10f, r.y, r.width - 20f, r.height), text, Enabled ? Theme.Good : Theme.Muted);
        }
    }
}
