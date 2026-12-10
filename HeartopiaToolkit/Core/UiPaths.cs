namespace HeartopiaToolkit.Core
{
    /// <summary>
    /// Every GameObject path / prefab name the toolkit relies on. All verified present in the 2026-12-06 client
    /// (xdt 1.1.1062b) via the memory dump. Paths are relative to the scene root, exactly as GameObject.Find expects.
    /// </summary>
    public static class UiPaths
    {
        public const string Root = "GameApp/startup_root(Clone)/XDUIRoot";

        // ---- status HUD ----
        public const string StatusPanelAniRoot = Root + "/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation";
        public const string EnergyText = StatusPanelAniRoot + "/top_left_layout@go/energy_bar@go@w/root/energy_progress@go/energy_more@slider/energy_progress@txt";
        public const string FishingPanel = Root + "/Status/FishingPanel(Clone)";
        public const string FishHoldJoy = FishingPanel + "/skill_main_hold@go@w/Joy@ani/joyAniRoot@ani/Icon";
        public const string JoyAni = StatusPanelAniRoot + "/right_layout@ani/middle_right_layout@go/skill_bar@w@go/skill_bar@go/main_joy@go@w/Joy@ani";
        public const string JoyStick = JoyAni + "/stick@frame/normal";
        public const string JoyRoot = StatusPanelAniRoot + "/right_layout@ani/middle_right_layout@go/skill_bar@w@go/skill_bar@go/main_joy@go@w";
        public const string BagBtn = StatusPanelAniRoot + "/right_layout@ani/top_right_layout@go@t/menu_bar@go/bag@go@btn@frame";
        public const string SnowSculpturePanel = Root + "/Status/SnowSculpturePanel(Clone)";
        public const string SnowWidgetContains = "SnowSculptureButtonWidget";

        // ---- bottom tracking bar (context interaction buttons) ----
        public const string Tracking = Root + "/Bottom/TrackingPanel(Clone)";
        public const string InteractBtn = Tracking + "/tracking_bar@w/tracking_common@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn";
        public const string TrackingChop = Tracking + "/tracking_bar@w/tracking_chop@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn";
        public const string TrackingMine = Tracking + "/tracking_bar@w/tracking_mine@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn";
        public const string TrackingHarvest = Tracking + "/tracking_bar@w/tracking_harvest@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn";
        public const string CookDangerBtn = Tracking + "/tracking_bar@w/tracking_cook_danger@list/CommonIconForCookDanger(Clone)/root_visible@go/icon@img@btn";
        public const string QuickAction = Tracking + "/tracking_bar@w/quick_action@btn";

        // ---- panels ----
        public const string CookConfirm = Root + "/Full/CookPanel(Clone)/AniRoot@queueanimation/detail@t/btnBar@go/confirm@swapbtn";
        public const string DialogueExit = Root + "/Scene/DialoguePanel(Clone)/AniRoot@go@ani/exit@btn@go";
        public const string BagPanel = Root + "/Scene/BagPanel(Clone)";
        public const string BagClose = BagPanel + "/close@btn";
        public const string BagScroll = BagPanel + "/bag1@unbreakscroll";
        public const string BagContent = BagScroll + "/Content";
        public const string BagUseBtn = BagPanel + "/tip@w@t/operate@go/operate1@btn";
        public const string TipPanel = Root + "/Tip/TipPanel(Clone)";
        public const string BottomDialog = TipPanel + "/BottomDialogPanel(Clone)";

        // ---- player rig ----
        public const string SkeletonBody = "p_player_skeleton(Clone)/sk_player_player_skeleton";

        // ---- item sprites ----
        public const string ItemSpritePrefix = "ui_item_normal";
        public const string RepairKitSprite = "ui_item_normal_p_toolrestorer_toolrestorer_1";

        // ---- world prefab names ----
        public const string BubblePrefix = "p_bubble_bubble_";
        public const string InsectPrefix = "p_insect_insect";
        public const string MeteoritePrefix = "p_rock_meteorite";

        // ---- drawing minigame ----
        public const string DrawingPanel = Root + "/Popup/DrawingPanel(Clone)";
        public const string DrawingAniRoot = DrawingPanel + "/AniRoot@queuegroup@queueanimation";
        public const string DrawingPaper = DrawingAniRoot + "/top/bg@img/paper";
        public const string DrawingView = DrawingAniRoot + "/top/canvasPanel/drawing_back_bg/drawing_canvas/drawing_bg@img/drawing_view@rimg";
        public const string DrawingTouch = DrawingAniRoot + "/top/canvasPanel/drawing_back_bg/drawing_canvas/touch@w";
        public const string DrawingBg = DrawingAniRoot + "/top/canvasPanel/drawing_back_bg/drawing_canvas/drawing_bg@img";
        public const string DrawingCanvasRoot = DrawingAniRoot + "/top/canvasPanel/drawing_back_bg/drawing_canvas";
        public const string PreviewView = DrawingBg + "/preview_view@rimg";
        public const string PreviewCanvasView = DrawingAniRoot + "/top/previewCanvasPanel@go/preview_drawing_bg/preview_drawing_canvas/preview_drawing_bg@img@go/preview_drawing_view@rimg";
        public const string BaseColorContent = DrawingAniRoot + "/Color/selectColor@scroll@go/Content";
        public const string ShadeScroll = DrawingAniRoot + "/Color/selectColorHueColor@scroll@go";
        public const string ShadeColorContent = ShadeScroll + "/Content";
        public const string ShadeBackBtn = DrawingAniRoot + "/Color/back@btn";
    }
}
