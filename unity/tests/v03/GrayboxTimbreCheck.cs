using System;
using MEJA.V03;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class GrayboxTimbreCheck
{
    const string Active="MEJA.GrayboxTimbreCheck";
    static int step, count; static double deadline, start, low,high; static readonly float[] fft=new float[1024];
    static readonly double[] lows=new double[3], highs=new double[3]; static FreePlayMixer mixer; static AudioSource source;
    static readonly double[] visualLows=new double[3],visualHighs=new double[3]; static double vLow,vHigh; static SpectrumAnalyzer analyzer;
    static GrayboxTimbreCheck() { EditorApplication.update+=Tick; }
    public static void Run() { MEJA.Editor.GrayboxBuildRegistration.EnsureRegistered(); SessionState.SetBool(Active,true); EditorSceneManager.OpenScene("Assets/MEJA/Scenes/SCN_MEJA_v03_Graybox.unity"); EditorApplication.isPlaying=true; }
    static void Tick()
    {
        if(!SessionState.GetBool(Active,false)||!EditorApplication.isPlaying) return;
        try {
            if(deadline==0) deadline=EditorApplication.timeSinceStartup+30;
            if(EditorApplication.timeSinceStartup>deadline) throw new Exception("Timeout step "+step);
            Application.runInBackground=true; var boot=UnityEngine.Object.FindAnyObjectByType<GrayboxBootstrap>(); if(boot==null) return;
            boot.SendMessage("OnApplicationFocus",true); AudioListener.pause=false; Time.timeScale=1;
            if(step==0) { if(GameObject.Find("基础练习")==null) return; ModeProgress.DebugUnlock(); GameFlow.OpenFreePlay(); step=1; return; }
            if(step==1) {
                mixer=UnityEngine.Object.FindAnyObjectByType<FreePlayMixer>(); if(mixer==null||GameObject.Find("触发 0")==null) return;
                var cfg=Resources.Load<GrayboxConfig>("V03/GrayboxConfig");
                var clip=AudioClip.Create("two tone",44100*3,1,44100,false); float[] data=new float[44100*3];
                for(int i=0;i<data.Length;i++) data[i]=(float)(.2*Math.Sin(2*Math.PI*200*i/44100)+.2*Math.Sin(2*Math.PI*5000*i/44100));
                clip.SetData(data,0); cfg.voices[0].clip=clip; source=mixer.GetComponentsInChildren<AudioSource>()[0];
                analyzer=(SpectrumAnalyzer)typeof(FreePlayMixer).GetField("analyzer",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).GetValue(mixer);
                StartPreset(TimbrePreset.Original); step=2; return;
            }
            if(step>=2 && step<=4) {
                double t=EditorApplication.timeSinceStartup-start;
                if(t>.4 && t<1.1) {
                    AudioListener.GetSpectrumData(fft,0,FFTWindow.Hanning); int lowBin=Mathf.RoundToInt(200f/(AudioSettings.outputSampleRate*.5f)*fft.Length);
                    int highBin=Mathf.RoundToInt(5000f/(AudioSettings.outputSampleRate*.5f)*fft.Length);
                    for(int i=-2;i<=2;i++) { low+=fft[Mathf.Clamp(lowBin+i,0,fft.Length-1)]; high+=fft[Mathf.Clamp(highBin+i,0,fft.Length-1)]; }
                    float top=AudioSettings.outputSampleRate*.5f;
                    int lowBand=Mathf.Clamp(Mathf.FloorToInt(Mathf.Log(200f/30f)/Mathf.Log(top/30f)*SpectrumAnalyzer.BandCount),0,SpectrumAnalyzer.BandCount-1);
                    int highBand=Mathf.Clamp(Mathf.FloorToInt(Mathf.Log(5000f/30f)/Mathf.Log(top/30f)*SpectrumAnalyzer.BandCount),0,SpectrumAnalyzer.BandCount-1);
                    vLow+=analyzer.Bands[lowBand]; vHigh+=analyzer.Bands[highBand];
                    count++;
                }
                if(t<1.2) return;
                lows[step-2]=low/Math.Max(1,count); highs[step-2]=high/Math.Max(1,count);
                visualLows[step-2]=vLow/Math.Max(1,count); visualHighs[step-2]=vHigh/Math.Max(1,count);
                if(step==2) { StartPreset(TimbrePreset.Bright); step=3; return; }
                if(step==3) { StartPreset(TimbrePreset.Dark); step=4; return; }
                Debug.Log("MEJA_V03_TIMBRE_VALUES low="+string.Join(",",lows)+" high="+string.Join(",",highs));
                Debug.Log("MEJA_V03_VISUAL_VALUES low="+string.Join(",",visualLows)+" high="+string.Join(",",visualHighs));
                if(lows[0]<.0001||highs[0]<.0001||lows[1]>=lows[0]*.8||highs[2]>=highs[0]*.8)
                    throw new Exception("Preset frequencies not distinguishable in source spectrum");
                if(visualLows[0]<.01||visualHighs[0]<.01||visualLows[1]>=visualLows[0]*.97||visualHighs[2]>=visualHighs[0]*.8)
                    throw new Exception("Visual spectrum did not reflect preset filtering");
                Debug.Log("MEJA_V03_TIMBRE_SIGNAL_VERIFIED"); SessionState.SetBool(Active,false); EditorApplication.Exit(0);
            }
        } catch(Exception e) { Debug.LogException(e); SessionState.SetBool(Active,false); EditorApplication.Exit(1); }
    }
    static void StartPreset(TimbrePreset preset) { source.Stop(); mixer.SetPreset(0,preset); mixer.Trigger(0); low=high=vLow=vHigh=0; count=0; start=EditorApplication.timeSinceStartup; }
}
