using System;
using UnityEngine;

namespace MEJA.V03
{
    /// <summary>以音频 DSP 时钟为基准播放并读取关卡音乐时间。</summary>
    public sealed class RhythmClock
    {
        private readonly AudioSource source;
        private readonly double startDsp;
        private readonly float offset;
        public double DspTime => AudioSettings.dspTime;
        public double AudioTime => DspTime - startDsp;
        public double SongTime => AudioTime - offset;

        public RhythmClock(AudioSource source, AudioClip clip, float offsetSeconds, double leadSeconds = 0.2)
        {
            if (source == null || clip == null) throw new ArgumentNullException(source == null ? nameof(source) : nameof(clip));
            this.source = source; offset = offsetSeconds;
            source.clip = clip; source.loop = false; source.playOnAwake = false;
            startDsp = AudioSettings.dspTime + Math.Max(0.05, leadSeconds);
            source.PlayScheduled(startDsp);
        }

        /// <summary>按 BPM 计算当前拍号；音乐开始前显示第 0 拍。</summary>
        public int Beat(float bpm) => bpm > 0f && SongTime >= 0 ? 1 + (int)Math.Floor(SongTime * bpm / 60.0) : 0;

        /// <summary>从不等间隔的重拍表中，选择不晚于默认预告时间的最近重拍。</summary>
        public static double PreviewStrongBeat(double hitTime, double leadTime, float[] strongBeatTimes)
        {
            if (strongBeatTimes == null || strongBeatTimes.Length == 0) return double.PositiveInfinity;
            double desired = Math.Max(0d, hitTime - leadTime);
            double result = strongBeatTimes[0];
            foreach (float beat in strongBeatTimes)
            {
                if (beat > desired + .000001d) break;
                result = beat;
            }
            return result;
        }

        /// <summary>路径切换后查找下一个标记重拍；20 毫秒容差覆盖接近拍点的帧边界。</summary>
        public static double NextStrongBeat(double songTime, float[] strongBeatTimes)
        {
            if (strongBeatTimes != null)
                foreach (float beat in strongBeatTimes)
                    if (beat >= songTime - .02d) return beat;
            return double.PositiveInfinity;
        }
        public void Stop() { source.Stop(); }
    }
}
