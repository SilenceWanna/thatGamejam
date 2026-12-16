using System;
using UnityEngine;

namespace MEJA.AudioLab
{
    public enum LabInput { SoftTone, LoudTone, Glass }

    /// <summary>监听保留原始声道。分析使用与 Max 相同的双声道均值，互不影响。</summary>
    public sealed class LabSignal
    {
        public const int TestRate = 44100;
        public const int GlassDuration = 6;
        public LabInput Input { get; }
        public float[] Mono { get; }
        public AudioClip Clip { get; }
        public bool Loop => Input != LabInput.Glass;

        private LabSignal(LabInput input, float[] pcm, int channels, int rate)
        {
            Input = input;
            int frames = pcm.Length / channels;
            Clip = AudioClip.Create("Audio Lab " + input, frames, channels, rate, false);
            if (!Clip.SetData(pcm, 0)) throw new InvalidOperationException("无法写入测试音频。");

            if (channels == 1) Mono = pcm;
            else
            {
                Mono = new float[frames];
                for (int i = 0; i < frames; i++)
                    Mono[i] = (pcm[2 * i] + pcm[2 * i + 1]) * .5f;
            }
        }

        /// <summary>1 kHz 和 8 kHz 都在一秒内走完整数个周期，可无缝循环。两档振幅均作用于相加后的信号。</summary>
        public static LabSignal DualTone(bool loud)
        {
            var pcm = new float[TestRate];
            double gain = loud ? .10 : .05;
            for (int i = 0; i < pcm.Length; i++)
            {
                double phase = 2.0 * Math.PI * i / TestRate;
                pcm[i] = (float)(gain * (Math.Cos(1000 * phase) + Math.Cos(8000 * phase)));
            }
            return new LabSignal(loud ? LabInput.LoudTone : LabInput.SoftTone, pcm, 1, TestRate);
        }

        /// <summary>复用工程现有的玻璃氛围音，读取 Max 测试片段所在的 30–36 秒，不复制或归一化素材。</summary>
        public static LabSignal Glass(AudioClip original)
        {
            if (original == null || original.frequency != TestRate || original.channels != 2 ||
                original.samples < 36 * TestRate)
                throw new InvalidOperationException("请绑定 44.1 kHz 双声道 GlassAmbience，时长至少 36 秒。");
            var pcm = new float[TestRate * GlassDuration * original.channels];
            if (!original.GetData(pcm, 30 * TestRate))
                throw new InvalidOperationException("无法读取玻璃音，请检查音频导入设置中的 Decompress On Load。");
            return new LabSignal(LabInput.Glass, pcm, original.channels, TestRate);
        }
    }
}
