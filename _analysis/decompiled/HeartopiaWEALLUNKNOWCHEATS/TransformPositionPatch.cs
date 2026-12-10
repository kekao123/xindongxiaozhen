using HarmonyLib;
using UnityEngine;

namespace HeartopiaWEALLUNKNOWCHEATS;

[HarmonyPatch(typeof(Transform), "set_position")]
public class TransformPositionPatch
{
	public static bool Prefix(Transform __instance, ref Vector3 value)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (HeartopiaComplete.OverridePlayerPosition && (((Object)__instance).name.Contains("p_player_skeleton") || ((Object)__instance).name.Contains("LocalPlayer")))
		{
			value = HeartopiaComplete.OverridePosition;
		}
		return true;
	}
}
