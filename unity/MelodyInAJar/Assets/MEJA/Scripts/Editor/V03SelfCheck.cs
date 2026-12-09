using System.Collections.Generic;
using MEJA.V03;
using UnityEditor;
using UnityEngine;

namespace MEJA.Editor
{
    /// <summary>不进入播放模式即可检查灰盒配置与关键判定规则。</summary>
    public static class V03SelfCheck
    {
        [MenuItem("MEJA/V0.3 配置自检")]
        public static void RunFromMenu()
        {
            GrayboxBuildRegistration.EnsureRegistered();
            List<string> errors=Validate();
            if(errors.Count==0) EditorUtility.DisplayDialog("V0.3 自检通过","场景、素材、默认数据和节拍判定检查通过。请继续进行实际游玩与听感测试。","确定");
            else EditorUtility.DisplayDialog("V0.3 自检未通过",string.Join("\n",errors),"确定");
            foreach(string error in errors) Debug.LogError("V0.3 自检："+error);
        }

        /// <summary>供批处理调用，失败时返回非零状态。</summary>
        public static void RunBatch()
        {
            GrayboxBuildRegistration.EnsureRegistered();
            List<string> errors=Validate();
            foreach(string error in errors) Debug.LogError("V0.3 自检："+error);
            if(errors.Count==0) Debug.Log("MEJA_V03_SELF_CHECK_PASSED");
            EditorApplication.Exit(errors.Count==0 ? 0 : 1);
        }

        /// <summary>返回所有配置问题，便于编辑器菜单或批处理复用。</summary>
        public static List<string> Validate()
        {
            var errors=new List<string>();
            var config=AssetDatabase.LoadAssetAtPath<GrayboxConfig>("Assets/MEJA/Resources/V03/GrayboxConfig.asset");
            if(config==null) { errors.Add("未找到灰盒配置"); return errors; }
            if(!config.ValidateRhythm(out string rhythmError)) errors.Add("跑图："+rhythmError);
            if(!config.ValidateVoices(out string voiceError)) errors.Add("声部："+voiceError);
            if(config.durationSeconds<20f || config.durationSeconds>30f) errors.Add("样板时长应为 20～30 秒");
            if(config.nodes==null || config.nodes.Length<8 || config.nodes.Length>12) errors.Add("样板需要 8～12 个节点");
            if(config.surfacePoints==null || config.surfacePoints.Length!=32 || config.undergroundPoints==null || config.undergroundPoints.Length!=32)
                errors.Add("样板地上与地下地形应各有 32 个控制点");
            foreach(DifficultyTier tier in System.Enum.GetValues(typeof(DifficultyTier)))
            {
                DifficultyConfig difficulty=config.GetDifficulty(tier);
                int expected=tier==DifficultyTier.Easy ? 1 : tier==DifficultyTier.Middle ? 2 : 4;
                if(difficulty==null || difficulty.voiceCount!=expected) errors.Add(tier+" 声部配置应为 "+expected);
            }
            string[] scenes={"Assets/MEJA/Scenes/Title.unity","Assets/MEJA/Scenes/SpringLevel.unity","Assets/MEJA/Scenes/SCN_MEJA_v03_Graybox.unity"};
            foreach(string path in scenes) if(AssetDatabase.LoadAssetAtPath<SceneAsset>(path)==null) errors.Add("缺少场景："+path);
            foreach(string path in scenes)
            {
                bool enabled=false;
                foreach(var entry in EditorBuildSettings.scenes) if(entry.path==path && entry.enabled) { enabled=true; break; }
                if(!enabled) errors.Add("当前构建配置未启用场景："+path);
            }
            var node=new BeatNodeData {time=5f,radius=1f,area=GrayboxArea.Surface};
            if(BeatJudge.Evaluate(node,5,0.15f,Vector2.zero,Vector2.zero,GrayboxArea.Surface)!=BeatResult.Hit ||
               BeatJudge.Evaluate(node,5,0.15f,new Vector2(3,0),Vector2.zero,GrayboxArea.Surface)!=BeatResult.Pending ||
               BeatJudge.Evaluate(node,5,0.15f,Vector2.zero,Vector2.zero,GrayboxArea.Underground)!=BeatResult.Pending ||
               BeatJudge.Evaluate(node,5.2,0.15f,Vector2.zero,Vector2.zero,GrayboxArea.Surface)!=BeatResult.Miss)
                errors.Add("时间与空间组合判定不符合预期");
            return errors;
        }
    }
}
