using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MEJA
{
    /// <summary>标题页等待键盘或鼠标输入，并在淡出后进入第一关。</summary>
    public sealed class TitleEntry : MonoBehaviour
    {
        [SerializeField] private Image fadeOverlay;
        private bool starting;
        private Coroutine fadeIn;

        /// <summary>由场景创建工具绑定转场遮罩。</summary>
        public void Configure(Image overlay)
        {
            fadeOverlay = overlay;
        }

        /// <summary>进入标题页时淡入，返回标题时也使用相同过渡。</summary>
        private void Start()
        {
            fadeIn = StartCoroutine(FadeIn());
        }

        /// <summary>切换场景前锁定输入，避免一次点击重复触发。</summary>
        private void Update()
        {
            if (starting) return;

            if (GameInput.Current.StartPressed) StartCoroutine(EnterLevel());
        }

        /// <summary>标题页失去窗口焦点时暂停音乐，重新聚焦后继续播放。</summary>
        private void OnApplicationFocus(bool focused)
        {
            AudioListener.pause = !focused;
        }

        /// <summary>画面渐暗后加载第一关。</summary>
        private IEnumerator EnterLevel()
        {
            starting = true;
            if (fadeIn != null) StopCoroutine(fadeIn);
            float elapsed = 0f;
            float initialAlpha = fadeOverlay.color.a;
            while (elapsed < 0.45f)
            {
                elapsed += Time.unscaledDeltaTime;
                fadeOverlay.color = new Color(0f, 0f, 0f, Mathf.Lerp(initialAlpha, 1f, Mathf.Clamp01(elapsed / 0.45f)));
                yield return null;
            }

            V03.GameFlow.OpenMenu();
        }

        private IEnumerator FadeIn()
        {
            float elapsed = 0f;
            fadeOverlay.color = Color.black;
            while (elapsed < 0.45f)
            {
                elapsed += Time.unscaledDeltaTime;
                fadeOverlay.color = new Color(0f, 0f, 0f, 1f - Mathf.Clamp01(elapsed / 0.45f));
                yield return null;
            }
            fadeOverlay.color = Color.clear;
            fadeIn = null;
        }
    }
}
