using UnityEngine;

namespace HeartopiaToolkit.Core
{
    /// <summary>
    /// Thin wrappers around the two Unity APIs whose Il2Cpp-interop and dummy-DLL signatures differ
    /// (Physics.Raycast's `ref RaycastHit` and TextMesh properties). Features call these instead of the raw API.
    /// </summary>
    public static class Compat
    {
        public static bool Raycast(Vector3 origin, Vector3 dir, float maxDistance, out Vector3 point)
        {
            point = default;
#if DUMMY
            return false;
#else
            RaycastHit hit = default;
            if (Physics.Raycast(origin, dir, out hit, maxDistance)) { point = hit.point; return true; }
            return false;
#endif
        }

        public static bool SphereCast(Vector3 origin, float radius, Vector3 dir, float maxDistance, out Vector3 point)
        {
            point = default;
#if DUMMY
            return false;
#else
            RaycastHit hit = default;
            if (Physics.SphereCast(origin, radius, dir, out hit, maxDistance)) { point = hit.point; return true; }
            return false;
#endif
        }

        public static void SetupTextMesh(TextMesh tm, string text, Color color, TextAnchor anchor, int fontSize, float characterSize, FontStyle style = FontStyle.Bold)
        {
            if (tm == null) return;
#if !DUMMY
            tm.text = text; tm.color = color; tm.anchor = anchor; tm.fontSize = fontSize; tm.characterSize = characterSize; tm.fontStyle = style;
#endif
        }

        public static string GetTextMeshText(TextMesh tm)
        {
#if DUMMY
            return string.Empty;
#else
            return tm != null ? tm.text : string.Empty;
#endif
        }

        public static void SetTextMeshText(TextMesh tm, string text)
        {
#if !DUMMY
            if (tm != null) tm.text = text;
#endif
        }
    }
}
