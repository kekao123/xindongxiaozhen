using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using MelonLoader;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.Experimental.Rendering;
using UnityEngine.UI;

namespace HeartopiaWEALLUNKNOWCHEATS;

public class AutoDrawLogic
{
	private struct RECT
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;
	}

	private struct POINT
	{
		public int X;

		public int Y;
	}

	private class PaletteColor
	{
		public Color Color;

		public GameObject BaseBtn;

		public int ShadeIndex;

		public Vector3 Oklab;
	}

	private class UiColorEntry
	{
		public GameObject Button;

		public Color Color;

		public Vector3 Oklab;
	}

	[CompilerGenerated]
	private sealed class _003CSimulateClicksCoroutine_003Ed__35 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameObject touchObj;

		public AutoDrawLogic _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _003CSimulateClicksCoroutine_003Ed__35(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			if (_003C_003E1__state != 0)
			{
				return false;
			}
			_003C_003E1__state = -1;
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	public bool isDrawing;

	public string statusMessage = "Idle";

	public float defaultClickDelay = 0.05f;

	private Texture2D _loadedImage;

	private Coroutine _drawCoroutine;

	private bool _ignoreAlphaWhenDrawing;

	private const uint MOUSEEVENTF_LEFTDOWN = 2u;

	private const uint MOUSEEVENTF_LEFTUP = 4u;

	private const string PAPER_PATH = "GameApp/startup_root(Clone)/XDUIRoot/Popup/DrawingPanel(Clone)/AniRoot@queuegroup@queueanimation/top/bg@img/paper";

	private const string DRAWING_CANVAS_PATH = "GameApp/startup_root(Clone)/XDUIRoot/Popup/DrawingPanel(Clone)/AniRoot@queuegroup@queueanimation/top/canvasPanel/drawing_back_bg/drawing_canvas/drawing_bg@img/drawing_view@rimg";

	private const string TOUCH_CANVAS_PATH = "GameApp/startup_root(Clone)/XDUIRoot/Popup/DrawingPanel(Clone)/AniRoot@queuegroup@queueanimation/top/canvasPanel/drawing_back_bg/drawing_canvas/touch@w";

	private const string DRAWING_BG_PATH = "GameApp/startup_root(Clone)/XDUIRoot/Popup/DrawingPanel(Clone)/AniRoot@queuegroup@queueanimation/top/canvasPanel/drawing_back_bg/drawing_canvas/drawing_bg@img";

	private const string DRAWING_CANVAS_ROOT_PATH = "GameApp/startup_root(Clone)/XDUIRoot/Popup/DrawingPanel(Clone)/AniRoot@queuegroup@queueanimation/top/canvasPanel/drawing_back_bg/drawing_canvas";

	private const string BASE_COLOR_CONTENT_PATH = "GameApp/startup_root(Clone)/XDUIRoot/Popup/DrawingPanel(Clone)/AniRoot@queuegroup@queueanimation/Color/selectColor@scroll@go/Content";

	private const string SHADE_SCROLL_PATH = "GameApp/startup_root(Clone)/XDUIRoot/Popup/DrawingPanel(Clone)/AniRoot@queuegroup@queueanimation/Color/selectColorHueColor@scroll@go";

	private const string SHADE_COLOR_CONTENT_PATH = "GameApp/startup_root(Clone)/XDUIRoot/Popup/DrawingPanel(Clone)/AniRoot@queuegroup@queueanimation/Color/selectColorHueColor@scroll@go/Content";

	private const string SHADE_BACK_BUTTON_PATH = "GameApp/startup_root(Clone)/XDUIRoot/Popup/DrawingPanel(Clone)/AniRoot@queuegroup@queueanimation/Color/back@btn";

	private const float NEAR_BLACK_THRESHOLD = 0.06f;

	private const float SOURCE_BLACK_ALLOW_RATIO = 0.08f;

	private static readonly bool AUTO_DRAW_LOG_ENABLED;

	[DllImport("user32.dll")]
	private static extern bool SetCursorPos(int X, int Y);

	[DllImport("user32.dll")]
	private static extern void mouse_event(uint dwFlags, int dx, int dy, uint dwData, int dwExtraInfo);

	[DllImport("user32.dll")]
	private static extern IntPtr GetForegroundWindow();

	[DllImport("user32.dll")]
	private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

	[DllImport("user32.dll")]
	private static extern bool GetClientRect(IntPtr hWnd, out RECT lpRect);

	[DllImport("user32.dll")]
	private static extern bool ClientToScreen(IntPtr hWnd, ref POINT lpPoint);

	private (int, int) UnityToDesktop(Vector2 unityScreenPos)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		IntPtr foregroundWindow = GetForegroundWindow();
		POINT pOINT = default(POINT);
		pOINT.X = 0;
		pOINT.Y = 0;
		POINT lpPoint = pOINT;
		ClientToScreen(foregroundWindow, ref lpPoint);
		int item = lpPoint.X + (int)unityScreenPos.x;
		int item2 = lpPoint.Y + (Screen.height - (int)unityScreenPos.y);
		return (item, item2);
	}

	private void HardwareClick(Vector2 unityScreenPos)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		var (x, y) = UnityToDesktop(unityScreenPos);
		SetCursorPos(x, y);
		Thread.Sleep(30);
		mouse_event(2u, 0, 0, 0u, 0);
		Thread.Sleep(20);
		mouse_event(4u, 0, 0, 0u, 0);
		Thread.Sleep(60);
	}

	private static void AutoDrawLog(string message)
	{
		if (AUTO_DRAW_LOG_ENABLED)
		{
			MelonLogger.Msg(message);
		}
	}

	private static void AutoDrawWarn(string message)
	{
		if (AUTO_DRAW_LOG_ENABLED)
		{
			MelonLogger.Warning(message);
		}
	}

	private static void AutoDrawError(string message)
	{
		if (AUTO_DRAW_LOG_ENABLED)
		{
			MelonLogger.Error(message);
		}
	}

	private bool ResolveDrawingScreenRect(GameObject touchObj, float targetAspect, out Vector2 screenBL, out Vector2 screenTR, out string sourceName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		screenBL = Vector2.zero;
		screenTR = Vector2.zero;
		sourceName = "(none)";
		if (targetAspect <= 0f)
		{
			targetAspect = 1f;
		}
		List<(string, RectTransform)> list = new List<(string, RectTransform)>();
		list.Add(("touch@w", ((Object)(object)touchObj != (Object)null) ? touchObj.GetComponent<RectTransform>() : null));
		string item = "drawing_view@rimg";
		GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Popup/DrawingPanel(Clone)/AniRoot@queuegroup@queueanimation/top/canvasPanel/drawing_back_bg/drawing_canvas/drawing_bg@img/drawing_view@rimg");
		list.Add((item, ((Object)(object)val != (Object)null) ? val.GetComponent<RectTransform>() : null));
		string item2 = "drawing_bg@img";
		GameObject val2 = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Popup/DrawingPanel(Clone)/AniRoot@queuegroup@queueanimation/top/canvasPanel/drawing_back_bg/drawing_canvas/drawing_bg@img");
		list.Add((item2, ((Object)(object)val2 != (Object)null) ? val2.GetComponent<RectTransform>() : null));
		string item3 = "drawing_canvas";
		GameObject val3 = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Popup/DrawingPanel(Clone)/AniRoot@queuegroup@queueanimation/top/canvasPanel/drawing_back_bg/drawing_canvas");
		list.Add((item3, ((Object)(object)val3 != (Object)null) ? val3.GetComponent<RectTransform>() : null));
		string item4 = "paper";
		GameObject val4 = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Popup/DrawingPanel(Clone)/AniRoot@queuegroup@queueanimation/top/bg@img/paper");
		list.Add((item4, ((Object)(object)val4 != (Object)null) ? val4.GetComponent<RectTransform>() : null));
		bool flag = false;
		bool flag2 = false;
		float num = float.MaxValue;
		float num2 = -1f;
		string value = "(none)";
		Vector2 val5 = Vector2.zero;
		Vector2 val6 = Vector2.zero;
		float value2 = 0f;
		foreach (var item5 in list)
		{
			if ((Object)(object)item5.Item2 == (Object)null)
			{
				continue;
			}
			if (TryGetScreenRect(item5.Item2, out var screenBL2, out var screenTR2, out var reason))
			{
				float num3 = Mathf.Abs(screenTR2.x - screenBL2.x);
				float num4 = Mathf.Abs(screenTR2.y - screenBL2.y);
				float num5 = num3 * num4;
				float num6 = ((num4 > 0.0001f) ? (num3 / num4) : 0f);
				float num7 = Mathf.Abs(num6 - targetAspect);
				bool flag3 = num7 <= 0.2f;
				AutoDrawLog($"[AutoDraw] ScreenRect candidate '{item5.Item1}' accepted: BL={screenBL2}, TR={screenTR2}, size={num3:F1}x{num4:F1}, aspect={num6:F3}, err={num7:F3}");
				if (!flag)
				{
					flag = true;
					flag2 = flag3;
					num = num7;
					num2 = num5;
					value = item5.Item1;
					val5 = screenBL2;
					val6 = screenTR2;
					value2 = num6;
					continue;
				}
				bool flag4 = false;
				if (flag3 && !flag2)
				{
					flag4 = true;
				}
				else if (flag3 == flag2)
				{
					if (num7 < num - 0.0001f)
					{
						flag4 = true;
					}
					else if (Mathf.Abs(num7 - num) <= 0.0001f && num5 > num2)
					{
						flag4 = true;
					}
				}
				if (flag4)
				{
					flag2 = flag3;
					num = num7;
					num2 = num5;
					value = item5.Item1;
					val5 = screenBL2;
					val6 = screenTR2;
					value2 = num6;
				}
			}
			else
			{
				AutoDrawWarn("[AutoDraw] ScreenRect candidate '" + item5.Item1 + "' rejected: " + reason);
			}
		}
		if (!flag)
		{
			return false;
		}
		screenBL = val5;
		screenTR = val6;
		sourceName = $"{value} (aspect={value2:F3}, target={targetAspect:F3}, err={num:F3})";
		return true;
	}

	private bool TryGetScreenRect(RectTransform rt, out Vector2 screenBL, out Vector2 screenTR, out string reason)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Invalid comparison between Unknown and I4
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04db: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		screenBL = Vector2.zero;
		screenTR = Vector2.zero;
		reason = "unknown";
		if ((Object)(object)rt == (Object)null)
		{
			reason = "RectTransform is null";
			return false;
		}
		Canvas componentInParent = ((Component)rt).GetComponentInParent<Canvas>();
		bool flag = (Object)(object)componentInParent == (Object)null || (int)componentInParent.renderMode == 0;
		Camera val = (flag ? null : (((Object)(object)componentInParent.worldCamera != (Object)null) ? componentInParent.worldCamera : Camera.main));
		Rect rect = rt.rect;
		Vector3[] array = (Vector3[])(object)new Vector3[4];
		rt.GetWorldCorners(Il2CppStructArray<Vector3>.op_Implicit(array));
		Vector3 val2;
		Vector3 val3;
		string value;
		if (IsFinite(array[0]) && IsFinite(array[2]) && Vector3.Distance(array[0], array[2]) > 0.001f)
		{
			val2 = array[0];
			val3 = array[2];
			value = "GetWorldCorners";
		}
		else
		{
			val2 = ((Transform)rt).TransformPoint(new Vector3(((Rect)(ref rect)).xMin, ((Rect)(ref rect)).yMin, 0f));
			val3 = ((Transform)rt).TransformPoint(new Vector3(((Rect)(ref rect)).xMax, ((Rect)(ref rect)).yMax, 0f));
			value = "TransformPoint(localRect)";
		}
		if (!IsFinite(val2) || !IsFinite(val3))
		{
			reason = $"Invalid world points via {value}: BL={val2}, TR={val3}";
			return false;
		}
		Vector2 val4 = default(Vector2);
		Vector2 val5 = default(Vector2);
		if (flag || (Object)(object)val == (Object)null)
		{
			((Vector2)(ref val4))._002Ector((float)(int)val2.x, (float)(int)val2.y);
			((Vector2)(ref val5))._002Ector((float)(int)val3.x, (float)(int)val3.y);
		}
		else
		{
			val4 = RectTransformUtility.WorldToScreenPoint(val, val2);
			val5 = RectTransformUtility.WorldToScreenPoint(val, val3);
		}
		if (!IsFinite(val4) || !IsFinite(val5))
		{
			reason = $"Invalid screen points p0={val4}, p2={val5}, isOverlay={flag}, cam={(((Object)(object)val != (Object)null) ? ((Object)val).name : "null")}";
			return false;
		}
		float num = Mathf.Min(val4.x, val5.x);
		float num2 = Mathf.Min(val4.y, val5.y);
		float num3 = Mathf.Max(val4.x, val5.x);
		float num4 = Mathf.Max(val4.y, val5.y);
		float num5 = num3 - num;
		float num6 = num4 - num2;
		if (num5 < 1f || num6 < 1f)
		{
			object obj;
			if (!((Object)(object)componentInParent != (Object)null))
			{
				obj = "null-canvas";
			}
			else
			{
				RenderMode renderMode = componentInParent.renderMode;
				obj = ((object)(RenderMode)(ref renderMode)).ToString();
			}
			string value2 = (string)obj;
			reason = $"Too small rect ({num5:F3}x{num6:F3}) mode={value2} cam={(((Object)(object)val != (Object)null) ? ((Object)val).name : "null")} source={value} localRect=({((Rect)(ref rect)).x:F2},{((Rect)(ref rect)).y:F2},{((Rect)(ref rect)).width:F2},{((Rect)(ref rect)).height:F2}) worldBL={val2} worldTR={val3}";
			return false;
		}
		screenBL = new Vector2(num, num2);
		screenTR = new Vector2(num3, num4);
		reason = "ok";
		return true;
	}

	private static bool IsFinite(Vector2 v)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		return IsFinite(v.x) && IsFinite(v.y);
	}

	private static bool IsFinite(Vector3 v)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		return IsFinite(v.x) && IsFinite(v.y) && IsFinite(v.z);
	}

	private static bool IsFinite(float v)
	{
		return !float.IsNaN(v) && !float.IsInfinity(v);
	}

	public void LoadImage(string absolutePath)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		try
		{
			if (!File.Exists(absolutePath))
			{
				statusMessage = "File not found: " + absolutePath;
				return;
			}
			byte[] array = File.ReadAllBytes(absolutePath);
			Texture2D val = new Texture2D(2, 2);
			if (ImageConversion.LoadImage(val, Il2CppStructArray<byte>.op_Implicit(array)))
			{
				_loadedImage = val;
				string text = Path.GetExtension(absolutePath)?.ToLowerInvariant() ?? "";
				_ignoreAlphaWhenDrawing = text == ".jpg" || text == ".jpeg";
				statusMessage = $"Loaded image! {((Texture)val).width}x{((Texture)val).height}";
				AutoDrawLog($"[AutoDraw] Successfully loaded image {absolutePath} ({((Texture)val).width}x{((Texture)val).height})");
				AutoDrawLog("[AutoDraw] Alpha filter mode: " + (_ignoreAlphaWhenDrawing ? "IGNORE alpha (JPEG)" : "USE alpha threshold"));
			}
			else
			{
				statusMessage = "Failed to parse image data.";
			}
		}
		catch (Exception ex)
		{
			statusMessage = "Error loading: " + ex.Message;
			AutoDrawError($"[AutoDraw] Error loading image: {ex}");
		}
	}

	public void ApplyDirectly()
	{
		//IL_062d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0634: Expected O, but got Unknown
		//IL_05c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c7: Expected O, but got Unknown
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Expected O, but got Unknown
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Expected O, but got Unknown
		if ((Object)(object)_loadedImage == (Object)null)
		{
			statusMessage = "Load an image first!";
			return;
		}
		try
		{
			GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Popup/DrawingPanel(Clone)/AniRoot@queuegroup@queueanimation/top/canvasPanel/drawing_back_bg/drawing_canvas/drawing_bg@img/drawing_view@rimg");
			if ((Object)(object)val == (Object)null)
			{
				statusMessage = "Could not find drawing_view@rimg!";
				AutoDrawError("[AutoDraw] drawing_view@rimg not found at path: GameApp/startup_root(Clone)/XDUIRoot/Popup/DrawingPanel(Clone)/AniRoot@queuegroup@queueanimation/top/canvasPanel/drawing_back_bg/drawing_canvas/drawing_bg@img/drawing_view@rimg");
				return;
			}
			RawImage component = val.GetComponent<RawImage>();
			if ((Object)(object)component == (Object)null)
			{
				statusMessage = "drawing_view has no RawImage component!";
				AutoDrawError("[AutoDraw] No RawImage on drawing_view@rimg");
				return;
			}
			Texture texture = component.texture;
			AutoDrawLog("[AutoDraw] === DIRECT APPLY DEBUG ===");
			AutoDrawLog("[AutoDraw] RawImage found: " + ((Object)component).name);
			AutoDrawLog("[AutoDraw] Current texture: " + (((Object)(object)texture != (Object)null) ? ((Object)texture).name : "NULL"));
			AutoDrawLog("[AutoDraw] Texture type: " + (((Object)(object)texture != (Object)null) ? ((object)texture).GetType().FullName : "N/A"));
			if ((Object)(object)texture != (Object)null)
			{
				AutoDrawLog($"[AutoDraw] Texture size: {texture.width}x{texture.height}");
				AutoDrawLog($"[AutoDraw] Is RenderTexture: {texture is RenderTexture}");
				AutoDrawLog($"[AutoDraw] Is Texture2D: {texture is Texture2D}");
				Texture2D val2 = (Texture2D)(object)((texture is Texture2D) ? texture : null);
				if ((Object)(object)val2 != (Object)null)
				{
					AutoDrawLog($"[AutoDraw] Texture2D.isReadable: {((Texture)val2).isReadable}");
				}
			}
			int num;
			int num2;
			if ((Object)(object)texture != (Object)null)
			{
				num = texture.width;
				num2 = texture.height;
				goto IL_02c9;
			}
			RectTransform component2 = ((Component)component).GetComponent<RectTransform>();
			Rect rect;
			int num3;
			if ((Object)(object)component2 != (Object)null)
			{
				rect = component2.rect;
				if (((Rect)(ref rect)).width > 0f)
				{
					rect = component2.rect;
					num3 = (int)((Rect)(ref rect)).width;
					goto IL_028b;
				}
			}
			num3 = 512;
			goto IL_028b;
			IL_02c9:
			AutoDrawLog($"[AutoDraw] Target size: {num}x{num2}");
			Texture2D val3 = ScaleTexture(_loadedImage, num, num2);
			RenderTexture val4 = (RenderTexture)(object)((texture is RenderTexture) ? texture : null);
			if ((Object)(object)val4 != (Object)null)
			{
				AutoDrawLog("[AutoDraw] STRATEGY: Blitting into existing RenderTexture");
				Texture2D val5 = new Texture2D(num, num2, (DefaultFormat)4, (TextureCreationFlags)0);
				val5.SetPixels(val3.GetPixels());
				val5.Apply();
				RenderTexture active = RenderTexture.active;
				Graphics.Blit((Texture)(object)val5, val4);
				RenderTexture.active = active;
				Object.Destroy((Object)(object)val5);
				statusMessage = $"Blitted into RenderTexture ({num}x{num2})!";
				AutoDrawLog("[AutoDraw] Successfully blitted into RenderTexture");
			}
			else
			{
				Texture2D val6 = (Texture2D)(object)((texture is Texture2D) ? texture : null);
				if ((Object)(object)val6 != (Object)null && ((Texture)val6).isReadable)
				{
					AutoDrawLog("[AutoDraw] STRATEGY: Direct SetPixels on readable Texture2D");
					val6.SetPixels(val3.GetPixels());
					val6.Apply();
					statusMessage = $"Written directly to Texture2D ({num}x{num2})!";
					AutoDrawLog("[AutoDraw] Successfully wrote pixels directly");
				}
				else
				{
					AutoDrawLog("[AutoDraw] STRATEGY: Creating NEW Texture2D and assigning to RawImage");
					Texture2D val7 = new Texture2D(num, num2, (DefaultFormat)4, (TextureCreationFlags)0);
					val7.SetPixels(val3.GetPixels());
					val7.Apply();
					component.texture = (Texture)(object)val7;
					statusMessage = $"Assigned new texture ({num}x{num2})!";
					AutoDrawLog("[AutoDraw] Created and assigned new texture to RawImage");
				}
			}
			string[] array = new string[2] { "GameApp/startup_root(Clone)/XDUIRoot/Popup/DrawingPanel(Clone)/AniRoot@queuegroup@queueanimation/top/canvasPanel/drawing_back_bg/drawing_canvas/drawing_bg@img/preview_view@rimg", "GameApp/startup_root(Clone)/XDUIRoot/Popup/DrawingPanel(Clone)/AniRoot@queuegroup@queueanimation/top/previewCanvasPanel@go/preview_drawing_bg/preview_drawing_canvas/preview_drawing_bg@img@go/preview_drawing_view@rimg" };
			foreach (string text in array)
			{
				try
				{
					GameObject val8 = GameObject.Find(text);
					if (!((Object)(object)val8 != (Object)null))
					{
						continue;
					}
					RawImage component3 = val8.GetComponent<RawImage>();
					if ((Object)(object)component3 != (Object)null)
					{
						Texture texture2 = component3.texture;
						RenderTexture val9 = (RenderTexture)(object)((texture2 is RenderTexture) ? texture2 : null);
						if ((Object)(object)val9 != (Object)null)
						{
							Texture2D val10 = new Texture2D(((Texture)val9).width, ((Texture)val9).height, (DefaultFormat)4, (TextureCreationFlags)0);
							Texture2D val11 = ScaleTexture(_loadedImage, ((Texture)val9).width, ((Texture)val9).height);
							val10.SetPixels(val11.GetPixels());
							val10.Apply();
							RenderTexture active2 = RenderTexture.active;
							Graphics.Blit((Texture)(object)val10, val9);
							RenderTexture.active = active2;
							Object.Destroy((Object)(object)val10);
							Object.Destroy((Object)(object)val11);
						}
						else
						{
							Texture2D val12 = new Texture2D(num, num2, (DefaultFormat)4, (TextureCreationFlags)0);
							val12.SetPixels(val3.GetPixels());
							val12.Apply();
							component3.texture = (Texture)(object)val12;
						}
						AutoDrawLog("[AutoDraw] Also applied to preview: " + ((Object)val8).name);
					}
				}
				catch (Exception ex)
				{
					AutoDrawWarn("[AutoDraw] Preview apply failed: " + ex.Message);
				}
			}
			Object.Destroy((Object)(object)val3);
			AutoDrawLog("[AutoDraw] === DIRECT APPLY COMPLETE ===");
			return;
			IL_02c6:
			int num4;
			num2 = num4;
			goto IL_02c9;
			IL_028b:
			num = num3;
			if ((Object)(object)component2 != (Object)null)
			{
				rect = component2.rect;
				if (((Rect)(ref rect)).height > 0f)
				{
					rect = component2.rect;
					num4 = (int)((Rect)(ref rect)).height;
					goto IL_02c6;
				}
			}
			num4 = 512;
			goto IL_02c6;
		}
		catch (Exception ex2)
		{
			statusMessage = "Direct Apply Error: " + ex2.Message;
			AutoDrawError($"[AutoDraw] Direct Apply Error: {ex2}");
		}
	}

	public void ApplyViaClicks()
	{
		if ((Object)(object)_loadedImage == (Object)null)
		{
			statusMessage = "Load an image first!";
			return;
		}
		if (isDrawing)
		{
			statusMessage = "Already drawing!";
			return;
		}
		GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Popup/DrawingPanel(Clone)/AniRoot@queuegroup@queueanimation/top/canvasPanel/drawing_back_bg/drawing_canvas/touch@w");
		if ((Object)(object)val == (Object)null)
		{
			statusMessage = "Could not find drawing canvas touch zone.";
		}
		else
		{
			MelonCoroutines.Start(SimulateClicksCoroutine(val));
		}
	}

	public void StopDrawing()
	{
		isDrawing = false;
		statusMessage = "Drawing stopped.";
	}

	public void DumpDrawingData()
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "DrawingDataDump.txt");
			using (StreamWriter streamWriter = new StreamWriter(text, append: false))
			{
				streamWriter.WriteLine("=== DRAWING DATA DUMP (SAFE) ===");
				TextWriter textWriter = streamWriter;
				textWriter.WriteLine($"Time: {DateTime.Now}");
				streamWriter.WriteLine("Mode: metadata + managed field/property reads only (no raw pointer value reads)");
				streamWriter.WriteLine();
				string[] array = new string[4] { "GameApp/startup_root(Clone)/XDUIRoot/Popup/DrawingPanel(Clone)/AniRoot@queuegroup@queueanimation/top/canvasPanel/drawing_back_bg/drawing_canvas/touch@w", "GameApp/startup_root(Clone)/XDUIRoot/Popup/DrawingPanel(Clone)/AniRoot@queuegroup@queueanimation/top/canvasPanel/drawing_back_bg/drawing_canvas/drawing_bg@img/drawing_view@rimg", "GameApp/startup_root(Clone)/XDUIRoot/Popup/DrawingPanel(Clone)/AniRoot@queuegroup@queueanimation/top/canvasPanel/drawing_back_bg/drawing_canvas", "GameApp/startup_root(Clone)/XDUIRoot/Popup/DrawingPanel(Clone)" };
				foreach (string text2 in array)
				{
					streamWriter.WriteLine("\n=== PATH: " + text2 + " ===");
					GameObject val = GameObject.Find(text2);
					if ((Object)(object)val == (Object)null)
					{
						streamWriter.WriteLine("  NOT FOUND");
						continue;
					}
					streamWriter.WriteLine("  Found: " + ((Object)val).name);
					TextWriter textWriter2 = streamWriter;
					textWriter2.WriteLine($"  ActiveInHierarchy: {val.activeInHierarchy}");
					foreach (Component component in val.GetComponents<Component>())
					{
						if ((Object)(object)component == (Object)null)
						{
							continue;
						}
						string fullName;
						try
						{
							fullName = ((Object)component).GetIl2CppType().FullName;
						}
						catch
						{
							continue;
						}
						if (!fullName.Contains("ScriptFramework") && !fullName.Contains("Dynamic"))
						{
							continue;
						}
						streamWriter.WriteLine("\n  Component: " + fullName);
						IntPtr intPtr = IL2CPP.il2cpp_object_get_class(((Il2CppObjectBase)component).Pointer);
						if (intPtr != IntPtr.Zero)
						{
							streamWriter.WriteLine("    Native Fields:");
							IntPtr zero = IntPtr.Zero;
							int num = 0;
							IntPtr intPtr2;
							while ((intPtr2 = IL2CPP.il2cpp_class_get_fields(intPtr, ref zero)) != IntPtr.Zero)
							{
								string text3 = Marshal.PtrToStringAnsi(IL2CPP.il2cpp_field_get_name(intPtr2)) ?? "?";
								string text4 = "?";
								try
								{
									IntPtr intPtr3 = IL2CPP.il2cpp_class_from_type(IL2CPP.il2cpp_field_get_type(intPtr2));
									if (intPtr3 != IntPtr.Zero)
									{
										text4 = Marshal.PtrToStringAnsi(IL2CPP.il2cpp_class_get_name(intPtr3)) ?? "?";
									}
								}
								catch
								{
								}
								streamWriter.WriteLine("      - " + text4 + " " + text3);
								num++;
							}
							if (num == 0)
							{
								streamWriter.WriteLine("      (none)");
							}
						}
						streamWriter.WriteLine("    Managed Value Probe:");
						WriteManagedValueProbe(streamWriter, component, "BehaviourType");
						WriteManagedValueProbe(streamWriter, component, "TypeName");
						WriteManagedValueProbe(streamWriter, component, "mpdString");
						WriteManagedValueProbe(streamWriter, component, "messagePackData");
						WriteManagedValueProbe(streamWriter, component, "dataSourceHandle");
						WriteManagedValueProbe(streamWriter, component, "_refAdded");
					}
				}
				streamWriter.WriteLine("\n=== TypeNameDynamicComponent values under DrawingPanel ===");
				GameObject val2 = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Popup/DrawingPanel(Clone)");
				if ((Object)(object)val2 == (Object)null)
				{
					streamWriter.WriteLine("  DrawingPanel not found");
				}
				else
				{
					foreach (MonoBehaviour componentsInChild in val2.GetComponentsInChildren<MonoBehaviour>(true))
					{
						if (!((Object)(object)componentsInChild == (Object)null))
						{
							string text5 = "";
							try
							{
								text5 = ((Object)componentsInChild).GetIl2CppType().FullName;
							}
							catch
							{
								continue;
							}
							if (text5.Contains("TypeNameDynamicComponent"))
							{
								string text6 = ReadManagedMemberValue(componentsInChild, "TypeName");
								streamWriter.WriteLine("  " + ((Object)((Component)componentsInChild).gameObject).name + " -> TypeName = " + text6);
							}
						}
					}
				}
			}
			statusMessage = "Drawing data dump saved (safe mode)";
			AutoDrawLog("[AutoDraw] Drawing data dump saved to " + text + " (safe mode)");
		}
		catch (Exception ex)
		{
			statusMessage = "Data dump error: " + ex.Message;
			AutoDrawError($"[AutoDraw] DumpDrawingData error: {ex}");
		}
	}

	private void WriteManagedValueProbe(StreamWriter writer, Component comp, string memberName)
	{
		string text = ReadManagedMemberValue(comp, memberName);
		if (text != null)
		{
			writer.WriteLine("      " + memberName + " = " + text);
		}
	}

	private string ReadManagedMemberValue(object obj, string memberName)
	{
		if (obj == null)
		{
			return "(null)";
		}
		Type type = obj.GetType();
		BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
		try
		{
			PropertyInfo property = type.GetProperty(memberName, bindingAttr);
			if (property != null)
			{
				object value = property.GetValue(obj);
				return FormatManagedValue(value);
			}
		}
		catch (Exception ex)
		{
			return "(property read error: " + ex.GetType().Name + ")";
		}
		try
		{
			FieldInfo field = type.GetField(memberName, bindingAttr);
			if (field != null)
			{
				object value2 = field.GetValue(obj);
				return FormatManagedValue(value2);
			}
		}
		catch (Exception ex2)
		{
			return "(field read error: " + ex2.GetType().Name + ")";
		}
		return null;
	}

	private string FormatManagedValue(object value)
	{
		if (value == null)
		{
			return "(null)";
		}
		if (value is string text)
		{
			return "\"" + text + "\"";
		}
		if (value is bool flag)
		{
			return flag.ToString();
		}
		if (value is byte[] array)
		{
			return $"byte[{array.Length}]";
		}
		if (value is Array array2)
		{
			return $"{array2.GetType().Name}[{array2.Length}]";
		}
		Type type = value.GetType();
		try
		{
			PropertyInfo property = type.GetProperty("Length", BindingFlags.Instance | BindingFlags.Public);
			if (property != null && property.CanRead)
			{
				object value2 = property.GetValue(value);
				if (value2 != null)
				{
					return $"{type.Name}[{value2}]";
				}
			}
		}
		catch
		{
		}
		try
		{
			PropertyInfo property2 = type.GetProperty("Count", BindingFlags.Instance | BindingFlags.Public);
			if (property2 != null && property2.CanRead)
			{
				object value3 = property2.GetValue(value);
				if (value3 != null)
				{
					return $"{type.Name}(Count={value3})";
				}
			}
		}
		catch
		{
		}
		try
		{
			if (type.IsPrimitive || value is decimal)
			{
				return value.ToString();
			}
		}
		catch
		{
		}
		return "__" + type.FullName + "__";
	}

	private float SrgbToLinear(float c)
	{
		if (c <= 0.04045f)
		{
			return c / 12.92f;
		}
		return Mathf.Pow((c + 0.055f) / 1.055f, 2.4f);
	}

	private float Cbrt(float x)
	{
		return (float)((x >= 0f) ? Math.Pow(x, 1.0 / 3.0) : ((double)(0f - (float)Math.Pow(0.0 - (double)x, 1.0 / 3.0))));
	}

	private Vector3 ToOklab(Color c)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		float num = SrgbToLinear(Mathf.Clamp01(c.r));
		float num2 = SrgbToLinear(Mathf.Clamp01(c.g));
		float num3 = SrgbToLinear(Mathf.Clamp01(c.b));
		float x = 0.41222146f * num + 0.53633255f * num2 + 0.051445995f * num3;
		float x2 = 0.2119035f * num + 0.6806995f * num2 + 0.10739696f * num3;
		float x3 = 0.08830246f * num + 0.28171885f * num2 + 0.6299787f * num3;
		float num4 = Cbrt(x);
		float num5 = Cbrt(x2);
		float num6 = Cbrt(x3);
		return new Vector3(0.21045426f * num4 + 0.7936178f * num5 - 0.004072047f * num6, 1.9779985f * num4 - 2.4285922f * num5 + 0.4505937f * num6, 0.025904037f * num4 + 0.78277177f * num5 - 0.80867577f * num6);
	}

	private float ColorDistancePerceptual(Vector3 a, Vector3 b)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		float num = a.x - b.x;
		float num2 = a.y - b.y;
		float num3 = a.z - b.z;
		return num * num * 1.15f + num2 * num2 + num3 * num3;
	}

	private float ColorDistancePerceptual(Color a, Color b)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return ColorDistancePerceptual(ToOklab(a), ToOklab(b));
	}

	private bool IsSameColor(Color a, Color b, float epsilon = 0.0025f)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		return Mathf.Abs(a.r - b.r) <= epsilon && Mathf.Abs(a.g - b.g) <= epsilon && Mathf.Abs(a.b - b.b) <= epsilon;
	}

	private bool IsNearBlack(Color c)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		return c.r <= 0.06f && c.g <= 0.06f && c.b <= 0.06f;
	}

	private List<UiColorEntry> ReadColorEntriesFromContent(GameObject contentObj)
	{
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		List<UiColorEntry> list = new List<UiColorEntry>();
		if ((Object)(object)contentObj == (Object)null)
		{
			return list;
		}
		Transform transform = contentObj.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			if ((Object)(object)child == (Object)null || !((Component)child).gameObject.activeInHierarchy)
			{
				continue;
			}
			GameObject val = null;
			Transform val2 = child.Find("cell@btn");
			if ((Object)(object)val2 != (Object)null)
			{
				val = ((Component)val2).gameObject;
			}
			if ((Object)(object)val == (Object)null)
			{
				foreach (Button componentsInChild in ((Component)child).GetComponentsInChildren<Button>(true))
				{
					if ((Object)(object)componentsInChild != (Object)null && ((Object)((Component)componentsInChild).gameObject).name == "cell@btn")
					{
						val = ((Component)componentsInChild).gameObject;
						break;
					}
				}
			}
			if ((Object)(object)val == (Object)null || !val.activeInHierarchy)
			{
				continue;
			}
			Image val3 = null;
			foreach (Image componentsInChild2 in ((Component)child).GetComponentsInChildren<Image>(true))
			{
				if ((Object)(object)componentsInChild2 != (Object)null && ((Object)((Component)componentsInChild2).gameObject).name == "color@img")
				{
					val3 = componentsInChild2;
					break;
				}
			}
			if (!((Object)(object)val3 == (Object)null) && ((Component)val3).gameObject.activeInHierarchy)
			{
				list.Add(new UiColorEntry
				{
					Button = val,
					Color = ((Graphic)val3).color,
					Oklab = ToOklab(((Graphic)val3).color)
				});
			}
		}
		return list;
	}

	private bool TryBackFromShadePanel()
	{
		GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Popup/DrawingPanel(Clone)/AniRoot@queuegroup@queueanimation/Color/back@btn");
		if ((Object)(object)val == (Object)null || !val.activeInHierarchy)
		{
			return false;
		}
		ClickUI(val);
		return true;
	}

	private void ClickUI(GameObject obj)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		PointerEventData val = new PointerEventData(EventSystem.current)
		{
			button = (InputButton)0,
			pointerPress = obj,
			rawPointerPress = obj,
			clickCount = 1,
			eligibleForClick = true
		};
		ExecuteEvents.Execute<IPointerDownHandler>(obj, (BaseEventData)(object)val, ExecuteEvents.pointerDownHandler);
		ExecuteEvents.Execute<IPointerUpHandler>(obj, (BaseEventData)(object)val, ExecuteEvents.pointerUpHandler);
		ExecuteEvents.Execute<IPointerClickHandler>(obj, (BaseEventData)(object)val, ExecuteEvents.pointerClickHandler);
		ExecuteEvents.Execute<ISubmitHandler>(obj, (BaseEventData)(object)val, ExecuteEvents.submitHandler);
		Button component = obj.GetComponent<Button>();
		if ((Object)(object)component != (Object)null)
		{
			((UnityEvent)component.onClick).Invoke();
		}
	}

	private unsafe void NativeDispatchPointerEvent(PointerEventData pd, IntPtr ptrDownMethod, Component ptrDownDispatcher, IntPtr dragMethod, Component dragDispatcher, IntPtr ptrUpMethod, Component ptrUpDispatcher)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		IntPtr zero = IntPtr.Zero;
		void** ptr = stackalloc void*[1];
		*ptr = (void*)(IntPtr)(void*)((Il2CppObjectBase)pd).Pointer;
		Patch_Input_mousePosition.OverrideActive = true;
		Patch_Input_mousePosition.OverridePosition = new Vector3(pd.position.x, pd.position.y, 0f);
		Patch_Input_GetMouseButton.OverrideActive = true;
		try
		{
			Patch_Input_GetMouseButton.FakeState = true;
			IL2CPP.il2cpp_runtime_invoke(ptrDownMethod, ((Il2CppObjectBase)ptrDownDispatcher).Pointer, ptr, ref zero);
			if (zero != IntPtr.Zero)
			{
				AutoDrawWarn("[AutoDraw] OnPointerDown threw exception");
			}
			if (dragMethod != IntPtr.Zero && (Object)(object)dragDispatcher != (Object)null)
			{
				zero = IntPtr.Zero;
				Patch_Input_GetMouseButton.FakeState = true;
				IL2CPP.il2cpp_runtime_invoke(dragMethod, ((Il2CppObjectBase)dragDispatcher).Pointer, ptr, ref zero);
				if (zero != IntPtr.Zero)
				{
					AutoDrawWarn("[AutoDraw] OnDrag threw exception");
				}
			}
			if (ptrUpMethod != IntPtr.Zero && (Object)(object)ptrUpDispatcher != (Object)null)
			{
				zero = IntPtr.Zero;
				Patch_Input_GetMouseButton.FakeState = false;
				IL2CPP.il2cpp_runtime_invoke(ptrUpMethod, ((Il2CppObjectBase)ptrUpDispatcher).Pointer, ptr, ref zero);
				if (zero != IntPtr.Zero)
				{
					AutoDrawWarn("[AutoDraw] OnPointerUp threw exception");
				}
			}
		}
		finally
		{
			Patch_Input_GetMouseButton.FakeState = false;
			Patch_Input_GetMouseButton.OverrideActive = false;
			Patch_Input_mousePosition.OverrideActive = false;
		}
	}

	[IteratorStateMachine(typeof(_003CSimulateClicksCoroutine_003Ed__35))]
	private IEnumerator SimulateClicksCoroutine(GameObject touchObj)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CSimulateClicksCoroutine_003Ed__35(0)
		{
			_003C_003E4__this = this,
			touchObj = touchObj
		};
	}

	public void DumpDrawingUI()
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "DrawingPanelDump.txt");
			GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Popup/DrawingPanel(Clone)");
			if ((Object)(object)val == (Object)null)
			{
				statusMessage = "DrawingPanel not found!";
				return;
			}
			using (StreamWriter writer = new StreamWriter(text, append: false))
			{
				DumpHierarchyToFile(val.transform, 0, writer);
			}
			GameObject val2 = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Popup/DrawingPanel(Clone)/AniRoot@queuegroup@queueanimation/top/canvasPanel/drawing_back_bg/drawing_canvas/touch@w");
			if ((Object)(object)val2 != (Object)null)
			{
				DumpTouchComponents(val2);
			}
			statusMessage = "Dump saved to " + text;
			AutoDrawLog("[AutoDraw] Successfully dumped Drawing UI to " + text);
		}
		catch (Exception ex)
		{
			statusMessage = "Dump error: " + ex.Message;
			AutoDrawError($"[AutoDraw] Dump Error: {ex}");
		}
	}

	private void DumpHierarchyToFile(Transform t, int depth, StreamWriter writer)
	{
		if ((Object)(object)t == (Object)null)
		{
			return;
		}
		string value = new string(' ', depth * 4);
		string text = "";
		foreach (Component component2 in ((Component)t).GetComponents<Component>())
		{
			if ((Object)(object)component2 != (Object)null)
			{
				text = text + ((MemberInfo)((Object)component2).GetIl2CppType()).Name + " ";
			}
		}
		string value2 = "";
		Text component = ((Component)t).GetComponent<Text>();
		if ((Object)(object)component != (Object)null)
		{
			value2 = "[Text: \"" + component.text + "\"]";
		}
		writer.WriteLine($"{value}-> {((Object)t).name} [{text.Trim()}] {value2}");
		for (int i = 0; i < t.childCount; i++)
		{
			DumpHierarchyToFile(t.GetChild(i), depth + 1, writer);
		}
	}

	private void DumpTouchComponents(GameObject touchPanel)
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "TouchComponentsDump.txt");
			using (StreamWriter streamWriter = new StreamWriter(text, append: false))
			{
				GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Popup/DrawingPanel(Clone)");
				if ((Object)(object)val != (Object)null)
				{
					streamWriter.WriteLine("=== FULL DRAWING PANEL COMPONENT TYPES ===");
					DumpIl2CppTypes(val.transform, 0, streamWriter);
					streamWriter.WriteLine("\n");
				}
				streamWriter.WriteLine("=== Components of " + ((Object)touchPanel).name + " (Il2Cpp Types) ===");
				foreach (Component component in touchPanel.GetComponents<Component>())
				{
					if ((Object)(object)component == (Object)null)
					{
						continue;
					}
					Type type = ((object)component).GetType();
					string text2 = "(unknown)";
					string text3 = "(unknown)";
					try
					{
						Type il2CppType = ((Object)component).GetIl2CppType();
						text2 = ((MemberInfo)il2CppType).Name;
						text3 = il2CppType.FullName;
					}
					catch
					{
					}
					streamWriter.WriteLine("\n[C# System.Type: " + type.FullName + "]");
					streamWriter.WriteLine("  Il2CppTypeName=" + text2);
					streamWriter.WriteLine("  Il2CppFullName=" + text3);
					streamWriter.WriteLine("  -- Fields --");
					FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					foreach (FieldInfo fieldInfo in fields)
					{
						try
						{
							object value = fieldInfo.GetValue(component);
							TextWriter textWriter = streamWriter;
							textWriter.WriteLine($"  {fieldInfo.Name} ({fieldInfo.FieldType.Name}) = {value}");
						}
						catch
						{
							TextWriter textWriter2 = streamWriter;
							textWriter2.WriteLine($"  {fieldInfo.Name} ({fieldInfo.FieldType.Name}) = __error__");
						}
					}
					streamWriter.WriteLine("  -- Properties --");
					PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					foreach (PropertyInfo propertyInfo in properties)
					{
						try
						{
							object value2 = propertyInfo.GetValue(component);
							TextWriter textWriter3 = streamWriter;
							textWriter3.WriteLine($"  {propertyInfo.Name} ({propertyInfo.PropertyType.Name}) = {value2}");
						}
						catch
						{
						}
					}
					streamWriter.WriteLine("  -- Methods --");
					MethodInfo[] methods = type.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					foreach (MethodInfo methodInfo in methods)
					{
						streamWriter.WriteLine("  " + methodInfo.Name + "() returns " + methodInfo.ReturnType.Name);
					}
				}
			}
			AutoDrawLog("[AutoDraw] Successfully dumped Touch components to " + text);
		}
		catch (Exception value3)
		{
			AutoDrawError($"[AutoDraw] DumpTouchComponents error: {value3}");
		}
	}

	public void DumpLuaBridgeAPI()
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "LuaBridgeAPIDump.txt");
			GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Popup/DrawingPanel(Clone)/AniRoot@queuegroup@queueanimation/top/canvasPanel/drawing_back_bg/drawing_canvas/touch@w");
			if ((Object)(object)val == (Object)null)
			{
				statusMessage = "touch@w not found! Open Drawing Panel first.";
				return;
			}
			using (StreamWriter streamWriter = new StreamWriter(text, append: false))
			{
				streamWriter.WriteLine("=== NATIVE IL2CPP METHOD DUMP ===");
				TextWriter textWriter = streamWriter;
				textWriter.WriteLine($"Time: {DateTime.Now}");
				streamWriter.WriteLine();
				Il2CppArrayBase<Component> components = val.GetComponents<Component>();
				HashSet<string> hashSet = new HashSet<string>();
				foreach (Component item in components)
				{
					if ((Object)(object)item == (Object)null)
					{
						continue;
					}
					string text2 = "";
					try
					{
						text2 = ((Object)item).GetIl2CppType().FullName;
					}
					catch
					{
						continue;
					}
					if ((!text2.Contains("ScriptFramework") && !text2.Contains("Dynamic")) || hashSet.Contains(text2))
					{
						continue;
					}
					hashSet.Add(text2);
					TextWriter textWriter2 = streamWriter;
					textWriter2.WriteLine($"\n{61,-60}");
					streamWriter.WriteLine("IL2CPP TYPE: " + text2);
					TextWriter textWriter3 = streamWriter;
					textWriter3.WriteLine($"{61,-60}");
					IntPtr intPtr = IL2CPP.il2cpp_object_get_class(((Il2CppObjectBase)item).Pointer);
					if (intPtr == IntPtr.Zero)
					{
						streamWriter.WriteLine("  [Could not get Il2Cpp class pointer]");
						continue;
					}
					IntPtr intPtr2 = intPtr;
					int num = 0;
					while (intPtr2 != IntPtr.Zero && num < 10)
					{
						string value = Marshal.PtrToStringAnsi(IL2CPP.il2cpp_class_get_name(intPtr2)) ?? "?";
						string value2 = Marshal.PtrToStringAnsi(IL2CPP.il2cpp_class_get_namespace(intPtr2)) ?? "";
						TextWriter textWriter4 = streamWriter;
						textWriter4.WriteLine($"\n  --- Level {num}: {value2}.{value} ---");
						streamWriter.WriteLine("  NATIVE METHODS:");
						IntPtr zero = IntPtr.Zero;
						int num2 = 0;
						IntPtr intPtr3;
						while ((intPtr3 = IL2CPP.il2cpp_class_get_methods(intPtr2, ref zero)) != IntPtr.Zero)
						{
							string value3 = Marshal.PtrToStringAnsi(IL2CPP.il2cpp_method_get_name(intPtr3)) ?? "?";
							string value4 = "?";
							try
							{
								IntPtr intPtr4 = IL2CPP.il2cpp_method_get_return_type(intPtr3);
								if (intPtr4 != IntPtr.Zero)
								{
									IntPtr intPtr5 = IL2CPP.il2cpp_class_from_type(intPtr4);
									if (intPtr5 != IntPtr.Zero)
									{
										value4 = Marshal.PtrToStringAnsi(IL2CPP.il2cpp_class_get_name(intPtr5)) ?? "?";
									}
								}
							}
							catch
							{
							}
							uint num3 = IL2CPP.il2cpp_method_get_param_count(intPtr3);
							string text3 = "";
							for (uint num4 = 0u; num4 < num3; num4++)
							{
								string text4 = Marshal.PtrToStringAnsi(IL2CPP.il2cpp_method_get_param_name(intPtr3, num4)) ?? "?";
								string text5 = "?";
								try
								{
									IntPtr intPtr6 = IL2CPP.il2cpp_method_get_param(intPtr3, num4);
									if (intPtr6 != IntPtr.Zero)
									{
										IntPtr intPtr7 = IL2CPP.il2cpp_class_from_type(intPtr6);
										if (intPtr7 != IntPtr.Zero)
										{
											text5 = Marshal.PtrToStringAnsi(IL2CPP.il2cpp_class_get_name(intPtr7)) ?? "?";
										}
									}
								}
								catch
								{
								}
								if (text3.Length > 0)
								{
									text3 += ", ";
								}
								text3 = text3 + text5 + " " + text4;
							}
							TextWriter textWriter5 = streamWriter;
							textWriter5.WriteLine($"    {value4} {value3}({text3})");
							num2++;
						}
						if (num2 == 0)
						{
							streamWriter.WriteLine("    (none)");
						}
						streamWriter.WriteLine("  NATIVE FIELDS:");
						IntPtr zero2 = IntPtr.Zero;
						int num5 = 0;
						IntPtr intPtr8;
						while ((intPtr8 = IL2CPP.il2cpp_class_get_fields(intPtr2, ref zero2)) != IntPtr.Zero)
						{
							string text6 = Marshal.PtrToStringAnsi(IL2CPP.il2cpp_field_get_name(intPtr8)) ?? "?";
							string text7 = "?";
							try
							{
								IntPtr intPtr9 = IL2CPP.il2cpp_field_get_type(intPtr8);
								if (intPtr9 != IntPtr.Zero)
								{
									IntPtr intPtr10 = IL2CPP.il2cpp_class_from_type(intPtr9);
									if (intPtr10 != IntPtr.Zero)
									{
										text7 = Marshal.PtrToStringAnsi(IL2CPP.il2cpp_class_get_name(intPtr10)) ?? "?";
									}
								}
							}
							catch
							{
							}
							streamWriter.WriteLine("    " + text7 + " " + text6);
							num5++;
						}
						if (num5 == 0)
						{
							streamWriter.WriteLine("    (none)");
						}
						intPtr2 = IL2CPP.il2cpp_class_get_parent(intPtr2);
						num++;
					}
				}
				streamWriter.WriteLine("\n\n=== ALL ScriptFramework TYPES ON DRAWING PANEL ===");
				GameObject val2 = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Popup/DrawingPanel(Clone)");
				if ((Object)(object)val2 != (Object)null)
				{
					Il2CppArrayBase<MonoBehaviour> componentsInChildren = val2.GetComponentsInChildren<MonoBehaviour>(true);
					HashSet<string> hashSet2 = new HashSet<string>();
					foreach (MonoBehaviour item2 in componentsInChildren)
					{
						if ((Object)(object)item2 == (Object)null)
						{
							continue;
						}
						string text8 = "";
						try
						{
							text8 = ((Object)item2).GetIl2CppType().FullName;
						}
						catch
						{
							continue;
						}
						if (!text8.Contains("ScriptFramework") || hashSet2.Contains(text8))
						{
							continue;
						}
						hashSet2.Add(text8);
						streamWriter.WriteLine("\n  TYPE: " + text8);
						IntPtr intPtr11 = IL2CPP.il2cpp_object_get_class(((Il2CppObjectBase)item2).Pointer);
						if (!(intPtr11 == IntPtr.Zero))
						{
							IntPtr zero3 = IntPtr.Zero;
							IntPtr intPtr12;
							while ((intPtr12 = IL2CPP.il2cpp_class_get_methods(intPtr11, ref zero3)) != IntPtr.Zero)
							{
								string value5 = Marshal.PtrToStringAnsi(IL2CPP.il2cpp_method_get_name(intPtr12)) ?? "?";
								uint value6 = IL2CPP.il2cpp_method_get_param_count(intPtr12);
								TextWriter textWriter6 = streamWriter;
								textWriter6.WriteLine($"    {value5}({value6} params)");
							}
						}
					}
				}
			}
			statusMessage = "Native API dump saved to " + text;
			AutoDrawLog("[AutoDraw] Native Il2Cpp API dump saved to " + text);
		}
		catch (Exception ex)
		{
			statusMessage = "API Dump error: " + ex.Message;
			AutoDrawError($"[AutoDraw] DumpLuaBridgeAPI error: {ex}");
		}
	}

	private Texture2D ScaleTexture(Texture2D source, int targetWidth, int targetHeight)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = new Texture2D(targetWidth, targetHeight, source.format, false);
		float num = 1f / (float)targetWidth;
		float num2 = 1f / (float)targetHeight;
		for (int i = 0; i < ((Texture)val).height; i++)
		{
			for (int j = 0; j < ((Texture)val).width; j++)
			{
				Color pixelBilinear = source.GetPixelBilinear((float)j / (float)((Texture)val).width, (float)i / (float)((Texture)val).height);
				val.SetPixel(j, i, pixelBilinear);
			}
		}
		val.Apply();
		return val;
	}

	private void DumpIl2CppTypes(Transform t, int depth, StreamWriter writer)
	{
		if ((Object)(object)t == (Object)null)
		{
			return;
		}
		string value = new string(' ', depth * 2);
		string text = "";
		foreach (Component component in ((Component)t).GetComponents<Component>())
		{
			if ((Object)(object)component != (Object)null)
			{
				try
				{
					text = text + ((Object)component).GetIl2CppType().FullName + " | ";
				}
				catch
				{
					text = text + ((object)component).GetType().Name + "(err) | ";
				}
			}
		}
		writer.WriteLine($"{value}-> {((Object)t).name} [{text}]");
		for (int i = 0; i < t.childCount; i++)
		{
			DumpIl2CppTypes(t.GetChild(i), depth + 1, writer);
		}
	}

	private void DumpHierarchy(Transform t, int depth)
	{
		if ((Object)(object)t == (Object)null)
		{
			return;
		}
		string value = new string('-', depth * 2);
		string text = "";
		foreach (Component component in ((Component)t).GetComponents<Component>())
		{
			if ((Object)(object)component != (Object)null)
			{
				text = text + ((MemberInfo)((Object)component).GetIl2CppType()).Name + " ";
			}
		}
		AutoDrawLog($"[AutoDraw] {value}> {((Object)t).name} [{text.Trim()}]");
		for (int i = 0; i < t.childCount; i++)
		{
			DumpHierarchy(t.GetChild(i), depth + 1);
		}
	}
}
