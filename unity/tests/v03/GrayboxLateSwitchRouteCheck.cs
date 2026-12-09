using System;
using System.Collections.Generic;
using System.Reflection;
using MEJA;
using MEJA.V03;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// 正常完成地面后刻意延迟切换，验证地下重新排程、提示与真实行走判定。
[InitializeOnLoad]
public static class GrayboxLateSwitchRouteCheck
{
    private const string Active = "MEJA.GrayboxLateSwitchRouteCheck";
    private static readonly TestInput Input = new TestInput();
    private static int step;
    private static double deadline;
    private static bool switched, switchRequested, checkedSchedule;
    private static int samplesBeforeSwitch;
    private static bool[] seen;

    static GrayboxLateSwitchRouteCheck() { EditorApplication.update += Tick; }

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
            if (deadline == 0) deadline = EditorApplication.timeSinceStartup + 50;
            if (EditorApplication.timeSinceStartup > deadline) throw new Exception("延迟切换路线测试超时");
            Application.runInBackground = true;
            var boot = UnityEngine.Object.FindAnyObjectByType<GrayboxBootstrap>();
            if (boot == null) return;
            boot.SendMessage("OnApplicationFocus", true);
            AudioListener.pause = false;
            Time.timeScale = 1f;
            GameInput.SetSource(Input);
            if (step == 0)
            {
                if (GameObject.Find("基础练习") == null) return;
                ModeProgress.DebugUnlock();
                GameFlow.OpenRhythm();
                step = 1;
                return;
            }
            var level = UnityEngine.Object.FindAnyObjectByType<RhythmLevel>();
            if (level == null) return;
            var config = Resources.Load<GrayboxConfig>("V03/GrayboxConfig");
            var player = Field<Rigidbody2D>(level, "player");
            var switching = Field<WorldSwitchController>(level, "switching");
            var results = Field<BeatResult[]>(level, "results");
            var markers = Field<List<LineRenderer>>(level, "markers");
            var clock = Field<RhythmClock>(level, "clock");
            var schedule = Field<RhythmCueSchedule>(level, "cueSchedule");
            if (player == null || switching == null || results == null || markers == null || clock == null || schedule == null) return;
            if (step == 1)
            {
                seen = new bool[config.nodes.Length];
                var tooLate = new RhythmCueSchedule(config);
                tooLate.StartUnderground(23d, new BeatResult[config.nodes.Length]);
                if (tooLate.UnscheduledUndergroundCount != 6 || !double.IsInfinity(tooLate.HitTimes[5]))
                    throw new Exception("音乐不足时没有明确标记无法安排的地下节点");
                float oldPreview=config.undergroundMinPreviewSeconds, oldSpacing=config.undergroundMinCueSpacingSeconds, oldBuffer=config.undergroundTravelBufferSeconds;
                try
                {
                    config.undergroundMinPreviewSeconds=2.75f;
                    config.undergroundMinCueSpacingSeconds=1.4f;
                    config.undergroundTravelBufferSeconds=.3f;
                    var custom = new RhythmCueSchedule(config);
                    custom.StartUnderground(13.15d, new BeatResult[config.nodes.Length]);
                    double travel = Math.Abs(config.nodes[6].position.x-config.nodes[5].position.x)/config.moveSpeed+config.undergroundTravelBufferSeconds;
                    if (double.IsInfinity(custom.HitTimes[5]) || double.IsInfinity(custom.HitTimes[6]) ||
                        custom.HitTimes[5]-custom.CueTimes[5] < 2.749d ||
                        custom.CueTimes[6]-custom.CueTimes[5] < 1.399d ||
                        custom.HitTimes[6]-custom.HitTimes[5] < travel-.001d)
                        throw new Exception("地下重排没有使用配置中的预告、间隔和走位余量");
                }
                finally
                {
                    config.undergroundMinPreviewSeconds=oldPreview;
                    config.undergroundMinCueSpacingSeconds=oldSpacing;
                    config.undergroundTravelBufferSeconds=oldBuffer;
                }
                step = 2;
            }
            for (int i = 0; i < results.Length; i++)
            {
                if (markers[i].enabled) seen[i] = true;
                if (results[i] == BeatResult.Hit && !seen[i]) throw new Exception("节点未显示就被判定命中：" + i);
            }
            if (FieldValue<bool>(level, "finished"))
            {
                if (!switched || !checkedSchedule || ModeProgress.LastHitCount != config.nodes.Length || ModeProgress.LastMissCount != 0)
                    throw new Exception("延迟切换后未全部命中：" + ModeProgress.LastHitCount + "/" + config.nodes.Length);
                Debug.Log("MEJA_V03_LATE_SWITCH_ROUTE_VERIFIED 首重拍显示、重新排程、无隐藏命中、完整往返与不足时提示");
                GameInput.ResetToKeyboard(); SessionState.SetBool(Active, false); EditorApplication.Exit(0); return;
            }
            if (switching.IsSwitching)
            {
                switched = true; Input.Move = 0; Input.Collect = false; return;
            }
            if (switched && switching.Area == GrayboxArea.Underground && !checkedSchedule)
            {
                if (!schedule.UndergroundStarted) return;
                var music = Field<AudioSource>(level, "music");
                if (!switchRequested || music == null || !music.isPlaying || music.timeSamples <= samplesBeforeSwitch)
                    throw new Exception("切换路径时 BGM 没有继续播放");
                double firstBeat = double.PositiveInfinity;
                foreach (float beat in config.strongBeatTimes)
                    if (beat + .000001d >= schedule.UndergroundEntryTime) { firstBeat = beat; break; }
                if (Math.Abs(schedule.CueTimes[5] - firstBeat) > .001d || schedule.HitTimes[5] <= schedule.CueTimes[5] ||
                    schedule.HitTimes[5] <= config.nodes[5].time || schedule.UnscheduledUndergroundCount != 0)
                    throw new Exception("延迟切换后首个节点的重拍或判定时间不正确");
                checkedSchedule = true;
            }
            int next = -1;
            for (int i = 0; i < results.Length; i++)
            {
                if (results[i] == BeatResult.Miss) throw new Exception("第 " + (i + 1) + " 个节点错过");
                if (results[i] == BeatResult.Pending && next < 0) next = i;
            }
            if (next < 0) { Input.Move = 0; Input.Collect = false; return; }
            BeatNodeData target = config.nodes[next];
            if (target.area != switching.Area)
            {
                if (switching.Area != GrayboxArea.Surface || !switching.IsNearAnchor) throw new Exception("未在锚点等待切换");
                Input.Move = 0;
                Input.Collect = clock.SongTime >= 12.70d;
                if (Input.Collect && !switchRequested)
                {
                    samplesBeforeSwitch = Field<AudioSource>(level, "music").timeSamples;
                    switchRequested = true;
                }
                return;
            }
            Input.Collect = false;
            float dx = target.position.x - player.position.x;
            int worldDirection = Math.Abs(dx) <= .06f ? 0 : (dx > 0 ? 1 : -1);
            Input.Move = switching.Area == GrayboxArea.Surface ? worldDirection : -worldDirection;
        }
        catch (Exception ex)
        {
            Debug.LogException(ex); GameInput.ResetToKeyboard(); SessionState.SetBool(Active, false); EditorApplication.Exit(1);
        }
    }

    private static T Field<T>(object instance, string name) where T : class =>
        (T)instance.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(instance);
    private static T FieldValue<T>(object instance, string name) where T : struct =>
        (T)instance.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(instance);
    private sealed class TestInput : IGameInputSource
    {
        public int Move; public bool Collect;
        public int MoveAxis => Move;
        public bool JumpPressed => false;
        public bool RevealPressed => false;
        public bool CollectPressed => Collect;
        public bool PausePressed => false;
        public bool RestartPressed => false;
        public bool StartPressed => false;
    }
}
