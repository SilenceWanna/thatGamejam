using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MEJA.V03
{
    /// <summary>根据本次运行的页面创建模式菜单、节奏跑图或自由演奏。</summary>
    public sealed class GrayboxBootstrap : MonoBehaviour
    {
        private GrayboxConfig config;
        private GrayboxUi ui;
        private bool suspendedForFocus;

        private void Awake()
        {
            if (Camera.main == null)
            {
                GameObject cameraObject = new GameObject("灰盒摄像机", typeof(Camera), typeof(AudioListener));
                cameraObject.tag = "MainCamera";
                Camera camera = cameraObject.GetComponent<Camera>(); camera.orthographic = true;
                camera.orthographicSize = 4.5f; camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(.04f,.08f,.12f); camera.transform.position = new Vector3(0,0,-10);
            }
        }

        private void Start()
        {
            config = Resources.Load<GrayboxConfig>("V03/GrayboxConfig");
            ui = gameObject.AddComponent<GrayboxUi>(); ui.Initialize();
            if (config == null)
            {
                ui.Label("配置缺失", "未找到 V0.3 灰盒配置，请检查 Resources/V03/GrayboxConfig。", 0, 0, 1050, 80, 28);
                ui.Button("返回标题", "返回标题", 0, -100, 260, 54, GameFlow.OpenTitle);
                return;
            }
            if (ModeProgress.Page == GrayboxPage.Menu) ShowMenu();
            else
            {
                if (TitleMusic.Instance != null) TitleMusic.Instance.Source.Pause();
                if (ModeProgress.Page == GrayboxPage.Rhythm) gameObject.AddComponent<RhythmLevel>().Initialize(config, ui);
                else gameObject.AddComponent<FreePlayMixer>().Initialize(config, ui);
            }
        }

        /// <summary>显示解锁状态；测试人员可用 Debug Unlock 跳过前置流程。</summary>
        private void ShowMenu()
        {
            RestoreMenuMusic();
            ui.Label("标题", "MEJA  V0.3 灰盒",0,260,800,65,40);
            ui.Label("说明", "选择模式 · 本次运行内保存解锁状态",0,205,900,40,21);
            ui.Button("基础练习", ModeProgress.PracticeCompleted ? "基础练习  ·  已完成" : "基础练习",0,100,440,68,GameFlow.OpenPractice);
            Button rhythm = ui.Button("节奏跑图", ModeProgress.RhythmUnlocked ? "节奏跑图" : "节奏跑图  ·  锁定",0,10,440,68,GameFlow.OpenRhythm);
            rhythm.interactable = ModeProgress.RhythmUnlocked;
            Button free = ui.Button("自由演奏", ModeProgress.FreePlayUnlocked ? "自由演奏" : "自由演奏  ·  锁定",0,-80,440,68,GameFlow.OpenFreePlay);
            free.interactable = ModeProgress.FreePlayUnlocked;
            ui.Button("调试解锁", "Debug Unlock",0,-177,230,48,() => { ModeProgress.DebugUnlock(); GameFlow.OpenMenu(); });
            ui.Button("返回标题", "返回标题",-490,-300,210,48,GameFlow.OpenTitle);
            ui.Label("版本提示", "灰盒样板 · R 重试 · Esc 返回模式选择",0,-290,800,35,18);
        }

        /// <summary>从跑图、演奏或练习返回时恢复玻璃背景音。</summary>
        private static void RestoreMenuMusic()
        {
            TitleAudioReference reference = Resources.Load<TitleAudioReference>("TitleAudioReference");
            AudioClip clip = reference != null && reference.config != null ? reference.config.glassAmbience : null;
            if (clip == null) return;
            if (TitleMusic.Instance == null)
            {
                GameObject item = new GameObject("标题背景音乐",typeof(AudioSource));
                AudioSource source = item.GetComponent<AudioSource>(); source.clip = clip; source.loop = true; source.playOnAwake = false;
                item.AddComponent<TitleMusic>(); source.Play(); return;
            }
            AudioSource music = TitleMusic.Instance.Source;
            if (music.clip != clip) { music.Stop(); music.clip = clip; music.loop = true; music.Play(); }
            else { music.UnPause(); if (!music.isPlaying) music.Play(); }
        }

        /// <summary>离开游戏窗口时暂停 DSP 和物理；返回后从原位置继续。</summary>
        private void OnApplicationFocus(bool focused)
        {
            if (!focused && !suspendedForFocus)
            {
                suspendedForFocus=true; Time.timeScale=0f; AudioListener.pause=true;
            }
            else if (focused && suspendedForFocus)
            {
                suspendedForFocus=false; Time.timeScale=1f; AudioListener.pause=false;
            }
        }

        private void OnDestroy()
        {
            if (suspendedForFocus) { Time.timeScale=1f; AudioListener.pause=false; }
        }
    }
}
