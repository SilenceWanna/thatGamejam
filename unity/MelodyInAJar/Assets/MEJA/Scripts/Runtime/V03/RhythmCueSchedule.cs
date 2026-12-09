using System;
using UnityEngine;

namespace MEJA.V03
{
    /// <summary>保存本次跑图的节点出现与判定时间；地下路径按进入时机重新安排。</summary>
    public sealed class RhythmCueSchedule
    {
        private readonly GrayboxConfig config;
        public readonly double[] CueTimes;
        public readonly double[] HitTimes;
        public bool UndergroundStarted { get; private set; }
        public double UndergroundEntryTime { get; private set; }
        public int UnscheduledUndergroundCount { get; private set; }

        public RhythmCueSchedule(GrayboxConfig settings)
        {
            config = settings;
            CueTimes = new double[config.nodes.Length];
            HitTimes = new double[config.nodes.Length];
            for (int i = 0; i < config.nodes.Length; i++)
            {
                BeatNodeData node = config.nodes[i];
                if (node.area == GrayboxArea.Underground)
                {
                    CueTimes[i] = HitTimes[i] = double.PositiveInfinity;
                    continue;
                }
                CueTimes[i] = ConfiguredCue(node);
                HitTimes[i] = node.time;
            }
        }

        /// <summary>从切换后的第一个重拍开始，为尚未完成的地下节点安排显示和判定。</summary>
        public void StartUnderground(double entryTime, BeatResult[] results)
        {
            UndergroundStarted = true;
            UndergroundEntryTime = entryTime;
            UnscheduledUndergroundCount = 0;
            double previousCue = double.NegativeInfinity;
            double previousHit = entryTime;
            float previousX = config.switchX;
            double songEnd = Math.Min(config.durationSeconds, config.runMusic.length) - config.offsetSeconds;
            bool first = true;
            for (int i = 0; i < config.nodes.Length; i++)
            {
                BeatNodeData node = config.nodes[i];
                if (node.area != GrayboxArea.Underground || results[i] != BeatResult.Pending) continue;
                double cueEarliest = first ? entryTime : Math.Max(ConfiguredCue(node), previousCue + config.undergroundMinCueSpacingSeconds);
                double cue = BeatAtOrAfter(cueEarliest);
                double travel = Math.Abs(node.position.x - previousX) / config.moveSpeed + config.undergroundTravelBufferSeconds;
                double minimumHit = Math.Max(cue + config.undergroundMinPreviewSeconds, previousHit + travel);
                double hit = node.time >= minimumHit ? node.time : BeatAtOrAfter(minimumHit);
                if (double.IsInfinity(cue) || double.IsInfinity(hit) || hit > songEnd)
                {
                    CueTimes[i] = HitTimes[i] = double.PositiveInfinity;
                    UnscheduledUndergroundCount++;
                    first = false;
                    previousCue = previousHit = double.PositiveInfinity;
                    continue;
                }
                CueTimes[i] = cue;
                HitTimes[i] = hit;
                previousCue = cue;
                previousHit = hit;
                previousX = node.position.x;
                first = false;
            }
        }

        private double ConfiguredCue(BeatNodeData node) => node.cueBeatIndex >= 0
            ? config.strongBeatTimes[node.cueBeatIndex]
            : RhythmClock.PreviewStrongBeat(node.time, config.nodeLeadSeconds, config.strongBeatTimes);

        // 不使用帧容差：路径切换前已经经过的重拍不能作为新节点的起点。
        private double BeatAtOrAfter(double time)
        {
            foreach (float beat in config.strongBeatTimes)
                if (beat + .000001d >= time) return beat;
            return double.PositiveInfinity;
        }
    }
}
