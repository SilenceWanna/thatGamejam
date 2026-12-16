using System;
using System.Reflection;
using MEJA;
using MEJA.V03;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class GrayboxPhysicsSpectrumCheck
{
    const string Active="MEJA.GrayboxPhysicsSpectrumCheck";
    static int step; static double deadline,waitUntil; static float xStart, peak;
    static Vector2[] originalPoints; static readonly FakeInput input=new FakeInput();
    static GrayboxPhysicsSpectrumCheck() { EditorApplication.update+=Tick; }
    public static void Run() { MEJA.Editor.GrayboxBuildRegistration.EnsureRegistered(); SessionState.SetBool(Active,true); EditorSceneManager.OpenScene("Assets/MEJA/Scenes/SCN_MEJA_v03_Graybox.unity"); EditorApplication.isPlaying=true; }
    static void Tick()
    {
        if(!SessionState.GetBool(Active,false)||!EditorApplication.isPlaying) return;
        try {
            if(deadline==0) deadline=EditorApplication.timeSinceStartup+35;
            if(EditorApplication.timeSinceStartup>deadline) throw new Exception("Timeout step "+step);
            Application.runInBackground=true; var boot=UnityEngine.Object.FindAnyObjectByType<GrayboxBootstrap>();
            if(boot==null) return; boot.SendMessage("OnApplicationFocus",true); AudioListener.pause=false; Time.timeScale=1;
            GameInput.SetSource(input);
            if(step==0) { if(GameObject.Find("基础练习")==null) return; ModeProgress.DebugUnlock(); GameFlow.OpenRhythm(); step=1; return; }
            var level=UnityEngine.Object.FindAnyObjectByType<RhythmLevel>(); if(level==null) return;
            var terrain=Get<TerrainProfile>(level,"terrain"); var player=Get<Rigidbody2D>(level,"player");
            var sw=Get<WorldSwitchController>(level,"switching"); var analyzer=Get<SpectrumAnalyzer>(level,"analyzer");
            var config=Resources.Load<GrayboxConfig>("V03/GrayboxConfig");
            if(terrain==null||player==null||sw==null||analyzer==null) return;
            if(step==1) { xStart=player.position.x; originalPoints=(Vector2[])terrain.SurfaceCollider.points.Clone(); input.Move=1; waitUntil=EditorApplication.timeSinceStartup+5; step=2; return; }
            if(step==2) {
                foreach(float value in analyzer.Bands) peak=Mathf.Max(peak,value);
                if(EditorApplication.timeSinceStartup<waitUntil) return;
                input.Move=0;
                if (!(peak > .05f && peak <= 1f)) throw new Exception("跑图音乐的方案 A 峰值异常: "+peak);
                if(player.position.x-xStart<7f) throw new Exception("Player did not walk across terrain: "+player.position);
                if(Math.Abs(player.position.y-terrain.Height(GrayboxArea.Surface,player.position.x))>.18f) throw new Exception("Player left surface: "+player.position);
                var current=terrain.SurfaceCollider.points; if(current.Length!=originalPoints.Length) throw new Exception("Collision geometry changed");
                for(int i=0;i<current.Length;i++) if(current[i]!=originalPoints[i]) throw new Exception("Spectrum modified collision");
                player.transform.position=new Vector3(config.switchX,terrain.Height(GrayboxArea.Surface,config.switchX)+.03f,0);
                player.position=new Vector2(config.switchX,terrain.Height(GrayboxArea.Surface,config.switchX)+.03f); player.linearVelocity=Vector2.zero; Physics2D.SyncTransforms();
                input.Collect=true; level.SendMessage("Update"); input.Collect=false; if(!sw.IsSwitching) throw new Exception("Switch failed");
                step=3; return;
            }
            if(step==3) { if(sw.IsSwitching) return; if(sw.Area!=GrayboxArea.Underground) throw new Exception("Wrong area"); waitUntil=EditorApplication.timeSinceStartup+1; step=4; return; }
            if(step==4) {
                if(EditorApplication.timeSinceStartup<waitUntil) return;
                if(Math.Abs(player.position.y-terrain.Height(GrayboxArea.Underground,player.position.x))>.18f) throw new Exception("Unstable landing after switch: "+player.position);
                xStart=player.position.x; input.Move=1; waitUntil=EditorApplication.timeSinceStartup+1; step=5; return;
            }
            if(EditorApplication.timeSinceStartup<waitUntil) return;
            if(player.position.x>xStart-1f) throw new Exception("Underground screen direction wrong");
            Debug.Log("MEJA_V03_PHYSICS_VERIFIED walk, switch, landing, direction, static collision");
            Debug.Log("MEJA_V03_SPECTRUM_PEAK "+peak);
            GameInput.ResetToKeyboard(); SessionState.SetBool(Active,false); EditorApplication.Exit(0);
        } catch(Exception e) { Debug.LogException(e); GameInput.ResetToKeyboard(); SessionState.SetBool(Active,false); EditorApplication.Exit(1); }
    }
    static T Get<T>(object target,string name) where T:class => (T)target.GetType().GetField(name,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(target);
    sealed class FakeInput:IGameInputSource { public int Move; public bool Collect; public int MoveAxis=>Move; public bool JumpPressed=>false; public bool RevealPressed=>false;
        public bool CollectPressed=>Collect; public bool PausePressed=>false; public bool RestartPressed=>false; public bool StartPressed=>false; }
}
