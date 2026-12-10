using UnityEngine;
using HeartopiaToolkit.Core;
using HeartopiaToolkit.UI;

namespace HeartopiaToolkit.Features
{
    /// <summary>"隐藏 UI/角色模型"：开启期间隐藏 HUD 动画根节点和本地玩家的身体模型。</summary>
    public class HideUiFeature : Feature
    {
        private GameObject _statusAni;
        private GameObject _skeletonBody;

        public override void OnUpdate()
        {
            if (!Enabled) return;
            Manage(ref _statusAni, UiPaths.StatusPanelAniRoot, false);
            Manage(ref _skeletonBody, UiPaths.SkeletonBody, false);
        }

        public override void OnDisable()
        {
            Manage(ref _statusAni, UiPaths.StatusPanelAniRoot, true);
            Manage(ref _skeletonBody, UiPaths.SkeletonBody, true);
        }

        private static void Manage(ref GameObject cached, string path, bool target)
        {
            if (cached == null) cached = GameObject.Find(path);
            if (cached != null && cached.activeSelf != target) cached.SetActive(target);
        }

        public override void DrawColumn(float x, float w, ref float y)
        {
            Enabled = Widgets.Toggle(new Rect(x, y, w, 30f), Enabled, "隐藏 UI/角色模型");
            y += 35f;
        }
    }
}
