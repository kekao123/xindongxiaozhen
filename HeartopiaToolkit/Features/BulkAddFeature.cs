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
    /// "Bulk" tab (original DrawBulkContent 6976-7051, ExecuteMultiClick 7053-7080, fields 402-408).
    /// Lists every item icon the ItemScanner has observed, lets the user pick one, and fires 200 pointer clicks on every
    /// matching slot's "Root/add@w" (Kernel.Items.ClickSlotAddAll). Discovery is passive: open the bag so set_sprite fires.
    /// </summary>
    public class BulkAddFeature : Feature
    {
        private const string SpritePrefix = "ui_item_normal_p_";
        private const int ClicksPerSlot = 200;   // original ExecuteMultiClick loop count
        private const float RowHeight = 28f;
        private const float ListHeight = 200f;

        private Vector2 _scroll;

        public BulkAddFeature() : base("批量添加")
        {
        }

        // ------------------------------------------------------------------ public surface

        /// <summary>Sprite name (ui_item_normal_p_*) currently selected, or "" for none.</summary>
        public string SelectedId { get; private set; } = "";

        /// <summary>Number of bag slots observed for the selected item (0 when nothing selected).</summary>
        public int SelectedSlotCount => string.IsNullOrEmpty(SelectedId) ? 0 : Kernel.Items.SlotCount(SelectedId);

        /// <summary>"[R] REFRESH & SCAN BAG": forget every observed icon/slot and the selection; the bag rescans when reopened.</summary>
        public void RefreshScan()
        {
            Kernel.Items.Clear();
            SelectedId = "";
            Kernel.Log("[批量添加] 缓存已清空。请打开背包重新扫描");
        }

        public void Select(string spriteName)
        {
            SelectedId = spriteName ?? "";
            if (!string.IsNullOrEmpty(SelectedId)) Kernel.Log("[批量添加] 已选择 " + SelectedId);
        }

        /// <summary>"SELECT ALL (Bulk Add)": 200 pointer clicks on every visible slot of the selected item. Returns slots hit.</summary>
        public int SelectAll()
        {
            if (string.IsNullOrEmpty(SelectedId))
            {
                Kernel.LogWarn("[批量添加] 未选择物品");
                return 0;
            }
            int slots = Kernel.Items.ClickSlotAddAll(SelectedId, ClicksPerSlot);
            if (slots == 0) Kernel.LogWarn("[批量添加] " + SelectedId + " 没有可见格子 - 请打开背包重新扫描");
            return slots;
        }

        /// <summary>Display name: prefix stripped, upper-case (original text.Replace("ui_item_normal_p_", "").ToUpper()).</summary>
        public static string DisplayName(string spriteName)
        {
            return (spriteName ?? "").Replace(SpritePrefix, "").ToUpperInvariant();
        }

        private static List<string> SnapshotDiscovered()
        {
            // ItemScanner locks on the same list object while Observe() appends from the set_sprite patch.
            lock (Kernel.Items.Discovered)
            {
                return new List<string>(Kernel.Items.Discovered);
            }
        }

        // ------------------------------------------------------------------ UI (original 6976-7051)

        public override void DrawColumn(float x, float w, ref float y)
        {
            Widgets.Header(new Rect(x, y, w, 30f), "批量物品选择");
            y += 40f;

            if (Widgets.Button(new Rect(x, y, w, 35f), "[R] 刷新并扫描背包"))
            {
                RefreshScan();
            }
            y += 45f;

            List<string> names = SnapshotDiscovered();
            Widgets.Label(new Rect(x, y, w, 20f), "已检测到的物品 (打开背包以扫描): " + names.Count);
            y += 25f;

            // ---- scrollable list of discovered icons
            Widgets.Card(new Rect(x, y, w, ListHeight), new Color(0f, 0f, 0f, 0.35f));
            _scroll = Widgets.BeginScroll(new Rect(x, y, w, ListHeight), names.Count * RowHeight, _scroll);
            for (int i = 0; i < names.Count; i++)
            {
                string id = names[i];
                bool selected = id == SelectedId;
                if (Widgets.Button(new Rect(0f, i * RowHeight, w - 20f, 24f), "[" + (selected ? "X" : " ") + "] " + DisplayName(id), selected))
                {
                    Select(id);
                }
            }
            Widgets.EndScroll();
            if (names.Count == 0)
            {
                Widgets.Label(new Rect(x + 10f, y + 8f, w - 20f, 18f), "尚未检测到任何物品 - 请打开背包以扫描图标", 11, FontStyle.Normal, Theme.Muted);
            }
            y += ListHeight + 15f;

            // ---- selection card
            if (!string.IsNullOrEmpty(SelectedId))
            {
                int slots = Kernel.Items.SlotCount(SelectedId);
                Widgets.Card(new Rect(x, y, w, 100f), new Color(0.9f, 1f, 1f, 0.5f));
                Widgets.Label(new Rect(x + 10f, y + 10f, w - 20f, 20f), "已选择: " + DisplayName(SelectedId), Theme.TextBright);
                Widgets.Label(new Rect(x + 10f, y + 30f, w - 20f, 20f), "已找到格子: " + slots, slots > 0 ? Theme.Good : Theme.Warn);
                if (Widgets.Button(new Rect(x + 10f, y + 55f, w - 20f, 35f), "全选 (批量添加)", true))
                {
                    SelectAll();
                }
                y += 110f;
            }
            else
            {
                Widgets.Label(new Rect(x, y, w, 20f), "状态: 等待选择...", Theme.Muted);
                y += 30f;
            }
        }
    }
}
