using System;
using System.Collections.Generic;
using UnityEngine;
using HeartopiaToolkit.Core;
using HeartopiaToolkit.UI;

namespace HeartopiaToolkit.Features
{
    /// <summary>透视雷达：在世界里给浆果、蘑菇、气泡、昆虫、陨石画方块标记和距离标签。</summary>
    public class RadarFeature : Feature
    {
        private GameObject _container;
        private Material _xRay, _bg;
        private readonly Dictionary<GameObject, GameObject> _markerToTarget = new Dictionary<GameObject, GameObject>();
        private readonly Dictionary<int, GameObject> _tracked = new Dictionary<int, GameObject>();
        private float _lastScan;
        private const float ScanInterval = 5f;

        public bool ShowBlueberries, ShowRaspberries, ShowMushrooms = true, ShowBubbles, ShowInsects, ShowMeteorites, ShowLines = true;
        public int MushroomType { get; set; }

        public RadarFeature() : base("透视雷达") { }

        public void Toggle()
        {
            Enabled = !Enabled;
            Kernel.Log(Enabled ? "[雷达] 已开启" : "[雷达] 已关闭");
        }

        public override void OnEnable()
        {
            if (_xRay == null)
            {
                _xRay = new Material(Shader.Find("Hidden/Internal-Colored"));
                _xRay.SetInt("_ZTest", 0); // 始终透视显示
                _bg = new Material(Shader.Find("Hidden/Internal-Colored"));
                _bg.SetInt("_ZTest", 0);
                _bg.SetInt("_SrcBlend", 5);
                _bg.SetInt("_DstBlend", 10);
                _bg.SetInt("_ZWrite", 0);
            }
            Rebuild();
        }

        public override void OnDisable() => Cleanup();
        public override void OnSceneLoaded(string sceneName) { if (Enabled) Rebuild(); }

        public void Rebuild()
        {
            Cleanup();
            _container = new GameObject("Universal_Radar_Container");
            UnityEngine.Object.DontDestroyOnLoad(_container);
            try
            {
                if (ShowBlueberries) DrawSet(AutoFarmData.Blueberries, Color.blue, "蓝莓");
                if (ShowRaspberries) DrawSet(AutoFarmData.Raspberries, new Color(1f, 0.2f, 0.6f), "树莓");
                if (ShowMushrooms)
                {
                    var names = AutoFarmData.MushroomTypeNames;
                    switch (MushroomType)
                    {
                        case 0: DrawSet(AutoFarmData.BlackTruffle, Color.green, names[0]); break;
                        case 1: DrawSet(AutoFarmData.ButtonMushroom, Color.white, names[1]); break;
                        case 2: DrawSet(AutoFarmData.OysterMushroom, Color.yellow, names[2]); break;
                        case 3: DrawSet(AutoFarmData.Shiitake, new Color(0.6f, 0.4f, 0.2f), names[3]); break;
                        case 4: DrawSet(AutoFarmData.PennyBun, new Color(0.8f, 0.5f, 0.2f), names[4]); break;
                        default:
                            DrawSet(AutoFarmData.BlackTruffle, Color.green, "蘑菇");
                            DrawSet(AutoFarmData.ButtonMushroom, Color.white, "蘑菇");
                            DrawSet(AutoFarmData.OysterMushroom, Color.yellow, "蘑菇");
                            DrawSet(AutoFarmData.Shiitake, new Color(0.6f, 0.4f, 0.2f), "蘑菇");
                            DrawSet(AutoFarmData.PennyBun, new Color(0.8f, 0.5f, 0.2f), "蘑菇");
                            break;
                    }
                }
                ScanDynamic();
            }
            catch (Exception e) { Kernel.LogError("[雷达] 重建失败: " + e.Message); }
            _lastScan = Time.unscaledTime;
        }

        private void DrawSet(Vector3[] positions, Color color, string label)
        {
            if (positions == null) return;
            foreach (var p in positions) CreateMarker(p, label, color, null);
        }

        /// <summary>跟踪动态物体（气泡/昆虫/陨石），按名字扫描，每个扫描周期重建。</summary>
        private void ScanDynamic()
        {
            var dead = new List<GameObject>();
            foreach (var kv in _markerToTarget) if (kv.Value == null) dead.Add(kv.Key);
            foreach (var m in dead) { if (m != null) UnityEngine.Object.Destroy(m); _markerToTarget.Remove(m); }

            if (!ShowBubbles && !ShowInsects && !ShowMeteorites) return;
            string bubble = UiPaths.BubblePrefix.ToLowerInvariant(), insect = UiPaths.InsectPrefix.ToLowerInvariant(), meteor = UiPaths.MeteoritePrefix.ToLowerInvariant();
            foreach (var go in UnityEngine.Object.FindObjectsOfType<GameObject>())
            {
                if (go == null || go.name == null || !go.activeInHierarchy) continue;
                string n = go.name.ToLowerInvariant();
                Color c; string label;
                if (ShowBubbles && n.Contains(bubble)) { c = new Color(0.4f, 0.8f, 1f); label = "气泡"; }
                else if (ShowInsects && n.Contains(insect)) { c = new Color(1f, 0.9f, 0.2f); label = "昆虫"; }
                else if (ShowMeteorites && n.StartsWith(meteor)) { c = new Color(1f, 0.5f, 0.1f); label = "陨石"; }
                else continue;
                int id = go.GetInstanceID();
                if (_tracked.ContainsKey(id)) continue;
                var marker = CreateMarker(go.transform.position, label, c, go);
                if (marker != null) _tracked[id] = marker;
            }
        }

        private GameObject CreateMarker(Vector3 pos, string label, Color color, GameObject target)
        {
            if (_container == null || _xRay == null) return null;
            var marker = new GameObject("Marker_" + label);
            marker.transform.position = pos;
            marker.transform.SetParent(_container.transform);

            var lr = marker.AddComponent<LineRenderer>();
            lr.material = _xRay;
            lr.useWorldSpace = false;
            lr.startWidth = lr.endWidth = 0.05f;
            lr.positionCount = 5;
            color.a = 0.8f;
            lr.startColor = lr.endColor = color;
            const float h = 0.3f;
            lr.SetPosition(0, new Vector3(-h, 0.1f, -h));
            lr.SetPosition(1, new Vector3(h, 0.1f, -h));
            lr.SetPosition(2, new Vector3(h, 0.1f, h));
            lr.SetPosition(3, new Vector3(-h, 0.1f, h));
            lr.SetPosition(4, new Vector3(-h, 0.1f, -h));

            var anchor = new GameObject("LabelAnchor");
            anchor.transform.SetParent(marker.transform);
            anchor.transform.localPosition = new Vector3(0f, 1f, 0f);
            var textGo = new GameObject("Text");
            var tm = textGo.AddComponent<TextMesh>();
            textGo.transform.SetParent(anchor.transform);
            textGo.transform.localPosition = Vector3.zero;
            Compat.SetupTextMesh(tm, label, color, TextAnchor.MiddleCenter, 24, 0.05f);

            if (ShowLines)
            {
                var lineGo = new GameObject("TracerLine");
                lineGo.transform.SetParent(marker.transform);
                var line = lineGo.AddComponent<LineRenderer>();
                line.material = _xRay;
                line.useWorldSpace = true;
                line.startWidth = line.endWidth = 0.003f;
                line.positionCount = 2;
                var lc = color; lc.a = 0.3f;
                line.startColor = line.endColor = lc;
                line.SetPosition(0, pos);
                line.SetPosition(1, pos);
            }

            if (target != null) _markerToTarget[marker] = target;
            return marker;
        }

        public override void OnUpdate()
        {
            if (!Enabled || _container == null) return;
            if (Time.unscaledTime - _lastScan > ScanInterval) { _lastScan = Time.unscaledTime; ScanDynamic(); }
            UpdateMarkers();
        }

        private void UpdateMarkers()
        {
            var cam = Camera.main;
            if (_container == null || cam == null) return;
            Transform camT = cam.transform;
            Vector3 me = camT.position;
            if (Player.TryGet(out var root)) me = root.transform.position;

            for (int i = 0; i < _container.transform.childCount; i++)
            {
                var child = _container.transform.GetChild(i);
                if (child == null) continue;
                var go = child.gameObject;
                if (_markerToTarget.TryGetValue(go, out var target) && target != null) child.position = target.transform.position;
                float dist = Vector3.Distance(me, child.position);
                float scale = Mathf.Max(1f, dist * 0.1f);
                child.localScale = new Vector3(scale, scale, scale);
                var anchor = child.Find("LabelAnchor");
                if (anchor != null)
                {
                    anchor.LookAt(camT);
                    anchor.Rotate(0f, 180f, 0f);
                    var tm = anchor.GetComponentInChildren<TextMesh>();
                    if (tm != null)
                    {
                        var parts = Compat.GetTextMeshText(tm).Split('\n');
                        Compat.SetTextMeshText(tm, $"{(parts.Length > 0 ? parts[0] : "")}\n{dist:F0}m");
                    }
                }
                var tracer = child.Find("TracerLine");
                if (tracer == null) continue;
                var line = tracer.GetComponent<LineRenderer>();
                if (line == null) continue;
                line.enabled = ShowLines;
                if (ShowLines)
                {
                    line.SetPosition(0, me + new Vector3(0f, 1f, 0f));
                    line.SetPosition(1, child.position);
                }
            }
        }

        private void Cleanup()
        {
            if (_container != null) { UnityEngine.Object.Destroy(_container); _container = null; }
            _markerToTarget.Clear();
            _tracked.Clear();
        }

        public override void DrawColumn(float x, float w, ref float y)
        {
            Enabled = Widgets.Toggle(new Rect(x, y, w, 30f), Enabled, "雷达 / 透视"); y += 35f;
            if (!Enabled) GUI.enabled = false;
            ShowLines = Widgets.Toggle(new Rect(x, y, w, 26f), ShowLines, "透视连线（玩家 → 标记）"); y += 31f;
            Widgets.Header(new Rect(x, y, w, 30f), "固定资源标记"); y += 38f;
            ShowBlueberries = Widgets.Toggle(new Rect(x, y, w, 26f), ShowBlueberries, "蓝莓"); y += 29f;
            ShowRaspberries = Widgets.Toggle(new Rect(x, y, w, 26f), ShowRaspberries, "树莓"); y += 29f;
            ShowMushrooms = Widgets.Toggle(new Rect(x, y, w, 26f), ShowMushrooms, "蘑菇"); y += 29f;
            if (ShowMushrooms)
            {
                var names = AutoFarmData.MushroomTypeNames;
                if (Widgets.Button(new Rect(x + 20f, y, w - 20f, 26f), "类型: " + names[MushroomType] + "  [" + (MushroomType + 1) + "/" + names.Length + "]"))
                    MushroomType = (MushroomType + 1) % names.Length;
                y += 32f;
            }
            Widgets.Header(new Rect(x, y, w, 30f), "动态目标"); y += 38f;
            ShowBubbles = Widgets.Toggle(new Rect(x, y, w, 26f), ShowBubbles, "气泡"); y += 29f;
            ShowInsects = Widgets.Toggle(new Rect(x, y, w, 26f), ShowInsects, "昆虫"); y += 29f;
            ShowMeteorites = Widgets.Toggle(new Rect(x, y, w, 26f), ShowMeteorites, "陨石"); y += 29f;
            GUI.enabled = true;
            if (Widgets.Button(new Rect(x, y, w, 32f), "重建标记")) { if (Enabled) Rebuild(); }
            y += 40f;
            Widgets.Label(new Rect(x, y, w, 20f), $"热键: {Hotkeys.KeyName(Kernel.Settings.Keybinds.RadarKey)} 开关雷达"); y += 25f;
        }
    }
}
