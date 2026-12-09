using System;
using System.Collections.Generic;
using System.Reflection;
using MEJA;
using MEJA.V03;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// 使用真实移动和 E 交互跑完全部节点；不传送角色、不直接修改判定结果。
[InitializeOnLoad]
public static class GrayboxReturnRouteCheck
{
    private const string Active = "MEJA.GrayboxReturnRouteCheck";
    private static readonly TestInput Input = new TestInput();
    private static int step;
    private static double deadline;
    private static bool switched;
    private static bool[] wasVisible, appeared;

    static GrayboxReturnRouteCheck() { EditorApplication.update += Tick; }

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
            if (EditorApplication.timeSinceStartup > deadline) throw new Exception("往返跑图测试超时");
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
            var terrain = Field<TerrainProfile>(level, "terrain");
            var player = Field<Rigidbody2D>(level, "player");
            var switching = Field<WorldSwitchController>(level, "switching");
            var results = Field<BeatResult[]>(level, "results");
            if (terrain == null || player == null || switching == null || results == null) return;
            if (step == 1)
            {
                float right = terrain.SurfacePoints[terrain.SurfacePoints.Length - 1].x;
                if (Math.Abs(right - config.switchX) > .001f ||
                    Math.Abs(terrain.UndergroundPoints[terrain.UndergroundPoints.Length - 1].x - right) > .001f)
                    throw new Exception("地图未在切换点收尾");
                float last = config.switchX;
                foreach (var node in config.nodes)
                {
                    if (node.area != GrayboxArea.Underground) continue;
                    if (node.position.x >= last) throw new Exception("地下节点未向起点回返");
                    last = node.position.x;
                }
                level.SendMessage("LateUpdate");
                var curves = GameObject.Find("音乐频谱曲线（无碰撞）").GetComponentsInChildren<LineRenderer>();
                foreach (var curve in curves)
                    if (Math.Abs(curve.GetPosition(curve.positionCount - 1).x - right) > .001f)
                        throw new Exception("频谱末端未随地图缩短");
                if (Math.Abs(RhythmClock.PreviewStrongBeat(6, 3, config.strongBeatTimes) - 2.02) > .001 ||
                    Math.Abs(RhythmClock.NextStrongBeat(10.5, config.strongBeatTimes) - 11.3) > .001 ||
                    Math.Abs(RhythmClock.NextStrongBeat(12.3, config.strongBeatTimes) - 12.53) > .001)
                    throw new Exception("重拍提示时间计算错误");
                double firstGap = config.strongBeatTimes[config.nodes[1].cueBeatIndex] - config.strongBeatTimes[config.nodes[0].cueBeatIndex];
                double secondGap = config.strongBeatTimes[config.nodes[2].cueBeatIndex] - config.strongBeatTimes[config.nodes[1].cueBeatIndex];
                if (Math.Abs(firstGap - secondGap) < .1) throw new Exception("重拍提示仍按固定间隔安排");
                wasVisible = new bool[config.nodes.Length];
                appeared = new bool[config.nodes.Length];
                step = 2;
            }

            var markers = Field<List<LineRenderer>>(level, "markers");
            var clock = Field<RhythmClock>(level, "clock");
            for (int i = 0; i < markers.Count; i++)
            {
                bool visible = markers[i].enabled;
                if (visible && !wasVisible[i])
                {
                    double nearest = double.PositiveInfinity;
                    foreach (float beat in config.strongBeatTimes)
                        nearest = Math.Min(nearest, Math.Abs(clock.SongTime - beat));
                    if (nearest > .12)
                        throw new Exception("第 " + (i + 1) + " 个节点未在重拍出现：" + clock.SongTime);
                    double assigned = config.strongBeatTimes[config.nodes[i].cueBeatIndex];
                    if (Math.Abs(clock.SongTime - assigned) > .12)
                        throw new Exception("第 " + (i + 1) + " 个节点未在指定的重拍出现：" + clock.SongTime);
                    appeared[i] = true;
                }
                wasVisible[i] = visible;
            }

            if (FieldValue<bool>(level, "finished"))
            {
                if (!switched || ModeProgress.LastHitCount != config.nodes.Length || ModeProgress.LastMissCount != 0)
                    throw new Exception("真实往返未全部命中：命中 " + ModeProgress.LastHitCount + "，错过 " + ModeProgress.LastMissCount);
                foreach (bool seen in appeared) if (!seen) throw new Exception("有节点未显示预告");
                Debug.Log("MEJA_V03_RETURN_ROUTE_VERIFIED 重拍预告、实际移动与 E 切换完成全部 " + config.nodes.Length + " 个节点");
                GameInput.ResetToKeyboard();
                SessionState.SetBool(Active, false);
                EditorApplication.Exit(0);
                return;
            }

            if (switching.IsSwitching)
            {
                switched = true;
                Input.Move = 0;
                Input.Collect = false;
                return;
            }
            int next = -1;
            for (int i = 0; i < results.Length; i++)
            {
                if (results[i] == BeatResult.Miss) throw new Exception("第 " + (i + 1) + " 个节点错过");
                if (results[i] == BeatResult.Pending && next < 0) next = i;
            }
            if (next < 0) { Input.Move = 0; Input.Collect = false; return; }
            var nodeTarget = config.nodes[next];
            if (nodeTarget.area != switching.Area)
            {
                if (switching.Area != GrayboxArea.Surface || !switching.IsNearAnchor)
                    throw new Exception("切换时不在地面锚点附近");
                Input.Move = 0;
                Input.Collect = true;
                return;
            }
            Input.Collect = false;
            float dx = nodeTarget.position.x - player.position.x;
            int worldDirection = Math.Abs(dx) <= .06f ? 0 : (dx > 0 ? 1 : -1);
            Input.Move = switching.Area == GrayboxArea.Surface ? worldDirection : -worldDirection;
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            GameInput.ResetToKeyboard();
            SessionState.SetBool(Active, false);
            EditorApplication.Exit(1);
        }
    }

    private static T Field<T>(object instance, string name) where T : class =>
        (T)instance.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(instance);
    private static T FieldValue<T>(object instance, string name) where T : struct =>
        (T)instance.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(instance);

    private sealed class TestInput : IGameInputSource
    {
        public int Move;
        public bool Collect;
        public int MoveAxis => Move;
        public bool JumpPressed => false;
        public bool RevealPressed => false;
        public bool CollectPressed => Collect;
        public bool PausePressed => false;
        public bool RestartPressed => false;
        public bool StartPressed => false;
    }
}
