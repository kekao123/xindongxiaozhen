using UnityEngine;

namespace HeartopiaToolkit.Core
{
    /// <summary>
    /// Teleport / position-override service. While OverrideActive, the Harmony patches pin the player transform
    /// (Transform.set_position, CharacterController.Move, XDT.Physics.XDCharacterController.Move) to OverridePosition.
    /// </summary>
    public static class Teleport
    {
        private static bool _active;
        public static bool OverrideActive => _active;
        public static Vector3 OverridePosition { get; set; }
        public static int FramesRemaining { get; private set; }

        public static bool IsHolding { get; private set; }
        private static Vector3 _holdPos;
        private static GameObject _heldRoot;
        private static Camera _heldCam;
        private static Vector3 _camOffset;
        private static Quaternion _camRot;

        /// <summary>Teleport now and pin the position for a few frames so the controller cannot snap back.</summary>
        public static void To(Vector3 target, int frames = 10)
        {
            OverridePosition = target;
            _active = true;
            FramesRemaining = frames;
            var root = Player.FindRoot();
            if (root == null) root = GameObject.Find(Player.SkeletonName);
            if (root != null)
            {
                var cc = Player.GetController(root);
                if (cc != null) ((Collider)cc).enabled = false;
                root.transform.position = target;
                Physics.SyncTransforms();
                Kernel.Log($"[传送] → ({target.x:F1}, {target.y:F1}, {target.z:F1})");
            }
            else Kernel.LogError("[传送] 未找到玩家（按名字查找与骨架名回退都失败）");
        }

        /// <summary>Continuous override (noclip). Caller updates OverridePosition every frame.</summary>
        public static void SetOverride(Vector3 pos) { OverridePosition = pos; _active = true; }

        public static void ClearOverride()
        {
            _active = false;
            FramesRemaining = 0;
            RestoreCollision();
        }

        /// <summary>Call every frame from OnUpdate: enforces the frame-limited override after Teleport.To.</summary>
        public static void Tick()
        {
            if (FramesRemaining <= 0) return;
            FramesRemaining--;
            var go = GameObject.Find(Player.SkeletonName);
            if (go != null)
            {
                go.transform.position = OverridePosition;
                Physics.SyncTransforms();
            }
            else Kernel.LogWarn("[传送] 坐标覆写期间找不到角色骨架 '" + Player.SkeletonName + "'");
            if (FramesRemaining <= 0)
            {
                _active = IsHolding; // 定位仍在进行时保持覆写
                var cc = Player.GetController(go);
                if (cc != null) { ((Collider)cc).enabled = true; Kernel.Log("[传送] CharacterController 已重新启用"); }
            }
        }

        // ---------------- position hold (used by the resource farm to stay put while pressing F) ----------------
        public static void Hold(Vector3 pos)
        {
            var root = Player.FindRoot();
            if (root == null) return;
            _heldRoot = root; _holdPos = pos; IsHolding = true;
            OverridePosition = pos; _active = true;
            var cam = Camera.main;
            if (cam != null) { _heldCam = cam; _camOffset = cam.transform.position - pos; _camRot = cam.transform.rotation; }
        }

        public static void ReleaseHold()
        {
            if (!IsHolding) return;
            // make sure the last position sticks before handing control back
            if (_heldRoot != null)
            {
                var cc = Player.GetController(_heldRoot);
                if (cc != null) { ((Collider)cc).enabled = false; cc.transform.position = _holdPos; Physics.SyncTransforms(); ((Collider)cc).enabled = true; }
                _heldRoot.transform.position = _holdPos;
                if (_heldCam != null) { _heldCam.transform.position = _holdPos + _camOffset; _heldCam.transform.rotation = _camRot; }
                Physics.SyncTransforms();
                Kernel.Log($"[定位] 已在 ({_holdPos.x:F1}, {_holdPos.y:F1}, {_holdPos.z:F1}) 释放");
            }
            IsHolding = false; _heldRoot = null; _heldCam = null;
            if (FramesRemaining <= 0) _active = false;
        }

        /// <summary>Call every frame (OnUpdate) while holding.</summary>
        public static void TickHold()
        {
            if (!IsHolding || _heldRoot == null) return;
            OverridePosition = _holdPos;
            var cc = Player.GetController(_heldRoot);
            if (cc != null && (cc.transform.position - _holdPos).magnitude > 0.5f)
            {
                ((Collider)cc).enabled = false;
                cc.transform.position = _holdPos;
                ((Collider)cc).enabled = true;
            }
            _heldRoot.transform.position = _holdPos;
            var sk = GameObject.Find(Player.SkeletonName);
            if (sk != null && sk != _heldRoot) sk.transform.position = _holdPos;
            if (_heldCam != null) { _heldCam.transform.position = _holdPos + _camOffset; _heldCam.transform.rotation = _camRot; }
        }

        public static void SyncTransforms() => Physics.SyncTransforms();

        // ---------------- collision handling (noclip) ----------------
        public static void DisableControllerCollider()
        {
            var root = Player.FindRoot();
            if (root == null) return;
            var cc = Player.GetController(root);
            if (cc != null && ((Collider)cc).enabled) ((Collider)cc).enabled = false;
            var rb = Player.GetRigidbody(root);
            if (rb != null && !rb.isKinematic) rb.isKinematic = true;
            var cap = root.GetComponent<CapsuleCollider>();
            if (cap != null && cap.enabled) cap.enabled = false;
        }

        public static void RestoreCollision()
        {
            var root = Player.FindRoot();
            if (root == null) return;
            var cc = Player.GetController(root);
            if (cc != null) ((Collider)cc).enabled = true;
            var rb = Player.GetRigidbody(root);
            if (rb != null) rb.isKinematic = false;
            var cap = root.GetComponent<CapsuleCollider>();
            if (cap != null) cap.enabled = true;
        }

        /// <summary>Find the walkable ground under/near a marker (ray, ray, sphere-cast, fallback).</summary>
        public static Vector3 FindGround(Vector3 markerPos)
        {
            Vector3 from = markerPos + new Vector3(0f, 10f, 0f);
            if (Compat.Raycast(from, Vector3.down, 20f, out var p)) return p + new Vector3(0f, 0.1f, 0f);
            if (Compat.Raycast(markerPos, Vector3.down, 10f, out p)) return p + new Vector3(0f, 0.1f, 0f);
            if (Compat.SphereCast(from, 0.5f, Vector3.down, 20f, out p)) return p + new Vector3(0f, 0.1f, 0f);
            return markerPos + new Vector3(0f, 0.1f, 0f);
        }
    }
}
