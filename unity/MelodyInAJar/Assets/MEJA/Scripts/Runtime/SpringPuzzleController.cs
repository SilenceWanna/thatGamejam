using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MEJA
{
    /// <summary>连接春季关卡的显现、收集、音序器、音频和通关画面。</summary>
    public sealed class SpringPuzzleController : MonoBehaviour
    {
        [SerializeField] private SpringPuzzleConfig config;
        [SerializeField] private SpringPlayerMotor player;
        [SerializeField] private Material spriteMaterial;

        private readonly Dictionary<SoundFragment, SpriteRenderer> markers = new Dictionary<SoundFragment, SpriteRenderer>();
        private readonly Dictionary<SoundFragment, SpriteRenderer> markerGlows = new Dictionary<SoundFragment, SpriteRenderer>();
        private Texture2D glowTexture;
        private Sprite glowSprite;
        private PuzzleProgress progress;
        private PuzzleAudio audioService;
        private PuzzleUi ui;
        private SpringRestoration restoration;
        private Transform cloud;
        private SoundFragment? nearby;
        private bool paused;
        private bool pausedForFocus;
        private bool leaving;

        public PuzzleProgress Progress => progress;
        public PuzzleAudio Audio => audioService;
        public SpringPuzzleConfig Config => config;
        public bool IsPaused => paused;
        public bool IsLocked => paused || leaving || audioService.Performing || progress.Completed;

        /// <summary>由编辑器工具绑定本关配置、角色和精灵材质。</summary>
        public void Configure(SpringPuzzleConfig levelConfig, SpringPlayerMotor levelPlayer, Material material)
        {
            config = levelConfig;
            player = levelPlayer;
            spriteMaterial = material;
        }

        /// <summary>开始新的一局，建立声音图标、常驻界面和各条音轨。</summary>
        private void Start()
        {
            progress = new PuzzleProgress(config.correctOrder, config.maximumHints);
            audioService = gameObject.AddComponent<PuzzleAudio>();
            audioService.Initialize(config);
            restoration = gameObject.AddComponent<SpringRestoration>();
            restoration.Initialize(config);
            GameObject cloudObject = GameObject.Find("v2Cloud");
            cloud = cloudObject != null ? cloudObject.transform : null;
            CreateMarkers();
            ui = gameObject.AddComponent<PuzzleUi>();
            ui.Initialize(this);
            audioService.StartOpeningHint(() => { progress.UseHint(); ui.Refresh(); });
            ui.Refresh();
        }

        /// <summary>F 显现所有音符，E 收集范围内最近的已显现音符。</summary>
        private void Update()
        {
            if (progress == null || leaving || pausedForFocus) return;
            IGameInputSource input = GameInput.Current;
            if (input.PausePressed) { ReturnToModeMenu(); return; }
            if (input.RestartPressed) { RestartPractice(); return; }
            if (paused)
            {
                return;
            }
            if (input.RevealPressed && progress.Reveal())
            {
                foreach (SpriteRenderer marker in markers.Values) marker.enabled = true;
                foreach (SpriteRenderer glow in markerGlows.Values) glow.enabled = true;
                player.PlayInteraction(false);
                audioService.PlayEffect(config.scan);
                RevealPulse.Show(player.transform.position, spriteMaterial);
            }
            if (input.CollectPressed && nearby.HasValue) Collect(nearby.Value);
        }

        /// <summary>让雨滴跟随云朵，并将唯一的收集提示放在最近的声音旁。</summary>
        private void LateUpdate()
        {
            if (progress == null || paused || leaving) return;
            nearby = null;
            float nearestDistance = 1.1f;
            Vector3 playerCenter = player.transform.position + Vector3.up * 0.345f;
            foreach (SpringPuzzleConfig.Fragment fragment in config.fragments)
            {
                SpriteRenderer marker = markers[fragment.id];
                if (fragment.followsCloud && cloud != null && !progress.HasCollected(fragment.id))
                    marker.transform.position = cloud.position;
                if (!progress.Revealed || progress.HasCollected(fragment.id)) continue;
                float distance = Vector2.Distance(playerCenter, marker.transform.position);
                if (distance <= nearestDistance)
                {
                    nearestDistance = distance;
                    nearby = fragment.id;
                }
            }
            ui.UpdatePrompts(!progress.Revealed, player.transform.position,
                nearby.HasValue ? markers[nearby.Value].transform.position : (Vector3?)null);
        }

        /// <summary>播放提示音并扣除独立的三次提示额度。</summary>
        public void HearHint()
        {
            if (paused || progress.Completed || audioService.Busy) return;
            if (progress.HintsRemaining == 0)
            {
                audioService.PlayEffect(config.hintDenied);
                return;
            }
            if (audioService.StartHint(() => ui.Refresh()))
            {
                progress.UseHint();
                audioService.PlayEffect(config.hintClick);
                ui.Refresh();
            }
        }

        /// <summary>演奏当前四拍，只有完整播放后才判定。</summary>
        public void Perform()
        {
            if (paused || audioService.Busy || !progress.CanPerform()) return;
            AudioClip[] notes = new AudioClip[progress.SlotCount];
            for (int i = 0; i < notes.Length; i++) notes[i] = config.GetFragment(progress.GetSlot(i).Value).note;
            if (audioService.StartPerformance(notes, OnPerformanceFinished))
            {
                audioService.PlayEffect(config.confirm);
                ui.Refresh();
            }
        }

        /// <summary>底栏重置只清空当前排列。</summary>
        public void ResetArrangement()
        {
            if (paused || audioService.Performing) return;
            progress.Clear();
            audioService.PlayEffect(config.cancel);
            ui.ClearSelection();
            ui.Refresh();
        }

        /// <summary>暂停时保留开场提示的进度，其余演奏按原规则取消。</summary>
        public void OpenMenu()
        {
            if (paused) return;
            if (!audioService.OpeningHintPlaying) audioService.CancelSequence();
            audioService.PlayMenuEffect(config.click);
            paused = true;
            player.SetInputEnabled(false);
            AudioListener.pause = true;
            Time.timeScale = 0f;
            ui.ShowMenu(true);
            ui.Refresh();
        }

        /// <summary>继续游戏时恢复声音、角色和场景时间。</summary>
        public void ContinueGame()
        {
            if (!paused) return;
            Time.timeScale = 1f;
            AudioListener.pause = false;
            paused = false;
            player.SetInputEnabled(true);
            audioService.PlayEffect(config.click);
            ui.ShowMenu(false);
            ui.Refresh();
        }

        /// <summary>切到其他窗口时暂停关卡与声音；返回后恢复，暂停菜单仍保持暂停。</summary>
        private void OnApplicationFocus(bool focused)
        {
            if (progress == null || leaving) return;
            if (!focused)
            {
                if (paused || pausedForFocus) return;
                pausedForFocus = true;
                player.SetInputEnabled(false);
                Time.timeScale = 0f;
                AudioListener.pause = true;
            }
            else if (pausedForFocus)
            {
                pausedForFocus = false;
                if (paused) return;
                Time.timeScale = 1f;
                AudioListener.pause = false;
                player.SetInputEnabled(true);
            }
        }

        /// <summary>返回标题时结束本局，并使标题背景音乐从头开始。</summary>
        public void ReturnToTitle()
        {
            if (leaving) return;
            leaving = true;
            Time.timeScale = 1f;
            AudioListener.pause = false;
            paused = false;
            audioService.CancelSequence();
            audioService.PlayMenuEffect(config.click);
            player.SetInputEnabled(false);
            ui.ShowMenu(false);
            StartCoroutine(FadeToTitle());
        }

        /// <summary>返回 V0.3 模式页，保留本次运行的解锁状态。</summary>
        public void ReturnToModeMenu()
        {
            if (leaving) return;
            PrepareToLeave();
            StartCoroutine(FadeAndLeave(false));
        }

        /// <summary>重新开始基础练习，不清除已经解锁的模式。</summary>
        public void RestartPractice()
        {
            if (leaving) return;
            PrepareToLeave();
            StartCoroutine(FadeAndLeave(true));
        }

        private void PrepareToLeave()
        {
            leaving = true; Time.timeScale = 1f; AudioListener.pause = false; paused = false; pausedForFocus = false;
            audioService.CancelSequence(); audioService.PlayMenuEffect(config.click); player.SetInputEnabled(false); ui.ShowMenu(false);
        }

        private IEnumerator FadeAndLeave(bool restart)
        {
            GameObject overlayObject = GameObject.Find("转场遮罩");
            Image overlay = overlayObject != null ? overlayObject.GetComponent<Image>() : null;
            float elapsed = 0f;
            while (elapsed < 0.45f)
            {
                elapsed += Time.unscaledDeltaTime;
                if (overlay != null) overlay.color = new Color(0f,0f,0f,Mathf.Clamp01(elapsed / 0.45f));
                yield return null;
            }
            if (restart) V03.GameFlow.OpenPractice(); else V03.GameFlow.OpenMenu();
        }

        /// <summary>从暂停菜单退出独立游戏；在编辑器中停止播放模式。</summary>
        public void QuitGame()
        {
            if (leaving) return;
            audioService.PlayMenuEffect(config.click);
            Time.timeScale = 1f;
            AudioListener.pause = false;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private IEnumerator FadeToTitle()
        {
            GameObject overlayObject = GameObject.Find("转场遮罩");
            Image overlay = overlayObject != null ? overlayObject.GetComponent<Image>() : null;
            float elapsed = 0f;
            while (elapsed < 0.45f)
            {
                elapsed += Time.unscaledDeltaTime;
                if (overlay != null) overlay.color = new Color(0f, 0f, 0f, Mathf.Clamp01(elapsed / 0.45f));
                yield return null;
            }
            if (TitleMusic.Instance != null) Destroy(TitleMusic.Instance.gameObject);
            SceneManager.LoadScene("Title");
        }

        private void CreateMarkers()
        {
            glowSprite = CreateGlowSprite();
            foreach (SpringPuzzleConfig.Fragment fragment in config.fragments)
            {
                GameObject marker = new GameObject("声音 " + fragment.id, typeof(SpriteRenderer));
                marker.transform.SetParent(transform, false);
                marker.transform.position = SpringLevelLayout.ToWorld(fragment.position.x, fragment.position.y);
                SpriteRenderer renderer = marker.GetComponent<SpriteRenderer>();
                renderer.sprite = fragment.icon;
                renderer.sharedMaterial = spriteMaterial;
                renderer.sortingOrder = 45;
                float size = Mathf.Max(fragment.icon.bounds.size.x, fragment.icon.bounds.size.y);
                marker.transform.localScale = Vector3.one * (0.48f / size);
                renderer.enabled = false;
                markers.Add(fragment.id, renderer);

                GameObject glowObject = new GameObject("声音光晕", typeof(SpriteRenderer));
                glowObject.transform.SetParent(marker.transform, false);
                SpriteRenderer glow = glowObject.GetComponent<SpriteRenderer>();
                glow.sprite = glowSprite;
                glow.sharedMaterial = spriteMaterial;
                glow.sortingOrder = renderer.sortingOrder - 1;
                glow.color = SpringPuzzleConfig.GetFragmentGlowColor(fragment.id);
                glowObject.transform.localScale = Vector3.one * (0.56f / (marker.transform.localScale.x * glowSprite.bounds.size.x));
                glow.enabled = false;
                markerGlows.Add(fragment.id, glow);
            }
        }

        /// <summary>为四个声音共用一张圆形贴图，避免额外依赖美术资源。</summary>
        private Sprite CreateGlowSprite()
        {
            const int size = 64;
            glowTexture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            glowTexture.name = "声音光晕贴图";
            glowTexture.wrapMode = TextureWrapMode.Clamp;
            Color[] pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float distance = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(size / 2f, size / 2f));
                pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(size / 2f - distance));
            }
            glowTexture.SetPixels(pixels);
            glowTexture.Apply();
            return Sprite.Create(glowTexture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        private void Collect(SoundFragment id)
        {
            if (!progress.Collect(id)) return;
            player.PlayInteraction(true);
            audioService.PlayEffect(config.collect);
            audioService.PlayEffect(config.GetFragment(id).note);
            StartCoroutine(FadeCollectedMarker(markers[id], markerGlows[id]));
            nearby = null;
            ui.Refresh();
        }

        /// <summary>收集时图标与光晕一起上浮、缩小并淡出。</summary>
        private IEnumerator FadeCollectedMarker(SpriteRenderer marker, SpriteRenderer glow)
        {
            Vector3 start = marker.transform.position;
            Vector3 scale = marker.transform.localScale;
            Color glowColor = glow.color;
            float elapsed = 0f;
            while (elapsed < 0.28f)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / 0.28f);
                marker.transform.position = start + Vector3.up * (0.34f * t);
                marker.transform.localScale = scale * Mathf.Lerp(1f, 0.7f, t);
                marker.color = new Color(1f, 1f, 1f, 1f - t);
                glow.color = new Color(glowColor.r, glowColor.g, glowColor.b, glowColor.a * (1f - t));
                yield return null;
            }
            marker.enabled = false;
            glow.enabled = false;
        }

        private void OnPerformanceFinished()
        {
            if (progress.FinishPerformance())
            {
                V03.ModeProgress.CompletePractice();
                ui.ShowRhythmUnlocked();
                audioService.PlayCompletedMusic();
                audioService.PlayEffect(config.correct);
                audioService.PlayEffect(config.RestoredMelody);
                restoration.Restore();
            }
            else audioService.PlayEffect(config.wrong);
            ui.Refresh();
        }

        private void OnDestroy()
        {
            if (glowSprite != null) Destroy(glowSprite);
            if (glowTexture != null) Destroy(glowTexture);
            if (paused || pausedForFocus)
            {
                Time.timeScale = 1f;
                AudioListener.pause = false;
            }
        }
    }
}
