using System.Runtime.CompilerServices;
using UnityEngine;

public class AutoFishUI
{
	private AutoFishLogic logic;

	private AutoFishFarm farm;

	private Texture2D texDarkChild;

	private Color colorGreen = Color.green;

	private Color colorRed = Color.red;

	private Color colorYellow = Color.yellow;

	private Color colorCyan = new Color(0.4f, 0.65f, 1f, 1f);

	private Color colorText = new Color(0.85f, 0.86f, 0.94f, 1f);

	private Color colorOrange = new Color(1f, 0.6f, 0.2f, 1f);

	private GUIStyle whiteLabel;

	private GUIStyle valueLabel;

	private GUIStyle sectionLabel;

	private GUIStyle warningLabel;

	private bool stylesInit;

	public AutoFishUI(AutoFishLogic logic, Texture2D texDarkChild)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		this.logic = logic;
		this.texDarkChild = texDarkChild;
	}

	public void SetFarm(AutoFishFarm farm)
	{
		this.farm = farm;
	}

	private void InitStyles()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected O, but got Unknown
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Expected O, but got Unknown
		if (!stylesInit)
		{
			GUIStyle val = new GUIStyle(GUI.skin.label);
			val.normal.textColor = new Color(0.84f, 0.85f, 0.93f, 1f);
			val.fontSize = 12;
			val.fontStyle = (FontStyle)1;
			whiteLabel = val;
			GUIStyle val2 = new GUIStyle(GUI.skin.label);
			val2.normal.textColor = new Color(0.72f, 0.86f, 1f, 1f);
			val2.fontSize = 12;
			val2.alignment = (TextAnchor)5;
			valueLabel = val2;
			GUIStyle val3 = new GUIStyle(GUI.skin.label);
			val3.normal.textColor = new Color(0.95f, 0.93f, 1f, 1f);
			val3.fontSize = 14;
			val3.fontStyle = (FontStyle)1;
			val3.alignment = (TextAnchor)4;
			sectionLabel = val3;
			GUIStyle val4 = new GUIStyle(GUI.skin.label);
			val4.normal.textColor = new Color(0.97f, 0.7f, 0.35f, 1f);
			val4.fontSize = 11;
			val4.fontStyle = (FontStyle)1;
			val4.wordWrap = true;
			warningLabel = val4;
			stylesInit = true;
		}
	}

	public float RenderUI(float x, float y, float w)
	{
		//IL_057b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0621: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0711: Unknown result type (might be due to invalid IL or missing references)
		//IL_072a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0740: Unknown result type (might be due to invalid IL or missing references)
		//IL_075e: Unknown result type (might be due to invalid IL or missing references)
		//IL_077a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0799: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0809: Unknown result type (might be due to invalid IL or missing references)
		//IL_065c: Unknown result type (might be due to invalid IL or missing references)
		//IL_066f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0680: Unknown result type (might be due to invalid IL or missing references)
		//IL_084a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0842: Unknown result type (might be due to invalid IL or missing references)
		//IL_083a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_046f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_053b: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_055e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_089a: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0919: Unknown result type (might be due to invalid IL or missing references)
		//IL_093c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0953: Unknown result type (might be due to invalid IL or missing references)
		//IL_0997: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dfd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e88: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff1: Unknown result type (might be due to invalid IL or missing references)
		//IL_101e: Unknown result type (might be due to invalid IL or missing references)
		InitStyles();
		float num = y;
		if (farm != null)
		{
			GUI.Label(new Rect(x, y, w, 20f), "FISH FARM (Auto Teleport)", sectionLabel);
			y += 26f;
			GUI.color = (farm.farmEnabled ? colorGreen : colorRed);
			string text = (farm.farmEnabled ? ("FARM ENABLED - " + farm.GetFarmStatusString()) : "FARM DISABLED (Tap to auto-teleport & fish)");
			if (GUI.Button(new Rect(x, y, w, 30f), text))
			{
				farm.ToggleFarm();
			}
			GUI.color = Color.white;
			y += 36f;
			if (farm.farmEnabled && (Object)(object)texDarkChild != (Object)null)
			{
				GUI.color = new Color(0.05490196f, 4f / 51f, 0.1254902f, 1f);
				GUI.DrawTexture(new Rect(x, y, w, 60f), (Texture)(object)texDarkChild);
				GUI.color = Color.white;
				float num2 = x + 8f;
				float num3 = y + 6f;
				float num4 = w / 2f;
				GUI.Label(new Rect(num2, num3, 80f, 16f), "Spot", whiteLabel);
				GUI.color = colorCyan;
				Rect val = default(Rect);
				((Rect)(ref val))._002Ector(num2 + 80f, num3, num4 - 90f, 16f);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
				defaultInterpolatedStringHandler.AppendFormatted(farm.currentSpotIndex + 1);
				defaultInterpolatedStringHandler.AppendLiteral(" / ");
				defaultInterpolatedStringHandler.AppendFormatted(AutoFishFarm.fishingSpotPositions.Length);
				GUI.Label(val, defaultInterpolatedStringHandler.ToStringAndClear(), valueLabel);
				GUI.color = Color.white;
				GUI.Label(new Rect(num2 + num4, num3, 80f, 16f), "Visited", whiteLabel);
				Rect val2 = default(Rect);
				((Rect)(ref val2))._002Ector(num2 + num4 + 80f, num3, num4 - 90f, 16f);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(0, 1);
				defaultInterpolatedStringHandler2.AppendFormatted(farm.spotsVisited);
				GUI.Label(val2, defaultInterpolatedStringHandler2.ToStringAndClear(), valueLabel);
				num3 += 20f;
				GUI.Label(new Rect(num2, num3, 80f, 16f), "With Fish", whiteLabel);
				GUI.color = colorGreen;
				Rect val3 = default(Rect);
				((Rect)(ref val3))._002Ector(num2 + 80f, num3, num4 - 90f, 16f);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(0, 1);
				defaultInterpolatedStringHandler3.AppendFormatted(farm.spotsWithFish);
				GUI.Label(val3, defaultInterpolatedStringHandler3.ToStringAndClear(), valueLabel);
				GUI.color = Color.white;
				GUI.Label(new Rect(num2 + num4, num3, 80f, 16f), "Caught", whiteLabel);
				GUI.color = colorGreen;
				Rect val4 = default(Rect);
				((Rect)(ref val4))._002Ector(num2 + num4 + 80f, num3, num4 - 90f, 16f);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(0, 1);
				defaultInterpolatedStringHandler4.AppendFormatted(farm.totalFishCaught);
				GUI.Label(val4, defaultInterpolatedStringHandler4.ToStringAndClear(), valueLabel);
				GUI.color = Color.white;
				y += 68f;
			}
			GUI.Label(new Rect(x, y, 100f, 16f), "Scan Timeout", whiteLabel);
			Rect val5 = default(Rect);
			((Rect)(ref val5))._002Ector(x + 100f, y, w - 100f, 16f);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler5.AppendFormatted(farm.scanTimeout, "F0");
			defaultInterpolatedStringHandler5.AppendLiteral("s");
			GUI.Label(val5, defaultInterpolatedStringHandler5.ToStringAndClear(), valueLabel);
			y += 20f;
			farm.scanTimeout = GUI.HorizontalSlider(new Rect(x, y, w, 12f), farm.scanTimeout, 3f, 20f);
			y += 22f;
			GUI.Label(new Rect(x, y, 100f, 16f), "Teleport Delay", whiteLabel);
			Rect val6 = default(Rect);
			((Rect)(ref val6))._002Ector(x + 100f, y, w - 100f, 16f);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler6 = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler6.AppendFormatted(farm.teleportDelay, "F1");
			defaultInterpolatedStringHandler6.AppendLiteral("s");
			GUI.Label(val6, defaultInterpolatedStringHandler6.ToStringAndClear(), valueLabel);
			y += 20f;
			farm.teleportDelay = GUI.HorizontalSlider(new Rect(x, y, w, 12f), farm.teleportDelay, 1f, 5f);
			y += 28f;
			GUI.color = new Color(0.3f, 0.3f, 0.3f, 1f);
			GUI.DrawTexture(new Rect(x, y, w, 1f), (Texture)(object)Texture2D.whiteTexture);
			GUI.color = Color.white;
			y += 10f;
		}
		GUI.Label(new Rect(x, y, w, 20f), "MANUAL FISHING", sectionLabel);
		y += 22f;
		GUI.Label(new Rect(x, y, w, 36f), "Equip rod & stand near water.\nCast F -> Detect FishingPanel -> Hold reel button", warningLabel);
		y += 40f;
		GUI.color = (logic.autoFishEnabled ? colorGreen : colorRed);
		if (GUI.Button(new Rect(x, y, w, 30f), logic.autoFishEnabled ? "ENABLED - FISHING" : "DISABLED"))
		{
			logic.ToggleAutoFish();
		}
		GUI.color = Color.white;
		y += 36f;
		if ((Object)(object)texDarkChild != (Object)null)
		{
			GUI.color = new Color(0.05490196f, 4f / 51f, 0.1254902f, 1f);
			GUI.DrawTexture(new Rect(x, y, w, 100f), (Texture)(object)texDarkChild);
			GUI.color = Color.white;
		}
		float num5 = x + 8f;
		float num6 = y + 6f;
		float num7 = w / 2f;
		Color stateColor = GetStateColor();
		GUI.Label(new Rect(num5, num6, 50f, 16f), "State", whiteLabel);
		GUI.color = stateColor;
		GUI.Label(new Rect(num5 + 50f, num6, num7 - 60f, 16f), logic.currentState.ToString(), valueLabel);
		GUI.color = Color.white;
		GUI.Label(new Rect(num5 + num7, num6, 50f, 16f), "Status", whiteLabel);
		GUI.color = stateColor;
		GUI.Label(new Rect(num5 + num7 + 50f, num6, num7 - 60f, 16f), logic.GetStatusString(), valueLabel);
		GUI.color = Color.white;
		num6 += 20f;
		GUI.Label(new Rect(num5, num6, 80f, 16f), "Nearby", whiteLabel);
		Rect val7 = default(Rect);
		((Rect)(ref val7))._002Ector(num5 + 80f, num6, num7 - 90f, 16f);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler7 = new DefaultInterpolatedStringHandler(0, 1);
		defaultInterpolatedStringHandler7.AppendFormatted(logic.fishShadowCount);
		GUI.Label(val7, defaultInterpolatedStringHandler7.ToStringAndClear(), valueLabel);
		GUI.Label(new Rect(num5 + num7, num6, 70f, 16f), "Struggle", whiteLabel);
		GUI.color = (logic.strugglingVfxVisible ? colorGreen : (logic.fishingPanelVisible ? colorYellow : colorRed));
		string text2 = (logic.strugglingVfxVisible ? "BITE!" : (logic.fishingPanelVisible ? "FPanel" : "-"));
		GUI.Label(new Rect(num5 + num7 + 70f, num6, num7 - 80f, 16f), text2, valueLabel);
		GUI.color = Color.white;
		num6 += 20f;
		GUI.Label(new Rect(num5, num6, 80f, 16f), "Attempts", whiteLabel);
		Rect val8 = default(Rect);
		((Rect)(ref val8))._002Ector(num5 + 80f, num6, num7 - 90f, 16f);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler8 = new DefaultInterpolatedStringHandler(0, 1);
		defaultInterpolatedStringHandler8.AppendFormatted(logic.fishAttemptCount);
		GUI.Label(val8, defaultInterpolatedStringHandler8.ToStringAndClear(), valueLabel);
		GUI.Label(new Rect(num5 + num7, num6, 70f, 16f), "Caught", whiteLabel);
		GUI.color = colorGreen;
		Rect val9 = default(Rect);
		((Rect)(ref val9))._002Ector(num5 + num7 + 70f, num6, num7 - 80f, 16f);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler9 = new DefaultInterpolatedStringHandler(0, 1);
		defaultInterpolatedStringHandler9.AppendFormatted(logic.fishCaughtCount);
		GUI.Label(val9, defaultInterpolatedStringHandler9.ToStringAndClear(), valueLabel);
		GUI.color = Color.white;
		num6 += 20f;
		string targetInfo = logic.GetTargetInfo();
		GUI.Label(new Rect(num5, num6, 50f, 16f), "Aim", whiteLabel);
		GUI.Label(new Rect(num5 + 50f, num6, w - 66f, 16f), targetInfo, valueLabel);
		y += 108f;
		GUI.Label(new Rect(x, y, w, 16f), "SETTINGS", sectionLabel);
		y += 22f;
		float num8 = (w - 10f) / 2f;
		GUI.color = (logic.autoAimEnabled ? colorGreen : Color.gray);
		if (GUI.Button(new Rect(x, y, w, 22f), logic.autoAimEnabled ? "Auto Aim: ON (cast at nearest fish)" : "Auto Aim: OFF"))
		{
			logic.autoAimEnabled = !logic.autoAimEnabled;
		}
		GUI.color = Color.white;
		y += 28f;
		GUI.Label(new Rect(x, y, 90f, 16f), "Bite Timeout", whiteLabel);
		Rect val10 = default(Rect);
		((Rect)(ref val10))._002Ector(x + 90f, y, w - 90f, 16f);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler10 = new DefaultInterpolatedStringHandler(1, 1);
		defaultInterpolatedStringHandler10.AppendFormatted(logic.waitBiteTimeout, "F0");
		defaultInterpolatedStringHandler10.AppendLiteral("s");
		GUI.Label(val10, defaultInterpolatedStringHandler10.ToStringAndClear(), valueLabel);
		y += 20f;
		logic.waitBiteTimeout = GUI.HorizontalSlider(new Rect(x, y, w, 12f), logic.waitBiteTimeout, 5f, 60f);
		y += 22f;
		GUI.Label(new Rect(x, y, 90f, 16f), "Max Reel", whiteLabel);
		Rect val11 = default(Rect);
		((Rect)(ref val11))._002Ector(x + 90f, y, w - 90f, 16f);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler11 = new DefaultInterpolatedStringHandler(1, 1);
		defaultInterpolatedStringHandler11.AppendFormatted(logic.reelMaxDuration, "F0");
		defaultInterpolatedStringHandler11.AppendLiteral("s");
		GUI.Label(val11, defaultInterpolatedStringHandler11.ToStringAndClear(), valueLabel);
		y += 20f;
		logic.reelMaxDuration = GUI.HorizontalSlider(new Rect(x, y, w, 12f), logic.reelMaxDuration, 10f, 60f);
		y += 22f;
		GUI.Label(new Rect(x, y, 80f, 16f), "Hold Time", whiteLabel);
		Rect val12 = default(Rect);
		((Rect)(ref val12))._002Ector(x + 80f, y, num8 - 80f, 16f);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler12 = new DefaultInterpolatedStringHandler(1, 1);
		defaultInterpolatedStringHandler12.AppendFormatted(logic.reelHoldDuration, "F1");
		defaultInterpolatedStringHandler12.AppendLiteral("s");
		GUI.Label(val12, defaultInterpolatedStringHandler12.ToStringAndClear(), valueLabel);
		GUI.Label(new Rect(x + num8, y, 80f, 16f), "Pause", whiteLabel);
		Rect val13 = default(Rect);
		((Rect)(ref val13))._002Ector(x + num8 + 50f, y, num8 - 50f, 16f);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler13 = new DefaultInterpolatedStringHandler(1, 1);
		defaultInterpolatedStringHandler13.AppendFormatted(logic.reelPauseDuration, "F1");
		defaultInterpolatedStringHandler13.AppendLiteral("s");
		GUI.Label(val13, defaultInterpolatedStringHandler13.ToStringAndClear(), valueLabel);
		y += 20f;
		logic.reelHoldDuration = GUI.HorizontalSlider(new Rect(x, y, num8 - 5f, 12f), logic.reelHoldDuration, 1f, 8f);
		logic.reelPauseDuration = GUI.HorizontalSlider(new Rect(x + num8 + 5f, y, num8 - 5f, 12f), logic.reelPauseDuration, 0.2f, 2f);
		y += 22f;
		GUI.Label(new Rect(x, y, 80f, 16f), "Cooldown", whiteLabel);
		Rect val14 = default(Rect);
		((Rect)(ref val14))._002Ector(x + 80f, y, w - 80f, 16f);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler14 = new DefaultInterpolatedStringHandler(1, 1);
		defaultInterpolatedStringHandler14.AppendFormatted(logic.cooldownDuration, "F1");
		defaultInterpolatedStringHandler14.AppendLiteral("s");
		GUI.Label(val14, defaultInterpolatedStringHandler14.ToStringAndClear(), valueLabel);
		y += 20f;
		logic.cooldownDuration = GUI.HorizontalSlider(new Rect(x, y, w, 12f), logic.cooldownDuration, 0.5f, 10f);
		y += 22f;
		GUI.Label(new Rect(x, y, 100f, 16f), "Detect Range", whiteLabel);
		Rect val15 = default(Rect);
		((Rect)(ref val15))._002Ector(x + 100f, y, w - 100f, 16f);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler15 = new DefaultInterpolatedStringHandler(1, 1);
		defaultInterpolatedStringHandler15.AppendFormatted(logic.fishShadowDetectRange, "F0");
		defaultInterpolatedStringHandler15.AppendLiteral("m");
		GUI.Label(val15, defaultInterpolatedStringHandler15.ToStringAndClear(), valueLabel);
		y += 20f;
		logic.fishShadowDetectRange = GUI.HorizontalSlider(new Rect(x, y, w, 12f), logic.fishShadowDetectRange, 2f, 30f);
		y += 22f;
		GUI.Label(new Rect(x, y, 80f, 22f), "Hotkey:", whiteLabel);
		string text3 = (logic.isListeningForFishHotkey ? "Press key..." : logic.autoFishHotkeyDisplayName);
		GUI.color = (logic.isListeningForFishHotkey ? colorYellow : colorText);
		if (GUI.Button(new Rect(x + 80f, y, w - 80f, 22f), text3))
		{
			logic.isListeningForFishHotkey = !logic.isListeningForFishHotkey;
		}
		GUI.color = Color.white;
		y += 28f;
		return y - num;
	}

	private Color GetStateColor()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		return (Color)(logic.currentState switch
		{
			AutoFishLogic.FishingState.Idle => Color.gray, 
			AutoFishLogic.FishingState.Scanning => colorCyan, 
			AutoFishLogic.FishingState.Casting => colorYellow, 
			AutoFishLogic.FishingState.WaitingBite => new Color(0.5f, 0.8f, 1f), 
			AutoFishLogic.FishingState.Reeling => colorGreen, 
			AutoFishLogic.FishingState.Cooldown => Color.gray, 
			_ => Color.white, 
		});
	}
}
