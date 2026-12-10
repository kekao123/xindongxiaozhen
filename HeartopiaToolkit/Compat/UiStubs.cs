// DUMMY-only no-op stand-ins for the IMGUI layer. The Cpp2IL dummy DLLs of UnityEngine.IMGUIModule are stripped
// (no GUIStyle setters / scroll views), so the real UI\Widgets.cs and UI\Menu.cs are excluded from the dummy compile.
#if DUMMY
using System;
using UnityEngine;
using HeartopiaToolkit.Core;

namespace HeartopiaToolkit.UI
{
    public static class Widgets
    {
        public static Texture2D WhiteTexture => null;
        public static void Rect(Rect r, Color c) { }
        public static void Border(Rect r, Color c, float t = 1f) { }
        public static Texture2D MakeRoundedTex(int w, int h, int radius, Color col) => null;
        public static void SetPixels(Texture2D tex, Color[] px) { }
        public static Color[] GetPixels(Texture2D tex) => Array.Empty<Color>();
        public static void RoundedRect(Rect r, Color c, int radius = 10) { }
        public static void Card(Rect r, Color? bg = null) { }
        public static void Badge(Rect r, bool active) { }
        public static void Label(Rect r, string text) { }
        public static void Label(Rect r, string text, Color color) { }
        public static void Label(Rect r, string text, int fontSize, FontStyle style, Color color, TextAnchor anchor = TextAnchor.UpperLeft) { }
        public static void Header(Rect r, string title) { }
        public static float Slider(Rect r, float value, float min, float max) => value;
        public static float SliderWithValue(Rect r, float value, float min, float max, string fmt = "F1") => value;
        public static bool Button(Rect rect, string text, bool active = false) => false;
        public static bool Toggle(Rect rect, bool value, string text) => value;
        public static Vector2 BeginScroll(Rect view, float contentHeight, Vector2 pos) => pos;
        public static void EndScroll() { }
        public static bool KeybindRow(Rect r, string label, KeyCode key, bool listening) => false;
    }

    public sealed class Menu
    {
        public delegate float TabDraw(float w, float h);
        public bool Open { get; set; } = true;
        public bool ShowLauncher { get; set; } = true;
        public Rect Window { get; set; } = new Rect(90f, 70f, 960f, 580f);
        public int TabCount { get; private set; }
        public int Selected { get; set; }
        public string SelectedTitle => "";
        public string SelectedDesc => "";
        public string Title => "HEARTOPIA TOOLKIT";
        public string Version => "v1.0";
        public void RegisterTab(string title, TabDraw draw) { TabCount++; }
        public void Select(string title) { }
        public void Draw() { }
        public void UpdateInputBlock() { }
        public void ReleaseInputBlock() { }
    }
}
#endif
