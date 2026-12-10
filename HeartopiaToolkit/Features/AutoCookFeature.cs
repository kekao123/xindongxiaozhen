using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using MelonLoader;
using HeartopiaToolkit.Core;
using HeartopiaToolkit.UI;

namespace HeartopiaToolkit.Features
{
    /// <summary>
    /// "Auto Cook" tab. Port of the original DrawAutoCookContent (2605-2713), spam clicker (4046-4050 / 4679-4708)
    /// and patrol save/load (4800-4895).
    /// While enabled: every CookPeriod invoke the cook-confirm / interact / cook-danger / dialogue-exit buttons
    /// whenever they exist, and request Kernel.Settings.Speed.Cook as the game time scale (priority 3).
    /// Patrol: teleport through the saved points in order, waiting WaitAtSpot seconds at each, looping until stopped.
    /// </summary>
    public class AutoCookFeature : Feature
    {
        /// <summary>
        /// Original cookPeriod (0.5 s) measured in Time.time (game seconds) exactly like the original nextCookTime logic:
        /// at the default x5 cook speed that is one click pass per 0.1 real seconds.
        /// </summary>
        private const float CookPeriod = 0.5f;
        private const string WaitKey = "AutoCook.WaitAtSpot";
        private const float MinWait = 0.1f;
        private const float MaxWait = 2f;
        private const float MinCookSpeed = 1f;
        private const float MaxCookSpeed = 10f;

        /// <summary>Original workPaths, in the original order.</summary>
        private static readonly string[] WorkPaths =
        {
            UiPaths.CookConfirm,     // CookPanel confirm@swapbtn
            UiPaths.InteractBtn,     // TrackingPanel common interact icon
            UiPaths.CookDangerBtn,   // TrackingPanel cook-danger icon
            UiPaths.DialogueExit,    // DialoguePanel exit
        };

        private readonly List<Vector3> _points = new List<Vector3>();
        private object _routine; // MelonCoroutines.Start returns an opaque token
        private bool _patrolling;
        private float _nextCookTime;

        public AutoCookFeature() : base("自动烹饪")
        {
            PatrolFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads", "Heartopia_Patrol.json");
            WaitAtSpot = Mathf.Clamp(Kernel.Settings.GetFloat(WaitKey, 0.3f), MinWait, MaxWait);
        }

        // ------------------------------------------------------------------ public surface

        /// <summary>Seconds to wait at each patrol point (persisted "AutoCook.WaitAtSpot", default 0.3).</summary>
        public float WaitAtSpot { get; private set; }

        /// <summary>&lt;UserProfile&gt;\Downloads\Heartopia_Patrol.json — same location as the original.</summary>
        public string PatrolFilePath { get; }

        public IReadOnlyList<Vector3> PatrolPoints => _points;
        public bool IsPatrolling => _patrolling;

        public override int TimeScalePriority => 3;

        public override float? TimeScale
        {
            get
            {
                if (!Enabled) return null;
                return Mathf.Clamp(Kernel.Settings.Speed.Cook, MinCookSpeed, MaxCookSpeed);
            }
        }

        public void SetWaitAtSpot(float seconds)
        {
            seconds = Mathf.Clamp(seconds, MinWait, MaxWait);
            if (Mathf.Abs(seconds - WaitAtSpot) < 0.0001f) return;
            WaitAtSpot = seconds;
            Kernel.Settings.Set(WaitKey, WaitAtSpot);
        }

        // ------------------------------------------------------------------ lifecycle

        public override void OnEnable()
        {
            _nextCookTime = 0f;
            Kernel.Log("[自动烹饪] 已启用 (速度 x" + Kernel.Settings.Speed.Cook.ToString("F1") + ")");
        }

        public override void OnDisable()
        {
            Kernel.Log("[自动烹饪] 已关闭");
        }

        public override void OnSceneLoaded(string sceneName)
        {
            // The player root is rebuilt per scene and saved coordinates belong to the previous one.
            StopPatrol();
        }

        public override void OnUpdate()
        {
            if (!Enabled) return;
            if (Time.time <= _nextCookTime) return;   // Time.time on purpose: keeps the original's effective click rate
            _nextCookTime = Time.time + CookPeriod;
            for (int i = 0; i < WorkPaths.Length; i++) UiClick.ClickButtonIfExists(WorkPaths[i]);
        }

        // ------------------------------------------------------------------ patrol points

        public bool AddPatrolPoint()
        {
            Vector3? pos = Player.Position;
            if (!pos.HasValue)
            {
                Kernel.LogWarn("[巡逻] 未找到玩家 - 无法标记当前位置");
                return false;
            }
            _points.Add(pos.Value);
            Kernel.Log($"[巡逻] 已添加点 {_points.Count}: {pos.Value}");
            return true;
        }

        public void RemovePatrolPoint(int index)
        {
            if (index >= 0 && index < _points.Count) _points.RemoveAt(index);
        }

        public void ClearPatrolPoints()
        {
            _points.Clear();
            Kernel.Log("[巡逻] 已清空所有点");
        }

        public void StartPatrol()
        {
            if (_patrolling) return;
            if (_points.Count == 0)
            {
                Kernel.LogWarn("[巡逻] 没有已保存的点");
                return;
            }
            _patrolling = true;
            _routine = MelonCoroutines.Start(PatrolRoutine());
            Kernel.Log($"[巡逻] 已开始，共 {_points.Count} 个点");
        }

        public void StopPatrol()
        {
            bool wasRunning = _patrolling || _routine != null;
            _patrolling = false;
            if (_routine != null)
            {
                try { MelonCoroutines.Stop(_routine); }
                catch (Exception e) { Kernel.LogWarn("[巡逻] 停止失败: " + e.Message); }
                _routine = null;
            }
            if (wasRunning) Kernel.Log("[巡逻] 已停止");
        }

        /// <summary>
        /// The decompiled PatrolRoutine body was empty; this is the sensible reconstruction: hop to every saved
        /// point in order, wait WaitAtSpot (unscaled) seconds, loop, until StopPatrol() or the point list is emptied.
        /// </summary>
        private IEnumerator PatrolRoutine()
        {
            int index = 0;
            while (_patrolling && _points.Count > 0)
            {
                if (index >= _points.Count) index = 0;
                Vector3 target = _points[index];
                Teleport.To(target);
                if (index == 0) Kernel.Log($"[巡逻] 循环开始 -> #{index + 1}/{_points.Count} {target}");

                float until = Time.unscaledTime + WaitAtSpot;
                while (_patrolling && Time.unscaledTime < until) yield return null;

                index++;
            }
            _patrolling = false;
            _routine = null;
        }

        // ------------------------------------------------------------------ save / load (hand-rolled JSON, same format as the original)

        public void SavePatrolPoints()
        {
            try
            {
                string dir = Path.GetDirectoryName(PatrolFilePath);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

                var sb = new StringBuilder();
                sb.AppendLine("{ \"Points\": [");
                for (int i = 0; i < _points.Count; i++)
                {
                    Vector3 p = _points[i];
                    sb.Append("  { \"x\": ").Append(p.x.ToString(CultureInfo.InvariantCulture))
                      .Append(", \"y\": ").Append(p.y.ToString(CultureInfo.InvariantCulture))
                      .Append(", \"z\": ").Append(p.z.ToString(CultureInfo.InvariantCulture))
                      .Append(" }");
                    sb.AppendLine(i < _points.Count - 1 ? "," : "");
                }
                sb.AppendLine("] }");
                File.WriteAllText(PatrolFilePath, sb.ToString());
                Kernel.Log($"[巡逻] 已将 {_points.Count} 个点保存到 {PatrolFilePath}");
            }
            catch (Exception ex)
            {
                Kernel.LogError("[巡逻] 保存失败: " + ex.Message);
            }
        }

        /// <summary>Replaces the current list with the file's contents. Returns the number of points loaded.</summary>
        public int LoadPatrolPoints()
        {
            if (!File.Exists(PatrolFilePath))
            {
                Kernel.LogWarn("[巡逻] 未找到存档文件");
                return 0;
            }
            try
            {
                string text = File.ReadAllText(PatrolFilePath);
                var loaded = new List<Vector3>();
                string[] chunks = text.Split('{');
                for (int i = 0; i < chunks.Length; i++)
                {
                    string chunk = chunks[i];
                    if (!chunk.Contains("\"x\":")) continue;
                    if (!float.TryParse(ExtractJsonVal(chunk, "\"x\":"), NumberStyles.Float, CultureInfo.InvariantCulture, out float x)) continue;
                    if (!float.TryParse(ExtractJsonVal(chunk, "\"y\":"), NumberStyles.Float, CultureInfo.InvariantCulture, out float y)) continue;
                    if (!float.TryParse(ExtractJsonVal(chunk, "\"z\":"), NumberStyles.Float, CultureInfo.InvariantCulture, out float z)) continue;
                    loaded.Add(new Vector3(x, y, z));
                }
                _points.Clear();
                _points.AddRange(loaded);
                Kernel.Log($"[巡逻] 已从 {PatrolFilePath} 加载 {_points.Count} 个点");
                return _points.Count;
            }
            catch (Exception ex)
            {
                Kernel.LogError("[巡逻] 加载失败: " + ex.Message);
                return 0;
            }
        }

        private static string ExtractJsonVal(string src, string key)
        {
            int start = src.IndexOf(key, StringComparison.Ordinal);
            if (start < 0) return "";
            start += key.Length;
            int end = src.IndexOf(',', start);
            if (end == -1) end = src.IndexOf('}', start);
            if (end <= start) return "";
            return src.Substring(start, end - start).Trim();
        }

        // ------------------------------------------------------------------ UI (original 2605-2713: two columns, AUTO COOK | PATROL / SAVE POS)

        public override void DrawColumn(float x, float w, ref float y)
        {
            float top = y;
            bool stacked = w < 340f;                       // narrow menu: drop the second column underneath
            float colW = stacked ? w : (w - 10f) * 0.5f;
            float lx = x;
            float rx = stacked ? x : x + colW + 10f;

            // ---- left column: AUTO COOK
            Widgets.Header(new Rect(lx, top, colW, 30f), "自动烹饪");
            float ly = top + 40f;

            Enabled = Widgets.Toggle(new Rect(lx, ly, colW, 30f), Enabled, "自动烹饪");
            ly += 35f;

            float speed = Kernel.Settings.Speed.Cook;
            Widgets.Label(new Rect(lx, ly, colW, 20f), "烹饪速度: x" + speed.ToString("F1"));
            ly += 22f;
            speed = Widgets.Slider(new Rect(lx, ly, colW, 20f), speed, MinCookSpeed, MaxCookSpeed);
            ly += 35f;
            if (Mathf.Abs(speed - Kernel.Settings.Speed.Cook) > 0.001f)
            {
                Kernel.Settings.Speed.Cook = speed;
                Kernel.SaveSettings();
            }

            Widgets.Card(new Rect(lx, ly, colW, 40f), new Color(0f, 0f, 0f, 0.3f));
            Widgets.Label(new Rect(lx + 10f, ly + 10f, colW - 20f, 20f), "状态: " + (Enabled ? "[烹饪中]" : "[空闲]"),
                Enabled ? Theme.Good : Theme.Muted);
            ly += 50f;

            Widgets.Label(new Rect(lx, ly, colW, 18f),
                "每 0.5 游戏秒点击一次 确认 / 交互 / 危险 / 退出", 10, FontStyle.Normal, Theme.Muted);
            ly += 22f;

            // ---- right column: PATROL / SAVE POS
            float ry = stacked ? ly + 10f : top;
            Widgets.Header(new Rect(rx, ry, colW, 30f), "巡逻 / 保存点位");
            ry += 40f;

            Widgets.Label(new Rect(rx, ry, colW, 20f), "点位: " + _points.Count);
            ry += 25f;

            float half = (colW - 10f) * 0.5f;
            if (Widgets.Button(new Rect(rx, ry, half, 35f), "[保存]")) SavePatrolPoints();
            if (Widgets.Button(new Rect(rx + half + 10f, ry, half, 35f), "[加载]")) LoadPatrolPoints();
            ry += 45f;

            if (Widgets.Button(new Rect(rx, ry, colW, 40f), "[标记] 添加当前位置")) AddPatrolPoint();
            ry += 50f;

            if (Widgets.Button(new Rect(rx, ry, colW, 35f), "[清空] 全部")) ClearPatrolPoints();
            ry += 45f;

            Widgets.Label(new Rect(rx, ry, colW, 20f), "等待时间: " + WaitAtSpot.ToString("F2") + "s");
            ry += 22f;
            float wait = Widgets.Slider(new Rect(rx, ry, colW, 20f), WaitAtSpot, MinWait, MaxWait);
            ry += 35f;
            SetWaitAtSpot(wait);

            if (Widgets.Button(new Rect(rx, ry, colW, 50f), _patrolling ? "[停止] 巡逻" : "[开始] 巡逻", _patrolling))
            {
                if (_patrolling) StopPatrol();
                else StartPatrol();
            }
            ry += 60f;

            Widgets.Label(new Rect(rx, ry, colW, 20f),
                "巡逻: " + (_patrolling ? $"巡逻中 ({_points.Count} 个点)" : "已停止"),
                _patrolling ? Theme.Good : Theme.Muted);
            ry += 24f;
            Widgets.Label(new Rect(rx, ry, colW, 18f), "文件: " + PatrolFilePath, 10, FontStyle.Normal, Theme.Muted);
            ry += 22f;

            y = Mathf.Max(ly, ry) + 10f;
        }
    }
}
