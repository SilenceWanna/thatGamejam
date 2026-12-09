using System;
using System.Reflection;
using MEJA;
using MEJA.V03;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

[InitializeOnLoad]
public static class GrayboxThreeRoundsCheck
{
    const string Active="MEJA.GrayboxThreeRoundsCheck";
    static int step,round; static double deadline; static bool hit,switchRequested;
    static readonly FakeInput input=new FakeInput();
    static GrayboxThreeRoundsCheck() { EditorApplication.update+=Tick; }
    public static void Run() { MEJA.Editor.GrayboxBuildRegistration.EnsureRegistered(); SessionState.SetBool(Active,true); EditorSceneManager.OpenScene("Assets/MEJA/Scenes/SCN_MEJA_v03_Graybox.unity"); EditorApplication.isPlaying=true; }
    static void Tick()
    {
        if(!SessionState.GetBool(Active,false)||!EditorApplication.isPlaying) return;
        try {
            if(deadline==0) deadline=EditorApplication.timeSinceStartup+180;
            if(EditorApplication.timeSinceStartup>deadline) throw new Exception("Timeout round "+round+" step "+step);
            Application.runInBackground=true;
            var boot=UnityEngine.Object.FindAnyObjectByType<GrayboxBootstrap>(); if(boot!=null) boot.SendMessage("OnApplicationFocus",true);
            AudioListener.pause=false; if(Time.timeScale==0) Time.timeScale=1;
            GameInput.SetSource(input);
            if(step==0) {
                var practice=GameObject.Find("基础练习")?.GetComponent<Button>(); if(practice==null) return;
                practice.onClick.Invoke(); step=1; return;
            }
            if(step==1) {
                var p=UnityEngine.Object.FindAnyObjectByType<SpringPuzzleController>(); if(p==null||p.Progress==null||p.Audio.Busy) return;
                p.SendMessage("OnApplicationFocus",true);
                p.Progress.Reveal(); foreach(var id in p.Config.correctOrder) p.Progress.Collect(id);
                for(int i=0;i<p.Config.correctOrder.Length;i++) p.Progress.Place(p.Config.correctOrder[i],i);
                p.Perform(); if(!p.Audio.Busy) throw new Exception("Practice sequence did not start"); step=2; return;
            }
            if(step==2) {
                var p=UnityEngine.Object.FindAnyObjectByType<SpringPuzzleController>(); if(p==null||p.Audio.Busy) return;
                if(!p.Progress.Completed||!ModeProgress.RhythmUnlocked) throw new Exception("Practice completion");
                p.ReturnToModeMenu(); step=3; return;
            }
            if(step==3) {
                var button=GameObject.Find("节奏跑图")?.GetComponent<Button>(); if(button==null) return;
                if(!button.interactable) throw new Exception("Rhythm locked");
                hit=false; switchRequested=false; button.onClick.Invoke(); step=4; return;
            }
            if(step==4) {
                var level=UnityEngine.Object.FindAnyObjectByType<RhythmLevel>(); if(level==null) return;
                var clock=Get<RhythmClock>(level,"clock"); var terrain=Get<TerrainProfile>(level,"terrain"); var player=Get<Rigidbody2D>(level,"player");
                var sw=Get<WorldSwitchController>(level,"switching"); var results=Get<BeatResult[]>(level,"results");
                var config=Resources.Load<GrayboxConfig>("V03/GrayboxConfig");
                if(clock==null||terrain==null||player==null||sw==null||results==null) return;
                if(!hit && clock.SongTime>=config.nodes[0].time-.09 && clock.SongTime<=config.nodes[0].time+.09) {
                    float x=config.nodes[0].position.x; player.transform.position=new Vector3(x,terrain.Height(GrayboxArea.Surface,x)+.02f,0);
                    player.position=new Vector2(x,terrain.Height(GrayboxArea.Surface,x)+.02f); player.linearVelocity=Vector2.zero; Physics2D.SyncTransforms();
                    level.SendMessage("Update"); if(results[0]!=BeatResult.Hit) throw new Exception("Node hit"); hit=true;
                }
                if(hit&&!switchRequested&&!sw.IsSwitching&&sw.Area==GrayboxArea.Surface) {
                    player.transform.position=new Vector3(config.switchX,terrain.Height(GrayboxArea.Surface,config.switchX)+.03f,0);
                    player.position=new Vector2(config.switchX,terrain.Height(GrayboxArea.Surface,config.switchX)+.03f); Physics2D.SyncTransforms();
                    input.Collect=true; level.SendMessage("Update"); input.Collect=false;
                    if(!sw.IsSwitching) throw new Exception("Switch did not start"); switchRequested=true;
                }
                bool finished=GetValue<bool>(level,"finished"); if(!finished) return;
                if(!hit||!switchRequested||sw.Area!=GrayboxArea.Underground||!ModeProgress.FreePlayUnlocked||
                   ModeProgress.LastHitCount+ModeProgress.LastMissCount!=config.nodes.Length) throw new Exception("Rhythm result or switch");
                GameFlow.OpenMenu(); step=5; return;
            }
            if(step==5) {
                var free=GameObject.Find("自由演奏")?.GetComponent<Button>(); if(free==null) return;
                if(!free.interactable) throw new Exception("Free play locked"); free.onClick.Invoke(); step=6; return;
            }
            if(step==6) {
                var mixer=UnityEngine.Object.FindAnyObjectByType<FreePlayMixer>(); if(mixer==null||GameObject.Find("触发 0")==null) return;
                mixer.SelectDifficulty(DifficultyTier.Middle); if(mixer.VoiceCount!=2||!mixer.Trigger(0)||!mixer.Trigger(1)) throw new Exception("Two voices");
                mixer.SelectDifficulty(DifficultyTier.Hard); if(mixer.VoiceCount!=4||!mixer.Trigger(3)) throw new Exception("Four voices");
                mixer.ToggleMute(0); mixer.ToggleSolo(1); mixer.SetPreset(1,TimbrePreset.Bright); mixer.SetVolume(1,.5f);
                GameFlow.OpenMenu(); step=7; return;
            }
            if(step==7) {
                if(GameObject.Find("基础练习")==null) return;
                round++; Debug.Log("MEJA_V03_ROUND_VERIFIED "+round);
                if(round<3) { step=0; return; }
                Debug.Log("MEJA_V03_THREE_ROUNDS_VERIFIED"); GameInput.ResetToKeyboard(); SessionState.SetBool(Active,false); EditorApplication.Exit(0);
            }
        } catch(Exception e) { Debug.LogException(e); GameInput.ResetToKeyboard(); SessionState.SetBool(Active,false); EditorApplication.Exit(1); }
    }
    static T Get<T>(object target,string name) where T:class => (T)target.GetType().GetField(name,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(target);
    static T GetValue<T>(object target,string name) where T:struct => (T)target.GetType().GetField(name,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(target);
    sealed class FakeInput:IGameInputSource { public bool Collect; public int MoveAxis=>0; public bool JumpPressed=>false; public bool RevealPressed=>false;
        public bool CollectPressed=>Collect; public bool PausePressed=>false; public bool RestartPressed=>false; public bool StartPressed=>false; }
}
