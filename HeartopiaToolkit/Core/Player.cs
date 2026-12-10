using UnityEngine;

namespace HeartopiaToolkit.Core
{
    /// <summary>Locates the local player root and its movement components (same lookup order as the reference mod).</summary>
    public static class Player
    {
        public static readonly string[] RootNames =
        {
            "LocalPlayer", "Player(Clone)", "p_player(Clone)", "PlayerController(Clone)", "Character(Clone)", "p_player_skeleton(Clone)"
        };

        /// <summary>Fallback name used by the reference mod for the rig that actually carries the transform.</summary>
        public const string SkeletonName = "p_player_skeleton(Clone)";

        public static GameObject FindRoot()
        {
            for (int i = 0; i < RootNames.Length; i++)
            {
                var go = GameObject.Find(RootNames[i]);
                if (go != null) { Kernel.PlayerFound = true; return go; }
            }
            return null;
        }

        public static bool TryGet(out GameObject root)
        {
            root = FindRoot();
            return root != null;
        }

        public static Vector3? Position
        {
            get { var r = FindRoot(); return r != null ? r.transform.position : (Vector3?)null; }
        }

        public static CharacterController GetController(GameObject root = null)
        {
            if (root == null) root = FindRoot();
            if (root == null) return null;
            var cc = root.GetComponent<CharacterController>();
            if (cc == null) cc = root.GetComponentInParent<CharacterController>();
            if (cc == null) cc = root.GetComponentInChildren<CharacterController>();
            return cc;
        }

        public static Rigidbody GetRigidbody(GameObject root = null)
        {
            if (root == null) root = FindRoot();
            if (root == null) return null;
            var rb = root.GetComponent<Rigidbody>();
            if (rb == null) rb = root.GetComponentInParent<Rigidbody>();
            return rb;
        }
    }
}
