using System;
using HarmonyLib;
using UnityEngine;

[HarmonyPatch(typeof(Input), "GetKeyUp", new Type[] { typeof(string) })]
public class AutoFishGetKeyUpStringPatch
{
	public static void Postfix(string name, ref bool __result)
	{
		if (name != null && name.ToLower() == "f" && AutoFishLogic.SimulateFishFKeyUp)
		{
			__result = true;
		}
	}
}
