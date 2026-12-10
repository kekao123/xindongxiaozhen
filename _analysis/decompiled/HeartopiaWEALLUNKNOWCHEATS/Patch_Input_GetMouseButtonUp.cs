using HarmonyLib;
using UnityEngine;

namespace HeartopiaWEALLUNKNOWCHEATS;

[HarmonyPatch(typeof(Input), "GetMouseButtonUp")]
public static class Patch_Input_GetMouseButtonUp
{
	public static bool Prefix(int button, ref bool __result)
	{
		if (Patch_Input_GetMouseButton.OverrideActive && button == 0)
		{
			__result = !Patch_Input_GetMouseButton.FakeState;
			return false;
		}
		return true;
	}
}
