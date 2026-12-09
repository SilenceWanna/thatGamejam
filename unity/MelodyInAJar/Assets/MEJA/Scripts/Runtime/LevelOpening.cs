using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace MEJA
{
    /// <summary>进入第一关时淡入画面；开场旋律由音序器统一管理。</summary>
    public sealed class LevelOpening : MonoBehaviour
    {
        [SerializeField] private Image fadeOverlay;
        /// <summary>由场景创建工具绑定转场遮罩。</summary>
        public void Configure(Image overlay)
        {
            fadeOverlay = overlay;
        }

        /// <summary>场景开始时逐渐显示关卡。</summary>
        private IEnumerator Start()
        {
            float elapsed = 0f;
            while (elapsed < 0.45f)
            {
                elapsed += Time.unscaledDeltaTime;
                fadeOverlay.color = new Color(0f, 0f, 0f, 1f - Mathf.Clamp01(elapsed / 0.45f));
                yield return null;
            }
        }

    }
}
