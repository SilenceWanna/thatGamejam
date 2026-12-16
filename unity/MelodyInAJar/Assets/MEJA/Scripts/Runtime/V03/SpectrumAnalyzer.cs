using System;
using MEJA.AudioLab;
using UnityEngine;

namespace MEJA.V03
{
    /// <summary>
    /// 正式游戏与 Audio Lab 共用同一套 Hann 变换和方案 A 的高度计算。
    /// 跑图只观察音乐，自由演奏观察静音、独奏和滤波处理后的混音。
    /// </summary>
    public sealed class SpectrumAnalyzer
    {
        public const int BandCount = ProfileABands.Count;
        private const int MaxCatchUpTicks = 6;
        private readonly SpectrumCapture capture;
        private readonly HannSpectrum fft = new HannSpectrum();
        private readonly float[] window = new float[HannSpectrum.Size];
        private ProfileABands profile;
        private int sampleRate;
        private long origin;
        private long lastTick;
        private long tickSize;
        private int catchUpLimit;
        public float[] Bands => profile.Heights;

        private SpectrumAnalyzer(GameObject owner)
        {
            if (!owner.TryGetComponent(out SpectrumCapture input))
                input = owner.AddComponent<SpectrumCapture>();
            capture = input;
            ResetClock(AudioSettings.outputSampleRate);
        }

        /// <summary>仅绑定当前场景的监听器，离开演奏台时采样缓存随场景释放。</summary>
        public static SpectrumAnalyzer ForListenerMix()
        {
            var listener = UnityEngine.Object.FindAnyObjectByType<AudioListener>();
            if (listener == null) throw new InvalidOperationException("自由演奏场景缺少 AudioListener。");
            return new SpectrumAnalyzer(listener.gameObject);
        }

        /// <summary>跑图的 BGM 和判定时钟照常运行，切到地下时沿用同一条频谱。</summary>
        public static SpectrumAnalyzer ForSpectrumCurve(AudioSource music) => new SpectrumAnalyzer(music.gameObject);

        /// <summary>更换输出设备后重新计算频段边界，不将旧采样率的声音拼进新窗口。</summary>
        private void ResetClock(int rate)
        {
            sampleRate = rate;
            origin = capture.Samples;
            lastTick = 0;
            profile = new ProfileABands(rate > 0 ? rate : 48000);
            if (rate <= 0) return;
            // 时间用千分之一个采样间隔表示，避免 44.1 kHz 下累积取整误差。
            tickSize = (long)ProfileABands.RefreshMs * rate;
            int history = SpectrumCapture.Capacity - HannSpectrum.Size - HannSpectrum.Hop;
            catchUpLimit = Math.Clamp((int)(history * 1000L / tickSize), 1, MaxCatchUpTicks);
        }

        /// <summary>
        /// 以混音帧数为时钟，每 33 ms 选取最近完成的 512 点步长窗口。
        /// 只计算方案 A 会用到的窗。帧率较低时补算显示帧，长时间卡顿后跳过过期音频。
        /// </summary>
        public void Update(float deltaTime)
        {
            bool paused = AudioListener.pause || deltaTime <= 0;
            capture.Suspended = paused;
            if (paused) return;
            ReadAvailable(AudioSettings.outputSampleRate);
        }

        /// <summary>结算后不再采集音乐，避免停留在结算页时继续处理静音。</summary>
        public void Stop()
        {
            capture.Suspended = true;
            Array.Clear(Bands, 0, BandCount);
        }

        private void ReadAvailable(int rate)
        {
            if (rate != sampleRate) ResetClock(rate);
            if (rate <= 0) return;

            long elapsed = capture.Samples - origin;
            // 取满足 floor(tick × 每帧采样数) ≤ elapsed 的最大序号，与实验页的取整方向一致。
            long latestTick = ((elapsed + 1) * 1000 - 1) / tickSize;
            // 高采样率下只回补缓存还能容纳的整窗。
            if (latestTick - lastTick > catchUpLimit)
            {
                long skipped = latestTick - lastTick - catchUpLimit;
                profile.Advance(null, skipped * (double)ProfileABands.RefreshMs);
                lastTick += skipped;
            }

            while (lastTick < latestTick)
            {
                long at = (lastTick + 1) * tickSize / 1000;
                long end = at / HannSpectrum.Hop * HannSpectrum.Hop;
                if (!capture.TryCopyWindow(origin, origin + end, window)) break;
                fft.Measure(window, window.Length, false);
                profile.Advance(fft.Magnitudes, ProfileABands.RefreshMs);
                lastTick++;
            }
        }
    }
}
