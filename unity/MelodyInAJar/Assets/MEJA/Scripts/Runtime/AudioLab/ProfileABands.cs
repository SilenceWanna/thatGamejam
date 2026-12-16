using System;

namespace MEJA.AudioLab
{
    /// <summary>Max 对照页的 A 方案。每个频点只落入一个左闭右开区间。</summary>
    public sealed class ProfileABands
    {
        public const int Count = 32;
        public const int RefreshMs = 33;
        public const float AttackMs = 25f;
        public const float ReleaseMs = 180f;
        private const double MinimumHz = 125.0;
        private const double MaximumHz = 16000.0;
        private const double FloorDb = -72.0;
        private const double CeilingDb = -12.0;
        // 2048 点周期 Hann 窗上，满幅且对准 Bin 中心的正弦波峰值是 N/4。
        private const double Reference = HannSpectrum.Size / 4.0;
        private readonly int[] edges = new int[Count + 1];
        public float[] Heights { get; } = new float[Count];

        public ProfileABands(int sampleRate)
        {
            if (sampleRate <= 0) throw new ArgumentOutOfRangeException(nameof(sampleRate));
            for (int i = 0; i <= Count; i++)
            {
                double hz = MinimumHz * Math.Pow(MaximumHz / MinimumHz, (double)i / Count);
                // 低采样率输出（如部分蓝牙设备）只显示实际可解析的频段，高于 Nyquist 的段为空。
                edges[i] = Math.Min(HannSpectrum.BinCount, (int)Math.Ceiling(hz * HannSpectrum.Size / sampleRate));
            }
        }

        /// <summary>先在频段内取峰值，再转相对分贝、映射高度，最后按实际时长平滑。传入空帧时自然回落。</summary>
        public void Advance(float[] magnitudes, double elapsedMs)
        {
            double up = 1.0 - Math.Exp(-elapsedMs / AttackMs);
            double down = 1.0 - Math.Exp(-elapsedMs / ReleaseMs);
            for (int i = 0; i < Count; i++)
            {
                float peak = 0;
                if (magnitudes != null)
                    for (int k = edges[i]; k < edges[i + 1]; k++)
                        if (magnitudes[k] > peak) peak = magnitudes[k];

                double db = 20.0 * Math.Log10(Math.Max(1e-9, peak / Reference));
                double target = Math.Max(0, Math.Min(1, (db - FloorDb) / (CeilingDb - FloorDb)));
                double blend = target > Heights[i] ? up : down;
                Heights[i] += (float)((target - Heights[i]) * blend);
            }
        }
    }
}
