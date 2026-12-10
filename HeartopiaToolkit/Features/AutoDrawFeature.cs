// AutoDrawFeature.cs
//
// Port of WEALLSKID 3.0 "Auto Draw" (AutoDrawLogic.cs + DrawAutoDrawContent in HeartopiaComplete.cs).
//
// Two ways to get a picture onto Heartopia's drawing canvas:
//   * ApplyDirectly()  - writes the scaled pixels straight into the canvas RawImage's texture
//                        (RenderTexture blit / SetPixels on a readable Texture2D / new Texture2D),
//                        then mirrors the picture into the two preview RawImages.
//   * ApplyViaClicks()- walks the picture pixel by pixel, snaps each pixel to the nearest entry of
//                        the game's own palette (base colour + shade, OkLab distance), selects that
//                        colour in the Drawing panel and places the pixel with the hardware mouse
//                        (or with an in-process pointer dispatch, see UseNativeDispatch).
//
// NOTE on the reference build: in `_analysis/decompiled/.../AutoDrawLogic.cs` (and in the IL dump)
// the body of SimulateClicksCoroutine is an empty stub - the release build shipped only the helper
// infrastructure (palette reading, OkLab matching, canvas rect resolution, native pointer dispatch,
// shade-panel back button). The click-drawing loop in this file is reconstructed from those helpers
// and from the surviving constants (NEAR_BLACK_THRESHOLD, SOURCE_BLACK_ALLOW_RATIO, defaultClickDelay,
// _ignoreAlphaWhenDrawing). Desktop dump helpers from the original are intentionally not ported.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using MelonLoader;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using HeartopiaToolkit.Core;
using HeartopiaToolkit.UI;
#if !DUMMY
using Il2CppInterop.Runtime;
using System.Runtime.InteropServices;
#endif

namespace HeartopiaToolkit.Features
{
    public class AutoDrawFeature : Feature
    {
        private const string LogPrefix = "[自动绘画] ";

        // --- constants carried over from the original -------------------------------------------
        private const float NearBlackThreshold = 0.06f;        // NEAR_BLACK_THRESHOLD
        private const float SourceBlackAllowRatio = 0.08f;     // SOURCE_BLACK_ALLOW_RATIO
        private const float OriginalClickDelay = 0.05f;         // original defaultClickDelay
        private const string DefaultImagePath = @"C:\path\to\image.png";

        // --- constants of the reconstructed click loop ------------------------------------------
        private const float AlphaThreshold = 0.5f;             // pixels below this alpha are skipped unless alpha is ignored
        private const float PaletteSettleDelay = 0.2f;         // UI settle time after a palette click
        private const int MinClickGrid = 16;
        private const int MaxClickGridLimit = 256;
        private const int DefaultClickGrid = 64;
        private const int MaxHandlerSearchDepth = 8;           // ExecuteEvents-style parent walk for pointer handlers

        private const string CellButtonName = "cell@btn";      // child button of a palette cell
        private const string ColorImageName = "color@img";     // child image carrying the palette colour tint
        private const string DownMethodName = "OnPointerDown";
        private const string DragMethodName = "OnDrag";
        private const string UpMethodName = "OnPointerUp";

        private static readonly string[] CanvasRectCandidates = { "touch@w", "drawing_view@rimg", "drawing_bg@img", "drawing_canvas", "paper" };
        private static readonly string[] BuiltinUiNamespacePrefixes = { "UnityEngine", "UnityEngine.UI", "UnityEngine.EventSystems" };

        private sealed class PaletteColor
        {
            public Color Color;
            public GameObject BaseBtn;   // base colour cell (BaseColorContent)
            public int ShadeIndex;       // index inside ShadeColorContent after the base was clicked (-1 = base colour itself)
            public Vector3 Oklab;
        }

        private sealed class UiColorEntry
        {
            public GameObject Button;
            public Color Color;
            public Vector3 Oklab;
        }

        // --- state --------------------------------------------------------------------------------
        private Texture2D _loadedImage;
        private object _drawCoroutine; // MelonCoroutines.Start returns an opaque token
        private bool _ignoreAlphaWhenDrawing;
        private float _defaultClickDelay;
        private int _maxClickGrid;
        private bool _useNativeDispatch;
        private string _imagePath;

        public bool IsDrawing { get; private set; }
        public string Status { get; private set; }
        public Texture2D LoadedImage => _loadedImage;

        public float DefaultClickDelay
        {
            get => _defaultClickDelay;
            set
            {
                value = Mathf.Clamp(value, 0f, 2f);
                if (Mathf.Approximately(value, _defaultClickDelay)) return;
                _defaultClickDelay = value;
                Kernel.Settings.Set("AutoDraw.ClickDelay", value);
            }
        }

        /// Longest side of the pixel grid used by "Draw By Clicks" (source is bilinear-downsampled to fit).
        public int MaxClickGrid
        {
            get => _maxClickGrid;
            set
            {
                value = Mathf.Clamp(value, MinClickGrid, MaxClickGridLimit);
                if (value == _maxClickGrid) return;
                _maxClickGrid = value;
                Kernel.Settings.Set("AutoDraw.MaxGrid", value);
            }
        }

        /// Draw every pixel regardless of alpha (set automatically for JPEG sources, like the original).
        public bool IgnoreAlphaWhenDrawing
        {
            get => _ignoreAlphaWhenDrawing;
            set
            {
                if (value == _ignoreAlphaWhenDrawing) return;
                _ignoreAlphaWhenDrawing = value;
                Kernel.Settings.Set("AutoDraw.IgnoreAlpha", value);
            }
        }

        /// Deliver pointer events in-process (ExecuteEvents / il2cpp runtime invoke) instead of moving the real mouse.
        public bool UseNativeDispatch
        {
            get => _useNativeDispatch;
            set
            {
                if (value == _useNativeDispatch) return;
                _useNativeDispatch = value;
                Kernel.Settings.Set("AutoDraw.NativeDispatch", value);
            }
        }

        public AutoDrawFeature()
        {
            OwnTab("自动绘画");
            Status = "空闲";
            _imagePath = DefaultImagePath;
            _defaultClickDelay = OriginalClickDelay;
            _maxClickGrid = DefaultClickGrid;
            var settings = Kernel.Settings;
            if (settings != null)
            {
                _imagePath = settings.Get("AutoDraw.Path", DefaultImagePath) ?? DefaultImagePath;
                _defaultClickDelay = Mathf.Clamp(settings.GetFloat("AutoDraw.ClickDelay", OriginalClickDelay), 0f, 2f);
                _maxClickGrid = Mathf.Clamp(settings.GetInt("AutoDraw.MaxGrid", DefaultClickGrid), MinClickGrid, MaxClickGridLimit);
                _ignoreAlphaWhenDrawing = settings.GetBool("AutoDraw.IgnoreAlpha", false);
                _useNativeDispatch = settings.GetBool("AutoDraw.NativeDispatch", false);
            }
        }

        public override void OnDisable()
        {
            StopDrawing();
        }

        // =============================================================================================
        //  Public API
        // =============================================================================================

        /// Loads a PNG/JPG from disk into a readable Texture2D (ImageConversion.LoadImage).
        public Texture2D LoadImage(string absolutePath)
        {
            try
            {
                absolutePath = (absolutePath ?? string.Empty).Trim().Trim('"');
                if (absolutePath.Length == 0 || !File.Exists(absolutePath))
                {
                    Status = "找不到文件: " + absolutePath;
                    return null;
                }

                byte[] bytes = File.ReadAllBytes(absolutePath);
                Texture2D texture = new Texture2D(2, 2);
                if (!LoadImageBytes(texture, bytes))
                {
                    UnityEngine.Object.Destroy(texture);
                    Status = "解析图片数据失败.";
                    return null;
                }

                if (_loadedImage != null) UnityEngine.Object.Destroy(_loadedImage);
                _loadedImage = texture;

                string ext = Path.GetExtension(absolutePath)?.ToLowerInvariant() ?? string.Empty;
                _ignoreAlphaWhenDrawing = ext == ".jpg" || ext == ".jpeg";

                Status = $"图片已加载! {texture.width}x{texture.height}";
                Kernel.Log(LogPrefix + $"已加载图片 {absolutePath} ({texture.width}x{texture.height}), 透明度过滤模式: {(_ignoreAlphaWhenDrawing ? "忽略透明度 (JPEG)" : "按透明度阈值过滤")}");
                return texture;
            }
            catch (Exception ex)
            {
                Status = "加载出错: " + ex.Message;
                Kernel.LogError(LogPrefix + "加载图片出错: " + ex);
                return null;
            }
        }

        /// Writes the loaded image straight into the canvas texture (three strategies) and both previews.
        public void ApplyDirectly()
        {
            if (_loadedImage == null)
            {
                Status = "请先加载图片!";
                return;
            }

            try
            {
                GameObject view = GameObject.Find(UiPaths.DrawingView);
                if (view == null)
                {
                    Status = "找不到 drawing_view@rimg!";
                    Kernel.LogError(LogPrefix + "在路径找不到 drawing_view@rimg: " + UiPaths.DrawingView);
                    return;
                }

                RawImage rawImage = view.GetComponent<RawImage>();
                if (rawImage == null)
                {
                    Status = "drawing_view 没有 RawImage 组件!";
                    Kernel.LogError(LogPrefix + "drawing_view@rimg 上没有 RawImage");
                    return;
                }

                Texture texture = rawImage.texture;
                int width, height;
                if (texture != null)
                {
                    width = texture.width;
                    height = texture.height;
                }
                else
                {
                    RectTransform rt = rawImage.GetComponent<RectTransform>();
                    width = 512;
                    height = 512;
                    if (rt != null)
                    {
                        if (rt.rect.width > 0f) width = (int)rt.rect.width;
                        if (rt.rect.height > 0f) height = (int)rt.rect.height;
                    }
                }

                Texture2D scaled = ScaleTexture(_loadedImage, width, height);
                Color[] scaledPixels = Widgets.GetPixels(scaled);
                RenderTexture target = texture != null ? AsRenderTexture(texture) : null;
                Texture2D existing = texture != null ? AsTexture2D(texture) : null;
                string textureKind = target != null ? "RenderTexture" : (existing != null ? (existing.isReadable ? "可读 Texture2D" : "不可读 Texture2D") : "无/其他");
                Kernel.Log(LogPrefix + $"直接应用: 目标 {width}x{height}, 现有纹理: {textureKind}");

                if (target != null)
                {
                    // STRATEGY 1: blit into the existing RenderTexture
                    Texture2D temp = new Texture2D(width, height, TextureFormat.RGBA32, false);
                    Widgets.SetPixels(temp, scaledPixels);
                    temp.Apply();
                    RenderTexture previous = RenderTexture.active;
                    Graphics.Blit(temp, target);
                    RenderTexture.active = previous;
                    UnityEngine.Object.Destroy(temp);
                    Status = $"已 Blit 到 RenderTexture ({width}x{height})!";
                    Kernel.Log(LogPrefix + "已 Blit 到现有 RenderTexture");
                }
                else
                {
                    if (existing != null && existing.isReadable)
                    {
                        // STRATEGY 2: SetPixels on a readable Texture2D
                        Widgets.SetPixels(existing, scaledPixels);
                        existing.Apply();
                        Status = $"已直接写入 Texture2D ({width}x{height})!";
                        Kernel.Log(LogPrefix + "已将像素直接写入可读 Texture2D");
                    }
                    else
                    {
                        // STRATEGY 3: create a new Texture2D and assign it to the RawImage
                        Texture2D fresh = new Texture2D(width, height, TextureFormat.RGBA32, false);
                        Widgets.SetPixels(fresh, scaledPixels);
                        fresh.Apply();
                        rawImage.texture = fresh;
                        Status = $"已分配新纹理 ({width}x{height})!";
                        Kernel.Log(LogPrefix + "已创建新 Texture2D 并分配给 RawImage");
                    }
                }

                string[] previewPaths = { UiPaths.PreviewView, UiPaths.PreviewCanvasView };
                foreach (string previewPath in previewPaths)
                {
                    try
                    {
                        GameObject previewObject = GameObject.Find(previewPath);
                        if (previewObject == null) continue;
                        RawImage preview = previewObject.GetComponent<RawImage>();
                        if (preview == null) continue;

                        RenderTexture previewTarget = preview.texture != null ? AsRenderTexture(preview.texture) : null;
                        if (previewTarget != null)
                        {
                            Texture2D previewScaled = ScaleTexture(_loadedImage, previewTarget.width, previewTarget.height);
                            Texture2D previewTemp = new Texture2D(previewTarget.width, previewTarget.height, TextureFormat.RGBA32, false);
                            Widgets.SetPixels(previewTemp, Widgets.GetPixels(previewScaled));
                            previewTemp.Apply();
                            RenderTexture previous = RenderTexture.active;
                            Graphics.Blit(previewTemp, previewTarget);
                            RenderTexture.active = previous;
                            UnityEngine.Object.Destroy(previewTemp);
                            UnityEngine.Object.Destroy(previewScaled);
                        }
                        else
                        {
                            Texture2D fresh = new Texture2D(width, height, TextureFormat.RGBA32, false);
                            Widgets.SetPixels(fresh, scaledPixels);
                            fresh.Apply();
                            preview.texture = fresh;
                        }
                        Kernel.Log(LogPrefix + "已同时应用到预览: " + previewObject.name);
                    }
                    catch (Exception ex)
                    {
                        Kernel.LogWarn(LogPrefix + "预览应用失败: " + ex.Message);
                    }
                }

                UnityEngine.Object.Destroy(scaled);
            }
            catch (Exception ex)
            {
                Status = "直接应用出错: " + ex.Message;
                Kernel.LogError(LogPrefix + "直接应用出错: " + ex);
            }
        }

        /// Starts the click-based drawing coroutine on the Drawing panel's touch zone.
        public void ApplyViaClicks()
        {
            if (_loadedImage == null)
            {
                Status = "请先加载图片!";
                return;
            }
            if (IsDrawing)
            {
                Status = "已在绘制中!";
                return;
            }

            GameObject touch = GameObject.Find(UiPaths.DrawingTouch);
            if (touch == null)
            {
                Status = "找不到绘画画布触摸区.";
                Kernel.Log(LogPrefix + "找不到触摸区, 路径: " + UiPaths.DrawingTouch + " - 请先打开绘画面板");
                return;
            }

            if (!touch.activeInHierarchy)
            {
                Status = "绘画画布尚未显示.";
                return;
            }

            IsDrawing = true;
            Status = "绘制中... (准备中)";
            _drawCoroutine = MelonCoroutines.Start(SimulateClicksCoroutine(touch));
            Kernel.Log(LogPrefix + "逐点绘制已开始 (" + (_useNativeDispatch ? "进程内指针派发" : "真实鼠标") + ")");
        }

        public void StopDrawing()
        {
            IsDrawing = false;
            if (_drawCoroutine != null)
            {
                MelonCoroutines.Stop(_drawCoroutine);
                _drawCoroutine = null;
            }
            ResetPointerOverrides();
            Status = "绘制已停止.";
        }

        // =============================================================================================
        //  Tab UI  (port of DrawAutoDrawContent)
        // =============================================================================================

        public override void DrawColumn(float x, float w, ref float y)
        {
            Widgets.Header(new Rect(x, y, w, 30f), "自动绘画");
            y += 38f;

            Widgets.Label(new Rect(x, y, w, 18f), "1. 打开 Heartopia 的绘画界面 (画布可见)", Theme.Muted);
            y += 18f;
            Widgets.Label(new Rect(x, y, w, 18f), "2. 输入图片绝对路径 (例如 C:\\Images\\art.png)", Theme.Muted);
            y += 22f;

            const float loadBtnWidth = 100f;
            string newPath = GUI.TextField(new Rect(x, y, w - loadBtnWidth - 10f, 26f), _imagePath ?? string.Empty);
            if (newPath != _imagePath)
            {
                _imagePath = newPath;
                Kernel.Settings.Set("AutoDraw.Path", newPath);
            }
            if (Widgets.Button(new Rect(x + w - loadBtnWidth, y, loadBtnWidth, 26f), "加载图片"))
            {
                LoadImage(_imagePath);
            }
            y += 32f;

            if (_loadedImage != null)
            {
                Widgets.Card(new Rect(x, y, w, 90f));
                GUI.DrawTexture(new Rect(x + 6f, y + 6f, w - 12f, 78f), _loadedImage, ScaleMode.ScaleToFit, false);
                y += 94f;
            }

            if (Widgets.Button(new Rect(x, y, w, 30f), "直接应用 (立即生效)"))
            {
                ApplyDirectly();
            }
            y += 36f;

            float drawWidth = w - 90f;
            if (Widgets.Button(new Rect(x, y, drawWidth, 30f), IsDrawing ? "绘制中... (逐点)" : "鼠标逐点绘制 (真实鼠标)", IsDrawing) && !IsDrawing)
            {
                ApplyViaClicks();
            }
            if (Widgets.Button(new Rect(x + drawWidth + 10f, y, 80f, 30f), "停止", IsDrawing))
            {
                StopDrawing();
            }
            y += 34f;

            Widgets.Label(new Rect(x, y, w, 18f), "状态: " + Status, StatusColor);
            y += 22f;

            // click delay slider
            Widgets.Label(new Rect(x, y, 120f, 20f), "点击延迟: " + _defaultClickDelay.ToString("F2") + "s", Theme.Muted);
            float newDelay = Widgets.Slider(new Rect(x + 120f, y + 2f, w - 120f, 16f), _defaultClickDelay, 0.01f, 0.5f);
            DefaultClickDelay = newDelay;
            y += 26f;

            // grid size slider (reconstructed helper: longest side of the traced pixel grid)
            Widgets.Label(new Rect(x, y, 120f, 20f), "最大网格边长: " + _maxClickGrid, Theme.Muted);
            float newGrid = Widgets.Slider(new Rect(x + 120f, y + 2f, w - 120f, 16f), _maxClickGrid, MinClickGrid, MaxClickGridLimit);
            MaxClickGrid = Mathf.RoundToInt(newGrid);
            y += 26f;

            IgnoreAlphaWhenDrawing = Widgets.Toggle(new Rect(x, y, w, 22f), IgnoreAlphaWhenDrawing, "忽略透明度 (绘制每个像素)");
            y += 26f;

            UseNativeDispatch = Widgets.Toggle(new Rect(x, y, w, 22f), UseNativeDispatch, "进程内指针派发 (不使用真实鼠标)");
            y += 26f;

            Widgets.Label(new Rect(x, y, w, 34f),
                "真实鼠标点击需要游戏窗口在前台, 且本菜单不遮挡画布. 点击会描绘每个不透明像素; 颜色会吸附到游戏调色板.",
                Theme.Muted);
            y += 36f;
        }

        private Color StatusColor
        {
            get
            {
                string s = Status ?? string.Empty;
                // Keywords below must match the Chinese Status strings (translated together with them).
                if (s.IndexOf("出错", StringComparison.Ordinal) >= 0 || s.IndexOf("找不到", StringComparison.Ordinal) >= 0 ||
                    s.IndexOf("未找到", StringComparison.Ordinal) >= 0 || s.IndexOf("失败", StringComparison.Ordinal) >= 0 ||
                    s.IndexOf("无法", StringComparison.Ordinal) >= 0 || s.IndexOf("未显示", StringComparison.Ordinal) >= 0)
                    return Theme.Bad;
                if (s.IndexOf("完成", StringComparison.Ordinal) >= 0 || s.IndexOf("已加载", StringComparison.Ordinal) >= 0 ||
                    s.IndexOf("Blit", StringComparison.Ordinal) >= 0 || s.IndexOf("写入", StringComparison.Ordinal) >= 0 ||
                    s.IndexOf("已分配", StringComparison.Ordinal) >= 0)
                    return Theme.Good;
                if (s.StartsWith("绘制", StringComparison.Ordinal)) return Theme.Warn;
                return Theme.Text;
            }
        }

        // =============================================================================================
        //  Click drawing
        // =============================================================================================

        /// Runs DrawByClicksBody with exception isolation (iterators cannot yield inside try/catch).
        private IEnumerator SimulateClicksCoroutine(GameObject touchObj)
        {
            Exception error = null;
            IEnumerator body = DrawByClicksBody(touchObj);
            while (true)
            {
                bool moved;
                try
                {
                    moved = body.MoveNext();
                }
                catch (Exception ex)
                {
                    error = ex;
                    break;
                }
                if (!moved) break;
                yield return body.Current;
            }

            IsDrawing = false;
            _drawCoroutine = null;
            ResetPointerOverrides();
            if (error != null)
            {
                Status = "绘制出错: " + error.Message;
                Kernel.LogError(LogPrefix + "逐点绘制失败: " + error);
            }
        }

        private IEnumerator DrawByClicksBody(GameObject touchObj)
        {
            Texture2D source = _loadedImage;
            int srcWidth = source.width;
            int srcHeight = source.height;

            // 1. Downsample the source to the click grid so a draw finishes in reasonable time.
            int gridW = srcWidth, gridH = srcHeight;
            int longest = Mathf.Max(srcWidth, srcHeight);
            if (longest > _maxClickGrid)
            {
                float scale = (float)_maxClickGrid / longest;
                gridW = Mathf.Max(1, Mathf.RoundToInt(srcWidth * scale));
                gridH = Mathf.Max(1, Mathf.RoundToInt(srcHeight * scale));
            }
            Color[] pixels = ReadPixels(source, gridW, gridH);
            int total = gridW * gridH;

            // 2. Locate the canvas on screen (aspect-matched against the picture).
            if (!ResolveDrawingScreenRect(touchObj, (float)gridW / gridH, out Vector2 screenBL, out Vector2 screenTR, out string rectSource))
            {
                Status = "无法在屏幕上定位绘画画布.";
                Kernel.LogError(LogPrefix + "没有可用的绘画画布屏幕矩形 - 请打开绘画面板后重试");
                yield break;
            }
            Kernel.Log(LogPrefix + $"画布矩形来源 {rectSource}: BL={screenBL}, TR={screenTR}; 网格 {gridW}x{gridH}");

            // 3. Read the game palette: every base colour, and every shade behind each base.
            Status = "绘制中... (读取调色板)";
            if (!IsHierarchyActive(UiPaths.BaseColorContent))
            {
                TryBackFromShadePanel();
                yield return new WaitForSecondsRealtime(PaletteSettleDelay);
            }

            List<UiColorEntry> baseEntries = ReadColorEntriesFromContent(GameObject.Find(UiPaths.BaseColorContent));
            if (baseEntries.Count == 0)
            {
                Status = "未找到调色板颜色 - 请打开取色器.";
                Kernel.LogError(LogPrefix + "BaseColorContent 未提供颜色 (" + UiPaths.BaseColorContent + ")");
                yield break;
            }

            List<PaletteColor> palette = new List<PaletteColor>();
            foreach (UiColorEntry baseEntry in baseEntries)
            {
                ClickUI(baseEntry.Button);
                yield return new WaitForSecondsRealtime(PaletteSettleDelay);

                List<UiColorEntry> shades = ReadColorEntriesFromContent(GameObject.Find(UiPaths.ShadeColorContent));
                if (shades.Count == 0)
                {
                    palette.Add(new PaletteColor { Color = baseEntry.Color, BaseBtn = baseEntry.Button, ShadeIndex = -1, Oklab = baseEntry.Oklab });
                }
                else
                {
                    for (int i = 0; i < shades.Count; i++)
                    {
                        palette.Add(new PaletteColor { Color = shades[i].Color, BaseBtn = baseEntry.Button, ShadeIndex = i, Oklab = shades[i].Oklab });
                    }
                }

                if (!IsHierarchyActive(UiPaths.BaseColorContent))
                {
                    TryBackFromShadePanel();
                    yield return new WaitForSecondsRealtime(PaletteSettleDelay);
                }
                if (!IsDrawing)
                {
                    Status = "绘制已停止.";
                    yield break;
                }
            }
            Kernel.Log(LogPrefix + $"调色板: {baseEntries.Count} 个基础色, 共 {palette.Count} 项");

            // 4. Decide how to treat near-black source pixels (a mostly-black picture is treated as background).
            int opaqueCount = 0, nearBlackCount = 0;
            for (int i = 0; i < pixels.Length; i++)
            {
                Color c = pixels[i];
                if (!_ignoreAlphaWhenDrawing && c.a < AlphaThreshold) continue;
                opaqueCount++;
                if (IsNearBlack(c)) nearBlackCount++;
            }
            bool skipNearBlack = opaqueCount > 0 && nearBlackCount / (float)opaqueCount > SourceBlackAllowRatio;
            if (skipNearBlack)
            {
                Kernel.Log(LogPrefix + $"跳过近黑像素 ({nearBlackCount}/{opaqueCount} 个不透明像素为近黑)");
            }

            // 5. Resolve pointer dispatch targets when drawing without the hardware mouse.
            bool nativeDispatch = _useNativeDispatch;
#if !DUMMY
            IntPtr downMethod = IntPtr.Zero, upMethod = IntPtr.Zero;
            Component downDispatcher = null, upDispatcher = null;
            if (nativeDispatch)
            {
                downDispatcher = FindNativeDispatcher(touchObj, DownMethodName, 1, out downMethod);
                upDispatcher = FindNativeDispatcher(touchObj, UpMethodName, 1, out upMethod);
                if (downMethod == IntPtr.Zero && upMethod == IntPtr.Zero)
                {
                    nativeDispatch = false;
                    Kernel.LogWarn(LogPrefix + "触摸区上未找到指针处理程序 - 回退到真实鼠标");
                }
            }
#else
            if (nativeDispatch && !HasPointerHandlers(touchObj))
            {
                nativeDispatch = false;
                Kernel.LogWarn(LogPrefix + "触摸区上未找到指针处理程序 - 回退到真实鼠标");
            }
#endif

            // 6. Pixel loop.
            GameObject currentBase = null;
            bool inShadeMode = false;
            Color lastColor = new Color(-1f, -1f, -1f, -1f);
            int drawn = 0, skipped = 0;
            Status = $"绘制中... 0/{total} px";

            for (int y = 0; y < gridH; y++)
            {
                if (!IsDrawing) break;
                float v = (y + 0.5f) / gridH;

                for (int x = 0; x < gridW; x++)
                {
                    if (!IsDrawing) break;
                    Color c = pixels[y * gridW + x];
                    if (!_ignoreAlphaWhenDrawing && c.a < AlphaThreshold) { skipped++; continue; }
                    if (skipNearBlack && IsNearBlack(c)) { skipped++; continue; }

                    PaletteColor target = NearestPaletteColor(palette, c);
                    if (target == null) { skipped++; continue; }

                    // Same colour as the last one and the palette is still in a state where that colour stays selected: skip re-selecting.
                    bool sameColor = IsSameColor(target.Color, lastColor);
                    bool shadeReachable = target.ShadeIndex < 0 ? !inShadeMode : (inShadeMode && currentBase == target.BaseBtn);
                    if (!(sameColor && shadeReachable))
                    {
                        bool shadeListOpen = inShadeMode && target.ShadeIndex >= 0 && currentBase == target.BaseBtn;
                        if (!shadeListOpen)
                        {
                            if (inShadeMode)
                            {
                                TryBackFromShadePanel();
                                yield return new WaitForSecondsRealtime(PaletteSettleDelay);
                                inShadeMode = false;
                            }
                            ClickUI(target.BaseBtn);
                            yield return new WaitForSecondsRealtime(PaletteSettleDelay);
                            currentBase = target.BaseBtn;
                        }

                        if (target.ShadeIndex >= 0)
                        {
                            // Clicking a base either swaps the base list for its shades, or fills a shade column beside it.
                            if (!IsHierarchyActive(UiPaths.BaseColorContent)) inShadeMode = true;
                            List<UiColorEntry> shades = ReadColorEntriesFromContent(GameObject.Find(UiPaths.ShadeColorContent));
                            if (target.ShadeIndex < shades.Count)
                            {
                                ClickUI(shades[target.ShadeIndex].Button);
                                yield return new WaitForSecondsRealtime(PaletteSettleDelay);
                            }
                            else
                            {
                                Kernel.LogWarn(LogPrefix + $"色阶索引 {target.ShadeIndex} 缺失 (找到 {shades.Count} 个); 仅使用基础色");
                            }
                            if (IsHierarchyActive(UiPaths.BaseColorContent)) inShadeMode = false; // auto-returned (or side-by-side layout)
                        }
                        else
                        {
                            inShadeMode = false;
                        }
                        lastColor = target.Color;
                    }

                    Vector2 screenPos = new Vector2(
                        Mathf.Lerp(screenBL.x, screenTR.x, (x + 0.5f) / gridW),
                        Mathf.Lerp(screenBL.y, screenTR.y, v));

                    if (nativeDispatch)
                    {
                        PointerEventData pd = CreatePointerData(touchObj, screenPos);
#if !DUMMY
                        NativeDispatchPointerEvent(pd, downMethod, downDispatcher, IntPtr.Zero, null, upMethod, upDispatcher);
#else
                        NativeDispatchPointerEvent(pd, IntPtr.Zero, null, IntPtr.Zero, null, IntPtr.Zero, null);
#endif
                    }
                    else
                    {
                        Win32.HardwareClick(screenPos);
                    }

                    drawn++;
                    if ((drawn & 7) == 0) Status = $"绘制中... {drawn}/{total} px";
                    yield return new WaitForSecondsRealtime(_defaultClickDelay);
                }
            }

            // Leave the colour picker on its base list.
            if (inShadeMode) TryBackFromShadePanel();

            if (IsDrawing)
            {
                Status = $"绘制完成: 已绘制 {drawn} px, 跳过 {skipped} px ({gridW}x{gridH}).";
            }
            else
            {
                Status = $"绘制已停止, 已绘制 {drawn} px.";
            }
            Kernel.Log(LogPrefix + Status);
        }

        // =============================================================================================
        //  Palette reading / selection (port)
        // =============================================================================================

        private List<UiColorEntry> ReadColorEntriesFromContent(GameObject contentObj)
        {
            List<UiColorEntry> list = new List<UiColorEntry>();
            if (contentObj == null) return list;

            Transform transform = contentObj.transform;
            for (int i = 0; i < transform.childCount; i++)
            {
                Transform child = transform.GetChild(i);
                if (child == null || !child.gameObject.activeInHierarchy) continue;

                GameObject button = null;
                Transform cell = child.Find(CellButtonName);
                if (cell != null) button = cell.gameObject;
                if (button == null)
                {
                    foreach (Button b in child.GetComponentsInChildren<Button>(true))
                    {
                        if (b != null && b.gameObject.name == CellButtonName)
                        {
                            button = b.gameObject;
                            break;
                        }
                    }
                }
                if (button == null || !button.activeInHierarchy) continue;

                Image image = null;
                foreach (Image img in child.GetComponentsInChildren<Image>(true))
                {
                    if (img != null && img.gameObject.name == ColorImageName)
                    {
                        image = img;
                        break;
                    }
                }
                if (image != null && image.gameObject.activeInHierarchy)
                {
                    list.Add(new UiColorEntry { Button = button, Color = image.color, Oklab = ToOklab(image.color) });
                }
            }
            return list;
        }

        private bool TryBackFromShadePanel()
        {
            GameObject back = GameObject.Find(UiPaths.ShadeBackBtn);
            if (back == null || !back.activeInHierarchy) return false;
            ClickUI(back);
            return true;
        }

        private void ClickUI(GameObject obj)
        {
            if (obj == null) return;
            PointerEventData pd = CreatePointerData(obj, Vector2.zero);
            ExecuteEvents.Execute<IPointerDownHandler>(obj, pd, ExecuteEvents.pointerDownHandler);
            ExecuteEvents.Execute<IPointerUpHandler>(obj, pd, ExecuteEvents.pointerUpHandler);
            ExecuteEvents.Execute<IPointerClickHandler>(obj, pd, ExecuteEvents.pointerClickHandler);
            ExecuteEvents.Execute<ISubmitHandler>(obj, pd, ExecuteEvents.submitHandler);
            Button button = obj.GetComponent<Button>();
            if (button != null) button.onClick.Invoke();
        }

        private static PointerEventData CreatePointerData(GameObject target, Vector2 screenPos)
        {
            PointerEventData pd = new PointerEventData(EventSystem.current)
            {
                button = PointerEventData.InputButton.Left,
                pointerPress = target,
                rawPointerPress = target,
                clickCount = 1,
                eligibleForClick = true,
                position = screenPos,
                delta = Vector2.zero,
            };
            return pd;
        }

        private PaletteColor NearestPaletteColor(List<PaletteColor> palette, Color c)
        {
            PaletteColor best = null;
            float bestDist = float.MaxValue;
            if (IsNearBlack(c))
            {
                foreach (PaletteColor p in palette)
                {
                    if (IsNearBlack(p.Color)) return p;
                }
            }
            Vector3 lab = ToOklab(c);
            foreach (PaletteColor p in palette)
            {
                float d = ColorDistancePerceptual(lab, p.Oklab);
                if (d < bestDist)
                {
                    bestDist = d;
                    best = p;
                }
            }
            return best;
        }

        // =============================================================================================
        //  Pointer dispatch
        // =============================================================================================

#if !DUMMY
        /// Invokes OnPointerDown / OnDrag / OnPointerUp directly through the il2cpp runtime, bypassing the EventSystem.
        private unsafe void NativeDispatchPointerEvent(PointerEventData pd, IntPtr ptrDownMethod, Component ptrDownDispatcher,
            IntPtr dragMethod, Component dragDispatcher, IntPtr ptrUpMethod, Component ptrUpDispatcher)
        {
            if (pd == null) return;
            IntPtr exc = IntPtr.Zero;
            void** args = stackalloc void*[1];
            args[0] = (void*)pd.Pointer;

            BeginPointerOverride(pd);
            try
            {
                if (ptrDownMethod != IntPtr.Zero && ptrDownDispatcher != null)
                {
                    SetPointerPressed(true);
                    exc = IntPtr.Zero;
                    IL2CPP.il2cpp_runtime_invoke(ptrDownMethod, ptrDownDispatcher.Pointer, args, ref exc);
                    if (exc != IntPtr.Zero) Kernel.LogWarn(LogPrefix + "OnPointerDown 抛出异常 (原生派发)");
                }
                if (dragMethod != IntPtr.Zero && dragDispatcher != null)
                {
                    exc = IntPtr.Zero;
                    IL2CPP.il2cpp_runtime_invoke(dragMethod, dragDispatcher.Pointer, args, ref exc);
                    if (exc != IntPtr.Zero) Kernel.LogWarn(LogPrefix + "OnDrag 抛出异常 (原生派发)");
                }
                if (ptrUpMethod != IntPtr.Zero && ptrUpDispatcher != null)
                {
                    SetPointerReleased();
                    exc = IntPtr.Zero;
                    IL2CPP.il2cpp_runtime_invoke(ptrUpMethod, ptrUpDispatcher.Pointer, args, ref exc);
                    if (exc != IntPtr.Zero) Kernel.LogWarn(LogPrefix + "OnPointerUp 抛出异常 (原生派发)");
                }
            }
            finally
            {
                EndPointerOverride();
            }
        }

        private static IntPtr FindNativeMethod(Component component, string methodName, int paramCount)
        {
            if (component == null) return IntPtr.Zero;
            IntPtr klass = IL2CPP.il2cpp_object_get_class(component.Pointer);
            if (klass == IntPtr.Zero) return IntPtr.Zero;
            return IL2CPP.il2cpp_class_get_method_from_name(klass, methodName, (int)paramCount);
        }

        private static string NativeNamespace(Component component)
        {
            IntPtr klass = IL2CPP.il2cpp_object_get_class(component.Pointer);
            if (klass == IntPtr.Zero) return string.Empty;
            IntPtr ns = IL2CPP.il2cpp_class_get_namespace(klass);
            if (ns == IntPtr.Zero) return string.Empty;
            return Marshal.PtrToStringAnsi(ns) ?? string.Empty;
        }

        /// Walks the hierarchy like ExecuteEvents does and picks the game's own handler component
        /// (non-UnityEngine namespace preferred over UGUI's Button/Selectable handlers).
        private static Component FindNativeDispatcher(GameObject obj, string methodName, int paramCount, out IntPtr method)
        {
            method = IntPtr.Zero;
            if (obj == null) return null;
            Component fallback = null;
            IntPtr fallbackMethod = IntPtr.Zero;
            Transform t = obj.transform;
            for (int depth = 0; t != null && depth < MaxHandlerSearchDepth; depth++, t = t.parent)
            {
                foreach (Component c in t.gameObject.GetComponents<Component>())
                {
                    if (c == null) continue;
                    IntPtr m = FindNativeMethod(c, methodName, paramCount);
                    if (m == IntPtr.Zero) continue;
                    if (IsGameComponent(c))
                    {
                        method = m;
                        return c;
                    }
                    if (fallback == null)
                    {
                        fallback = c;
                        fallbackMethod = m;
                    }
                }
            }
            method = fallbackMethod;
            return fallback;
        }

        private static bool IsGameComponent(Component c)
        {
            string ns = NativeNamespace(c);
            for (int i = 0; i < BuiltinUiNamespacePrefixes.Length; i++)
            {
                if (ns.StartsWith(BuiltinUiNamespacePrefixes[i], StringComparison.Ordinal)) return false;
            }
            return true;
        }
#else
        /// DUMMY build: managed fallback using ExecuteEvents through UiClick.
        private void NativeDispatchPointerEvent(PointerEventData pd, IntPtr ptrDownMethod, Component ptrDownDispatcher,
            IntPtr dragMethod, Component dragDispatcher, IntPtr ptrUpMethod, Component ptrUpDispatcher)
        {
            GameObject target = pd != null && pd.pointerPress != null ? pd.pointerPress : null;
            if (target == null) return;
            BeginPointerOverride(pd);
            try
            {
                // UiClick.ExecutePointerDrag performs Down -> Drag -> Up itself, so this yields one complete press.
                SetPointerPressed(true);
                UiClick.ExecutePointerDown(target);
                UiClick.ExecutePointerDrag(target, pd.position, pd.position);
                SetPointerReleased();
            }
            finally
            {
                EndPointerOverride();
            }
        }

        private static bool HasPointerHandlers(GameObject obj)
        {
            if (obj == null) return false;
            return ExecuteEvents.GetEventHandler<IPointerDownHandler>(obj) != null;
        }
#endif

        // --- Input simulation shared by both dispatch paths (replaces Patch_Input_* of the original) ------
        private static void BeginPointerOverride(PointerEventData pd)
        {
            InputSim.OverrideMouse = true;
            InputSim.MousePos = new Vector3(pd.position.x, pd.position.y, 0f);
        }

        private static void SetPointerPressed(bool down)
        {
            InputSim.Mouse0 = true;
            InputSim.Mouse0Down = down;
            InputSim.Mouse0Up = false;
        }

        private static void SetPointerReleased()
        {
            InputSim.Mouse0 = false;
            InputSim.Mouse0Down = false;
            InputSim.Mouse0Up = true;
        }

        private static void EndPointerOverride()
        {
            InputSim.OverrideMouse = false;
        }

        private static void ResetPointerOverrides()
        {
            InputSim.OverrideMouse = false;
            InputSim.Mouse0 = false;
            InputSim.Mouse0Down = false;
            InputSim.Mouse0Up = false;
        }
        // =============================================================================================
        //  Canvas geometry (port)
        // =============================================================================================

        private bool ResolveDrawingScreenRect(GameObject touchObj, float targetAspect, out Vector2 screenBL, out Vector2 screenTR, out string sourceName)
        {
            screenBL = Vector2.zero;
            screenTR = Vector2.zero;
            sourceName = "(无)";
            if (targetAspect <= 0f) targetAspect = 1f;

            List<(string, RectTransform)> candidates = new List<(string, RectTransform)>();
            candidates.Add((CanvasRectCandidates[0], touchObj != null ? touchObj.GetComponent<RectTransform>() : null));
            candidates.Add((CanvasRectCandidates[1], RectTransformOf(UiPaths.DrawingView)));
            candidates.Add((CanvasRectCandidates[2], RectTransformOf(UiPaths.DrawingBg)));
            candidates.Add((CanvasRectCandidates[3], RectTransformOf(UiPaths.DrawingCanvasRoot)));
            candidates.Add((CanvasRectCandidates[4], RectTransformOf(UiPaths.DrawingPaper)));

            bool any = false;
            bool anyAspectOk = false;
            float bestErr = float.MaxValue;
            float bestArea = -1f;
            string bestName = "(无)";
            Vector2 bestBL = Vector2.zero;
            Vector2 bestTR = Vector2.zero;
            float bestAspect = 0f;

            foreach ((string name, RectTransform rt) in candidates)
            {
                if (rt == null) continue;
                if (!TryGetScreenRect(rt, out Vector2 bl, out Vector2 tr, out string reason))
                {
                    Kernel.LogWarn(LogPrefix + "屏幕矩形候选 '" + name + "' 已拒绝: " + reason);
                    continue;
                }

                float w = Mathf.Abs(tr.x - bl.x);
                float h = Mathf.Abs(tr.y - bl.y);
                float area = w * h;
                float aspect = h > 0.0001f ? w / h : 0f;
                float err = Mathf.Abs(aspect - targetAspect);
                bool aspectOk = err <= 0.2f;
                Kernel.Log(LogPrefix + $"屏幕矩形候选 '{name}' 已接受: BL={bl}, TR={tr}, 尺寸={w:F1}x{h:F1}, 宽高比={aspect:F3}, 误差={err:F3}");

                if (!any)
                {
                    any = true;
                    anyAspectOk = aspectOk;
                    bestErr = err;
                    bestArea = area;
                    bestName = name;
                    bestBL = bl;
                    bestTR = tr;
                    bestAspect = aspect;
                    continue;
                }

                bool better = false;
                if (aspectOk && !anyAspectOk) better = true;
                else if (aspectOk == anyAspectOk)
                {
                    if (err < bestErr - 0.0001f) better = true;
                    else if (Mathf.Abs(err - bestErr) <= 0.0001f && area > bestArea) better = true;
                }
                if (better)
                {
                    anyAspectOk = aspectOk;
                    bestErr = err;
                    bestArea = area;
                    bestName = name;
                    bestBL = bl;
                    bestTR = tr;
                    bestAspect = aspect;
                }
            }

            if (!any) return false;
            screenBL = bestBL;
            screenTR = bestTR;
            sourceName = $"{bestName} (宽高比={bestAspect:F3}, 目标={targetAspect:F3}, 误差={bestErr:F3})";
            return true;
        }

        private static RectTransform RectTransformOf(string path)
        {
            GameObject go = GameObject.Find(path);
            return go != null ? go.GetComponent<RectTransform>() : null;
        }

        private bool TryGetScreenRect(RectTransform rt, out Vector2 screenBL, out Vector2 screenTR, out string reason)
        {
            screenBL = Vector2.zero;
            screenTR = Vector2.zero;
            reason = "未知";
            if (rt == null)
            {
                reason = "RectTransform 为空";
                return false;
            }

            Canvas canvas = rt.GetComponentInParent<Canvas>();
            bool isOverlay = canvas == null || canvas.renderMode == RenderMode.ScreenSpaceOverlay;
            Camera cam = isOverlay ? null : (canvas.worldCamera != null ? canvas.worldCamera : Camera.main);
            Rect rect = rt.rect;
            Vector3[] corners = GetWorldCorners(rt);

            Vector3 worldBL, worldTR;
            string source;
            if (IsFinite(corners[0]) && IsFinite(corners[2]) && Vector3.Distance(corners[0], corners[2]) > 0.001f)
            {
                worldBL = corners[0];
                worldTR = corners[2];
                source = "GetWorldCorners";
            }
            else
            {
                worldBL = rt.TransformPoint(new Vector3(rect.xMin, rect.yMin, 0f));
                worldTR = rt.TransformPoint(new Vector3(rect.xMax, rect.yMax, 0f));
                source = "TransformPoint(localRect)";
            }
            if (!IsFinite(worldBL) || !IsFinite(worldTR))
            {
                reason = $"通过 {source} 得到的世界坐标无效: BL={worldBL}, TR={worldTR}";
                return false;
            }

            Vector2 p0, p2;
            if (isOverlay || cam == null)
            {
                p0 = new Vector2((float)(int)worldBL.x, (float)(int)worldBL.y);
                p2 = new Vector2((float)(int)worldTR.x, (float)(int)worldTR.y);
            }
            else
            {
                p0 = RectTransformUtility.WorldToScreenPoint(cam, worldBL);
                p2 = RectTransformUtility.WorldToScreenPoint(cam, worldTR);
            }
            if (!IsFinite(p0) || !IsFinite(p2))
            {
                reason = $"屏幕坐标无效 p0={p0}, p2={p2}, isOverlay={isOverlay}, cam={(cam != null ? cam.name : "null")}";
                return false;
            }

            float minX = Mathf.Min(p0.x, p2.x);
            float minY = Mathf.Min(p0.y, p2.y);
            float maxX = Mathf.Max(p0.x, p2.x);
            float maxY = Mathf.Max(p0.y, p2.y);
            float w = maxX - minX;
            float h = maxY - minY;
            if (w < 1f || h < 1f)
            {
                string mode = canvas != null ? canvas.renderMode.ToString() : "画布为空";
                reason = $"矩形过小 ({w:F3}x{h:F3}) mode={mode} cam={(cam != null ? cam.name : "null")} source={source} localRect=({rect.x:F2},{rect.y:F2},{rect.width:F2},{rect.height:F2}) worldBL={worldBL} worldTR={worldTR}";
                return false;
            }

            screenBL = new Vector2(minX, minY);
            screenTR = new Vector2(maxX, maxY);
            reason = "正常";
            return true;
        }

        private static bool IsFinite(Vector2 v) => IsFinite(v.x) && IsFinite(v.y);
        private static bool IsFinite(Vector3 v) => IsFinite(v.x) && IsFinite(v.y) && IsFinite(v.z);
        private static bool IsFinite(float v) => !float.IsNaN(v) && !float.IsInfinity(v);

        private static bool IsHierarchyActive(string path)
        {
            GameObject go = GameObject.Find(path);
            return go != null && go.activeInHierarchy;
        }

        // =============================================================================================
        //  Colour helpers (port)
        // =============================================================================================

        private static float SrgbToLinear(float c)
        {
            if (c <= 0.04045f) return c / 12.92f;
            return Mathf.Pow((c + 0.055f) / 1.055f, 2.4f);
        }

        private static float Cbrt(float x)
        {
            return MathF.Cbrt(x);
        }

        private static Vector3 ToOklab(Color c)
        {
            float r = SrgbToLinear(Mathf.Clamp01(c.r));
            float g = SrgbToLinear(Mathf.Clamp01(c.g));
            float b = SrgbToLinear(Mathf.Clamp01(c.b));

            float l = 0.41222146f * r + 0.53633255f * g + 0.051445995f * b;
            float m = 0.2119035f * r + 0.6806995f * g + 0.10739696f * b;
            float s = 0.08830246f * r + 0.28171885f * g + 0.6299787f * b;

            float l_ = Cbrt(l);
            float m_ = Cbrt(m);
            float s_ = Cbrt(s);

            return new Vector3(
                0.21045426f * l_ + 0.7936178f * m_ - 0.004072047f * s_,
                1.9779985f * l_ - 2.4285922f * m_ + 0.4505937f * s_,
                0.025904037f * l_ + 0.78277177f * m_ - 0.80867577f * s_);
        }

        private static float ColorDistancePerceptual(Vector3 a, Vector3 b)
        {
            float dl = a.x - b.x;
            float da = a.y - b.y;
            float db = a.z - b.z;
            return dl * dl * 1.15f + da * da + db * db;
        }

        private static float ColorDistancePerceptual(Color a, Color b)
        {
            return ColorDistancePerceptual(ToOklab(a), ToOklab(b));
        }

        private static bool IsSameColor(Color a, Color b, float epsilon = 0.0025f)
        {
            return Mathf.Abs(a.r - b.r) <= epsilon && Mathf.Abs(a.g - b.g) <= epsilon && Mathf.Abs(a.b - b.b) <= epsilon;
        }

        private static bool IsNearBlack(Color c)
        {
            return c.r <= NearBlackThreshold && c.g <= NearBlackThreshold && c.b <= NearBlackThreshold;
        }

        // =============================================================================================
        //  Texture helpers
        // =============================================================================================

        private Color[] ReadPixels(Texture2D source, int gridW, int gridH)
        {
            Color[] result = new Color[gridW * gridH];
            if (source.width == gridW && source.height == gridH)
            {
                return Widgets.GetPixels(source);
            }
            Texture2D scaled = ScaleTexture(source, gridW, gridH);
            Color[] px = Widgets.GetPixels(scaled);
            for (int i = 0; i < result.Length; i++) result[i] = px[i];
            UnityEngine.Object.Destroy(scaled);
            return result;
        }

        /// Bilinear resample (same result as the original's GetPixelBilinear loop, done on managed arrays).
        private static Texture2D ScaleTexture(Texture2D source, int targetWidth, int targetHeight)
        {
            targetWidth = Mathf.Max(1, targetWidth);
            targetHeight = Mathf.Max(1, targetHeight);
            Texture2D result = new Texture2D(targetWidth, targetHeight, source.format, false);
            Color[] src = Widgets.GetPixels(source);
            int srcW = source.width;
            int srcH = source.height;
            Color[] dst = new Color[targetWidth * targetHeight];
            for (int y = 0; y < targetHeight; y++)
            {
                float v = (y + 0.5f) / targetHeight;
                for (int x = 0; x < targetWidth; x++)
                {
                    float u = (x + 0.5f) / targetWidth;
                    dst[y * targetWidth + x] = SampleBilinear(src, srcW, srcH, u, v);
                }
            }
            Widgets.SetPixels(result, dst);
            result.Apply();
            return result;
        }

        private static Color SampleBilinear(Color[] src, int w, int h, float u, float v)
        {
            float fx = u * w - 0.5f;
            float fy = v * h - 0.5f;
            int x0 = Mathf.FloorToInt(fx);
            int y0 = Mathf.FloorToInt(fy);
            float tx = fx - x0;
            float ty = fy - y0;
            int x1 = x0 + 1;
            int y1 = y0 + 1;
            x0 = Mathf.Clamp(x0, 0, w - 1); y0 = Mathf.Clamp(y0, 0, h - 1);
            x1 = Mathf.Clamp(x1, 0, w - 1); y1 = Mathf.Clamp(y1, 0, h - 1);
            Color c00 = src[y0 * w + x0];
            Color c10 = src[y0 * w + x1];
            Color c01 = src[y1 * w + x0];
            Color c11 = src[y1 * w + x1];
            return Color.Lerp(Color.Lerp(c00, c10, tx), Color.Lerp(c01, c11, tx), ty);
        }

        // =============================================================================================
        //  Interop helpers (real Il2Cpp interop vs. DUMMY compile-check against plain Unity signatures)
        // =============================================================================================

        private static bool LoadImageBytes(Texture2D texture, byte[] bytes)
        {
#if !DUMMY
            return ImageConversion.LoadImage(texture, new Il2CppStructArray<byte>(bytes));
#else
            return ImageConversion.LoadImage(texture, bytes);
#endif
        }

        private static RenderTexture AsRenderTexture(Texture texture)
        {
            if (texture == null) return null;
#if !DUMMY
            return texture.TryCast<RenderTexture>();   // proxy objects are created with the declared type: downcast explicitly
#else
            return texture as RenderTexture;
#endif
        }

        private static Texture2D AsTexture2D(Texture texture)
        {
            if (texture == null) return null;
#if !DUMMY
            return texture.TryCast<Texture2D>();
#else
            return texture as Texture2D;
#endif
        }

        private static Vector3[] GetWorldCorners(RectTransform rt)
        {
#if !DUMMY
            Il2CppStructArray<Vector3> corners = new Il2CppStructArray<Vector3>(4);
            rt.GetWorldCorners(corners);
            return new[] { corners[0], corners[1], corners[2], corners[3] };
#else
            Vector3[] corners = new Vector3[4];
            rt.GetWorldCorners(corners);
            return corners;
#endif
        }
    }
}
