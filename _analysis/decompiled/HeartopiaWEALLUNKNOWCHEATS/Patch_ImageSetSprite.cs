using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace HeartopiaWEALLUNKNOWCHEATS;

[HarmonyPatch(typeof(Image), "set_sprite")]
public static class Patch_ImageSetSprite
{
	public static void Postfix(Image __instance, Sprite value)
	{
		if ((Object)(object)value == (Object)null)
		{
			return;
		}
		string name = ((Object)value).name;
		if (!name.Contains("ui_item_normal"))
		{
			return;
		}
		if (!HeartopiaComplete.bulkDiscoveredItems.Contains(name))
		{
			HeartopiaComplete.bulkDiscoveredItems.Add(name);
		}
		if (!HeartopiaComplete.discoveredItems.Contains(name))
		{
			HeartopiaComplete.discoveredItems.Add(name);
		}
		Transform parent = ((Component)__instance).transform.parent;
		Transform val = (((Object)(object)parent != (Object)null) ? parent.parent : null);
		if ((Object)(object)val != (Object)null)
		{
			if (!HeartopiaComplete.bulkSlotCache.ContainsKey(name))
			{
				HeartopiaComplete.bulkSlotCache[name] = new List<Transform>();
			}
			if (!HeartopiaComplete.bulkSlotCache[name].Contains(val))
			{
				HeartopiaComplete.bulkSlotCache[name].Add(val);
			}
			if (!HeartopiaComplete.slotCache.ContainsKey(name))
			{
				HeartopiaComplete.slotCache[name] = new List<Transform>();
			}
			if (!HeartopiaComplete.slotCache[name].Contains(val))
			{
				HeartopiaComplete.slotCache[name].Add(val);
			}
		}
	}
}
