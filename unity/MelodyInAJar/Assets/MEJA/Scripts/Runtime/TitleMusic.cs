using UnityEngine;

namespace MEJA
{
    /// <summary>让标题背景音乐延续到第一关。</summary>
    public sealed class TitleMusic : MonoBehaviour
    {
        public static TitleMusic Instance { get; private set; }
        public AudioSource Source => GetComponent<AudioSource>();

        /// <summary>跨场景保留音源，避免切场景时重新开始播放。</summary>
        private void Awake()
        {
            if (Instance != null && Instance != this) Destroy(Instance.gameObject);
            Instance = this;
            ApplyConfiguredClip();
            DontDestroyOnLoad(gameObject);
        }

        /// <summary>优先使用关卡配置中的背景音乐，未配置时保留标题场景原有音频。</summary>
        private void ApplyConfiguredClip()
        {
            TitleAudioReference reference = Resources.Load<TitleAudioReference>("TitleAudioReference");
            AudioClip clip = reference != null && reference.config != null ? reference.config.glassAmbience : null;
            AudioSource source = Source;
            if (source == null || clip == null || source.clip == clip) return;
            bool shouldPlay = source.playOnAwake || source.isPlaying;
            source.Stop();
            source.clip = clip;
            if (shouldPlay) source.Play();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }
    }
}
