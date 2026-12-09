using System;
using System.Collections;
using UnityEngine;

namespace MEJA
{
    /// <summary>管理音序器的提示、音符、音效和跨场景背景音。</summary>
    public sealed class PuzzleAudio : MonoBehaviour
    {
        private SpringPuzzleConfig config;
        private AudioSource effects;
        private AudioSource menuEffects;
        private AudioSource[] backgrounds;
        private AudioSource[] sequenceSources;
        private Coroutine sequenceRoutine;
        private Coroutine fadeRoutine;
        private bool hintPlaying;

        public bool Busy { get; private set; }
        public bool Performing => Busy && !hintPlaying;
        public bool OpeningHintPlaying { get; private set; }

        /// <summary>绑定素材，并启动风、水与标题页延续下来的背景音乐。</summary>
        public void Initialize(SpringPuzzleConfig puzzleConfig)
        {
            config = puzzleConfig;
            effects = CreateSource(false);
            menuEffects = CreateSource(false);
            menuEffects.ignoreListenerPause = true;
            AudioSource music = TitleMusic.Instance != null ? TitleMusic.Instance.Source : CreateSource(true);
            if (music.clip == null)
            {
                music.clip = config.glassAmbience;
                music.Play();
            }
            backgrounds = new[] { music, CreateSource(true), CreateSource(true) };
            backgrounds[1].clip = config.waterAmbience;
            backgrounds[2].clip = config.windAmbience;
            backgrounds[1].Play();
            backgrounds[2].Play();
            sequenceSources = new[] { CreateSource(false), CreateSource(false), CreateSource(false), CreateSource(false) };
        }

        /// <summary>播放短音效或单独点击的乐段，使用素材原始音量。</summary>
        public void PlayEffect(AudioClip clip)
        {
            if (clip != null) effects.PlayOneShot(clip);
        }

        /// <summary>菜单音效在全局音频暂停时仍可播放。</summary>
        public void PlayMenuEffect(AudioClip clip)
        {
            if (clip != null) menuEffects.PlayOneShot(clip);
        }

        /// <summary>播放完整 Hint01，提示期间暂停背景音，完成后平滑恢复。</summary>
        public bool StartHint(Action onComplete)
        {
            return StartHintClip(config.hint, false, onComplete);
        }

        /// <summary>开场播放清晰旋律，完整播放后再通知关卡扣除第一次提示。</summary>
        public bool StartOpeningHint(Action onComplete)
        {
            return StartHintClip(config.fullMelody, true, onComplete);
        }

        private bool StartHintClip(AudioClip clip, bool opening, Action onComplete)
        {
            if (Busy || clip == null) return false;
            Busy = true;
            hintPlaying = true;
            OpeningHintPlaying = opening;
            PauseBackgrounds();
            sequenceRoutine = StartCoroutine(PlayHint(clip, onComplete));
            return true;
        }

        /// <summary>按 BPM 排程四段声音，最后一段结束后回调判定。</summary>
        public bool StartPerformance(AudioClip[] notes, Action onComplete)
        {
            if (Busy || notes == null || notes.Length != sequenceSources.Length || config.bpm <= 0f) return false;
            foreach (AudioClip note in notes) if (note == null) return false;
            Busy = true;
            sequenceRoutine = StartCoroutine(PlayNotes(notes, onComplete));
            return true;
        }

        /// <summary>打开菜单时中止当前乐句，允许恢复后重新操作。</summary>
        public void CancelSequence()
        {
            if (!Busy) return;
            if (sequenceRoutine != null) StopCoroutine(sequenceRoutine);
            foreach (AudioSource source in sequenceSources) source.Stop();
            sequenceRoutine = null;
            Busy = false;
            if (hintPlaying) ResumeBackgrounds(false);
            hintPlaying = false;
            OpeningHintPlaying = false;
        }

        /// <summary>通关后切换主题音乐并保留风、水环境声。</summary>
        public void PlayCompletedMusic()
        {
            backgrounds[0].Stop();
            backgrounds[0].clip = config.mainTheme;
            backgrounds[0].loop = true;
            backgrounds[0].volume = 1f;
            backgrounds[0].Play();
        }

        private IEnumerator PlayHint(AudioClip clip, Action onComplete)
        {
            double start = AudioSettings.dspTime + 0.05;
            sequenceSources[0].clip = clip;
            sequenceSources[0].PlayScheduled(start);
            double end = start + clip.length;
            while (AudioSettings.dspTime < end) yield return null;
            Busy = false;
            hintPlaying = false;
            OpeningHintPlaying = false;
            sequenceRoutine = null;
            ResumeBackgrounds(true);
            onComplete?.Invoke();
        }

        private IEnumerator PlayNotes(AudioClip[] notes, Action onComplete)
        {
            double start = AudioSettings.dspTime + 0.05;
            double interval = 60.0 / config.bpm;
            double end = start;
            for (int i = 0; i < notes.Length; i++)
            {
                double noteStart = start + i * interval;
                double noteEnd = noteStart + Math.Min(notes[i].length, 2 * interval);
                sequenceSources[i].clip = notes[i];
                sequenceSources[i].PlayScheduled(noteStart);
                sequenceSources[i].SetScheduledEndTime(noteEnd);
                end = Math.Max(end, noteEnd);
            }
            while (AudioSettings.dspTime < end) yield return null;
            Busy = false;
            sequenceRoutine = null;
            onComplete?.Invoke();
        }

        private AudioSource CreateSource(bool loop)
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = loop;
            source.spatialBlend = 0f;
            return source;
        }

        private void PauseBackgrounds()
        {
            if (fadeRoutine != null) StopCoroutine(fadeRoutine);
            foreach (AudioSource source in backgrounds) source.Pause();
        }

        private void ResumeBackgrounds(bool fade)
        {
            foreach (AudioSource source in backgrounds)
            {
                source.volume = fade ? 0f : 1f;
                source.UnPause();
            }
            if (fade) fadeRoutine = StartCoroutine(FadeBackgrounds());
        }

        private IEnumerator FadeBackgrounds()
        {
            float elapsed = 0f;
            while (elapsed < 0.6f)
            {
                elapsed += Time.deltaTime;
                foreach (AudioSource source in backgrounds) source.volume = Mathf.Clamp01(elapsed / 0.6f);
                yield return null;
            }
            foreach (AudioSource source in backgrounds) source.volume = 1f;
            fadeRoutine = null;
        }

        private void OnDestroy()
        {
            AudioListener.pause = false;
        }
    }
}
