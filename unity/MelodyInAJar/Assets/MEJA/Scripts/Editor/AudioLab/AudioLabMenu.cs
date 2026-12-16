using UnityEditor;
using UnityEditor.SceneManagement;

namespace MEJA.Editor
{
    /// <summary>只在用户选择菜单时打开测试场景，保留现有的 Build Profiles 及正式关卡入口。</summary>
    public static class AudioLabMenu
    {
        public const string ScenePath = "Assets/MEJA/Scenes/AudioLab.unity";
        private const string MenuPath = "MEJA/Audio Lab/打开方案 A 测试场景";

        [MenuItem(MenuPath)]
        public static void Open()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene(ScenePath);
        }

        [MenuItem(MenuPath, true)]
        private static bool CanOpen() => !EditorApplication.isPlayingOrWillChangePlaymode;
    }
}
