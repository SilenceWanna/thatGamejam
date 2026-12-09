using UnityEngine;

namespace MEJA.V03
{
    /// <summary>将当前音源的 FFT 频谱合并成对数分布的频段，并随时间平滑。</summary>
    public sealed class SpectrumAnalyzer
    {
        public const int BandCount = 32;
        private readonly AudioSource[] sources;
        private readonly float[] samples = new float[1024];
        private readonly float[] bands = new float[BandCount];
        private readonly float[] targets = new float[BandCount];
        private readonly bool listenerMix;
        private readonly bool allowOverrange;
        public float[] Bands => bands;

        public SpectrumAnalyzer(params AudioSource[] audioSources) { sources = audioSources; }
        private SpectrumAnalyzer(bool useListenerMix) { listenerMix=useListenerMix; }
        private SpectrumAnalyzer(AudioSource source, bool retainOverrange)
        { sources=new[] { source }; allowOverrange=retainOverrange; }

        /// <summary>自由演奏读取最终混音，使音量、静音和音色滤波都反映在频谱中。</summary>
        public static SpectrumAnalyzer ForListenerMix() => new SpectrumAnalyzer(true);

        /// <summary>跑图保留超过 1 的频谱强度，避免强音被截成相同高度。</summary>
        public static SpectrumAnalyzer ForSpectrumCurve(AudioSource source) => new SpectrumAnalyzer(source,true);

        /// <summary>读取正在播放的各声部；结果只供显示，永不修改碰撞地形。</summary>
        public void Update(float deltaTime)
        {
            System.Array.Clear(targets,0,targets.Length);
            if (listenerMix)
            {
                AudioListener.GetSpectrumData(samples,0,FFTWindow.BlackmanHarris);
                Accumulate(1f);
            }
            else if (sources != null)
            foreach (AudioSource source in sources)
            {
                if (source == null || !source.isPlaying || source.mute || source.volume<=0f) continue;
                source.GetSpectrumData(samples,0,FFTWindow.BlackmanHarris);
                Accumulate(source.volume);
            }
            float blend = 1f - Mathf.Exp(-Mathf.Max(0f,deltaTime) * 9f);
            for (int i = 0; i < bands.Length; i++)
            {
                float target=allowOverrange ? targets[i] : Mathf.Clamp01(targets[i]);
                bands[i]=Mathf.Lerp(bands[i],target,blend);
            }
        }

        private void Accumulate(float volume)
        {
            float nyquist = AudioSettings.outputSampleRate * .5f;
            if(nyquist<=0f) return;
            for (int band = 0; band < BandCount; band++)
            {
                float lowHz = 30f * Mathf.Pow(Mathf.Max(31f,nyquist) / 30f,(float)band / BandCount);
                float highHz = 30f * Mathf.Pow(Mathf.Max(31f,nyquist) / 30f,(float)(band+1) / BandCount);
                int first = Mathf.Clamp(Mathf.FloorToInt(lowHz / nyquist * samples.Length),0,samples.Length-1);
                int last = Mathf.Clamp(Mathf.CeilToInt(highHz / nyquist * samples.Length),first+1,samples.Length);
                float peak = 0f;
                for (int i = first; i < last; i++) peak = Mathf.Max(peak,samples[i]);
                float strength=Mathf.Sqrt(peak * volume) * 5f;
                targets[band] += allowOverrange ? strength : Mathf.Clamp01(strength);
            }
        }
    }
}
