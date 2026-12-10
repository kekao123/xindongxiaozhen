using UnityEngine;

namespace HeartopiaToolkit.Core
{
    /// <summary>
    /// Simulated input flags. The Harmony postfixes on UnityEngine.Input read these, so the game sees the key/mouse
    /// state we want. Set a flag, let the feature run its frames, then clear it. Never leave stale flags set.
    /// </summary>
    public static class InputSim
    {
        // interaction key "F" (resource farm)
        public static bool FHold, FDown, FUp;
        // fishing: cast key F + WASD joystick
        public static bool FishFDown;
        public static bool WHold, AHold, SHold, DHold;
        public static bool WDown, ADown, SDown, DDown;
        // mouse
        public static bool Mouse0, Mouse0Down, Mouse0Up;
        public static bool OverrideMouse;
        public static Vector3 MousePos = Vector3.zero;

        public static void ClearAll()
        {
            FHold = FDown = FUp = false;
            FishFDown = false;
            WHold = AHold = SHold = DHold = false;
            WDown = ADown = SDown = DDown = false;
            Mouse0 = Mouse0Down = Mouse0Up = false;
            OverrideMouse = false;
        }

        public static void ClearFishing()
        {
            FishFDown = false;
            WHold = AHold = SHold = DHold = false;
            WDown = ADown = SDown = DDown = false;
            Mouse0 = Mouse0Down = Mouse0Up = false;
            OverrideMouse = false;
        }

        public static void ClearFarm() { FHold = FDown = FUp = false; }
    }
}
