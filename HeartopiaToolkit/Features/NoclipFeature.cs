using System;
using UnityEngine;
using HeartopiaToolkit.Core;
using HeartopiaToolkit.UI;

namespace HeartopiaToolkit.Features
{
    /// <summary>穿墙飞行：关闭玩家碰撞体，用 WASD / 空格 / Ctrl 直接移动坐标覆写位置。</summary>
    public class NoclipFeature : Feature
    {
        public override void OnEnable()
        {
            var root = Player.FindRoot();
            if (root == null) Kernel.LogWarn("[穿墙] 还没找到玩家，进入场景后会自动生效");
            Kernel.Log("[穿墙] 已开启（WASD 移动，空格上升，Ctrl 下降，Shift 加速）");
        }

        public override void OnDisable()
        {
            Teleport.ClearOverride();
            Kernel.Log("[穿墙] 已关闭");
        }

        public override void OnUpdate()
        {
            if (!Hotkeys.IsListening && !Kernel.IsMenuOpen && Input.GetKeyDown(Kernel.Settings.Keybinds.NoclipToggle))
                Enabled = !Enabled;
        }

        public override void OnLateUpdate()
        {
            if (!Enabled || Teleport.IsHolding) return;
            var root = Player.FindRoot();
            if (root == null) return;

            Teleport.DisableControllerCollider();

            if (Teleport.OverridePosition == Vector3.zero) Teleport.OverridePosition = root.transform.position;

            float speed = Kernel.Settings.Speed.NoClip * Time.unscaledDeltaTime;
            if (Input.GetKey(KeyCode.LeftShift)) speed *= Kernel.Settings.Speed.NoClipBoost;

            Vector3 dir = Vector3.zero;
            var cam = Camera.main;
            Transform camT = cam != null ? cam.transform : null;
            if (camT != null)
            {
                if (Input.GetKey(KeyCode.W)) dir += camT.forward;
                if (Input.GetKey(KeyCode.S)) dir -= camT.forward;
                if (Input.GetKey(KeyCode.A)) dir -= camT.right;
                if (Input.GetKey(KeyCode.D)) dir += camT.right;
            }
            else
            {
                if (Input.GetKey(KeyCode.W)) dir += Vector3.forward;
                if (Input.GetKey(KeyCode.S)) dir -= Vector3.forward;
                if (Input.GetKey(KeyCode.A)) dir -= Vector3.right;
                if (Input.GetKey(KeyCode.D)) dir += Vector3.right;
            }
            if (Input.GetKey(KeyCode.Space)) dir += Vector3.up;
            if (Input.GetKey(KeyCode.LeftControl)) dir -= Vector3.up;

            if (dir != Vector3.zero) Teleport.OverridePosition += dir.normalized * speed;
            Teleport.SetOverride(Teleport.OverridePosition);
            root.transform.position = Teleport.OverridePosition;
        }

        public override void DrawColumn(float x, float w, ref float y)
        {
            Enabled = Widgets.Toggle(new Rect(x, y, w, 30f), Enabled, "穿墙飞行（WASD 移动）"); y += 35f;
            if (Enabled)
            {
                Widgets.Label(new Rect(x, y, w, 20f), $"飞行速度: {Kernel.Settings.Speed.NoClip:F0}");
                y += 20f;
                var s = Widgets.Slider(new Rect(x, y, w, 20f), Kernel.Settings.Speed.NoClip, 5f, 50f);
                if (Math.Abs(s - Kernel.Settings.Speed.NoClip) > 0.01f) { Kernel.Settings.Speed.NoClip = s; Kernel.SaveSettings(); }
                y += 28f;
            }
            if (Widgets.KeybindRow(new Rect(x, y, w, 30f), "穿墙开关", Kernel.Settings.Keybinds.NoclipToggle, Hotkeys.PendingAction == "NoclipToggle"))
            {
                if (Hotkeys.PendingAction == "NoclipToggle") Hotkeys.Cancel(); else Hotkeys.Begin("NoclipToggle");
            }
            y += 36f;
        }
    }
}
