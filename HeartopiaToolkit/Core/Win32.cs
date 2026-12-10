using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace HeartopiaToolkit.Core
{
    /// <summary>user32 imports used by AutoDraw (hardware mouse) and the ESC/F key posts.</summary>
    public static class Win32
    {
        public const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
        public const uint MOUSEEVENTF_LEFTUP = 0x0004;
        public const uint MOUSEEVENTF_MOVE = 0x0001;

        [StructLayout(LayoutKind.Sequential)] public struct RECT { public int Left, Top, Right, Bottom; }
        [StructLayout(LayoutKind.Sequential)] public struct POINT { public int X, Y; }

        [DllImport("user32.dll")] public static extern bool SetCursorPos(int X, int Y);
        [DllImport("user32.dll")] public static extern void mouse_event(uint dwFlags, int dx, int dy, uint dwData, UIntPtr dwExtraInfo);
        [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);
        [DllImport("user32.dll")] public static extern bool GetClientRect(IntPtr hWnd, out RECT lpRect);
        [DllImport("user32.dll")] public static extern bool ClientToScreen(IntPtr hWnd, ref POINT lpPoint);

        /// <summary>Unity screen position (origin bottom-left) → desktop pixel (origin top-left of the game client area).</summary>
        public static (int x, int y) UnityToDesktop(Vector2 unityScreenPos)
        {
            IntPtr hwnd = GetForegroundWindow();
            POINT origin = new POINT();
            ClientToScreen(hwnd, ref origin);
            int x = origin.X + (int)unityScreenPos.x;
            int y = origin.Y + (Screen.height - (int)unityScreenPos.y);
            return (x, y);
        }

        /// <summary>Real mouse click at a Unity screen position. Blocks the calling thread briefly (30/20/60 ms).</summary>
        public static void HardwareClick(Vector2 unityScreenPos)
        {
            var (x, y) = UnityToDesktop(unityScreenPos);
            SetCursorPos(x, y);
            System.Threading.Thread.Sleep(30);
            mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, UIntPtr.Zero);
            System.Threading.Thread.Sleep(20);
            mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, UIntPtr.Zero);
            System.Threading.Thread.Sleep(60);
        }

        public static void SetCursor(Vector2 unityScreenPos)
        {
            var (x, y) = UnityToDesktop(unityScreenPos);
            SetCursorPos(x, y);
        }
    }
}
