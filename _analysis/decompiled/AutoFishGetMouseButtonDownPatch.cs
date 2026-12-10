using System;
using HarmonyLib;
using UnityEngine;

[HarmonyPatch(typeof(Input), "GetMouseButtonDown", new Type[] { typeof(int) })]
public class AutoFishGetMouseButtonDownPatch
{
	public static void Postfix(int button, ref bool __result)
	{
		if (button == 0 && AutoFishLogic.SimulateMouseButton0Down)
		{
			__result = true;
		}
	}
}
