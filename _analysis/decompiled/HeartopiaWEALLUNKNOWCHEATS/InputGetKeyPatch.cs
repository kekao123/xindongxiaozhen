using System;
using HarmonyLib;
using UnityEngine;

namespace HeartopiaWEALLUNKNOWCHEATS;

[HarmonyPatch(typeof(Input), "GetKey", new Type[] { typeof(KeyCode) })]
public class InputGetKeyPatch
{
	public static void Postfix(KeyCode key, ref bool __result)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		if ((int)key == 102 && HeartopiaComplete.SimulateFKeyHeld)
		{
			__result = true;
		}
	}
}
