using HarmonyLib;
using UnityEngine;

namespace HeartopiaWEALLUNKNOWCHEATS;

[HarmonyPatch(typeof(Input), "get_mousePosition")]
public static class Patch_Input_mousePosition
{
	public static bool OverrideActive = false;

	public static Vector3 OverridePosition = Vector3.zero;

	public static bool Prefix(ref Vector3 __result)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (OverrideActive)
		{
			__result = OverridePosition;
			return false;
		}
		return true;
	}
}
