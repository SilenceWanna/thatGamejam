using System;

namespace MEJA.AudioLab
{
    /// <summary>跟随素材播放位置的窄带分析。主线程按 512 个采样点补齐完整窗，显示端只在约 30 Hz 时取最新一帧。</summary>
    public sealed class LabSpectrum
    {
        private readonly HannSpectrum fft = new HannSpectrum();
        private readonly float[] mono;
        private readonly bool loop;
        private readonly int rate;
        private long nextHop = HannSpectrum.Hop;
        private long refreshIndex = 1;
        private long lastSample;

        public ProfileABands Bands { get; }
        public float[] Bins => fft.Magnitudes;
        public int PeakBin { get; private set; }
        public float Record { get; private set; }
        public int RecordBin { get; private set; }
        public double RecordTime { get; private set; }
        public int Frames { get; private set; }
        public int LowBin { get; private set; }
        public int HighBin { get; private set; }

        public LabSpectrum(float[] samples, int sampleRate, bool loopSignal)
        {
            mono = samples;
            rate = sampleRate;
            loop = loopSignal;
            Bands = new ProfileABands(sampleRate);
        }

        /// <summary>每个窗口仅算一次。让刷新落在当前采样位置之前，避免卡顿时跳过玻璃音的短峰。</summary>
        public void AdvanceTo(long samplePosition)
        {
            if (samplePosition <= lastSample) return;
            lastSample = samplePosition;
            while (true)
            {
                long displayAt = refreshIndex * ProfileABands.RefreshMs * rate / 1000;
                if (Math.Min(nextHop, displayAt) > samplePosition) break;
                if (nextHop <= displayAt)
                {
                    MeasureWindow();
                    nextHop += HannSpectrum.Hop;
                }
                else
                {
                    // 采样位置只决定选哪一窗，平滑始终按 Max 的 33 ms 模拟时钟推进。
                    Bands.Advance(Bins, ProfileABands.RefreshMs);
                    refreshIndex++;
                }
            }
        }

        /// <summary>停止时清空当前值，历史最高和时间保留，预览逐步落下。</summary>
        public void Silence(double elapsedMs)
        {
            Array.Clear(Bins, 0, Bins.Length);
            Bands.Advance(null, elapsedMs);
        }

        private void MeasureWindow()
        {
            fft.Measure(mono, nextHop, loop);
            Frames++;
            int best = 0;
            for (int i = 1; i < Bins.Length; i++)
                if (Bins[i] > Bins[best]) best = i;
            PeakBin = best;
            if (Bins[best] > Record)
            {
                Record = Bins[best];
                RecordBin = best;
                // 保持与离线复算一致，标记最强窗的起点（不是听到声音的设备时间）。
                RecordTime = Math.Max(0, nextHop - HannSpectrum.Size) / (double)rate;
            }
            if (!loop) return;
            LowBin = FindTone(Bins, 1000, rate);
            HighBin = FindTone(Bins, 8000, rate);
        }

        /// <summary>在各测试频率附近找局部峰，供素材 FFT 与设备原生 FFT 分别定位。</summary>
        public static int FindTone(float[] values, int hz, int sampleRate)
        {
            int center = (int)Math.Round(2.0 * values.Length * hz / sampleRate);
            int best = Math.Clamp(center - 2, 0, values.Length - 1);
            for (int i = best + 1; i <= Math.Min(center + 2, values.Length - 1); i++)
                if (values[i] > values[best]) best = i;
            return best;
        }
    }
}
