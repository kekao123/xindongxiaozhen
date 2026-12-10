using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using MelonLoader;
using MelonLoader.Utils;
using UnityEngine;
using HeartopiaToolkit.UI;

namespace HeartopiaToolkit.Core
{
    /// <summary>静态中枢：设置、菜单、功能注册表、日志与变速仲裁。</summary>
    public static class Kernel
    {
        public static Settings Settings { get; private set; } = Settings.Load();
        public static Menu Menu { get; } = new Menu();
        public static ItemScanner Items { get; } = new ItemScanner();

        private static readonly List<Feature> _features = new List<Feature>();
        public static IReadOnlyList<Feature> Features => _features;

        public static bool PlayerFound { get; internal set; }
        public static bool IsMenuOpen => Menu.Open;
        public static Camera MainCamera => Camera.main;

        public static GameObject PlayerRoot => Player.FindRoot();

        public static void Register(Feature feature)
        {
            if (feature != null && !_features.Contains(feature)) _features.Add(feature);
        }

        public static T Get<T>() where T : Feature => _features.OfType<T>().FirstOrDefault();

        public static void Log(string s) => MelonLogger.Msg(s);
        public static void LogWarn(string s) => MelonLogger.Warning(s);
        public static void LogError(string s) => MelonLogger.Error(s);

        // ---- 延迟保存设置（把多次滑条改动合并成一次写文件）----
        private static float _saveAt = -1f;
        public static void SaveSettings() => _saveAt = Time.unscaledTime + 1.5f;
        internal static void TickSave()
        {
            if (_saveAt >= 0f && Time.unscaledTime >= _saveAt)
            {
                _saveAt = -1f;
                try { Settings.Save(); }
                catch (Exception e) { LogWarn("设置保存失败: " + e.Message); }
            }
        }

        /// <summary>取优先级最高的已启用功能所要求的 Time.timeScale（烹饪 > 采集 > 手动）。</summary>
        public static void ApplyTimeScale()
        {
            float best = 1f; int prio = int.MinValue;
            for (int i = 0; i < _features.Count; i++)
            {
                var f = _features[i];
                if (!f.Enabled) continue;
                var ts = f.TimeScale;
                if (!ts.HasValue || f.TimeScalePriority <= prio) continue;
                best = ts.Value; prio = f.TimeScalePriority;
            }
            if (Math.Abs(Time.timeScale - best) > 0.05f) Time.timeScale = best;
        }
    }

    /// <summary>所有功能模块的基类。OwnTab() 注册独立标签页；Enabled 切换时触发 OnEnable/OnDisable。</summary>
    public abstract class Feature
    {
        public virtual string Name => GetType().Name;
        public string Tab { get; private set; }

        private bool _enabled;
        public bool Enabled
        {
            get => _enabled;
            set
            {
                if (_enabled == value) return;
                _enabled = value;
                try { if (value) OnEnable(); else OnDisable(); }
                catch (Exception e) { Kernel.LogError($"[{Name}] {(value ? "开启" : "关闭")}失败: {e}"); }
            }
        }

        public virtual int TimeScalePriority => 0;
        /// <summary>启用期间希望的 Time.timeScale（null = 不干预）。</summary>
        public virtual float? TimeScale => null;

        protected Feature() { }
        protected Feature(string tabTitle) { OwnTab(tabTitle); }

        /// <summary>把本功能的 DrawColumn 注册为独立标签页（左右各留 20 px 边距）。</summary>
        protected void OwnTab(string title)
        {
            Tab = title;
            Kernel.Menu.RegisterTab(title, (w, h) =>
            {
                float y = 0f;
                DrawColumn(20f, w - 40f, ref y);
                return y + 20f;
            });
        }

        public virtual void OnEnable() { }
        public virtual void OnDisable() { }
        public virtual void OnUpdate() { }
        public virtual void OnLateUpdate() { }
        public virtual void OnSceneLoaded(string sceneName) { }
        /// <summary>在标签页内绘制。x/w 为列区域，y 为游标（用掉多少就推进多少）。</summary>
        public virtual void DrawColumn(float x, float w, ref float y) { }
    }

    // ======================================================================================
    //  设置
    // ======================================================================================
    public class KeybindsSection
    {
        public KeyCode MenuKey { get; set; } = KeyCode.F12;
        public KeyCode RadarKey { get; set; } = KeyCode.Keypad5;
        public KeyCode NoclipToggle { get; set; } = KeyCode.N;
        public KeyCode SpeedToggle { get; set; } = KeyCode.M;
        public KeyCode SpeedUp { get; set; } = KeyCode.Equals;
        public KeyCode SpeedDown { get; set; } = KeyCode.Minus;
        public KeyCode AutoFish { get; set; } = KeyCode.F10;
        public KeyCode ResourceFarm { get; set; } = KeyCode.F9;
        public KeyCode AutoSnow { get; set; } = KeyCode.F7;
    }

    public class SpeedSection
    {
        public float Manual { get; set; } = 1f;
        public float Farm { get; set; } = 5f;
        public float Cook { get; set; } = 5f;
        public float NoClip { get; set; } = 20f;
        public float NoClipBoost { get; set; } = 2.5f;
    }

    public class Settings
    {
        public KeybindsSection Keybinds { get; set; } = new KeybindsSection();
        public SpeedSection Speed { get; set; } = new SpeedSection();
        public Dictionary<string, float> Values { get; set; } = new Dictionary<string, float>();
        public Dictionary<string, string> Strings { get; set; } = new Dictionary<string, string>();

        [System.Text.Json.Serialization.JsonIgnore] public string Path { get; private set; } = "";

        public static Settings Load()
        {
            string dir = MelonEnvironment.UserDataDirectory;
            try { Directory.CreateDirectory(dir); } catch { }
            string p = System.IO.Path.Combine(dir, "HeartopiaToolkit.json");
            try
            {
                if (File.Exists(p))
                {
                    var s = JsonSerializer.Deserialize<Settings>(File.ReadAllText(p));
                    if (s != null) { s.Path = p; s.Keybinds ??= new KeybindsSection(); s.Speed ??= new SpeedSection(); s.Values ??= new Dictionary<string, float>(); s.Strings ??= new Dictionary<string, string>(); return s; }
                }
            }
            catch (Exception e) { MelonLogger.Warning("设置读取失败，使用默认值: " + e.Message); }
            return new Settings { Path = p };
        }

        public void Save()
        {
            try
            {
                Directory.CreateDirectory(System.IO.Path.GetDirectoryName(Path));
                File.WriteAllText(Path, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
            }
            catch (Exception e) { MelonLogger.Warning("设置保存失败: " + e.Message); }
        }

        public float GetFloat(string key, float def) => Values != null && Values.TryGetValue(key, out var v) ? v : def;
        public int GetInt(string key, int def) => Values != null && Values.TryGetValue(key, out var v) ? (int)v : def;
        public bool GetBool(string key, bool def) => Values != null && Values.TryGetValue(key, out var v) ? v >= 0.5f : def;
        public void Set(string key, float value) { Values[key] = value; Kernel.SaveSettings(); }
        public void Set(string key, int value) { Values[key] = value; Kernel.SaveSettings(); }
        public void Set(string key, bool value) { Values[key] = value ? 1f : 0f; Kernel.SaveSettings(); }
        public string Get(string key, string def) => Strings != null && Strings.TryGetValue(key, out var v) ? v : def;
        public void Set(string key, string value) { Strings[key] = value; Kernel.SaveSettings(); }
    }
}
