using System;
using UnityEngine;

namespace HeartopiaToolkit.Core
{
    /// <summary>Global "press any key" rebinding helper. Begin(action) → Poll() each frame until a key (or ESC) arrives.</summary>
    public static class Hotkeys
    {
        private static string _pending;
        private static string _resultAction;
        private static KeyCode? _resultKey;

        public static bool IsListening => _pending != null;
        public static string PendingAction => _pending;

        public static void Begin(string actionId) { _pending = actionId; _resultAction = null; _resultKey = null; }
        public static void Cancel() { _pending = null; }

        /// <summary>First key pressed this frame (excluding mouse buttons 0-2), or null.</summary>
        public static KeyCode? DetectNewPress()
        {
            foreach (KeyCode k in Enum.GetValues(typeof(KeyCode)))
            {
                int i = (int)k;
                if (i == 323 || i == 324 || i == 325) continue;
                try { if (Input.GetKeyDown(k)) return k; } catch { }
            }
            return null;
        }

        /// <summary>Call once per frame (before features).</summary>
        public static void Tick()
        {
            if (_pending == null) return;
            var k = DetectNewPress();
            if (k == KeyCode.Escape) { _resultAction = _pending; _resultKey = KeyCode.None; _pending = null; Kernel.Log("[按键设置] 已取消改绑"); }
            else if (k.HasValue) { _resultAction = _pending; _resultKey = k; _pending = null; }
        }

        /// <summary>Returns true once when a binding finished (key == None means cancelled). Consumes the pending result.</summary>
        public static bool Poll(out string actionId, out KeyCode key)
        {
            if (_resultAction != null)
            {
                actionId = _resultAction; key = _resultKey ?? KeyCode.None;
                _resultAction = null; _resultKey = null;
                return true;
            }
            actionId = null; key = KeyCode.None;
            return false;
        }

        /// <summary>Raised by Toolkit for every finished binding (after the result was consumed centrally).</summary>
        public static event Action<string, KeyCode> Bound;

        internal static void RaiseBound(string actionId, KeyCode key)
        {
            try { Bound?.Invoke(actionId, key); } catch (Exception e) { UnityEngine.Debug.LogWarning("[Hotkeys] handler: " + e.Message); }
        }

        /// <summary>按键名的中文显示：功能键/字母保持原样，小键盘与修饰键翻译。</summary>
        public static string KeyName(KeyCode k)
        {
            if (k == KeyCode.None) return "(无)";
            string s = k.ToString();
            if (s.StartsWith("Keypad")) return "小键盘" + s.Substring(6);
            switch (k)
            {
                case KeyCode.Equals: return "=";
                case KeyCode.Minus: return "-";
                case KeyCode.Return: return "回车";
                case KeyCode.Space: return "空格";
                case KeyCode.Escape: return "Esc";
                case KeyCode.LeftShift: return "左Shift";
                case KeyCode.RightShift: return "右Shift";
                case KeyCode.LeftControl: return "左Ctrl";
                case KeyCode.RightControl: return "右Ctrl";
                case KeyCode.LeftAlt: return "左Alt";
                case KeyCode.RightAlt: return "右Alt";
                case KeyCode.Backspace: return "退格";
                case KeyCode.Tab: return "Tab";
                case KeyCode.UpArrow: return "↑";
                case KeyCode.DownArrow: return "↓";
                case KeyCode.LeftArrow: return "←";
                case KeyCode.RightArrow: return "→";
                default: return s;
            }
        }
    }
}
