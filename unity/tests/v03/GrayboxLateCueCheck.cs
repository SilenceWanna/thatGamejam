using System;
using System.Collections.Generic;
using System.Reflection;
using MEJA.V03;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// 验证路径切换发生在重拍之间时，地下提示等到下一个重拍才出现。
[InitializeOnLoad]
public static class GrayboxLateCueCheck
{
    private const string Active = "MEJA.GrayboxLateCueCheck";
    private static int step;
    private static double deadline, expected;
    private static RhythmLevel level;

    static GrayboxLateCueCheck() { EditorApplication.update += Tick; }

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
            if (deadline == 0) deadline = EditorApplication.timeSinceStartup + 30;
            if (EditorApplication.timeSinceStartup > deadline) throw new Exception("切换后重拍提示测试超时");
            Application.runInBackground = true;
            var boot = UnityEngine.Object.FindAnyObjectByType<GrayboxBootstrap>();
            if (boot == null) return;
            boot.SendMessage("OnApplicationFocus", true);
            AudioListener.pause = false;
            Time.timeScale = 1f;
            if (step == 0)
            {
                if (GameObject.Find("基础练习") == null) return;
                ModeProgress.DebugUnlock();
                GameFlow.OpenRhythm();
                step = 1;
                return;
            }
            if (level == null) level = UnityEngine.Object.FindAnyObjectByType<RhythmLevel>();
            if (level == null) return;
            var clock = Field<RhythmClock>(level, "clock");
            var switching = Field<WorldSwitchController>(level, "switching");
            var terrain = Field<TerrainProfile>(level, "terrain");
            var player = Field<Rigidbody2D>(level, "player");
            var markers = Field<List<LineRenderer>>(level, "markers");
            var config = Resources.Load<GrayboxConfig>("V03/GrayboxConfig");
            if (clock == null || switching == null || terrain == null || player == null || markers == null) return;
            if (step == 1)
            {
                if (clock.SongTime < .25d) return;
                player.position = new Vector2(config.switchX, terrain.Height(GrayboxArea.Surface, config.switchX) + .03f);
                Physics2D.SyncTransforms();
                if (!switching.TrySwitch()) throw new Exception("切换未开始");
                step = 2;
                return;
            }
            if (step == 2)
            {
                if (switching.IsSwitching) return;
                level.SendMessage("Update");
                var schedule = Field<RhythmCueSchedule>(level, "cueSchedule");
                if (schedule == null || !schedule.UndergroundStarted) throw new Exception("地下节点未排程");
                expected = double.PositiveInfinity;
                foreach (float beat in config.strongBeatTimes)
                    if (beat + .000001d >= schedule.UndergroundEntryTime) { expected = beat; break; }
                if (Math.Abs(schedule.CueTimes[5] - expected) > .001d)
                    throw new Exception("首个地下节点没有安排到切换后的第一个重拍");
                step = 3;
            }
            if (step == 3)
            {
                if (clock.SongTime < expected - .05d && markers[5].enabled)
                    throw new Exception("地下节点在重拍之前出现");
                if (markers[5].enabled)
                {
                    if (Math.Abs(clock.SongTime - expected) > .12d) throw new Exception("地下节点没有在下一重拍出现");
                    var schedule=Field<RhythmCueSchedule>(level,"cueSchedule");
                    var results=Field<BeatResult[]>(level,"results");
                    var shown=Field<bool[]>(level,"nodeShown");
                    Vector2 target=config.nodes[5].position;
                    player.transform.position=new Vector3(target.x,target.y-.35f,0);
                    player.position=new Vector2(target.x,target.y-.35f); Physics2D.SyncTransforms();
                    shown[5]=false; schedule.HitTimes[5]=clock.SongTime;
                    level.SendMessage("Update");
                    if(results[5]!=BeatResult.Pending) throw new Exception("节点首次显示的同一帧就被判定命中");
                    schedule.StartUnderground(23d,results);
                    level.SendMessage("Update");
                    var hint=Field<Text>(level,"anchorHint");
                    if(schedule.UnscheduledUndergroundCount==0 || !hint.text.Contains("剩余音乐不足"))
                        throw new Exception("音乐不足时没有显示重试提示");
                    Debug.Log("MEJA_V03_LATE_CUE_VERIFIED 路径切换后等待下一重拍");
                    SessionState.SetBool(Active, false);
                    EditorApplication.Exit(0);
                }
                else if (clock.SongTime > expected + .2d) throw new Exception("下一重拍未显示地下节点");
            }
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            SessionState.SetBool(Active, false);
            EditorApplication.Exit(1);
        }
    }

    private static T Field<T>(object instance, string name) where T : class =>
        (T)instance.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(instance);
}
