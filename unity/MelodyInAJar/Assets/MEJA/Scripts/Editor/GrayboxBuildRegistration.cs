using System.Collections.Generic;
using MEJA.V03;
using UnityEditor;
using UnityEngine;

namespace MEJA.Editor
{
    /// <summary>将 V0.3 场景加入全局构建列表，不覆盖或重排现有场景。</summary>
    [InitializeOnLoad]
    public sealed class GrayboxBuildRegistration : AssetPostprocessor
    {
        private const string ScenePath="Assets/MEJA/Scenes/SCN_MEJA_v03_Graybox.unity";
        static GrayboxBuildRegistration()
        {
            EditorApplication.delayCall += EnsureRegistered;
            EditorApplication.playModeStateChanged += state => { if(state==PlayModeStateChange.EnteredEditMode) EnsureRegistered(); };
        }
        private static void OnPostprocessAllAssets(string[] imported,string[] deleted,string[] moved,string[] movedFrom)
        {
            foreach(string path in imported) if(path==ScenePath) { EditorApplication.delayCall += EnsureRegistered; break; }
        }
        [MenuItem("MEJA/检查 V0.3 构建场景")]
        public static void CheckFromMenu()
        {
            EnsureRegistered();
            bool exists=AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath)!=null;
            EditorUtility.DisplayDialog(exists ? "场景已检查" : "找不到场景",exists ? "V0.3 灰盒场景已加入全局构建列表。" : "请确认灰盒场景素材已经导入。","确定");
        }
        public static void EnsureRegistered()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath)==null) return;
            var global=AddIfNeeded(EditorBuildSettings.globalScenes);
            if(global!=null) EditorBuildSettings.globalScenes=global;
            var active=AddIfNeeded(EditorBuildSettings.scenes);
            if(active!=null) EditorBuildSettings.scenes=active;
            if(global!=null || active!=null) AssetDatabase.SaveAssets();
        }
        private static EditorBuildSettingsScene[] AddIfNeeded(EditorBuildSettingsScene[] original)
        {
            var scenes=new List<EditorBuildSettingsScene>(original);
            for(int i=0;i<scenes.Count;i++)
                if(scenes[i].path==ScenePath) { if(!scenes[i].enabled) { scenes[i].enabled=true; return scenes.ToArray(); } return null; }
            scenes.Add(new EditorBuildSettingsScene(ScenePath,true)); return scenes.ToArray();
        }
    }
}
