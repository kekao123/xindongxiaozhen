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
    /// Auto Bubble Collection — scans every 0.5 s for "p_bubble_bubble_…(clone)" objects and teleports to them
    /// one after another (0.3 s between teleports); a bubble counts as collected when the player is within
    /// <see cref="CollectionRadius"/> of it. Noclip is switched on while this runs and restored afterwards.
    /// Port of HeartopiaComplete.cs: ScanForBubbles (4458-4472), OnUpdate block (4051-4102), DrawBubbleContent (2880-2964).
    /// </summary>
    public class AutoBubbleFeature : Feature
    {
        private const float SCAN_INTERVAL = 0.5f;         // seconds between scans
        private const float TELEPORT_INTERVAL = 0.3f;     // seconds between teleports
        private const string NAME_FRAGMENT = UiPaths.BubblePrefix;   // "p_bubble_bubble_"
        private const string CLONE_FRAGMENT = "(clone)";

        private readonly List<GameObject> activeBubbles = new List<GameObject>();
        private float lastScanTime;
        private float lastTeleportTime;
        private bool wasNoclipEnabledBefore;
        private NoclipFeature noclip;

        private float collectionRadius;
        /// <summary>Distance at which a bubble counts as collected. Slider 1–5 m.</summary>
        public float CollectionRadius
        {
            get => collectionRadius;
            set
            {
                collectionRadius = Mathf.Clamp(value, 1f, 5f);
                Kernel.Settings.Set("Bubble.Radius", collectionRadius);
            }
        }

        public int BubbleCount => activeBubbles.Count;
        public int CurrentBubbleIndex { get; private set; }
        public IReadOnlyList<GameObject> ActiveBubbles => activeBubbles;
        /// <summary>True while this feature has forced Noclip on.</summary>
        public bool NoclipForcedOn => Enabled && noclip != null && noclip.Enabled;

        public AutoBubbleFeature()
        {
            OwnTab("气泡");
            collectionRadius = Kernel.Settings.GetFloat("Bubble.Radius", 2f);
        }

        public void Toggle() => Enabled = !Enabled;

        public override void OnEnable()
        {
            // Resolve lazily: Kernel.Get may not know every feature yet while features are being constructed.
            noclip = Kernel.Get<NoclipFeature>();
            if (noclip != null)
            {
                wasNoclipEnabledBefore = noclip.Enabled;
                noclip.Enabled = true;
            }
            Kernel.Log("[气泡] 已启用 - 已自动开启穿墙");
        }

        public override void OnDisable()
        {
            if (noclip != null) noclip.Enabled = wasNoclipEnabledBefore;
            CurrentBubbleIndex = 0;
            activeBubbles.Clear();
            Kernel.Log("[气泡] 已关闭 - 穿墙已恢复");
        }

        public override void OnUpdate()
        {
            if (!Enabled) return;

            float now = Time.unscaledTime;
            if (now - lastScanTime > SCAN_INTERVAL)
            {
                ScanForBubbles();
                lastScanTime = now;
            }

            if (activeBubbles.Count > 0 && now - lastTeleportTime > TELEPORT_INTERVAL)
            {
                if (CurrentBubbleIndex >= activeBubbles.Count) CurrentBubbleIndex = 0;
                GameObject bubble = activeBubbles[CurrentBubbleIndex];
                if (bubble != null)
                {
                    Vector3 position = bubble.transform.position;
                    Vector3? playerPos = Player.Position;
                    if (playerPos.HasValue)
                    {
                        if (Vector3.Distance(playerPos.Value, position) < CollectionRadius)
                        {
                            CurrentBubbleIndex++;
                            lastTeleportTime = now;
                        }
                        else
                        {
                            Teleport.To(position);
                            lastTeleportTime = now;
                        }
                    }
                }
                else
                {
                    CurrentBubbleIndex++;
                }
            }
        }

        /// <summary>Finds every active "p_bubble_bubble_*(clone)" object (case-insensitive).</summary>
        public void ScanForBubbles()
        {
            activeBubbles.Clear();
            foreach (GameObject go in UnityEngine.Object.FindObjectsOfType<GameObject>())
            {
                if (go == null || go.name == null) continue;
                string name = go.name.ToLower();
                if (name.Contains(NAME_FRAGMENT) && name.Contains(CLONE_FRAGMENT)) activeBubbles.Add(go);
            }
        }

        // ================================================================== UI
        public override void DrawColumn(float x, float w, ref float y)
        {
            Widgets.Header(new Rect(x, y, w, 30f), "气泡自动收集");
            y += 50f;

            bool enabled = Widgets.Toggle(new Rect(x, y, w, 40f), Enabled, "自动收集气泡");
            if (enabled != Enabled) Enabled = enabled;
            y += 50f;

            if (Enabled)
            {
                Rect box = new Rect(x, y, w, 120f);
                Widgets.Card(box, new Color(0.1f, 0.3f, 0.5f, 0.3f));
                Widgets.Border(box, new Color(0.3f, 0.7f, 0.9f, 0.5f), 1f);
                Widgets.Label(new Rect(x + 10f, y + 10f, w - 20f, 25f), "(!) 已自动开启穿墙", Theme.Warn);
                y += 35f;
                Widgets.Label(new Rect(x + 10f, y, w - 20f, 25f), $"已找到气泡: {activeBubbles.Count}");
                y += 30f;
                Widgets.Label(new Rect(x + 10f, y, w - 20f, 25f), $"当前索引: {CurrentBubbleIndex}");
                y += 30f;
                Widgets.Label(new Rect(x + 10f, y, w - 20f, 25f), $"扫描间隔: {SCAN_INTERVAL:F1}s", Theme.Muted);
                y += 45f;
            }
            else
            {
                y += 20f;
            }

            Widgets.Header(new Rect(x, y, w, 30f), "设置");
            y += 40f;
            Widgets.Label(new Rect(x, y, w, 20f), $"收集半径: {CollectionRadius:F1}m");
            y += 25f;
            float radius = Widgets.Slider(new Rect(x, y, w, 20f), CollectionRadius, 1f, 5f);
            if (Math.Abs(radius - CollectionRadius) > 0.0001f)
            {
                CollectionRadius = radius;
                Kernel.SaveSettings();
            }
            y += 40f;

            Rect info = new Rect(x, y, w, 150f);
            Widgets.Card(info, new Color(0f, 0f, 0f, 0.3f));
            Widgets.Border(info, new Color(0.3f, 0.6f, 0.8f, 0.5f), 1f);
            Widgets.Label(new Rect(x + 10f, y + 10f, w - 20f, 130f),
                "气泡自动收集:\n\n- 每 0.5s 扫描一次气泡\n- 依次传送到每个气泡\n" +
                "- 靠近后自动收集（距离判定）\n- 自动开启穿墙\n- 持续循环",
                11, FontStyle.Normal, new Color(0.7f, 0.9f, 1f), TextAnchor.UpperLeft);
            y += 160f;
        }
    }
}
