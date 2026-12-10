using System;
using HarmonyLib;
using UnityEngine;

namespace HeartopiaWEALLUNKNOWCHEATS;

[HarmonyPatch(typeof(Input), "GetKeyDown", new Type[] { typeof(KeyCode) })]
public class InputGetKeyDownPatch
{
	public static void Postfix(KeyCode key, ref bool __result)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		if ((int)key == 102 && HeartopiaComplete.SimulateFKeyDown)
		{
			__result = true;
		}
	}
}
