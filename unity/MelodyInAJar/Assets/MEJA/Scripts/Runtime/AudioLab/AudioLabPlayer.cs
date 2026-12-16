using System;
using MEJA.V03;
using UnityEngine;

namespace MEJA.AudioLab
{
    /// <summary>仅由实验场景创建。实际播放和分析读取同一份素材，监听开关只控制声音输出。</summary>
    public sealed class AudioLabPlayer : MonoBehaviour
    {
        [SerializeField] private AudioClip glassAmbience;
        private readonly LabSignal[] inputs = new LabSignal[3];
        private readonly float[] nativeSpectrum = new float[HannSpectrum.BinCount];
        private AudioSource source;
        private LabPanel panel;
        private LabSignal signal;
        private int lastCursor;
        private long playedSamples;
        private double nextDraw, lastUpdate;
        private const double FadeDuration = 1.6;
        private double fadeUntil;

        public LabSpectrum Spectrum { get; private set; }
        public LabInput Selected => signal.Input;
        public bool Playing { get; private set; }
        public bool Completed { get; private set; }
        public bool Monitoring => !source.mute;
        public double Seconds => playedSamples / (double)LabSignal.TestRate;

        private void Start()
        {
            var cameraObject = new GameObject("实验摄像机", typeof(Camera), typeof(AudioListener));
            cameraObject.transform.SetParent(transform, false);
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color32(13, 23, 32, 255);
            camera.cullingMask = 0;
            camera.orthographic = true;

            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0;
            source.mute = true;
            var ui = gameObject.AddComponent<GrayboxUi>();
            ui.Initialize();
            try
            {
                inputs[0] = LabSignal.DualTone(false);
                inputs[1] = LabSignal.DualTone(true);
                inputs[2] = LabSignal.Glass(glassAmbience);
            }
            catch (Exception error)
            {
                ui.Label("素材错误", error.Message, 0, 0, 1120, 80);
                Debug.LogException(error);
                enabled = false;
                return;
            }
            panel = new LabPanel(ui, this);
            panel.SetMonitor(false);
            Play(LabInput.SoftTone);
        }

        /// <summary>从零开始一次实验，同时清除上一个输入的峰值记录、平滑历史和播放进度。</summary>
        public void Play(LabInput input)
        {
            source.Stop();
            signal = inputs[(int)input];
            Spectrum = new LabSpectrum(signal.Mono, LabSignal.TestRate, signal.Loop);
            lastCursor = 0;
            playedSamples = 0;
            source.clip = signal.Clip;
            source.loop = signal.Loop;
            source.Play();
            Playing = true;
            Completed = false;
            nextDraw = lastUpdate = Time.unscaledTimeAsDouble;
            panel.Select(input);
            panel.Present(this, NativeReading());
        }

        /// <summary>重播时沿用当前音源和监听选择。</summary>
        public void Replay() => Play(Selected);

        /// <summary>主动停播只保留已播放部分的读数，不提前扫描后面的音频。</summary>
        public void Stop()
        {
            if (!Playing) return;
            FollowPlayhead();
            Finish(false);
        }

        /// <summary>不更改音量、工程音频设置与 WAV。测试音默认不外放。</summary>
        public void ToggleMonitor()
        {
            source.mute = !source.mute;
            panel.SetMonitor(Monitoring);
            panel.Present(this, NativeReading());
        }

        private void Update()
        {
            double now = Time.unscaledTimeAsDouble;
            if (Playing)
            {
                if (!source.isPlaying)
                {
                    if (AudioListener.pause) return;
                    if (!signal.Loop)
                    {
                        // 自然结束时 Unity 播放头会回零，补齐最后一个更新周期内的采样。
                        playedSamples = signal.Mono.Length;
                        Spectrum.AdvanceTo(playedSamples);
                    }
                    Finish(!signal.Loop);
                    return;
                }
                FollowPlayhead();
            }
            else if (fadeUntil == 0) return;
            else
            {
                Spectrum.Silence((now - lastUpdate) * 1000);
                if (now >= fadeUntil)
                {
                    fadeUntil = 0;
                    Array.Clear(Spectrum.Bands.Heights, 0, ProfileABands.Count);
                    nextDraw = now;
                }
            }
            lastUpdate = now;
            if (now < nextDraw) return;
            nextDraw += ProfileABands.RefreshMs * .001;
            if (nextDraw < now) nextDraw = now + ProfileABands.RefreshMs * .001;
            panel.Present(this, NativeReading());
        }

        // 以素材样本为时钟。忽略 Unity 在一次性片段末尾报告的回零，循环信号则跨越边界累计。
        private void FollowPlayhead()
        {
            int cursor = source.timeSamples;
            int delta = cursor - lastCursor;
            if (delta < 0 && !signal.Loop) return;
            if (delta < 0) delta += signal.Mono.Length;
            playedSamples += delta;
            lastCursor = cursor;
            Spectrum.AdvanceTo(playedSamples);
        }

        private void Finish(bool completed)
        {
            source.Stop();
            Playing = false;
            Completed = completed;
            nextDraw = lastUpdate = Time.unscaledTimeAsDouble;
            fadeUntil = lastUpdate + FadeDuration;
            Spectrum.Silence(0);
            panel.Present(this, NativeReading());
        }

        /// <summary>旁路测量设备输出的声道 0。原生 FFT 振幅标尺不同，界面只核对峰位。</summary>
        private string NativeReading()
        {
            if (!Playing) return "保留本轮读数，重新播放可清零";
            if (!Monitoring) return "静音分析中    ·    打开监听可核对 Unity 原生峰位";
            source.GetSpectrumData(nativeSpectrum, 0, FFTWindow.Hanning);
            int hz = AudioSettings.outputSampleRate;
            if (hz <= 0) return "等待音频设备";
            if (signal.Loop)
            {
                int first = LabSpectrum.FindTone(nativeSpectrum, 1000, hz);
                int second = LabSpectrum.FindTone(nativeSpectrum, 8000, hz);
                if (Mathf.Min(nativeSpectrum[first], nativeSpectrum[second]) < .0001f)
                    return "等待原生频谱";
                return $"Unity 原生双峰    Bin {first}   /   Bin {second}    ·    按设备采样率定位";
            }
            int best = 1;
            for (int k = 2; k < nativeSpectrum.Length; k++)
                if (nativeSpectrum[k] > nativeSpectrum[best]) best = k;
            if (nativeSpectrum[best] < .0001f) return "等待原生频谱";
            return $"Unity 原生左声道    Bin {best}   /   {best * hz / (double)HannSpectrum.Size:0} Hz";
        }

        private void OnDestroy()
        {
            if (source != null) source.Stop();
            foreach (var item in inputs)
                if (item != null && item.Clip != null) Destroy(item.Clip);
        }
    }
}
