using HarmonyLib;
using UnityEngine;

namespace HeartopiaWEALLUNKNOWCHEATS;

[HarmonyPatch(typeof(CharacterController), "Move")]
public class CharacterControllerPatch
{
	public static bool Prefix(ref Vector3 motion)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (HeartopiaComplete.OverridePlayerPosition)
		{
			motion = Vector3.zero;
			return false;
		}
		return true;
	}
}
