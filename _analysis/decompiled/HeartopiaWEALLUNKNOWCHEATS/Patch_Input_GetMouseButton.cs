using HarmonyLib;
using UnityEngine;

namespace HeartopiaWEALLUNKNOWCHEATS;

[HarmonyPatch(typeof(Input), "GetMouseButton")]
public static class Patch_Input_GetMouseButton
{
	public static bool OverrideActive;

	public static bool FakeState;

	public static bool Prefix(int button, ref bool __result)
	{
		if (OverrideActive && button == 0)
		{
			__result = FakeState;
			return false;
		}
		return true;
	}
}
