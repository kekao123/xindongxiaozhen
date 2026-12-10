using UnityEngine;

namespace HeartopiaToolkit.Data
{
    public struct NpcInfo
    {
        public string Name;
        public Vector3 Position;
        public NpcInfo(string n, float x, float y, float z) { Name = n; Position = new Vector3(x, y, z); }
    }

    /// <summary>Static world data copied from the reference mod (coordinates valid for the 2026-03 map layout).</summary>
    public static class GameData
    {
        public static readonly NpcInfo[] Npcs =
        {
            new NpcInfo("Bob", -7.8f, 33.9f, 25.7f),
            new NpcInfo("Dorothee", -13.2f, 33.9f, 26.1f),
            new NpcInfo("Joan", 7.8f, 33.8f, 9.2f),
            new NpcInfo("Bailey J", 11.3f, 37.1f, 6f),
            new NpcInfo("Naniwa", 49.4f, 28.7f, 11f),
            new NpcInfo("Zhen Li", 21.7f, 16.5f, -78.7f),
            new NpcInfo("Ka Ching", -63f, 27.8f, 61.7f),
            new NpcInfo("Andrew", 47.3f, 25.1f, 73.3f),
            new NpcInfo("Bill", -46.3f, 11.3f, -149.3f),
            new NpcInfo("Will", -64.8f, 16.2f, -197f),
            new NpcInfo("Varnie", -187.9f, 26.7f, -93.4f),
            new NpcInfo("Cassie", 173.7f, 28.8f, -96.9f),
            new NpcInfo("Pattie", 191.4f, 32.4f, 94.4f),
            new NpcInfo("Massimo", -12.2f, 31.6f, 43.2f),
        };

        public static readonly Vector3[] NoThrowMoveOffsets =
        {
            new Vector3(2f, 0f, 0f), new Vector3(0f, 0f, -2f), new Vector3(-2f, 0f, 0f), new Vector3(0f, 0f, 2f),
        };
    }
}
