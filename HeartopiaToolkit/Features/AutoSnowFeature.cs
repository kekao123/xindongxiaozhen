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
    /// Auto Snow Sculpture — queues every SnowSculptureButtonWidget whose Button/Light@go is active and
    /// Button/Correct@go is not, then synthesises pointer enter/down/up/click on one widget per interval
    /// (no mouse movement). Port of HeartopiaComplete.cs: RunAutoSnowLogic (4474-4534),
    /// DirectClickSnowWidget (4536-4589), hotkey block (4103-4131), DrawSnowContent (2965-3056).
    /// </summary>
    public class AutoSnowFeature : Feature
    {
        /// <summary>Hotkeys.Begin / KeybindsSection action id for the toggle key rebind.</summary>
        public const string HotkeyActionId = "AutoSnow";
        private const string WIDGET_NAME = UiPaths.SnowWidgetContains;   // "SnowSculptureButtonWidget"

        private readonly Queue<GameObject> snowWidgetQueue = new Queue<GameObject>();
        private float lastClickTime;

        private float clickInterval;
        /// <summary>Real seconds between widget clicks. Slider 0.01–0.1.</summary>
        public float ClickInterval
        {
            get => clickInterval;
            set
            {
                clickInterval = Mathf.Clamp(value, 0.01f, 0.1f);
                Kernel.Settings.Set("Snow.ClickInterval", clickInterval);
            }
        }

        public int ClickCount { get; private set; }
        public int QueueSize => snowWidgetQueue.Count;

        public AutoSnowFeature()
        {
            OwnTab("雪雕");
            Hotkeys.Bound += OnHotkeyBound;   // Toolkit dispatches finished rebinds centrally
            clickInterval = Kernel.Settings.GetFloat("Snow.ClickInterval", 0.02f);
        }

        public void Toggle() => Enabled = !Enabled;

        public override void OnEnable()
        {
            Kernel.Log("[雪雕] 已启用");
        }

        public override void OnDisable()
        {
            snowWidgetQueue.Clear();
            Kernel.Log("[雪雕] 已关闭");
        }

        /// <summary>Zeroes the click counter and drops everything still queued.</summary>
        public void ResetCounter()
        {
            ClickCount = 0;
            snowWidgetQueue.Clear();
        }

        public override void OnUpdate()
        {
            HandleHotkey();
            if (!Enabled) return;
            RunAutoSnowLogic();
        }

        // ================================================================== hotkey
        private void HandleHotkey()
        {
            // Fallback only: Toolkit normally consumes Hotkeys.Poll and raises Hotkeys.Bound.
            if (Hotkeys.IsListening && Hotkeys.PendingAction == HotkeyActionId)
            {
                if (Hotkeys.Poll(out string id, out KeyCode key)) ApplyHotkey(key);
                return;
            }
            if (!Hotkeys.IsListening && Input.GetKeyDown(Kernel.Settings.Keybinds.AutoSnow))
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
            Kernel.Settings.Keybinds.AutoSnow = key;
            Kernel.SaveSettings();
            Kernel.Log($"[雪雕] 热键已设置为: {key}");
        }

        // ================================================================== logic
        private void RunAutoSnowLogic()
        {
            float now = Time.unscaledTime;
            if (snowWidgetQueue.Count > 0)
            {
                if (now - lastClickTime < ClickInterval) return;
                lastClickTime = now;
                GameObject widget = snowWidgetQueue.Dequeue();
                if (widget != null && widget.activeInHierarchy)
                {
                    DirectClickSnowWidget(widget);
                    ClickCount++;
                }
                return;
            }

            // Queue empty: rescan (also throttled by ClickInterval so a closed panel is not searched every frame).
            if (now - lastClickTime < ClickInterval) return;
            lastClickTime = now;
            ScanSculpturePanel();
        }

        /// <summary>Enqueues every lit, not-yet-correct sculpture button under the SnowSculpturePanel.</summary>
        public int ScanSculpturePanel()
        {
            int added = 0;
            try
            {
                GameObject panel = GameObject.Find(UiPaths.SnowSculpturePanel);
                if (panel == null || !panel.activeInHierarchy) return 0;

                foreach (Transform t in panel.GetComponentsInChildren<Transform>(true))
                {
                    if (t == null || t.name == null || !t.name.Contains(WIDGET_NAME) || !t.gameObject.activeInHierarchy) continue;

                    Transform aniRoot = t.Find("AniRoot@queuegroup");
                    if (aniRoot == null) continue;

                    Transform button = aniRoot.Find("Button");
                    if (button == null || !button.gameObject.activeInHierarchy) continue;

                    Transform light = button.Find("Light@go");
                    bool lit = light != null && light.gameObject.activeInHierarchy;
                    Transform correct = button.Find("Correct@go");
                    bool solved = correct != null && correct.gameObject.activeInHierarchy;

                    if (lit && !solved)
                    {
                        snowWidgetQueue.Enqueue(t.gameObject);
                        added++;
                    }
                }
            }
            catch (Exception ex)
            {
                Kernel.LogWarn("[雪雕] 错误: " + ex.Message);
            }
            return added;
        }

        /// <summary>Full synthetic pointer sequence on a sculpture widget (enter → down → up → click).</summary>
        private static void DirectClickSnowWidget(GameObject widgetObj)
        {
            try
            {
                Vector2 pos = Vector2.zero;
                RectTransform rt = widgetObj.GetComponent<RectTransform>();
                if (rt != null)
                {
                    Vector3 p = rt.position;
                    pos = new Vector2(p.x, p.y);
                }
                PointerEventData pd = new PointerEventData(EventSystem.current);
                pd.button = PointerEventData.InputButton.Left;
                pd.position = pos;
                pd.pressPosition = pos;
                pd.pointerPress = widgetObj;
                pd.rawPointerPress = widgetObj;
                pd.pointerEnter = widgetObj;
                pd.clickCount = 1;
                pd.eligibleForClick = true;
                // 不设置 pointerCurrentRaycast / pointerPressRaycast：互操作里 RaycastResult 是引用类型，default 为 null（见资源采集的修复）

                ExecuteEvents.Execute<IPointerEnterHandler>(widgetObj, (BaseEventData)pd, ExecuteEvents.pointerEnterHandler);
                ExecuteEvents.Execute<IPointerDownHandler>(widgetObj, (BaseEventData)pd, ExecuteEvents.pointerDownHandler);
                ExecuteEvents.Execute<IPointerUpHandler>(widgetObj, (BaseEventData)pd, ExecuteEvents.pointerUpHandler);
                ExecuteEvents.Execute<IPointerClickHandler>(widgetObj, (BaseEventData)pd, ExecuteEvents.pointerClickHandler);
            }
            catch (Exception ex)
            {
                Kernel.LogWarn("[雪雕] 控件点击错误: " + ex.Message);
            }
        }

        // ================================================================== UI
        public override void DrawColumn(float x, float w, ref float y)
        {
            Widgets.Header(new Rect(x, y, w, 30f), "自动雪雕");
            y += 50f;

            bool enabled = Widgets.Toggle(new Rect(x, y, w, 40f), Enabled, "(*) 自动雪雕");
            if (enabled != Enabled) Enabled = enabled;
            y += 50f;

            if (Enabled)
            {
                Rect box = new Rect(x, y, w, 80f);
                Widgets.Card(box, new Color(0.1f, 0.2f, 0.4f, 0.3f));
                Widgets.Border(box, new Color(0.4f, 0.6f, 0.9f, 0.5f), 1f);
                Widgets.Label(new Rect(x + 10f, y + 10f, w - 20f, 25f), $"点击次数: {ClickCount}", Theme.Good);
                y += 35f;
                Widgets.Label(new Rect(x + 10f, y, w - 20f, 25f), $"队列: {snowWidgetQueue.Count}");
                y += 65f;
            }
            else
            {
                y += 20f;
            }

            Widgets.Header(new Rect(x, y, w, 30f), "设置");
            y += 40f;
            Widgets.Label(new Rect(x, y, w, 20f), $"点击间隔: {ClickInterval * 1000f:F0}ms");
            y += 25f;
            float interval = Widgets.Slider(new Rect(x, y, w, 20f), ClickInterval, 0.01f, 0.1f);
            if (Math.Abs(interval - ClickInterval) > 0.000001f)
            {
                ClickInterval = interval;
                Kernel.SaveSettings();
            }
            y += 40f;

            Widgets.Header(new Rect(x, y, w, 30f), "热键");
            y += 40f;
            bool listening = Hotkeys.IsListening && Hotkeys.PendingAction == HotkeyActionId;
            if (Widgets.KeybindRow(new Rect(x, y, w, 30f), "开关按键", Kernel.Settings.Keybinds.AutoSnow, listening))
            {
                Hotkeys.Begin(HotkeyActionId);
            }
            y += 50f;

            if (Widgets.Button(new Rect(x, y, w, 40f), "重置计数"))
            {
                ResetCounter();
            }
            y += 50f;

            Rect info = new Rect(x, y, w, 120f);
            Widgets.Card(info, new Color(0f, 0f, 0f, 0.3f));
            Widgets.Border(info, new Color(0.4f, 0.6f, 0.8f, 0.5f), 1f);
            Widgets.Label(new Rect(x + 10f, y + 10f, w - 20f, 100f),
                "自动雪雕:\n- 扫描雪雕按钮\n- 自动点击已点亮的按钮\n" +
                "- 使用 ExecuteEvents（不移动鼠标）\n- 默认热键: F7",
                11, FontStyle.Normal, new Color(0.7f, 0.9f, 1f), TextAnchor.UpperLeft);
            y += 130f;
        }
    }
}
