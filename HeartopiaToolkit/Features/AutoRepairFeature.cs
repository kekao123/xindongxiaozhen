using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using MelonLoader;
using HeartopiaToolkit.Core;
using HeartopiaToolkit.UI;
#if DUMMY
using TMP = TMPro;
#else
using TMP = Il2CppTMPro;
#endif

namespace HeartopiaToolkit.Features
{
    /// <summary>
    /// Auto Repair (original fields 418-458, StartRepair..CloseInventory 6129-6452, UpdateNoThrowRecovery 6678-6730,
    /// CheckToolDurabilityToast 6732-6808, OnUpdate glue 3809-3854, UI 2419-2430).
    /// Watches the toast panel for "Tool durability depleted" / "No available throwing position", runs a step machine that
    /// opens the bag, scrolls to the repair-kit icon, clicks it, clicks "Use", closes the bag, then waits out the kit cooldown.
    /// No-throw recovery nudges the player through 4 offsets (Teleport.To) after closing the bag + ESC.
    /// Also hosts the shared bag helpers used by AutoEatFeature.
    /// </summary>
    public class AutoRepairFeature : Feature
    {
        // ---- original constants ----
        private const string ToastContainerName = "toasts@t";
        private const string ToastTextPath = "AniRoot@ani/root_visible@go/root_visible/value@txt";
        private const string DurabilityToastText = "Tool durability depleted";
        private const string NoThrowToastText = "No available throwing position";
        private const int VkEscape = 27;
        private const int MaxScrollAttempts = 30;
        private const float KitPlaceWaitSeconds = 3f;
        public const float KitCooldownSeconds = 25f;
        private const float NoThrowStepSeconds = 0.5f;
        private const float NoThrowRecoveryTimeout = 6f;
        private const float NoThrowRetryDelay = 2f;
        private const float DialogClickInterval = 0.3f;

        /// <summary>Original noThrowMoveOffsets: +X, -Z, -X, +Z (2 m).</summary>
        private static readonly Vector3[] NoThrowMoveOffsets =
        {
            new Vector3(2f, 0f, 0f),
            new Vector3(0f, 0f, -2f),
            new Vector3(-2f, 0f, 0f),
            new Vector3(0f, 0f, 2f),
        };

        // ---- step machine (original isRepairing / repairStep / stepTimer / scrollAttempts) ----
        private bool _repairing;
        private int _step;
        private float _stepTimer;
        private int _scrollAttempts;

        // ---- auto-run (original isAutoRepairRunning / autoRepairUseCount / autoRepairWaiting / autoRepairWaitTimer) ----
        private bool _autoRunning;
        private int _useCount;
        private bool _waiting;
        private float _waitTimer;

        // ---- toast edge detection (original toolDurability* / noThrow* flags) ----
        private bool _durabilityDepleted;
        private bool _durabilityWasActive;
        private bool _noThrowActive;
        private bool _noThrowDetected;
        private bool _noThrowWaitingRetry;
        private bool _noThrowWasActive;
        private bool _noThrowStarted;
        private float _noThrowStartTime;
        private int _noThrowKeyIndex = -1;
        private float _noThrowRetryTime;

        // ---- bottom dialog auto-click (original 3785-3808) ----
        private float _dialogClickTimer;
        private Transform _toastContainerCache;

        public AutoRepairFeature()
        {
            _noThrowKeyIndex = -1;
        }

        // ------------------------------------------------------------------ public surface

        /// <summary>A repair pass (manual or automatic) is executing right now.</summary>
        public bool IsRepairing => _repairing;

        /// <summary>The pass was started by the durability toast (as opposed to the Manual Repair button).</summary>
        public bool IsAutoRunning => _autoRunning;

        public bool IsWaitingCooldown => _waiting;
        public bool ToolDurabilityDepleted => _durabilityDepleted;
        public bool NoThrowRecoveryActive => _noThrowActive;
        public int RepairStep => _step;
        public int RepairKitUseCount => _useCount;

        /// <summary>
        /// Original unconditional behaviour: while TipPanel/BottomDialogPanel is active, click whatever is under
        /// (50% width, 92% height) every 0.3 s — this is what dismisses the dialog that follows the durability toast.
        /// </summary>
        public bool AutoDismissBottomDialog { get; set; } = true;

        // ------------------------------------------------------------------ lifecycle

        public override void OnEnable()
        {
            Kernel.Log("[自动修理] 已启用: 耐久不足时自动修理");
        }

        public override void OnDisable()
        {
            // A pass that is already running finishes (it closes the bag itself); only the trigger is disarmed.
            _durabilityDepleted = false;
            _autoRunning = false;
            Kernel.Log("[自动修理] 已关闭: 耐久不足时自动修理");
        }

        public override void OnUpdate()
        {
            AutoClickBottomDialog();
            CheckToolDurabilityToast();
            UpdateNoThrowRecovery();

            // Original 3811-3821: no-throw retry timer.
            if (_noThrowWaitingRetry && Time.unscaledTime >= _noThrowRetryTime)
            {
                _noThrowWaitingRetry = false;
                if (_durabilityDepleted && Enabled && !_repairing && !_autoRunning)
                {
                    _autoRunning = true;
                    _useCount = 0;
                    _waiting = false;
                    StartRepair();
                    Kernel.Log("[自动修理] 无法投掷恢复后重试");
                }
            }

            // Original 3831-3842: durability toast + toggle -> start an automatic pass.
            if (_durabilityDepleted && Enabled && !_repairing && !_autoRunning)
            {
                if (_noThrowActive || _noThrowWaitingRetry || _noThrowDetected)
                {
                    Kernel.Log($"[自动修理] 清除残留的 noThrow 状态: active={_noThrowActive}, waiting={_noThrowWaitingRetry}, detected={_noThrowDetected}");
                    ResetNoThrowState();
                }
                StartAutoRepairFromDurability();
            }

            if (_repairing) ExecuteRepairStep();
        }

        // ------------------------------------------------------------------ control

        /// <summary>Starts a repair pass (Manual Repair button). Sets step 0: pre-close bag + ESC, then open.</summary>
        public void StartRepair()
        {
            _repairing = true;
            _step = 0;
            _scrollAttempts = 0;
            _stepTimer = Time.unscaledTime;
            Kernel.Log("[自动修理] 已开始 (" + (_autoRunning ? "自动" : "手动") + ")");
        }

        /// <summary>Aborts the current pass and resets every flag (original FinishRepair).</summary>
        public void StopRepair() => FinishRepair();

        private void StartAutoRepairFromDurability()
        {
            if (_noThrowActive || _noThrowWaitingRetry) return;
            _autoRunning = true;
            _useCount = 0;
            _waiting = false;
            StartRepair();
            Kernel.Log("[自动修理] 耐久耗尽提示触发自动修理");
        }

        private void ExecuteRepairStep()
        {
            if (Time.unscaledTime < _stepTimer) return;

            // Original 6173-6195: a no-throw toast during the early steps aborts the pass.
            if ((_noThrowActive || _noThrowDetected) && _step != 4 && _step != 5 && _step != 6)
            {
                CloseBag();
                SendEsc();
                _repairing = false;
                _autoRunning = false;
                _waiting = false;
                _step = 0;
                _useCount = 0;
                _noThrowDetected = false;
                Kernel.Log("[自动修理] 因无法投掷提示中止，状态已清除");
                return;
            }

            switch (_step)
            {
                case 0: // pre-close whatever is open, then wait before opening the bag
                    CloseBag();
                    SendEsc();
                    _step = 7;
                    _stepTimer = Time.unscaledTime + 0.5f;
                    Kernel.Log("[自动修理] 步骤 0: 预关闭完成，等待打开...");
                    break;

                case 1: // look for the repair kit, scrolling the bag down as needed
                    if (IsItemVisible(UiPaths.RepairKitSprite))
                    {
                        _step = 2;
                        _stepTimer = Time.unscaledTime + 0.2f;
                    }
                    else if (_scrollAttempts < MaxScrollAttempts)
                    {
                        UiClick.ScrollBagDown();
                        _scrollAttempts++;
                        _stepTimer = Time.unscaledTime + 0.15f;
                    }
                    else
                    {
                        Kernel.Log("[自动修理] 背包中未找到修理包");
                        CloseBag();
                        FinishRepair();
                    }
                    break;

                case 2: // click the kit icon (walks up to 5 parents to find a clickable handler)
                    if (ClickItemBySprite(UiPaths.RepairKitSprite))
                    {
                        _step = 3;
                        _stepTimer = Time.unscaledTime + 0.5f;
                    }
                    else
                    {
                        CloseBag();
                        FinishRepair();
                    }
                    break;

                case 3: // click "Use" on the bag operate button
                    if (ClickBagOperateButton("Use"))
                    {
                        _useCount++;
                        CloseBag();
                        _step = 4;
                        _stepTimer = Time.unscaledTime + KitPlaceWaitSeconds;
                        ResetNoThrowState();
                        Kernel.Log($"[自动修理] 已使用修理包 (第 {_useCount} 次)，等待放置...");
                    }
                    else
                    {
                        CloseBag();
                        FinishRepair();
                    }
                    break;

                case 4: // cooldown wait
                    _step = 6;
                    _waiting = true;
                    _waitTimer = Time.unscaledTime + KitCooldownSeconds;
                    _stepTimer = _waitTimer;
                    Kernel.Log($"[自动修理] 等待 {KitCooldownSeconds}s 修理包冷却...");
                    break;

                case 5: // unused in the original (reserved)
                    break;

                case 6:
                    _waiting = false;
                    FinishRepair();
                    break;

                case 7: // open the bag
                    if (OpenBag())
                    {
                        _step = 1;
                        _stepTimer = Time.unscaledTime + 0.5f;
                    }
                    else
                    {
                        Kernel.Log("[自动修理] 打开背包失败 - 未找到按钮或按钮不可交互");
                        FinishRepair();
                    }
                    break;
            }
        }

        private void FinishRepair()
        {
            bool wasAuto = _autoRunning;
            _repairing = false;
            _step = 0;
            _autoRunning = false;
            _waiting = false;
            _durabilityDepleted = false;
            _scrollAttempts = 0;
            _useCount = 0;
            ResetNoThrowState();
            Kernel.Log($"[自动修理] 已完成 - 所有状态已重置 (wasAuto={wasAuto})");
        }

        private void ResetNoThrowState()
        {
            _noThrowActive = false;
            _noThrowDetected = false;
            _noThrowWaitingRetry = false;
            _noThrowStarted = false;
            _noThrowKeyIndex = -1;
        }

        // ------------------------------------------------------------------ no-throw recovery (original 6678-6730)

        private void UpdateNoThrowRecovery()
        {
            if (!_noThrowActive) return;

            // Toast gone -> stop nudging and schedule the retry.
            if (!_noThrowWasActive)
            {
                _noThrowActive = false;
                _noThrowDetected = false;
                _noThrowStarted = false;
                _noThrowKeyIndex = -1;
                _noThrowWaitingRetry = true;
                _noThrowRetryTime = Time.unscaledTime + NoThrowRetryDelay;
                Kernel.Log("[无法投掷] 提示已消失，2s 后重试...");
                return;
            }

            // First frame: cancel placement mode (close bag + ESC) and start the timer.
            // (The original compared against an uninitialised start time before this block, so its 6 s timeout fired
            //  immediately; here the timer is armed first.)
            if (!_noThrowStarted)
            {
                _noThrowStarted = true;
                _noThrowStartTime = Time.unscaledTime;
                _noThrowKeyIndex = -1;
                CloseBag();
                SendEsc();
                Kernel.Log("[无法投掷] 已关闭背包 + 发送 ESC 以取消放置模式");
            }

            if (Time.unscaledTime - _noThrowStartTime > NoThrowRecoveryTimeout)
            {
                _noThrowActive = false;
                _noThrowStarted = false;
                _noThrowKeyIndex = -1;
                Kernel.Log("[无法投掷] 恢复超时 (6s)");
                return;
            }

            int idx = (int)((Time.unscaledTime - _noThrowStartTime) / NoThrowStepSeconds) % NoThrowMoveOffsets.Length;
            if (idx == _noThrowKeyIndex) return;
            _noThrowKeyIndex = idx;

            Vector3? pos = Player.Position;
            if (!pos.HasValue)
            {
                Kernel.LogWarn("[无法投掷] 未找到玩家 - 无法移动");
                return;
            }
            Vector3 target = pos.Value + NoThrowMoveOffsets[idx];
            Teleport.To(target);
            Kernel.Log($"[无法投掷] 正在移动玩家，方向 {idx} -> {target}");
        }

        // ------------------------------------------------------------------ durability / no-throw toast detection (original 6732-6808)

        private void CheckToolDurabilityToast()
        {
            bool durability = false;
            bool noThrow = false;

            GameObject toasts = FindToastContainer();
            if (toasts != null)
            {
                Transform root = toasts.transform;
                int count = root.childCount;
                for (int i = 0; i < count; i++)
                {
                    Transform child = root.GetChild(i);
                    if (child == null || !child.gameObject.activeInHierarchy) continue;
                    Transform txt = child.Find(ToastTextPath);
                    if (txt == null || !txt.gameObject.activeInHierarchy) continue;

                    string text = ReadText(txt.gameObject);
                    if (string.IsNullOrEmpty(text)) continue;
                    if (text.Contains(DurabilityToastText)) durability = true;
                    if (text.Contains(NoThrowToastText)) noThrow = true;
                }
            }

            // Rising edges only (original toolDurabilityWasActive / noThrowPositionWasActive).
            if (durability && !_durabilityWasActive)
            {
                _durabilityDepleted = true;
                Kernel.Log("[自动修理] 检测到 \"Tool durability depleted\" 提示");
            }

            if (noThrow && !_noThrowWasActive)
            {
                _noThrowDetected = true;
                _noThrowActive = true;
                _noThrowStarted = false;
                _noThrowKeyIndex = -1;
                Kernel.Log("[自动修理] 检测到 \"No available throwing position\" 提示");

                // Original 6796-6804: a toast during an active (non-cooldown) pass aborts it; recovery takes over.
                if ((_repairing || _autoRunning) && !_waiting)
                {
                    CloseBag();
                    _repairing = false;
                    _autoRunning = false;
                    _waiting = false;
                    _step = 0;
                    _useCount = 0;
                }
            }

            _durabilityWasActive = durability;
            _noThrowWasActive = noThrow;
        }

        /// <summary>UiPaths.TipPanel is "Tip/TipPanel(Clone)"; the toasts live under "ToastPanel(Clone)/toasts@t".</summary>
        private GameObject FindToastContainer()
        {
            if (_toastContainerCache != null) return _toastContainerCache.gameObject;
            GameObject tip = UiClick.Find(UiPaths.TipPanel);
            if (tip == null) return null;
            if (tip.name == ToastContainerName)
            {
                _toastContainerCache = tip.transform;
                return tip;
            }
            Transform found = FindChildByName(tip.transform, ToastContainerName, 0);
            if (found == null) return null;
            _toastContainerCache = found;
            return found.gameObject;
        }

        private static Transform FindChildByName(Transform t, string name, int depth)
        {
            if (t == null || depth > 4) return null;
            int count = t.childCount;
            for (int i = 0; i < count; i++)
            {
                Transform c = t.GetChild(i);
                if (c == null) continue;
                if (c.name == name) return c;
                Transform r = FindChildByName(c, name, depth + 1);
                if (r != null) return r;
            }
            return null;
        }

        /// <summary>
        /// Text of the toast label. The original reflected over the game's XDText component; XDText derives from (or
        /// wraps) a Unity Text / TMP_Text, so direct component access covers it without reflection.
        /// </summary>
        private static string ReadText(GameObject go)
        {
            if (go == null) return null;
            try
            {
                Text t = go.GetComponent<Text>();
                if (t != null) return t.text;
                TMP.TMP_Text tmp = go.GetComponent<TMP.TMP_Text>();
                if (tmp != null) return tmp.text;
                t = go.GetComponentInChildren<Text>();
                if (t != null) return t.text;
                tmp = go.GetComponentInChildren<TMP.TMP_Text>();
                if (tmp != null) return tmp.text;
            }
            catch (Exception e)
            {
                Kernel.LogWarn("[自动修理] 读取提示文字失败: " + e.Message);
            }
            return null;
        }

        // ------------------------------------------------------------------ bottom dialog auto-click (original 3785-3808)

        private void AutoClickBottomDialog()
        {
            if (!AutoDismissBottomDialog) { _dialogClickTimer = 0f; return; }
            GameObject dialog = UiClick.Find(UiPaths.BottomDialog);
            if (dialog == null || !dialog.activeInHierarchy) { _dialogClickTimer = 0f; return; }

            _dialogClickTimer += Time.unscaledDeltaTime;
            if (_dialogClickTimer < DialogClickInterval) return;
            _dialogClickTimer = 0f;

            try
            {
#if !DUMMY
                // Original 3792-3802: UI raycast at (50% width, 92% height) and click the first hit.
                EventSystem es = EventSystem.current;
                if (es != null)
                {
                    PointerEventData pd = new PointerEventData(EventSystem.current);
                    pd.position = new Vector2(Screen.width * 0.5f, Screen.height * 0.92f);
                    var hits = new Il2CppSystem.Collections.Generic.List<RaycastResult>();
                    es.RaycastAll(pd, hits);
                    for (int i = 0; i < hits.Count; i++)
                    {
                        GameObject hit = hits[i].gameObject;
                        if (hit == null) continue;
                        UiClick.ExecutePointerClick(hit);   // first hit only, like the original
                        return;
                    }
                }
#endif
                // No hit (or dummy-DLL compile): click the first interactable Button inside the dialog.
                Button fallback = dialog.GetComponentInChildren<Button>();
                if (fallback != null && fallback.interactable) fallback.onClick.Invoke();
            }
            catch (Exception e)
            {
                Kernel.LogWarn("[自动修理] 点击底部对话框失败: " + e.Message);
            }
        }

        // ================================================================== shared bag helpers (used by AutoEatFeature too)

        /// <summary>Original OpenInventory: StatusPanel bag button (UiPaths.BagBtn) -> onClick.</summary>
        public static bool OpenBag()
        {
            bool ok = UiClick.ClickButtonIfExists(UiPaths.BagBtn);
            if (!ok) Kernel.Log("[背包] 未找到背包按钮或按钮不可交互");
            return ok;
        }

        /// <summary>Original CloseInventory: BagPanel close@btn -> onClick (no interactable check).</summary>
        public static void CloseBag()
        {
            GameObject close = UiClick.Find(UiPaths.BagClose);
            if (close != null) UiClick.ClickButton(close);
        }

        /// <summary>
        /// Original ClickUseButton / ClickEatButton: BagPanel operate1@btn, only when interactable and its label equals
        /// the expected text ("Use" / "Eat").
        /// </summary>
        public static bool ClickBagOperateButton(string expectedText)
        {
            GameObject go = UiClick.Find(UiPaths.BagUseBtn);
            if (go == null) return false;
            Button btn = go.GetComponent<Button>();
            if (btn == null || !btn.interactable) return false;

            string label = null;
            Text t = btn.GetComponentInChildren<Text>();
            if (t != null) label = t.text;
            else
            {
                TMP.TMP_Text tmp = btn.GetComponentInChildren<TMP.TMP_Text>();
                if (tmp != null) label = tmp.text;
            }
            if (label != expectedText)
            {
                Kernel.Log("[背包] 操作按钮文字为: " + (label ?? "null") + " (期望 \"" + expectedText + "\")");
                return false;
            }
            btn.onClick.Invoke();
            return true;
        }

        /// <summary>Original ResetScrollPosition: bag Content localPosition.y = 0 (top of the list).</summary>
        public static void ResetBagScroll()
        {
            GameObject content = UiClick.Find(UiPaths.BagContent);
            if (content == null) return;
            Transform tr = content.transform;
            Vector3 lp = tr.localPosition;
            lp.y = 0f;
            tr.localPosition = lp;
        }

        /// <summary>Original SendEscMessage: WM_KEYDOWN + WM_KEYUP for VK_ESCAPE to the foreground window.</summary>
        public static void SendEsc()
        {
            UiClick.PostKeyToForeground(VkEscape, true);
            UiClick.PostKeyToForeground(VkEscape, false);
        }

        /// <summary>
        /// Original SimulateClickOnTarget: fire the first EventTrigger entry of type PointerClick/PointerDown, else fall
        /// back to the standard ExecuteEvents pointer-click / pointer-down handlers. True when something handled it.
        /// </summary>
        public static bool TryClickTarget(GameObject target)
        {
            if (target == null) return false;

            try
            {
                EventTrigger trigger = target.GetComponent<EventTrigger>();
                if (trigger != null && trigger.triggers != null && trigger.triggers.Count > 0)
                {
                    PointerEventData pd = new PointerEventData(EventSystem.current);
                    int n = trigger.triggers.Count;
                    for (int i = 0; i < n; i++)
                    {
                        EventTrigger.Entry entry = trigger.triggers[i];
                        if (entry == null) continue;
                        if (entry.eventID != EventTriggerType.PointerClick && entry.eventID != EventTriggerType.PointerDown) continue;
                        entry.callback.Invoke((BaseEventData)pd);
                        return true;
                    }
                }
            }
            catch (Exception e)
            {
                Kernel.LogWarn("[背包] EventTrigger 点击失败: " + e.Message);
            }

            try
            {
                PointerEventData pd2 = new PointerEventData(EventSystem.current);
                if (ExecuteEvents.Execute<IPointerClickHandler>(target, (BaseEventData)pd2, ExecuteEvents.pointerClickHandler)) return true;
                return ExecuteEvents.Execute<IPointerDownHandler>(target, (BaseEventData)pd2, ExecuteEvents.pointerDownHandler);
            }
            catch (Exception e)
            {
                Kernel.LogWarn("[背包] 指针事件分发失败: " + e.Message);
                return false;
            }
        }

        /// <summary>Active Image whose sprite name equals spriteName exactly (original IsRepairKitVisible / IsFoodItemVisible).</summary>
        public static bool IsItemVisible(string spriteName) => FindActiveImageBySprite(spriteName) != null;

        private static Image FindActiveImageBySprite(string spriteName)
        {
            List<Image> images = UiClick.FindImagesBySpriteName(spriteName, true);
            for (int i = 0; i < images.Count; i++)
            {
                Image img = images[i];
                if (img == null || img.sprite == null || !img.gameObject.activeInHierarchy) continue;
                if (img.sprite.name == spriteName) return img;
            }
            return null;
        }

        /// <summary>Original ClickRepairKit / ClickFoodItem: click the icon, walking up to 5 parents until a handler takes it.</summary>
        public static bool ClickItemBySprite(string spriteName)
        {
            Image img = FindActiveImageBySprite(spriteName);
            if (img == null) return false;
            Transform t = img.transform;
            for (int i = 0; i < 5 && t != null; i++, t = t.parent)
            {
                if (TryClickTarget(t.gameObject)) return true;
            }
            return false;
        }

        // ------------------------------------------------------------------ UI (original 2419-2430)

        public override void DrawColumn(float x, float w, ref float y)
        {
            Widgets.Header(new Rect(x, y, w, 30f), "自动修理");
            y += 40f;

            Enabled = Widgets.Toggle(new Rect(x, y, w, 30f), Enabled, "耐久不足时自动修理");
            y += 35f;

            string status = _repairing ? "修理中..." : (!_autoRunning ? "空闲" : (_waiting ? "等待冷却中..." : "运行中..."));
            Color statusColor = _repairing ? Theme.Warn : (_durabilityDepleted ? Theme.Bad : Theme.Muted);
            Widgets.Label(new Rect(x, y, w, 20f), "修理状态: " + status, statusColor);
            y += 25f;

            if (Widgets.Button(new Rect(x, y, w, 35f), _repairing ? "修理中..." : "手动修理", _repairing) && !_repairing)
            {
                StartRepair();
            }
            y += 45f;
        }
    }
}
