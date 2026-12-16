using UnityEngine;
using UnityEngine.UI;

namespace MEJA.V03
{
    public enum TimbrePreset { Original, Bright, Dark }

    /// <summary>四声部灰盒演奏台：触发、音量、静音、独奏与三种音色预设。</summary>
    public sealed class FreePlayMixer : MonoBehaviour
    {
        private sealed class Voice
        {
            public AudioSource source;
            public AudioLowPassFilter lowPass;
            public AudioHighPassFilter highPass;
            public float volume;
            public bool muted;
            public bool selected;
            public TimbrePreset preset;
            public Button selectButton,triggerButton,muteButton,soloButton,originalButton,brightButton,darkButton;
            public Slider volumeSlider;
            public Text presetLabel;
        }

        private GrayboxConfig config;
        private GrayboxUi ui;
        private Voice[] voices;
        private int voiceCount=1, solo=-1, displayedPresetVoice;
        private SpectrumAnalyzer analyzer;
        // 频谱位于声部面板上沿和难度按钮之间，强音时也保留按键间距。
        private const float BarBaseY = 161f;
        private const float BarRange = 70f;
        private readonly Image[] spectrumBars=new Image[SpectrumAnalyzer.BandCount];
        private LineRenderer eqLine;
        private Text voiceCountLabel, voiceSelectionHint;

        public int VoiceCount => voiceCount;
        public int SoloVoice => solo;
        public int SelectedVoiceCount { get; private set; }

        /// <summary>查询某个声部是否已选入当前演奏组合。</summary>
        public bool IsVoiceSelected(int index) => voices!=null && index>=0 && index<voices.Length && voices[index].selected;

        /// <summary>绑定四条声部、滤波器和界面，并进入 Easy 档位。</summary>
        public void Initialize(GrayboxConfig settings, GrayboxUi panel)
        {
            config=settings; ui=panel;
            if (!config.ValidateVoices(out string error))
            {
                ui.Label("缺少声部","演奏配置错误："+error,0,0,1100,80,26);
                ui.Button("返回模式","返回模式选择",0,-100,300,50,GameFlow.OpenMenu); enabled=false; return;
            }
            voices=new Voice[4];
            for(int i=0;i<voices.Length;i++)
            {
                GameObject obj=new GameObject("声部音源 "+(i+1),typeof(AudioSource),typeof(AudioLowPassFilter),typeof(AudioHighPassFilter)); obj.transform.SetParent(transform,false);
                AudioSource source=obj.GetComponent<AudioSource>(); source.playOnAwake=false; source.spatialBlend=0;
                Voice voice=new Voice {source=source,lowPass=obj.GetComponent<AudioLowPassFilter>(),highPass=obj.GetComponent<AudioHighPassFilter>(),volume=Mathf.Clamp01(config.voices[i].volume)};
                voice.preset=config.voices[i].defaultPreset;
                voice.highPass.enabled=voice.preset==TimbrePreset.Bright; voice.highPass.cutoffFrequency=500f;
                voice.lowPass.enabled=voice.preset==TimbrePreset.Dark; voice.lowPass.cutoffFrequency=1600f;
                voices[i]=voice;
            }
            analyzer=SpectrumAnalyzer.ForListenerMix();
            BuildUi(); SelectDifficulty(DifficultyTier.Easy);
        }

        /// <summary>按难度配置选择声部数量，缺少配置时回退到 1、2、4。</summary>
        public void SelectDifficulty(DifficultyTier tier)
        {
            DifficultyConfig setting=config.GetDifficulty(tier);
            int count=setting!=null ? setting.voiceCount : tier==DifficultyTier.Easy ? 1 : tier==DifficultyTier.Middle ? 2 : 4;
            SetVoiceCount(count==1 || count==2 || count==4 ? count : 1);
        }

        /// <summary>切换 1、2、4 声部上限，保留可容纳的选择并补足默认声部。</summary>
        public void SetVoiceCount(int count)
        {
            if (voices==null || (count!=1 && count!=2 && count!=4)) return;
            voiceCount=count;
            int kept=0;
            for(int i=0;i<voices.Length;i++)
            {
                if(!voices[i].selected) continue;
                if(kept<count) kept++;
                else { voices[i].selected=false; voices[i].source.Stop(); }
            }
            for(int i=0;i<voices.Length && kept<count;i++)
                if(!voices[i].selected) { voices[i].selected=true; kept++; }
            SelectedVoiceCount=kept;
            RefreshSelection("点击声部名称可选择声音");
        }

        /// <summary>选择任意声部；单声部直接替换，其他档位满额时先取消已有选择。</summary>
        public bool ToggleVoiceSelection(int index)
        {
            if(voices==null || index<0 || index>=voices.Length) return false;
            if(voices[index].selected)
            {
                if(SelectedVoiceCount<=1) { RefreshSelection("请至少保留一个声部"); return false; }
                voices[index].selected=false; voices[index].source.Stop(); SelectedVoiceCount--;
            }
            else
            {
                if(SelectedVoiceCount>=voiceCount)
                {
                    if(voiceCount!=1) { RefreshSelection("已选满，请先取消一个声部"); return false; }
                    for(int i=0;i<voices.Length;i++)
                        if(voices[i].selected) { voices[i].selected=false; voices[i].source.Stop(); SelectedVoiceCount--; }
                }
                voices[index].selected=true; SelectedVoiceCount++;
            }
            RefreshSelection("点击声部名称可选择声音");
            return true;
        }

        /// <summary>让选择结果、可用控件、独奏状态和混音保持一致。</summary>
        private void RefreshSelection(string hint)
        {
            if(solo>=0 && !voices[solo].selected) solo=-1;
            if(!voices[displayedPresetVoice].selected)
                for(int i=0;i<voices.Length;i++) if(voices[i].selected) { displayedPresetVoice=i; break; }
            voiceCountLabel.text=$"已选 {SelectedVoiceCount} / {voiceCount} 声部";
            voiceSelectionHint.text=hint;
            for(int i=0;i<voices.Length;i++)
            {
                Voice voice=voices[i]; bool selected=voice.selected;
                voice.selectButton.GetComponentInChildren<Text>(true).text=(selected ? "[已选] " : "选用 ")+config.voices[i].label+" ["+config.voices[i].keyNumber+"]";
                voice.triggerButton.interactable=selected; voice.volumeSlider.interactable=selected;
                voice.muteButton.interactable=selected; voice.soloButton.interactable=selected;
                voice.originalButton.interactable=selected; voice.brightButton.interactable=selected; voice.darkButton.interactable=selected;
            }
            ApplyMix(); DrawEq();
        }

        /// <summary>播放配置中的对应声部，数字键和界面按钮共用此入口。</summary>
        public bool Trigger(int index)
        {
            if (!Valid(index) || config.voices[index].clip==null) return false;
            voices[index].source.PlayOneShot(config.voices[index].clip); return true;
        }

        /// <summary>音量只由玩家操作改变；默认使用配置中的素材音量。</summary>
        public void SetVolume(int index,float volume)
        {
            if(!Valid(index)) return; voices[index].volume=Mathf.Clamp01(volume); ApplyMix();
        }
        /// <summary>切换单条声部的静音状态。</summary>
        public void ToggleMute(int index) { if(!Valid(index)) return; voices[index].muted=!voices[index].muted; ApplyMix(); }
        /// <summary>切换独奏声部，再次点击同一声部时取消独奏。</summary>
        public void ToggleSolo(int index) { if(!Valid(index)) return; solo=solo==index ? -1:index; ApplyMix(); }

        /// <summary>原声关闭滤波；Bright 和 Dark 使用不同的高通或低通预设。</summary>
        public void SetPreset(int index,TimbrePreset preset)
        {
            if(!Valid(index)) return;
            Voice voice=voices[index]; voice.preset=preset; displayedPresetVoice=index;
            voice.highPass.enabled=preset==TimbrePreset.Bright; voice.highPass.cutoffFrequency=500f;
            voice.lowPass.enabled=preset==TimbrePreset.Dark; voice.lowPass.cutoffFrequency=1600f;
            voice.presetLabel.text="音色："+preset; DrawEq();
        }

        private bool Valid(int index) => IsVoiceSelected(index);
        /// <summary>组合声部开关、静音、独奏和音量，刷新各音源与按钮。</summary>
        private void ApplyMix()
        {
            for(int i=0;i<voices.Length;i++)
            {
                Voice voice=voices[i]; voice.source.volume=voice.volume;
                voice.source.mute=!voice.selected || voice.muted || (solo>=0 && solo!=i);
                voice.muteButton.GetComponentInChildren<Text>(true).text=voice.muted ? "取消静音" : "静音";
                voice.soloButton.GetComponentInChildren<Text>(true).text=solo==i ? "取消独奏" : "独奏";
            }
        }

        /// <summary>读取演奏按键，并刷新最终混音的实时频谱。</summary>
        private void Update()
        {
            if (voices==null) return;
            IGameInputSource input=GameInput.Current;
            if(input.PausePressed) { GameFlow.OpenMenu(); return; }
            if(input.RestartPressed) { GameFlow.RetryGraybox(); return; }
            if(input is IVoiceInputSource voiceInput) for(int i=0;i<voices.Length;i++) if(voiceInput.VoicePressed(config.voices[i].keyNumber-1)) Trigger(i);
            analyzer.Update(Time.deltaTime);
            for(int i=0;i<spectrumBars.Length;i++)
            {
                RectTransform rect=spectrumBars[i].rectTransform; float height=4f+analyzer.Bands[i]*BarRange;
                rect.sizeDelta=new Vector2(12,height); rect.anchoredPosition=new Vector2(-310+i*20,BarBaseY+height*.5f);
            }
        }

        private void BuildUi()
        {
            ui.Label("演奏标题","自由演奏 · 灰盒",0,320,900,48,32);
            voiceCountLabel=ui.Label("声部档位","",380,265,260,36,22);
            ui.Button("单声部","Easy 1",-280,265,130,40,()=>SelectDifficulty(DifficultyTier.Easy));
            ui.Button("双声部","Middle 2",-130,265,130,40,()=>SelectDifficulty(DifficultyTier.Middle));
            ui.Button("四声部","Hard 4",20,265,130,40,()=>SelectDifficulty(DifficultyTier.Hard));
            ui.Label("频谱说明","实时频谱  ·  125 Hz → 16 kHz",0,138,800,28,18);
            for(int i=0;i<spectrumBars.Length;i++)
                spectrumBars[i]=ui.Panel("频段 "+(i+1),-310+i*20,BarBaseY+2,12,4,Color.HSVToRGB(Mathf.Lerp(0f,.76f,(float)i/(spectrumBars.Length-1)),.75f,1f));
            for(int i=0;i<voices.Length;i++)
            {
                int index=i; float x=-450+i*300;
                Image box=ui.Panel("声部面板 "+(i+1),x,-40,280,310,new Color(.1f,.17f,.2f,.92f));
                voices[i].selectButton=ui.Button("选择声部 "+i,"",0,125,250,38,()=>ToggleVoiceSelection(index),box.transform);
                voices[i].triggerButton=ui.Button("触发 "+i,"触发",0,75,230,45,()=>Trigger(index),box.transform);
                ui.Label("音量标签","音量",-92,27,70,30,18,box.transform);
                voices[i].volumeSlider=ui.Slider("音量 "+i,30,27,155,voices[i].volume,v=>SetVolume(index,v),box.transform);
                voices[i].muteButton=ui.Button("静音 "+i,"静音",-60,-25,112,42,()=>ToggleMute(index),box.transform);
                voices[i].soloButton=ui.Button("独奏 "+i,"独奏",60,-25,112,42,()=>ToggleSolo(index),box.transform);
                voices[i].presetLabel=ui.Label("预设 "+i,"音色："+voices[i].preset,0,-70,240,30,18,box.transform);
                voices[i].originalButton=ui.Button("原声 "+i,"原声",-82,-115,76,40,()=>SetPreset(index,TimbrePreset.Original),box.transform);
                voices[i].brightButton=ui.Button("明亮 "+i,"明亮",0,-115,76,40,()=>SetPreset(index,TimbrePreset.Bright),box.transform);
                voices[i].darkButton=ui.Button("低沉 "+i,"低沉",82,-115,76,40,()=>SetPreset(index,TimbrePreset.Dark),box.transform);
            }
            voiceSelectionHint=ui.Label("声部选择提示","",0,-207,900,24,17);
            ui.Label("预设曲线说明","预设曲线（示意）",0,-235,430,30,17);
            GameObject graph=new GameObject("音色预设曲线",typeof(LineRenderer)); graph.transform.SetParent(transform,false);
            eqLine=graph.GetComponent<LineRenderer>(); eqLine.sharedMaterial=config.lineMaterial; eqLine.useWorldSpace=true; eqLine.positionCount=3;
            eqLine.widthMultiplier=.035f; eqLine.startColor=eqLine.endColor=new Color(.7f,.95f,.85f); eqLine.sortingOrder=4;
            ui.Button("返回模式","Esc 返回模式",-475,-310,250,45,GameFlow.OpenMenu);
            ui.Button("重置演奏","R 重置演奏",475,-310,250,45,GameFlow.RetryGraybox);
        }

        private void DrawEq()
        {
            if(eqLine==null||voices==null) return;
            TimbrePreset preset=voices[displayedPresetVoice].preset;
            float low=preset==TimbrePreset.Bright ? -.18f : 0f;
            float high=preset==TimbrePreset.Dark ? -.18f : 0f;
            eqLine.SetPosition(0,new Vector3(-1.6f,-3.45f+low,0)); eqLine.SetPosition(1,new Vector3(0,-3.45f,0)); eqLine.SetPosition(2,new Vector3(1.6f,-3.45f+high,0));
        }
    }
}
