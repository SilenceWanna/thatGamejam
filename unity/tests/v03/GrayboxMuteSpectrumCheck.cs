using System;
using System.Reflection;
using MEJA.V03;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class GrayboxMuteSpectrumCheck
{
    const string Active="MEJA.GrayboxMuteSpectrumCheck";
    static int step; static double deadline, until; static FreePlayMixer mixer; static SpectrumAnalyzer analyzer;
    static GrayboxMuteSpectrumCheck() { EditorApplication.update+=Tick; }
    public static void Run() { MEJA.Editor.GrayboxBuildRegistration.EnsureRegistered(); SessionState.SetBool(Active,true); EditorSceneManager.OpenScene("Assets/MEJA/Scenes/SCN_MEJA_v03_Graybox.unity"); EditorApplication.isPlaying=true; }
    static void Tick()
    {
        if(!SessionState.GetBool(Active,false)||!EditorApplication.isPlaying) return;
        try {
            if(deadline==0) deadline=EditorApplication.timeSinceStartup+25;
            if(EditorApplication.timeSinceStartup>deadline) throw new Exception("Timeout step "+step);
            Application.runInBackground=true; var boot=UnityEngine.Object.FindAnyObjectByType<GrayboxBootstrap>(); if(boot==null) return;
            boot.SendMessage("OnApplicationFocus",true); AudioListener.pause=false; Time.timeScale=1;
            if(step==0) { if(GameObject.Find("基础练习")==null) return; ModeProgress.DebugUnlock(); GameFlow.OpenFreePlay(); step=1; return; }
            if(step==1) {
                mixer=UnityEngine.Object.FindAnyObjectByType<FreePlayMixer>(); if(mixer==null||GameObject.Find("触发 0")==null) return;
                analyzer=(SpectrumAnalyzer)typeof(FreePlayMixer).GetField("analyzer",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(mixer);
                mixer.Trigger(0); until=EditorApplication.timeSinceStartup+.7; step=2; return;
            }
            if(EditorApplication.timeSinceStartup<until) return;
            float peak=0; foreach(float value in analyzer.Bands) peak=Mathf.Max(peak,value);
            if(step==2) {
                if(peak<.02f) throw new Exception("No spectrum during voice");
                mixer.ToggleMute(0); until=EditorApplication.timeSinceStartup+.8; step=3; return;
            }
            if(step==3) {
                if(peak>.08f) throw new Exception("Spectrum remains visible after mute: "+peak);
                mixer.ToggleMute(0); mixer.SetVolume(0,0); mixer.Trigger(0); until=EditorApplication.timeSinceStartup+.8; step=4; return;
            }
            if(peak>.08f) throw new Exception("Spectrum remains visible at volume zero: "+peak);
            Debug.Log("MEJA_V03_MUTE_VOLUME_SPECTRUM_VERIFIED"); SessionState.SetBool(Active,false); EditorApplication.Exit(0);
        } catch(Exception e) { Debug.LogException(e); SessionState.SetBool(Active,false); EditorApplication.Exit(1); }
    }
}
