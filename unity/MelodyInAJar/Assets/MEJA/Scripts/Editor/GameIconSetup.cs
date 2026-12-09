using System;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace MEJA.Editor
{
    /// <summary>将交付的图标应用到桌面构建设置，供 macOS 和 Windows 共用。</summary>
    public static class GameIconSetup
    {
        private const string IconPath = "Assets/MEJA/Art/GameIcon.png";

        [MenuItem("MEJA/设置游戏图标")]
        public static void ApplyFromMenu()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorUtility.DisplayDialog("请先停止播放", "退出播放模式后再设置游戏图标。", "确定");
                return;
            }
            try
            {
                Apply();
                EditorUtility.DisplayDialog("图标已设置", "桌面构建已使用游戏图标。请重新构建应用查看。", "确定");
            }
            catch (Exception error)
            {
                Debug.LogException(error);
                EditorUtility.DisplayDialog("设置失败", error.Message, "确定");
            }
        }

        /// <summary>按 Unity 要求的尺寸槽位应用同一张原图，保留其他项目设置。</summary>
        public static void Apply()
        {
            Texture2D icon = AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath);
            if (icon == null) throw new InvalidOperationException("找不到图标，请等待素材导入或检查 " + IconPath);
            int[] sizes = PlayerSettings.GetIconSizes(NamedBuildTarget.Standalone, IconKind.Application);
            if (sizes == null || sizes.Length == 0) throw new InvalidOperationException("未找到桌面平台的图标槽位。");
            Texture2D[] icons = new Texture2D[sizes.Length];
            for (int i = 0; i < icons.Length; i++) icons[i] = icon;
            PlayerSettings.SetIcons(NamedBuildTarget.Standalone, icons, IconKind.Application);
            Texture2D[] applied = PlayerSettings.GetIcons(NamedBuildTarget.Standalone, IconKind.Application);
            if (applied.Length != icons.Length || Array.Exists(applied, item => item != icon))
                throw new InvalidOperationException("Unity 未保存桌面图标，请检查平台设置。");
            AssetDatabase.SaveAssets();
        }
    }
}
