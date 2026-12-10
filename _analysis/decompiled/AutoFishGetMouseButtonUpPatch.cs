using System;
using HarmonyLib;
using UnityEngine;

[HarmonyPatch(typeof(Input), "GetMouseButtonUp", new Type[] { typeof(int) })]
public class AutoFishGetMouseButtonUpPatch
{
	public static void Postfix(int button, ref bool __result)
	{
		if (button == 0 && AutoFishLogic.SimulateMouseButton0Up)
		{
			__result = true;
		}
	}
}
