using System;
using System.Reflection;
using MEJA;
using MEJA.V03;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[InitializeOnLoad]
public static class GrayboxQuickCheck
{
    const string Active="MEJA.GrayboxQuickCheck";
    static int step; static double deadline; static RhythmLevel level;
    static GrayboxQuickCheck() { EditorApplication.update += Tick; }
    public static void Run() { SessionState.SetBool(Active,true); EditorSceneManager.OpenScene("Assets/MEJA/Scenes/SCN_MEJA_v03_Graybox.unity"); EditorApplication.isPlaying=true; }
    static void Tick()
    {
        if (!SessionState.GetBool(Active,false)||!EditorApplication.isPlaying) return;
        try {
            if(deadline==0) deadline=EditorApplication.timeSinceStartup+25;
            if(EditorApplication.timeSinceStartup>deadline) throw new Exception("Timeout step "+step);
            var bootstrap=UnityEngine.Object.FindAnyObjectByType<GrayboxBootstrap>();
            if(bootstrap==null) return;
            Application.runInBackground=true;
            bootstrap.SendMessage("OnApplicationFocus",true);
            AudioListener.pause=false; Time.timeScale=1;
            if(step==0) {
                var practice=GameObject.Find("基础练习")?.GetComponent<Button>(); var rhythm=GameObject.Find("节奏跑图")?.GetComponent<Button>(); var free=GameObject.Find("自由演奏")?.GetComponent<Button>();
                if(practice==null||rhythm==null||free==null) return;
                if(!practice.interactable||rhythm.interactable||free.interactable) throw new Exception("Initial lock state");
                var n=new BeatNodeData{time=3,radius=1,area=GrayboxArea.Surface};
                if(BeatJudge.Evaluate(n,2.7,.15f,Vector2.zero,Vector2.zero,GrayboxArea.Surface)!=BeatResult.Pending ||
                   BeatJudge.Evaluate(n,3,.15f,Vector2.zero,Vector2.zero,GrayboxArea.Surface)!=BeatResult.Hit ||
                   BeatJudge.Evaluate(n,3,.15f,new Vector2(5,0),Vector2.zero,GrayboxArea.Surface)!=BeatResult.Pending ||
                   BeatJudge.Evaluate(n,3.2,.15f,Vector2.zero,Vector2.zero,GrayboxArea.Surface)!=BeatResult.Miss)
                    throw new Exception("Beat judge");
                ModeProgress.DebugUnlock(); GameFlow.OpenRhythm(); step=1; return;
            }
            if(step==1) {
                level=UnityEngine.Object.FindAnyObjectByType<RhythmLevel>(); if(level==null) return;
                var flags=BindingFlags.Instance|BindingFlags.NonPublic;
                var terrain=(TerrainProfile)typeof(RhythmLevel).GetField("terrain",flags).GetValue(level);
                var body=(Rigidbody2D)typeof(RhythmLevel).GetField("player",flags).GetValue(level);
                var sw=(WorldSwitchController)typeof(RhythmLevel).GetField("switching",flags).GetValue(level);
                var cfg=Resources.Load<GrayboxConfig>("V03/GrayboxConfig");
                if(terrain==null||body==null||sw==null||cfg==null) return;
                if(cfg.nodes.Length<8||cfg.nodes.Length>12||terrain.SurfacePoints.Length!=32||!terrain.SurfaceCollider.enabled||terrain.UndergroundCollider.enabled)
                    throw new Exception("Terrain/config state");
                body.position=new Vector2(cfg.switchX,terrain.Height(GrayboxArea.Surface,cfg.switchX)+.03f); Physics2D.SyncTransforms();
                if(!sw.TrySwitch()) throw new Exception("Switch not triggered at anchor");
                step=2; return;
            }
            if(step==2) {
                var flags=BindingFlags.Instance|BindingFlags.NonPublic;
                var terrain=(TerrainProfile)typeof(RhythmLevel).GetField("terrain",flags).GetValue(level);
                var body=(Rigidbody2D)typeof(RhythmLevel).GetField("player",flags).GetValue(level);
                var sw=(WorldSwitchController)typeof(RhythmLevel).GetField("switching",flags).GetValue(level);
                if(sw.IsSwitching) return;
                if(sw.Area!=GrayboxArea.Underground||terrain.SurfaceCollider.enabled||!terrain.UndergroundCollider.enabled||!body.simulated)
                    throw new Exception("Underground transition failed");
                Debug.Log("MEJA_V03_RHYTHM_STRUCTURE_VERIFIED"); GameFlow.OpenFreePlay(); step=3; return;
            }
            if(step==3) {
                var mixer=UnityEngine.Object.FindAnyObjectByType<FreePlayMixer>(); if(mixer==null||mixer.VoiceCount!=1) return;
                var chooseFourth=GameObject.Find("选择声部 3")?.GetComponent<Button>();
                if(chooseFourth==null) throw new Exception("声部选择按钮缺失");
                chooseFourth.onClick.Invoke();
                if(!mixer.IsVoiceSelected(3)||mixer.IsVoiceSelected(0)||mixer.SelectedVoiceCount!=1||!mixer.Trigger(3)||mixer.Trigger(0))
                    throw new Exception("单声部无法选择和触发任意声音");
                var chosenSources=mixer.GetComponentsInChildren<AudioSource>();
                chosenSources[3].Stop(); GameInput.SetSource(new FourthVoiceInput()); mixer.SendMessage("Update"); GameInput.ResetToKeyboard();
                if(!chosenSources[3].isPlaying) throw new Exception("单声部选中第 4 条后无法用 4 键触发");
                mixer.SetVoiceCount(2);
                if(!mixer.IsVoiceSelected(0)||!mixer.IsVoiceSelected(3)||!mixer.ToggleVoiceSelection(0)||!mixer.ToggleVoiceSelection(2)||
                   !mixer.IsVoiceSelected(2)||!mixer.IsVoiceSelected(3)||mixer.SelectedVoiceCount!=2||
                   mixer.ToggleVoiceSelection(1)||!mixer.Trigger(2)||!mixer.Trigger(3)||mixer.Trigger(0))
                    throw new Exception("双声部组合选择不正确");
                mixer.SetVolume(3,.4f); mixer.ToggleSolo(3);
                if(!chosenSources[2].mute || chosenSources[3].mute) throw new Exception("非默认组合的独奏不正确");
                if(!mixer.ToggleVoiceSelection(3) || mixer.SoloVoice!=-1 || !chosenSources[3].mute || chosenSources[3].isPlaying ||
                   !mixer.ToggleVoiceSelection(3) || Math.Abs(chosenSources[3].volume-.4f)>.001f)
                    throw new Exception("取消选择后独奏、播放或音量状态不正确");
                mixer.SetVoiceCount(4); if(mixer.VoiceCount!=4) throw new Exception("Four voices");
                if(!mixer.Trigger(0)||!mixer.Trigger(1)) throw new Exception("Trigger");
                var sources=mixer.GetComponentsInChildren<AudioSource>();
                if(sources.Length!=4||!sources[0].isPlaying||!sources[1].isPlaying) throw new Exception("Voice play");
                mixer.SetVolume(0,.35f); if(Math.Abs(sources[0].volume-.35f)>.001f) throw new Exception("Volume");
                mixer.ToggleMute(0); if(!sources[0].mute) throw new Exception("Mute");
                mixer.ToggleMute(0); mixer.ToggleSolo(1);
                if(!sources[0].mute||sources[1].mute) throw new Exception("Solo");
                mixer.ToggleSolo(1); mixer.SetPreset(0,TimbrePreset.Bright);
                if(!sources[0].GetComponent<AudioHighPassFilter>().enabled||sources[0].GetComponent<AudioLowPassFilter>().enabled) throw new Exception("Bright");
                mixer.SetPreset(0,TimbrePreset.Dark);
                if(sources[0].GetComponent<AudioHighPassFilter>().enabled||!sources[0].GetComponent<AudioLowPassFilter>().enabled) throw new Exception("Dark");
                mixer.SetPreset(0,TimbrePreset.Original);
                if(sources[0].GetComponent<AudioHighPassFilter>().enabled||sources[0].GetComponent<AudioLowPassFilter>().enabled) throw new Exception("Original");
                mixer.SetVoiceCount(2); mixer.SetVoiceCount(1); if(mixer.VoiceCount!=1) throw new Exception("Voice count");
                Debug.Log("MEJA_V03_FREEPLAY_VERIFIED"); GameFlow.OpenMenu(); step=4; return;
            }
            if(step==4) {
                var rhythm=GameObject.Find("节奏跑图")?.GetComponent<Button>(); var free=GameObject.Find("自由演奏")?.GetComponent<Button>();
                if(rhythm==null||free==null) return;
                if(!rhythm.interactable||!free.interactable) throw new Exception("Debug unlock was not retained");
                Debug.Log("MEJA_V03_MENU_VERIFIED"); SessionState.SetBool(Active,false); EditorApplication.Exit(0);
            }
        } catch(Exception e) { Debug.LogException(e); SessionState.SetBool(Active,false); EditorApplication.Exit(1); }
    }

    sealed class FourthVoiceInput : IGameInputSource, IVoiceInputSource
    {
        public int MoveAxis => 0;
        public bool JumpPressed => false;
        public bool RevealPressed => false;
        public bool CollectPressed => false;
        public bool PausePressed => false;
        public bool RestartPressed => false;
        public bool StartPressed => false;
        public bool VoicePressed(int index) => index == 3;
    }
}
