using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using MelonLoader;
using HeartopiaToolkit.Core;
using HeartopiaToolkit.UI;

namespace HeartopiaToolkit.Features
{
    /// <summary>
    /// Auto Eat (original fields 460-503, StartAutoEatStandalone..ResetScrollPosition 6453-6676, TryReadEnergy 6810-6848,
    /// OnUpdate glue 3822-3858, UI 2431-2545). Standalone: when energy &lt;= threshold and foods are selected, open the bag,
    /// scroll to a selected food icon, click it, click "Eat", repeat until energy is full or the food runs out, close the bag.
    /// No own tab: DrawColumn is rendered inside the host tab.
    /// </summary>
    public class AutoEatFeature : Feature
    {
        private const string ThresholdKey = "AutoEat.Threshold";
        private const string FoodsKey = "AutoEat.SelectedFoods";
        private const string SpritePrefix = "ui_item_normal_p_";
        private const int MinThreshold = 5;
        private const int MaxThreshold = 50;
        private const int MaxScrollAttempts = 30;
        private const float EnergyCheckInterval = 1f;
        private const float PopupSeconds = 5f;
        private const float FullEnergy = 100f;

        // Safety nets (not in the original): a run stops after this many "Eat" clicks or this many seconds.
        private const int MaxEatActionsPerRun = 60;
        private const float MaxEatDurationSeconds = 180f;

        private readonly List<string> _selected = new List<string>();

        // ---- step machine (original isEating / eatStep / eatStepTimer / eatScrollAttempts / currentFoodIndex) ----
        private bool _eating;
        private int _step;
        private float _stepTimer;
        private int _scrollAttempts;
        private int _foodIndex;
        private int _eatActions;
        private float _eatStartedAt;

        // ---- energy (original currentEnergy / maxEnergy / lastEnergyCheckTime) ----
        private int _energy = -1;
        private int _maxEnergy = -1;
        private float _lastEnergyCheck;

        // ---- UI state (original showOutOfFoodPopup / outOfFoodPopupTimer / showFoodDropdown / foodDropdownScroll) ----
        private bool _showPopup;
        private float _popupUntil;
        private bool _showDropdown;
        private Vector2 _dropdownScroll;
        private bool _bagOpenedByDropdown;

        public AutoEatFeature()
        {
            Threshold = Mathf.Clamp(Kernel.Settings.GetInt(ThresholdKey, 20), MinThreshold, MaxThreshold);
            string saved = Kernel.Settings.Get(FoodsKey, "");
            if (!string.IsNullOrEmpty(saved))
            {
                string[] parts = saved.Split('|');
                for (int i = 0; i < parts.Length; i++)
                {
                    string s = parts[i].Trim();
                    if (s.Length > 0 && !_selected.Contains(s)) _selected.Add(s);
                }
            }
        }

        // ------------------------------------------------------------------ public surface

        /// <summary>Energy level at which the standalone eater kicks in (5-50, persisted "AutoEat.Threshold", default 20).</summary>
        public int Threshold { get; private set; }

        public int CurrentEnergy => _energy;
        public int MaxEnergy => _maxEnergy;
        public bool IsEating => _eating;
        public int EatStep => _step;

        /// <summary>Sprite names (ui_item_normal_p_*) the eater may consume, in the order they are tried.</summary>
        public IReadOnlyList<string> SelectedFoods => _selected;

        public bool ShowFoodDropdown => _showDropdown;

        public void SetThreshold(int value)
        {
            value = Mathf.Clamp(value, MinThreshold, MaxThreshold);
            if (value == Threshold) return;
            Threshold = value;
            Kernel.Settings.Set(ThresholdKey, Threshold);
        }

        public bool IsFoodSelected(string spriteName) => _selected.Contains(spriteName);

        public void SetFoodSelected(string spriteName, bool selected)
        {
            if (string.IsNullOrEmpty(spriteName)) return;
            bool changed = false;
            if (selected && !_selected.Contains(spriteName)) { _selected.Add(spriteName); changed = true; }
            else if (!selected && _selected.Contains(spriteName)) { _selected.Remove(spriteName); changed = true; }
            if (changed) SaveSelectedFoods();
        }

        private void SaveSelectedFoods()
        {
            Kernel.Settings.Set(FoodsKey, string.Join("|", _selected.ToArray()));
        }

        /// <summary>Energy text "12/30" -> current / max. False when the label is missing or not in that form.</summary>
        public static bool TryReadEnergy(out int current, out int max)
        {
            current = -1;
            max = -1;
            string s = UiClick.GetText(UiPaths.EnergyText);
            if (string.IsNullOrEmpty(s)) return false;
            string[] parts = s.Split('/');
            if (parts.Length != 2) return false;
            if (!int.TryParse(parts[0].Trim(), out current)) return false;
            return int.TryParse(parts[1].Trim(), out max);
        }

        // ------------------------------------------------------------------ lifecycle

        public override void OnEnable()
        {
            _lastEnergyCheck = 0f;
            Kernel.Log($"[自动进食] 已启用 (阈值 {Threshold})");
        }

        public override void OnDisable()
        {
            if (_eating) StopAutoEat();
            if (_showDropdown)
            {
                _showDropdown = false;
                if (_bagOpenedByDropdown) AutoRepairFeature.CloseBag();
                _bagOpenedByDropdown = false;
            }
            Kernel.Log("[自动进食] 已关闭");
        }

        public override void OnUpdate()
        {
            // Original 3822-3830: poll the energy label once per second.
            if (Time.unscaledTime - _lastEnergyCheck >= EnergyCheckInterval)
            {
                _lastEnergyCheck = Time.unscaledTime;
                if (TryReadEnergy(out int cur, out int max))
                {
                    _energy = cur;
                    _maxEnergy = max;
                }
            }

            // Original 3843-3846: standalone trigger (the old auto-farm coupling is gone).
            if (Enabled && !_eating && _energy >= 0 && _energy <= Threshold && _selected.Count > 0)
            {
                StartAutoEat();
            }

            if (_eating) ExecuteEatStep();
        }

        // ------------------------------------------------------------------ step machine

        public bool StartAutoEat()
        {
            if (_eating) return true;
            if (_selected.Count == 0)
            {
                ShowPopup();
                return false;
            }
            _eating = true;
            _step = 0;
            _scrollAttempts = 0;
            _foodIndex = 0;
            _eatActions = 0;
            _eatStartedAt = Time.unscaledTime;
            _stepTimer = Time.unscaledTime;
            Kernel.Log($"[自动进食] 已开始。食物: {_selected.Count}, 能量: {(_energy >= 0 ? _energy + "/" + _maxEnergy : "N/A")}");
            return true;
        }

        /// <summary>Stops the run; closes the bag when closeBag is true (callers that already closed it pass false).</summary>
        public void StopAutoEat(bool closeBag = true)
        {
            if (!_eating) return;
            _eating = false;
            _step = 0;
            if (closeBag) AutoRepairFeature.CloseBag();
            Kernel.Log($"[自动进食] 已停止。能量: {(_energy >= 0 ? _energy + "/" + _maxEnergy : "N/A")}");
        }

        private void ShowPopup()
        {
            _showPopup = true;
            _popupUntil = Time.unscaledTime + PopupSeconds;
        }

        private void ExecuteEatStep()
        {
            if (Time.unscaledTime < _stepTimer) return;

            if (_eatActions >= MaxEatActionsPerRun || Time.unscaledTime - _eatStartedAt > MaxEatDurationSeconds)
            {
                AutoRepairFeature.CloseBag();
                StopAutoEat(false);
                Kernel.LogWarn("[自动进食] 已达到安全上限，本次运行已中止");
                return;
            }

            switch (_step)
            {
                case 0: // open the bag
                    if (AutoRepairFeature.OpenBag())
                    {
                        _step = 1;
                        _stepTimer = Time.unscaledTime + 0.5f;
                        _scrollAttempts = 0;
                    }
                    else
                    {
                        AutoRepairFeature.CloseBag();
                        StopAutoEat(false);
                    }
                    break;

                case 1: // find the current food icon, scrolling the bag as needed
                {
                    if (_foodIndex >= _selected.Count)
                    {
                        // Every selected food was tried and none was in the bag.
                        AutoRepairFeature.CloseBag();
                        ShowPopup();
                        Kernel.Log("[自动进食] 食物已用完");
                        StopAutoEat(false);
                        break;
                    }

                    string spriteName = _selected[_foodIndex];
                    if (AutoRepairFeature.IsItemVisible(spriteName))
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
                        // Not in the bag -> next food, back to the top of the list.
                        _foodIndex++;
                        _scrollAttempts = 0;
                        AutoRepairFeature.ResetBagScroll();
                        _stepTimer = Time.unscaledTime + 0.2f;
                    }
                    break;
                }

                case 2: // click the food icon
                {
                    string spriteName = _selected[_foodIndex];
                    if (AutoRepairFeature.ClickItemBySprite(spriteName))
                    {
                        _step = 3;
                        _stepTimer = Time.unscaledTime + 0.5f;
                        break;
                    }
                    _foodIndex++;
                    _scrollAttempts = 0;
                    AutoRepairFeature.ResetBagScroll();
                    _step = 1;
                    _stepTimer = Time.unscaledTime + 0.2f;
                    break;
                }

                case 3: // click "Eat"
                    if (AutoRepairFeature.ClickBagOperateButton("Eat"))
                    {
                        _eatActions++;
                        _step = 4;
                        _stepTimer = Time.unscaledTime + 0.5f;
                    }
                    else
                    {
                        AutoRepairFeature.CloseBag();
                        StopAutoEat(false);
                    }
                    break;

                case 4: // re-read energy; stop when full, otherwise eat another of the same food
                {
                    if (TryReadEnergy(out int cur, out int max))
                    {
                        _energy = cur;
                        _maxEnergy = max;
                    }
                    bool full = _energy >= FullEnergy || (_maxEnergy > 0 && _energy >= _maxEnergy);
                    if (full)
                    {
                        _step = 5;
                        _stepTimer = Time.unscaledTime + 0.3f;
                        break;
                    }
                    _scrollAttempts = 0;
                    AutoRepairFeature.ResetBagScroll();
                    _step = 1;
                    _stepTimer = Time.unscaledTime + 0.3f;
                    break;
                }

                case 5: // done
                    AutoRepairFeature.CloseBag();
                    StopAutoEat(false);
                    break;
            }
        }

        // ------------------------------------------------------------------ UI (original 2431-2545)

        public override void DrawColumn(float x, float w, ref float y)
        {
            Widgets.Header(new Rect(x, y, w, 30f), "自动进食");
            y += 40f;

            Enabled = Widgets.Toggle(new Rect(x, y, w, 30f), Enabled, "能量不足时自动进食");
            y += 35f;

            Widgets.Label(new Rect(x, y, w, 20f), "能量阈值: " + Threshold);
            y += 22f;
            SetThreshold(Mathf.RoundToInt(Widgets.Slider(new Rect(x, y, w, 20f), Threshold, MinThreshold, MaxThreshold)));
            y += 28f;

            string energyText = _energy >= 0 ? (_energy + "/" + (_maxEnergy >= 0 ? _maxEnergy.ToString() : "?")) : "N/A";
            Widgets.Label(new Rect(x, y, w, 20f), "当前能量: " + energyText,
                (_energy >= 0 && _energy <= Threshold) ? Theme.Warn : Theme.Text);
            y += 25f;

            if (_eating)
            {
                Widgets.Label(new Rect(x, y, w, 20f), "进食中... 步骤: " + _step + "  (食物 " + (_foodIndex + 1) + "/" + _selected.Count + ")", Theme.Warn);
                y += 25f;
            }

            // ---- food dropdown
            if (Widgets.Button(new Rect(x, y, w, 30f), _showDropdown ? "选择食物 [^]" : "选择食物 [v]"))
            {
                _showDropdown = !_showDropdown;
                if (_showDropdown)
                {
                    // Original: forget the food icons seen so far and open the bag so they are re-observed.
                    // If the bag is already open nothing will re-set sprites, so keep the current scan in that case.
                    if (!UiClick.IsActive(UiPaths.BagPanel))
                    {
                        Kernel.Items.Clear();
                        _bagOpenedByDropdown = AutoRepairFeature.OpenBag();
                    }
                    else
                    {
                        _bagOpenedByDropdown = false;
                    }
                    Kernel.Log("[自动进食] 食物下拉列表已打开 - 已打开背包以扫描");
                }
                else
                {
                    if (_bagOpenedByDropdown) AutoRepairFeature.CloseBag();
                    _bagOpenedByDropdown = false;
                }
            }
            y += 35f;

            if (_showDropdown)
            {
                List<string> foods = Kernel.Items.Foods;
                int viewHeight = Mathf.Clamp(foods.Count * 25, 25, 150);
                int contentHeight = Mathf.Max(foods.Count * 25, 25);
                Widgets.Card(new Rect(x, y, w, viewHeight), new Color(0f, 0f, 0f, 0.35f));
                _dropdownScroll = Widgets.BeginScroll(new Rect(x, y, w, viewHeight), contentHeight, _dropdownScroll);
                for (int i = 0; i < foods.Count; i++)
                {
                    string food = foods[i];
                    bool on = _selected.Contains(food);
                    bool now = Widgets.Toggle(new Rect(0f, i * 25f, w - 20f, 22f), on, DisplayName(food));
                    if (now != on) SetFoodSelected(food, now);
                }
                Widgets.EndScroll();
                if (foods.Count == 0)
                {
                    Widgets.Label(new Rect(x + 10f, y + 5f, w - 20f, 18f), "尚未发现食物图标 - 请打开背包", 11, FontStyle.Normal, Theme.Muted);
                }
                y += viewHeight + 5f;
            }

            // ---- selected foods
            if (_selected.Count > 0)
            {
                Widgets.Label(new Rect(x, y, w, 20f), "已选食物:");
                y += 20f;
                string[] snapshot = _selected.ToArray();
                for (int i = 0; i < snapshot.Length; i++)
                {
                    string label = (i + 1) + ". " + DisplayName(snapshot[i]) + (_showDropdown && !Kernel.Items.Foods.Contains(snapshot[i]) ? "  (背包中未发现)" : "");
                    bool stillOn = Widgets.Toggle(new Rect(x + 10f, y, w - 10f, 20f), true, label);
                    if (!stillOn) SetFoodSelected(snapshot[i], false);
                    y += 20f;
                }
                y += 5f;
            }

            // ---- out-of-food popup (5 s)
            if (_showPopup && Time.unscaledTime < _popupUntil)
            {
                Widgets.RoundedRect(new Rect(x, y, w, 30f), new Color(0.9f, 0.2f, 0.2f, 0.9f), 8);
                Widgets.Label(new Rect(x + 10f, y + 5f, w - 20f, 20f), "未选择食物或食物已用完！", Theme.TextBright);
                y += 35f;
            }
            else
            {
                _showPopup = false;
            }
        }

        private static string DisplayName(string spriteName)
        {
            return (spriteName ?? "").Replace(SpritePrefix, "").ToUpperInvariant();
        }
    }
}
