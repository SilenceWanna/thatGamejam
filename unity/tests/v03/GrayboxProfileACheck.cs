using System;
using System.Reflection;
using MEJA.AudioLab;
using MEJA.V03;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

/// <summary>把确定的立体声数据送入正式采样路径，逐次比对实验场景的全部 32 段。</summary>
public static class GrayboxProfileACheck
{
    private const BindingFlags PrivateInstance = BindingFlags.Instance | BindingFlags.NonPublic;

    public static void Run()
    {
        try
        {
            Debug.Log(MEJA.Editor.AudioLabValidation.Validate());
            AudioClip glass = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/MEJA/Audio/GlassAmbience.wav");
            CheckClip(glass, 30, 6);
            CheckClip(Resources.Load<GrayboxConfig>("V03/GrayboxConfig").runMusic, 0, 6);
            Debug.Log("MEJA_V03_PROFILE_A_VERIFIED");
            EditorApplication.Exit(0);
        }
        catch (Exception error)
        {
            Debug.LogException(error);
            EditorApplication.Exit(1);
        }
    }

    private static void CheckClip(AudioClip clip, int offset, int seconds)
    {
        int rate = clip.frequency, channels = clip.channels;
        var samples = new float[seconds * rate * channels];
        if (!clip.GetData(samples, offset * rate)) throw new Exception("无法读取 " + clip.name);
        var mono = new float[seconds * rate];
        for (int i = 0; i < mono.Length; i++)
        {
            float sum = 0;
            for (int c = 0; c < channels; c++) sum += samples[i * channels + c];
            mono[i] = sum / channels;
        }

        // 不启用音源，排除设备输出和编辑器帧率影响，仍使用正式的音频回调和主线程算法。
        var owner = new GameObject("方案 A 采样回放检查");
        owner.SetActive(false);
        try
        {
            var reference = new LabSpectrum(mono, rate, false);
            var live = SpectrumAnalyzer.ForSpectrumCurve(owner.AddComponent<AudioSource>());
            var capture = owner.GetComponent<SpectrumCapture>();
            var write = (Action<float[],int>)Delegate.CreateDelegate(typeof(Action<float[],int>), capture,
                typeof(SpectrumCapture).GetMethod("OnAudioFilterRead", PrivateInstance));
            var read = (Action<int>)Delegate.CreateDelegate(typeof(Action<int>), live,
                typeof(SpectrumAnalyzer).GetMethod("ReadAvailable", PrivateInstance));
            read(rate);
            int cursor = 0, frame = 0;
            float maxError = 0;
            // 长短交错的音频块反复跨过 FFT 步长、33 ms 刷新点和环形缓存末端。
            int[] sizes = { 257, 1024, 512, 111 };
            while (cursor < mono.Length)
            {
                int n = Math.Min(sizes[frame % sizes.Length], mono.Length - cursor);
                var block = new float[n * channels];
                Array.Copy(samples, cursor * channels, block, 0, block.Length);
                write(block, channels);
                for (int i = 0; i < block.Length; i++)
                    if (block[i] != samples[cursor * channels + i]) throw new Exception("分析修改了输出音频");
                cursor += n;
                read(rate);
                reference.AdvanceTo(cursor);
                for (int band = 0; band < 32; band++)
                {
                    float error = Math.Abs(live.Bands[band] - reference.Bands.Heights[band]);
                    if (!(error < .00001f)) throw new Exception($"样本 {cursor} 频段 {band} 误差 {error}");
                    maxError = Math.Max(maxError, error);
                }
                frame++;
            }

            long position = capture.Samples;
            live.Update(0);
            write(new float[512 * channels], channels);
            if (capture.Samples != position) throw new Exception("暂停时仍在采样");
            live.Update(.016f);
            // 预先填满有声数据，切换后首窗不应带入旧设备的尾部。
            var loud = new float[4096];
            for (int i = 0; i < loud.Length; i++) loud[i] = (float)Math.Sin(2 * Math.PI * i / 48);
            write(loud, 1);
            read(22050);
            write(new float[1500], 2);
            read(22050);
            foreach (float h in live.Bands)
                if (h != 0) throw new Exception("切换采样率后仍残留旧声音");
            live.Stop();
            Debug.Log($"PROFILE_A_MATCH {clip.name} {rate}Hz {frame * 32} comparisons maxError={maxError}");
        }
        finally { Object.DestroyImmediate(owner); }
    }
}
