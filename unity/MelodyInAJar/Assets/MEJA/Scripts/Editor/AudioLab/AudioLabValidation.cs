using System;
using System.Text;
using MEJA.AudioLab;
using UnityEditor;
using UnityEngine;

namespace MEJA.Editor
{
    /// <summary>直接验证工程导入的音频。无需打开场景、启动 DSP 或外放测试音。</summary>
    public static class AudioLabValidation
    {
        private const string GlassPath = "Assets/MEJA/Audio/GlassAmbience.wav";
        private const string MenuPath = "MEJA/Audio Lab/验证方案 A 读数";

        [MenuItem(MenuPath)]
        public static void RunFromMenu()
        {
            try
            {
                string report = Validate();
                Debug.Log(report);
                EditorUtility.DisplayDialog("方案 A 验证通过", report, "确定");
            }
            catch (Exception error)
            {
                Debug.LogException(error);
                EditorUtility.DisplayDialog("方案 A 验证未通过", error.Message, "确定");
            }
        }

        [MenuItem(MenuPath, true)]
        private static bool CanValidate() => !EditorApplication.isPlayingOrWillChangePlaymode;

        /// <summary>批处理也可调用。校验失败时指出具体偏离参考的读数。</summary>
        public static string Validate()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(AudioLabMenu.ScenePath) == null ||
                Array.IndexOf(AssetDatabase.GetDependencies(AudioLabMenu.ScenePath), GlassPath) < 0)
                throw new InvalidOperationException("请检查 AudioLab 场景及其 Glass Ambience 引用。");

            var report = new StringBuilder();
            CheckTone(false, 22.56, 22.01, report);
            CheckTone(true, 45.12, 44.01, report);
            CheckGlass(AssetDatabase.LoadAssetAtPath<AudioClip>(GlassPath), report);
            return report.ToString();
        }

        // 两档振幅均与 Max 双频检查页的实测读数比对，覆盖循环边界。
        private static void CheckTone(bool loud, double low, double high, StringBuilder report)
        {
            LabSignal tone = LabSignal.DualTone(loud);
            try
            {
                var spectrum = new LabSpectrum(tone.Mono, LabSignal.TestRate, tone.Loop);
                spectrum.AdvanceTo(tone.Mono.Length + HannSpectrum.Hop);
                Expect("1 kHz 峰位", spectrum.LowBin, 46, 0);
                Expect("8 kHz 峰位", spectrum.HighBin, 372, 0);
                Expect("1 kHz 振幅", spectrum.Bins[46], low, .01);
                Expect("8 kHz 振幅", spectrum.Bins[372], high, .01);
                string gain = loud ? "0.10" : "0.05";
                report.AppendLine($"双频 {gain}    46 / {spectrum.Bins[46]:F2}    372 / {spectrum.Bins[372]:F2}");
            }
            finally { UnityEngine.Object.DestroyImmediate(tone.Clip); }
        }

        // 32 段参考值来自 Max 的 meja_compare.js，固定每 33 ms 取最近完成的一窗。
        private static void CheckGlass(AudioClip clip, StringBuilder report)
        {
            LabSignal glass = LabSignal.Glass(clip);
            try
            {
                var spectrum = new LabSpectrum(glass.Mono, LabSignal.TestRate, glass.Loop);
                float[] heights = spectrum.Bands.Heights;
                Expect("频段数量", heights.Length, 32, 0);
                spectrum.AdvanceTo(33L * LabSignal.TestRate / 1000);
                Expect("33 ms 第 10 段", heights[9], .402193, .002);
                spectrum.AdvanceTo(2772L * LabSignal.TestRate / 1000);
                Expect("2772 ms 第 19 段", heights[18], .447895, .002);
                spectrum.AdvanceTo(2970L * LabSignal.TestRate / 1000);
                Expect("2970 ms 第 19 段", heights[18], .610204, .002);
                spectrum.AdvanceTo(glass.Mono.Length);
                Expect("分析窗数", spectrum.Frames, 516, 0);
                Expect("玻璃音峰位", spectrum.RecordBin, 95, 0);
                Expect("玻璃音最大振幅", spectrum.Record, 39.673, .02);
                Expect("最强窗起点（秒）", spectrum.RecordTime, 2.740, .001);
                Expect("结束前第 3 段", heights[2], .630860, .002);
                spectrum.Silence(180);
                Expect("停音 180 ms 后第 3 段", heights[2], .630860 / Math.E, .002);
                report.AppendLine($"玻璃音    95 / {spectrum.Record:F2}    窗起点 {spectrum.RecordTime:F3} 秒");
                report.Append("已检查 516 个分析窗的最高值、频段采样点和停音回落。");
            }
            finally { UnityEngine.Object.DestroyImmediate(glass.Clip); }
        }

        private static void Expect(string label, double actual, double expected, double tolerance)
        {
            if (!(Math.Abs(actual - expected) <= tolerance))
                throw new InvalidOperationException($"{label} 应为 {expected}，实际为 {actual}，允许误差 {tolerance}。");
        }
    }
}
