using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HeartopiaToolkit.Core
{
    /// <summary>
    /// 被动背包扫描器。Image.set_sprite 的 Postfix 会把所有名字含 "ui_item_normal" 的图标喂进来；
    /// 记录图标名和格子 Transform（Image 的父的父），供自动进食 / 批量添加使用。
    /// </summary>
    public class ItemScanner
    {
        public readonly List<string> Discovered = new List<string>();
        public readonly Dictionary<string, List<Transform>> Slots = new Dictionary<string, List<Transform>>();

        public void Observe(Sprite sprite)
        {
            if (sprite == null) return;
            string name = sprite.name;
            if (name == null || !name.Contains(UiPaths.ItemSpritePrefix)) return;
            lock (Discovered)
            {
                if (!Discovered.Contains(name)) Discovered.Add(name);
            }
        }

        public void ObserveImage(Image image, Sprite sprite)
        {
            if (image == null || sprite == null) return;
            string name = sprite.name;
            if (name == null || !name.Contains(UiPaths.ItemSpritePrefix)) return;
            Observe(sprite);
            var parent = image.transform.parent;
            var slot = parent != null ? parent.parent : null;
            if (slot == null) return;
            lock (Slots)
            {
                if (!Slots.TryGetValue(name, out var list)) { list = new List<Transform>(); Slots[name] = list; }
                if (!list.Contains(slot)) list.Add(slot);
            }
        }

        public void Clear() { lock (Discovered) Discovered.Clear(); lock (Slots) Slots.Clear(); }

        public List<string> Foods
        {
            get
            {
                var res = new List<string>();
                lock (Discovered)
                {
                    foreach (var n in Discovered)
                    {
                        var l = n.ToLowerInvariant();
                        if (l.Contains("food") || l.Contains("fruit")) res.Add(n);
                    }
                }
                return res;
            }
        }

        public int SlotCount(string spriteName) => Slots.TryGetValue(spriteName, out var l) ? l.Count : 0;

        /// <summary>原版"批量添加"：对该物品每个可见格子的 Root/add@w 触发 times 次 pointer click。</summary>
        public int ClickSlotAddAll(string spriteName, int timesPerSlot)
        {
            int clicked = 0;
            if (string.IsNullOrEmpty(spriteName) || !Slots.TryGetValue(spriteName, out var slots)) return 0;
            for (int i = 0; i < slots.Count; i++)
            {
                var slot = slots[i];
                if (slot == null || !slot.gameObject.activeInHierarchy) continue;
                var add = slot.Find("Root/add@w");
                if (add == null) continue;
                UiClick.ExecutePointerClickTimes(add.gameObject, timesPerSlot);
                clicked++;
            }
            Kernel.Log($"[批量添加] 已对 {clicked} 个物品执行点击");
            return clicked;
        }
    }
}
