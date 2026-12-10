using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using MelonLoader;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.Experimental.Rendering;
using UnityEngine.UI;

namespace HeartopiaWEALLUNKNOWCHEATS;

public class HeartopiaComplete : MelonMod
{
	private struct NpcInfo
	{
		public string Name;

		public Vector3 Position;

		public NpcInfo(string n, float x, float y, float z)
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			Name = n;
			Position = new Vector3(x, y, z);
		}
	}

	public struct __c__DisplayClass267_0
	{
		public float scale;

		public float size;

		public Color[] pixels;
	}

	public struct __c__DisplayClass337_0
	{
		public HeartopiaComplete __4__this;
	}

	public struct __c__DisplayClass341_0
	{
		public HeartopiaComplete __4__this;
	}

	public struct __c__DisplayClass356_0
	{
		public HeartopiaComplete __4__this;
	}

	[CompilerGenerated]
	private sealed class _003CPatrolRoutine_003Ed__80 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public HeartopiaComplete _003C_003E4__this;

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
		public _003CPatrolRoutine_003Ed__80(int _003C_003E1__state)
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

	private float now;

	private Material xRay;

	private Material bg;

	private float setCooldown;

	private Vector3 playerPos;

	public static HeartopiaComplete Instance;

	private static string _sessionKey = "";

	private static bool _isValidSession = false;

	private static int _launcherPid = -1;

	private static float _nextLauncherAliveCheckAt = 0f;

	private static bool _launcherShutdownTriggered = false;

	private bool showMenu = true;

	private int selectedTab;

	private AutoFishLogic autoFish;

	private AutoFishUI autoFishUI;

	private AutoFishFarm autoFishFarm;

	private AutoDrawLogic autoDraw = new AutoDrawLogic();

	private string autoDrawImagePath = "C:\\path\\to\\image.png";

	private bool autoFarmEnabled;

	private bool autoCookEnabled;

	private bool bypassEnabled;

	private float teleportDelaySeconds = 1.75f;

	private float farmGameSpeed = 5f;

	private float cookGameSpeed = 5f;

	private float manualGameSpeed = 1f;

	private bool manualSpeedEnabled;

	private bool noClipEnabled;

	private float noClipSpeed = 20f;

	private bool wasNoClipEnabled;

	private KeyCode manualSpeedToggleKey = (KeyCode)109;

	private KeyCode manualSpeedIncreaseKey = (KeyCode)61;

	private KeyCode manualSpeedDecreaseKey = (KeyCode)45;

	private KeyCode noclipToggleKey = (KeyCode)110;

	private bool waitingForKey;

	private string currentBindingAction = "";

	private const float SPEED_ADJUSTMENT = 0.5f;

	private bool autoBubbleEnabled;

	private List<GameObject> activeBubbles = new List<GameObject>();

	private int currentBubbleIndex;

	private float lastBubbleScanTime;

	private const float BUBBLE_SCAN_INTERVAL = 0.5f;

	private bool wasNoclipEnabledBeforeBubble;

	private bool wasAutoBubbleEnabled;

	private float bubbleCollectionRadius = 2f;

	private bool autoSnowEnabled;

	private float snowClickInterval = 0.02f;

	private float lastSnowClickTime;

	private int snowClickCount;

	private KeyCode autoSnowHotkey = (KeyCode)288;

	private bool isListeningForAutoSnowHotkey;

	private Queue<GameObject> snowWidgetQueue = new Queue<GameObject>();

	public static bool BuildBypassActive = false;

	private float nextFarmTime;

	private float nextCookTime;

	private readonly float farmPeriod = 0.15f;

	private readonly float cookPeriod = 0.5f;

	private readonly string[] workPaths = new string[4] { "GameApp/startup_root(Clone)/XDUIRoot/Full/CookPanel(Clone)/AniRoot@queueanimation/detail@t/btnBar@go/confirm@swapbtn", "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_common@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn", "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_cook_danger@list/CommonIconForCookDanger(Clone)/root_visible@go/icon@img@btn", "GameApp/startup_root(Clone)/XDUIRoot/Scene/DialoguePanel(Clone)/AniRoot@go@ani/exit@btn@go" };

	private List<Vector3> patrolPoints = new List<Vector3>();

	private bool isPatrolActive;

	private float waitAtSpot = 0.3f;

	private string patrolJsonPath;

	private GameObject cacheStatusAnim;

	private GameObject cacheCookUI;

	private GameObject cacheSkeletonBody;

	private GameObject radarContainer;

	private bool isRadarActive;

	private float lastScanTime;

	private bool targetBlueberries;

	private bool targetRaspberries;

	private bool targetMushrooms = true;

	private bool showEspLines;

	private bool showBubbleRadar;

	private bool showInsectRadar;

	private bool showBlueberryRadar;

	private bool showRaspberryRadar;

	private bool showMushroomRadar;

	private Dictionary<int, GameObject> trackedObjectMarkers = new Dictionary<int, GameObject>();

	private Dictionary<GameObject, GameObject> markerToTarget = new Dictionary<GameObject, GameObject>();

	private List<Vector3> markerPositions = new List<Vector3>();

	private int currentMarkerIndex;

	private float teleportCooldown = 1.75f;

	private float lastTeleportTime;

	private Vector3 startPosition;

	private bool hasStartPosition;

	private bool isReturningToStart;

	private HashSet<int> visitedIndices = new HashSet<int>();

	private bool isWaitingForCollection;

	private float waitForCollectStartTime;

	private float waitForCollectTimeout = 4f;

	private int collectAttempts;

	private const int MAX_COLLECT_ATTEMPTS = 6;

	private bool isWaitingAfterCollect;

	private float postCollectWaitTime;

	private const float POST_COLLECT_DELAY = 2f;

	private int itemsCollectedAtSpot;

	private const uint WM_KEYDOWN = 256u;

	private const uint WM_KEYUP = 257u;

	private const int VK_F = 70;

	private const int VK_ESCAPE = 27;

	public bool autoResourceFarmEnabled;

	public bool isResourceFarmTeleport;

	public bool resourceJustArrived;

	public float resourceArrivalTime;

	public float resourceArrivalDelay = 0.5f;

	public float resourceClickDuration = 3f;

	public float resourceClickInterval = 0.1f;

	public float resourceTeleportCooldown = 3f;

	public float lastResourceTeleportTime;

	public int resourceClickCount;

	public int fKeySimFrame;

	public static bool SimulateFKeyHeld = false;

	public static bool SimulateFKeyDown = false;

	public static bool SimulateFKeyUp = false;

	public bool farmRocks = true;

	public bool farmOres = true;

	public bool farmTrees = true;

	public bool farmRareTrees = true;

	public bool farmAppleTrees = true;

	public bool farmOrangeTrees = true;

	public Dictionary<int, float> rockCooldowns = new Dictionary<int, float>();

	public Dictionary<int, float> rockHideUntil = new Dictionary<int, float>();

	public float rockCooldownDuration = 300f;

	public Dictionary<int, float> oreCooldowns = new Dictionary<int, float>();

	public Dictionary<int, float> oreHideUntil = new Dictionary<int, float>();

	public float oreCooldownDuration = 300f;

	public Dictionary<int, float> treeCooldowns = new Dictionary<int, float>();

	public Dictionary<int, float> treeHideUntil = new Dictionary<int, float>();

	public float treeCooldownDuration = 300f;

	public Dictionary<int, float> rareTreeCooldowns = new Dictionary<int, float>();

	public Dictionary<int, float> rareTreeHideUntil = new Dictionary<int, float>();

	public float rareTreeCooldownDuration = 600f;

	public Dictionary<int, float> appleTreeCooldowns = new Dictionary<int, float>();

	public Dictionary<int, float> appleTreeHideUntil = new Dictionary<int, float>();

	public float appleTreeCooldownDuration = 300f;

	public Dictionary<int, float> orangeTreeCooldowns = new Dictionary<int, float>();

	public Dictionary<int, float> orangeTreeHideUntil = new Dictionary<int, float>();

	public float orangeTreeCooldownDuration = 300f;

	public static List<string> bulkDiscoveredItems = new List<string>();

	public static Dictionary<string, List<Transform>> bulkSlotCache = new Dictionary<string, List<Transform>>();

	private string bulkSelectedID = "";

	private Vector2 bulkScrollPos = Vector2.zero;

	private bool showMeteoriteESP;

	private List<GameObject> meteorList = new List<GameObject>();

	private float lastMeteorScanTime;

	private const float METEOR_SCAN_INTERVAL = 1f;

	private bool isRepairing;

	private int repairStep;

	private float stepTimer;

	private int scrollAttempts;

	private bool toolDurabilityDepleted;

	private bool isAutoRepairRunning;

	private int autoRepairUseCount;

	private float autoRepairWaitTimer;

	private bool autoRepairWaiting;

	private bool autoRepairOnDurability;

	private bool farmPausedBySystem;

	private bool noThrowRecoveryActive;

	private bool noThrowPositionDetected;

	private bool noThrowWaitingToRetry;

	private bool toolDurabilityWasActive;

	private bool noThrowPositionWasActive;

	private float bottomDialogClickTimer;

	private float noThrowRecoveryStartTime;

	private int noThrowRecoveryKeyIndex = -1;

	private float noThrowRetryTime;

	private bool resourceFarmPausedByRepair;

	private bool standaloneAutoEatEnabled;

	private bool isEating;

	private int eatStep;

	private float eatStepTimer;

	private int eatScrollAttempts;

	private int currentFoodIndex;

	private List<string> selectedFoods = new List<string>();

	private bool showOutOfFoodPopup;

	private float outOfFoodPopupTimer;

	private bool showFoodDropdown;

	private Vector2 foodDropdownScroll = Vector2.zero;

	private bool foodRescanPending;

	private float foodRescanTime;

	private bool eatStartedWithFarmActive;

	private float savedGameSpeed = 5f;

	private int currentEnergy = -1;

	private int maxEnergy = -1;

	private int eatEnergyThreshold = 20;

	private float lastEnergyCheckTime;

	private const float ENERGY_CHECK_INTERVAL = 1f;

	private const string ENERGY_TEXT_PATH = "GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation/top_left_layout@go/energy_bar@go@w/root/energy_progress@go/energy_more@slider/energy_progress@txt";

	private GameObject cachedEnergyTextObj;

	public static List<string> discoveredItems = new List<string>();

	public static Dictionary<string, List<Transform>> slotCache = new Dictionary<string, List<Transform>>();

	public int currentResourceMarkerIndex;

	private bool hasResourceStartPosition;

	private Vector3 resourceStartPosition;

	private bool isResourceReturningToStart;

	public HashSet<int> visitedResourceMarkerIndices = new HashSet<int>();

	public List<Vector3> resourceMarkerPositions = new List<Vector3>();

	private bool resourceMarkersNeedShuffle = true;

	private int lastResourceMarkerCount;

	private Random instanceRng = new Random();

	public KeyCode autoResourceFarmHotkey = (KeyCode)290;

	public bool isListeningForResourceFarmHotkey;

	private static readonly Vector3[] RockPositions = (Vector3[])(object)new Vector3[20]
	{
		new Vector3(-31.7f, 20.1f, 115.2f),
		new Vector3(-10.3f, 21.4f, 107.6f),
		new Vector3(15.3f, 21.5f, 102.1f),
		new Vector3(47.9f, 21f, 96.7f),
		new Vector3(66.9f, 21.8f, 91.5f),
		new Vector3(66.7f, 20.5f, 138.9f),
		new Vector3(16.4f, 21.4f, 146.2f),
		new Vector3(-47.1f, 20f, 166.1f),
		new Vector3(-83.9f, 20.4f, 120.6f),
		new Vector3(-92f, 20.8f, 115.4f),
		new Vector3(-130.2f, 22.4f, 41.2f),
		new Vector3(-177f, 21.4f, 47.4f),
		new Vector3(-123.9f, 21.8f, -2f),
		new Vector3(-125.6f, 20f, -17.9f),
		new Vector3(-119.1f, 19.9f, -45.2f),
		new Vector3(-109.2f, 19.1f, -64f),
		new Vector3(-95.9f, 20f, -79.4f),
		new Vector3(95.9f, 23.4f, 70.6f),
		new Vector3(142.1f, 23f, 66f),
		new Vector3(97.4f, 22.7f, 50.6f)
	};

	private static readonly Vector3[] OrePositions = (Vector3[])(object)new Vector3[20]
	{
		new Vector3(-152.3f, 21f, -86.1f),
		new Vector3(-131.3f, 19.2f, -70.4f),
		new Vector3(-169.3f, 19.9f, -34.2f),
		new Vector3(-145.2f, 20.2f, -16.8f),
		new Vector3(-175f, 20.4f, 6.4f),
		new Vector3(-144.1f, 20.7f, 28f),
		new Vector3(-178.4f, 21.4f, 66.3f),
		new Vector3(-98.6f, 20.3f, 171f),
		new Vector3(-74.1f, 20.1f, 149.6f),
		new Vector3(-26.9f, 20f, 161.5f),
		new Vector3(-22.6f, 20.1f, 131.4f),
		new Vector3(21.2f, 21.6f, 146.2f),
		new Vector3(35.3f, 21.2f, 127.2f),
		new Vector3(80.8f, 20.5f, 135.8f),
		new Vector3(141.5f, 23.1f, 78.5f),
		new Vector3(142f, 23.2f, 27.8f),
		new Vector3(130.8f, 21.6f, -6.6f),
		new Vector3(141.6f, 21.9f, -37.9f),
		new Vector3(110.5f, 20.9f, -63.4f),
		new Vector3(115.4f, 20.6f, -106.7f)
	};

	private static readonly Vector3[] TreePositions = (Vector3[])(object)new Vector3[17]
	{
		new Vector3(139.7f, 21.7f, -44.3f),
		new Vector3(144.5f, 22.2f, -42.1f),
		new Vector3(145.2f, 22.3f, -44.1f),
		new Vector3(141.8f, 21.8f, -49.3f),
		new Vector3(152.2f, 21.2f, -50f),
		new Vector3(156.8f, 21f, -38.4f),
		new Vector3(161.7f, 21f, -35.7f),
		new Vector3(160.8f, 21.1f, -32.6f),
		new Vector3(178.4f, 21.7f, -6.1f),
		new Vector3(183.2f, 22.5f, -13.3f),
		new Vector3(198.2f, 17.5f, -23.4f),
		new Vector3(200.2f, 17.3f, -22f),
		new Vector3(198.9f, 17.6f, -17.1f),
		new Vector3(171.6f, 21.3f, 6.5f),
		new Vector3(183.9f, 24.2f, 16f),
		new Vector3(190.4f, 24.1f, 22.4f),
		new Vector3(190.4f, 25.9f, 30.1f)
	};

	private static readonly Vector3[] RareTreePositions = (Vector3[])(object)new Vector3[5]
	{
		new Vector3(-91.5f, 20.4f, -83.1f),
		new Vector3(-64.1f, 20.4f, -68.5f),
		new Vector3(-123.1f, 27.3f, 100.8f),
		new Vector3(56f, 23.7f, -70.4f),
		new Vector3(-106.8f, 25.4f, 60.7f)
	};

	private static readonly Vector3[] AppleTreePositions = (Vector3[])(object)new Vector3[16]
	{
		new Vector3(141.7f, 22.9f, 74.7f),
		new Vector3(113.1f, 22.9f, 40.1f),
		new Vector3(141.4f, 22.9f, 18f),
		new Vector3(106f, 22.9f, 0.9f),
		new Vector3(105.5f, 21.5f, -14.9f),
		new Vector3(92.8f, 21.8f, -20.3f),
		new Vector3(131.1f, 21.4f, -41.9f),
		new Vector3(92.4f, 21.7f, -44.3f),
		new Vector3(109.2f, 21.4f, -52.8f),
		new Vector3(95.1f, 20.6f, -85.7f),
		new Vector3(73.2f, 20.6f, -78f),
		new Vector3(75.1f, 20.6f, -90.3f),
		new Vector3(18.3f, 21.6f, 146.7f),
		new Vector3(36.3f, 20.6f, 115.9f),
		new Vector3(43.7f, 20.5f, 98.5f),
		new Vector3(67.2f, 20.9f, 94.4f)
	};

	private static readonly Vector3[] OrangeTreePositions = (Vector3[])(object)new Vector3[16]
	{
		new Vector3(-107.4f, 19.1f, -67f),
		new Vector3(-139.3f, 19.4f, -105.9f),
		new Vector3(-159.4f, 20.2f, -64.3f),
		new Vector3(-120.4f, 20.2f, -29.9f),
		new Vector3(-123.6f, 20.2f, -22.8f),
		new Vector3(-125.4f, 21.4f, -8.9f),
		new Vector3(-121.1f, 22.2f, -6.1f),
		new Vector3(-174f, 20.4f, 9.2f),
		new Vector3(-155.7f, 20.8f, 30.5f),
		new Vector3(-127.4f, 23f, 40.5f),
		new Vector3(-131.6f, 22f, 69.8f),
		new Vector3(-131.2f, 22.3f, 76.4f),
		new Vector3(-95.8f, 20.6f, 118.4f),
		new Vector3(-81.6f, 20.7f, 118.4f),
		new Vector3(-67.1f, 20.4f, 139.4f),
		new Vector3(-32.8f, 20.2f, 160.3f)
	};

	private bool isHoldingPosition;

	private Vector3 holdTargetPos;

	private float holdStartTime;

	private float holdDuration = 2f;

	private GameObject heldPlayer;

	public static bool OverridePlayerPosition = false;

	public static Vector3 OverridePosition;

	private int teleportFramesRemaining;

	private Camera heldCamera;

	private Vector3 holdCameraOffset;

	private Quaternion holdCameraRotation;

	private Vector3 customWaypoint;

	private bool hasCustomWaypoint;

	private bool showNpcMenu;

	private Vector2 npcScrollPos;

	private Texture2D whiteTexture;

	private GUIStyle emptyWindowStyle;

	private Rect windowRect = new Rect(90f, 70f, 960f, 580f);

	private const float SIDEBAR_WIDTH = 250f;

	private const float HEADER_HEIGHT = 56f;

	private const float TAB_HEADER_HEIGHT = 58f;

	private readonly (int, string, string)[] menuTabs = new(int, string, string)[12]
	{
		(0, "Automation", "AF"),
		(9, "Auto Cook", "CK"),
		(7, "Resource", "RS"),
		(8, "Fishing", "FS"),
		(6, "Build", "BD"),
		(2, "Teleport", "TP"),
		(1, "ESP", "ES"),
		(4, "Bubble", "BB"),
		(5, "Snow", "SN"),
		(3, "Keybinds", "KB"),
		(10, "Bulk", "BK"),
		(11, "Auto Draw", "AD")
	};

	private Dictionary<int, Vector2> scrollPositions = new Dictionary<int, Vector2>();

	private Dictionary<int, float> lastContentHeights = new Dictionary<int, float>();

	private Vector2 sidebarScrollPos = Vector2.zero;

	private const float LAUNCHER_X = 10f;

	private const float LAUNCHER_Y = 10f;

	private const float LAUNCHER_W = 256f;

	private const float LAUNCHER_H = 34f;

	private bool showPersistentLauncher = true;

	private readonly Dictionary<string, Texture2D> iconTextureCache = new Dictionary<string, Texture2D>();

	private readonly Dictionary<string, string> iconResourceNames;

	private readonly Dictionary<BaseInputModule, bool> eventInputModuleStates;

	private bool gameUiInputBlocked;

	private bool menuInputCapture;

	private bool prevEventSystemNavigation;

	private GUIStyle cachedVScrollbarStyle;

	private GUIStyle cachedVScrollbarThumbStyle;

	private GUIStyle cachedHSliderStyle;

	private GUIStyle cachedHSliderThumbStyle;

	private GUIStyle cachedStatusBadgeStyle;

	private GUIStyle cachedSliderValueStyle;

	private GUIStyle cachedButtonLabelStyle;

	private GUIStyle cachedToggleLabelStyle;

	private GUIStyle cachedHeaderTitleStyle;

	private GUIStyle cachedHeaderSubtitleStyle;

	private GUIStyle cachedHeaderChipStyle;

	private GUIStyle cachedHeaderCloseStyle;

	private GUIStyle cachedSidebarLabelStyle;

	private GUIStyle cachedTabTitleStyle;

	private GUIStyle cachedTabDescStyle;

	private GUIStyle cachedLauncherTitleStyle;

	private static Dictionary<string, Texture2D> _roundedTexCache = new Dictionary<string, Texture2D>();

	private List<NpcInfo> npcList;

	private const float RESPAWN_TIME = 125f;

	private Dictionary<int, float> blueberryCooldowns;

	private Dictionary<int, float> raspberryCooldowns;

	private Dictionary<int, float> blackTruffleCooldowns;

	private Dictionary<int, float> buttonMushroomCooldowns;

	private Dictionary<int, float> oysterMushroomCooldowns;

	private Dictionary<int, float> shiitakeCooldowns;

	private Dictionary<int, float> pennyBunCooldowns;

	private int selectedMushroomType;

	private readonly string[] mushroomTypeNames;

	private bool showMushroomDropdown;

	private readonly Vector3[] blueberryPositions;

	private readonly Vector3[] raspberryPositions;

	private readonly Vector3[] blackTrufflePositions;

	private readonly Vector3[] buttonMushroomPositions;

	private readonly Vector3[] oysterMushroomPositions;

	private readonly Vector3[] shiitakePositions;

	private readonly Vector3[] pennyBunPositions;

	private readonly Vector3[] mushroomPositions;

	private Vector3 lastTargetPos;

	private static readonly Vector3[] noThrowMoveOffsets = (Vector3[])(object)new Vector3[4]
	{
		new Vector3(2f, 0f, 0f),
		new Vector3(0f, 0f, -2f),
		new Vector3(-2f, 0f, 0f),
		new Vector3(0f, 0f, 2f)
	};

	private static bool _buildPatchApplied = false;

	private static float _nextBuildPatchRetryAt = 0f;

	public override void OnApplicationLateStart()
	{
		Instance = this;
	}

	public static void SetSessionKey(string key)
	{
		_sessionKey = key;
		_launcherPid = ParseLauncherPidFromSessionKey(key);
		_launcherShutdownTriggered = false;
		if (!string.IsNullOrEmpty(key) && key.StartsWith("Heartopia"))
		{
			_isValidSession = true;
			MelonLogger.Msg("Session Verified.");
			if (_launcherPid > 0)
			{
				MelonLogger.Msg($"Launcher PID bound: {_launcherPid}");
			}
		}
		else
		{
			_isValidSession = false;
			MelonLogger.Error("Invalid Session Key!");
		}
	}

	private static int ParseLauncherPidFromSessionKey(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return -1;
		}
		int num = key.IndexOf("|LPID=", 5);
		if (num < 0)
		{
			return -1;
		}
		num += "|LPID=".Length;
		int i;
		for (i = num; i < key.Length && char.IsDigit(key[i]); i++)
		{
		}
		if (i <= num)
		{
			return -1;
		}
		if (int.TryParse(key.Substring(num, i - num), out var result) && result > 0)
		{
			return result;
		}
		return -1;
	}

	private static void EnforceLauncherAlive()
	{
		if (_launcherPid <= 0 || _launcherShutdownTriggered || Time.unscaledTime < _nextLauncherAliveCheckAt)
		{
			return;
		}
		_nextLauncherAliveCheckAt = Time.unscaledTime + 1f;
		try
		{
			Process processById = Process.GetProcessById(_launcherPid);
			if (processById == null || processById.HasExited)
			{
				_launcherShutdownTriggered = true;
				MelonLogger.Error("[Security] Launcher exited. Closing game process.");
				Application.Quit();
				Process.GetCurrentProcess().Kill();
			}
		}
		catch
		{
			_launcherShutdownTriggered = true;
			MelonLogger.Error("[Security] Launcher not found. Closing game process.");
			Application.Quit();
			Process.GetCurrentProcess().Kill();
		}
	}

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool PostMessageA(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern IntPtr GetForegroundWindow();

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

	private Rect GetLauncherRect()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return new Rect(10f, 10f, 256f, 34f);
	}

	private string GetTabLabel(int tabId)
	{
		(int, string, string)[] array = menuTabs;
		for (int i = 0; i < array.Length; i++)
		{
			(int, string, string) tuple = array[i];
			if (tuple.Item1 == tabId)
			{
				return tuple.Item2;
			}
		}
		return "Module";
	}

	private string GetTabIcon(int tabId)
	{
		(int, string, string)[] array = menuTabs;
		for (int i = 0; i < array.Length; i++)
		{
			(int, string, string) tuple = array[i];
			if (tuple.Item1 == tabId)
			{
				return tuple.Item3;
			}
		}
		return "MD";
	}

	private static Color ColorWithAlpha(Color c, float a)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		return new Color(c.r, c.g, c.b, a);
	}

	private Texture2D GetIconTexture(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			key = "MD";
		}
		string key2 = "icon_" + key;
		if (iconTextureCache.TryGetValue(key2, out var value) && (Object)(object)value != (Object)null)
		{
			return value;
		}
		Texture2D val = LoadEmbeddedIconTexture(key);
		if ((Object)(object)val == (Object)null)
		{
			val = BuildIconTexture(key, 72);
		}
		iconTextureCache[key2] = val;
		return val;
	}

	private Texture2D LoadEmbeddedIconTexture(string key)
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		string text = ResolveIconResourceName(key);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		string key2 = "res_" + text;
		if (iconTextureCache.TryGetValue(key2, out var value) && (Object)(object)value != (Object)null)
		{
			return value;
		}
		Texture2D val = null;
		try
		{
			using Stream stream = typeof(HeartopiaComplete).Assembly.GetManifestResourceStream(text);
			if (stream == null)
			{
				return null;
			}
			byte[] array = new byte[stream.Length];
			int num;
			for (int i = 0; i < array.Length; i += num)
			{
				num = stream.Read(array, i, array.Length - i);
				if (num <= 0)
				{
					break;
				}
			}
			val = new Texture2D(2, 2, (DefaultFormat)4, (TextureCreationFlags)0);
			((Texture)val).filterMode = (FilterMode)1;
			((Texture)val).wrapMode = (TextureWrapMode)1;
			if (!ImageConversion.LoadImage(val, Il2CppStructArray<byte>.op_Implicit(array)))
			{
				val = null;
			}
		}
		catch
		{
			val = null;
		}
		if ((Object)(object)val != (Object)null)
		{
			iconTextureCache[key2] = val;
		}
		return val;
	}

	private string ResolveIconResourceName(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			key = "MD";
		}
		if (!iconResourceNames.TryGetValue(key, out var value))
		{
			if (!iconResourceNames.TryGetValue("MD", out value))
			{
				return null;
			}
			key = "MD";
		}
		Assembly assembly = typeof(HeartopiaComplete).Assembly;
		if (assembly.GetManifestResourceInfo(value) != null)
		{
			return value;
		}
		string value2 = ".Assets.Icons." + key + ".png";
		string[] manifestResourceNames = assembly.GetManifestResourceNames();
		foreach (string text in manifestResourceNames)
		{
			if (text.EndsWith(value2, StringComparison.OrdinalIgnoreCase))
			{
				return text;
			}
		}
		if (!string.Equals(key, "MD", StringComparison.Ordinal))
		{
			return ResolveIconResourceName("MD");
		}
		return null;
	}

	private Texture2D BuildIconTexture(string key, int size)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1184: Unknown result type (might be due to invalid IL or missing references)
		//IL_119f: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0718: Unknown result type (might be due to invalid IL or missing references)
		//IL_0753: Unknown result type (might be due to invalid IL or missing references)
		//IL_078e: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0804: Unknown result type (might be due to invalid IL or missing references)
		//IL_083f: Unknown result type (might be due to invalid IL or missing references)
		//IL_089e: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0914: Unknown result type (might be due to invalid IL or missing references)
		//IL_094f: Unknown result type (might be due to invalid IL or missing references)
		//IL_098a: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_050d: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_058f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0605: Unknown result type (might be due to invalid IL or missing references)
		//IL_0640: Unknown result type (might be due to invalid IL or missing references)
		//IL_067b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d83: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f04: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_10eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1126: Unknown result type (might be due to invalid IL or missing references)
		//IL_1161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f59: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f88: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1029: Unknown result type (might be due to invalid IL or missing references)
		//IL_1058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c04: Unknown result type (might be due to invalid IL or missing references)
		__c__DisplayClass267_0 A_ = default(__c__DisplayClass267_0);
		A_.size = size;
		Texture2D val = new Texture2D((int)A_.size, (int)A_.size, (DefaultFormat)4, (TextureCreationFlags)0);
		((Texture)val).filterMode = (FilterMode)1;
		((Texture)val).wrapMode = (TextureWrapMode)1;
		A_.pixels = (Color[])(object)new Color[(int)(A_.size * A_.size)];
		for (int i = 0; i < A_.pixels.Length; i++)
		{
			A_.pixels[i] = Color.clear;
		}
		A_.scale = A_.size / 24f;
		Color c = default(Color);
		((Color)(ref c))._002Ector(0.96f, 0.94f, 1f, 1f);
		Color c2 = default(Color);
		((Color)(ref c2))._002Ector(0.7f, 0.52f, 1f, 1f);
		int num = __BuildIconTexture__g__S(12f, out A_);
		int num2 = __BuildIconTexture__g__S(12f, out A_);
		int thickness = Mathf.Max(1, __BuildIconTexture__g__S(1f, out A_));
		int thickness2 = Mathf.Max(1, __BuildIconTexture__g__S(2f, out A_));
		if (key != null)
		{
			int length = key.Length;
			if (length == 2)
			{
				switch (key[0])
				{
				case 'A':
					break;
				case 'B':
					goto IL_039f;
				case 'C':
					goto IL_0690;
				case 'E':
					goto IL_0859;
				case 'F':
					goto IL_0a36;
				case 'K':
					goto IL_0b5e;
				case 'O':
					goto IL_0c71;
				case 'R':
					goto IL_0d03;
				case 'S':
					goto IL_0e0e;
				case 'T':
					goto IL_106b;
				default:
					goto IL_1174;
				}
				if (key == "AF")
				{
					__BuildIconTexture__g__CircleStroke(num, num2, __BuildIconTexture__g__S(7f, out A_), c, thickness, out A_);
					__BuildIconTexture__g__FillCircle(num, num2, __BuildIconTexture__g__S(3f, out A_), ColorWithAlpha(c2, 0.85f), out A_);
					for (int j = 0; j < 8; j++)
					{
						float num3 = (float)j * Mathf.PI / 4f;
						int x = Mathf.RoundToInt((float)num + Mathf.Cos(num3) * (float)__BuildIconTexture__g__S(7f, out A_));
						int y = Mathf.RoundToInt((float)num2 + Mathf.Sin(num3) * (float)__BuildIconTexture__g__S(7f, out A_));
						int x2 = Mathf.RoundToInt((float)num + Mathf.Cos(num3) * (float)__BuildIconTexture__g__S(10f, out A_));
						int y2 = Mathf.RoundToInt((float)num2 + Mathf.Sin(num3) * (float)__BuildIconTexture__g__S(10f, out A_));
						__BuildIconTexture__g__Line(x, y, x2, y2, c, thickness, out A_);
					}
				}
				else
				{
					if (!(key == "AD"))
					{
						goto IL_1174;
					}
					__BuildIconTexture__g__Line(__BuildIconTexture__g__S(6f, out A_), __BuildIconTexture__g__S(18f, out A_), __BuildIconTexture__g__S(17f, out A_), __BuildIconTexture__g__S(7f, out A_), c2, thickness2, out A_);
					__BuildIconTexture__g__Line(__BuildIconTexture__g__S(5f, out A_), __BuildIconTexture__g__S(19f, out A_), __BuildIconTexture__g__S(7f, out A_), __BuildIconTexture__g__S(17f, out A_), c, thickness2, out A_);
					__BuildIconTexture__g__Line(__BuildIconTexture__g__S(16f, out A_), __BuildIconTexture__g__S(8f, out A_), __BuildIconTexture__g__S(19f, out A_), __BuildIconTexture__g__S(5f, out A_), c, thickness2, out A_);
					__BuildIconTexture__g__Line(__BuildIconTexture__g__S(13f, out A_), __BuildIconTexture__g__S(10f, out A_), __BuildIconTexture__g__S(15f, out A_), __BuildIconTexture__g__S(8f, out A_), c, thickness, out A_);
				}
				goto IL_11a8;
			}
		}
		goto IL_1174;
		IL_04b9:
		__BuildIconTexture__g__CircleStroke(__BuildIconTexture__g__S(8f, out A_), __BuildIconTexture__g__S(10f, out A_), __BuildIconTexture__g__S(4f, out A_), c, thickness, out A_);
		__BuildIconTexture__g__CircleStroke(__BuildIconTexture__g__S(15f, out A_), __BuildIconTexture__g__S(14f, out A_), __BuildIconTexture__g__S(5f, out A_), c2, thickness, out A_);
		__BuildIconTexture__g__FillCircle(__BuildIconTexture__g__S(18f, out A_), __BuildIconTexture__g__S(6f, out A_), __BuildIconTexture__g__S(1f, out A_), c, out A_);
		goto IL_11a8;
		IL_106b:
		if (key == "TP")
		{
			__BuildIconTexture__g__Line(__BuildIconTexture__g__S(5f, out A_), __BuildIconTexture__g__S(12f, out A_), __BuildIconTexture__g__S(17f, out A_), __BuildIconTexture__g__S(12f, out A_), c, thickness2, out A_);
			__BuildIconTexture__g__Line(__BuildIconTexture__g__S(13f, out A_), __BuildIconTexture__g__S(8f, out A_), __BuildIconTexture__g__S(18f, out A_), __BuildIconTexture__g__S(12f, out A_), c2, thickness2, out A_);
			__BuildIconTexture__g__Line(__BuildIconTexture__g__S(13f, out A_), __BuildIconTexture__g__S(16f, out A_), __BuildIconTexture__g__S(18f, out A_), __BuildIconTexture__g__S(12f, out A_), c2, thickness2, out A_);
			__BuildIconTexture__g__Line(__BuildIconTexture__g__S(5f, out A_), __BuildIconTexture__g__S(8f, out A_), __BuildIconTexture__g__S(5f, out A_), __BuildIconTexture__g__S(16f, out A_), c2, thickness, out A_);
			goto IL_11a8;
		}
		goto IL_1174;
		IL_055e:
		__BuildIconTexture__g__RectStroke(__BuildIconTexture__g__S(5f, out A_), __BuildIconTexture__g__S(5f, out A_), __BuildIconTexture__g__S(14f, out A_), __BuildIconTexture__g__S(14f, out A_), c, thickness, out A_);
		__BuildIconTexture__g__Line(__BuildIconTexture__g__S(9.7f, out A_), __BuildIconTexture__g__S(5f, out A_), __BuildIconTexture__g__S(9.7f, out A_), __BuildIconTexture__g__S(19f, out A_), c2, thickness, out A_);
		__BuildIconTexture__g__Line(__BuildIconTexture__g__S(14.3f, out A_), __BuildIconTexture__g__S(5f, out A_), __BuildIconTexture__g__S(14.3f, out A_), __BuildIconTexture__g__S(19f, out A_), c2, thickness, out A_);
		__BuildIconTexture__g__Line(__BuildIconTexture__g__S(5f, out A_), __BuildIconTexture__g__S(9.7f, out A_), __BuildIconTexture__g__S(19f, out A_), __BuildIconTexture__g__S(9.7f, out A_), c2, thickness, out A_);
		__BuildIconTexture__g__Line(__BuildIconTexture__g__S(5f, out A_), __BuildIconTexture__g__S(14.3f, out A_), __BuildIconTexture__g__S(19f, out A_), __BuildIconTexture__g__S(14.3f, out A_), c2, thickness, out A_);
		goto IL_11a8;
		IL_0690:
		if (key == "CK")
		{
			__BuildIconTexture__g__FillRect(__BuildIconTexture__g__S(7f, out A_), __BuildIconTexture__g__S(9f, out A_), __BuildIconTexture__g__S(8f, out A_), __BuildIconTexture__g__S(5f, out A_), ColorWithAlpha(c2, 0.45f), out A_);
			__BuildIconTexture__g__RectStroke(__BuildIconTexture__g__S(6f, out A_), __BuildIconTexture__g__S(8f, out A_), __BuildIconTexture__g__S(10f, out A_), __BuildIconTexture__g__S(7f, out A_), c, thickness, out A_);
			__BuildIconTexture__g__Line(__BuildIconTexture__g__S(16f, out A_), __BuildIconTexture__g__S(9f, out A_), __BuildIconTexture__g__S(19f, out A_), __BuildIconTexture__g__S(9f, out A_), c, thickness, out A_);
			__BuildIconTexture__g__Line(__BuildIconTexture__g__S(19f, out A_), __BuildIconTexture__g__S(9f, out A_), __BuildIconTexture__g__S(19f, out A_), __BuildIconTexture__g__S(12f, out A_), c, thickness, out A_);
			__BuildIconTexture__g__Line(__BuildIconTexture__g__S(19f, out A_), __BuildIconTexture__g__S(12f, out A_), __BuildIconTexture__g__S(16f, out A_), __BuildIconTexture__g__S(12f, out A_), c, thickness, out A_);
			__BuildIconTexture__g__Line(__BuildIconTexture__g__S(5f, out A_), __BuildIconTexture__g__S(16f, out A_), __BuildIconTexture__g__S(19f, out A_), __BuildIconTexture__g__S(16f, out A_), c, thickness, out A_);
			__BuildIconTexture__g__Line(__BuildIconTexture__g__S(8f, out A_), __BuildIconTexture__g__S(17f, out A_), __BuildIconTexture__g__S(16f, out A_), __BuildIconTexture__g__S(17f, out A_), c2, thickness, out A_);
			goto IL_11a8;
		}
		goto IL_1174;
		IL_0e0e:
		if (key == "SN")
		{
			__BuildIconTexture__g__Line(__BuildIconTexture__g__S(12f, out A_), __BuildIconTexture__g__S(5f, out A_), __BuildIconTexture__g__S(12f, out A_), __BuildIconTexture__g__S(19f, out A_), c, thickness, out A_);
			__BuildIconTexture__g__Line(__BuildIconTexture__g__S(5f, out A_), __BuildIconTexture__g__S(12f, out A_), __BuildIconTexture__g__S(19f, out A_), __BuildIconTexture__g__S(12f, out A_), c, thickness, out A_);
			__BuildIconTexture__g__Line(__BuildIconTexture__g__S(7f, out A_), __BuildIconTexture__g__S(7f, out A_), __BuildIconTexture__g__S(17f, out A_), __BuildIconTexture__g__S(17f, out A_), c2, thickness, out A_);
			__BuildIconTexture__g__Line(__BuildIconTexture__g__S(7f, out A_), __BuildIconTexture__g__S(17f, out A_), __BuildIconTexture__g__S(17f, out A_), __BuildIconTexture__g__S(7f, out A_), c2, thickness, out A_);
		}
		else
		{
			if (!(key == "ST"))
			{
				goto IL_1174;
			}
			__BuildIconTexture__g__Line(__BuildIconTexture__g__S(5f, out A_), __BuildIconTexture__g__S(8f, out A_), __BuildIconTexture__g__S(19f, out A_), __BuildIconTexture__g__S(8f, out A_), c, thickness, out A_);
			__BuildIconTexture__g__FillCircle(__BuildIconTexture__g__S(10f, out A_), __BuildIconTexture__g__S(8f, out A_), __BuildIconTexture__g__S(2f, out A_), c2, out A_);
			__BuildIconTexture__g__Line(__BuildIconTexture__g__S(5f, out A_), __BuildIconTexture__g__S(12f, out A_), __BuildIconTexture__g__S(19f, out A_), __BuildIconTexture__g__S(12f, out A_), c, thickness, out A_);
			__BuildIconTexture__g__FillCircle(__BuildIconTexture__g__S(15f, out A_), __BuildIconTexture__g__S(12f, out A_), __BuildIconTexture__g__S(2f, out A_), c2, out A_);
			__BuildIconTexture__g__Line(__BuildIconTexture__g__S(5f, out A_), __BuildIconTexture__g__S(16f, out A_), __BuildIconTexture__g__S(19f, out A_), __BuildIconTexture__g__S(16f, out A_), c, thickness, out A_);
			__BuildIconTexture__g__FillCircle(__BuildIconTexture__g__S(8f, out A_), __BuildIconTexture__g__S(16f, out A_), __BuildIconTexture__g__S(2f, out A_), c2, out A_);
		}
		goto IL_11a8;
		IL_0859:
		if (key == "ES")
		{
			__BuildIconTexture__g__Line(__BuildIconTexture__g__S(4f, out A_), __BuildIconTexture__g__S(12f, out A_), __BuildIconTexture__g__S(8f, out A_), __BuildIconTexture__g__S(8f, out A_), c, thickness, out A_);
			__BuildIconTexture__g__Line(__BuildIconTexture__g__S(8f, out A_), __BuildIconTexture__g__S(8f, out A_), __BuildIconTexture__g__S(16f, out A_), __BuildIconTexture__g__S(8f, out A_), c, thickness, out A_);
			__BuildIconTexture__g__Line(__BuildIconTexture__g__S(16f, out A_), __BuildIconTexture__g__S(8f, out A_), __BuildIconTexture__g__S(20f, out A_), __BuildIconTexture__g__S(12f, out A_), c, thickness, out A_);
			__BuildIconTexture__g__Line(__BuildIconTexture__g__S(20f, out A_), __BuildIconTexture__g__S(12f, out A_), __BuildIconTexture__g__S(16f, out A_), __BuildIconTexture__g__S(16f, out A_), c, thickness, out A_);
			__BuildIconTexture__g__Line(__BuildIconTexture__g__S(16f, out A_), __BuildIconTexture__g__S(16f, out A_), __BuildIconTexture__g__S(8f, out A_), __BuildIconTexture__g__S(16f, out A_), c, thickness, out A_);
			__BuildIconTexture__g__Line(__BuildIconTexture__g__S(8f, out A_), __BuildIconTexture__g__S(16f, out A_), __BuildIconTexture__g__S(4f, out A_), __BuildIconTexture__g__S(12f, out A_), c, thickness, out A_);
			__BuildIconTexture__g__CircleStroke(__BuildIconTexture__g__S(12f, out A_), __BuildIconTexture__g__S(12f, out A_), __BuildIconTexture__g__S(3f, out A_), c2, thickness, out A_);
			__BuildIconTexture__g__FillCircle(__BuildIconTexture__g__S(12f, out A_), __BuildIconTexture__g__S(12f, out A_), __BuildIconTexture__g__S(1f, out A_), c, out A_);
			goto IL_11a8;
		}
		goto IL_1174;
		IL_0a36:
		if (key == "FS")
		{
			__BuildIconTexture__g__FillCircle(__BuildIconTexture__g__S(11f, out A_), __BuildIconTexture__g__S(12f, out A_), __BuildIconTexture__g__S(5f, out A_), ColorWithAlpha(c2, 0.45f), out A_);
			__BuildIconTexture__g__CircleStroke(__BuildIconTexture__g__S(11f, out A_), __BuildIconTexture__g__S(12f, out A_), __BuildIconTexture__g__S(5f, out A_), c, thickness, out A_);
			__BuildIconTexture__g__Line(__BuildIconTexture__g__S(15f, out A_), __BuildIconTexture__g__S(12f, out A_), __BuildIconTexture__g__S(20f, out A_), __BuildIconTexture__g__S(9f, out A_), c, thickness2, out A_);
			__BuildIconTexture__g__Line(__BuildIconTexture__g__S(15f, out A_), __BuildIconTexture__g__S(12f, out A_), __BuildIconTexture__g__S(20f, out A_), __BuildIconTexture__g__S(15f, out A_), c, thickness2, out A_);
			__BuildIconTexture__g__FillCircle(__BuildIconTexture__g__S(9f, out A_), __BuildIconTexture__g__S(12f, out A_), __BuildIconTexture__g__S(1.2f, out A_), c, out A_);
			goto IL_11a8;
		}
		goto IL_1174;
		IL_0b5e:
		if (key == "KB")
		{
			__BuildIconTexture__g__RectStroke(__BuildIconTexture__g__S(4f, out A_), __BuildIconTexture__g__S(8f, out A_), __BuildIconTexture__g__S(16f, out A_), __BuildIconTexture__g__S(10f, out A_), c, thickness, out A_);
			for (int k = 0; k < 2; k++)
			{
				for (int l = 0; l < 5; l++)
				{
					__BuildIconTexture__g__FillRect(__BuildIconTexture__g__S(6f + (float)l * 3f, out A_), __BuildIconTexture__g__S(10f + (float)k * 3f, out A_), __BuildIconTexture__g__S(2f, out A_), __BuildIconTexture__g__S(2f, out A_), ColorWithAlpha(c2, 0.7f), out A_);
				}
			}
			goto IL_11a8;
		}
		goto IL_1174;
		IL_1174:
		__BuildIconTexture__g__CircleStroke(num, num2, __BuildIconTexture__g__S(7f, out A_), c, thickness, out A_);
		__BuildIconTexture__g__FillCircle(num, num2, __BuildIconTexture__g__S(2f, out A_), c2, out A_);
		goto IL_11a8;
		IL_0d03:
		if (key == "RS")
		{
			__BuildIconTexture__g__Line(__BuildIconTexture__g__S(6f, out A_), __BuildIconTexture__g__S(8f, out A_), __BuildIconTexture__g__S(16f, out A_), __BuildIconTexture__g__S(18f, out A_), c2, thickness2, out A_);
			__BuildIconTexture__g__Line(__BuildIconTexture__g__S(4f, out A_), __BuildIconTexture__g__S(9f, out A_), __BuildIconTexture__g__S(15f, out A_), __BuildIconTexture__g__S(6f, out A_), c, thickness2, out A_);
			__BuildIconTexture__g__Line(__BuildIconTexture__g__S(15f, out A_), __BuildIconTexture__g__S(6f, out A_), __BuildIconTexture__g__S(20f, out A_), __BuildIconTexture__g__S(8f, out A_), c, thickness2, out A_);
			__BuildIconTexture__g__Line(__BuildIconTexture__g__S(15f, out A_), __BuildIconTexture__g__S(17f, out A_), __BuildIconTexture__g__S(19f, out A_), __BuildIconTexture__g__S(21f, out A_), c, thickness, out A_);
			goto IL_11a8;
		}
		goto IL_1174;
		IL_11a8:
		val.SetPixels(Il2CppStructArray<Color>.op_Implicit(A_.pixels));
		val.Apply();
		return val;
		IL_039f:
		switch (key)
		{
		case "BD":
			break;
		case "BB":
			goto IL_04b9;
		case "BK":
			goto IL_055e;
		default:
			goto IL_1174;
		}
		__BuildIconTexture__g__RectStroke(__BuildIconTexture__g__S(6f, out A_), __BuildIconTexture__g__S(6f, out A_), __BuildIconTexture__g__S(12f, out A_), __BuildIconTexture__g__S(12f, out A_), c, thickness, out A_);
		__BuildIconTexture__g__Line(__BuildIconTexture__g__S(6f, out A_), __BuildIconTexture__g__S(12f, out A_), __BuildIconTexture__g__S(12f, out A_), __BuildIconTexture__g__S(16f, out A_), c2, thickness, out A_);
		__BuildIconTexture__g__Line(__BuildIconTexture__g__S(18f, out A_), __BuildIconTexture__g__S(12f, out A_), __BuildIconTexture__g__S(12f, out A_), __BuildIconTexture__g__S(16f, out A_), c2, thickness, out A_);
		__BuildIconTexture__g__Line(__BuildIconTexture__g__S(12f, out A_), __BuildIconTexture__g__S(6f, out A_), __BuildIconTexture__g__S(12f, out A_), __BuildIconTexture__g__S(16f, out A_), c, thickness, out A_);
		goto IL_11a8;
		IL_0c71:
		if (key == "OK")
		{
			__BuildIconTexture__g__Line(__BuildIconTexture__g__S(6f, out A_), __BuildIconTexture__g__S(12f, out A_), __BuildIconTexture__g__S(10f, out A_), __BuildIconTexture__g__S(16f, out A_), c2, thickness2, out A_);
			__BuildIconTexture__g__Line(__BuildIconTexture__g__S(10f, out A_), __BuildIconTexture__g__S(16f, out A_), __BuildIconTexture__g__S(18f, out A_), __BuildIconTexture__g__S(8f, out A_), c, thickness2, out A_);
			goto IL_11a8;
		}
		goto IL_1174;
	}

	private void DrawIcon(Rect rect, string iconKey, float alpha = 1f)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		Texture2D iconTexture = GetIconTexture(iconKey);
		if (!((Object)(object)iconTexture == (Object)null))
		{
			Color color = GUI.color;
			GUI.color = new Color(1f, 1f, 1f, alpha);
			GUI.DrawTexture(rect, (Texture)(object)iconTexture, (ScaleMode)2, true);
			GUI.color = color;
		}
	}

	private void SetGameUiInputBlocked(bool blocked)
	{
		if (blocked == gameUiInputBlocked)
		{
			return;
		}
		gameUiInputBlocked = blocked;
		EventSystem current = EventSystem.current;
		if ((Object)(object)current == (Object)null)
		{
			if (!blocked)
			{
				eventInputModuleStates.Clear();
			}
			return;
		}
		if (blocked)
		{
			eventInputModuleStates.Clear();
			prevEventSystemNavigation = current.sendNavigationEvents;
			current.sendNavigationEvents = false;
			foreach (BaseInputModule component in ((Component)current).GetComponents<BaseInputModule>())
			{
				if (!((Object)(object)component == (Object)null))
				{
					eventInputModuleStates[component] = ((Behaviour)component).enabled;
					((Behaviour)component).enabled = false;
				}
			}
			current.SetSelectedGameObject((GameObject)null);
			return;
		}
		current.sendNavigationEvents = prevEventSystemNavigation;
		foreach (KeyValuePair<BaseInputModule, bool> eventInputModuleState in eventInputModuleStates)
		{
			if ((Object)(object)eventInputModuleState.Key != (Object)null)
			{
				((Behaviour)eventInputModuleState.Key).enabled = eventInputModuleState.Value;
			}
		}
		eventInputModuleStates.Clear();
	}

	private void UpdateMenuInputBlockState()
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		Vector2 val = default(Vector2);
		((Vector2)(ref val))._002Ector(Input.mousePosition.x, (float)Screen.height - Input.mousePosition.y);
		bool flag = showMenu && ((Rect)(ref windowRect)).Contains(val);
		int num;
		if (showPersistentLauncher)
		{
			Rect launcherRect = GetLauncherRect();
			num = (((Rect)(ref launcherRect)).Contains(val) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool flag2 = (byte)num != 0;
		if (Input.GetMouseButtonDown(0) && (flag || flag2))
		{
			menuInputCapture = true;
		}
		if (Input.GetMouseButtonUp(0))
		{
			menuInputCapture = false;
		}
		bool flag3 = showMenu || flag2 || menuInputCapture;
		SetGameUiInputBlocked(flag3);
	}

	private void BeginScrollableArea(int tabIndex, float width, float height)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		if (!scrollPositions.ContainsKey(tabIndex))
		{
			scrollPositions[tabIndex] = Vector2.zero;
		}
		if (!lastContentHeights.ContainsKey(tabIndex))
		{
			lastContentHeights[tabIndex] = height;
		}
		float num = Mathf.Max(lastContentHeights[tabIndex], height);
		Rect val = default(Rect);
		((Rect)(ref val))._002Ector(0f, 0f, width, height);
		Rect val2 = default(Rect);
		((Rect)(ref val2))._002Ector(0f, 0f, width - 20f, num);
		scrollPositions[tabIndex] = GUI.BeginScrollView(val, scrollPositions[tabIndex], val2);
	}

	private void EndScrollableArea()
	{
		GUI.EndScrollView();
	}

	private void InitGUI()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		if ((Object)(object)whiteTexture == (Object)null)
		{
			whiteTexture = new Texture2D(1, 1);
			whiteTexture.SetPixel(0, 0, Color.white);
			whiteTexture.Apply();
		}
		if (emptyWindowStyle == null)
		{
			emptyWindowStyle = new GUIStyle();
		}
		InitCachedGuiStyles();
	}

	private void InitCachedGuiStyles()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Expected O, but got Unknown
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Expected O, but got Unknown
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Expected O, but got Unknown
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Expected O, but got Unknown
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Expected O, but got Unknown
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Expected O, but got Unknown
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Expected O, but got Unknown
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Expected O, but got Unknown
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Expected O, but got Unknown
		//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Expected O, but got Unknown
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_0559: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Expected O, but got Unknown
		//IL_059a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a4: Expected O, but got Unknown
		//IL_05eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0612: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Expected O, but got Unknown
		//IL_0656: Unknown result type (might be due to invalid IL or missing references)
		//IL_067d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0687: Expected O, but got Unknown
		//IL_06ce: Unknown result type (might be due to invalid IL or missing references)
		if (cachedVScrollbarStyle == null)
		{
			cachedVScrollbarStyle = new GUIStyle(GUI.skin.verticalScrollbar);
			cachedVScrollbarStyle.fixedWidth = 7f;
			cachedVScrollbarStyle.normal.background = MakeRoundedTex(7, 7, 3, new Color(0.07f, 0.08f, 0.12f, 0.85f));
		}
		if (cachedVScrollbarThumbStyle == null)
		{
			cachedVScrollbarThumbStyle = new GUIStyle(GUI.skin.verticalScrollbarThumb);
			cachedVScrollbarThumbStyle.fixedWidth = 7f;
			cachedVScrollbarThumbStyle.normal.background = MakeRoundedTex(7, 7, 3, new Color(0.56f, 0.31f, 0.89f, 0.88f));
			cachedVScrollbarThumbStyle.hover.background = MakeRoundedTex(7, 7, 3, new Color(0.66f, 0.44f, 0.96f, 0.95f));
			cachedVScrollbarThumbStyle.active.background = cachedVScrollbarThumbStyle.hover.background;
		}
		if (cachedHSliderStyle == null)
		{
			cachedHSliderStyle = new GUIStyle(GUI.skin.horizontalSlider);
			cachedHSliderStyle.fixedHeight = 8f;
			cachedHSliderStyle.normal.background = MakeRoundedTex(32, 8, 4, new Color(0.22f, 0.24f, 0.31f, 0.95f));
		}
		if (cachedHSliderThumbStyle == null)
		{
			cachedHSliderThumbStyle = new GUIStyle(GUI.skin.horizontalSliderThumb);
			cachedHSliderThumbStyle.fixedWidth = 14f;
			cachedHSliderThumbStyle.fixedHeight = 16f;
			cachedHSliderThumbStyle.normal.background = MakeRoundedTex(14, 16, 7, new Color(0.7f, 0.52f, 0.98f, 0.98f));
			cachedHSliderThumbStyle.hover.background = MakeRoundedTex(14, 16, 7, new Color(0.78f, 0.63f, 1f, 1f));
			cachedHSliderThumbStyle.active.background = cachedHSliderThumbStyle.hover.background;
		}
		if (cachedStatusBadgeStyle == null)
		{
			cachedStatusBadgeStyle = new GUIStyle(GUI.skin.label);
			cachedStatusBadgeStyle.alignment = (TextAnchor)4;
			cachedStatusBadgeStyle.fontSize = 11;
			cachedStatusBadgeStyle.fontStyle = (FontStyle)1;
			cachedStatusBadgeStyle.normal.textColor = Color.white;
		}
		if (cachedSliderValueStyle == null)
		{
			cachedSliderValueStyle = new GUIStyle(GUI.skin.label);
			cachedSliderValueStyle.alignment = (TextAnchor)4;
			cachedSliderValueStyle.fontSize = 12;
			cachedSliderValueStyle.fontStyle = (FontStyle)1;
		}
		if (cachedButtonLabelStyle == null)
		{
			cachedButtonLabelStyle = new GUIStyle(GUI.skin.label);
			cachedButtonLabelStyle.alignment = (TextAnchor)4;
			cachedButtonLabelStyle.fontSize = 13;
		}
		if (cachedToggleLabelStyle == null)
		{
			cachedToggleLabelStyle = new GUIStyle(GUI.skin.label);
			cachedToggleLabelStyle.alignment = (TextAnchor)3;
			cachedToggleLabelStyle.fontSize = 13;
		}
		if (cachedHeaderTitleStyle == null)
		{
			cachedHeaderTitleStyle = new GUIStyle(GUI.skin.label);
			cachedHeaderTitleStyle.alignment = (TextAnchor)3;
			cachedHeaderTitleStyle.fontSize = 18;
			cachedHeaderTitleStyle.fontStyle = (FontStyle)1;
			cachedHeaderTitleStyle.normal.textColor = new Color(0.95f, 0.92f, 1f, 1f);
		}
		if (cachedHeaderSubtitleStyle == null)
		{
			cachedHeaderSubtitleStyle = new GUIStyle(GUI.skin.label);
			cachedHeaderSubtitleStyle.alignment = (TextAnchor)3;
			cachedHeaderSubtitleStyle.fontSize = 11;
			cachedHeaderSubtitleStyle.normal.textColor = new Color(0.73f, 0.74f, 0.86f, 1f);
		}
		if (cachedHeaderChipStyle == null)
		{
			cachedHeaderChipStyle = new GUIStyle(GUI.skin.label);
			cachedHeaderChipStyle.alignment = (TextAnchor)4;
			cachedHeaderChipStyle.fontSize = 11;
			cachedHeaderChipStyle.fontStyle = (FontStyle)1;
			cachedHeaderChipStyle.normal.textColor = Color.white;
		}
		if (cachedHeaderCloseStyle == null)
		{
			cachedHeaderCloseStyle = new GUIStyle(GUI.skin.label);
			cachedHeaderCloseStyle.alignment = (TextAnchor)4;
			cachedHeaderCloseStyle.fontSize = 13;
			cachedHeaderCloseStyle.fontStyle = (FontStyle)1;
			cachedHeaderCloseStyle.normal.textColor = Color.white;
		}
		if (cachedSidebarLabelStyle == null)
		{
			cachedSidebarLabelStyle = new GUIStyle(GUI.skin.label);
			cachedSidebarLabelStyle.alignment = (TextAnchor)3;
			cachedSidebarLabelStyle.fontSize = 13;
		}
		if (cachedTabTitleStyle == null)
		{
			cachedTabTitleStyle = new GUIStyle(GUI.skin.label);
			cachedTabTitleStyle.alignment = (TextAnchor)3;
			cachedTabTitleStyle.fontSize = 16;
			cachedTabTitleStyle.fontStyle = (FontStyle)1;
			cachedTabTitleStyle.normal.textColor = new Color(0.95f, 0.93f, 1f, 1f);
		}
		if (cachedTabDescStyle == null)
		{
			cachedTabDescStyle = new GUIStyle(GUI.skin.label);
			cachedTabDescStyle.alignment = (TextAnchor)3;
			cachedTabDescStyle.fontSize = 11;
			cachedTabDescStyle.normal.textColor = new Color(0.72f, 0.74f, 0.85f, 1f);
		}
		if (cachedLauncherTitleStyle == null)
		{
			cachedLauncherTitleStyle = new GUIStyle(GUI.skin.label);
			cachedLauncherTitleStyle.alignment = (TextAnchor)3;
			cachedLauncherTitleStyle.fontSize = 11;
			cachedLauncherTitleStyle.fontStyle = (FontStyle)1;
			cachedLauncherTitleStyle.normal.textColor = new Color(0.96f, 0.94f, 1f, 1f);
		}
	}

	public override void OnGUI()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		_isValidSession = true;
		if (_isValidSession)
		{
			InitGUI();
			if (showPersistentLauncher)
			{
				DrawPersistentLauncher();
			}
			if (showMenu)
			{
				windowRect = GUI.Window(0, windowRect, WindowFunction.op_Implicit((Action<int>)DrawWindow), "", emptyWindowStyle);
			}
		}
	}

	private void DrawPersistentLauncher()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		Rect launcherRect = GetLauncherRect();
		DrawRoundedRect(launcherRect, new Color(0.07f, 0.08f, 0.13f, 0.94f), 8);
		DrawBorder(launcherRect, new Color(0.58f, 0.33f, 0.9f, 0.72f), 1f);
		Rect r = default(Rect);
		((Rect)(ref r))._002Ector(((Rect)(ref launcherRect)).x + 6f, ((Rect)(ref launcherRect)).y + 6f, 22f, 22f);
		DrawRoundedRect(r, new Color(0.43f, 0.22f, 0.76f, 0.95f), 5);
		DrawIcon(new Rect(((Rect)(ref r)).x + 4f, ((Rect)(ref r)).y + 4f, 14f, 14f), "MD");
		GUI.Label(new Rect(((Rect)(ref launcherRect)).x + 34f, ((Rect)(ref launcherRect)).y + 3f, 122f, ((Rect)(ref launcherRect)).height - 6f), "SKIDCHEAT TOOL 3.0", cachedLauncherTitleStyle);
		Rect rect = default(Rect);
		((Rect)(ref rect))._002Ector(((Rect)(ref launcherRect)).x + ((Rect)(ref launcherRect)).width - 98f, ((Rect)(ref launcherRect)).y + 6f, 72f, 22f);
		if (CustomButton(rect, showMenu ? "MENU" : "OPEN", showMenu))
		{
			showMenu = true;
		}
		Rect val = default(Rect);
		((Rect)(ref val))._002Ector(((Rect)(ref launcherRect)).x + ((Rect)(ref launcherRect)).width - 22f, ((Rect)(ref launcherRect)).y + 6f, 16f, 16f);
		bool flag = ((Rect)(ref val)).Contains(Event.current.mousePosition);
		DrawRoundedRect(val, flag ? new Color(0.64f, 0.2f, 0.34f, 0.95f) : new Color(0.2f, 0.14f, 0.25f, 0.92f), 4);
		DrawBorder(val, new Color(0.85f, 0.5f, 0.66f, 0.45f), 1f);
		GUI.Label(val, "x", cachedHeaderCloseStyle);
		_ = Event.current.type;
		if (false && flag)
		{
			showPersistentLauncher = false;
			menuInputCapture = false;
			Event.current.Use();
		}
		_ = Event.current.type;
		if (false)
		{
			Event.current.Use();
		}
	}

	private void DrawRect(Rect rect, Color color)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Color color2 = GUI.color;
		GUI.color = color;
		GUI.DrawTexture(rect, (Texture)(object)whiteTexture);
		GUI.color = color2;
	}

	private void DrawBorder(Rect rect, Color color, float thickness)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		DrawRect(new Rect(((Rect)(ref rect)).x, ((Rect)(ref rect)).y, ((Rect)(ref rect)).width, thickness), color);
		DrawRect(new Rect(((Rect)(ref rect)).x, ((Rect)(ref rect)).y + ((Rect)(ref rect)).height - thickness, ((Rect)(ref rect)).width, thickness), color);
		DrawRect(new Rect(((Rect)(ref rect)).x, ((Rect)(ref rect)).y, thickness, ((Rect)(ref rect)).height), color);
		DrawRect(new Rect(((Rect)(ref rect)).x + ((Rect)(ref rect)).width - thickness, ((Rect)(ref rect)).y, thickness, ((Rect)(ref rect)).height), color);
	}

	private static Texture2D MakeRoundedTex(int w, int h, int radius, Color col)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected O, but got Unknown
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		int num = Mathf.Min(w, h) / 2;
		if (radius > num)
		{
			radius = num;
		}
		string key = $"{w}x{h}r{radius}_{col.r:F2}{col.g:F2}{col.b:F2}{col.a:F2}";
		if (_roundedTexCache.TryGetValue(key, out var value) && (Object)(object)value != (Object)null)
		{
			return value;
		}
		Texture2D val = new Texture2D(w, h, (DefaultFormat)4, (TextureCreationFlags)0);
		((Texture)val).filterMode = (FilterMode)1;
		((Texture)val).wrapMode = (TextureWrapMode)1;
		Color[] array = (Color[])(object)new Color[w * h];
		Color clear = Color.clear;
		for (int i = 0; i < h; i++)
		{
			for (int j = 0; j < w; j++)
			{
				int num2 = ((j < w / 2) ? j : (w - 1 - j));
				int num3 = ((i < h / 2) ? i : (h - 1 - i));
				if (num2 < radius && num3 < radius)
				{
					float num4 = (float)(radius - num2) - 0.5f;
					float num5 = (float)(radius - num3) - 0.5f;
					float num6 = Mathf.Sqrt(num4 * num4 + num5 * num5);
					float num7 = Mathf.Clamp01((float)radius + 0.5f - num6);
					array[i * w + j] = new Color(col.r, col.g, col.b, col.a * num7);
				}
				else
				{
					array[i * w + j] = col;
				}
			}
		}
		val.SetPixels(Il2CppStructArray<Color>.op_Implicit(array));
		val.Apply();
		_roundedTexCache[key] = val;
		return val;
	}

	private void DrawRoundedRect(Rect r, Color c, int radius = 10)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if ((int)Event.current.type == 7)
		{
			int num = Mathf.Max(1, (int)((Rect)(ref r)).width);
			int num2 = Mathf.Max(1, (int)((Rect)(ref r)).height);
			radius = Mathf.Min(radius, Mathf.Min(num, num2) / 2);
			Texture2D val = MakeRoundedTex(num, num2, radius, c);
			Color color = GUI.color;
			GUI.color = Color.white;
			GUI.DrawTexture(r, (Texture)(object)val);
			GUI.color = color;
		}
	}

	private void DrawCard(Rect r, Color bg, int radius = 10)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		Color c = Color.Lerp(new Color(0.1f, 0.11f, 0.16f, 0.96f), bg, 0.14f);
		DrawRoundedRect(r, c, radius);
		DrawBorder(r, new Color(0.52f, 0.26f, 0.86f, 0.28f), 1f);
		DrawRoundedRect(new Rect(((Rect)(ref r)).x + 1f, ((Rect)(ref r)).y + 1f, Mathf.Max(1f, ((Rect)(ref r)).width - 2f), 1f), new Color(1f, 1f, 1f, 0.05f), 0);
	}

	private void DrawStatusBadge(Rect r, bool active)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		Color c = (active ? new Color(0.1f, 0.7f, 0.36f, 0.95f) : new Color(0.28f, 0.3f, 0.36f, 0.9f));
		DrawRoundedRect(r, c, (int)(((Rect)(ref r)).height / 2f));
		GUI.Label(r, active ? "ON" : "OFF", cachedStatusBadgeStyle);
	}

	private float SliderWithValue(Rect r, float val, float min, float max, string fmt = "F1")
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		float num = 52f;
		float num2 = 8f;
		Rect val2 = default(Rect);
		((Rect)(ref val2))._002Ector(((Rect)(ref r)).x, ((Rect)(ref r)).y + 3f, ((Rect)(ref r)).width - num - num2, ((Rect)(ref r)).height - 6f);
		Rect val3 = default(Rect);
		((Rect)(ref val3))._002Ector(((Rect)(ref r)).x + ((Rect)(ref r)).width - num, ((Rect)(ref r)).y, num, ((Rect)(ref r)).height);
		val = GUI.HorizontalSlider(val2, val, min, max);
		DrawRoundedRect(val3, new Color(0.13f, 0.15f, 0.22f, 0.95f), 7);
		DrawBorder(val3, new Color(0.52f, 0.26f, 0.86f, 0.4f), 1f);
		cachedSliderValueStyle.normal.textColor = new Color(0.92f, 0.9f, 1f, 1f);
		GUI.Label(val3, val.ToString(fmt), cachedSliderValueStyle);
		return val;
	}

	private bool CustomButton(Rect rect, string text, bool isActive = false)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Invalid comparison between Unknown and I4
		bool result = false;
		Vector2 mousePosition = Event.current.mousePosition;
		bool flag = ((Rect)(ref rect)).Contains(mousePosition);
		Color c = (isActive ? new Color(0.42f, 0.2f, 0.76f, 0.95f) : (flag ? new Color(0.19f, 0.19f, 0.28f, 0.98f) : new Color(0.13f, 0.14f, 0.21f, 0.95f)));
		Color textColor = (Color)(isActive ? Color.white : (flag ? new Color(0.96f, 0.94f, 1f, 1f) : new Color(0.83f, 0.84f, 0.93f, 1f)));
		Color color = (isActive ? new Color(0.66f, 0.45f, 0.96f, 0.95f) : new Color(0.5f, 0.32f, 0.78f, 0.42f));
		DrawRoundedRect(rect, c, 8);
		DrawBorder(rect, color, 1f);
		cachedButtonLabelStyle.fontStyle = (FontStyle)(isActive ? 1 : 0);
		cachedButtonLabelStyle.normal.textColor = textColor;
		GUI.Label(rect, text, cachedButtonLabelStyle);
		if ((int)Event.current.type == 0 && flag && Event.current.button == 0)
		{
			result = true;
			Event.current.Use();
		}
		return result;
	}

	private bool CustomToggle(Rect rect, bool value, string text)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Invalid comparison between Unknown and I4
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		Vector2 mousePosition = Event.current.mousePosition;
		bool flag = ((Rect)(ref rect)).Contains(mousePosition);
		bool flag2 = string.IsNullOrEmpty(text) || ((Rect)(ref rect)).width < 140f;
		if (!flag2)
		{
			DrawRoundedRect(rect, flag ? new Color(0.16f, 0.17f, 0.25f, 0.92f) : new Color(0.12f, 0.13f, 0.2f, 0.88f), 8);
			DrawBorder(rect, new Color(0.5f, 0.32f, 0.78f, 0.35f), 1f);
		}
		float num = (flag2 ? Mathf.Clamp(((Rect)(ref rect)).width - 8f, 36f, 60f) : 50f);
		float num2 = Mathf.Min(24f, ((Rect)(ref rect)).height - 6f);
		float num3 = (flag2 ? (((Rect)(ref rect)).x + (((Rect)(ref rect)).width - num) * 0.5f) : (((Rect)(ref rect)).x + ((Rect)(ref rect)).width - num - 10f));
		Rect r = default(Rect);
		((Rect)(ref r))._002Ector(num3, ((Rect)(ref rect)).y + (((Rect)(ref rect)).height - num2) / 2f, num, num2);
		DrawRoundedRect(r, value ? new Color(0.41f, 0.2f, 0.75f, 1f) : new Color(0.27f, 0.29f, 0.36f, 1f), (int)(num2 / 2f));
		float num4 = num2 - 4f;
		float num5 = (value ? (((Rect)(ref r)).x + num - num4 - 2f) : (((Rect)(ref r)).x + 2f));
		DrawRoundedRect(new Rect(num5, ((Rect)(ref r)).y + 2f, num4, num4), new Color(0.96f, 0.96f, 1f, 1f), (int)(num4 / 2f));
		if (!flag2)
		{
			cachedToggleLabelStyle.normal.textColor = (flag ? new Color(0.95f, 0.92f, 1f, 1f) : new Color(0.83f, 0.84f, 0.93f, 1f));
			float num6 = 38f;
			float num7 = ((Rect)(ref rect)).x + 12f;
			float num8 = ((Rect)(ref rect)).width - num - num6 - 32f;
			GUI.Label(new Rect(num7, ((Rect)(ref rect)).y, Mathf.Max(10f, num8), ((Rect)(ref rect)).height), text, cachedToggleLabelStyle);
			DrawStatusBadge(new Rect(((Rect)(ref rect)).x + ((Rect)(ref rect)).width - num - num6 - 14f, ((Rect)(ref rect)).y + (((Rect)(ref rect)).height - 20f) / 2f, num6, 20f), value);
		}
		if ((int)Event.current.type == 0 && flag && Event.current.button == 0)
		{
			value = !value;
			Event.current.Use();
		}
		return value;
	}

	private void DrawWindow(int windowID)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Invalid comparison between Unknown and I4
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_050a: Unknown result type (might be due to invalid IL or missing references)
		//IL_050f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0511: Unknown result type (might be due to invalid IL or missing references)
		//IL_0516: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		//IL_084a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0860: Unknown result type (might be due to invalid IL or missing references)
		//IL_089f: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0915: Unknown result type (might be due to invalid IL or missing references)
		//IL_092b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0973: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a51: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_060e: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0651: Unknown result type (might be due to invalid IL or missing references)
		//IL_0636: Unknown result type (might be due to invalid IL or missing references)
		//IL_0662: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_069b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0680: Unknown result type (might be due to invalid IL or missing references)
		//IL_075b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0754: Unknown result type (might be due to invalid IL or missing references)
		//IL_078e: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c9: Unknown result type (might be due to invalid IL or missing references)
		GUIStyle verticalScrollbar = GUI.skin.verticalScrollbar;
		GUIStyle verticalScrollbarThumb = GUI.skin.verticalScrollbarThumb;
		GUIStyle horizontalSlider = GUI.skin.horizontalSlider;
		GUIStyle horizontalSliderThumb = GUI.skin.horizontalSliderThumb;
		GUI.skin.verticalScrollbar = cachedVScrollbarStyle;
		GUI.skin.verticalScrollbarThumb = cachedVScrollbarThumbStyle;
		GUI.skin.horizontalSlider = horizontalSlider;
		GUI.skin.horizontalSliderThumb = horizontalSliderThumb;
		Rect val = default(Rect);
		((Rect)(ref val))._002Ector(0f, 0f, ((Rect)(ref windowRect)).width, ((Rect)(ref windowRect)).height);
		DrawRoundedRect(val, new Color(0.05f, 0.06f, 0.1f, 0.98f), 14);
		DrawRoundedRect(new Rect(0f, 0f, ((Rect)(ref windowRect)).width, ((Rect)(ref windowRect)).height * 0.35f), new Color(0.26f, 0.1f, 0.34f, 0.22f), 14);
		DrawRoundedRect(new Rect(((Rect)(ref windowRect)).width * 0.45f, 0f, ((Rect)(ref windowRect)).width * 0.55f, ((Rect)(ref windowRect)).height), new Color(0.08f, 0.17f, 0.26f, 0.12f), 0);
		DrawBorder(val, new Color(0.52f, 0.26f, 0.86f, 0.55f), 2f);
		Rect rect = default(Rect);
		((Rect)(ref rect))._002Ector(0f, 0f, ((Rect)(ref windowRect)).width, 56f);
		DrawRect(rect, new Color(0.07f, 0.08f, 0.13f, 0.95f));
		DrawRect(new Rect(0f, 55f, ((Rect)(ref windowRect)).width, 1f), new Color(0.59f, 0.35f, 0.9f, 0.8f));
		GUI.Label(new Rect(14f, 4f, 360f, 24f), "HEARTOPIA WEALLSKID", cachedHeaderTitleStyle);
		Rect val2 = default(Rect);
		((Rect)(ref val2))._002Ector(((Rect)(ref windowRect)).width - 122f, 14f, 66f, 26f);
		DrawRoundedRect(val2, new Color(0.43f, 0.21f, 0.76f, 0.92f), 11);
		GUI.Label(val2, "v3.0", cachedHeaderChipStyle);
		Rect val3 = default(Rect);
		((Rect)(ref val3))._002Ector(((Rect)(ref windowRect)).width - 44f, 14f, 28f, 28f);
		bool flag = ((Rect)(ref val3)).Contains(Event.current.mousePosition);
		DrawRoundedRect(val3, flag ? new Color(0.64f, 0.2f, 0.34f, 0.95f) : new Color(0.22f, 0.14f, 0.25f, 0.92f), 8);
		DrawBorder(val3, new Color(0.85f, 0.5f, 0.66f, 0.45f), 1f);
		GUI.Label(val3, "X", cachedHeaderCloseStyle);
		if ((int)Event.current.type == 0 && flag && Event.current.button == 0)
		{
			showMenu = false;
			menuInputCapture = false;
			SetGameUiInputBlocked(blocked: false);
			Event.current.Use();
		}
		GUI.DragWindow(new Rect(0f, 0f, ((Rect)(ref windowRect)).width - 150f, 56f));
		float num = ((Rect)(ref windowRect)).height - 56f;
		float num2 = 56f;
		Rect rect2 = default(Rect);
		((Rect)(ref rect2))._002Ector(0f, 56f, 250f, num);
		DrawRect(rect2, new Color(0.07f, 0.08f, 0.12f, 0.96f));
		DrawRect(new Rect(0f, 56f, num2, num), new Color(0.04f, 0.05f, 0.08f, 0.98f));
		DrawRect(new Rect(num2 - 1f, 56f, 1f, num), new Color(0.52f, 0.3f, 0.82f, 0.35f));
		DrawRect(new Rect(249f, 56f, 1f, num), new Color(0.52f, 0.3f, 0.82f, 0.35f));
		float num3 = 46f;
		float num4 = 8f;
		Rect val4 = default(Rect);
		((Rect)(ref val4))._002Ector(0f, 56f, 250f, num);
		float num5 = Mathf.Max(num, 10f + (float)menuTabs.Length * (num3 + num4));
		Rect val5 = default(Rect);
		((Rect)(ref val5))._002Ector(0f, 0f, 235f, num5);
		sidebarScrollPos = GUI.BeginScrollView(val4, sidebarScrollPos, val5);
		float num6 = 10f;
		Rect val6 = default(Rect);
		Rect r = default(Rect);
		Rect rect3 = default(Rect);
		for (int i = 0; i < menuTabs.Length; i++)
		{
			(int, string, string) tuple = menuTabs[i];
			bool flag2 = selectedTab == tuple.Item1;
			((Rect)(ref val6))._002Ector(num2 + 8f, num6, 250f - num2 - 24f, num3);
			((Rect)(ref r))._002Ector(10f, num6 + 6f, num2 - 18f, num3 - 12f);
			bool flag3 = ((Rect)(ref val6)).Contains(Event.current.mousePosition) || ((Rect)(ref r)).Contains(Event.current.mousePosition);
			DrawRoundedRect(val6, flag2 ? new Color(0.34f, 0.17f, 0.62f, 0.95f) : (flag3 ? new Color(0.17f, 0.18f, 0.27f, 0.95f) : new Color(0.11f, 0.12f, 0.19f, 0.9f)), 9);
			DrawBorder(val6, flag2 ? new Color(0.7f, 0.5f, 0.98f, 0.95f) : new Color(0.42f, 0.26f, 0.66f, 0.4f), 1f);
			DrawRoundedRect(r, flag2 ? new Color(0.48f, 0.27f, 0.82f, 1f) : (flag3 ? new Color(0.25f, 0.2f, 0.36f, 1f) : new Color(0.14f, 0.14f, 0.21f, 1f)), 7);
			((Rect)(ref rect3))._002Ector(((Rect)(ref r)).x + 3f, ((Rect)(ref r)).y + 3f, ((Rect)(ref r)).width - 6f, ((Rect)(ref r)).height - 6f);
			DrawIcon(rect3, tuple.Item3, flag2 ? 1f : 0.9f);
			cachedSidebarLabelStyle.fontStyle = (FontStyle)(flag2 ? 1 : 0);
			cachedSidebarLabelStyle.normal.textColor = (Color)(flag2 ? Color.white : new Color(0.83f, 0.84f, 0.92f, 1f));
			GUI.Label(new Rect(((Rect)(ref val6)).x + 12f, ((Rect)(ref val6)).y, ((Rect)(ref val6)).width - 14f, ((Rect)(ref val6)).height), tuple.Item2, cachedSidebarLabelStyle);
			if ((int)Event.current.type == 0 && Event.current.button == 0 && (flag3 || ((Rect)(ref val6)).Contains(Event.current.mousePosition)))
			{
				(selectedTab, _, _) = tuple;
				Event.current.Use();
			}
			num6 += num3 + num4;
		}
		GUI.EndScrollView();
		Rect rect4 = default(Rect);
		((Rect)(ref rect4))._002Ector(250f, 56f, ((Rect)(ref windowRect)).width - 250f, num);
		DrawRect(rect4, new Color(0.08f, 0.09f, 0.14f, 0.94f));
		Rect val7 = default(Rect);
		((Rect)(ref val7))._002Ector(((Rect)(ref rect4)).x + 14f, ((Rect)(ref rect4)).y + 12f, ((Rect)(ref rect4)).width - 28f, 58f);
		DrawRoundedRect(val7, new Color(0.12f, 0.13f, 0.2f, 0.94f));
		DrawBorder(val7, new Color(0.5f, 0.3f, 0.84f, 0.5f), 1f);
		Rect r2 = default(Rect);
		((Rect)(ref r2))._002Ector(((Rect)(ref val7)).x + 12f, ((Rect)(ref val7)).y + 10f, 36f, 36f);
		DrawRoundedRect(r2, new Color(0.43f, 0.22f, 0.76f, 0.98f), 8);
		Rect rect5 = default(Rect);
		((Rect)(ref rect5))._002Ector(((Rect)(ref r2)).x + 5f, ((Rect)(ref r2)).y + 5f, ((Rect)(ref r2)).width - 10f, ((Rect)(ref r2)).height - 10f);
		DrawIcon(rect5, GetTabIcon(selectedTab));
		GUI.Label(new Rect(((Rect)(ref r2)).xMax + 10f, ((Rect)(ref val7)).y + 8f, ((Rect)(ref val7)).width - 120f, 24f), GetTabLabel(selectedTab), cachedTabTitleStyle);
		Rect val8 = default(Rect);
		((Rect)(ref val8))._002Ector(((Rect)(ref rect4)).x + 14f, ((Rect)(ref val7)).yMax + 12f, ((Rect)(ref rect4)).width - 28f, ((Rect)(ref rect4)).height - 58f - 26f);
		DrawRoundedRect(val8, new Color(0.1f, 0.11f, 0.17f, 0.9f));
		DrawBorder(val8, new Color(0.45f, 0.28f, 0.73f, 0.45f), 1f);
		Rect val9 = default(Rect);
		((Rect)(ref val9))._002Ector(((Rect)(ref val8)).x + 6f, ((Rect)(ref val8)).y + 6f, ((Rect)(ref val8)).width - 12f, ((Rect)(ref val8)).height - 12f);
		GUILayout.BeginArea(val9);
		BeginScrollableArea(selectedTab, ((Rect)(ref val9)).width, ((Rect)(ref val9)).height);
		if (selectedTab == 0)
		{
			DrawAutomationContent(((Rect)(ref val9)).width, ((Rect)(ref val9)).height);
		}
		else if (selectedTab == 1)
		{
			DrawRadarContent(((Rect)(ref val9)).width, ((Rect)(ref val9)).height);
		}
		else if (selectedTab == 2)
		{
			DrawTeleportContent(((Rect)(ref val9)).width, ((Rect)(ref val9)).height);
		}
		else if (selectedTab == 3)
		{
			DrawKeybindContent(((Rect)(ref val9)).width, ((Rect)(ref val9)).height);
		}
		else if (selectedTab == 4)
		{
			DrawBubbleContent(((Rect)(ref val9)).width, ((Rect)(ref val9)).height);
		}
		else if (selectedTab == 5)
		{
			DrawSnowContent(((Rect)(ref val9)).width, ((Rect)(ref val9)).height);
		}
		else if (selectedTab == 6)
		{
			DrawBuildContent(((Rect)(ref val9)).width, ((Rect)(ref val9)).height);
		}
		else if (selectedTab == 7)
		{
			DrawResourceContent(((Rect)(ref val9)).width, ((Rect)(ref val9)).height);
		}
		else if (selectedTab == 8)
		{
			DrawFishingContent(((Rect)(ref val9)).width, ((Rect)(ref val9)).height);
		}
		else if (selectedTab == 9)
		{
			DrawAutoCookContent(((Rect)(ref val9)).width, ((Rect)(ref val9)).height);
		}
		else if (selectedTab == 10)
		{
			DrawBulkContent(((Rect)(ref val9)).width, ((Rect)(ref val9)).height);
		}
		else if (selectedTab == 11)
		{
			DrawAutoDrawContent(((Rect)(ref val9)).width, ((Rect)(ref val9)).height);
		}
		EndScrollableArea();
		GUILayout.EndArea();
		GUI.skin.verticalScrollbar = verticalScrollbar;
		GUI.skin.verticalScrollbarThumb = verticalScrollbarThumb;
		GUI.skin.horizontalSlider = horizontalSlider;
		GUI.skin.horizontalSliderThumb = horizontalSliderThumb;
	}

	private void DrawAutomationContent(float w, float h)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_048f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0510: Unknown result type (might be due to invalid IL or missing references)
		//IL_0530: Unknown result type (might be due to invalid IL or missing references)
		//IL_0564: Unknown result type (might be due to invalid IL or missing references)
		//IL_0589: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_067e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0627: Unknown result type (might be due to invalid IL or missing references)
		//IL_064a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0726: Unknown result type (might be due to invalid IL or missing references)
		//IL_0749: Unknown result type (might be due to invalid IL or missing references)
		//IL_0783: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_080a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0835: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_088a: Unknown result type (might be due to invalid IL or missing references)
		//IL_08af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0909: Unknown result type (might be due to invalid IL or missing references)
		//IL_092c: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ddd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e49: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e62: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c43: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ece: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca4: Unknown result type (might be due to invalid IL or missing references)
		float num = 20f;
		float num2 = num;
		float num3 = w / 2f + 10f;
		float num4 = w / 2f - 20f;
		DrawSectionHeader(new Rect(num, num2, num4, 30f), "AUTO FARM");
		num2 += 40f;
		float num5 = 90f;
		DrawCard(new Rect(num, num2, num4, num5), new Color(0.96f, 0.94f, 1f, 0.9f));
		CustomLabel(new Rect(num + 10f, num2 + 8f, num4 - 20f, 20f), "Berry Collection");
		targetBlueberries = CustomToggle(new Rect(num + 10f, num2 + 30f, num4 - 20f, 24f), targetBlueberries, "Blueberries");
		targetRaspberries = CustomToggle(new Rect(num + 10f, num2 + 58f, num4 - 20f, 24f), targetRaspberries, "Raspberries");
		num2 += num5 + 15f;
		float num6 = 70f;
		float num7 = (showMushroomDropdown ? ((float)mushroomTypeNames.Length * 26f + 10f) : 0f);
		float num8 = num6 + (targetMushrooms ? 35f : 0f) + num7;
		DrawCard(new Rect(num, num2, num4, num8), new Color(0.96f, 0.94f, 1f, 0.9f));
		CustomLabel(new Rect(num + 10f, num2 + 8f, num4 - 20f, 20f), "Mushroom Collection");
		targetMushrooms = CustomToggle(new Rect(num + 10f, num2 + 30f, num4 - 20f, 24f), targetMushrooms, "Enable Mushrooms");
		float num9 = num2 + 60f;
		if (targetMushrooms)
		{
			string text = ((selectedMushroomType >= 0 && selectedMushroomType < mushroomTypeNames.Length) ? mushroomTypeNames[selectedMushroomType] : "Select System.Type");
			float num10 = num4 - 20f;
			Rect rect = default(Rect);
			((Rect)(ref rect))._002Ector(num + 10f, num9, num10, 24f);
			if (CustomButton(rect, "System.Type: " + text + "   " + (showMushroomDropdown ? "[^]" : "[v]")))
			{
				showMushroomDropdown = !showMushroomDropdown;
			}
			num9 += 28f;
			if (showMushroomDropdown)
			{
				DrawRoundedRect(new Rect(num + 15f, num9, num10 - 10f, num7 - 5f), new Color(1f, 1f, 1f, 0.95f), 5);
				for (int i = 0; i < mushroomTypeNames.Length; i++)
				{
					bool isActive = i == selectedMushroomType;
					if (CustomButton(new Rect(num + 20f, num9 + 2f, num10 - 20f, 24f), mushroomTypeNames[i], isActive))
					{
						selectedMushroomType = i;
						showMushroomDropdown = false;
						visitedResourceMarkerIndices.Clear();
						resourceMarkersNeedShuffle = true;
						UpdateMarkerPositionsList();
					}
					num9 += 26f;
				}
				num9 += 5f;
			}
		}
		num2 += num8 + 20f;
		if (CustomButton(new Rect(num, num2, num4, 40f), autoFarmEnabled ? "[STOP] FARMING" : "[START] FARMING", autoFarmEnabled))
		{
			autoFarmEnabled = !autoFarmEnabled;
			if (autoFarmEnabled)
			{
				UpdateMarkerPositionsList();
				currentMarkerIndex = 0;
				hasStartPosition = false;
				visitedIndices.Clear();
				MelonLogger.Msg("Auto Farm Started");
			}
			else
			{
				ForceRelease();
				MelonLogger.Msg("Auto Farm Stopped");
			}
		}
		num2 += 50f;
		Rect r = default(Rect);
		((Rect)(ref r))._002Ector(num, num2, num4, 20f);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 1);
		defaultInterpolatedStringHandler.AppendLiteral("⏱ Teleport Delay: ");
		defaultInterpolatedStringHandler.AppendFormatted(teleportDelaySeconds, "F2");
		defaultInterpolatedStringHandler.AppendLiteral("s");
		CustomLabel(r, defaultInterpolatedStringHandler.ToStringAndClear());
		num2 += 22f;
		teleportDelaySeconds = GUI.HorizontalSlider(new Rect(num, num2, num4, 20f), teleportDelaySeconds, 0.25f, 3f);
		num2 += 28f;
		Rect r2 = default(Rect);
		((Rect)(ref r2))._002Ector(num, num2, num4, 20f);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(15, 1);
		defaultInterpolatedStringHandler2.AppendLiteral("⚡ Game Speed: x");
		defaultInterpolatedStringHandler2.AppendFormatted(farmGameSpeed, "F1");
		CustomLabel(r2, defaultInterpolatedStringHandler2.ToStringAndClear());
		num2 += 22f;
		farmGameSpeed = GUI.HorizontalSlider(new Rect(num, num2, num4, 20f), farmGameSpeed, 1f, 10f);
		num2 += 28f;
		float num11 = num;
		DrawSectionHeader(new Rect(num3, num11, num4, 30f), "EXTRAS");
		num11 += 40f;
		bypassEnabled = CustomToggle(new Rect(num3, num11, num4, 30f), bypassEnabled, "Hide UI/Char (Bypass)");
		num11 += 35f;
		noClipEnabled = CustomToggle(new Rect(num3, num11, num4, 30f), noClipEnabled, "No Clip (WASD Fly)");
		num11 += 35f;
		if (noClipEnabled)
		{
			Rect r3 = default(Rect);
			((Rect)(ref r3))._002Ector(num3, num11, num4, 20f);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(11, 1);
			defaultInterpolatedStringHandler3.AppendLiteral("Fly Speed: ");
			defaultInterpolatedStringHandler3.AppendFormatted(noClipSpeed, "F0");
			CustomLabel(r3, defaultInterpolatedStringHandler3.ToStringAndClear());
			num11 += 20f;
			noClipSpeed = GUI.HorizontalSlider(new Rect(num3, num11, num4, 20f), noClipSpeed, 5f, 50f);
			num11 += 30f;
		}
		DrawSectionHeader(new Rect(num3, num11, num4, 30f), "MANUAL GAME SPEED");
		num11 += 40f;
		manualSpeedEnabled = CustomToggle(new Rect(num3, num11, num4, 30f), manualSpeedEnabled, "Enable Manual Speed");
		num11 += 35f;
		if (!manualSpeedEnabled)
		{
			GUI.enabled = false;
		}
		Rect r4 = default(Rect);
		((Rect)(ref r4))._002Ector(num3, num11, num4, 20f);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(8, 1);
		defaultInterpolatedStringHandler4.AppendLiteral("Speed: ");
		defaultInterpolatedStringHandler4.AppendFormatted(manualGameSpeed, "F1");
		defaultInterpolatedStringHandler4.AppendLiteral("x");
		CustomLabel(r4, defaultInterpolatedStringHandler4.ToStringAndClear());
		num11 += 20f;
		manualGameSpeed = GUI.HorizontalSlider(new Rect(num3, num11, num4, 20f), manualGameSpeed, 0.1f, 10f);
		GUI.enabled = true;
		num11 += 30f;
		DrawSectionHeader(new Rect(num3, num11, num4, 30f), "AUTO REPAIR");
		num11 += 40f;
		autoRepairOnDurability = CustomToggle(new Rect(num3, num11, num4, 30f), autoRepairOnDurability, "Auto Repair on Low Durability");
		num11 += 35f;
		string text2 = (isRepairing ? "Repairing..." : ((!isAutoRepairRunning) ? "Idle" : (autoRepairWaiting ? "Waiting Cooldown..." : "Running...")));
		CustomLabel(new Rect(num3, num11, num4, 20f), "Repair Status: " + text2);
		num11 += 25f;
		if (CustomButton(new Rect(num3, num11, num4, 35f), isRepairing ? "Repairing..." : "Manual Repair", isRepairing) && !isRepairing)
		{
			StartRepair();
		}
		num11 += 45f;
		DrawSectionHeader(new Rect(num3, num11, num4, 30f), "AUTO EAT");
		num11 += 40f;
		standaloneAutoEatEnabled = CustomToggle(new Rect(num3, num11, num4, 30f), standaloneAutoEatEnabled, "Auto Eat (Low Energy)");
		num11 += 35f;
		Rect r5 = default(Rect);
		((Rect)(ref r5))._002Ector(num3, num11, num4, 20f);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(18, 1);
		defaultInterpolatedStringHandler5.AppendLiteral("Energy Threshold: ");
		defaultInterpolatedStringHandler5.AppendFormatted(eatEnergyThreshold);
		CustomLabel(r5, defaultInterpolatedStringHandler5.ToStringAndClear());
		num11 += 22f;
		eatEnergyThreshold = (int)GUI.HorizontalSlider(new Rect(num3, num11, num4, 20f), (float)eatEnergyThreshold, 5f, 50f);
		num11 += 28f;
		string text3 = ((currentEnergy >= 0) ? $"{currentEnergy}/{maxEnergy}" : "N/A");
		string text4 = text3;
		CustomLabel(new Rect(num3, num11, num4, 20f), "Current Energy: " + text4);
		num11 += 25f;
		if (isEating)
		{
			CustomLabel(new Rect(num3, num11, num4, 20f), "Eating... Step: " + eatStep);
			num11 += 25f;
		}
		string text5 = (showFoodDropdown ? "Select Food [^]" : "Select Food [v]");
		if (CustomButton(new Rect(num3, num11, num4, 30f), text5))
		{
			showFoodDropdown = !showFoodDropdown;
			if (showFoodDropdown)
			{
				List<string> list = new List<string>();
				foreach (string discoveredItem in discoveredItems)
				{
					if (discoveredItem.ToLower().Contains("food") || discoveredItem.ToLower().Contains("fruit"))
					{
						list.Add(discoveredItem);
					}
				}
				foreach (string item in list)
				{
					discoveredItems.Remove(item);
					slotCache.Remove(item);
				}
				OpenInventory();
				foodRescanPending = true;
				foodRescanTime = Time.unscaledTime + 0.5f;
			}
			else
			{
				CloseInventory();
			}
		}
		num11 += 35f;
		if (showFoodDropdown)
		{
			List<string> list2 = new List<string>();
			foreach (string discoveredItem2 in discoveredItems)
			{
				if (discoveredItem2.ToLower().Contains("food") || discoveredItem2.ToLower().Contains("fruit"))
				{
					list2.Add(discoveredItem2);
				}
			}
			int num12 = Math.Max(list2.Count * 25, 25);
			int num13 = Math.Min(num12, 150);
			Rect val = default(Rect);
			((Rect)(ref val))._002Ector(num3, num11, num4, (float)num13);
			Rect val2 = default(Rect);
			((Rect)(ref val2))._002Ector(0f, 0f, num4 - 20f, (float)num12);
			foodDropdownScroll = GUI.BeginScrollView(val, foodDropdownScroll, val2);
			int num14 = 0;
			foreach (string item2 in list2)
			{
				bool flag = selectedFoods.Contains(item2);
				string text6 = item2.Replace("ui_item_normal_p_", "").ToUpper();
				bool flag2 = GUI.Toggle(new Rect(0f, (float)num14, num4 - 20f, 22f), flag, text6);
				if (flag2 && !flag)
				{
					selectedFoods.Add(item2);
				}
				else if (!flag2 && flag)
				{
					selectedFoods.Remove(item2);
				}
				num14 += 25;
			}
			GUI.EndScrollView();
			num11 += (float)(num13 + 5);
		}
		if (selectedFoods.Count > 0)
		{
			CustomLabel(new Rect(num3, num11, num4, 20f), "Selected Foods:");
			num11 += 20f;
			Rect r6 = default(Rect);
			for (int j = 0; j < selectedFoods.Count; j++)
			{
				string value = selectedFoods[j].Replace("ui_item_normal_p_", "").ToUpper();
				((Rect)(ref r6))._002Ector(num3 + 10f, num11, num4 - 10f, 18f);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler6 = new DefaultInterpolatedStringHandler(2, 2);
				defaultInterpolatedStringHandler6.AppendFormatted(j + 1);
				defaultInterpolatedStringHandler6.AppendLiteral(". ");
				defaultInterpolatedStringHandler6.AppendFormatted(value);
				CustomLabel(r6, defaultInterpolatedStringHandler6.ToStringAndClear());
				num11 += 18f;
			}
			num11 += 5f;
		}
		if (showOutOfFoodPopup && Time.unscaledTime < outOfFoodPopupTimer)
		{
			DrawRoundedRect(new Rect(num3, num11, num4, 30f), new Color(0.9f, 0.2f, 0.2f, 0.9f), 8);
			CustomLabel(new Rect(num3 + 10f, num11 + 5f, num4 - 20f, 20f), "No food selected or out of food!");
			num11 += 35f;
		}
		else
		{
			showOutOfFoodPopup = false;
		}
		float num15 = Math.Max(num2, num11) + 30f;
		DrawRect(new Rect(0f, num15, w, 40f), new Color(0f, 0f, 0f, 0.5f));
		Rect val3 = default(Rect);
		((Rect)(ref val3))._002Ector(10f, num15, w - 20f, 40f);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler7 = new DefaultInterpolatedStringHandler(30, 3);
		defaultInterpolatedStringHandler7.AppendLiteral("Status: ");
		defaultInterpolatedStringHandler7.AppendFormatted(autoFarmEnabled ? "FARMING" : "IDLE");
		defaultInterpolatedStringHandler7.AppendLiteral(" | Markers: ");
		defaultInterpolatedStringHandler7.AppendFormatted(markerPositions.Count);
		defaultInterpolatedStringHandler7.AppendLiteral(" | Index: ");
		defaultInterpolatedStringHandler7.AppendFormatted(currentMarkerIndex);
		GUI.Label(val3, defaultInterpolatedStringHandler7.ToStringAndClear());
		if (autoFarmEnabled)
		{
			UpdateMarkerPositionsList();
		}
		lastContentHeights[0] = num15 + 50f;
	}

	private void DrawAutoDrawContent(float w, float h)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		float num = 20f;
		float num2 = num;
		float num3 = w - num * 2f;
		DrawSectionHeader(new Rect(num, num2, num3, 30f), "AUTO DRAW");
		num2 += 40f;
		CustomLabel(new Rect(num, num2, num3, 20f), "1. Open Heartopia's Drawing UI (Canvas visible)");
		num2 += 25f;
		CustomLabel(new Rect(num, num2, num3, 20f), "2. Enter absolute image path (e.g., C:\\Images\\art.png)");
		num2 += 30f;
		autoDrawImagePath = GUI.TextField(new Rect(num, num2, num3 - 110f, 30f), autoDrawImagePath);
		if (CustomButton(new Rect(num + num3 - 100f, num2, 100f, 30f), "LOAD Image"))
		{
			autoDraw.LoadImage(autoDrawImagePath);
		}
		num2 += 40f;
		DrawCard(new Rect(num, num2, num3, 120f), new Color(0.96f, 0.94f, 1f, 0.9f));
		CustomLabel(new Rect(num + 10f, num2 + 10f, num3 - 20f, 20f), "Auto Draw");
		float num4 = num2 + 38f;
		if (CustomButton(new Rect(num + 10f, num4, num3 - 20f, 38f), "START"))
		{
			autoDraw.ApplyViaClicks();
		}
		num4 += 48f;
		CustomLabel(new Rect(num + 10f, num4, num3 - 20f, 20f), "Status: " + autoDraw.statusMessage);
		num2 += 180f;
		lastContentHeights[11] = num2 + 50f;
	}

	private void DrawAutoCookContent(float w, float h)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		float num = 20f;
		float num2 = num;
		float num3 = w / 2f + 10f;
		float num4 = w / 2f - 20f;
		DrawSectionHeader(new Rect(num, num2, num4, 30f), "AUTO COOK");
		float num5 = num2 + 40f;
		autoCookEnabled = CustomToggle(new Rect(num, num5, num4, 30f), autoCookEnabled, "Auto Cook");
		num5 += 35f;
		Rect r = default(Rect);
		((Rect)(ref r))._002Ector(num, num5, num4, 20f);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 1);
		defaultInterpolatedStringHandler.AppendLiteral("Cook Speed: x");
		defaultInterpolatedStringHandler.AppendFormatted(cookGameSpeed, "F1");
		CustomLabel(r, defaultInterpolatedStringHandler.ToStringAndClear());
		num5 += 22f;
		cookGameSpeed = GUI.HorizontalSlider(new Rect(num, num5, num4, 20f), cookGameSpeed, 1f, 10f);
		num5 += 35f;
		DrawRect(new Rect(num, num5, num4, 40f), new Color(0f, 0f, 0f, 0.3f));
		string text = (autoCookEnabled ? "[COOKING]" : "[IDLE]");
		CustomLabel(new Rect(num + 10f, num5 + 10f, num4, 20f), "Status: " + text);
		num5 += 50f;
		DrawSectionHeader(new Rect(num3, num2, num4, 30f), "PATROL / SAVE POS");
		float num6 = num2 + 40f;
		Rect r2 = default(Rect);
		((Rect)(ref r2))._002Ector(num3, num6, num4, 20f);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(8, 1);
		defaultInterpolatedStringHandler2.AppendLiteral("Points: ");
		defaultInterpolatedStringHandler2.AppendFormatted(patrolPoints.Count);
		CustomLabel(r2, defaultInterpolatedStringHandler2.ToStringAndClear());
		num6 += 25f;
		float num7 = (num4 - 10f) / 2f;
		if (CustomButton(new Rect(num3, num6, num7, 35f), "[SAVE]"))
		{
			SavePatrolPoints();
		}
		if (CustomButton(new Rect(num3 + num7 + 10f, num6, num7, 35f), "[LOAD]"))
		{
			LoadPatrolPoints();
		}
		num6 += 45f;
		if (CustomButton(new Rect(num3, num6, num4, 40f), "[PIN] ADD CURRENT POS"))
		{
			GameObject val = FindPlayerRoot();
			if ((Object)(object)val != (Object)null)
			{
				patrolPoints.Add(val.transform.position);
				MelonLogger.Msg($"[Patrol] Added point: {val.transform.position}");
			}
		}
		num6 += 50f;
		if (CustomButton(new Rect(num3, num6, num4, 35f), "[CLEAR] ALL"))
		{
			patrolPoints.Clear();
			MelonLogger.Msg("[Patrol] All points cleared");
		}
		num6 += 45f;
		Rect r3 = default(Rect);
		((Rect)(ref r3))._002Ector(num3, num6, num4, 20f);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(12, 1);
		defaultInterpolatedStringHandler3.AppendLiteral("Wait Time: ");
		defaultInterpolatedStringHandler3.AppendFormatted(waitAtSpot, "F2");
		defaultInterpolatedStringHandler3.AppendLiteral("s");
		CustomLabel(r3, defaultInterpolatedStringHandler3.ToStringAndClear());
		num6 += 22f;
		waitAtSpot = GUI.HorizontalSlider(new Rect(num3, num6, num4, 20f), waitAtSpot, 0.1f, 2f);
		num6 += 35f;
		if (CustomButton(new Rect(num3, num6, num4, 50f), isPatrolActive ? "[STOP] PATROL" : "[START] PATROL", isPatrolActive))
		{
			if (isPatrolActive)
			{
				isPatrolActive = false;
			}
			else
			{
				StartPatrol();
			}
		}
		num6 += 60f;
		float num8 = Mathf.Max(num5, num6);
		DrawRect(new Rect(0f, h - 30f, w, 30f), new Color(0f, 0f, 0f, 0.5f));
		string text2 = (isPatrolActive ? $"PATROLLING ({patrolPoints.Count} pts)" : "STOPPED");
		string text3 = text2;
		GUI.Label(new Rect(10f, h - 30f, w - 20f, 30f), "Cook: " + text + " | Patrol: " + text3);
		lastContentHeights[9] = num8 + 50f;
	}

	private void DrawTeleportContent(float w, float h)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		float num = 20f;
		float num2 = num;
		DrawSectionHeader(new Rect(num, num2, w - num * 2f, 30f), "TELEPORT MANAGER");
		num2 += 50f;
		float num3 = w / 2f - 20f;
		CustomLabel(new Rect(num, num2, num3, 20f), "Custom Point:");
		num2 += 25f;
		if (hasCustomWaypoint)
		{
			CustomLabel(new Rect(num, num2, num3, 20f), "Saved: " + ((Vector3)(ref customWaypoint)).ToString("F1"));
			num2 += 20f;
			if (CustomButton(new Rect(num, num2, num3 - 55f, 30f), "GO TO SAVED"))
			{
				TeleportTo(customWaypoint);
			}
			if (CustomButton(new Rect(num + num3 - 50f, num2, 50f, 30f), "DEL"))
			{
				hasCustomWaypoint = false;
				customWaypoint = Vector3.zero;
				MelonLogger.Msg("[Teleport] Waypoint Deleted");
			}
		}
		else
		{
			CustomLabel(new Rect(num, num2, num3, 20f), "No location saved.");
			num2 += 20f;
			if (CustomButton(new Rect(num, num2, num3, 30f), "SET CURRENT LOCATION"))
			{
				GameObject val = FindPlayerRoot();
				if ((Object)(object)val != (Object)null)
				{
					customWaypoint = val.transform.position;
					hasCustomWaypoint = true;
					MelonLogger.Msg($"[Teleport] Waypoint Saved: {customWaypoint}");
				}
			}
		}
		num2 += 50f;
		if (CustomButton(new Rect(num, num2, num3, 40f), showNpcMenu ? "HIDE NPC LIST" : "SHOW NPC LIST", showNpcMenu))
		{
			showNpcMenu = !showNpcMenu;
		}
		num2 += 45f;
		if (showNpcMenu)
		{
			CustomLabel(new Rect(num, num2, num3, 20f), "NPC Locations:");
			num2 += 25f;
			float num4 = h - num2 - 10f;
			float num5 = 30f;
			float num6 = (float)(int)Math.Ceiling((double)npcList.Count / 2.0) * (num5 + 5f) + 10f;
			Rect val2 = default(Rect);
			((Rect)(ref val2))._002Ector(num, num2, w - num * 2f, num4);
			Rect val3 = default(Rect);
			((Rect)(ref val3))._002Ector(0f, 0f, w - num * 2f - 20f, num6);
			npcScrollPos = GUI.BeginScrollView(val2, npcScrollPos, val3);
			float num7 = (((Rect)(ref val3)).width - num) / 2f;
			for (int i = 0; i < npcList.Count; i++)
			{
				float num8 = ((i % 2 == 0) ? 0f : (num7 + num));
				float num9 = (float)(i / 2) * (num5 + 5f);
				if (CustomButton(new Rect(num8, num9, num7, num5), npcList[i].Name))
				{
					TeleportTo(npcList[i].Position);
					MelonLogger.Msg("[Teleport] Warping to NPC: " + npcList[i].Name);
				}
			}
			GUI.EndScrollView();
			num2 += num4;
		}
		lastContentHeights[2] = num2 + 50f;
	}

	private void CustomLabel(Rect r, string t)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		GUIStyle val = new GUIStyle(GUI.skin.label)
		{
			alignment = (TextAnchor)3,
			fontSize = 12
		};
		val.normal.textColor = new Color(0.82f, 0.84f, 0.93f, 1f);
		GUI.Label(r, t, val);
	}

	private void DrawRadarContent(float w, float h)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		float num = 20f;
		float num2 = num;
		DrawSectionHeader(new Rect(num, num2, w - num * 2f, 30f), "ESP SETTINGS");
		num2 += 40f;
		if (CustomButton(new Rect(num, num2, w - num * 2f, 40f), isRadarActive ? "DISABLE ESP" : "ENABLE ESP", isRadarActive))
		{
			ToggleRadar();
		}
		num2 += 50f;
		bool flag = showBlueberryRadar;
		bool flag2 = showRaspberryRadar;
		bool flag3 = showMushroomRadar;
		bool flag4 = showBubbleRadar;
		bool flag5 = showInsectRadar;
		bool flag6 = showMeteoriteESP;
		showEspLines = CustomToggle(new Rect(num, num2, w, 30f), showEspLines, "Show ESP Lines");
		num2 += 35f;
		showBubbleRadar = CustomToggle(new Rect(num, num2, w, 30f), showBubbleRadar, "Bubble ESP");
		num2 += 35f;
		showInsectRadar = CustomToggle(new Rect(num, num2, w, 30f), showInsectRadar, "Insect ESP");
		num2 += 35f;
		showBlueberryRadar = CustomToggle(new Rect(num, num2, w, 30f), showBlueberryRadar, "Blueberry ESP");
		num2 += 35f;
		showRaspberryRadar = CustomToggle(new Rect(num, num2, w, 30f), showRaspberryRadar, "Raspberry ESP");
		num2 += 35f;
		showMushroomRadar = CustomToggle(new Rect(num, num2, w, 30f), showMushroomRadar, "Mushroom ESP");
		num2 += 35f;
		showMeteoriteESP = CustomToggle(new Rect(num, num2, w, 30f), showMeteoriteESP, "Meteorite ESP");
		num2 += 40f;
		if (isRadarActive && (flag != showBlueberryRadar || flag2 != showRaspberryRadar || flag3 != showMushroomRadar || flag4 != showBubbleRadar || flag5 != showInsectRadar || flag6 != showMeteoriteESP))
		{
			RunRadar();
		}
		if (CustomButton(new Rect(num, num2, w / 2f, 40f), "Force Refresh") && isRadarActive)
		{
			RunRadar();
		}
		lastContentHeights[1] = num2 + 50f;
	}

	private void DrawBubbleContent(float w, float h)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Expected O, but got Unknown
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		float num = 20f;
		float num2 = num;
		DrawSectionHeader(new Rect(num, num2, w - num * 2f, 30f), "AUTO BUBBLE COLLECTION");
		num2 += 50f;
		autoBubbleEnabled = CustomToggle(new Rect(num, num2, w - num * 2f, 40f), autoBubbleEnabled, "Auto Collect Bubbles");
		num2 += 50f;
		if (autoBubbleEnabled)
		{
			DrawRect(new Rect(num, num2, w - num * 2f, 120f), new Color(0.1f, 0.3f, 0.5f, 0.3f));
			DrawBorder(new Rect(num, num2, w - num * 2f, 120f), new Color(0.3f, 0.7f, 0.9f, 0.5f), 1f);
			CustomLabel(new Rect(num + 10f, num2 + 10f, w - num * 2f - 20f, 25f), "(!) NOCLIP AUTO-ENABLED");
			num2 += 35f;
			Rect r = default(Rect);
			((Rect)(ref r))._002Ector(num + 10f, num2, w - num * 2f - 20f, 25f);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 1);
			defaultInterpolatedStringHandler.AppendLiteral("Bubbles Found: ");
			defaultInterpolatedStringHandler.AppendFormatted(activeBubbles.Count);
			CustomLabel(r, defaultInterpolatedStringHandler.ToStringAndClear());
			num2 += 30f;
			Rect r2 = default(Rect);
			((Rect)(ref r2))._002Ector(num + 10f, num2, w - num * 2f - 20f, 25f);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(15, 1);
			defaultInterpolatedStringHandler2.AppendLiteral("Current Index: ");
			defaultInterpolatedStringHandler2.AppendFormatted(currentBubbleIndex);
			CustomLabel(r2, defaultInterpolatedStringHandler2.ToStringAndClear());
			num2 += 30f;
			Rect r3 = default(Rect);
			((Rect)(ref r3))._002Ector(num + 10f, num2, w - num * 2f - 20f, 25f);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(16, 1);
			defaultInterpolatedStringHandler3.AppendLiteral("Scan Interval: ");
			defaultInterpolatedStringHandler3.AppendFormatted(0.5f, "F1");
			defaultInterpolatedStringHandler3.AppendLiteral("s");
			CustomLabel(r3, defaultInterpolatedStringHandler3.ToStringAndClear());
			num2 += 40f;
		}
		else
		{
			num2 += 20f;
		}
		DrawSectionHeader(new Rect(num, num2, w - num * 2f, 30f), "SETTINGS");
		num2 += 40f;
		Rect r4 = default(Rect);
		((Rect)(ref r4))._002Ector(num, num2, w - num * 2f, 20f);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(20, 1);
		defaultInterpolatedStringHandler4.AppendLiteral("Collection Radius: ");
		defaultInterpolatedStringHandler4.AppendFormatted(bubbleCollectionRadius, "F1");
		defaultInterpolatedStringHandler4.AppendLiteral("m");
		CustomLabel(r4, defaultInterpolatedStringHandler4.ToStringAndClear());
		num2 += 25f;
		bubbleCollectionRadius = GUI.HorizontalSlider(new Rect(num, num2, w - num * 2f, 20f), bubbleCollectionRadius, 1f, 5f);
		num2 += 40f;
		DrawRect(new Rect(num, num2, w - num * 2f, 150f), new Color(0f, 0f, 0f, 0.3f));
		DrawBorder(new Rect(num, num2, w - num * 2f, 150f), new Color(0.3f, 0.6f, 0.8f, 0.5f), 1f);
		GUIStyle val = new GUIStyle(GUI.skin.label);
		val.fontSize = 11;
		val.normal.textColor = new Color(0.7f, 0.9f, 1f);
		val.wordWrap = true;
		string text = "Auto Bubble Collection:\n\n- Scans for bubbles every 0.5s\n- Teleports sequentially to each bubble\n- Collects on collision (distance check)\n- Noclip enables automatically\n- Loops continuously";
		GUI.Label(new Rect(num + 10f, num2 + 10f, w - num * 2f - 20f, 130f), text, val);
		lastContentHeights[4] = num2 + 150f;
	}

	private void DrawSnowContent(float w, float h)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fc: Expected O, but got Unknown
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		float num = 20f;
		float num2 = num;
		DrawSectionHeader(new Rect(num, num2, w - num * 2f, 30f), "AUTO SNOW SCULPTURE");
		num2 += 50f;
		autoSnowEnabled = CustomToggle(new Rect(num, num2, w - num * 2f, 40f), autoSnowEnabled, "(*) Auto Snow Sculpture");
		num2 += 50f;
		if (autoSnowEnabled)
		{
			DrawRect(new Rect(num, num2, w - num * 2f, 80f), new Color(0.1f, 0.2f, 0.4f, 0.3f));
			DrawBorder(new Rect(num, num2, w - num * 2f, 80f), new Color(0.4f, 0.6f, 0.9f, 0.5f), 1f);
			Rect r = default(Rect);
			((Rect)(ref r))._002Ector(num + 10f, num2 + 10f, w - num * 2f - 20f, 25f);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 1);
			defaultInterpolatedStringHandler.AppendLiteral("Click Count: ");
			defaultInterpolatedStringHandler.AppendFormatted(snowClickCount);
			CustomLabel(r, defaultInterpolatedStringHandler.ToStringAndClear());
			num2 += 35f;
			Rect r2 = default(Rect);
			((Rect)(ref r2))._002Ector(num + 10f, num2, w - num * 2f - 20f, 25f);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(7, 1);
			defaultInterpolatedStringHandler2.AppendLiteral("Queue: ");
			defaultInterpolatedStringHandler2.AppendFormatted(snowWidgetQueue.Count);
			CustomLabel(r2, defaultInterpolatedStringHandler2.ToStringAndClear());
			num2 += 60f;
		}
		else
		{
			num2 += 20f;
		}
		DrawSectionHeader(new Rect(num, num2, w - num * 2f, 30f), "SETTINGS");
		num2 += 40f;
		Rect r3 = default(Rect);
		((Rect)(ref r3))._002Ector(num, num2, w - num * 2f, 20f);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(18, 1);
		defaultInterpolatedStringHandler3.AppendLiteral("Click Interval: ");
		defaultInterpolatedStringHandler3.AppendFormatted(snowClickInterval * 1000f, "F0");
		defaultInterpolatedStringHandler3.AppendLiteral("ms");
		CustomLabel(r3, defaultInterpolatedStringHandler3.ToStringAndClear());
		num2 += 25f;
		snowClickInterval = GUI.HorizontalSlider(new Rect(num, num2, w - num * 2f, 20f), snowClickInterval, 0.01f, 0.1f);
		num2 += 40f;
		DrawSectionHeader(new Rect(num, num2, w - num * 2f, 30f), "HOTKEY");
		num2 += 40f;
		string text = (isListeningForAutoSnowHotkey ? "Press any key..." : ((object)(KeyCode)(ref autoSnowHotkey)).ToString());
		CustomLabel(new Rect(num, num2, 100f, 30f), "Toggle Key:");
		if (CustomButton(new Rect(num + 110f, num2, 150f, 30f), text, isListeningForAutoSnowHotkey))
		{
			isListeningForAutoSnowHotkey = true;
		}
		num2 += 50f;
		if (CustomButton(new Rect(num, num2, (w - num * 2f) / 2f - 5f, 40f), "Reset Counter"))
		{
			snowClickCount = 0;
			snowWidgetQueue.Clear();
		}
		num2 += 50f;
		DrawRect(new Rect(num, num2, w - num * 2f, 120f), new Color(0f, 0f, 0f, 0.3f));
		DrawBorder(new Rect(num, num2, w - num * 2f, 120f), new Color(0.4f, 0.6f, 0.8f, 0.5f), 1f);
		GUIStyle val = new GUIStyle(GUI.skin.label);
		val.fontSize = 11;
		val.normal.textColor = new Color(0.7f, 0.9f, 1f);
		val.wordWrap = true;
		string text2 = "Auto Snow Sculpture:\n- Scans for snow sculpture buttons\n- Clicks lit buttons automatically\n- Uses ExecuteEvents (no mouse move)\n- Default hotkey: F7";
		GUI.Label(new Rect(num + 10f, num2 + 10f, w - num * 2f - 20f, 100f), text2, val);
		lastContentHeights[5] = num2 + 160f;
	}

	private void DrawResourceContent(float w, float h)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected O, but got Unknown
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0538: Unknown result type (might be due to invalid IL or missing references)
		//IL_0562: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0608: Unknown result type (might be due to invalid IL or missing references)
		//IL_0640: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_073d: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0829: Unknown result type (might be due to invalid IL or missing references)
		//IL_089e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0915: Unknown result type (might be due to invalid IL or missing references)
		//IL_0953: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa7: Unknown result type (might be due to invalid IL or missing references)
		float num = 20f;
		float num2 = num;
		DrawSectionHeader(new Rect(num, num2, w - num * 2f, 30f), "AUTO RESOURCE FARM");
		num2 += 40f;
		if (isResourceFarmTeleport)
		{
			Rect r = default(Rect);
			((Rect)(ref r))._002Ector(num, num2, w - num * 2f, 20f);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 1);
			defaultInterpolatedStringHandler.AppendLiteral("Teleporting... Frames: ");
			defaultInterpolatedStringHandler.AppendFormatted(teleportFramesRemaining);
			CustomLabel(r, defaultInterpolatedStringHandler.ToStringAndClear());
			num2 += 25f;
		}
		DrawRect(new Rect(num, num2, w - num * 2f, 60f), new Color(0.3f, 0.1f, 0.1f, 0.4f));
		DrawBorder(new Rect(num, num2, w - num * 2f, 60f), Color.red, 1f);
		GUIStyle val = new GUIStyle(GUI.skin.label);
		val.fontSize = 12;
		val.normal.textColor = new Color(1f, 0.3f, 0.3f);
		val.wordWrap = true;
		GUI.Label(new Rect(num + 10f, num2 + 5f, w - num * 2f - 20f, 50f), "WARNING: Hold AXE/PICKAXE before enabling! If your tool breaks, repair it manually. This bot teleports & presses F.", val);
		num2 += 70f;
		if (CustomButton(new Rect(num, num2, w - num * 2f, 40f), autoResourceFarmEnabled ? "[STOP] RESOURCE FARM" : "[START] RESOURCE FARM", autoResourceFarmEnabled))
		{
			ToggleResourceFarm();
		}
		num2 += 50f;
		DrawRect(new Rect(num, num2, w - num * 2f, 100f), new Color(0f, 0f, 0f, 0.3f));
		DrawBorder(new Rect(num, num2, w - num * 2f, 100f), new Color(0.3f, 0.6f, 0.8f, 0.5f), 1f);
		string status = GetStatus();
		CustomLabel(new Rect(num + 10f, num2 + 10f, w / 2f, 20f), "Status: " + status);
		Rect r2 = default(Rect);
		((Rect)(ref r2))._002Ector(num + w / 2f, num2 + 10f, w / 2f, 20f);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(12, 2);
		defaultInterpolatedStringHandler2.AppendLiteral("Resources: ");
		defaultInterpolatedStringHandler2.AppendFormatted(visitedResourceMarkerIndices.Count);
		defaultInterpolatedStringHandler2.AppendLiteral("/");
		defaultInterpolatedStringHandler2.AppendFormatted(resourceMarkerPositions.Count);
		CustomLabel(r2, defaultInterpolatedStringHandler2.ToStringAndClear());
		num2 += 25f;
		Rect r3 = default(Rect);
		((Rect)(ref r3))._002Ector(num + 10f, num2 + 10f, w / 2f, 20f);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(11, 1);
		defaultInterpolatedStringHandler3.AppendLiteral("F Presses: ");
		defaultInterpolatedStringHandler3.AppendFormatted(resourceClickCount);
		CustomLabel(r3, defaultInterpolatedStringHandler3.ToStringAndClear());
		Rect r4 = default(Rect);
		((Rect)(ref r4))._002Ector(num + w / 2f, num2 + 10f, w / 2f, 20f);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(11, 1);
		defaultInterpolatedStringHandler4.AppendLiteral("Cooldown: ");
		defaultInterpolatedStringHandler4.AppendFormatted(resourceTeleportCooldown, "F1");
		defaultInterpolatedStringHandler4.AppendLiteral("s");
		CustomLabel(r4, defaultInterpolatedStringHandler4.ToStringAndClear());
		num2 += 25f;
		if (resourceJustArrived)
		{
			float num3 = Time.unscaledTime - resourceArrivalTime;
			float value = resourceClickDuration - num3;
			if (num3 < resourceArrivalDelay)
			{
				Rect r5 = default(Rect);
				((Rect)(ref r5))._002Ector(num + 10f, num2 + 10f, w - 20f, 20f);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(12, 1);
				defaultInterpolatedStringHandler5.AppendLiteral("Waiting... ");
				defaultInterpolatedStringHandler5.AppendFormatted(resourceArrivalDelay - num3, "F1");
				defaultInterpolatedStringHandler5.AppendLiteral("s");
				CustomLabel(r5, defaultInterpolatedStringHandler5.ToStringAndClear());
			}
			else
			{
				Rect r6 = default(Rect);
				((Rect)(ref r6))._002Ector(num + 10f, num2 + 10f, w - 20f, 20f);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler6 = new DefaultInterpolatedStringHandler(15, 1);
				defaultInterpolatedStringHandler6.AppendLiteral("PRESSING F... ");
				defaultInterpolatedStringHandler6.AppendFormatted(value, "F1");
				defaultInterpolatedStringHandler6.AppendLiteral("s");
				CustomLabel(r6, defaultInterpolatedStringHandler6.ToStringAndClear());
			}
		}
		num2 += 60f;
		DrawSectionHeader(new Rect(num, num2, w - num * 2f, 30f), "SETTINGS");
		num2 += 40f;
		Rect r7 = default(Rect);
		((Rect)(ref r7))._002Ector(num, num2, w / 2f, 20f);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler7 = new DefaultInterpolatedStringHandler(11, 1);
		defaultInterpolatedStringHandler7.AppendLiteral("TP Delay: ");
		defaultInterpolatedStringHandler7.AppendFormatted(resourceTeleportCooldown, "F1");
		defaultInterpolatedStringHandler7.AppendLiteral("s");
		CustomLabel(r7, defaultInterpolatedStringHandler7.ToStringAndClear());
		resourceTeleportCooldown = GUI.HorizontalSlider(new Rect(num, num2 + 25f, w / 2f - 10f, 20f), resourceTeleportCooldown, 2f, 15f);
		Rect r8 = default(Rect);
		((Rect)(ref r8))._002Ector(num + w / 2f, num2, w / 2f, 20f);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler8 = new DefaultInterpolatedStringHandler(13, 1);
		defaultInterpolatedStringHandler8.AppendLiteral("Click Time: ");
		defaultInterpolatedStringHandler8.AppendFormatted(resourceClickDuration, "F1");
		defaultInterpolatedStringHandler8.AppendLiteral("s");
		CustomLabel(r8, defaultInterpolatedStringHandler8.ToStringAndClear());
		resourceClickDuration = GUI.HorizontalSlider(new Rect(num + w / 2f, num2 + 25f, w / 2f - 30f, 20f), resourceClickDuration, 1f, 10f);
		num2 += 50f;
		DrawSectionHeader(new Rect(num, num2, w - num * 2f, 30f), "RESOURCES TO FARM");
		num2 += 40f;
		float num4 = (w - num * 2f - 10f) / 2f;
		Rect rect = default(Rect);
		((Rect)(ref rect))._002Ector(num, num2, num4, 30f);
		bool value2 = farmRocks;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler9 = new DefaultInterpolatedStringHandler(8, 1);
		defaultInterpolatedStringHandler9.AppendLiteral("Rocks (");
		defaultInterpolatedStringHandler9.AppendFormatted(GetResourceAvailableCount(rockCooldowns, RockPositions.Length));
		defaultInterpolatedStringHandler9.AppendLiteral(")");
		farmRocks = CustomToggle(rect, value2, defaultInterpolatedStringHandler9.ToStringAndClear());
		Rect rect2 = default(Rect);
		((Rect)(ref rect2))._002Ector(num + num4 + 10f, num2, num4, 30f);
		bool value3 = farmOres;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler10 = new DefaultInterpolatedStringHandler(7, 1);
		defaultInterpolatedStringHandler10.AppendLiteral("Ores (");
		defaultInterpolatedStringHandler10.AppendFormatted(GetResourceAvailableCount(oreCooldowns, OrePositions.Length));
		defaultInterpolatedStringHandler10.AppendLiteral(")");
		farmOres = CustomToggle(rect2, value3, defaultInterpolatedStringHandler10.ToStringAndClear());
		num2 += 35f;
		Rect rect3 = default(Rect);
		((Rect)(ref rect3))._002Ector(num, num2, num4, 30f);
		bool value4 = farmTrees;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler11 = new DefaultInterpolatedStringHandler(8, 1);
		defaultInterpolatedStringHandler11.AppendLiteral("Trees (");
		defaultInterpolatedStringHandler11.AppendFormatted(GetResourceAvailableCount(treeCooldowns, TreePositions.Length));
		defaultInterpolatedStringHandler11.AppendLiteral(")");
		farmTrees = CustomToggle(rect3, value4, defaultInterpolatedStringHandler11.ToStringAndClear());
		Rect rect4 = default(Rect);
		((Rect)(ref rect4))._002Ector(num + num4 + 10f, num2, num4, 30f);
		bool value5 = farmRareTrees;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler12 = new DefaultInterpolatedStringHandler(13, 1);
		defaultInterpolatedStringHandler12.AppendLiteral("Rare Trees (");
		defaultInterpolatedStringHandler12.AppendFormatted(GetResourceAvailableCount(rareTreeCooldowns, RareTreePositions.Length));
		defaultInterpolatedStringHandler12.AppendLiteral(")");
		farmRareTrees = CustomToggle(rect4, value5, defaultInterpolatedStringHandler12.ToStringAndClear());
		num2 += 35f;
		Rect rect5 = default(Rect);
		((Rect)(ref rect5))._002Ector(num, num2, num4, 30f);
		bool value6 = farmAppleTrees;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler13 = new DefaultInterpolatedStringHandler(8, 1);
		defaultInterpolatedStringHandler13.AppendLiteral("Apple (");
		defaultInterpolatedStringHandler13.AppendFormatted(GetResourceAvailableCount(appleTreeCooldowns, AppleTreePositions.Length));
		defaultInterpolatedStringHandler13.AppendLiteral(")");
		farmAppleTrees = CustomToggle(rect5, value6, defaultInterpolatedStringHandler13.ToStringAndClear());
		Rect rect6 = default(Rect);
		((Rect)(ref rect6))._002Ector(num + num4 + 10f, num2, num4, 30f);
		bool value7 = farmOrangeTrees;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler14 = new DefaultInterpolatedStringHandler(9, 1);
		defaultInterpolatedStringHandler14.AppendLiteral("Orange (");
		defaultInterpolatedStringHandler14.AppendFormatted(GetResourceAvailableCount(orangeTreeCooldowns, OrangeTreePositions.Length));
		defaultInterpolatedStringHandler14.AppendLiteral(")");
		farmOrangeTrees = CustomToggle(rect6, value7, defaultInterpolatedStringHandler14.ToStringAndClear());
		num2 += 40f;
		float num5 = (w - num * 2f - 20f) / 3f;
		if (CustomButton(new Rect(num, num2, num5, 30f), "Select All"))
		{
			farmRocks = (farmOres = (farmTrees = (farmRareTrees = (farmAppleTrees = (farmOrangeTrees = true)))));
			UpdateResourceMarkerPositions();
		}
		if (CustomButton(new Rect(num + num5 + 10f, num2, num5, 30f), "Only Mining"))
		{
			farmRocks = (farmOres = true);
			farmTrees = (farmRareTrees = (farmAppleTrees = (farmOrangeTrees = false)));
			UpdateResourceMarkerPositions();
		}
		if (CustomButton(new Rect(num + num5 * 2f + 20f, num2, num5, 30f), "Only Chopping"))
		{
			farmTrees = (farmRareTrees = (farmAppleTrees = (farmOrangeTrees = true)));
			farmRocks = (farmOres = false);
			UpdateResourceMarkerPositions();
		}
		num2 += 40f;
		if (CustomButton(new Rect(num, num2, w - num * 2f, 30f), "RESET ALL COOLDOWNS"))
		{
			ResetAllCooldowns();
		}
		num2 += 40f;
		lastContentHeights[7] = num2 + 50f;
	}

	private void DrawFishingContent(float w, float h)
	{
		float num = 20f;
		float y = num;
		if (autoFishUI != null)
		{
			float num2 = autoFishUI.RenderUI(num, y, w - num * 2f);
			lastContentHeights[8] = num2 + num * 2f + 50f;
		}
	}

	private void DrawBuildContent(float w, float h)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Expected O, but got Unknown
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		float num = 16f;
		float num2 = num;
		float num3 = w - num * 2f;
		DrawSectionHeader(new Rect(num, num2, num3, 32f), "FURNITURE PLACEMENT BYPASS");
		num2 += 40f;
		float num4 = 58f;
		DrawCard(new Rect(num, num2, num3, num4), new Color(0.95f, 0.93f, 1f, 1f));
		GUIStyle val = new GUIStyle(GUI.skin.label);
		val.fontStyle = (FontStyle)1;
		val.fontSize = 13;
		val.normal.textColor = new Color(0.94f, 0.92f, 1f, 1f);
		GUI.Label(new Rect(num + 14f, num2 + 8f, num3 - 100f, 20f), "Overlap Check Bypass", val);
		float num5 = 80f;
		BuildBypassActive = CustomToggle(new Rect(num + num3 - num5 - 12f, num2 + (num4 - 32f) / 2f, num5, 32f), BuildBypassActive, "");
		num2 += num4 + 12f;
		float num6 = 46f;
		Color val2 = (BuildBypassActive ? new Color(0.88f, 0.78f, 1f, 1f) : new Color(0.92f, 0.9f, 0.96f, 1f));
		DrawCard(new Rect(num, num2, num3, num6), val2);
		float num7 = 28f;
		float num8 = 70f;
		DrawStatusBadge(new Rect(num + 14f, num2 + (num6 - num7) / 2f, num8, num7), BuildBypassActive);
		GUIStyle val3 = new GUIStyle(GUI.skin.label);
		val3.fontSize = 12;
		val3.fontStyle = (FontStyle)1;
		val3.alignment = (TextAnchor)3;
		val3.normal.textColor = (BuildBypassActive ? new Color(0.28f, 0.04f, 0.52f) : new Color(0.5f, 0.46f, 0.58f));
		string text = (BuildBypassActive ? "Bypass ACTIVE — placing anywhere allowed" : "Bypass INACTIVE — normal collision rules");
		GUI.Label(new Rect(num + 14f + num8 + 10f, num2 + (num6 - 18f) / 2f, num3 - num8 - 40f, 18f), text, val3);
		num2 += num6 + 14f;
		lastContentHeights[6] = num2 + 50f;
	}

	private void DrawKeybindContent(float w, float h)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Expected O, but got Unknown
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		float num = 20f;
		float num2 = num;
		DrawSectionHeader(new Rect(num, num2, w - num * 2f, 30f), "KEYBINDING SETTINGS");
		num2 += 50f;
		CustomLabel(new Rect(num, num2, w - num * 2f, 20f), "Configure keybinds for controls (Click 'Change Key' then press key)");
		num2 += 30f;
		float num3 = w - num * 2f;
		float btnWidth = 120f;
		num2 = DrawKeybindRow(num, num2, num3, btnWidth, "Manual Speed Toggle:", manualSpeedToggleKey, "manualSpeedToggle");
		num2 += 45f;
		num2 = DrawKeybindRow(num, num2, num3, btnWidth, "Manual Speed +:", manualSpeedIncreaseKey, "manualSpeedIncrease");
		num2 += 45f;
		num2 = DrawKeybindRow(num, num2, num3, btnWidth, "Manual Speed -:", manualSpeedDecreaseKey, "manualSpeedDecrease");
		num2 += 45f;
		num2 = DrawKeybindRow(num, num2, num3, btnWidth, "Noclip Toggle:", noclipToggleKey, "noclipToggle");
		num2 += 60f;
		if (waitingForKey)
		{
			DrawRect(new Rect(num, num2, num3, 60f), new Color(0.1f, 0.7f, 0.85f, 0.3f));
			DrawBorder(new Rect(num, num2, num3, 60f), new Color(0.4f, 0.9f, 1f), 2f);
			GUIStyle val = new GUIStyle(GUI.skin.label);
			val.alignment = (TextAnchor)4;
			val.fontSize = 16;
			val.fontStyle = (FontStyle)1;
			val.normal.textColor = new Color(0.4f, 0.9f, 1f);
			GUI.Label(new Rect(num, num2, num3, 60f), "Press any key... (ESC to cancel)", val);
			num2 += 70f;
		}
		if (CustomButton(new Rect(num, num2, num3, 40f), "Reset to Default"))
		{
			ResetKeybindsToDefault();
			MelonLogger.Msg("[Keybinds] Reset to default");
		}
		lastContentHeights[3] = num2 + 50f;
	}

	private float DrawKeybindRow(float x, float y, float width, float btnWidth, string label, KeyCode currentKey, string actionId)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		CustomLabel(new Rect(x, y, width * 0.4f, 30f), label);
		string keyName = GetKeyName(currentKey);
		GUIStyle val = new GUIStyle(GUI.skin.label);
		val.alignment = (TextAnchor)3;
		val.fontSize = 14;
		val.normal.textColor = new Color(0.4f, 0.85f, 1f);
		GUI.Label(new Rect(x + width * 0.4f, y, width * 0.35f, 30f), keyName, val);
		bool flag = waitingForKey && currentBindingAction == actionId;
		if (CustomButton(new Rect(x + width - btnWidth, y, btnWidth, 30f), flag ? "..." : "Change Key", flag) && !waitingForKey)
		{
			waitingForKey = true;
			currentBindingAction = actionId;
		}
		return y + 30f;
	}

	private string GetKeyName(KeyCode key)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Invalid comparison between Unknown and I4
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Invalid comparison between Unknown and I4
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Invalid comparison between Unknown and I4
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected I4, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Invalid comparison between Unknown and I4
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		if ((int)key <= 27)
		{
			if ((int)key <= 9)
			{
				if ((int)key == 8)
				{
					return "Backspace";
				}
				if ((int)key == 9)
				{
					return "Tab";
				}
			}
			else
			{
				if ((int)key == 13)
				{
					return "Enter";
				}
				if ((int)key == 27)
				{
					return "Escape";
				}
			}
		}
		else if ((int)key <= 45)
		{
			if ((int)key == 32)
			{
				return "Space";
			}
			if ((int)key == 45)
			{
				return "- (Minus)";
			}
		}
		else
		{
			if ((int)key == 61)
			{
				return "= (Plus)";
			}
			KeyCode val = key;
			KeyCode val2 = val;
			switch (val2 - 303)
			{
			case 0:
				return "Right Shift";
			case 1:
				return "Left Shift";
			case 2:
				return "Right Ctrl";
			case 3:
				return "Left Ctrl";
			case 4:
				return "Right Alt";
			case 5:
				return "Left Alt";
			}
		}
		return ((object)(KeyCode)(ref key)).ToString();
	}

	private void ResetKeybindsToDefault()
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		manualSpeedToggleKey = (KeyCode)109;
		manualSpeedIncreaseKey = (KeyCode)61;
		manualSpeedDecreaseKey = (KeyCode)45;
		noclipToggleKey = (KeyCode)110;
		waitingForKey = false;
		currentBindingAction = "";
	}

	private KeyCode? DetectKeyPress()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Invalid comparison between Unknown and I4
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		foreach (object value in Enum.GetValues(typeof(KeyCode)))
		{
			KeyCode val = (KeyCode)value;
			if (Input.GetKeyDown(val) && ((int)val < 323 || (int)val > 329))
			{
				return val;
			}
		}
		return null;
	}

	private string GetSectionIcon(string title)
	{
		if (string.IsNullOrEmpty(title))
		{
			return "MD";
		}
		string text = title.ToUpperInvariant();
		if (text.Contains("AUTO DRAW") || text.Contains("DRAW"))
		{
			return "AD";
		}
		if (text.Contains("AUTO COOK") || text.Contains("COOK"))
		{
			return "CK";
		}
		if (text.Contains("AUTO FISH") || text.Contains("FISH"))
		{
			return "FS";
		}
		if (text.Contains("RESOURCE") || text.Contains("FARM"))
		{
			return "RS";
		}
		if (text.Contains("BUILD"))
		{
			return "BD";
		}
		if (text.Contains("TELEPORT"))
		{
			return "TP";
		}
		if (text.Contains("ESP"))
		{
			return "ES";
		}
		if (text.Contains("BUBBLE"))
		{
			return "BB";
		}
		if (text.Contains("SNOW"))
		{
			return "SN";
		}
		if (text.Contains("KEY"))
		{
			return "KB";
		}
		if (text.Contains("BULK"))
		{
			return "BK";
		}
		if (text.Contains("SETTING"))
		{
			return "ST";
		}
		if (text.Contains("STATUS"))
		{
			return "OK";
		}
		return "MD";
	}

	private void DrawSectionHeader(Rect rect, string title)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected O, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		DrawRoundedRect(rect, new Color(0.13f, 0.14f, 0.22f, 0.96f), 8);
		DrawBorder(rect, new Color(0.53f, 0.3f, 0.84f, 0.45f), 1f);
		Rect r = default(Rect);
		((Rect)(ref r))._002Ector(((Rect)(ref rect)).x + 8f, ((Rect)(ref rect)).y + 4f, ((Rect)(ref rect)).height - 8f, ((Rect)(ref rect)).height - 8f);
		DrawRoundedRect(r, new Color(0.41f, 0.2f, 0.74f, 0.96f), 6);
		Rect rect2 = default(Rect);
		((Rect)(ref rect2))._002Ector(((Rect)(ref r)).x + 3f, ((Rect)(ref r)).y + 3f, ((Rect)(ref r)).width - 6f, ((Rect)(ref r)).height - 6f);
		DrawIcon(rect2, GetSectionIcon(title));
		GUIStyle val = new GUIStyle(GUI.skin.label);
		val.alignment = (TextAnchor)3;
		val.fontStyle = (FontStyle)1;
		val.fontSize = 13;
		val.normal.textColor = new Color(0.94f, 0.92f, 1f, 1f);
		GUI.Label(new Rect(((Rect)(ref r)).xMax + 8f, ((Rect)(ref rect)).y, ((Rect)(ref rect)).width - ((Rect)(ref r)).width - 16f, ((Rect)(ref rect)).height), title, val);
	}

	public override void OnInitializeMelon()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		MelonLogger.Msg("Initializing HeartopiaComplete...");
		patrolJsonPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads", "Heartopia_Patrol.json");
		try
		{
			new Harmony("HeartopiaWEALLUNKNOWCHEATS").PatchAll();
			MelonLogger.Msg("Harmony Patches Applied Successfully!");
		}
		catch (Exception ex)
		{
			MelonLogger.Error("Failed to apply Harmony patches: " + ex.ToString());
		}
		if (!_buildPatchApplied)
		{
			ApplyBuildBypassPatches();
		}
		autoFish = new AutoFishLogic(() => FindPlayerRoot());
		autoFishFarm = new AutoFishFarm(autoFish, delegate(Vector3 pos)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			TeleportTo(pos);
		});
		autoFishUI = new AutoFishUI(autoFish, whiteTexture);
		autoFishUI.SetFarm(autoFishFarm);
		MelonLogger.Msg("AutoFish System Initialized.");
	}

	public override void OnDeinitializeMelon()
	{
		SetGameUiInputBlocked(blocked: false);
	}

	public override void OnUpdate()
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Expected O, but got Unknown
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0555: Unknown result type (might be due to invalid IL or missing references)
		//IL_055a: Unknown result type (might be due to invalid IL or missing references)
		//IL_055c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
		//IL_056c: Invalid comparison between Unknown and I4
		//IL_056e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0575: Invalid comparison between Unknown and I4
		//IL_0585: Unknown result type (might be due to invalid IL or missing references)
		//IL_0587: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0839: Unknown result type (might be due to invalid IL or missing references)
		//IL_0688: Unknown result type (might be due to invalid IL or missing references)
		//IL_068f: Invalid comparison between Unknown and I4
		//IL_08b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0929: Unknown result type (might be due to invalid IL or missing references)
		//IL_07af: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0780: Unknown result type (might be due to invalid IL or missing references)
		//IL_0785: Unknown result type (might be due to invalid IL or missing references)
		//IL_0792: Unknown result type (might be due to invalid IL or missing references)
		//IL_0751: Unknown result type (might be due to invalid IL or missing references)
		//IL_0756: Unknown result type (might be due to invalid IL or missing references)
		//IL_0763: Unknown result type (might be due to invalid IL or missing references)
		//IL_0722: Unknown result type (might be due to invalid IL or missing references)
		//IL_0727: Unknown result type (might be due to invalid IL or missing references)
		//IL_0734: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f89: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f2a: Invalid comparison between Unknown and I4
		//IL_0f3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e59: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e83: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_10cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1125: Unknown result type (might be due to invalid IL or missing references)
		//IL_1104: Unknown result type (might be due to invalid IL or missing references)
		//IL_1165: Unknown result type (might be due to invalid IL or missing references)
		//IL_1190: Unknown result type (might be due to invalid IL or missing references)
		//IL_1196: Unknown result type (might be due to invalid IL or missing references)
		//IL_119b: Unknown result type (might be due to invalid IL or missing references)
		//IL_11b2: Unknown result type (might be due to invalid IL or missing references)
		if (!_isValidSession)
		{
			return;
		}
		EnforceLauncherAlive();
		RetryBuildBypassPatch();
		UpdateMenuInputBlockState();
		if (OverridePlayerPosition && teleportFramesRemaining > 0)
		{
			teleportFramesRemaining--;
			GameObject val = GameObject.Find("p_player_skeleton(Clone)");
			if ((Object)(object)val != (Object)null)
			{
				val.transform.position = OverridePosition;
				Physics.SyncTransforms();
			}
			else
			{
				MelonLogger.Warning("[AutoFarm+TP] OnUpdate: Player 'p_player_skeleton(Clone)' not found!");
			}
			if (teleportFramesRemaining <= 0)
			{
				OverridePlayerPosition = false;
				if ((Object)(object)val != (Object)null)
				{
					CharacterController val2 = val.GetComponent<CharacterController>();
					if ((Object)(object)val2 == (Object)null)
					{
						val2 = val.GetComponentInParent<CharacterController>();
					}
					if ((Object)(object)val2 != (Object)null)
					{
						((Collider)val2).enabled = true;
						MelonLogger.Msg("[AutoFarm+TP] CharacterController Re-enabled.");
					}
				}
				if (isResourceFarmTeleport)
				{
					if (isRepairing || isAutoRepairRunning)
					{
						isResourceFarmTeleport = false;
						MelonLogger.Msg("[AutoRepair] Blocked resource farm teleport arrival during repair");
					}
					else
					{
						OnTeleportArrivedResource();
					}
				}
			}
		}
		UpdateResourceFarm();
		if (showMeteoriteESP)
		{
			ScanMeteorites();
		}
		GameObject val3 = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Tip/TipPanel(Clone)/BottomDialogPanel(Clone)");
		if ((Object)(object)val3 != (Object)null && val3.activeInHierarchy)
		{
			bottomDialogClickTimer += Time.unscaledDeltaTime;
			if (bottomDialogClickTimer >= 0.3f)
			{
				bottomDialogClickTimer = 0f;
				float num = (float)Screen.width / 2f;
				float num2 = (float)Screen.height * 0.92f;
				PointerEventData val4 = new PointerEventData(EventSystem.current);
				val4.position = new Vector2(num, num2);
				List<RaycastResult> val5 = new List<RaycastResult>();
				EventSystem.current.RaycastAll(val4, val5);
				Enumerator<RaycastResult> enumerator = val5.GetEnumerator();
				if (enumerator.MoveNext())
				{
					ExecuteEvents.Execute<IPointerClickHandler>(enumerator.Current.gameObject, (BaseEventData)(object)val4, ExecuteEvents.pointerClickHandler);
				}
			}
		}
		else
		{
			bottomDialogClickTimer = 0f;
		}
		CheckToolDurabilityToast();
		UpdateNoThrowRecovery();
		if (noThrowWaitingToRetry && Time.unscaledTime >= noThrowRetryTime)
		{
			noThrowWaitingToRetry = false;
			if (toolDurabilityDepleted && autoRepairOnDurability && !isRepairing && !isAutoRepairRunning)
			{
				isAutoRepairRunning = true;
				autoRepairUseCount = 0;
				autoRepairWaiting = false;
				StartRepair();
			}
		}
		if (Time.time - lastEnergyCheckTime >= 1f)
		{
			lastEnergyCheckTime = Time.time;
			if (TryReadEnergy(out var current, out var max))
			{
				currentEnergy = current;
				maxEnergy = max;
			}
		}
		if (toolDurabilityDepleted && autoRepairOnDurability && !isRepairing && !isAutoRepairRunning)
		{
			if (noThrowRecoveryActive || noThrowWaitingToRetry || noThrowPositionDetected)
			{
				MelonLogger.Msg($"[AutoRepair] Clearing stale noThrow state: active={noThrowRecoveryActive}, waiting={noThrowWaitingToRetry}, detected={noThrowPositionDetected}");
				noThrowRecoveryActive = false;
				noThrowWaitingToRetry = false;
				noThrowPositionDetected = false;
				noThrowRecoveryKeyIndex = -1;
			}
			StartAutoRepairFromDurability();
		}
		if (standaloneAutoEatEnabled && !isEating && !autoFarmEnabled && currentEnergy >= 0 && currentEnergy <= eatEnergyThreshold && selectedFoods.Count > 0)
		{
			StartAutoEatStandalone();
		}
		if (isRepairing)
		{
			ExecuteRepairStep();
		}
		if (isEating && !autoFarmEnabled)
		{
			ExecuteEatStep();
		}
		if (foodRescanPending && Time.unscaledTime >= foodRescanTime)
		{
			foodRescanPending = false;
			selectedFoods.RemoveAll((string f) => !discoveredItems.Contains(f));
		}
		if (autoFish != null)
		{
			autoFish.Update();
			autoFish.HandleHotkeyInput();
		}
		if (autoFishFarm != null)
		{
			autoFishFarm.Update();
		}
		if (isListeningForResourceFarmHotkey)
		{
			IEnumerator enumerator2 = Enum.GetValues(typeof(KeyCode)).GetEnumerator();
			while (enumerator2.MoveNext())
			{
				object current2 = enumerator2.Current;
				KeyCode val6 = (KeyCode)current2;
				if (Input.GetKeyDown(val6) && (int)val6 != 323 && (int)val6 != 324)
				{
					autoResourceFarmHotkey = val6;
					isListeningForResourceFarmHotkey = false;
					MelonLogger.Msg($"[ResourceFarm] Hotkey set to: {autoResourceFarmHotkey}");
					break;
				}
			}
		}
		else if (Input.GetKeyDown(autoResourceFarmHotkey) && !isListeningForResourceFarmHotkey)
		{
			ToggleResourceFarm();
		}
		if (Input.GetKeyDown((KeyCode)277))
		{
			showMenu = !showMenu;
			if (!showMenu)
			{
				menuInputCapture = false;
				SetGameUiInputBlocked(blocked: false);
			}
		}
		if (Input.GetKeyDown((KeyCode)261))
		{
			ToggleRadar();
		}
		if (waitingForKey)
		{
			KeyCode? val7 = DetectKeyPress();
			if (val7.HasValue)
			{
				if ((int)val7.Value == 27)
				{
					waitingForKey = false;
					currentBindingAction = "";
					MelonLogger.Msg("[Keybinds] Rebinding cancelled");
				}
				else
				{
					switch (currentBindingAction)
					{
					case "noclipToggle":
						noclipToggleKey = val7.Value;
						MelonLogger.Msg("[Keybinds] Noclip Toggle set to " + GetKeyName(val7.Value));
						break;
					case "manualSpeedDecrease":
						manualSpeedDecreaseKey = val7.Value;
						MelonLogger.Msg("[Keybinds] Manual Speed Decrease set to " + GetKeyName(val7.Value));
						break;
					case "manualSpeedIncrease":
						manualSpeedIncreaseKey = val7.Value;
						MelonLogger.Msg("[Keybinds] Manual Speed Increase set to " + GetKeyName(val7.Value));
						break;
					case "manualSpeedToggle":
						manualSpeedToggleKey = val7.Value;
						MelonLogger.Msg("[Keybinds] Manual Speed Toggle set to " + GetKeyName(val7.Value));
						break;
					}
					waitingForKey = false;
					currentBindingAction = "";
				}
			}
		}
		else
		{
			if (Input.GetKeyDown(manualSpeedToggleKey))
			{
				manualSpeedEnabled = !manualSpeedEnabled;
				MelonLogger.Msg("[Keybind] Manual Speed: " + (manualSpeedEnabled ? "ON" : "OFF"));
			}
			if (Input.GetKeyDown(manualSpeedIncreaseKey))
			{
				manualGameSpeed = Mathf.Clamp(manualGameSpeed + 0.5f, 0.1f, 10f);
				MelonLogger.Msg($"[Keybind] Manual Speed: {manualGameSpeed:F1}x");
			}
			if (Input.GetKeyDown(manualSpeedDecreaseKey))
			{
				manualGameSpeed = Mathf.Clamp(manualGameSpeed - 0.5f, 0.1f, 10f);
				MelonLogger.Msg($"[Keybind] Manual Speed: {manualGameSpeed:F1}x");
			}
			if (Input.GetKeyDown(noclipToggleKey))
			{
				noClipEnabled = !noClipEnabled;
				MelonLogger.Msg("[Keybind] Noclip: " + (noClipEnabled ? "ON" : "OFF"));
			}
		}
		if (noClipEnabled && !wasNoClipEnabled)
		{
			wasNoClipEnabled = true;
			GameObject val8 = FindPlayerRoot();
			if ((Object)(object)val8 != (Object)null)
			{
				DumpComponents(val8);
			}
		}
		float num3 = 1f;
		if (autoCookEnabled)
		{
			num3 = cookGameSpeed;
		}
		else if (autoFarmEnabled)
		{
			num3 = farmGameSpeed;
			teleportCooldown = teleportDelaySeconds;
		}
		else if (manualSpeedEnabled)
		{
			num3 = manualGameSpeed;
		}
		if (Math.Abs(Time.timeScale - num3) > 0.05f)
		{
			Time.timeScale = num3;
		}
		if (autoFarmEnabled)
		{
			if (isWaitingAfterCollect)
			{
				if (Time.time > nextFarmTime)
				{
					nextFarmTime = Time.time + 0.1f;
					if (TryCollectItem())
					{
						itemsCollectedAtSpot++;
						postCollectWaitTime = Time.time;
						MelonLogger.Msg($"[AutoFarm] + Found another item! Total: {itemsCollectedAtSpot}");
					}
				}
				if (Time.time - postCollectWaitTime > 2f)
				{
					MelonLogger.Msg($"[AutoFarm] ✓ Collected {itemsCollectedAtSpot} items, moving to next");
					isWaitingAfterCollect = false;
					lastTeleportTime = Time.time;
				}
			}
			else if (isWaitingForCollection)
			{
				if (Time.time > nextFarmTime)
				{
					nextFarmTime = Time.time + farmPeriod;
					collectAttempts++;
					if (TryCollectItem())
					{
						MelonLogger.Msg($"[AutoFarm] ✓ Found item at attempt {collectAttempts}");
						isWaitingForCollection = false;
						isWaitingAfterCollect = true;
						itemsCollectedAtSpot = 1;
						postCollectWaitTime = Time.time;
					}
					else if (collectAttempts >= 6 || Time.time - waitForCollectStartTime > waitForCollectTimeout)
					{
						MelonLogger.Msg($"[AutoFarm] ✗ No button after {collectAttempts} attempts, skipping");
						isWaitingForCollection = false;
						lastTeleportTime = Time.time;
					}
				}
			}
			else if (!isHoldingPosition && Time.time - lastTeleportTime > teleportCooldown)
			{
				UpdateMarkerPositionsList();
				if (markerPositions.Count > 0)
				{
					TeleportToNextMarker();
					isWaitingForCollection = true;
					waitForCollectStartTime = Time.time;
					collectAttempts = 0;
					itemsCollectedAtSpot = 0;
					nextFarmTime = Time.time + 0.2f;
				}
			}
		}
		if (autoCookEnabled && Time.time > nextCookTime)
		{
			nextCookTime = Time.time + cookPeriod;
			RunSpamClicker();
		}
		if (autoBubbleEnabled && !wasAutoBubbleEnabled)
		{
			wasNoclipEnabledBeforeBubble = noClipEnabled;
			noClipEnabled = true;
			MelonLogger.Msg("[Auto Bubble] Enabled - Noclip auto-enabled");
		}
		if (!autoBubbleEnabled && wasAutoBubbleEnabled)
		{
			noClipEnabled = wasNoclipEnabledBeforeBubble;
			currentBubbleIndex = 0;
			activeBubbles.Clear();
			MelonLogger.Msg("[Auto Bubble] Disabled - Noclip restored");
		}
		wasAutoBubbleEnabled = autoBubbleEnabled;
		if (autoBubbleEnabled)
		{
			if (Time.time - lastBubbleScanTime > 0.5f)
			{
				ScanForBubbles();
				lastBubbleScanTime = Time.time;
			}
			if (activeBubbles.Count > 0 && Time.time - lastTeleportTime > 0.3f)
			{
				if (currentBubbleIndex >= activeBubbles.Count)
				{
					currentBubbleIndex = 0;
				}
				GameObject val9 = activeBubbles[currentBubbleIndex];
				if ((Object)(object)val9 != (Object)null)
				{
					Vector3 position = val9.transform.position;
					GameObject val10 = FindPlayerRoot();
					if ((Object)(object)val10 != (Object)null)
					{
						if (Vector3.Distance(val10.transform.position, position) < bubbleCollectionRadius)
						{
							currentBubbleIndex++;
							lastTeleportTime = Time.time;
						}
						else
						{
							TeleportTo(position);
							lastTeleportTime = Time.time;
						}
					}
				}
				else
				{
					currentBubbleIndex++;
				}
			}
		}
		if (isListeningForAutoSnowHotkey)
		{
			IEnumerator enumerator3 = Enum.GetValues(typeof(KeyCode)).GetEnumerator();
			while (enumerator3.MoveNext())
			{
				object current3 = enumerator3.Current;
				KeyCode val11 = (KeyCode)current3;
				if (Input.GetKeyDown(val11) && (int)val11 != 27)
				{
					autoSnowHotkey = val11;
					isListeningForAutoSnowHotkey = false;
					MelonLogger.Msg($"[AutoSnow] Hotkey set to: {val11}");
					break;
				}
			}
		}
		else if (Input.GetKeyDown(autoSnowHotkey))
		{
			autoSnowEnabled = !autoSnowEnabled;
			if (!autoSnowEnabled)
			{
				snowWidgetQueue.Clear();
			}
			MelonLogger.Msg("[AutoSnow] " + (autoSnowEnabled ? "ENABLED" : "DISABLED"));
		}
		if (autoSnowEnabled)
		{
			RunAutoSnowLogic();
		}
		RunBypassLogic(bypassEnabled);
		if (isRadarActive)
		{
			if (Time.time - lastScanTime > 5f)
			{
				RunRadar();
				lastScanTime = Time.time;
			}
			UpdateMarkers();
		}
		if (!isHoldingPosition || !((Object)(object)heldPlayer != (Object)null))
		{
			return;
		}
		CharacterController val12 = heldPlayer.GetComponent<CharacterController>();
		if ((Object)(object)val12 == (Object)null)
		{
			val12 = heldPlayer.GetComponentInParent<CharacterController>();
		}
		if ((Object)(object)val12 == (Object)null)
		{
			val12 = heldPlayer.GetComponentInChildren<CharacterController>();
		}
		if ((Object)(object)val12 != (Object)null)
		{
			Vector3 val13 = holdTargetPos - ((Component)val12).transform.position;
			if (((Vector3)(ref val13)).magnitude > 0.5f)
			{
				((Collider)val12).enabled = false;
				((Component)val12).transform.position = holdTargetPos;
				((Collider)val12).enabled = true;
			}
		}
		heldPlayer.transform.position = holdTargetPos;
		GameObject val14 = GameObject.Find("p_player_skeleton(Clone)");
		if ((Object)(object)val14 != (Object)null && (Object)(object)val14 != (Object)(object)heldPlayer)
		{
			val14.transform.position = holdTargetPos;
		}
		if ((Object)(object)heldCamera != (Object)null)
		{
			((Component)heldCamera).transform.position = holdTargetPos + holdCameraOffset;
			((Component)heldCamera).transform.rotation = holdCameraRotation;
		}
	}

	public override void OnFixedUpdate()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (isHoldingPosition && (Object)(object)heldPlayer != (Object)null)
		{
			heldPlayer.transform.position = holdTargetPos;
			Physics.SyncTransforms();
		}
	}

	private void TeleportTo(Vector3 targetPos)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		MelonLogger.Msg($"[AutoFarm+TP] TeleportTo called. Target: {targetPos}");
		OverridePosition = targetPos;
		OverridePlayerPosition = true;
		teleportFramesRemaining = 10;
		GameObject val = FindPlayerRoot();
		if ((Object)(object)val == (Object)null)
		{
			val = GameObject.Find("p_player_skeleton(Clone)");
		}
		if ((Object)(object)val != (Object)null)
		{
			CharacterController val2 = val.GetComponent<CharacterController>();
			if ((Object)(object)val2 == (Object)null)
			{
				val2 = val.GetComponentInParent<CharacterController>();
			}
			if ((Object)(object)val2 == (Object)null)
			{
				val2 = val.GetComponentInChildren<CharacterController>();
			}
			if ((Object)(object)val2 != (Object)null)
			{
				((Collider)val2).enabled = false;
				MelonLogger.Msg("[AutoFarm+TP] Disabled CharacterController (Immediate).");
			}
			val.transform.position = targetPos;
			if ((Object)(object)val2 != (Object)null)
			{
				Physics.SyncTransforms();
			}
		}
		else
		{
			MelonLogger.Error("[AutoFarm+TP] Player NOT FOUND via FindPlayerRoot or Fallback!");
		}
	}

	private void TeleportToNextMarker()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		if (markerPositions.Count == 0)
		{
			return;
		}
		GameObject val = FindPlayerRoot();
		if ((Object)(object)val == (Object)null)
		{
			MelonLogger.Warning("[AutoFarm+TP] Player not found!");
			return;
		}
		Vector3 position = val.transform.position;
		if (!hasStartPosition)
		{
			startPosition = position;
			hasStartPosition = true;
			currentMarkerIndex = 0;
			visitedIndices.Clear();
			lastTargetPos = Vector3.zero;
			MelonLogger.Msg($"[AutoFarm+TP] Saved start position: ({startPosition.x:F1}, {startPosition.y:F1}, {startPosition.z:F1})");
		}
		int num = -1;
		int num2 = currentMarkerIndex;
		for (int i = 0; i < markerPositions.Count; i++)
		{
			int num3 = (num2 + i) % markerPositions.Count;
			if (!visitedIndices.Contains(num3))
			{
				num = num3;
				break;
			}
		}
		if (num == -1)
		{
			visitedIndices.Clear();
			num = 0;
			MelonLogger.Msg("[AutoFarm] ✓ Cycle complete! Restarting from position 1");
		}
		visitedIndices.Add(num);
		currentMarkerIndex = num;
		Vector3 markerPos = markerPositions[currentMarkerIndex];
		Vector3 targetPos = FindGroundPosition(markerPos);
		isReturningToStart = false;
		MelonLogger.Msg($"[AutoFarm+TP] Sequential: {currentMarkerIndex + 1}/{markerPositions.Count} (Visited: {visitedIndices.Count})");
		TeleportTo(targetPos);
		lastTargetPos = markerPos;
	}

	private GameObject FindPlayerRoot()
	{
		string[] array = new string[6] { "LocalPlayer", "Player(Clone)", "p_player(Clone)", "PlayerController(Clone)", "Character(Clone)", "p_player_skeleton(Clone)" };
		for (int i = 0; i < array.Length; i++)
		{
			GameObject val = GameObject.Find(array[i]);
			if ((Object)(object)val != (Object)null)
			{
				CharacterController componentInParent = val.GetComponentInParent<CharacterController>();
				if ((Object)(object)componentInParent != (Object)null)
				{
					return ((Component)componentInParent).gameObject;
				}
				return val;
			}
		}
		foreach (CharacterController item in Object.FindObjectsOfType<CharacterController>())
		{
			string text = ((Object)((Component)item).gameObject).name.ToLower();
			if (text.Contains("player") || text.Contains("character") || text.Contains("local"))
			{
				return ((Component)item).gameObject;
			}
		}
		return GameObject.Find("p_player_skeleton(Clone)");
	}

	private Vector3 FindGroundPosition(Vector3 markerPos)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = markerPos + new Vector3(0f, 10f, 0f);
		RaycastHit val2 = default(RaycastHit);
		if (Physics.Raycast(val, Vector3.down, ref val2, 20f))
		{
			return ((RaycastHit)(ref val2)).point + new Vector3(0f, 0.1f, 0f);
		}
		if (Physics.Raycast(markerPos, Vector3.down, ref val2, 10f))
		{
			return ((RaycastHit)(ref val2)).point + new Vector3(0f, 0.1f, 0f);
		}
		if (Physics.SphereCast(val, 0.5f, Vector3.down, ref val2, 20f))
		{
			return ((RaycastHit)(ref val2)).point + new Vector3(0f, 0.1f, 0f);
		}
		return markerPos + new Vector3(0f, 0.1f, 0f);
	}

	private void ForceRelease()
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		if (!isHoldingPosition)
		{
			return;
		}
		if ((Object)(object)heldPlayer != (Object)null)
		{
			CharacterController val = heldPlayer.GetComponent<CharacterController>();
			if ((Object)(object)val == (Object)null)
			{
				val = heldPlayer.GetComponentInParent<CharacterController>();
			}
			if ((Object)(object)val != (Object)null)
			{
				((Collider)val).enabled = false;
				((Component)val).transform.position = holdTargetPos;
				Physics.SyncTransforms();
				((Collider)val).enabled = true;
			}
			heldPlayer.transform.position = holdTargetPos;
			if ((Object)(object)heldCamera != (Object)null)
			{
				((Component)heldCamera).transform.position = holdTargetPos + holdCameraOffset;
				((Component)heldCamera).transform.rotation = holdCameraRotation;
			}
			Physics.SyncTransforms();
			MelonLogger.Msg($"[AutoFarm+TP] Released at ({heldPlayer.transform.position.x:F1}, {heldPlayer.transform.position.y:F1}, {heldPlayer.transform.position.z:F1})");
		}
		isHoldingPosition = false;
		heldPlayer = null;
		heldCamera = null;
	}

	private void UpdateMarkerPositionsList()
	{
		__c__DisplayClass337_0 A_ = default(__c__DisplayClass337_0);
		A_.__4__this = this;
		markerPositions.Clear();
		now = Time.time;
		if (targetBlueberries)
		{
			UpdateMarkerPositionsList_AddValid(blueberryPositions, blueberryCooldowns, out A_);
		}
		if (targetRaspberries)
		{
			UpdateMarkerPositionsList_AddValid(raspberryPositions, raspberryCooldowns, out A_);
		}
		if (targetMushrooms)
		{
			switch (selectedMushroomType)
			{
			case 0:
				UpdateMarkerPositionsList_AddValid(blackTrufflePositions, blackTruffleCooldowns, out A_);
				break;
			case 1:
				UpdateMarkerPositionsList_AddValid(buttonMushroomPositions, buttonMushroomCooldowns, out A_);
				break;
			case 2:
				UpdateMarkerPositionsList_AddValid(oysterMushroomPositions, oysterMushroomCooldowns, out A_);
				break;
			case 3:
				UpdateMarkerPositionsList_AddValid(shiitakePositions, shiitakeCooldowns, out A_);
				break;
			case 4:
				UpdateMarkerPositionsList_AddValid(pennyBunPositions, pennyBunCooldowns, out A_);
				break;
			case 5:
				UpdateMarkerPositionsList_AddValid(blackTrufflePositions, blackTruffleCooldowns, out A_);
				UpdateMarkerPositionsList_AddValid(buttonMushroomPositions, buttonMushroomCooldowns, out A_);
				UpdateMarkerPositionsList_AddValid(oysterMushroomPositions, oysterMushroomCooldowns, out A_);
				UpdateMarkerPositionsList_AddValid(shiitakePositions, shiitakeCooldowns, out A_);
				UpdateMarkerPositionsList_AddValid(pennyBunPositions, pennyBunCooldowns, out A_);
				break;
			default:
				UpdateMarkerPositionsList_AddValid(blackTrufflePositions, blackTruffleCooldowns, out A_);
				break;
			}
		}
	}

	private void ScanForBubbles()
	{
		activeBubbles.Clear();
		foreach (GameObject item in Object.FindObjectsOfType<GameObject>())
		{
			if (!((Object)(object)item == (Object)null) && ((Object)item).name != null)
			{
				string text = ((Object)item).name.ToLower();
				if (text.Contains("p_bubble_bubble_") && text.Contains("(clone)"))
				{
					activeBubbles.Add(item);
				}
			}
		}
	}

	private void RunAutoSnowLogic()
	{
		float unscaledTime = Time.unscaledTime;
		if (snowWidgetQueue.Count > 0)
		{
			if (!(unscaledTime - lastSnowClickTime < snowClickInterval))
			{
				lastSnowClickTime = unscaledTime;
				GameObject val = snowWidgetQueue.Dequeue();
				if ((Object)(object)val != (Object)null && val.activeInHierarchy)
				{
					DirectClickSnowWidget(val);
					snowClickCount++;
				}
			}
		}
		else
		{
			if (unscaledTime - lastSnowClickTime < snowClickInterval)
			{
				return;
			}
			lastSnowClickTime = unscaledTime;
			try
			{
				GameObject val2 = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Status/SnowSculpturePanel(Clone)");
				if ((Object)(object)val2 == (Object)null || !val2.activeInHierarchy)
				{
					return;
				}
				foreach (Transform componentsInChild in val2.GetComponentsInChildren<Transform>(true))
				{
					if (!((Object)componentsInChild).name.Contains("SnowSculptureButtonWidget") || !((Component)componentsInChild).gameObject.activeInHierarchy)
					{
						continue;
					}
					Transform val3 = componentsInChild.Find("AniRoot@queuegroup");
					if ((Object)(object)val3 == (Object)null)
					{
						continue;
					}
					Transform val4 = val3.Find("Button");
					if (!((Object)(object)val4 == (Object)null) && ((Component)val4).gameObject.activeInHierarchy)
					{
						Transform val5 = val4.Find("Light@go");
						bool flag = (Object)(object)val5 != (Object)null && ((Component)val5).gameObject.activeInHierarchy;
						Transform val6 = val4.Find("Correct@go");
						bool flag2 = (Object)(object)val6 != (Object)null && ((Component)val6).gameObject.activeInHierarchy;
						if (flag && !flag2)
						{
							snowWidgetQueue.Enqueue(((Component)componentsInChild).gameObject);
						}
					}
				}
			}
			catch (Exception ex)
			{
				MelonLogger.Warning("[AutoSnow] Error: " + ex.Message);
			}
		}
	}

	private void DirectClickSnowWidget(GameObject widgetObj)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			RectTransform component = widgetObj.GetComponent<RectTransform>();
			Vector2 zero = Vector2.zero;
			if ((Object)(object)component != (Object)null)
			{
				Vector3 position = ((Transform)component).position;
				((Vector2)(ref zero))._002Ector(position.x, position.y);
			}
			PointerEventData val = new PointerEventData(EventSystem.current);
			val.button = (InputButton)0;
			val.position = zero;
			val.pressPosition = zero;
			val.pointerPress = widgetObj;
			val.rawPointerPress = widgetObj;
			val.pointerEnter = widgetObj;
			val.clickCount = 1;
			val.eligibleForClick = true;
			GraphicRaycaster componentInParent = widgetObj.GetComponentInParent<GraphicRaycaster>();
			val.pointerCurrentRaycast = new RaycastResult
			{
				gameObject = widgetObj,
				module = (BaseRaycaster)(object)componentInParent,
				screenPosition = zero
			};
			val.pointerPressRaycast = val.pointerCurrentRaycast;
			ExecuteEvents.Execute<IPointerEnterHandler>(widgetObj, (BaseEventData)(object)val, ExecuteEvents.pointerEnterHandler);
			ExecuteEvents.Execute<IPointerDownHandler>(widgetObj, (BaseEventData)(object)val, ExecuteEvents.pointerDownHandler);
			ExecuteEvents.Execute<IPointerUpHandler>(widgetObj, (BaseEventData)(object)val, ExecuteEvents.pointerUpHandler);
			ExecuteEvents.Execute<IPointerClickHandler>(widgetObj, (BaseEventData)(object)val, ExecuteEvents.pointerClickHandler);
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[AutoSnow] Widget click error: " + ex.Message);
		}
	}

	private void SetCooldownForNearest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		playerPos = Vector3.zero;
		GameObject val = FindPlayerRoot();
		if ((Object)(object)val != (Object)null)
		{
			playerPos = val.transform.position;
		}
		else
		{
			if (!((Object)(object)heldPlayer != (Object)null))
			{
				return;
			}
			playerPos = heldPlayer.transform.position;
		}
		setCooldown = Time.time + 125f;
		__c__DisplayClass341_0 A_;
		if (targetBlueberries)
		{
			__SetCooldownForNearest__g__CheckAndSet(blueberryPositions, blueberryCooldowns, out A_);
		}
		if (targetRaspberries)
		{
			__SetCooldownForNearest__g__CheckAndSet(raspberryPositions, raspberryCooldowns, out A_);
		}
		if (targetMushrooms)
		{
			switch (selectedMushroomType)
			{
			case 0:
				__SetCooldownForNearest__g__CheckAndSet(blackTrufflePositions, blackTruffleCooldowns, out A_);
				break;
			case 1:
				__SetCooldownForNearest__g__CheckAndSet(buttonMushroomPositions, buttonMushroomCooldowns, out A_);
				break;
			case 2:
				__SetCooldownForNearest__g__CheckAndSet(oysterMushroomPositions, oysterMushroomCooldowns, out A_);
				break;
			case 3:
				__SetCooldownForNearest__g__CheckAndSet(shiitakePositions, shiitakeCooldowns, out A_);
				break;
			case 4:
				__SetCooldownForNearest__g__CheckAndSet(pennyBunPositions, pennyBunCooldowns, out A_);
				break;
			case 5:
				__SetCooldownForNearest__g__CheckAndSet(blackTrufflePositions, blackTruffleCooldowns, out A_);
				__SetCooldownForNearest__g__CheckAndSet(buttonMushroomPositions, buttonMushroomCooldowns, out A_);
				__SetCooldownForNearest__g__CheckAndSet(oysterMushroomPositions, oysterMushroomCooldowns, out A_);
				__SetCooldownForNearest__g__CheckAndSet(shiitakePositions, shiitakeCooldowns, out A_);
				__SetCooldownForNearest__g__CheckAndSet(pennyBunPositions, pennyBunCooldowns, out A_);
				break;
			default:
				__SetCooldownForNearest__g__CheckAndSet(blackTrufflePositions, blackTruffleCooldowns, out A_);
				break;
			}
		}
	}

	private bool TryCollectItem()
	{
		bool flag = false;
		string[] array = new string[7] { "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_common@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn", "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_cook_normal@list/CommonIconForCookNormal(Clone)/root_visible@go/icon@img@btn", "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_cook_normal@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn", "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_common@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone) (1)/root_visible@go/icon@img@btn", "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_common@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone) (2)/root_visible@go/icon@img@btn", "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_harvest@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn", "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_pickup@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn" };
		foreach (string path in array)
		{
			if (ClickButtonIfExists(path))
			{
				flag = true;
			}
		}
		ClickButtonIfExists("GameApp/startup_root(Clone)/XDUIRoot/Scene/DialoguePanel(Clone)/AniRoot@go@ani/exit@btn@go");
		if (flag)
		{
			SetCooldownForNearest();
			if (isRadarActive)
			{
				RunRadar();
			}
		}
		return flag;
	}

	private void RunSpamClicker()
	{
		string[] array = workPaths;
		foreach (string path in array)
		{
			ClickButtonIfExists(path);
		}
	}

	private bool ClickButtonIfExists(string path)
	{
		try
		{
			GameObject val = GameObject.Find(path);
			if ((Object)(object)val == (Object)null)
			{
				return false;
			}
			Button component = val.GetComponent<Button>();
			if ((Object)(object)component != (Object)null && val.activeInHierarchy && ((Selectable)component).interactable)
			{
				((UnityEvent)component.onClick).Invoke();
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private void SimulatePointerClick(GameObject target)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		if ((Object)(object)target == (Object)null)
		{
			return;
		}
		try
		{
			PointerEventData val = new PointerEventData(EventSystem.current)
			{
				button = (InputButton)0
			};
			foreach (IPointerDownHandler component in target.GetComponents<IPointerDownHandler>())
			{
				component.OnPointerDown(val);
			}
			foreach (IPointerUpHandler component2 in target.GetComponents<IPointerUpHandler>())
			{
				component2.OnPointerUp(val);
			}
		}
		catch
		{
		}
	}

	private void ForceClosePanel(string path)
	{
		try
		{
			GameObject val = GameObject.Find(path);
			if ((Object)(object)val == (Object)null || !val.activeInHierarchy)
			{
				return;
			}
			bool flag = false;
			Button[] array = Il2CppArrayBase<Button>.op_Implicit(val.GetComponentsInChildren<Button>(true));
			if (array != null)
			{
				Button[] array2 = array;
				foreach (Button val2 in array2)
				{
					if ((Object)(object)val2 == (Object)null)
					{
						continue;
					}
					try
					{
						string text = ((Object)val2).name.ToLower();
						if ((text.Contains("close") || text.Contains("back") || text.Contains("exit") || text.Contains("return")) && ((Selectable)val2).interactable)
						{
							((UnityEvent)val2.onClick).Invoke();
							flag = true;
							break;
						}
					}
					catch
					{
					}
				}
			}
			if (!flag && path.Contains("CookPanel"))
			{
				SendEscMessage();
			}
		}
		catch
		{
		}
	}

	private void SendEscMessage()
	{
		try
		{
			IntPtr foregroundWindow = GetForegroundWindow();
			if (foregroundWindow != IntPtr.Zero)
			{
				PostMessage(foregroundWindow, 256u, (IntPtr)27, IntPtr.Zero);
				PostMessage(foregroundWindow, 257u, (IntPtr)27, IntPtr.Zero);
			}
		}
		catch
		{
		}
	}

	private void StartPatrol()
	{
		if (patrolPoints.Count > 0)
		{
			isPatrolActive = true;
			MelonCoroutines.Start(PatrolRoutine());
			MelonLogger.Msg($"[Patrol] Started with {patrolPoints.Count} points");
		}
	}

	[IteratorStateMachine(typeof(_003CPatrolRoutine_003Ed__80))]
	private IEnumerator PatrolRoutine()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CPatrolRoutine_003Ed__80(0)
		{
			_003C_003E4__this = this
		};
	}

	private void SavePatrolPoints()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("{ \"Points\": [");
			for (int i = 0; i < patrolPoints.Count; i++)
			{
				Vector3 val = patrolPoints[i];
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(25, 3, stringBuilder2);
				handler.AppendLiteral("  { \"x\": ");
				handler.AppendFormatted(val.x.ToString(CultureInfo.InvariantCulture));
				handler.AppendLiteral(", \"y\": ");
				handler.AppendFormatted(val.y.ToString(CultureInfo.InvariantCulture));
				handler.AppendLiteral(", \"z\": ");
				handler.AppendFormatted(val.z.ToString(CultureInfo.InvariantCulture));
				handler.AppendLiteral(" }");
				stringBuilder3.Append(ref handler);
				stringBuilder.AppendLine((i < patrolPoints.Count - 1) ? "," : "");
			}
			stringBuilder.AppendLine("] }");
			File.WriteAllText(patrolJsonPath, stringBuilder.ToString());
			MelonLogger.Msg($"[Patrol] Saved {patrolPoints.Count} points to {patrolJsonPath}");
		}
		catch (Exception ex)
		{
			MelonLogger.Error("[Patrol] Save failed: " + ex.Message);
		}
	}

	private void LoadPatrolPoints()
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		if (!File.Exists(patrolJsonPath))
		{
			MelonLogger.Warning("[Patrol] No save file found");
			return;
		}
		try
		{
			string text = File.ReadAllText(patrolJsonPath);
			patrolPoints.Clear();
			string[] array = text.Split('{', 0);
			foreach (string text2 in array)
			{
				if (text2.Contains("\"x\":"))
				{
					float num = float.Parse(ExtractJsonVal(text2, "\"x\":"), CultureInfo.InvariantCulture);
					float num2 = float.Parse(ExtractJsonVal(text2, "\"y\":"), CultureInfo.InvariantCulture);
					float num3 = float.Parse(ExtractJsonVal(text2, "\"z\":"), CultureInfo.InvariantCulture);
					patrolPoints.Add(new Vector3(num, num2, num3));
				}
			}
			MelonLogger.Msg($"[Patrol] Loaded {patrolPoints.Count} points from {patrolJsonPath}");
		}
		catch (Exception ex)
		{
			MelonLogger.Error("[Patrol] Load failed: " + ex.Message);
		}
	}

	private string ExtractJsonVal(string src, string key)
	{
		int num = src.IndexOf(key) + key.Length;
		int num2 = src.IndexOf(",", num);
		if (num2 == -1)
		{
			num2 = src.IndexOf("}", num);
		}
		return src.Substring(num, num2 - num).Trim();
	}

	private void RunBypassLogic(bool shouldHide)
	{
		bool targetState = !shouldHide;
		ManageObject(ref cacheStatusAnim, "GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation", targetState);
		ManageObject(ref cacheSkeletonBody, "p_player_skeleton(Clone)/sk_player_player_skeleton", targetState);
	}

	private void ManageObject(ref GameObject cached, string path, bool targetState)
	{
		if ((Object)(object)cached == (Object)null)
		{
			cached = GameObject.Find(path);
		}
		if ((Object)(object)cached != (Object)null && cached.activeSelf != targetState)
		{
			cached.SetActive(targetState);
		}
	}

	private void ToggleRadar()
	{
		isRadarActive = !isRadarActive;
		if (!isRadarActive)
		{
			Cleanup();
		}
		else
		{
			RunRadar();
		}
		MelonLogger.Msg(isRadarActive ? "Radar ON" : "Radar OFF");
	}

	private void RunRadar()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_070a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ed: Unknown result type (might be due to invalid IL or missing references)
		__c__DisplayClass356_0 A_ = default(__c__DisplayClass356_0);
		A_.__4__this = this;
		Cleanup();
		radarContainer = new GameObject("Universal_Radar_Container");
		Object.DontDestroyOnLoad((Object)(object)radarContainer);
		now = Time.time;
		xRay = new Material(Shader.Find("Hidden/Internal-Colored"));
		xRay.SetInt("_ZTest", 0);
		bg = new Material(Shader.Find("Hidden/Internal-Colored"));
		bg.SetInt("_ZTest", 0);
		bg.SetInt("_SrcBlend", 5);
		bg.SetInt("_DstBlend", 10);
		bg.SetInt("_ZWrite", 0);
		if (showBlueberryRadar)
		{
			__RunRadar__g__DrawSet(blueberryPositions, blueberryCooldowns, Color.blue, "Blueberry", out A_);
		}
		if (showRaspberryRadar)
		{
			__RunRadar__g__DrawSet(raspberryPositions, raspberryCooldowns, new Color(1f, 0.2f, 0.6f), "Raspberry", out A_);
		}
		if (showMushroomRadar)
		{
			switch (selectedMushroomType)
			{
			case 0:
				__RunRadar__g__DrawSet(blackTrufflePositions, blackTruffleCooldowns, Color.green, "Black Truffle", out A_);
				break;
			case 1:
				__RunRadar__g__DrawSet(buttonMushroomPositions, buttonMushroomCooldowns, Color.white, "Button Mush", out A_);
				break;
			case 2:
				__RunRadar__g__DrawSet(oysterMushroomPositions, oysterMushroomCooldowns, Color.yellow, "Oyster Mush", out A_);
				break;
			case 3:
				__RunRadar__g__DrawSet(shiitakePositions, shiitakeCooldowns, new Color(0.6f, 0.4f, 0.2f), "Shiitake", out A_);
				break;
			case 4:
				__RunRadar__g__DrawSet(pennyBunPositions, pennyBunCooldowns, new Color(0.8f, 0.5f, 0.2f), "Penny Bun", out A_);
				break;
			case 5:
				__RunRadar__g__DrawSet(blackTrufflePositions, blackTruffleCooldowns, Color.green, "Black Truffle", out A_);
				__RunRadar__g__DrawSet(buttonMushroomPositions, buttonMushroomCooldowns, Color.white, "Button Mush", out A_);
				__RunRadar__g__DrawSet(oysterMushroomPositions, oysterMushroomCooldowns, Color.yellow, "Oyster Mush", out A_);
				__RunRadar__g__DrawSet(shiitakePositions, shiitakeCooldowns, new Color(0.6f, 0.4f, 0.2f), "Shiitake", out A_);
				__RunRadar__g__DrawSet(pennyBunPositions, pennyBunCooldowns, new Color(0.8f, 0.5f, 0.2f), "Penny Bun", out A_);
				break;
			default:
				__RunRadar__g__DrawSet(blackTrufflePositions, blackTruffleCooldowns, Color.green, "Mushroom", out A_);
				break;
			}
		}
		if (showBubbleRadar)
		{
			foreach (GameObject item in Object.FindObjectsOfType<GameObject>())
			{
				if ((Object)(object)item == (Object)null || ((Object)item).name == null)
				{
					continue;
				}
				string text = ((Object)item).name.ToLower();
				if (!text.Contains("p_bubble_bubble_") || !text.Contains("(clone)"))
				{
					continue;
				}
				int instanceID = ((Object)item).GetInstanceID();
				if (trackedObjectMarkers.ContainsKey(instanceID))
				{
					continue;
				}
				CreateMarker(item.transform.position, "Bubble", new Color(0.4f, 0.8f, 1f), xRay, bg, item);
				if (markerToTarget.Count <= 0)
				{
					continue;
				}
				GameObject val = null;
				foreach (KeyValuePair<GameObject, GameObject> item2 in markerToTarget)
				{
					val = item2.Key;
				}
				if ((Object)(object)val != (Object)null)
				{
					trackedObjectMarkers[instanceID] = val;
				}
			}
		}
		if (showInsectRadar)
		{
			Il2CppArrayBase<GameObject> val2 = Object.FindObjectsOfType<GameObject>();
			List<int> list = new List<int>();
			foreach (KeyValuePair<int, GameObject> trackedObjectMarker in trackedObjectMarkers)
			{
				if ((Object)(object)trackedObjectMarker.Value == (Object)null)
				{
					list.Add(trackedObjectMarker.Key);
				}
			}
			foreach (int item3 in list)
			{
				trackedObjectMarkers.Remove(item3);
			}
			foreach (GameObject item4 in val2)
			{
				if ((Object)(object)item4 == (Object)null || ((Object)item4).name == null)
				{
					continue;
				}
				string text2 = ((Object)item4).name.ToLower();
				if (!text2.Contains("p_insect_insect") || !text2.Contains("(clone)"))
				{
					continue;
				}
				int instanceID2 = ((Object)item4).GetInstanceID();
				if (trackedObjectMarkers.ContainsKey(instanceID2))
				{
					continue;
				}
				CreateMarker(item4.transform.position, "Insect", new Color(1f, 0.9f, 0.2f), xRay, bg, item4);
				if (markerToTarget.Count <= 0)
				{
					continue;
				}
				GameObject val3 = null;
				foreach (KeyValuePair<GameObject, GameObject> item5 in markerToTarget)
				{
					val3 = item5.Key;
				}
				if ((Object)(object)val3 != (Object)null)
				{
					trackedObjectMarkers[instanceID2] = val3;
				}
			}
		}
		if (!showMeteoriteESP)
		{
			return;
		}
		ScanMeteorites();
		foreach (GameObject meteor in meteorList)
		{
			if ((Object)(object)meteor != (Object)null && meteor.activeInHierarchy)
			{
				CreateMarker(meteor.transform.position, "Meteorite", new Color(1f, 0.5f, 0f), xRay, bg);
			}
		}
	}

	private void CreateMarker(Vector3 pos, string label, Color color, Material mat, Material bgMat)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected O, but got Unknown
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Expected O, but got Unknown
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Expected O, but got Unknown
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject("Marker_" + label);
		val.transform.position = pos;
		val.transform.SetParent(radarContainer.transform);
		LineRenderer val2 = val.AddComponent<LineRenderer>();
		((Renderer)val2).material = mat;
		val2.useWorldSpace = false;
		float startWidth = (val2.endWidth = 0.05f);
		val2.startWidth = startWidth;
		val2.positionCount = 5;
		color.a = 0.8f;
		Color startColor = (val2.endColor = color);
		val2.startColor = startColor;
		float num2 = 0.3f;
		val2.SetPosition(0, new Vector3(0f - num2, 0.1f, 0f - num2));
		val2.SetPosition(1, new Vector3(num2, 0.1f, 0f - num2));
		val2.SetPosition(2, new Vector3(num2, 0.1f, num2));
		val2.SetPosition(3, new Vector3(0f - num2, 0.1f, num2));
		val2.SetPosition(4, new Vector3(0f - num2, 0.1f, 0f - num2));
		GameObject val4 = new GameObject("LabelAnchor");
		val4.transform.SetParent(val.transform);
		val4.transform.localPosition = new Vector3(0f, 1f, 0f);
		GameObject val5 = new GameObject("Text");
		TextMesh val6 = val5.AddComponent<TextMesh>();
		val5.transform.SetParent(val4.transform);
		val5.transform.localPosition = Vector3.zero;
		val6.text = label;
		val6.color = color;
		val6.fontStyle = (FontStyle)1;
		val6.fontSize = 24;
		val6.characterSize = 0.05f;
		val6.anchor = (TextAnchor)4;
		if (showEspLines)
		{
			GameObject val7 = new GameObject("TracerLine");
			val7.transform.SetParent(val.transform);
			val7.transform.localPosition = Vector3.zero;
			LineRenderer val8 = val7.AddComponent<LineRenderer>();
			((Renderer)val8).material = mat;
			val8.useWorldSpace = true;
			val8.startWidth = 0.003f;
			val8.endWidth = 0.003f;
			val8.positionCount = 2;
			Color val9 = color;
			val9.a = 0.3f;
			startColor = (val8.endColor = val9);
			val8.startColor = startColor;
			val8.SetPosition(0, pos);
			val8.SetPosition(1, pos);
		}
	}

	private void CreateMarker(Vector3 pos, string label, Color color, Material mat, Material bgMat, GameObject targetObject)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected O, but got Unknown
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Expected O, but got Unknown
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Expected O, but got Unknown
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject("Marker_" + label);
		val.transform.position = pos;
		val.transform.SetParent(radarContainer.transform);
		LineRenderer val2 = val.AddComponent<LineRenderer>();
		((Renderer)val2).material = mat;
		val2.useWorldSpace = false;
		float startWidth = (val2.endWidth = 0.05f);
		val2.startWidth = startWidth;
		val2.positionCount = 5;
		color.a = 0.8f;
		Color startColor = (val2.endColor = color);
		val2.startColor = startColor;
		float num2 = 0.3f;
		val2.SetPosition(0, new Vector3(0f - num2, 0.1f, 0f - num2));
		val2.SetPosition(1, new Vector3(num2, 0.1f, 0f - num2));
		val2.SetPosition(2, new Vector3(num2, 0.1f, num2));
		val2.SetPosition(3, new Vector3(0f - num2, 0.1f, num2));
		val2.SetPosition(4, new Vector3(0f - num2, 0.1f, 0f - num2));
		GameObject val4 = new GameObject("LabelAnchor");
		val4.transform.SetParent(val.transform);
		val4.transform.localPosition = new Vector3(0f, 1f, 0f);
		GameObject val5 = new GameObject("Text");
		TextMesh val6 = val5.AddComponent<TextMesh>();
		val5.transform.SetParent(val4.transform);
		val5.transform.localPosition = Vector3.zero;
		val6.text = label;
		val6.color = color;
		val6.fontStyle = (FontStyle)1;
		val6.fontSize = 24;
		val6.characterSize = 0.05f;
		val6.anchor = (TextAnchor)4;
		if (showEspLines)
		{
			GameObject val7 = new GameObject("TracerLine");
			val7.transform.SetParent(val.transform);
			val7.transform.localPosition = Vector3.zero;
			LineRenderer val8 = val7.AddComponent<LineRenderer>();
			((Renderer)val8).material = mat;
			val8.useWorldSpace = true;
			val8.startWidth = 0.003f;
			val8.endWidth = 0.003f;
			val8.positionCount = 2;
			Color val9 = color;
			val9.a = 0.3f;
			startColor = (val8.endColor = val9);
			val8.startColor = startColor;
			val8.SetPosition(0, pos);
			val8.SetPosition(1, pos);
		}
		if ((Object)(object)targetObject != (Object)null)
		{
			markerToTarget[val] = targetObject;
		}
	}

	private void UpdateMarkers()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)radarContainer == (Object)null || (Object)(object)Camera.main == (Object)null)
		{
			return;
		}
		Transform transform = ((Component)Camera.main).transform;
		Vector3 position = transform.position;
		GameObject val = FindPlayerRoot();
		if ((Object)(object)val != (Object)null)
		{
			position = val.transform.position;
		}
		List<GameObject> list = new List<GameObject>();
		foreach (KeyValuePair<GameObject, GameObject> item in markerToTarget)
		{
			if ((Object)(object)item.Value == (Object)null)
			{
				list.Add(item.Key);
			}
		}
		foreach (GameObject item2 in list)
		{
			if ((Object)(object)item2 != (Object)null)
			{
				Object.Destroy((Object)(object)item2);
			}
			markerToTarget.Remove(item2);
		}
		for (int i = 0; i < radarContainer.transform.childCount; i++)
		{
			Transform child = radarContainer.transform.GetChild(i);
			if ((Object)(object)child == (Object)null)
			{
				continue;
			}
			GameObject gameObject = ((Component)child).gameObject;
			if (markerToTarget.ContainsKey(gameObject))
			{
				GameObject val2 = markerToTarget[gameObject];
				if ((Object)(object)val2 != (Object)null)
				{
					child.position = val2.transform.position;
				}
			}
			float num = Vector3.Distance(position, child.position);
			float num2 = Mathf.Max(1f, num * 0.1f);
			child.localScale = new Vector3(num2, num2, num2);
			Transform val3 = child.Find("LabelAnchor");
			if ((Object)(object)val3 != (Object)null)
			{
				val3.LookAt(transform);
				val3.Rotate(0f, 180f, 0f);
				TextMesh componentInChildren = ((Component)val3).GetComponentInChildren<TextMesh>();
				if ((Object)(object)componentInChildren != (Object)null)
				{
					string[] array = componentInChildren.text.Split('\n', 0);
					if (array.Length != 0)
					{
						string value = array[0];
						TextMesh val4 = componentInChildren;
						val4.text = $"{value}\n{num:F0}m";
					}
				}
			}
			Transform val5 = child.Find("TracerLine");
			if (!((Object)(object)val5 != (Object)null))
			{
				continue;
			}
			LineRenderer component = ((Component)val5).GetComponent<LineRenderer>();
			if ((Object)(object)component != (Object)null)
			{
				((Renderer)component).enabled = showEspLines;
				if (showEspLines)
				{
					component.SetPosition(0, position + new Vector3(0f, 1f, 0f));
					component.SetPosition(1, child.position);
				}
			}
		}
	}

	private Object BoxInt(int value)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		Int32 val = default(Int32);
		val.m_value = value;
		return ((Int32)(ref val)).BoxIl2CppObject();
	}

	private void Cleanup()
	{
		if ((Object)(object)radarContainer != (Object)null)
		{
			Object.Destroy((Object)(object)radarContainer);
			radarContainer = null;
		}
		trackedObjectMarkers.Clear();
		markerToTarget.Clear();
	}

	private void ToggleResourceFarm()
	{
		autoResourceFarmEnabled = !autoResourceFarmEnabled;
		if (autoResourceFarmEnabled)
		{
			MelonLogger.Msg("[ResourceFarm] ENABLED! Make sure you're holding an axe/pickaxe!");
			ResetResourceFarmState();
			return;
		}
		MelonLogger.Msg("[ResourceFarm] DISABLED!");
		ResetResourceFarmState();
		resourceJustArrived = false;
		SimulateFKeyHeld = false;
		SimulateFKeyDown = false;
		SimulateFKeyUp = false;
		fKeySimFrame = 0;
	}

	private void ResetResourceFarmState()
	{
		hasResourceStartPosition = false;
		currentResourceMarkerIndex = 0;
		isResourceReturningToStart = false;
		visitedResourceMarkerIndices.Clear();
		resourceMarkersNeedShuffle = true;
	}

	public void ResetAllCooldowns()
	{
		rockCooldowns.Clear();
		rockHideUntil.Clear();
		oreCooldowns.Clear();
		oreHideUntil.Clear();
		treeCooldowns.Clear();
		treeHideUntil.Clear();
		rareTreeCooldowns.Clear();
		rareTreeHideUntil.Clear();
		appleTreeCooldowns.Clear();
		appleTreeHideUntil.Clear();
		orangeTreeCooldowns.Clear();
		orangeTreeHideUntil.Clear();
		blackTruffleCooldowns.Clear();
		buttonMushroomCooldowns.Clear();
		oysterMushroomCooldowns.Clear();
		shiitakeCooldowns.Clear();
		pennyBunCooldowns.Clear();
		resourceMarkersNeedShuffle = true;
		visitedResourceMarkerIndices.Clear();
		MelonLogger.Msg("[ResourceFarm] All cooldowns reset!");
	}

	public void OnTeleportArrivedResource()
	{
		isResourceFarmTeleport = false;
		resourceJustArrived = true;
		resourceArrivalTime = Time.unscaledTime;
		MelonLogger.Msg($"[ResourceFarm] Arrived! Will press F for {resourceClickDuration}s (after {resourceArrivalDelay}s delay)");
	}

	public void UpdateResourceFarm()
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		if (!autoResourceFarmEnabled || isRepairing || isAutoRepairRunning || isEating)
		{
			return;
		}
		UpdateResourceMarkerPositions();
		if (!OverridePlayerPosition && !resourceJustArrived && Time.unscaledTime - lastResourceTeleportTime > resourceTeleportCooldown && !resourceJustArrived && resourceMarkerPositions.Count > 0)
		{
			TeleportToNextResource();
			lastResourceTeleportTime = Time.unscaledTime;
		}
		if (resourceJustArrived)
		{
			float num = Time.unscaledTime - resourceArrivalTime;
			if (num > resourceClickDuration)
			{
				resourceJustArrived = false;
				SimulateFKeyHeld = false;
				SimulateFKeyDown = false;
				SimulateFKeyUp = false;
				fKeySimFrame = 0;
				GameObject val = FindPlayerRoot();
				if ((Object)(object)val != (Object)null)
				{
					MarkResourceCollected(val.transform.position);
				}
				MelonLogger.Msg("[ResourceFarm] Done pressing F, ready for next resource");
			}
			else if (num > resourceArrivalDelay)
			{
				fKeySimFrame++;
				int num2 = fKeySimFrame % 6;
				if (num2 == 0)
				{
					SimulateFKeyDown = true;
					SimulateFKeyHeld = true;
					SimulateFKeyUp = false;
					resourceClickCount++;
				}
				else if (num2 <= 3)
				{
					SimulateFKeyDown = false;
					SimulateFKeyHeld = true;
					SimulateFKeyUp = false;
				}
				else if (num2 == 4)
				{
					SimulateFKeyDown = false;
					SimulateFKeyHeld = false;
					SimulateFKeyUp = true;
				}
				else
				{
					SimulateFKeyDown = false;
					SimulateFKeyHeld = false;
					SimulateFKeyUp = false;
				}
				DirectClickInteractButton();
			}
		}
		else if (SimulateFKeyHeld || SimulateFKeyDown)
		{
			SimulateFKeyHeld = false;
			SimulateFKeyDown = false;
			SimulateFKeyUp = false;
			fKeySimFrame = 0;
		}
	}

	private void TeleportToNextResource()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		if (resourceMarkerPositions.Count == 0 || OverridePlayerPosition)
		{
			return;
		}
		GameObject val = FindPlayerRoot();
		if ((Object)(object)val == (Object)null)
		{
			MelonLogger.Warning("[ResourceFarm] Cannot find player!");
			return;
		}
		Vector3 position = val.transform.position;
		if (!hasResourceStartPosition)
		{
			resourceStartPosition = position;
			hasResourceStartPosition = true;
		}
		Vector3 targetPos;
		if (isResourceReturningToStart)
		{
			targetPos = resourceStartPosition;
			isResourceReturningToStart = false;
			visitedResourceMarkerIndices.Clear();
			resourceMarkersNeedShuffle = true;
			currentResourceMarkerIndex = -1;
			MelonLogger.Msg("[ResourceFarm] Returning to start position...");
		}
		else
		{
			List<int> list = new List<int>();
			for (int i = 0; i < resourceMarkerPositions.Count; i++)
			{
				if (!visitedResourceMarkerIndices.Contains(i))
				{
					list.Add(i);
				}
			}
			if (list.Count == 0)
			{
				isResourceReturningToStart = true;
				visitedResourceMarkerIndices.Clear();
				resourceMarkersNeedShuffle = true;
				currentResourceMarkerIndex = -1;
				MelonLogger.Msg($"[ResourceFarm] All {resourceMarkerPositions.Count} resources visited! Returning to start...");
				return;
			}
			int index = instanceRng.Next(0, list.Count);
			int num = list[index];
			visitedResourceMarkerIndices.Add(num);
			currentResourceMarkerIndex = num;
			targetPos = resourceMarkerPositions[num];
			isResourceReturningToStart = false;
			MelonLogger.Msg($"[ResourceFarm] Teleporting to resource {visitedResourceMarkerIndices.Count}/{resourceMarkerPositions.Count} (index:{num})");
		}
		isResourceFarmTeleport = true;
		TeleportTo(targetPos);
		teleportFramesRemaining = 10;
	}

	private void UpdateResourceMarkerPositions()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		List<Vector3> list = new List<Vector3>();
		float time = Time.time;
		if (farmRocks)
		{
			for (int i = 0; i < RockPositions.Length; i++)
			{
				if ((!rockCooldowns.TryGetValue(i, out var value) || value <= time) && (!rockHideUntil.TryGetValue(i, out var value2) || value2 <= time))
				{
					list.Add(RockPositions[i]);
				}
			}
		}
		if (farmOres)
		{
			for (int j = 0; j < OrePositions.Length; j++)
			{
				if ((!oreCooldowns.TryGetValue(j, out var value3) || value3 <= time) && (!oreHideUntil.TryGetValue(j, out var value4) || value4 <= time))
				{
					list.Add(OrePositions[j]);
				}
			}
		}
		if (farmTrees)
		{
			for (int k = 0; k < TreePositions.Length; k++)
			{
				if ((!treeCooldowns.TryGetValue(k, out var value5) || value5 <= time) && (!treeHideUntil.TryGetValue(k, out var value6) || value6 <= time))
				{
					list.Add(TreePositions[k]);
				}
			}
		}
		if (farmRareTrees)
		{
			for (int l = 0; l < RareTreePositions.Length; l++)
			{
				if ((!rareTreeCooldowns.TryGetValue(l, out var value7) || value7 <= time) && (!rareTreeHideUntil.TryGetValue(l, out var value8) || value8 <= time))
				{
					list.Add(RareTreePositions[l]);
				}
			}
		}
		if (farmAppleTrees)
		{
			for (int m = 0; m < AppleTreePositions.Length; m++)
			{
				if ((!appleTreeCooldowns.TryGetValue(m, out var value9) || value9 <= time) && (!appleTreeHideUntil.TryGetValue(m, out var value10) || value10 <= time))
				{
					list.Add(AppleTreePositions[m]);
				}
			}
		}
		if (farmOrangeTrees)
		{
			for (int n = 0; n < OrangeTreePositions.Length; n++)
			{
				if ((!orangeTreeCooldowns.TryGetValue(n, out var value11) || value11 <= time) && (!orangeTreeHideUntil.TryGetValue(n, out var value12) || value12 <= time))
				{
					list.Add(OrangeTreePositions[n]);
				}
			}
		}
		if (list.Count != lastResourceMarkerCount || resourceMarkersNeedShuffle)
		{
			resourceMarkerPositions = list;
			lastResourceMarkerCount = resourceMarkerPositions.Count;
			int num = resourceMarkerPositions.Count;
			while (num > 1)
			{
				num--;
				int index = instanceRng.Next(num + 1);
				Vector3 value13 = resourceMarkerPositions[index];
				resourceMarkerPositions[index] = resourceMarkerPositions[num];
				resourceMarkerPositions[num] = value13;
			}
			if (resourceMarkerPositions.Count > 0 && currentResourceMarkerIndex <= 0)
			{
				currentResourceMarkerIndex = instanceRng.Next(0, resourceMarkerPositions.Count) - 1;
			}
			resourceMarkersNeedShuffle = false;
			visitedResourceMarkerIndices.Clear();
			MelonLogger.Msg($"[ResourceFarm] Shuffled markers: {resourceMarkerPositions.Count} available");
		}
	}

	public int GetResourceAvailableCount(Dictionary<int, float> cooldowns, int total)
	{
		int num = 0;
		float time = Time.time;
		for (int i = 0; i < total; i++)
		{
			if (!cooldowns.TryGetValue(i, out var value) || value <= time)
			{
				num++;
			}
		}
		return num;
	}

	public int GetTotalAvailableResources()
	{
		return GetResourceAvailableCount(rockCooldowns, RockPositions.Length) + GetResourceAvailableCount(oreCooldowns, OrePositions.Length) + GetResourceAvailableCount(treeCooldowns, TreePositions.Length) + GetResourceAvailableCount(rareTreeCooldowns, RareTreePositions.Length) + GetResourceAvailableCount(appleTreeCooldowns, AppleTreePositions.Length) + GetResourceAvailableCount(orangeTreeCooldowns, OrangeTreePositions.Length);
	}

	public string GetStatus()
	{
		if (!autoResourceFarmEnabled)
		{
			return "DISABLED";
		}
		if (resourceJustArrived)
		{
			return "GATHERING...";
		}
		if (isResourceFarmTeleport)
		{
			return "TELEPORTING...";
		}
		return "IDLE";
	}

	private void MarkResourceCollected(Vector3 playerPos)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		float num = 10f;
		if (farmRocks)
		{
			int num2 = FindClosestItemIndex(playerPos, RockPositions);
			if (num2 >= 0)
			{
				rockCooldowns[num2] = Time.time + rockCooldownDuration;
				rockHideUntil[num2] = Time.time + num;
				MelonLogger.Msg($"[ResourceFarm] Rock #{num2} collected, cooldown {rockCooldownDuration}s");
			}
		}
		if (farmOres)
		{
			int num3 = FindClosestItemIndex(playerPos, OrePositions);
			if (num3 >= 0)
			{
				oreCooldowns[num3] = Time.time + oreCooldownDuration;
				oreHideUntil[num3] = Time.time + num;
				MelonLogger.Msg($"[ResourceFarm] Ore #{num3} collected, cooldown {oreCooldownDuration}s");
			}
		}
		if (farmTrees)
		{
			int num4 = FindClosestItemIndex(playerPos, TreePositions);
			if (num4 >= 0)
			{
				treeCooldowns[num4] = Time.time + treeCooldownDuration;
				treeHideUntil[num4] = Time.time + num;
				MelonLogger.Msg($"[ResourceFarm] Tree #{num4} collected, cooldown {treeCooldownDuration}s");
			}
		}
		if (farmRareTrees)
		{
			int num5 = FindClosestItemIndex(playerPos, RareTreePositions);
			if (num5 >= 0)
			{
				rareTreeCooldowns[num5] = Time.time + rareTreeCooldownDuration;
				rareTreeHideUntil[num5] = Time.time + num;
				MelonLogger.Msg($"[ResourceFarm] Rare Tree #{num5} collected, cooldown {rareTreeCooldownDuration}s");
			}
		}
		if (farmAppleTrees)
		{
			int num6 = FindClosestItemIndex(playerPos, AppleTreePositions);
			if (num6 >= 0)
			{
				appleTreeCooldowns[num6] = Time.time + appleTreeCooldownDuration;
				appleTreeHideUntil[num6] = Time.time + num;
				MelonLogger.Msg($"[ResourceFarm] Apple Tree #{num6} collected, cooldown {appleTreeCooldownDuration}s");
			}
		}
		if (farmOrangeTrees)
		{
			int num7 = FindClosestItemIndex(playerPos, OrangeTreePositions);
			if (num7 >= 0)
			{
				orangeTreeCooldowns[num7] = Time.time + orangeTreeCooldownDuration;
				orangeTreeHideUntil[num7] = Time.time + num;
				MelonLogger.Msg($"[ResourceFarm] Orange Tree #{num7} collected, cooldown {orangeTreeCooldownDuration}s");
			}
		}
	}

	private int FindClosestItemIndex(Vector3 playerPos, Vector3[] positions)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		int result = -1;
		float num = 25f;
		for (int i = 0; i < positions.Length; i++)
		{
			Vector3 val = positions[i] - playerPos;
			float sqrMagnitude = ((Vector3)(ref val)).sqrMagnitude;
			if (sqrMagnitude < num)
			{
				num = sqrMagnitude;
				result = i;
			}
		}
		return result;
	}

	private void DirectClickInteractButton()
	{
		try
		{
			try
			{
				IntPtr intPtr = Process.GetCurrentProcess().MainWindowHandle;
				if (intPtr == IntPtr.Zero)
				{
					intPtr = FindWindow("UnityWndClass", null);
				}
				if (intPtr != IntPtr.Zero)
				{
					IntPtr lParam = new IntPtr(2162689);
					IntPtr lParam2 = new IntPtr(-1071579135);
					PostMessageA(intPtr, 256u, new IntPtr(70), lParam);
					PostMessageA(intPtr, 257u, new IntPtr(70), lParam2);
				}
			}
			catch
			{
			}
			string[] array = new string[8] { "GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation/right_layout@ani/middle_right_layout@go/skill_bar@w@go/skill_bar@go/main_joy@go@w/Joy@ani", "GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation/right_layout@ani/middle_right_layout@go/skill_bar@w@go/skill_bar@go/main_joy@go@w/Joy@ani/stick@frame/normal", "GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation/right_layout@ani/middle_right_layout@go/skill_bar@w@go/skill_bar@go/main_joy@go@w", "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_chop@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn", "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_mine@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn", "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_common@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn", "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/quick_action@btn", "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_harvest@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn" };
			for (int i = 0; i < array.Length; i++)
			{
				GameObject val = GameObject.Find(array[i]);
				if (!((Object)(object)val == (Object)null) && val.activeInHierarchy)
				{
					DirectClickGameButton(val);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void DirectClickGameButton(GameObject buttonObj)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			RectTransform component = buttonObj.GetComponent<RectTransform>();
			Vector2 zero = Vector2.zero;
			if ((Object)(object)component != (Object)null)
			{
				Vector3 position = ((Transform)component).position;
				((Vector2)(ref zero))._002Ector(position.x, position.y);
			}
			PointerEventData val = new PointerEventData(EventSystem.current);
			val.button = (InputButton)0;
			val.position = zero;
			val.pressPosition = zero;
			val.pointerPress = buttonObj;
			val.rawPointerPress = buttonObj;
			val.pointerEnter = buttonObj;
			val.clickCount = 1;
			val.eligibleForClick = true;
			ExecuteEvents.Execute<IPointerEnterHandler>(buttonObj, (BaseEventData)(object)val, ExecuteEvents.pointerEnterHandler);
			ExecuteEvents.Execute<IPointerDownHandler>(buttonObj, (BaseEventData)(object)val, ExecuteEvents.pointerDownHandler);
			ExecuteEvents.Execute<IPointerUpHandler>(buttonObj, (BaseEventData)(object)val, ExecuteEvents.pointerUpHandler);
			ExecuteEvents.Execute<IPointerClickHandler>(buttonObj, (BaseEventData)(object)val, ExecuteEvents.pointerClickHandler);
			Button component2 = buttonObj.GetComponent<Button>();
			if ((Object)(object)component2 != (Object)null && ((Selectable)component2).interactable)
			{
				((UnityEvent)component2.onClick).Invoke();
			}
		}
		catch
		{
		}
	}

	public override void OnLateUpdate()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		if (isHoldingPosition && (Object)(object)heldPlayer != (Object)null)
		{
			OverridePlayerPosition = true;
			OverridePosition = holdTargetPos;
			heldPlayer.transform.position = holdTargetPos;
			if ((Object)(object)heldCamera != (Object)null)
			{
				((Component)heldCamera).transform.position = holdTargetPos + holdCameraOffset;
				((Component)heldCamera).transform.rotation = holdCameraRotation;
			}
		}
		else if (noClipEnabled)
		{
			OverridePlayerPosition = true;
			GameObject val = FindPlayerRoot();
			if (!((Object)(object)val != (Object)null))
			{
				return;
			}
			CharacterController val2 = val.GetComponent<CharacterController>();
			if ((Object)(object)val2 == (Object)null)
			{
				val2 = val.GetComponentInParent<CharacterController>();
			}
			if ((Object)(object)val2 == (Object)null)
			{
				val2 = val.GetComponentInChildren<CharacterController>();
			}
			if ((Object)(object)val2 != (Object)null && ((Collider)val2).enabled)
			{
				((Collider)val2).enabled = false;
			}
			Rigidbody val3 = val.GetComponent<Rigidbody>();
			if ((Object)(object)val3 == (Object)null)
			{
				val3 = val.GetComponentInParent<Rigidbody>();
			}
			if ((Object)(object)val3 != (Object)null && !val3.isKinematic)
			{
				val3.isKinematic = true;
			}
			CapsuleCollider component = val.GetComponent<CapsuleCollider>();
			if ((Object)(object)component != (Object)null && ((Collider)component).enabled)
			{
				((Collider)component).enabled = false;
			}
			if (OverridePosition == Vector3.zero)
			{
				OverridePosition = val.transform.position;
			}
			float num = noClipSpeed * Time.unscaledDeltaTime;
			if (Input.GetKey((KeyCode)304))
			{
				num *= 2.5f;
			}
			Vector3 val4 = Vector3.zero;
			Transform val5 = (Object.op_Implicit((Object)(object)Camera.main) ? ((Component)Camera.main).transform : null);
			if ((Object)(object)val5 != (Object)null)
			{
				if (Input.GetKey((KeyCode)119))
				{
					val4 += val5.forward;
				}
				if (Input.GetKey((KeyCode)115))
				{
					val4 -= val5.forward;
				}
				if (Input.GetKey((KeyCode)97))
				{
					val4 -= val5.right;
				}
				if (Input.GetKey((KeyCode)100))
				{
					val4 += val5.right;
				}
			}
			else
			{
				if (Input.GetKey((KeyCode)119))
				{
					val4 += Vector3.forward;
				}
				if (Input.GetKey((KeyCode)115))
				{
					val4 -= Vector3.forward;
				}
				if (Input.GetKey((KeyCode)97))
				{
					val4 -= Vector3.right;
				}
				if (Input.GetKey((KeyCode)100))
				{
					val4 += Vector3.right;
				}
			}
			if (Input.GetKey((KeyCode)32))
			{
				val4 += Vector3.up;
			}
			if (Input.GetKey((KeyCode)306))
			{
				val4 -= Vector3.up;
			}
			if (val4 != Vector3.zero)
			{
				OverridePosition += ((Vector3)(ref val4)).normalized * num;
			}
			val.transform.position = OverridePosition;
		}
		else if (!noClipEnabled && wasNoClipEnabled)
		{
			OverridePlayerPosition = false;
			RestoreCollision();
			wasNoClipEnabled = false;
		}
	}

	private void RestoreCollision()
	{
		GameObject val = FindPlayerRoot();
		if ((Object)(object)val != (Object)null)
		{
			CharacterController val2 = val.GetComponent<CharacterController>();
			if ((Object)(object)val2 == (Object)null)
			{
				val2 = val.GetComponentInParent<CharacterController>();
			}
			if ((Object)(object)val2 == (Object)null)
			{
				val2 = val.GetComponentInChildren<CharacterController>();
			}
			if ((Object)(object)val2 != (Object)null)
			{
				((Collider)val2).enabled = true;
			}
			Rigidbody val3 = val.GetComponent<Rigidbody>();
			if ((Object)(object)val3 == (Object)null)
			{
				val3 = val.GetComponentInParent<Rigidbody>();
			}
			if ((Object)(object)val3 != (Object)null)
			{
				val3.isKinematic = false;
			}
			CapsuleCollider component = val.GetComponent<CapsuleCollider>();
			if ((Object)(object)component != (Object)null)
			{
				((Collider)component).enabled = true;
			}
		}
	}

	private void DumpComponents(GameObject obj)
	{
		if ((Object)(object)obj == (Object)null)
		{
			return;
		}
		MelonLogger.Msg("[DUMP] Components on " + ((Object)obj).name + ":");
		foreach (Component component in obj.GetComponents<Component>())
		{
			string value = "Unknown";
			try
			{
				value = ((MemberInfo)((Object)component).GetIl2CppType()).Name;
			}
			catch
			{
			}
			MelonLogger.Msg($" - {value} ({((object)component).GetType().Name})");
		}
	}

	private void StartRepair()
	{
		isRepairing = true;
		repairStep = 0;
		scrollAttempts = 0;
		stepTimer = Time.unscaledTime;
	}

	private void StartAutoRepairFromDurability()
	{
		if (!noThrowRecoveryActive && !noThrowWaitingToRetry)
		{
			if (autoFarmEnabled)
			{
				farmPausedBySystem = true;
				autoFarmEnabled = false;
				ForceRelease();
			}
			if (isResourceFarmTeleport)
			{
				OverridePlayerPosition = false;
				teleportFramesRemaining = 0;
				isResourceFarmTeleport = false;
				resourceJustArrived = false;
			}
			if (autoResourceFarmEnabled)
			{
				resourceFarmPausedByRepair = true;
				autoResourceFarmEnabled = false;
				MelonLogger.Msg("[AutoRepair] Stopped auto resource farm for repair");
			}
			isAutoRepairRunning = true;
			autoRepairUseCount = 0;
			autoRepairWaiting = false;
			StartRepair();
		}
	}

	private void ExecuteRepairStep()
	{
		if (Time.unscaledTime < stepTimer)
		{
			return;
		}
		if ((noThrowRecoveryActive || noThrowPositionDetected) && repairStep != 4 && repairStep != 5 && repairStep != 6)
		{
			CloseInventory();
			SendEscMessage();
			isRepairing = false;
			isAutoRepairRunning = false;
			autoRepairWaiting = false;
			repairStep = 0;
			autoRepairUseCount = 0;
			noThrowPositionDetected = false;
			if (farmPausedBySystem)
			{
				farmPausedBySystem = false;
				autoFarmEnabled = true;
				UpdateMarkerPositionsList();
				currentMarkerIndex = 0;
				hasStartPosition = false;
				visitedIndices.Clear();
				MelonLogger.Msg("[AutoRepair] Placement failed - resumed farming");
			}
			MelonLogger.Msg("[AutoRepair] Aborted due to noThrow, cleared state");
			return;
		}
		switch (repairStep)
		{
		case 0:
			CloseInventory();
			SendEscMessage();
			repairStep = 7;
			stepTimer = Time.unscaledTime + 0.5f;
			MelonLogger.Msg("[AutoRepair] Step 0: Pre-close done, waiting to open...");
			break;
		case 1:
			if (IsRepairKitVisible())
			{
				repairStep = 2;
				stepTimer = Time.unscaledTime + 0.2f;
			}
			else if (scrollAttempts < 30)
			{
				ForceScrollDown();
				scrollAttempts++;
				stepTimer = Time.unscaledTime + 0.15f;
			}
			else
			{
				CloseInventory();
				FinishRepair();
			}
			break;
		case 2:
			if (ClickRepairKit())
			{
				repairStep = 3;
				stepTimer = Time.unscaledTime + 0.5f;
			}
			else
			{
				CloseInventory();
				FinishRepair();
			}
			break;
		case 3:
			if (ClickUseButton())
			{
				autoRepairUseCount++;
				CloseInventory();
				repairStep = 4;
				stepTimer = Time.unscaledTime + 3f;
				noThrowRecoveryActive = false;
				noThrowPositionDetected = false;
				noThrowWaitingToRetry = false;
				noThrowRecoveryKeyIndex = -1;
				MelonLogger.Msg($"[AutoRepair] Repair kit placed (use #{autoRepairUseCount}), waiting for cooldown...");
			}
			else
			{
				CloseInventory();
				FinishRepair();
			}
			break;
		case 4:
			repairStep = 6;
			autoRepairWaiting = true;
			autoRepairWaitTimer = Time.unscaledTime + 25f;
			stepTimer = Time.unscaledTime + 25f;
			MelonLogger.Msg("[AutoRepair] Waiting 25s for repair kit cooldown...");
			break;
		case 5:
			break;
		case 6:
			autoRepairWaiting = false;
			FinishRepair();
			break;
		case 7:
			if (OpenInventory())
			{
				repairStep = 1;
				stepTimer = Time.unscaledTime + 0.5f;
			}
			else
			{
				FinishRepair();
			}
			break;
		}
	}

	private void FinishRepair()
	{
		bool flag = isAutoRepairRunning;
		isRepairing = false;
		repairStep = 0;
		isAutoRepairRunning = false;
		autoRepairWaiting = false;
		toolDurabilityDepleted = false;
		scrollAttempts = 0;
		autoRepairUseCount = 0;
		noThrowRecoveryActive = false;
		noThrowPositionDetected = false;
		noThrowWaitingToRetry = false;
		noThrowRecoveryKeyIndex = -1;
		MelonLogger.Msg($"[AutoRepair] FinishRepair - all state reset. wasAuto={flag}");
		if (flag)
		{
			OverridePlayerPosition = false;
			teleportFramesRemaining = 0;
			bool flag2 = farmPausedBySystem;
			farmPausedBySystem = false;
			if (flag2 && !autoFarmEnabled)
			{
				autoFarmEnabled = true;
				UpdateMarkerPositionsList();
				currentMarkerIndex = 0;
				hasStartPosition = false;
				visitedIndices.Clear();
			}
			if (resourceFarmPausedByRepair)
			{
				resourceFarmPausedByRepair = false;
				autoResourceFarmEnabled = true;
				MelonLogger.Msg("[AutoRepair] Resumed auto resource farm after repair");
			}
		}
	}

	private void ForceScrollDown()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Scene/BagPanel(Clone)/bag1@unbreakscroll/Content");
		if ((Object)(object)val != (Object)null)
		{
			Vector3 localPosition = val.transform.localPosition;
			localPosition.y += 200f;
			val.transform.localPosition = localPosition;
		}
	}

	private bool IsRepairKitVisible()
	{
		foreach (Image item in Object.FindObjectsOfType<Image>())
		{
			if ((Object)(object)item != (Object)null && (Object)(object)item.sprite != (Object)null && ((Component)item).gameObject.activeInHierarchy && ((Object)item.sprite).name == "ui_item_normal_p_toolrestorer_toolrestorer_1")
			{
				return true;
			}
		}
		return false;
	}

	private bool ClickRepairKit()
	{
		Il2CppArrayBase<Image> val = Object.FindObjectsOfType<Image>();
		Image val2 = null;
		foreach (Image item in val)
		{
			if ((Object)(object)item != (Object)null && (Object)(object)item.sprite != (Object)null && ((Component)item).gameObject.activeInHierarchy && ((Object)item.sprite).name == "ui_item_normal_p_toolrestorer_toolrestorer_1")
			{
				val2 = item;
				break;
			}
		}
		if ((Object)(object)val2 == (Object)null)
		{
			return false;
		}
		Transform val3 = ((Component)val2).transform;
		for (int i = 0; i < 5; i++)
		{
			if ((Object)(object)val3 == (Object)null)
			{
				break;
			}
			if (SimulateClickOnTarget(((Component)val3).gameObject))
			{
				return true;
			}
			val3 = val3.parent;
		}
		return false;
	}

	private bool SimulateClickOnTarget(GameObject target)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Invalid comparison between Unknown and I4
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		EventTrigger component = target.GetComponent<EventTrigger>();
		if ((Object)(object)component != (Object)null && component.triggers.Count > 0)
		{
			PointerEventData val = new PointerEventData(EventSystem.current);
			Enumerator<Entry> enumerator = component.triggers.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Entry current = enumerator.Current;
				if ((int)current.eventID == 4 || (int)current.eventID == 2)
				{
					((UnityEvent<BaseEventData>)(object)current.callback).Invoke((BaseEventData)(object)val);
					return true;
				}
			}
		}
		return ExecuteEvents.Execute<IPointerClickHandler>(target, (BaseEventData)new PointerEventData(EventSystem.current), ExecuteEvents.pointerClickHandler) || ExecuteEvents.Execute<IPointerDownHandler>(target, (BaseEventData)new PointerEventData(EventSystem.current), ExecuteEvents.pointerDownHandler);
	}

	private bool OpenInventory()
	{
		GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation/right_layout@ani/top_right_layout@go@t/menu_bar@go/bag@go@btn@frame");
		Button val2 = (((Object)(object)val != (Object)null) ? val.GetComponent<Button>() : null);
		if ((Object)(object)val2 != (Object)null && ((Selectable)val2).interactable)
		{
			((UnityEvent)val2.onClick).Invoke();
			MelonLogger.Msg("[AutoRepair] Inventory opened");
			return true;
		}
		MelonLogger.Msg("[AutoRepair] Failed to open inventory - button not found or not interactable");
		return false;
	}

	private bool ClickUseButton()
	{
		GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Scene/BagPanel(Clone)/tip@w@t/operate@go/operate1@btn");
		Button val2 = (((Object)(object)val != (Object)null) ? val.GetComponent<Button>() : null);
		if ((Object)(object)val2 != (Object)null && ((Selectable)val2).interactable)
		{
			Text componentInChildren = ((Component)val2).GetComponentInChildren<Text>();
			if ((Object)(object)componentInChildren != (Object)null && componentInChildren.text == "Use")
			{
				((UnityEvent)val2.onClick).Invoke();
				MelonLogger.Msg("[AutoRepair] Use button clicked");
				return true;
			}
			MelonLogger.Msg("[AutoRepair] Use button found but text is: " + (((Object)(object)componentInChildren != (Object)null) ? componentInChildren.text : "null"));
		}
		return false;
	}

	private void CloseInventory()
	{
		GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Scene/BagPanel(Clone)/close@btn");
		Button val2 = (((Object)(object)val != (Object)null) ? val.GetComponent<Button>() : null);
		if ((Object)(object)val2 != (Object)null)
		{
			ButtonClickedEvent onClick = val2.onClick;
			if (onClick != null)
			{
				((UnityEvent)onClick).Invoke();
			}
		}
	}

	private void StartAutoEatStandalone()
	{
		if (selectedFoods.Count == 0)
		{
			showOutOfFoodPopup = true;
			outOfFoodPopupTimer = Time.unscaledTime + 5f;
			return;
		}
		isEating = true;
		eatStep = 0;
		eatScrollAttempts = 0;
		currentFoodIndex = 0;
		eatStepTimer = Time.time;
		savedGameSpeed = farmGameSpeed;
		eatStartedWithFarmActive = autoFarmEnabled;
		MelonLogger.Msg($"[AutoEat] Started. Foods: {selectedFoods.Count}, Energy: {currentEnergy}");
	}

	private void StopAutoEat(bool resume)
	{
		isEating = false;
		eatStep = 0;
		MelonLogger.Msg($"[AutoEat] Stopped. Resume={resume}, Energy={currentEnergy}");
		if (resume && eatStartedWithFarmActive)
		{
			OverridePlayerPosition = false;
			teleportFramesRemaining = 0;
			bool flag = farmPausedBySystem;
			farmPausedBySystem = false;
			if (flag && !autoFarmEnabled)
			{
				autoFarmEnabled = true;
				UpdateMarkerPositionsList();
				currentMarkerIndex = 0;
				hasStartPosition = false;
				visitedIndices.Clear();
			}
		}
	}

	private void ExecuteEatStep()
	{
		if (Time.time < eatStepTimer)
		{
			return;
		}
		switch (eatStep)
		{
		case 0:
			if (OpenInventory())
			{
				eatStep = 1;
				eatStepTimer = Time.time + 0.5f;
				eatScrollAttempts = 0;
			}
			else
			{
				CloseInventory();
				StopAutoEat(resume: true);
			}
			break;
		case 1:
		{
			if (currentFoodIndex >= selectedFoods.Count)
			{
				CloseInventory();
				showOutOfFoodPopup = true;
				outOfFoodPopupTimer = Time.unscaledTime + 5f;
				autoFarmEnabled = false;
				farmGameSpeed = 1f;
				StopAutoEat(resume: false);
				break;
			}
			string spriteName = selectedFoods[currentFoodIndex];
			if (IsFoodItemVisible(spriteName))
			{
				eatStep = 2;
				eatStepTimer = Time.time + 0.2f;
			}
			else if (eatScrollAttempts < 30)
			{
				ForceScrollDown();
				eatScrollAttempts++;
				eatStepTimer = Time.time + 0.15f;
			}
			else
			{
				currentFoodIndex++;
				eatScrollAttempts = 0;
				ResetScrollPosition();
				eatStepTimer = Time.time + 0.2f;
			}
			break;
		}
		case 2:
		{
			string spriteName2 = selectedFoods[currentFoodIndex];
			if (ClickFoodItem(spriteName2))
			{
				eatStep = 3;
				eatStepTimer = Time.time + 0.5f;
				break;
			}
			currentFoodIndex++;
			eatScrollAttempts = 0;
			ResetScrollPosition();
			eatStep = 1;
			eatStepTimer = Time.time + 0.2f;
			break;
		}
		case 3:
			if (ClickEatButton())
			{
				eatStep = 4;
				eatStepTimer = Time.time + 0.5f;
			}
			else
			{
				CloseInventory();
				StopAutoEat(resume: true);
			}
			break;
		case 4:
		{
			if (TryReadEnergy(out var current, out var max))
			{
				currentEnergy = current;
				maxEnergy = max;
			}
			MelonLogger.Msg($"[AutoEat] Step 4 check energy: {currentEnergy}");
			if (currentEnergy >= 100)
			{
				eatStep = 5;
				eatStepTimer = Time.time + 0.3f;
				break;
			}
			eatScrollAttempts = 0;
			ResetScrollPosition();
			eatStep = 1;
			eatStepTimer = Time.time + 0.3f;
			break;
		}
		case 5:
			CloseInventory();
			StopAutoEat(resume: true);
			break;
		}
	}

	private bool IsFoodItemVisible(string spriteName)
	{
		foreach (Image item in Object.FindObjectsOfType<Image>())
		{
			if ((Object)(object)item != (Object)null && (Object)(object)item.sprite != (Object)null && ((Component)item).gameObject.activeInHierarchy && ((Object)item.sprite).name == spriteName)
			{
				return true;
			}
		}
		return false;
	}

	private bool ClickFoodItem(string spriteName)
	{
		Il2CppArrayBase<Image> val = Object.FindObjectsOfType<Image>();
		Image val2 = null;
		foreach (Image item in val)
		{
			if ((Object)(object)item != (Object)null && (Object)(object)item.sprite != (Object)null && ((Component)item).gameObject.activeInHierarchy && ((Object)item.sprite).name == spriteName)
			{
				val2 = item;
				break;
			}
		}
		if ((Object)(object)val2 == (Object)null)
		{
			return false;
		}
		Transform val3 = ((Component)val2).transform;
		for (int i = 0; i < 5; i++)
		{
			if ((Object)(object)val3 == (Object)null)
			{
				break;
			}
			if (SimulateClickOnTarget(((Component)val3).gameObject))
			{
				return true;
			}
			val3 = val3.parent;
		}
		return false;
	}

	private bool ClickEatButton()
	{
		GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Scene/BagPanel(Clone)/tip@w@t/operate@go/operate1@btn");
		Button val2 = (((Object)(object)val != (Object)null) ? val.GetComponent<Button>() : null);
		if ((Object)(object)val2 != (Object)null && ((Selectable)val2).interactable)
		{
			Text componentInChildren = ((Component)val2).GetComponentInChildren<Text>();
			if ((Object)(object)componentInChildren != (Object)null && componentInChildren.text == "Eat")
			{
				((UnityEvent)val2.onClick).Invoke();
				MelonLogger.Msg("[AutoEat] Eat button clicked");
				return true;
			}
			MelonLogger.Msg("[AutoEat] Eat button text: " + (((Object)(object)componentInChildren != (Object)null) ? componentInChildren.text : "null"));
		}
		return false;
	}

	private void ResetScrollPosition()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Scene/BagPanel(Clone)/bag1@unbreakscroll/Content");
		if ((Object)(object)val != (Object)null)
		{
			Vector3 localPosition = val.transform.localPosition;
			localPosition.y = 0f;
			val.transform.localPosition = localPosition;
		}
	}

	private void UpdateNoThrowRecovery()
	{
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		if (!noThrowRecoveryActive)
		{
			return;
		}
		if (!noThrowPositionWasActive)
		{
			noThrowRecoveryActive = false;
			noThrowPositionDetected = false;
			noThrowRecoveryKeyIndex = -1;
			noThrowWaitingToRetry = true;
			noThrowRetryTime = Time.unscaledTime + 2f;
			MelonLogger.Msg("[NoThrow] Toast cleared, retrying in 2s...");
			return;
		}
		if (Time.unscaledTime - noThrowRecoveryStartTime > 6f)
		{
			noThrowRecoveryActive = false;
			noThrowRecoveryKeyIndex = -1;
			MelonLogger.Msg("[NoThrow] Recovery timeout after 6s");
			return;
		}
		if (noThrowRecoveryKeyIndex < 0)
		{
			noThrowRecoveryKeyIndex = 0;
			noThrowRecoveryStartTime = Time.unscaledTime;
			CloseInventory();
			SendEscMessage();
			MelonLogger.Msg("[NoThrow] Closed bag + sent ESC to cancel placement mode");
			return;
		}
		int num = (int)((Time.unscaledTime - noThrowRecoveryStartTime) / 0.5f) % noThrowMoveOffsets.Length;
		if (num != noThrowRecoveryKeyIndex)
		{
			noThrowRecoveryKeyIndex = num;
			GameObject val = FindPlayerRoot();
			if ((Object)(object)val != (Object)null)
			{
				Vector3 val2 = noThrowMoveOffsets[noThrowRecoveryKeyIndex];
				Vector3 targetPos = val.transform.position + val2;
				TeleportTo(targetPos);
				MelonLogger.Msg($"[NoThrow] Moving player direction {noThrowRecoveryKeyIndex}");
			}
		}
	}

	private void CheckToolDurabilityToast()
	{
		bool flag = false;
		bool flag2 = false;
		GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Tip/TipPanel(Clone)/ToastPanel(Clone)/toasts@t");
		if ((Object)(object)val != (Object)null)
		{
			int childCount = val.transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				Transform child = val.transform.GetChild(i);
				if ((Object)(object)child == (Object)null || !((Component)child).gameObject.activeInHierarchy)
				{
					continue;
				}
				Transform val2 = child.Find("AniRoot@ani/root_visible@go/root_visible/value@txt");
				if ((Object)(object)val2 == (Object)null || !((Component)val2).gameObject.activeInHierarchy)
				{
					continue;
				}
				foreach (Component component in ((Component)val2).gameObject.GetComponents<Component>())
				{
					if ((Object)(object)component == (Object)null)
					{
						continue;
					}
					try
					{
						Type il2CppType = ((Object)component).GetIl2CppType();
						if (((MemberInfo)il2CppType).Name != "XDText")
						{
							continue;
						}
						PropertyInfo property = il2CppType.GetProperty("text");
						if (!(property == (PropertyInfo)null))
						{
							Object value = property.GetValue((Object)(object)component);
							string text = ((value != null) ? value.ToString() : "");
							if (text.Contains("Tool durability depleted"))
							{
								flag = true;
							}
							if (text.Contains("No available throwing position"))
							{
								flag2 = true;
							}
						}
						break;
					}
					catch
					{
						break;
					}
				}
			}
		}
		if (flag && !toolDurabilityWasActive)
		{
			toolDurabilityDepleted = true;
		}
		if (flag2 && !noThrowPositionWasActive)
		{
			noThrowPositionDetected = true;
			noThrowRecoveryActive = true;
			if ((isRepairing || isAutoRepairRunning) && !autoRepairWaiting)
			{
				CloseInventory();
				isRepairing = false;
				isAutoRepairRunning = false;
				autoRepairWaiting = false;
				repairStep = 0;
				autoRepairUseCount = 0;
			}
		}
		toolDurabilityWasActive = flag;
		noThrowPositionWasActive = flag2;
	}

	private bool TryReadEnergy(out int current, out int max)
	{
		current = -1;
		max = -1;
		GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation/top_left_layout@go/energy_bar@go@w/root/energy_progress@go/energy_more@slider/energy_progress@txt");
		if ((Object)(object)val == (Object)null)
		{
			return false;
		}
		foreach (Component component in val.GetComponents<Component>())
		{
			if ((Object)(object)component == (Object)null)
			{
				continue;
			}
			try
			{
				Type il2CppType = ((Object)component).GetIl2CppType();
				if (((MemberInfo)il2CppType).Name == "XDText")
				{
					PropertyInfo property = il2CppType.GetProperty("text");
					if (property == (PropertyInfo)null)
					{
						return false;
					}
					Object value = property.GetValue((Object)(object)component);
					string[] array = ((value != null) ? value.ToString() : "").Split('/', 0);
					if (array.Length == 2 && int.TryParse(array[0].Trim(), out current) && int.TryParse(array[1].Trim(), out max))
					{
						return true;
					}
				}
			}
			catch
			{
			}
		}
		return false;
	}

	[Obsolete]
	public override void OnApplicationStart()
	{
		ApplyBuildBypassPatches();
		MelonLogger.Msg("[HeartopiaWEALLSKID] OnApplicationStart complete");
	}

	public override void OnSceneWasLoaded(int buildIndex, string sceneName)
	{
		if (!_buildPatchApplied)
		{
			ApplyBuildBypassPatches();
		}
	}

	private static void RetryBuildBypassPatch()
	{
		if (!_buildPatchApplied && !(Time.unscaledTime < _nextBuildPatchRetryAt))
		{
			_nextBuildPatchRetryAt = Time.unscaledTime + 2f;
			ApplyBuildBypassPatches();
		}
	}

	private static void ApplyBuildBypassPatches()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected O, but got Unknown
		if (_buildPatchApplied)
		{
			return;
		}
		try
		{
			Harmony val = new Harmony("heartopia.build.bypass");
			Type type = AccessTools.TypeByName("XDT.Physics.PhysicsManager");
			if (type == null)
			{
				MelonLogger.Warning("[BuildBypass] Direct lookup failed. Loading Il2CppPhysicsManager.dll manually...");
				string text = Path.Combine("MelonLoader", "Il2CppAssemblies", "Il2CppPhysicsManager.dll");
				if (File.Exists(text))
				{
					try
					{
						Assembly assembly = Assembly.LoadFrom(text);
						if (assembly != null)
						{
							Type[] types = assembly.GetTypes();
							foreach (Type type2 in types)
							{
								if (type2.Name.Contains("PhysicsManager"))
								{
									if (type == null)
									{
										type = type2;
									}
									if (type2.FullName == "XDT.Physics.PhysicsManager")
									{
										type = type2;
										break;
									}
								}
							}
						}
					}
					catch (Exception ex)
					{
						MelonLogger.Error("[BuildBypass] Assembly load error: " + ex.Message);
					}
				}
				else
				{
					MelonLogger.Error("[BuildBypass] File not found: " + text);
				}
			}
			if (type == null)
			{
				MelonLogger.Error("[BuildBypass] PhysicsManager type NOT found in any assembly. Bypass will NOT work.");
				return;
			}
			HarmonyMethod val2 = new HarmonyMethod(typeof(HeartopiaComplete), "BuildBypassPrefix", (Type[])null);
			int num = 0;
			MethodInfo[] methods = type.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (MethodInfo methodInfo in methods)
			{
				if (methodInfo.Name == "OverlapBoxNonAlloc" || methodInfo.Name == "OverlapSphereNonAlloc")
				{
					try
					{
						val.Patch((MethodBase)methodInfo, val2, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
						num++;
					}
					catch (Exception ex2)
					{
						MelonLogger.Warning("[BuildBypass] Could not patch " + methodInfo.Name + ": " + ex2.Message);
					}
				}
			}
			if (num > 0)
			{
				_buildPatchApplied = true;
				MelonLogger.Msg($"[BuildBypass] SUCCESS — {num} method(s) patched!");
			}
			else
			{
				MelonLogger.Error("[BuildBypass] No OverlapBoxNonAlloc/OverlapSphereNonAlloc found on type!");
			}
		}
		catch (Exception ex3)
		{
			MelonLogger.Error("[BuildBypass] Patch error: " + ex3.Message);
		}
	}

	public static bool BuildBypassPrefix(ref int __result)
	{
		if (!BuildBypassActive)
		{
			return true;
		}
		__result = 0;
		return false;
	}

	private void DrawBulkContent(float w, float h)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		float num = 20f;
		float num2 = num;
		float num3 = w - num * 2f;
		DrawSectionHeader(new Rect(num, num2, num3, 30f), "BULK ITEM SELECTOR");
		num2 += 40f;
		if (CustomButton(new Rect(num, num2, num3, 35f), "[R] REFRESH & SCAN BAG"))
		{
			bulkDiscoveredItems.Clear();
			bulkSlotCache.Clear();
			bulkSelectedID = "";
			MelonLogger.Msg("[Bulk] Cache cleared. Open inventory to rescan.");
		}
		num2 += 45f;
		CustomLabel(new Rect(num, num2, num3, 20f), "DETECTED UI ITEMS (Open Bag to Scan):");
		num2 += 25f;
		float num4 = 200f;
		Rect val = default(Rect);
		((Rect)(ref val))._002Ector(num, num2, num3, num4);
		Rect val2 = default(Rect);
		((Rect)(ref val2))._002Ector(0f, 0f, num3 - 20f, (float)bulkDiscoveredItems.Count * 28f);
		GUI.Box(val, "");
		bulkScrollPos = GUI.BeginScrollView(val, bulkScrollPos, val2);
		for (int i = 0; i < bulkDiscoveredItems.Count; i++)
		{
			string text = bulkDiscoveredItems[i];
			bool flag = bulkSelectedID == text;
			string text2 = text.Replace("ui_item_normal_p_", "").ToUpper();
			if (CustomButton(new Rect(0f, (float)(i * 28), num3 - 20f, 24f), "[" + (flag ? "X" : " ") + "] " + text2, flag))
			{
				bulkSelectedID = text;
			}
		}
		GUI.EndScrollView();
		num2 += num4 + 15f;
		if (!string.IsNullOrEmpty(bulkSelectedID))
		{
			int value = (bulkSlotCache.ContainsKey(bulkSelectedID) ? bulkSlotCache[bulkSelectedID].Count : 0);
			DrawCard(new Rect(num, num2, num3, 100f), new Color(0.9f, 1f, 1f, 0.5f));
			CustomLabel(new Rect(num + 10f, num2 + 10f, num3 - 20f, 20f), "SELECTED: " + bulkSelectedID.Replace("ui_item_normal_p_", ""));
			Rect r = default(Rect);
			((Rect)(ref r))._002Ector(num + 10f, num2 + 30f, num3 - 20f, 20f);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 1);
			defaultInterpolatedStringHandler.AppendLiteral("FOUND SLOTS: ");
			defaultInterpolatedStringHandler.AppendFormatted(value);
			CustomLabel(r, defaultInterpolatedStringHandler.ToStringAndClear());
			if (CustomButton(new Rect(num + 10f, num2 + 55f, num3 - 20f, 35f), "SELECT ALL (Bulk Add)", isActive: true))
			{
				ExecuteMultiClick();
			}
			num2 += 110f;
		}
		else
		{
			CustomLabel(new Rect(num, num2, num3, 20f), "Status: Waiting for selection...");
			num2 += 30f;
		}
		lastContentHeights[10] = num2 + 50f;
	}

	private void ExecuteMultiClick()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		if (string.IsNullOrEmpty(bulkSelectedID) || !bulkSlotCache.ContainsKey(bulkSelectedID))
		{
			return;
		}
		PointerEventData val = new PointerEventData(EventSystem.current);
		int num = 0;
		foreach (Transform item in bulkSlotCache[bulkSelectedID])
		{
			if ((Object)(object)item == (Object)null || !((Component)item).gameObject.activeInHierarchy)
			{
				continue;
			}
			Transform val2 = item.Find("Root/add@w");
			if ((Object)(object)val2 != (Object)null)
			{
				for (int i = 0; i < 200; i++)
				{
					ExecuteEvents.Execute<IPointerClickHandler>(((Component)val2).gameObject, (BaseEventData)(object)val, ExecuteEvents.pointerClickHandler);
				}
				num++;
			}
		}
		MelonLogger.Msg($"[Bulk] Executed click on {num} items.");
	}

	private void ScanMeteorites()
	{
		if (!showMeteoriteESP || Time.time - lastMeteorScanTime < 1f)
		{
			return;
		}
		lastMeteorScanTime = Time.time;
		meteorList.Clear();
		foreach (GameObject item in Object.FindObjectsOfType<GameObject>())
		{
			if ((Object)(object)item != (Object)null && item.activeInHierarchy && ((Object)item).name.StartsWith("p_rock_meteorite"))
			{
				meteorList.Add(item);
			}
		}
	}

	public HeartopiaComplete()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_081e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0823: Unknown result type (might be due to invalid IL or missing references)
		//IL_0839: Unknown result type (might be due to invalid IL or missing references)
		//IL_083e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0854: Unknown result type (might be due to invalid IL or missing references)
		//IL_0859: Unknown result type (might be due to invalid IL or missing references)
		//IL_086f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0874: Unknown result type (might be due to invalid IL or missing references)
		//IL_088a: Unknown result type (might be due to invalid IL or missing references)
		//IL_088f: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08db: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0912: Unknown result type (might be due to invalid IL or missing references)
		//IL_0917: Unknown result type (might be due to invalid IL or missing references)
		//IL_092e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0933: Unknown result type (might be due to invalid IL or missing references)
		//IL_094a: Unknown result type (might be due to invalid IL or missing references)
		//IL_094f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0966: Unknown result type (might be due to invalid IL or missing references)
		//IL_096b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0982: Unknown result type (might be due to invalid IL or missing references)
		//IL_0987: Unknown result type (might be due to invalid IL or missing references)
		//IL_099e: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09db: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a62: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a83: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c43: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c76: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ccf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ceb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d07: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d72: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d77: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d93: Unknown result type (might be due to invalid IL or missing references)
		//IL_0daa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0daf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dfe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ede: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0efa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fda: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fdf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1002: Unknown result type (might be due to invalid IL or missing references)
		//IL_1007: Unknown result type (might be due to invalid IL or missing references)
		//IL_101d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1022: Unknown result type (might be due to invalid IL or missing references)
		//IL_1038: Unknown result type (might be due to invalid IL or missing references)
		//IL_103d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1053: Unknown result type (might be due to invalid IL or missing references)
		//IL_1058: Unknown result type (might be due to invalid IL or missing references)
		//IL_106e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1073: Unknown result type (might be due to invalid IL or missing references)
		//IL_1089: Unknown result type (might be due to invalid IL or missing references)
		//IL_108e: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_10bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_10da: Unknown result type (might be due to invalid IL or missing references)
		//IL_10df: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_10fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1112: Unknown result type (might be due to invalid IL or missing references)
		//IL_1117: Unknown result type (might be due to invalid IL or missing references)
		//IL_112e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1133: Unknown result type (might be due to invalid IL or missing references)
		//IL_114a: Unknown result type (might be due to invalid IL or missing references)
		//IL_114f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1166: Unknown result type (might be due to invalid IL or missing references)
		//IL_116b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1182: Unknown result type (might be due to invalid IL or missing references)
		//IL_1187: Unknown result type (might be due to invalid IL or missing references)
		//IL_119e: Unknown result type (might be due to invalid IL or missing references)
		//IL_11a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_11bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_11e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_11e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_11fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1201: Unknown result type (might be due to invalid IL or missing references)
		//IL_1217: Unknown result type (might be due to invalid IL or missing references)
		//IL_121c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1232: Unknown result type (might be due to invalid IL or missing references)
		//IL_1237: Unknown result type (might be due to invalid IL or missing references)
		//IL_124d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1252: Unknown result type (might be due to invalid IL or missing references)
		//IL_1268: Unknown result type (might be due to invalid IL or missing references)
		//IL_126d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1283: Unknown result type (might be due to invalid IL or missing references)
		//IL_1288: Unknown result type (might be due to invalid IL or missing references)
		//IL_12ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_12b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_12cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_12e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_12e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_12fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1301: Unknown result type (might be due to invalid IL or missing references)
		//IL_1317: Unknown result type (might be due to invalid IL or missing references)
		//IL_131c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1332: Unknown result type (might be due to invalid IL or missing references)
		//IL_1337: Unknown result type (might be due to invalid IL or missing references)
		//IL_134d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1352: Unknown result type (might be due to invalid IL or missing references)
		//IL_1368: Unknown result type (might be due to invalid IL or missing references)
		//IL_136d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1383: Unknown result type (might be due to invalid IL or missing references)
		//IL_1388: Unknown result type (might be due to invalid IL or missing references)
		//IL_139f: Unknown result type (might be due to invalid IL or missing references)
		//IL_13a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_13bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_13c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_13d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_13dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_13f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_13f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_140f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1414: Unknown result type (might be due to invalid IL or missing references)
		//IL_142b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1430: Unknown result type (might be due to invalid IL or missing references)
		//IL_1453: Unknown result type (might be due to invalid IL or missing references)
		//IL_1458: Unknown result type (might be due to invalid IL or missing references)
		//IL_146e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1473: Unknown result type (might be due to invalid IL or missing references)
		//IL_1489: Unknown result type (might be due to invalid IL or missing references)
		//IL_148e: Unknown result type (might be due to invalid IL or missing references)
		//IL_14a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_14a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_14bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_14c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_14da: Unknown result type (might be due to invalid IL or missing references)
		//IL_14df: Unknown result type (might be due to invalid IL or missing references)
		//IL_14f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_14fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1510: Unknown result type (might be due to invalid IL or missing references)
		//IL_1515: Unknown result type (might be due to invalid IL or missing references)
		//IL_152b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1530: Unknown result type (might be due to invalid IL or missing references)
		//IL_1547: Unknown result type (might be due to invalid IL or missing references)
		//IL_154c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1563: Unknown result type (might be due to invalid IL or missing references)
		//IL_1568: Unknown result type (might be due to invalid IL or missing references)
		//IL_157f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1584: Unknown result type (might be due to invalid IL or missing references)
		//IL_159b: Unknown result type (might be due to invalid IL or missing references)
		//IL_15a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_15b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_15bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_15d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_15d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_15ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_15f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_160b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1610: Unknown result type (might be due to invalid IL or missing references)
		//IL_1627: Unknown result type (might be due to invalid IL or missing references)
		//IL_162c: Unknown result type (might be due to invalid IL or missing references)
		//IL_164f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1654: Unknown result type (might be due to invalid IL or missing references)
		//IL_166a: Unknown result type (might be due to invalid IL or missing references)
		//IL_166f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1685: Unknown result type (might be due to invalid IL or missing references)
		//IL_168a: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_16bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_16c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_16d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_16db: Unknown result type (might be due to invalid IL or missing references)
		//IL_16f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_16f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_170c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1711: Unknown result type (might be due to invalid IL or missing references)
		//IL_1727: Unknown result type (might be due to invalid IL or missing references)
		//IL_172c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1743: Unknown result type (might be due to invalid IL or missing references)
		//IL_1748: Unknown result type (might be due to invalid IL or missing references)
		//IL_175f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1764: Unknown result type (might be due to invalid IL or missing references)
		//IL_177b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1780: Unknown result type (might be due to invalid IL or missing references)
		//IL_1797: Unknown result type (might be due to invalid IL or missing references)
		//IL_179c: Unknown result type (might be due to invalid IL or missing references)
		//IL_17b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_17b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_17cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_17d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_17eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_17f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1807: Unknown result type (might be due to invalid IL or missing references)
		//IL_180c: Unknown result type (might be due to invalid IL or missing references)
		//IL_182f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1834: Unknown result type (might be due to invalid IL or missing references)
		//IL_184a: Unknown result type (might be due to invalid IL or missing references)
		//IL_184f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1865: Unknown result type (might be due to invalid IL or missing references)
		//IL_186a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1880: Unknown result type (might be due to invalid IL or missing references)
		//IL_1885: Unknown result type (might be due to invalid IL or missing references)
		//IL_189b: Unknown result type (might be due to invalid IL or missing references)
		//IL_18a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_18b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_18bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_18d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_18d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_18f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1907: Unknown result type (might be due to invalid IL or missing references)
		//IL_190c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1923: Unknown result type (might be due to invalid IL or missing references)
		//IL_1928: Unknown result type (might be due to invalid IL or missing references)
		//IL_193f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1944: Unknown result type (might be due to invalid IL or missing references)
		//IL_195b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1960: Unknown result type (might be due to invalid IL or missing references)
		//IL_1977: Unknown result type (might be due to invalid IL or missing references)
		//IL_197c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1993: Unknown result type (might be due to invalid IL or missing references)
		//IL_1998: Unknown result type (might be due to invalid IL or missing references)
		//IL_19af: Unknown result type (might be due to invalid IL or missing references)
		//IL_19b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_19cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_19d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_19e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_19ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a03: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a08: Unknown result type (might be due to invalid IL or missing references)
		iconResourceNames = new Dictionary<string, string>
		{
			{ "AF", "HeartopiaWEALLUNKNOWCHEATS.Assets.Icons.AF.png" },
			{ "CK", "HeartopiaWEALLUNKNOWCHEATS.Assets.Icons.CK.png" },
			{ "RS", "HeartopiaWEALLUNKNOWCHEATS.Assets.Icons.RS.png" },
			{ "FS", "HeartopiaWEALLUNKNOWCHEATS.Assets.Icons.FS.png" },
			{ "BD", "HeartopiaWEALLUNKNOWCHEATS.Assets.Icons.BD.png" },
			{ "TP", "HeartopiaWEALLUNKNOWCHEATS.Assets.Icons.TP.png" },
			{ "ES", "HeartopiaWEALLUNKNOWCHEATS.Assets.Icons.ES.png" },
			{ "BB", "HeartopiaWEALLUNKNOWCHEATS.Assets.Icons.BB.png" },
			{ "SN", "HeartopiaWEALLUNKNOWCHEATS.Assets.Icons.SN.png" },
			{ "KB", "HeartopiaWEALLUNKNOWCHEATS.Assets.Icons.KB.png" },
			{ "BK", "HeartopiaWEALLUNKNOWCHEATS.Assets.Icons.BK.png" },
			{ "AD", "HeartopiaWEALLUNKNOWCHEATS.Assets.Icons.AD.png" },
			{ "ST", "HeartopiaWEALLUNKNOWCHEATS.Assets.Icons.ST.png" },
			{ "OK", "HeartopiaWEALLUNKNOWCHEATS.Assets.Icons.OK.png" },
			{ "MD", "HeartopiaWEALLUNKNOWCHEATS.Assets.Icons.MD.png" }
		};
		eventInputModuleStates = new Dictionary<BaseInputModule, bool>();
		prevEventSystemNavigation = true;
		npcList = new List<NpcInfo>
		{
			new NpcInfo("Bob", -7.8f, 33.9f, 25.7f),
			new NpcInfo("Dorothee", -13.2f, 33.9f, 26.1f),
			new NpcInfo("Joan", 7.8f, 33.8f, 9.2f),
			new NpcInfo("Bailey J", 11.3f, 37.1f, 6f),
			new NpcInfo("Naniwa", 49.4f, 28.7f, 11f),
			new NpcInfo("Zhen Li", 21.7f, 16.5f, -78.7f),
			new NpcInfo("Ka Ching", -63f, 27.8f, 61.7f),
			new NpcInfo("Andrew", 47.3f, 25.1f, 73.3f),
			new NpcInfo("Bill", -46.3f, 11.3f, -149.3f),
			new NpcInfo("Will", -64.8f, 16.2f, -197f),
			new NpcInfo("Varnie", -187.9f, 26.7f, -93.4f),
			new NpcInfo("Cassie", 173.7f, 28.8f, -96.9f),
			new NpcInfo("Pattie", 191.4f, 32.4f, 94.4f),
			new NpcInfo("Massimo", -12.2f, 31.6f, 43.2f)
		};
		blueberryCooldowns = new Dictionary<int, float>();
		raspberryCooldowns = new Dictionary<int, float>();
		blackTruffleCooldowns = new Dictionary<int, float>();
		buttonMushroomCooldowns = new Dictionary<int, float>();
		oysterMushroomCooldowns = new Dictionary<int, float>();
		shiitakeCooldowns = new Dictionary<int, float>();
		pennyBunCooldowns = new Dictionary<int, float>();
		mushroomTypeNames = new string[6] { "Black Truffle", "Button Mushroom", "Oyster Mushroom", "Shiitake", "Penny Bun", "All Mushrooms" };
		blueberryPositions = (Vector3[])(object)new Vector3[72]
		{
			new Vector3(-5.86f, 23.17f, 99.33f),
			new Vector3(-14.15f, 22.26f, 105.27f),
			new Vector3(-28.76f, 20.56f, 113.32f),
			new Vector3(-40.26f, 20.28f, 115.89f),
			new Vector3(-58.97f, 20.68f, 117.67f),
			new Vector3(-65.91f, 20.14f, 123.47f),
			new Vector3(-78.43f, 20.29f, 121.14f),
			new Vector3(-93.45f, 20.52f, 118.26f),
			new Vector3(21.94f, 22.14f, 98.96f),
			new Vector3(37.23f, 20.74f, 100.19f),
			new Vector3(47.98f, 21.6f, 94.41f),
			new Vector3(64.27f, 21f, 94.7f),
			new Vector3(76.87f, 20.5f, 97.59f),
			new Vector3(80.03f, 20.47f, 108.47f),
			new Vector3(74.95f, 20.64f, 137.79f),
			new Vector3(45.61f, 20.67f, 141.06f),
			new Vector3(24.01f, 21.66f, 146.53f),
			new Vector3(9.77f, 21.48f, 147.94f),
			new Vector3(-23.05f, 20.09f, 158.1f),
			new Vector3(-44.83f, 19.96f, 164.72f),
			new Vector3(97.88f, 22.73f, 52.9f),
			new Vector3(100.22f, 22.88f, 43.81f),
			new Vector3(97.27f, 23.1f, 67.74f),
			new Vector3(121.26f, 23.08f, 84.34f),
			new Vector3(137.91f, 23.15f, 82.24f),
			new Vector3(142.78f, 22.95f, 63.66f),
			new Vector3(123.6f, 22.89f, 43.15f),
			new Vector3(96.94f, 22.82f, 28.91f),
			new Vector3(97.84f, 22.82f, 18.08f),
			new Vector3(97.85f, 22.83f, 7.06f),
			new Vector3(103.39f, 22.97f, 1.14f),
			new Vector3(110.07f, 21.81f, -11.87f),
			new Vector3(124.84f, 22.04f, -4.28f),
			new Vector3(93.88f, 21.75f, -22.81f),
			new Vector3(89.69f, 21.88f, -30.47f),
			new Vector3(93.98f, 21.57f, -41.11f),
			new Vector3(89.38f, 20.78f, -58.92f),
			new Vector3(82.51f, 20.87f, -63.06f),
			new Vector3(75.68f, 20.65f, -76.41f),
			new Vector3(76.12f, 20.53f, -86.39f),
			new Vector3(-102.05f, 19.36f, -70.15f),
			new Vector3(-96.11f, 19.69f, -77.12f),
			new Vector3(-91.35f, 19.47f, -92.45f),
			new Vector3(-111.74f, 19.18f, -60.99f),
			new Vector3(-117.23f, 19.84f, -54.52f),
			new Vector3(-118.64f, 19.95f, -42.71f),
			new Vector3(-120.71f, 20.37f, -28.66f),
			new Vector3(-123.18f, 19.91f, -26.54f),
			new Vector3(-127.92f, 21.14f, -3.41f),
			new Vector3(-129.59f, 20.66f, 27.85f),
			new Vector3(-132.93f, 21.48f, 48.36f),
			new Vector3(-131.08f, 21.88f, 66.78f),
			new Vector3(-132.79f, 21.7f, 75.47f),
			new Vector3(-135.89f, 23.12f, 86.09f),
			new Vector3(-16.93f, 20.17f, 140.75f),
			new Vector3(-68.31f, 20.36f, 143.23f),
			new Vector3(-82.89f, 20.23f, 159.33f),
			new Vector3(-97.04f, 20.14f, 165.01f),
			new Vector3(-116.84f, 20.05f, 148.01f),
			new Vector3(-112.68f, 20.21f, 124.94f),
			new Vector3(-105.49f, 20.18f, 119.81f),
			new Vector3(31.73f, 21.5f, 124.29f),
			new Vector3(141.92f, 23.06f, 24.95f),
			new Vector3(141.98f, 22.85f, 8.89f),
			new Vector3(149.34f, 20.9f, -25.04f),
			new Vector3(126.56f, 21.47f, -57.81f),
			new Vector3(109.28f, 21.17f, -61.6f),
			new Vector3(112.94f, 20.65f, -109.74f),
			new Vector3(-125.76f, 21.13f, 5.11f),
			new Vector3(-123.9f, 21.98f, 19.82f),
			new Vector3(5.07f, 23.09f, 97.91f),
			new Vector3(127.5f, 21.23f, -84.44f)
		};
		raspberryPositions = (Vector3[])(object)new Vector3[17]
		{
			new Vector3(-168.1f, 20.1f, -44.82f),
			new Vector3(-159.86f, 19.99f, -60.52f),
			new Vector3(-135.03f, 18.95f, -70.75f),
			new Vector3(-198.25f, 21.78f, -71.53f),
			new Vector3(-124.88f, 19.07f, -113.42f),
			new Vector3(-106.8f, 19.11f, -104.88f),
			new Vector3(-153.52f, 20.7f, -15.07f),
			new Vector3(-173.6f, 20.71f, -7.49f),
			new Vector3(-189.19f, 20.02f, 8.1f),
			new Vector3(-176.01f, 20.65f, 12.34f),
			new Vector3(-201.96f, 19.37f, -18.05f),
			new Vector3(-159.2f, 20.92f, 30.83f),
			new Vector3(-178.5f, 21.6f, 43.58f),
			new Vector3(-193.46f, 23.25f, 38.61f),
			new Vector3(-177.76f, 21.35f, 68.47f),
			new Vector3(-163.76f, 21.49f, 79.07f),
			new Vector3(-160.83f, 19.05f, -103.41f)
		};
		blackTrufflePositions = (Vector3[])(object)new Vector3[7]
		{
			new Vector3(258.11917f, 13.1247f, 95.18241f),
			new Vector3(266.56516f, 12.242343f, 95.843796f),
			new Vector3(276.57153f, 14.8467045f, 121.451065f),
			new Vector3(291.32843f, 15.1916895f, 124.70406f),
			new Vector3(296.50623f, 15.075297f, 95.915215f),
			new Vector3(272.0476f, 12.944277f, 109.140396f),
			new Vector3(291.60233f, 13.903f, 105.388466f)
		};
		buttonMushroomPositions = (Vector3[])(object)new Vector3[15]
		{
			new Vector3(-219.81989f, 12.863783f, 6.995692f),
			new Vector3(-209.67102f, 14.611914f, 12.280019f),
			new Vector3(-188.10733f, 23.620789f, 52.983383f),
			new Vector3(-206.66837f, 25.580238f, 62.471508f),
			new Vector3(-219.41385f, 26.209476f, 68.286575f),
			new Vector3(-178.53168f, 21.683254f, -28.377129f),
			new Vector3(-178.18193f, 20.800488f, -49.813683f),
			new Vector3(-185.26447f, 21.74638f, -59.166008f),
			new Vector3(-180.07019f, 22.489325f, -76.95044f),
			new Vector3(-167.65816f, 18.155956f, -110.484276f),
			new Vector3(-170.02254f, 16.631662f, -119.88362f),
			new Vector3(-161.0693f, 14.023835f, -132.04854f),
			new Vector3(-180.59276f, 12.251084f, -135.39578f),
			new Vector3(-186.11317f, 14.144576f, -125.92807f),
			new Vector3(-197.95465f, 12.347435f, -127.35137f)
		};
		oysterMushroomPositions = (Vector3[])(object)new Vector3[18]
		{
			new Vector3(36.603138f, 26.140745f, 212.39085f),
			new Vector3(22.02907f, 23.773409f, 221.24048f),
			new Vector3(12.922014f, 21.23306f, 225.12161f),
			new Vector3(-0.9422143f, 18.496496f, 226.75774f),
			new Vector3(9.433376f, 23.0164f, 206.97453f),
			new Vector3(3.6102583f, 22.964987f, 201.64694f),
			new Vector3(3.932232f, 22.352417f, 184.51535f),
			new Vector3(-28.873367f, 28.37918f, 197.50758f),
			new Vector3(-56.380577f, 28.008535f, 206.6419f),
			new Vector3(-62.117287f, 28.045158f, 194.92166f),
			new Vector3(-101.66217f, 27.97838f, 189.68237f),
			new Vector3(-104.37818f, 27.914513f, 201.19038f),
			new Vector3(-125.654144f, 22.270565f, 199.15884f),
			new Vector3(-132.05075f, 22.796482f, 203.54562f),
			new Vector3(-141.4796f, 22.091063f, 214.19563f),
			new Vector3(-142.21611f, 22.63506f, 229.41994f),
			new Vector3(-138.21072f, 22.624907f, 240.79318f),
			new Vector3(-76.79475f, 28.030216f, 223.54759f)
		};
		shiitakePositions = (Vector3[])(object)new Vector3[17]
		{
			new Vector3(-66.63026f, 14.248707f, -169.89787f),
			new Vector3(-70.33565f, 13.24041f, -160.68987f),
			new Vector3(-61.56927f, 11.290156f, -152.04706f),
			new Vector3(-51.771645f, 11.449502f, -136.10144f),
			new Vector3(-62.903843f, 13.680628f, -129.31876f),
			new Vector3(-32.297615f, 18.651884f, -91.30479f),
			new Vector3(-26.793291f, 15.447244f, -96.99345f),
			new Vector3(-12.055031f, 16.39201f, -94.07643f),
			new Vector3(-5.293756f, 15.075087f, -121.86501f),
			new Vector3(9.80363f, 15.104561f, -126.85864f),
			new Vector3(18.847363f, 16.56193f, -118.177895f),
			new Vector3(23.881632f, 17.297527f, -115.27069f),
			new Vector3(20.223291f, 12.006892f, -140.63441f),
			new Vector3(24.180252f, 13.485305f, -136.15556f),
			new Vector3(26.972084f, 12.410745f, -140.91699f),
			new Vector3(42.34155f, 16.02786f, -130.52852f),
			new Vector3(54.58406f, 18.172066f, -133.4542f)
		};
		pennyBunPositions = (Vector3[])(object)new Vector3[18]
		{
			new Vector3(175.89377f, 25.673292f, 55.985367f),
			new Vector3(180.02457f, 25.892359f, 60.441353f),
			new Vector3(187.69588f, 25.622156f, 55.114876f),
			new Vector3(184.02898f, 25.416122f, 44.353683f),
			new Vector3(194.9093f, 25.936949f, 38.572845f),
			new Vector3(175.02467f, 24.79388f, 31.811365f),
			new Vector3(202.54823f, 23.430618f, 21.530901f),
			new Vector3(190.92455f, 23.742212f, 21.381432f),
			new Vector3(184.34244f, 24.174671f, 16.652308f),
			new Vector3(196.90108f, 18.009937f, -9.080605f),
			new Vector3(173.62228f, 22.614656f, -11.601334f),
			new Vector3(178.25809f, 22.734026f, -18.766537f),
			new Vector3(187.413f, 18.540379f, -66.385445f),
			new Vector3(181.68016f, 18.743748f, -68.22398f),
			new Vector3(168.4952f, 20.419428f, -63.465252f),
			new Vector3(188.5058f, 21.651823f, -77.76804f),
			new Vector3(178.90808f, 23.501719f, -91.76882f),
			new Vector3(160.16594f, 25.659351f, -84.82663f)
		};
		mushroomPositions = (Vector3[])(object)new Vector3[0];
	}

	[CompilerGenerated]
	internal static int __BuildIconTexture__g__S(float v, out __c__DisplayClass267_0 A_1)
	{
		A_1 = default(__c__DisplayClass267_0);
		A_1 = default(__c__DisplayClass267_0);
		return Mathf.RoundToInt(v * A_1.scale);
	}

	[CompilerGenerated]
	internal static void __BuildIconTexture__g__Dot(int x, int y, Color c, out __c__DisplayClass267_0 A_3)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		A_3 = default(__c__DisplayClass267_0);
		A_3 = default(__c__DisplayClass267_0);
		if (x >= 0 && y >= 0 && !((float)x >= A_3.size) && !((float)y >= A_3.size))
		{
			int num = (int)((float)y * A_3.size + (float)x);
			Color val = A_3.pixels[num];
			float num2 = c.a + val.a * (1f - c.a);
			if (!(num2 <= 0f))
			{
				float num3 = (c.r * c.a + val.r * val.a * (1f - c.a)) / num2;
				float num4 = (c.g * c.a + val.g * val.a * (1f - c.a)) / num2;
				float num5 = (c.b * c.a + val.b * val.a * (1f - c.a)) / num2;
				A_3.pixels[num] = new Color(num3, num4, num5, num2);
			}
		}
	}

	[CompilerGenerated]
	internal static void __BuildIconTexture__g__FillRect(int x, int y, int w, int h, Color c, out __c__DisplayClass267_0 A_5)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		A_5 = default(__c__DisplayClass267_0);
		A_5 = default(__c__DisplayClass267_0);
		for (int i = y; i < y + h; i++)
		{
			for (int j = x; j < x + w; j++)
			{
				__BuildIconTexture__g__Dot(j, i, c, out A_5);
			}
		}
	}

	[CompilerGenerated]
	internal static void __BuildIconTexture__g__Line(int x0, int y0, int x1, int y1, Color c, int thickness, out __c__DisplayClass267_0 A_6)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		A_6 = default(__c__DisplayClass267_0);
		A_6 = default(__c__DisplayClass267_0);
		int num = Mathf.Abs(x1 - x0);
		int num2 = ((x0 < x1) ? 1 : (-1));
		int num3 = -Mathf.Abs(y1 - y0);
		int num4 = ((y0 < y1) ? 1 : (-1));
		int num5 = num + num3;
		int num6 = Mathf.Max(0, thickness / 2);
		while (true)
		{
			for (int i = -num6; i <= num6; i++)
			{
				for (int j = -num6; j <= num6; j++)
				{
					__BuildIconTexture__g__Dot(x0 + j, y0 + i, c, out A_6);
				}
			}
			if (x0 == x1 && y0 == y1)
			{
				break;
			}
			int num7 = 2 * num5;
			if (num7 >= num3)
			{
				num5 += num3;
				x0 += num2;
			}
			if (num7 <= num)
			{
				num5 += num;
				y0 += num4;
			}
		}
	}

	[CompilerGenerated]
	internal static void __BuildIconTexture__g__RectStroke(int x, int y, int w, int h, Color c, int thickness, out __c__DisplayClass267_0 A_6)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		A_6 = default(__c__DisplayClass267_0);
		A_6 = default(__c__DisplayClass267_0);
		__BuildIconTexture__g__FillRect(x, y, w, thickness, c, out A_6);
		__BuildIconTexture__g__FillRect(x, y + h - thickness, w, thickness, c, out A_6);
		__BuildIconTexture__g__FillRect(x, y, thickness, h, c, out A_6);
		__BuildIconTexture__g__FillRect(x + w - thickness, y, thickness, h, c, out A_6);
	}

	[CompilerGenerated]
	internal static void __BuildIconTexture__g__FillCircle(int cx, int cy, int radius, Color c, out __c__DisplayClass267_0 A_4)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		A_4 = default(__c__DisplayClass267_0);
		A_4 = default(__c__DisplayClass267_0);
		int num = radius * radius;
		for (int i = -radius; i <= radius; i++)
		{
			for (int j = -radius; j <= radius; j++)
			{
				if (j * j + i * i <= num)
				{
					__BuildIconTexture__g__Dot(cx + j, cy + i, c, out A_4);
				}
			}
		}
	}

	[CompilerGenerated]
	internal static void __BuildIconTexture__g__CircleStroke(int cx, int cy, int radius, Color c, int thickness, out __c__DisplayClass267_0 A_5)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		A_5 = default(__c__DisplayClass267_0);
		A_5 = default(__c__DisplayClass267_0);
		for (int i = 0; i < 360; i += 2)
		{
			float num = (float)i * Mathf.Deg2Rad;
			int cx2 = Mathf.RoundToInt((float)cx + Mathf.Cos(num) * (float)radius);
			int cy2 = Mathf.RoundToInt((float)cy + Mathf.Sin(num) * (float)radius);
			__BuildIconTexture__g__FillCircle(cx2, cy2, Mathf.Max(1, thickness / 2), c, out A_5);
		}
	}

	[CompilerGenerated]
	private void UpdateMarkerPositionsList_AddValid(Vector3[] positions, Dictionary<int, float> cooldowns, out __c__DisplayClass337_0 A_3)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		A_3 = default(__c__DisplayClass337_0);
		for (int i = 0; i < positions.Length; i++)
		{
			if (!cooldowns.ContainsKey(i) || Instance.now >= cooldowns[i])
			{
				markerPositions.Add(positions[i]);
			}
		}
	}

	[CompilerGenerated]
	internal static void __SetCooldownForNearest__g__CheckAndSet(Vector3[] positions, Dictionary<int, float> cooldowns, out __c__DisplayClass341_0 A_2)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		A_2 = default(__c__DisplayClass341_0);
		A_2 = default(__c__DisplayClass341_0);
		float num = 5f;
		int num2 = -1;
		for (int i = 0; i < positions.Length; i++)
		{
			float num3 = Vector3.Distance(positions[i], Instance.heldPlayer.transform.position);
			if (num3 < num)
			{
				num = num3;
				num2 = i;
			}
		}
		if (num2 != -1)
		{
			if (cooldowns.ContainsKey(num2))
			{
				cooldowns[num2] = Time.time + 125f;
			}
			else
			{
				cooldowns.Add(num2, Time.time + 125f);
			}
			MelonLogger.Msg($"[AutoFarm] Collected item index {num2}. Cooldown until {Time.time + 125f:F1}");
		}
	}

	[CompilerGenerated]
	private void __RunRadar__g__DrawSet(Vector3[] positions, Dictionary<int, float> cooldowns, Color color, string label, out __c__DisplayClass356_0 A_5)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		A_5 = default(__c__DisplayClass356_0);
		for (int i = 0; i < positions.Length; i++)
		{
			bool flag = false;
			if (cooldowns.ContainsKey(i) && Instance.now < cooldowns[i])
			{
				flag = true;
			}
			Color color2 = (flag ? Color.red : color);
			string text = (flag ? $"{label} [{cooldowns[i] - Instance.now:F0}s]" : label);
			string label2 = text;
			CreateMarker(positions[i], label2, color2, Instance.xRay, Instance.bg);
		}
	}
}
