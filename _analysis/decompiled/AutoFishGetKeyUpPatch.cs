using System;
using HarmonyLib;
using UnityEngine;

[HarmonyPatch(typeof(Input), "GetKeyUp", new Type[] { typeof(KeyCode) })]
public class AutoFishGetKeyUpPatch
{
	public static void Postfix(KeyCode key, ref bool __result)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		if ((int)key == 102 && AutoFishLogic.SimulateFishFKeyUp)
		{
			__result = true;
		}
	}
}
