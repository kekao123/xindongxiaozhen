using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.EventSystems;
using HeartopiaToolkit.Core;

namespace HeartopiaToolkit.UI
{
    /// <summary>
    /// Rect-based IMGUI widgets reproducing the look of the reference menu (rounded cards, purple accent, pill toggles).
    /// Every widget is safe to call from any OnGUI pass; drawing is restricted to Repaint where needed.
    /// </summary>
    public static class Widgets
    {
        private static Texture2D _white;
        private static bool _stylesReady;
        private static Font _cjkFont;
        private static readonly Dictionary<string, Texture2D> _rounded = new Dictionary<string, Texture2D>();

        /// <summary>支持中文的系统字体（微软雅黑 → 黑体 → 宋体），IMGUI 默认的 Arial 没有汉字字形。</summary>
        public static Font CjkFont
        {
            get
            {
                if (_cjkFont != null) return _cjkFont;
                try
                {
#if !DUMMY
                    _cjkFont = Font.CreateDynamicFontFromOSFont(new[] { "Microsoft YaHei", "Microsoft YaHei UI", "SimHei", "SimSun", "Noto Sans CJK SC" }, 14);
                    if (_cjkFont == null) _cjkFont = Font.CreateDynamicFontFromOSFont("Arial", 14);
#endif
                }
                catch { _cjkFont = null; }
                return _cjkFont;
            }
        }

        private static GUIStyle _vScroll, _vThumb, _hSlider, _hThumb, _badge, _sliderVal, _btn, _toggle, _headerTitle,
            _headerSub, _chip, _close, _sidebar, _tabTitle, _tabDesc, _launcherTitle, _label;

        public static Texture2D WhiteTexture
        {
            get
            {
                if (_white == null)
                {
                    _white = new Texture2D(1, 1);
                    _white.SetPixel(0, 0, Color.white);
                    _white.Apply();
                }
                return _white;
            }
        }

        private static void EnsureStyles()
        {
            if (_stylesReady && _btn != null) return;
            _vScroll = new GUIStyle(GUI.skin.verticalScrollbar) { fixedWidth = 7f };
            _vScroll.normal.background = MakeRoundedTex(7, 7, 3, new Color(0.07f, 0.08f, 0.12f, 0.85f));
            _vThumb = new GUIStyle(GUI.skin.verticalScrollbarThumb) { fixedWidth = 7f };
            _vThumb.normal.background = MakeRoundedTex(7, 7, 3, new Color(0.56f, 0.31f, 0.89f, 0.88f));
            _vThumb.hover.background = MakeRoundedTex(7, 7, 3, new Color(0.66f, 0.44f, 0.96f, 0.95f));
            _vThumb.active.background = _vThumb.hover.background;
            _hSlider = new GUIStyle(GUI.skin.horizontalSlider) { fixedHeight = 8f };
            _hSlider.normal.background = MakeRoundedTex(32, 8, 4, new Color(0.22f, 0.24f, 0.31f, 0.95f));
            _hThumb = new GUIStyle(GUI.skin.horizontalSliderThumb) { fixedWidth = 14f, fixedHeight = 16f };
            _hThumb.normal.background = MakeRoundedTex(14, 16, 7, new Color(0.7f, 0.52f, 0.98f, 0.98f));
            _hThumb.hover.background = MakeRoundedTex(14, 16, 7, new Color(0.78f, 0.63f, 1f, 1f));
            _hThumb.active.background = _hThumb.hover.background;

            _badge = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 11, fontStyle = FontStyle.Bold };
            _badge.normal.textColor = Color.white;
            _sliderVal = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 12, fontStyle = FontStyle.Bold };
            _btn = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 13 };
            _toggle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleLeft, fontSize = 13 };
            _headerTitle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleLeft, fontSize = 18, fontStyle = FontStyle.Bold };
            _headerTitle.normal.textColor = new Color(0.95f, 0.92f, 1f, 1f);
            _headerSub = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleLeft, fontSize = 11 };
            _headerSub.normal.textColor = new Color(0.73f, 0.74f, 0.86f, 1f);
            _chip = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 11, fontStyle = FontStyle.Bold };
            _chip.normal.textColor = Color.white;
            _close = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 13, fontStyle = FontStyle.Bold };
            _close.normal.textColor = Color.white;
            _sidebar = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleLeft, fontSize = 13 };
            _tabTitle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleLeft, fontSize = 16, fontStyle = FontStyle.Bold };
            _tabTitle.normal.textColor = new Color(0.95f, 0.93f, 1f, 1f);
            _tabDesc = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleLeft, fontSize = 11 };
            _tabDesc.normal.textColor = new Color(0.72f, 0.74f, 0.85f, 1f);
            _launcherTitle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleLeft, fontSize = 11, fontStyle = FontStyle.Bold };
            _launcherTitle.normal.textColor = new Color(0.96f, 0.94f, 1f, 1f);
            _label = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleLeft, fontSize = 12 };
            _label.normal.textColor = Theme.Text;
            // 所有缓存样式统一换成中文字体，否则汉字会显示为方块
            var font = CjkFont;
            if (font != null)
            {
                foreach (var s in new[] { _badge, _sliderVal, _btn, _toggle, _headerTitle, _headerSub, _chip, _close, _sidebar, _tabTitle, _tabDesc, _launcherTitle, _label }) s.font = font;
            }
            _stylesReady = true;
        }

        internal static void BeginSkin()
        {
            EnsureStyles();
            var v = GUI.skin.verticalScrollbar; var t = GUI.skin.verticalScrollbarThumb;
            var f = GUI.skin.font;
            GUI.skin.verticalScrollbar = _vScroll; GUI.skin.verticalScrollbarThumb = _vThumb;
            if (CjkFont != null) GUI.skin.font = CjkFont;
            _savedV = v; _savedT = t; _savedF = f;
        }
        private static GUIStyle _savedV, _savedT;
        private static Font _savedF;
        internal static void EndSkin() { GUI.skin.verticalScrollbar = _savedV; GUI.skin.verticalScrollbarThumb = _savedT; GUI.skin.font = _savedF; }

        // ------------------------------------------------------------------ primitives
        public static void Rect(Rect r, Color c)
        {
            var prev = GUI.color; GUI.color = c; GUI.DrawTexture(r, WhiteTexture); GUI.color = prev;
        }

        public static void Border(Rect r, Color c, float t = 1f)
        {
            Rect(new Rect(r.x, r.y, r.width, t), c);
            Rect(new Rect(r.x, r.y + r.height - t, r.width, t), c);
            Rect(new Rect(r.x, r.y, t, r.height), c);
            Rect(new Rect(r.x + r.width - t, r.y, t, r.height), c);
        }

        public static Texture2D MakeRoundedTex(int w, int h, int radius, Color col)
        {
            int max = Mathf.Min(w, h) / 2;
            if (radius > max) radius = max;
            string key = $"{w}x{h}r{radius}_{col.r:F2}{col.g:F2}{col.b:F2}{col.a:F2}";
            if (_rounded.TryGetValue(key, out var cached) && cached != null) return cached;
            var tex = new Texture2D(w, h, GraphicsFormat.R8G8B8A8_UNorm, TextureCreationFlags.None);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int dx = x < w / 2 ? x : w - 1 - x;
                    int dy = y < h / 2 ? y : h - 1 - y;
                    if (dx < radius && dy < radius)
                    {
                        float ex = radius - dx - 0.5f, ey = radius - dy - 0.5f;
                        float d = Mathf.Sqrt(ex * ex + ey * ey);
                        float a = Mathf.Clamp01(radius + 0.5f - d);
                        px[y * w + x] = new Color(col.r, col.g, col.b, col.a * a);
                    }
                    else px[y * w + x] = col;
                }
            }
            SetPixels(tex, px);
            tex.Apply();
            _rounded[key] = tex;
            return tex;
        }

        /// <summary>Texture2D.SetPixels that works for Il2Cpp interop (Il2CppStructArray) and plain Unity (Color[]).</summary>
        public static void SetPixels(Texture2D tex, Color[] px)
        {
#if !DUMMY
            tex.SetPixels(new Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<Color>(px));
#else
            tex.SetPixels(px);
#endif
        }

        /// <summary>Texture2D.GetPixels() → managed Color[].</summary>
        public static Color[] GetPixels(Texture2D tex)
        {
#if !DUMMY
            var src = tex.GetPixels();
            var dst = new Color[src.Length];
            for (int i = 0; i < dst.Length; i++) dst[i] = src[i];
            return dst;
#else
            return tex.GetPixels();
#endif
        }

        public static void RoundedRect(Rect r, Color c, int radius = 10)
        {
            if (Event.current.type != EventType.Repaint) return;
            int w = Mathf.Max(1, (int)r.width), h = Mathf.Max(1, (int)r.height);
            radius = Mathf.Min(radius, Mathf.Min(w, h) / 2);
            var tex = MakeRoundedTex(w, h, radius, c);
            var prev = GUI.color; GUI.color = Color.white;
            GUI.DrawTexture(r, tex);
            GUI.color = prev;
        }

        public static void Card(Rect r, Color? bg = null)
        {
            Color baseCol = bg ?? Theme.Card;
            Color c = Color.Lerp(new Color(0.1f, 0.11f, 0.16f, 0.96f), baseCol, 0.14f);
            RoundedRect(r, c, 10);
            Border(r, new Color(0.52f, 0.26f, 0.86f, 0.28f), 1f);
            RoundedRect(new Rect(r.x + 1f, r.y + 1f, Mathf.Max(1f, r.width - 2f), 1f), new Color(1f, 1f, 1f, 0.05f), 0);
        }

        public static void Badge(Rect r, bool active)
        {
            Color c = active ? Theme.Good : Theme.Off;
            RoundedRect(r, c, (int)(r.height / 2f));
            EnsureStyles();
            GUI.Label(r, active ? "ON" : "OFF", _badge);
        }

        public static void Label(Rect r, string text) => Label(r, text, Theme.Text);

        /// <summary>Label with an explicit cached GUIStyle (header/sidebar styles owned by Menu).</summary>
        public static void Label(Rect r, string text, GUIStyle style) => GUI.Label(r, text, style);

        public static void Label(Rect r, string text, Color color)
        {
            EnsureStyles();
            _label.normal.textColor = color;
            GUI.Label(r, text, _label);
        }

        public static void Label(Rect r, string text, int fontSize, FontStyle style, Color color, TextAnchor anchor = TextAnchor.UpperLeft)
        {
            var gs = new GUIStyle(GUI.skin.label) { alignment = anchor, fontSize = fontSize, fontStyle = style };
            gs.normal.textColor = color;
            if (CjkFont != null) gs.font = CjkFont;
            GUI.Label(r, text, gs);
        }

        public static void Header(Rect r, string title)
        {
            RoundedRect(r, new Color(0.13f, 0.14f, 0.22f, 0.96f), 8);
            Border(r, new Color(0.53f, 0.3f, 0.84f, 0.45f), 1f);
            var icon = new Rect(r.x + 8f, r.y + 4f, r.height - 8f, r.height - 8f);
            RoundedRect(icon, new Color(0.41f, 0.2f, 0.74f, 0.96f), 6);
            Label(new Rect(icon.xMax + 8f, r.y, r.width - icon.width - 16f, r.height), title, 13, FontStyle.Bold, new Color(0.94f, 0.92f, 1f, 1f), TextAnchor.MiddleLeft);
        }

        public static float Slider(Rect r, float value, float min, float max)
        {
            EnsureStyles();
            return GUI.HorizontalSlider(r, value, min, max, _hSlider, _hThumb);
        }

        /// <summary>Slider with a value pill on the right (same geometry as the reference SliderWithValue).</summary>
        public static float SliderWithValue(Rect r, float value, float min, float max, string fmt = "F1")
        {
            const float pill = 52f, gap = 8f;
            var track = new Rect(r.x, r.y + 3f, r.width - pill - gap, r.height - 6f);
            var val = new Rect(r.x + r.width - pill, r.y, pill, r.height);
            value = Slider(track, value, min, max);
            RoundedRect(val, new Color(0.13f, 0.15f, 0.22f, 0.95f), 7);
            Border(val, new Color(0.52f, 0.26f, 0.86f, 0.4f), 1f);
            EnsureStyles();
            _sliderVal.normal.textColor = new Color(0.92f, 0.9f, 1f, 1f);
            GUI.Label(val, value.ToString(fmt), _sliderVal);
            return value;
        }

        public static bool Button(Rect rect, string text, bool active = false)
        {
            bool result = false;
            var e = Event.current;
            bool hover = rect.Contains(e.mousePosition);
            Color bg = active ? new Color(0.42f, 0.2f, 0.76f, 0.95f) : (hover ? new Color(0.19f, 0.19f, 0.28f, 0.98f) : new Color(0.13f, 0.14f, 0.21f, 0.95f));
            Color fg = active ? Color.white : (hover ? new Color(0.96f, 0.94f, 1f, 1f) : new Color(0.83f, 0.84f, 0.93f, 1f));
            Color border = active ? new Color(0.66f, 0.45f, 0.96f, 0.95f) : new Color(0.5f, 0.32f, 0.78f, 0.42f);
            RoundedRect(rect, bg, 8);
            Border(rect, border, 1f);
            EnsureStyles();
            _btn.fontStyle = active ? FontStyle.Bold : FontStyle.Normal;
            _btn.normal.textColor = fg;
            GUI.Label(rect, text, _btn);
            if (e.type == EventType.MouseDown && hover && e.button == 0) { result = true; e.Use(); }
            return result;
        }

        /// <summary>Pill toggle. Returns the (possibly flipped) value. Compact mode when text is empty or rect too narrow.</summary>
        public static bool Toggle(Rect rect, bool value, string text)
        {
            var e = Event.current;
            bool hover = rect.Contains(e.mousePosition);
            bool compact = string.IsNullOrEmpty(text) || rect.width < 140f;
            if (!compact)
            {
                RoundedRect(rect, hover ? new Color(0.16f, 0.17f, 0.25f, 0.92f) : new Color(0.12f, 0.13f, 0.2f, 0.88f), 8);
                Border(rect, new Color(0.5f, 0.32f, 0.78f, 0.35f), 1f);
            }
            float pillW = compact ? Mathf.Clamp(rect.width - 8f, 36f, 60f) : 50f;
            float pillH = Mathf.Min(24f, rect.height - 6f);
            float px = compact ? rect.x + (rect.width - pillW) * 0.5f : rect.x + rect.width - pillW - 10f;
            var pill = new Rect(px, rect.y + (rect.height - pillH) / 2f, pillW, pillH);
            RoundedRect(pill, value ? new Color(0.41f, 0.2f, 0.75f, 1f) : new Color(0.27f, 0.29f, 0.36f, 1f), (int)(pillH / 2f));
            float knob = pillH - 4f;
            float kx = value ? pill.x + pillW - knob - 2f : pill.x + 2f;
            RoundedRect(new Rect(kx, pill.y + 2f, knob, knob), new Color(0.96f, 0.96f, 1f, 1f), (int)(knob / 2f));
            if (!compact)
            {
                EnsureStyles();
                _toggle.normal.textColor = hover ? new Color(0.95f, 0.92f, 1f, 1f) : new Color(0.83f, 0.84f, 0.93f, 1f);
                GUI.Label(new Rect(rect.x + 12f, rect.y, Mathf.Max(10f, rect.width - pillW - 38f - 32f), rect.height), text, _toggle);
                Badge(new Rect(rect.x + rect.width - pillW - 38f - 14f, rect.y + (rect.height - 20f) / 2f, 38f, 20f), value);
            }
            if (e.type == EventType.MouseDown && hover && e.button == 0) { value = !value; e.Use(); }
            return value;
        }

        public static Vector2 BeginScroll(Rect view, float contentHeight, Vector2 pos)
        {
            return GUI.BeginScrollView(view, pos, new Rect(0f, 0f, Mathf.Max(10f, view.width - 20f), Mathf.Max(contentHeight, view.height)));
        }
        public static void EndScroll() => GUI.EndScrollView();

        /// <summary>"label ..... [KEY]" row; returns true when clicked (caller starts Hotkeys.Begin).</summary>
        public static bool KeybindRow(Rect r, string label, KeyCode key, bool listening)
        {
            var e = Event.current;
            bool hover = r.Contains(e.mousePosition);
            RoundedRect(r, new Color(0.12f, 0.13f, 0.2f, 0.9f), 8);
            Border(r, new Color(0.5f, 0.32f, 0.78f, 0.3f), 1f);
            Label(new Rect(r.x + 10f, r.y, r.width - 130f, r.height), label, Theme.TextBright);
            var keyRect = new Rect(r.xMax - 118f, r.y + 4f, 110f, r.height - 8f);
            bool clicked = Button(keyRect, listening ? "按下按键..." : Hotkeys.KeyName(key), listening);
            if (clicked) e.Use();
            return clicked;
        }

        // ------------------------------------------------------------------ window chrome styles (used by Menu)
        internal static GUIStyle HeaderTitle => _headerTitle;
        internal static GUIStyle HeaderSub => _headerSub;
        internal static GUIStyle Chip => _chip;
        internal static GUIStyle Close => _close;
        internal static GUIStyle Sidebar => _sidebar;
        internal static GUIStyle TabTitle => _tabTitle;
        internal static GUIStyle TabDesc => _tabDesc;
        internal static GUIStyle LauncherTitle => _launcherTitle;
        internal static GUIStyle VScroll => _vScroll;
        internal static GUIStyle VThumb => _vThumb;
    }
}
