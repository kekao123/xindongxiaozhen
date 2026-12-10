using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using HeartopiaToolkit.Core;

namespace HeartopiaToolkit.UI
{
    /// <summary>
    /// 主窗口：标题栏、左侧标签栏、可滚动内容区，以及左上角常驻的小横幅。
    /// 鼠标悬停在窗口上时会屏蔽游戏自身的 UI 输入模块，避免点击穿透。
    /// </summary>
    public sealed class Menu
    {
        /// <summary>绘制一个标签页的内容并返回所需的内容高度。</summary>
        public delegate float TabDraw(float w, float h);

        private readonly List<Tab> _tabs = new List<Tab>();

        private sealed class Tab
        {
            public string Title; public string Desc; public TabDraw Draw;
            public Vector2 Scroll; public float ContentHeight = 10f;
        }

        private static readonly Dictionary<string, string> Descriptions = new Dictionary<string, string>
        {
            { "自动化",   "自动采集、变速、穿墙、修理、进食" },
            { "自动烹饪", "自动点烹饪确认 + 巡逻路线" },
            { "资源采集", "岩石、矿石、树木、果树" },
            { "钓鱼",     "自动甩竿收线 + 钓点农场" },
            { "建造",     "家具摆放碰撞绕过" },
            { "传送",     "自定义点位与 NPC 位置" },
            { "透视雷达", "资源与生物的世界标记" },
            { "气泡",     "自动收集气泡（自动穿墙）" },
            { "雪雕",     "自动雪雕小游戏" },
            { "按键设置", "热键设置" },
            { "批量添加", "背包物品批量添加" },
            { "自动绘画", "把图片画到画布上" },
        };

        public bool Open { get; set; } = true;
        public bool ShowLauncher { get; set; } = true;
        public Rect Window { get; set; } = new Rect(90f, 70f, 960f, 580f);
        public int TabCount => _tabs.Count;
        public string Title => "心动小镇工具箱";
        public string Version => "v1.0";

        private int _selected;
        public int Selected
        {
            get => _selected;
            set => _selected = Mathf.Clamp(value, 0, Mathf.Max(0, _tabs.Count - 1));
        }
        public string SelectedTitle => _tabs.Count > 0 ? _tabs[Selected].Title : "";
        public string SelectedDesc => _tabs.Count > 0 ? _tabs[Selected].Desc : "";

        public void RegisterTab(string title, TabDraw draw)
        {
            if (draw == null) return;
            foreach (var t in _tabs) if (t.Title == title) { t.Draw = draw; return; }
            _tabs.Add(new Tab { Title = title, Desc = Descriptions.TryGetValue(title, out var d) ? d : "", Draw = draw });
        }

        public void Select(string title)
        {
            for (int i = 0; i < _tabs.Count; i++) if (_tabs[i].Title == title) { Selected = i; return; }
        }

        // ====================================================================== 绘制
        private const float HeaderH = 56f;
        private const float SidebarW = 250f;
        private const float TabH = 46f;
        private const float TabGap = 8f;
        private Vector2 _sidebarScroll;

        public void Draw()
        {
            Widgets.BeginSkin();
            try
            {
                if (ShowLauncher) DrawLauncher();
                if (Open) DrawWindow();
            }
            catch (Exception e) { Kernel.LogError("[菜单] 绘制出错: " + e.Message); }
            finally { Widgets.EndSkin(); }
        }

        private void DrawLauncher()
        {
            var r = new Rect(10f, 10f, 256f, 34f);
            Widgets.RoundedRect(r, new Color(0.07f, 0.08f, 0.13f, 0.94f), 8);
            Widgets.Border(r, new Color(0.58f, 0.33f, 0.9f, 0.72f), 1f);
            var icon = new Rect(r.x + 6f, r.y + 6f, 22f, 22f);
            Widgets.RoundedRect(icon, new Color(0.43f, 0.22f, 0.76f, 0.95f), 5);
            Widgets.Label(new Rect(icon.x + 4f, icon.y + 3f, 14f, 14f), "镇", 9, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            Widgets.Label(new Rect(r.x + 34f, r.y + 3f, 122f, r.height - 6f), Title, Widgets.LauncherTitle);
            var btn = new Rect(r.x + r.width - 98f, r.y + 6f, 72f, 22f);
            if (Widgets.Button(btn, Open ? "菜单" : "打开", Open)) Open = true;
            var close = new Rect(r.x + r.width - 22f, r.y + 6f, 16f, 16f);
            bool hover = close.Contains(Event.current.mousePosition);
            Widgets.RoundedRect(close, hover ? Theme.Bad : new Color(0.2f, 0.14f, 0.25f, 0.92f), 4);
            Widgets.Border(close, new Color(0.85f, 0.5f, 0.66f, 0.45f), 1f);
            Widgets.Label(close, "x", Widgets.Close);
            if (Event.current.type == EventType.MouseDown && hover && Event.current.button == 0) { ShowLauncher = false; Event.current.Use(); }
        }

        private void DrawWindow()
        {
            Rect win = Window;
            Widgets.RoundedRect(new Rect(0f, 0f, win.width, win.height), Theme.Bg, 14);
            Widgets.RoundedRect(new Rect(0f, 0f, win.width, win.height * 0.35f), new Color(0.26f, 0.1f, 0.34f, 0.22f), 14);
            Widgets.RoundedRect(new Rect(win.width * 0.45f, 0f, win.width * 0.55f, win.height), new Color(0.08f, 0.17f, 0.26f, 0.12f), 0);
            Widgets.Border(new Rect(0f, 0f, win.width, win.height), Theme.Border, 2f);

            // ---- 标题栏 ----
            Widgets.Rect(new Rect(0f, 0f, win.width, HeaderH), new Color(0.07f, 0.08f, 0.13f, 0.95f));
            Widgets.Rect(new Rect(0f, HeaderH - 1f, win.width, 1f), new Color(0.59f, 0.35f, 0.9f, 0.8f));
            Widgets.Label(new Rect(14f, 4f, 360f, 24f), Title, Widgets.HeaderTitle);
            Widgets.Label(new Rect(14f, 26f, 460f, 20f), Hotkeys.KeyName(Kernel.Settings.Keybinds.MenuKey) + " 开关菜单  •  " + _tabs.Count + " 个模块", Widgets.HeaderSub);
            var chip = new Rect(win.width - 122f, 14f, 66f, 26f);
            Widgets.RoundedRect(chip, new Color(0.43f, 0.21f, 0.76f, 0.92f), 11);
            Widgets.Label(chip, Version, Widgets.Chip);
            var close = new Rect(win.width - 44f, 14f, 28f, 28f);
            bool hoverClose = close.Contains(Event.current.mousePosition);
            Widgets.RoundedRect(close, hoverClose ? Theme.Bad : new Color(0.22f, 0.14f, 0.25f, 0.92f), 8);
            Widgets.Border(close, new Color(0.85f, 0.5f, 0.66f, 0.45f), 1f);
            Widgets.Label(close, "X", Widgets.Close);
            if (Event.current.type == EventType.MouseDown && hoverClose && Event.current.button == 0) { Open = false; Event.current.Use(); }
            GUI.DragWindow(new Rect(0f, 0f, win.width - 150f, HeaderH));

            float bodyH = win.height - HeaderH;

            // ---- 左侧标签栏 ----
            Widgets.Rect(new Rect(0f, HeaderH, SidebarW, bodyH), new Color(0.07f, 0.08f, 0.12f, 0.96f));
            Widgets.Rect(new Rect(SidebarW - 1f, HeaderH, 1f, bodyH), new Color(0.52f, 0.3f, 0.82f, 0.35f));
            var sideView = new Rect(0f, HeaderH, SidebarW, bodyH);
            float sideContent = Mathf.Max(bodyH, 10f + _tabs.Count * (TabH + TabGap));
            _sidebarScroll = GUI.BeginScrollView(sideView, _sidebarScroll, new Rect(0f, 0f, SidebarW - 15f, sideContent));
            float y = 10f;
            for (int i = 0; i < _tabs.Count; i++)
            {
                var t = _tabs[i];
                bool sel = i == Selected;
                // 图标块在左侧（x 10..44），行在其右侧（x 52..），文字不会压住图标
                var row = new Rect(52f, y, SidebarW - 15f - 52f - 8f, TabH);
                var icon = new Rect(10f, y + 6f, 34f, TabH - 12f);
                bool hov = row.Contains(Event.current.mousePosition) || icon.Contains(Event.current.mousePosition);
                Widgets.RoundedRect(row, sel ? new Color(0.34f, 0.17f, 0.62f, 0.95f) : (hov ? new Color(0.17f, 0.18f, 0.27f, 0.95f) : new Color(0.11f, 0.12f, 0.19f, 0.9f)), 9);
                Widgets.Border(row, sel ? new Color(0.7f, 0.5f, 0.98f, 0.95f) : new Color(0.42f, 0.26f, 0.66f, 0.4f), 1f);
                Widgets.RoundedRect(icon, sel ? new Color(0.48f, 0.27f, 0.82f, 1f) : (hov ? new Color(0.25f, 0.2f, 0.36f, 1f) : new Color(0.14f, 0.14f, 0.21f, 1f)), 7);
                Widgets.Label(new Rect(icon.x + 3f, icon.y, icon.width - 6f, icon.height), TabAbbrev(t.Title), 11, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
                var sideStyle = Widgets.Sidebar;
                sideStyle.fontStyle = sel ? FontStyle.Bold : FontStyle.Normal;
                sideStyle.normal.textColor = sel ? Color.white : new Color(0.83f, 0.84f, 0.92f, 1f);
                GUI.Label(new Rect(row.x + 12f, row.y, row.width - 14f, row.height), t.Title, sideStyle);
                if (Event.current.type == EventType.MouseDown && Event.current.button == 0 && hov) { Selected = i; Event.current.Use(); }
                y += TabH + TabGap;
            }
            GUI.EndScrollView();

            // ---- 内容面板 ----
            var content = new Rect(SidebarW, HeaderH, win.width - SidebarW, bodyH);
            Widgets.Rect(content, Theme.Panel);
            var title = new Rect(content.x + 14f, content.y + 12f, content.width - 28f, 58f);
            Widgets.RoundedRect(title, new Color(0.12f, 0.13f, 0.2f, 0.94f));
            Widgets.Border(title, new Color(0.5f, 0.3f, 0.84f, 0.5f), 1f);
            var bigIcon = new Rect(title.x + 12f, title.y + 10f, 36f, 36f);
            Widgets.RoundedRect(bigIcon, new Color(0.43f, 0.22f, 0.76f, 0.98f), 8);
            Widgets.Label(new Rect(bigIcon.x + 5f, bigIcon.y + 5f, bigIcon.width - 10f, bigIcon.height - 10f), TabAbbrev(SelectedTitle), 13, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            Widgets.Label(new Rect(bigIcon.xMax + 10f, title.y + 8f, title.width - 120f, 24f), SelectedTitle, Widgets.TabTitle);
            Widgets.Label(new Rect(bigIcon.xMax + 10f, title.y + 32f, title.width - 120f, 20f), SelectedDesc, Widgets.TabDesc);

            var body = new Rect(content.x + 14f, title.yMax + 12f, content.width - 28f, content.height - 58f - 26f);
            Widgets.RoundedRect(body, new Color(0.1f, 0.11f, 0.17f, 0.9f));
            Widgets.Border(body, new Color(0.45f, 0.28f, 0.73f, 0.45f), 1f);
            var area = new Rect(body.x + 6f, body.y + 6f, body.width - 12f, body.height - 12f);
            GUILayout.BeginArea(area);
            var tab = _tabs[Selected];
            float ch = tab.ContentHeight;
            tab.Scroll = Widgets.BeginScroll(new Rect(0f, 0f, area.width, area.height), ch, tab.Scroll);
            try { ch = tab.Draw(area.width, area.height); }
            catch (Exception e) { Kernel.LogError("[菜单] 标签页 " + tab.Title + " 绘制出错: " + e.Message); }
            Widgets.EndScroll();
            GUILayout.EndArea();
            tab.ContentHeight = Mathf.Max(10f, ch);
        }

        private static string TabAbbrev(string title)
        {
            switch (title)
            {
                case "自动化": return "自";
                case "自动烹饪": return "烹";
                case "资源采集": return "资";
                case "钓鱼": return "钓";
                case "建造": return "建";
                case "传送": return "传";
                case "透视雷达": return "透";
                case "气泡": return "泡";
                case "雪雕": return "雪";
                case "按键设置": return "键";
                case "批量添加": return "批";
                case "自动绘画": return "绘";
                default: return title.Length >= 1 ? title.Substring(0, 1) : "?";
            }
        }

        // ====================================================================== 屏蔽游戏 UI 输入
        private readonly Dictionary<BaseInputModule, bool> _moduleStates = new Dictionary<BaseInputModule, bool>();
        private bool _blocked, _prevNav, _capture;

        /// <summary>每帧调用：鼠标在我们的窗口上时禁用游戏 EventSystem 的输入模块。</summary>
        public void UpdateInputBlock()
        {
            var m = new Vector2(Input.mousePosition.x, Screen.height - Input.mousePosition.y);
            bool overWindow = Open && Window.Contains(m);
            bool overLauncher = ShowLauncher && new Rect(10f, 10f, 256f, 34f).Contains(m);
            if (Input.GetMouseButtonDown(0) && (overWindow || overLauncher)) _capture = true;
            if (Input.GetMouseButtonUp(0)) _capture = false;
            SetBlocked(Open || overLauncher || _capture);
        }

        private void SetBlocked(bool blocked)
        {
            if (blocked == _blocked) return;
            _blocked = blocked;
            var es = EventSystem.current;
            if (es == null) { if (!blocked) _moduleStates.Clear(); return; }
            if (blocked)
            {
                _moduleStates.Clear();
                _prevNav = es.sendNavigationEvents;
                es.sendNavigationEvents = false;
                foreach (var m in es.GetComponents<BaseInputModule>())
                {
                    if (m == null) continue;
                    _moduleStates[m] = m.enabled;
                    m.enabled = false;
                }
                es.SetSelectedGameObject(null);
                return;
            }
            es.sendNavigationEvents = _prevNav;
            foreach (var kv in _moduleStates) if (kv.Key != null) kv.Key.enabled = kv.Value;
            _moduleStates.Clear();
        }

        public void ReleaseInputBlock() => SetBlocked(false);
    }
}
