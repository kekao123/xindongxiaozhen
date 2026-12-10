using System;
using HarmonyLib;
using UnityEngine;

[HarmonyPatch(typeof(Input), "GetKeyDown", new Type[] { typeof(KeyCode) })]
public class AutoFishGetKeyDownPatch
{
	public static void Postfix(KeyCode key, ref bool __result)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Invalid comparison between Unknown and I4
		if ((int)key == 102 && AutoFishLogic.SimulateFishFKeyDown)
		{
			__result = true;
		}
		else if ((int)key == 119 && AutoFishLogic.SimulateWKeyDown)
		{
			__result = true;
		}
		else if ((int)key == 97 && AutoFishLogic.SimulateAKeyDown)
		{
			__result = true;
		}
		else if ((int)key == 115 && AutoFishLogic.SimulateSKeyDown)
		{
			__result = true;
		}
		else if ((int)key == 100 && AutoFishLogic.SimulateDKeyDown)
		{
			__result = true;
		}
	}
}
