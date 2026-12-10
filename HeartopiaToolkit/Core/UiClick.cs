using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if DUMMY
using TMP = TMPro;
#else
using TMP = Il2CppTMPro;
#endif

namespace HeartopiaToolkit.Core
{
    /// <summary>UI 自动化辅助：按路径/名字查找、点按钮、合成指针事件、向游戏窗口发按键。</summary>
    public static class UiClick
    {
        public static GameObject Find(string path) => string.IsNullOrEmpty(path) ? null : GameObject.Find(path);

        public static bool IsActive(string path)
        {
            var go = Find(path);
            return go != null && go.activeInHierarchy;
        }

        public static void SetActive(string path, bool active)
        {
            var go = Find(path);
            if (go != null && go.activeSelf != active) go.SetActive(active);
        }

        public static string GetText(string path)
        {
            var go = Find(path);
            if (go == null) return null;
            var t = go.GetComponent<Text>();
            if (t != null) return t.text;
            var tmp = go.GetComponent<TMP.TMP_Text>();
            if (tmp != null) return tmp.text;
            var child = go.GetComponentInChildren<Text>();
            return child != null ? child.text : null;
        }

        public static int ParseFirstInt(string s)
        {
            if (string.IsNullOrEmpty(s)) return -1;
            int start = -1, len = 0;
            for (int i = 0; i < s.Length; i++)
            {
                if (char.IsDigit(s[i])) { if (start < 0) start = i; len++; }
                else if (start >= 0) break;
            }
            return start >= 0 && int.TryParse(s.Substring(start, len), out var v) ? v : -1;
        }

        // ---------------------------------------------------------------- 按钮
        public static bool ClickButtonIfExists(string path)
        {
            try
            {
                var go = Find(path);
                if (go == null) return false;
                var btn = go.GetComponent<Button>();
                if (btn == null || !go.activeInHierarchy || !btn.interactable) return false;
                btn.onClick.Invoke();
                return true;
            }
            catch (Exception e) { Kernel.LogWarn("[界面点击] " + path + ": " + e.Message); return false; }
        }

        public static void ClickButton(GameObject btn)
        {
            if (btn == null) return;
            var b = btn.GetComponent<Button>();
            if (b != null) { b.onClick.Invoke(); return; }
            ExecutePointerClick(btn);
        }

        // ---------------------------------------------------------------- 指针事件（托管）
        public static PointerEventData MakePointerData(GameObject target, Vector2? pos = null)
        {
            var pd = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left };
            if (target != null)
            {
                var rt = target.GetComponent<RectTransform>();
                if (rt != null) pd.position = RectTransformUtility.WorldToScreenPoint(null, rt.position);
            }
            if (pos.HasValue) pd.position = pos.Value;
            return pd;
        }

        public static void SimulatePointerClick(GameObject target)
        {
            if (target == null) return;
            try
            {
                var pd = MakePointerData(target);
                foreach (var d in target.GetComponents<IPointerDownHandler>()) d.OnPointerDown(pd);
                foreach (var u in target.GetComponents<IPointerUpHandler>()) u.OnPointerUp(pd);
            }
            catch (Exception e) { Kernel.LogWarn("[界面点击] SimulatePointerClick: " + e.Message); }
        }

        public static void ExecutePointerDown(GameObject target) => Execute<IPointerDownHandler>(target, ExecuteEvents.pointerDownHandler);
        public static void ExecutePointerUp(GameObject target) => Execute<IPointerUpHandler>(target, ExecuteEvents.pointerUpHandler);
        public static void ExecutePointerClick(GameObject target) => Execute<IPointerClickHandler>(target, ExecuteEvents.pointerClickHandler);
        public static void ExecuteHover(GameObject target, Vector2 pos)
        {
            if (target == null) return;
            var pd = new PointerEventData(EventSystem.current) { position = pos, button = PointerEventData.InputButton.Left };
            ExecuteEvents.Execute(target, pd, ExecuteEvents.pointerEnterHandler);
        }

        public static void ExecutePointerDrag(GameObject target, Vector2 from, Vector2 to)
        {
            if (target == null) return;
            var pd = new PointerEventData(EventSystem.current) { position = from, button = PointerEventData.InputButton.Left };
            ExecuteEvents.Execute(target, pd, ExecuteEvents.pointerDownHandler);
            pd.position = to;
            ExecuteEvents.Execute(target, pd, ExecuteEvents.pointerUpHandler);
        }

        private static void Execute<T>(GameObject target, ExecuteEvents.EventFunction<T> fn)
#if DUMMY
            where T : IEventSystemHandler // dummy DLL 保留了 UGUI 的泛型约束，真实互操作程序集没有
#endif
        {
            if (target == null) return;
            try { ExecuteEvents.Execute<T>(target, new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left }, fn); }
            catch (Exception e) { Kernel.LogWarn("[界面点击] " + typeof(T).Name + ": " + e.Message); }
        }

        /// <summary>对目标连续触发 pointerClickHandler n 次（批量添加用 200 次）。</summary>
        public static void ExecutePointerClickTimes(GameObject target, int times)
        {
            if (target == null || times <= 0) return;
            var pd = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left };
            for (int i = 0; i < times; i++)
            {
                try { ExecuteEvents.Execute<IPointerClickHandler>(target, pd, ExecuteEvents.pointerClickHandler); }
                catch (Exception e) { Kernel.LogWarn("[界面点击] 第 " + i + " 次点击出错: " + e.Message); break; }
            }
        }

        // ---------------------------------------------------------------- 按名字查找
        public static List<GameObject> FindByNameContains(string contains, bool activeOnly = true)
        {
            var res = new List<GameObject>();
            foreach (var go in UnityEngine.Object.FindObjectsOfType<GameObject>())
            {
                if (go == null || go.name == null) continue;
                if (activeOnly && !go.activeInHierarchy) continue;
                if (go.name.IndexOf(contains, StringComparison.OrdinalIgnoreCase) >= 0) res.Add(go);
            }
            return res;
        }

        public static List<GameObject> FindByNameStartsWith(string prefix, bool activeOnly = true)
        {
            var res = new List<GameObject>();
            foreach (var go in UnityEngine.Object.FindObjectsOfType<GameObject>())
            {
                if (go == null || go.name == null) continue;
                if (activeOnly && !go.activeInHierarchy) continue;
                if (go.name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) res.Add(go);
            }
            return res;
        }

        public static List<Image> FindImagesBySpriteName(string contains, bool activeOnly = true)
        {
            var res = new List<Image>();
            foreach (var img in UnityEngine.Object.FindObjectsOfType<Image>())
            {
                if (img == null || img.sprite == null) continue;
                if (activeOnly && !img.gameObject.activeInHierarchy) continue;
                var n = img.sprite.name;
                if (n != null && n.IndexOf(contains, StringComparison.OrdinalIgnoreCase) >= 0) res.Add(img);
            }
            return res;
        }

        public static Image FindImageBySpriteName(string contains)
        {
            var list = FindImagesBySpriteName(contains);
            return list.Count > 0 ? list[0] : null;
        }

        // ---------------------------------------------------------------- 背包滚动
        public static void ScrollBagDown(float amount = 200f)
        {
            var content = Find(UiPaths.BagContent);
            if (content == null) return;
            var lp = content.transform.localPosition;
            lp.y += amount;
            content.transform.localPosition = lp;
        }

        public static void ScrollBagTop()
        {
            var scroll = Find(UiPaths.BagScroll);
            if (scroll == null) return;
            var sr = scroll.GetComponent<ScrollRect>();
            if (sr != null) sr.verticalNormalizedPosition = 1f;
        }

        // ---------------------------------------------------------------- Win32 按键
        [DllImport("user32.dll", SetLastError = true)] private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);
        [DllImport("user32.dll", SetLastError = true)] private static extern bool PostMessageA(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);
        [DllImport("user32.dll", SetLastError = true)] private static extern bool PostMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

        private static IntPtr _gameWnd = IntPtr.Zero;
        private static float _gameWndCheckedAt;

        public static IntPtr GameWindowHandle
        {
            get
            {
                if (_gameWnd != IntPtr.Zero) return _gameWnd;
                if (Time.unscaledTime - _gameWndCheckedAt < 2f) return IntPtr.Zero;
                _gameWndCheckedAt = Time.unscaledTime;
                try { _gameWnd = System.Diagnostics.Process.GetCurrentProcess().MainWindowHandle; } catch { }
                if (_gameWnd == IntPtr.Zero) _gameWnd = FindWindow("UnityWndClass", null);
                return _gameWnd;
            }
        }

        public static void PostKey(IntPtr hwnd, int vk, bool down)
        {
            if (hwnd == IntPtr.Zero) return;
            IntPtr lp = (IntPtr)(down ? 1u : unchecked((uint)-1073741823)); // 常见 keydown/keyup lParam（Unity 只看消息本身）
            PostMessageA(hwnd, down ? 0x100u : 0x101u, (IntPtr)vk, lp);
        }

        public static void PostKeyToGame(int vk, bool down) => PostKey(GameWindowHandle, vk, down);

        public static void PostKeyToForeground(int vk, bool down) => PostKey(Win32.GetForegroundWindow(), vk, down);
    }
}
