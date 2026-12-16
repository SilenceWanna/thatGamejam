using System;

namespace MEJA.AudioLab
{
    /// <summary>
    /// 与 Max 的 pfft~ 2048 4 对齐。仅处理单声道 PCM，不依赖 Unity 的混音采样率或监听音量。
    /// 预计算窗、蝶形旋转系数和位逆序表，分析过程中复用数组。
    /// </summary>
    public sealed class HannSpectrum
    {
        public const int Size = 2048;
        public const int Hop = Size / 4;
        public const int BinCount = Size / 2;
        private readonly double[] window = new double[Size];
        private readonly int[] reversed = new int[Size];
        private readonly double[] real = new double[Size];
        private readonly double[] imaginary = new double[Size];
        private readonly double[] cos = new double[BinCount];
        private readonly double[] sin = new double[BinCount];

        public float[] Magnitudes { get; } = new float[BinCount];

        public HannSpectrum()
        {
            for (int i = 0; i < Size; i++)
            {
                double angle = 2.0 * Math.PI * i / Size;
                window[i] = 0.5 - 0.5 * Math.Cos(angle);
                reversed[i] = (reversed[i >> 1] >> 1) | ((i & 1) * BinCount);
                if (i >= BinCount) continue;
                cos[i] = Math.Cos(angle);
                sin[i] = -Math.Sin(angle);
            }
        }

        /// <summary>读取以 endSample 为右开边界的窗口。双音循环接续，有限片段的边界补零。</summary>
        public void Measure(float[] mono, long endSample, bool loop)
        {
            int sample = (int)(loop ? (endSample - Size) % mono.Length : endSample - Size);
            if (loop && sample < 0) sample += mono.Length;
            for (int i = 0; i < Size; i++, sample++)
            {
                if (loop && sample == mono.Length) sample = 0;
                int j = reversed[i];
                real[j] = (uint)sample < (uint)mono.Length ? mono[sample] * window[i] : 0.0;
                imaginary[j] = 0.0;
            }

            // 每一级将两组短频谱合成一组长度翻倍的频谱。
            for (int width = 2; width <= Size; width *= 2)
            {
                int half = width / 2;
                int stride = Size / width;
                for (int start = 0; start < Size; start += width)
                for (int k = 0; k < half; k++)
                {
                    int a = start + k, b = a + half, phase = k * stride;
                    double x = cos[phase] * real[b] - sin[phase] * imaginary[b];
                    double y = sin[phase] * real[b] + cos[phase] * imaginary[b];
                    real[b] = real[a] - x;
                    imaginary[b] = imaginary[a] - y;
                    real[a] += x;
                    imaginary[a] += y;
                }
            }

            // 保留 Max 原始振幅，不在 FFT 内归一化，也不输出 Nyquist 端点。
            for (int i = 0; i < BinCount; i++)
                Magnitudes[i] = (float)Math.Sqrt(real[i] * real[i] + imaginary[i] * imaginary[i]);
        }
    }
}
