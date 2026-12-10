using System;
using HarmonyLib;
using UnityEngine;

[HarmonyPatch(typeof(Input), "GetMouseButton", new Type[] { typeof(int) })]
public class AutoFishGetMouseButtonPatch
{
	public static void Postfix(int button, ref bool __result)
	{
		if (button == 0 && AutoFishLogic.SimulateMouseButton0)
		{
			__result = true;
		}
	}
}
