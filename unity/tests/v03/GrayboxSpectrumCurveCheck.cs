using System;
using System.Collections.Generic;
using System.Reflection;
using MEJA.V03;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// 在隔离工程中验证曲线的频谱输入、插值、固定坐标与地下切换。
[InitializeOnLoad]
public static class GrayboxSpectrumCurveCheck
{
    private const string Active = "MEJA.GrayboxSpectrumCurveCheck";
    private static int step;
    private static double deadline, started;
    private static SpectrumCurve visual;
    private static SpectrumAnalyzer analyzer;
    private static AudioSource source;
    private static LineRenderer[] lines;
    private static Vector2[] axis;
    private static RhythmLevel level;

    static GrayboxSpectrumCurveCheck() { EditorApplication.update += Tick; }

    public static void Run()
    {
        MEJA.Editor.GrayboxBuildRegistration.EnsureRegistered();
        SessionState.SetBool(Active, true);
        EditorSceneManager.OpenScene("Assets/MEJA/Scenes/SCN_MEJA_v03_Graybox.unity");
        EditorApplication.isPlaying = true;
    }

    private static void Tick()
    {
        if (!SessionState.GetBool(Active, false) || !EditorApplication.isPlaying) return;
        try
        {
            if (deadline == 0) deadline = EditorApplication.timeSinceStartup + 35;
            if (EditorApplication.timeSinceStartup > deadline) throw new Exception("频谱曲线测试超时，步骤 " + step);
            Application.runInBackground = true;
            var boot = UnityEngine.Object.FindAnyObjectByType<GrayboxBootstrap>();
            if (boot == null) return;
            boot.SendMessage("OnApplicationFocus", true);
            AudioListener.pause = false;
            Time.timeScale = 1;

            if (step == 0)
            {
                if (GameObject.Find("基础练习") == null) return;
                ModeProgress.DebugUnlock();
                GameFlow.OpenRhythm();
                step = 1;
                return;
            }
            if (step == 1)
            {
                level = UnityEngine.Object.FindAnyObjectByType<RhythmLevel>();
                if (level == null) return;
                var config = Resources.Load<GrayboxConfig>("V03/GrayboxConfig");
                var terrain = Field<TerrainProfile>(level, "terrain");
                if (terrain == null) return;
                if (Math.Abs(config.nodeLeadSeconds - 3f) > .001f) throw new Exception("节点提前时间不正确");
                foreach (var point in terrain.SurfacePoints)
                    if (Math.Abs(point.y - terrain.SurfacePoints[0].y) > .001f) throw new Exception("地面中轴不水平");
                foreach (var point in terrain.UndergroundPoints)
                    if (Math.Abs(point.y - terrain.UndergroundPoints[0].y) > .001f) throw new Exception("地下中轴不水平");
                var parent = new GameObject("频谱曲线测试");
                source = parent.AddComponent<AudioSource>();
                var clip = AudioClip.Create("测试双音", 44100 * 4, 1, 44100, false);
                var samples = new float[44100 * 4];
                for (int i = 0; i < samples.Length; i++)
                    samples[i] = .2f * (Mathf.Sin(2f * Mathf.PI * 200f * i / 44100f) + Mathf.Sin(2f * Mathf.PI * 5000f * i / 44100f));
                clip.SetData(samples, 0);
                source.clip = clip;
                source.loop = true;
                source.Play();
                analyzer = SpectrumAnalyzer.ForSpectrumCurve(source);
                visual = new SpectrumCurve(parent.transform, config.lineMaterial);
                lines = parent.GetComponentsInChildren<LineRenderer>();
                axis = new[] { new Vector2(0, 0), new Vector2(16, 0) };
                if (lines.Length != 2) throw new Exception("需要上下两条镜像曲线");
                started = EditorApplication.timeSinceStartup;
                step = 2;
                return;
            }
            if (step == 2)
            {
                analyzer.Update(Time.deltaTime);
                visual.Draw(axis, analyzer.Bands, 1, 2.4f);
                if (EditorApplication.timeSinceStartup - started < 1.5) return;
                int low = BandForTone(200), high = BandForTone(5000);
                foreach (float value in analyzer.Bands)
                    if (!(value >= 0 && value <= 1)) throw new Exception("方案 A 高度超出 0–1");
                if (analyzer.Bands[low] < .82f || analyzer.Bands[high] < .82f)
                    throw new Exception($"双频未落入对应频段，低频 {low}/{analyzer.Bands[low]} 高频 {high}/{analyzer.Bands[high]}");
                int intervals = (lines[0].positionCount - 1) / (SpectrumAnalyzer.BandCount - 1);
                if (intervals < 4) throw new Exception("曲线插值不足");
                Vector3 top = lines[0].GetPosition(low * intervals), bottom = lines[1].GetPosition(low * intervals);
                if (top.y < .05f || Math.Abs(top.y + bottom.y) > .001f) throw new Exception("曲线没有相对中轴镜像");
                var displayConfig = Resources.Load<GrayboxConfig>("V03/GrayboxConfig");
                visual.Draw(axis, analyzer.Bands, displayConfig.spectrumGain, displayConfig.spectrumHeight);
                if (lines[0].GetPosition(low * intervals).y <= top.y * 1.1f)
                    throw new Exception("配置调整后曲线振幅未明显增大");
                if (lines[0].GetPosition(high * intervals).y < .05f) throw new Exception("高频没有对应曲线");
                if (Math.Abs(lines[0].GetPosition(0).x) > .001f || Math.Abs(lines[0].GetPosition(lines[0].positionCount - 1).x - 16) > .001f)
                    throw new Exception("频谱未固定在路径起点和终点");
                var strongBands = new float[SpectrumAnalyzer.BandCount];
                strongBands[10] = .8f;
                strongBands[11] = 1f;
                strongBands[12] = .8f;
                visual.Draw(axis, strongBands, displayConfig.spectrumGain, displayConfig.spectrumHeight);
                for (int b = 0; b < strongBands.Length; b++)
                {
                    float peak = lines[0].GetPosition(b * intervals).y;
                    if (Math.Abs(peak - strongBands[b] * displayConfig.spectrumHeight) > .001f)
                        throw new Exception("频段高度偏离方案 A");
                    if (b == 0) continue;
                    for (int j = 1; j < intervals; j++)
                    {
                        float y = lines[0].GetPosition(b * intervals - j).y / displayConfig.spectrumHeight;
                        if (y < Math.Min(strongBands[b-1], strongBands[b]) - .001f ||
                            y > Math.Max(strongBands[b-1], strongBands[b]) + .001f)
                            throw new Exception("曲线插值产生额外峰谷");
                    }
                }
                var markers = Field<List<LineRenderer>>(level, "markers");
                var clock = Field<RhythmClock>(level, "clock");
                if (clock.SongTime < 1 || clock.SongTime > 3.8 || !markers[1].enabled)
                    throw new Exception("第二个节点未按重拍提前显示，时间 " + clock.SongTime);
                var terrain = Field<TerrainProfile>(level, "terrain");
                var player = Field<Rigidbody2D>(level, "player");
                var switching = Field<WorldSwitchController>(level, "switching");
                var config = Resources.Load<GrayboxConfig>("V03/GrayboxConfig");
                level.SendMessage("LateUpdate");
                float expectedCameraY = terrain.Height(GrayboxArea.Surface, player.position.x) + config.rhythmCameraHeight;
                if (Math.Abs(Camera.main.transform.position.y - expectedCameraY) > .001f)
                    throw new Exception("地面视角未使用配置中的摄像机高度");
                var levelLines = GameObject.Find("音乐频谱曲线（无碰撞）").GetComponentsInChildren<LineRenderer>(true);
                float originalHeight = config.spectrumHeight;
                config.spectrumHeight = 100f;
                level.SendMessage("LateUpdate");
                float safeHeight = Camera.main.orthographicSize - .5f;
                for (int i = 0; i < levelLines[0].positionCount; i++)
                    if (Math.Abs(levelLines[0].GetPosition(i).y - terrain.SurfacePoints[0].y) > safeHeight + .001f)
                        throw new Exception("调大振幅后曲线越过屏幕安全边距");
                config.spectrumHeight = originalHeight;
                level.SendMessage("LateUpdate");
                Vector3 before = levelLines[0].GetPosition(40);
                player.position = new Vector2(config.switchX - 2, terrain.Height(GrayboxArea.Surface, config.switchX - 2) + .03f);
                Physics2D.SyncTransforms();
                level.SendMessage("LateUpdate");
                if ((levelLines[0].GetPosition(40) - before).sqrMagnitude > .000001f)
                    throw new Exception("镜头移动后频谱的世界坐标发生变化");
                player.position = new Vector2(config.switchX, terrain.Height(GrayboxArea.Surface, config.switchX) + .03f);
                Physics2D.SyncTransforms();
                if (!switching.TrySwitch()) throw new Exception("未能启动地形切换");
                level.SendMessage("LateUpdate");
                Vector3 upper = levelLines[0].GetPosition(40), lower = levelLines[1].GetPosition(40);
                if (Math.Abs((upper.y + lower.y) * .5f - terrain.UndergroundPoints[0].y) > .001f)
                    throw new Exception("切换时频谱中轴未随目标碰撞路径同步");
                source.mute = true;
                started = EditorApplication.timeSinceStartup;
                step = 3;
                return;
            }
            if (step == 3)
            {
                analyzer.Update(Time.deltaTime);
                visual.Draw(axis, analyzer.Bands, 1, 2.4f);
                if (EditorApplication.timeSinceStartup - started < 1.5) return;
                for (int i = 0; i < lines[0].positionCount; i++)
                    if (Math.Abs(lines[0].GetPosition(i).y) > .03f || Math.Abs(lines[1].GetPosition(i).y) > .03f)
                        throw new Exception("静音后频谱曲线未回归中轴");
                var terrain = Field<TerrainProfile>(level, "terrain");
                var switching = Field<WorldSwitchController>(level, "switching");
                var config = Resources.Load<GrayboxConfig>("V03/GrayboxConfig");
                if (switching.IsSwitching || switching.Area != GrayboxArea.Underground ||
                    Math.Abs(Camera.main.transform.position.y - (terrain.Height(GrayboxArea.Underground, config.switchX) + config.rhythmCameraHeight)) > .01f)
                    throw new Exception("地面与地下切换后的摄像机高度不一致");
                visual.Clear();
                if (lines[0].enabled || lines[1].enabled) throw new Exception("清除频谱失败");
                Debug.Log("MEJA_V03_SPECTRUM_CURVE_VERIFIED 频谱输入、曲线插值、固定坐标、镜像、地下切换与静音");
                SessionState.SetBool(Active, false);
                EditorApplication.Exit(0);
            }
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            SessionState.SetBool(Active, false);
            EditorApplication.Exit(1);
        }
    }

    private static int BandForTone(double hz)
    {
        double width = AudioSettings.outputSampleRate / 2048.0;
        double center = Math.Round(hz / width) * width;
        return (int)Math.Floor(Math.Log(center / 125) / Math.Log(128) * 32);
    }

    private static T Field<T>(object instance, string name) where T : class =>
        (T)instance.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(instance);
}
