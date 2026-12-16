using System;
using UnityEngine;

namespace MEJA.V03
{
    public enum GrayboxArea { Surface, Underground }
    public enum RhythmKind { Beat, HalfBeat, Dotted, Syncopated, Triplet, Sixteenth }
    public enum DifficultyTier { Easy, Middle, Hard }

    [Serializable]
    public sealed class DifficultyConfig
    {
        public DifficultyTier tier;
        public RhythmKind[] allowedRhythms;
        public int voiceCount;
        public int hintLimit;
    }

    [Serializable]
    public sealed class BeatNodeData
    {
        [Tooltip("相对乐曲起点的目标时间（秒）")]
        public float time;
        [Tooltip("显示节点所用的重拍序号；-1 自动选择。首个待显示地下节点使用切换后的第一个重拍")]
        public int cueBeatIndex = -1;
        [Tooltip("节点中心的 Unity 世界坐标")]
        public Vector2 position;
        public float radius = 0.75f;
        public GrayboxArea area;
        public RhythmKind rhythm;
    }

    [Serializable]
    public sealed class VoiceConfig
    {
        public string label;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 1f;
        [Tooltip("键盘触发键：1 至 4")]
        public int keyNumber;
        public TimbrePreset defaultPreset = TimbrePreset.Original;
    }

    /// <summary>V0.3 灰盒用的节奏图、固定地形和声部素材。</summary>
    [CreateAssetMenu(menuName = "MEJA/V0.3 灰盒配置")]
    public sealed class GrayboxConfig : ScriptableObject
    {
        [Header("节奏图")]
        public AudioClip runMusic;
        public Material lineMaterial;
        public float bpm = 120f;
        public float offsetSeconds;
        [Tooltip("预留的小节拍数，不限制重拍列表的间隔")]
        public int beatsPerBar = 4;
        public float durationSeconds = 23.9f;
        public float hitWindowSeconds = 0.16f;
        public float moveSpeed = 2.1f;
        [Tooltip("节点未指定重拍序号时，期望提前显示的秒数")]
        public float nodeLeadSeconds = 3f;
        [Tooltip("相对节拍起点、按时间递增标记的重拍，单位秒；允许不等间隔")]
        public float[] strongBeatTimes;
        [Tooltip("地下重新排程时，节点显示到判定至少保留的时间（秒）")]
        public float undergroundMinPreviewSeconds = 1.5f;
        [Tooltip("地下重新排程时，相邻节点出现的最短间隔（秒）")]
        public float undergroundMinCueSpacingSeconds = .5f;
        [Tooltip("地下重新排程时，为移动预留的额外时间（秒）")]
        public float undergroundTravelBufferSeconds = .1f;
        public BeatNodeData[] nodes;
        [Header("背景频谱曲线")]
        [Tooltip("方案 A 的高度倍率。1 保留原始比例，超出最大高度时限幅，只影响画面")]
        public float spectrumGain = 1f;
        [Tooltip("频谱曲线离地面中轴的最大距离")]
        public float spectrumHeight = 3.2f;
        [Tooltip("跑图摄像机相对地面中轴的高度；0 表示地面位于画面正中")]
        public float rhythmCameraHeight = 0f;
        [Header("固定地形")]
        public Vector2[] surfacePoints;
        public Vector2[] undergroundPoints;
        public float switchX = 20f;
        public float switchRadius = 1.25f;
        [Header("自由演奏")]
        public VoiceConfig[] voices;
        [Header("难度预留")]
        public DifficultyConfig[] difficulties;

        /// <summary>获取难度数据；未配置时由调用方使用灰盒默认值。</summary>
        public DifficultyConfig GetDifficulty(DifficultyTier tier)
        {
            if(difficulties!=null) foreach(DifficultyConfig item in difficulties) if(item!=null && item.tier==tier) return item;
            return null;
        }

        /// <summary>启动跑图前检查必要素材、参数与地形数据，避免运行中断。</summary>
        public bool ValidateRhythm(out string error)
        {
            if (runMusic==null || lineMaterial==null) { error="缺少跑图音频或线条材质"; return false; }
            if (!PositiveFinite(bpm) || !PositiveFinite(durationSeconds) || !PositiveFinite(hitWindowSeconds) ||
                !PositiveFinite(moveSpeed) || !PositiveFinite(nodeLeadSeconds) || !PositiveFinite(spectrumGain) ||
                !PositiveFinite(spectrumHeight) || !PositiveFinite(undergroundMinPreviewSeconds) ||
                !NonNegativeFinite(undergroundMinCueSpacingSeconds) || !NonNegativeFinite(undergroundTravelBufferSeconds) ||
                beatsPerBar < 1 || beatsPerBar > 16 || float.IsNaN(rhythmCameraHeight) || float.IsInfinity(rhythmCameraHeight) ||
                float.IsNaN(offsetSeconds) || float.IsInfinity(offsetSeconds))
            { error="BPM、时长、判定窗口、移动速度、节点提前时间和频谱参数必须大于 0；地下间隔及走位余量不能为负，每小节需 1～16 拍，偏移必须是有效数值"; return false; }
            if (!ValidPoints(surfacePoints) || !ValidPoints(undergroundPoints))
            { error="地上与地下地形均需至少两个按 X 递增排列的控制点"; return false; }
            if (switchX<surfacePoints[0].x || switchX>surfacePoints[surfacePoints.Length-1].x ||
                switchX<undergroundPoints[0].x || switchX>undergroundPoints[undergroundPoints.Length-1].x ||
                float.IsNaN(switchX) || float.IsInfinity(switchX) || !PositiveFinite(switchRadius))
            { error="切换锚点必须在两条路径范围内，半径必须大于 0"; return false; }
            if (strongBeatTimes==null || strongBeatTimes.Length==0)
            { error="请为跑图音乐配置至少一个重拍时间"; return false; }
            for(int i=0;i<strongBeatTimes.Length;i++)
            {
                float beat=strongBeatTimes[i];
                if(float.IsNaN(beat) || float.IsInfinity(beat) || beat<0f ||
                   beat>Mathf.Min(durationSeconds,runMusic.length) || (i>0 && beat<=strongBeatTimes[i-1]))
                { error="重拍时间必须在音乐范围内且按时间递增"; return false; }
            }
            if (nodes==null || nodes.Length==0) { error="节奏节点为空"; return false; }
            foreach (BeatNodeData node in nodes)
            {
                if (node==null || float.IsNaN(node.time) || float.IsInfinity(node.time) || node.time<0f ||
                    node.time>Mathf.Min(durationSeconds,runMusic.length) || !PositiveFinite(node.radius) ||
                    (node.area!=GrayboxArea.Surface && node.area!=GrayboxArea.Underground))
                { error="节点时间或判定半径无效"; return false; }
                if(node.cueBeatIndex < -1 || node.cueBeatIndex>=strongBeatTimes.Length ||
                   (node.cueBeatIndex>=0 && strongBeatTimes[node.cueBeatIndex]>node.time) ||
                   (node.cueBeatIndex<0 && strongBeatTimes[0]>node.time))
                { error="节点的重拍序号无效，或重拍晚于目标时间"; return false; }
                Vector2[] points=node.area==GrayboxArea.Surface ? surfacePoints : undergroundPoints;
                if(float.IsNaN(node.position.x) || float.IsNaN(node.position.y) || float.IsInfinity(node.position.x) || float.IsInfinity(node.position.y) ||
                   node.position.x<points[0].x || node.position.x>points[points.Length-1].x) { error="节点坐标无效或超出所属地形范围"; return false; }
            }
            error=null; return true;
        }

        /// <summary>自由演奏需要四条可触发的声部素材。</summary>
        public bool ValidateVoices(out string error)
        {
            if (lineMaterial==null || voices==null || voices.Length<4) { error="需要线条材质和四条声部"; return false; }
            for(int i=0;i<4;i++)
            {
                if(voices[i]==null || voices[i].clip==null) { error="第 "+(i+1)+" 条声部缺少音频"; return false; }
                if(voices[i].keyNumber<1 || voices[i].keyNumber>4) { error="第 "+(i+1)+" 条声部的键位必须为 1～4"; return false; }
            }
            error=null; return true;
        }

        private static bool ValidPoints(Vector2[] points)
        {
            if(points==null || points.Length<2) return false;
            for(int i=0;i<points.Length;i++)
                if(float.IsNaN(points[i].x)||float.IsNaN(points[i].y)||float.IsInfinity(points[i].x)||float.IsInfinity(points[i].y)||
                   (i>0 && points[i].x<=points[i-1].x)) return false;
            return true;
        }
        private static bool PositiveFinite(float value) => value>0f && !float.IsNaN(value) && !float.IsInfinity(value);
        private static bool NonNegativeFinite(float value) => value>=0f && !float.IsNaN(value) && !float.IsInfinity(value);
    }
}
