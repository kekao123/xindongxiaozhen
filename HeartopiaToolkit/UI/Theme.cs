using UnityEngine;

namespace HeartopiaToolkit.UI
{
    /// <summary>Palette of the menu (dark purple "WEALLSKID" look).</summary>
    public static class Theme
    {
        public static readonly Color Accent = new Color(0.70f, 0.52f, 0.98f, 1f);
        public static readonly Color AccentDeep = new Color(0.42f, 0.20f, 0.76f, 0.95f);
        public static readonly Color Bg = new Color(0.05f, 0.06f, 0.10f, 0.98f);
        public static readonly Color Sidebar = new Color(0.04f, 0.05f, 0.08f, 0.98f);
        public static readonly Color Panel = new Color(0.08f, 0.09f, 0.14f, 0.94f);
        public static readonly Color Card = new Color(0.96f, 0.94f, 1f, 0.9f);
        public static readonly Color CardAlt = new Color(0.12f, 0.13f, 0.20f, 0.94f);
        public static readonly Color Text = new Color(0.82f, 0.84f, 0.93f, 1f);
        public static readonly Color TextBright = new Color(0.95f, 0.92f, 1f, 1f);
        public static readonly Color Muted = new Color(0.72f, 0.74f, 0.85f, 1f);
        public static readonly Color Good = new Color(0.10f, 0.70f, 0.36f, 0.95f);
        public static readonly Color Bad = new Color(0.64f, 0.20f, 0.34f, 0.95f);
        public static readonly Color Warn = new Color(0.93f, 0.72f, 0.22f, 0.95f);
        public static readonly Color Off = new Color(0.28f, 0.30f, 0.36f, 0.9f);
        public static readonly Color Border = new Color(0.52f, 0.26f, 0.86f, 0.55f);

        public static Color WithAlpha(Color c, float a) => new Color(c.r, c.g, c.b, a);
    }
}
