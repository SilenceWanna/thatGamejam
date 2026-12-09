using System;
using System.Reflection;
using MEJA;
using MEJA.V03;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class GrayboxIdleCheck
{
    const string Active="MEJA.GrayboxIdleCheck"; static int step; static double until, deadline; static float startX;
    static readonly FakeInput input=new FakeInput();
    static GrayboxIdleCheck() { EditorApplication.update+=Tick; }
    public static void Run() { MEJA.Editor.GrayboxBuildRegistration.EnsureRegistered(); SessionState.SetBool(Active,true); EditorSceneManager.OpenScene("Assets/MEJA/Scenes/SCN_MEJA_v03_Graybox.unity"); EditorApplication.isPlaying=true; }
    static void Tick()
    {
        if(!SessionState.GetBool(Active,false)||!EditorApplication.isPlaying) return;
        try {
            if(deadline==0) deadline=EditorApplication.timeSinceStartup+20;
            if(EditorApplication.timeSinceStartup>deadline) throw new Exception("Timeout");
            Application.runInBackground=true; var boot=UnityEngine.Object.FindAnyObjectByType<GrayboxBootstrap>(); if(boot==null) return;
            boot.SendMessage("OnApplicationFocus",true); AudioListener.pause=false; Time.timeScale=1; GameInput.SetSource(input);
            if(step==0) { if(GameObject.Find("基础练习")==null) return; ModeProgress.DebugUnlock(); GameFlow.OpenRhythm(); step=1; return; }
            var level=UnityEngine.Object.FindAnyObjectByType<RhythmLevel>(); if(level==null) return;
            var player=(Rigidbody2D)typeof(RhythmLevel).GetField("player",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(level); if(player==null) return;
            if(step==1) { startX=player.position.x; if(Math.Abs(startX-1.2f)>.1f) throw new Exception("Incorrect spawn x="+startX); until=EditorApplication.timeSinceStartup+3; step=2; return; }
            if(EditorApplication.timeSinceStartup<until) return;
            float drift=player.position.x-startX; Debug.Log("MEJA_V03_IDLE_DRIFT "+drift+" start="+startX+" end="+player.position.x);
            if(Math.Abs(drift)>.12f) throw new Exception("Player slid on slope");
            Debug.Log("MEJA_V03_IDLE_VERIFIED"); SessionState.SetBool(Active,false); GameInput.ResetToKeyboard(); EditorApplication.Exit(0);
        } catch(Exception e) { Debug.LogException(e); SessionState.SetBool(Active,false); GameInput.ResetToKeyboard(); EditorApplication.Exit(1); }
    }
    sealed class FakeInput:IGameInputSource { public int MoveAxis=>0; public bool JumpPressed=>false; public bool RevealPressed=>false;
        public bool CollectPressed=>false; public bool PausePressed=>false; public bool RestartPressed=>false; public bool StartPressed=>false; }
}
