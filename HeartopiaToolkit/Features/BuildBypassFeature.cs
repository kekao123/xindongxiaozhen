using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using MelonLoader;
using HeartopiaToolkit.Core;
using HeartopiaToolkit.UI;

namespace HeartopiaToolkit.Features
{
    /// <summary>
    /// "Build" tab (original DrawBuildContent 3287-3338). The Harmony prefix on XDT.Physics.PhysicsManager.OverlapBoxNonAlloc /
    /// OverlapSphereNonAlloc is applied once at init by Patches and reads the static <see cref="Active"/> flag on every call:
    /// true -> the overlap query returns 0 hits, so furniture can be placed anywhere.
    /// </summary>
    public class BuildBypassFeature : Feature
    {
        /// <summary>Read by Patches every overlap query. Kept in sync with <see cref="Feature.Enabled"/> via OnEnable/OnDisable.</summary>
        public static bool Active;

        public BuildBypassFeature() : base("建造")
        {
        }

        public override void OnEnable()
        {
            Active = true;
            Kernel.Log("[建造绕过] 家具碰撞检测绕过已启用");
        }

        public override void OnDisable()
        {
            Active = false;
            Kernel.Log("[建造绕过] 家具碰撞检测绕过已关闭");
        }

        // ------------------------------------------------------------------ UI (original 3287-3338)

        public override void DrawColumn(float x, float w, ref float y)
        {
            Widgets.Header(new Rect(x, y, w, 32f), "家具摆放绕过");
            y += 40f;

            // ---- card 1: title + toggle
            const float cardHeight = 58f;
            const float toggleWidth = 80f;
            Widgets.Card(new Rect(x, y, w, cardHeight), new Color(0.95f, 0.93f, 1f, 1f));
            Widgets.Label(new Rect(x + 14f, y + 8f, w - 14f - toggleWidth - 26f, 20f), "碰撞检测绕过", 13, FontStyle.Bold, Theme.TextBright);
            Enabled = Widgets.Toggle(new Rect(x + w - toggleWidth - 12f, y + (cardHeight - 32f) * 0.5f, toggleWidth, 32f), Enabled, "");
            y += cardHeight + 12f;

            // ---- card 2: status badge + text
            const float statusHeight = 46f;
            const float badgeWidth = 70f;
            const float badgeHeight = 28f;
            Widgets.Card(new Rect(x, y, w, statusHeight), Active ? new Color(0.88f, 0.78f, 1f, 1f) : new Color(0.92f, 0.9f, 0.96f, 1f));
            Widgets.Badge(new Rect(x + 14f, y + (statusHeight - badgeHeight) * 0.5f, badgeWidth, badgeHeight), Active);
            Widgets.Label(
                new Rect(x + 14f + badgeWidth + 10f, y + (statusHeight - 18f) * 0.5f, w - badgeWidth - 40f, 18f),
                Active ? "绕过已启用 — 可在任意位置摆放" : "绕过已关闭 — 正常碰撞规则",
                12, FontStyle.Bold,
                Active ? new Color(0.78f, 0.62f, 1f, 1f) : Theme.Muted,
                TextAnchor.MiddleCenter);
            y += statusHeight + 14f;

            Widgets.Label(new Rect(x, y, w, 18f),
                "启用后，家具摆放将忽略其他物体。关闭开关即可恢复正常规则。",
                10, FontStyle.Normal, Theme.Muted);
            y += 24f;
        }
    }
}
