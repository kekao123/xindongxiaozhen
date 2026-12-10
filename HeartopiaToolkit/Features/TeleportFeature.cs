using System;
using UnityEngine;
using HeartopiaToolkit.Core;
using HeartopiaToolkit.Data;
using HeartopiaToolkit.UI;

namespace HeartopiaToolkit.Features
{
    /// <summary>传送页：自定义点位、任意坐标、NPC 位置列表。</summary>
    public class TeleportFeature : Feature
    {
        private bool _hasWaypoint;
        private Vector3 _waypoint;
        private bool _showNpcs;
        private Vector2 _npcScroll;
        private readonly string[] _xyz = { "0", "0", "0" };

        public TeleportFeature() : base("传送") { }

        public override void OnUpdate()
        {
            if (!Kernel.IsMenuOpen && !Hotkeys.IsListening && Input.GetKeyDown(Kernel.Settings.Keybinds.RadarKey))
                Kernel.Get<RadarFeature>()?.Toggle();
        }

        public void SaveWaypoint()
        {
            if (!Player.TryGet(out var root)) { Kernel.LogWarn("[传送] 未找到玩家"); return; }
            _waypoint = root.transform.position; _hasWaypoint = true;
            Kernel.Log($"[传送] 已保存点位: {_waypoint}");
        }

        public void GoWaypoint()
        {
            if (_hasWaypoint) Teleport.To(_waypoint);
        }

        public void DeleteWaypoint() { _hasWaypoint = false; _waypoint = Vector3.zero; Kernel.Log("[传送] 点位已删除"); }

        public void GoNpc(NpcInfo npc) { Teleport.To(npc.Position); Kernel.Log("[传送] 正在传送到 NPC: " + npc.Name); }

        public override void DrawColumn(float x, float w, ref float y)
        {
            Widgets.Header(new Rect(x, y, w, 30f), "传送管理"); y += 50f;
            float col = w / 2f - 10f;
            float lx = x, rx = x + w / 2f + 10f;

            // ---- 左侧：自定义点位 ----
            Widgets.Label(new Rect(lx, y, col, 20f), "自定义点位:"); y += 25f;
            if (_hasWaypoint)
            {
                Widgets.Label(new Rect(lx, y, col, 20f), "已保存: " + _waypoint.ToString("F1")); y += 20f;
                if (Widgets.Button(new Rect(lx, y, col - 55f, 30f), "前往已保存点位")) GoWaypoint();
                if (Widgets.Button(new Rect(lx + col - 50f, y, 50f, 30f), "删除")) DeleteWaypoint();
                y += 40f;
            }
            else
            {
                Widgets.Label(new Rect(lx, y, col, 20f), "尚未保存点位"); y += 20f;
                if (Widgets.Button(new Rect(lx, y, col, 30f), "保存当前位置")) SaveWaypoint();
                y += 40f;
            }
            if (Widgets.Button(new Rect(lx, y, col, 30f), "保存当前位置")) { SaveWaypoint(); }
            y += 40f;

            // ---- 右侧：任意坐标 ----
            float ry = y - 65f;
            Widgets.Label(new Rect(rx, ry, col, 20f), "坐标 (X / Y / Z):"); ry += 25f;
            float fw = (col - 20f) / 3f;
            _xyz[0] = GUI.TextField(new Rect(rx, ry, fw, 26f), _xyz[0]);
            _xyz[1] = GUI.TextField(new Rect(rx + fw + 10f, ry, fw, 26f), _xyz[1]);
            _xyz[2] = GUI.TextField(new Rect(rx + 2 * (fw + 10f), ry, fw, 26f), _xyz[2]);
            ry += 32f;
            if (Widgets.Button(new Rect(rx, ry, col, 30f), "传送到该坐标"))
            {
                if (float.TryParse(_xyz[0], out var px) && float.TryParse(_xyz[1], out var py) && float.TryParse(_xyz[2], out var pz))
                    Teleport.To(new Vector3(px, py, pz));
                else Kernel.LogWarn("[传送] 坐标格式不正确");
            }
            ry += 40f;
            Widgets.Label(new Rect(rx, ry, col, 40f), "提示：采集页传送时会把坐标打印到控制台，可以直接复制到这里。"); ry += 50f;

            y = Math.Max(y, ry) + 10f;

            // ---- NPC 列表 ----
            if (Widgets.Button(new Rect(x, y, w, 40f), _showNpcs ? "收起 NPC 列表" : "显示 NPC 列表", _showNpcs)) _showNpcs = !_showNpcs;
            y += 45f;
            if (_showNpcs)
            {
                Widgets.Label(new Rect(x, y, w, 20f), "NPC 位置:"); y += 25f;
                float rows = (float)Math.Ceiling(GameData.Npcs.Length / 2.0);
                float listH = Math.Min(260f, rows * 35f + 10f);
                var view = new Rect(x, y, w, listH);
                Widgets.Card(view, Theme.CardAlt);
                _npcScroll = Widgets.BeginScroll(new Rect(view.x + 5f, view.y + 5f, view.width - 10f, view.height - 10f), rows * 35f + 10f, _npcScroll);
                float bw = (view.width - 30f) / 2f;
                for (int i = 0; i < GameData.Npcs.Length; i++)
                {
                    float bx = (i % 2 == 0) ? 0f : bw + 10f;
                    float by = (i / 2) * 35f;
                    if (Widgets.Button(new Rect(bx, by, bw, 30f), GameData.Npcs[i].Name)) GoNpc(GameData.Npcs[i]);
                }
                Widgets.EndScroll();
                y += listH + 10f;
            }
        }
    }
}
