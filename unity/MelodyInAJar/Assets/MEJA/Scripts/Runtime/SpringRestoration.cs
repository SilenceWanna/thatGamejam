using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MEJA
{
    /// <summary>答对后将冻结场景渐变为春季画面，并逐渐融化地面积雪。</summary>
    public sealed class SpringRestoration : MonoBehaviour
    {
        private readonly List<SpriteRenderer> restoredLayers = new List<SpriteRenderer>();
        private readonly List<SpriteRenderer> frozenLayers = new List<SpriteRenderer>();
        private SpriteRenderer snow;
        private SpriteRenderer sceneLight;
        private SpriteRenderer restoredNest;
        private Sprite[] nestAnimationFrames;
        private bool restorationStarted;

        /// <summary>根据同名冻结图层创建恢复贴图，保持原来的位置和尺寸。</summary>
        public void Initialize(SpringPuzzleConfig config)
        {
            AddLayer("冰冻背景", config.backgroundRestored);
            AddLayer("v2MidgroundFrozen", config.midgroundRestored);
            AddLayer("v2TreeFrozen", config.treeRestored);
            AddLayer("v2ArchFrozen", config.archRestored);
            restoredNest = AddLayer("v2NestFrozen", config.nestRestored);
            nestAnimationFrames = GetNestFrames(config.nestAnimationFrames);
            AddLayer("v2FlowersFrozen", config.flowersRestored);
            AddLayer("v2GroundFrozen", config.groundRestored);
            GameObject snowObject = GameObject.Find("v2SnowFrozen");
            GameObject lightObject = GameObject.Find("v2Light");
            snow = snowObject != null ? snowObject.GetComponent<SpriteRenderer>() : null;
            sceneLight = lightObject != null ? lightObject.GetComponent<SpriteRenderer>() : null;
        }

        /// <summary>开始一次春季恢复过渡。</summary>
        public void Restore()
        {
            if (restorationStarted) return;
            restorationStarted = true;
            StartCoroutine(FadeToSpring());
            if (restoredNest != null && nestAnimationFrames != null) StartCoroutine(AnimateNest());
        }

        private SpriteRenderer AddLayer(string frozenName, Sprite sprite)
        {
            GameObject original = GameObject.Find(frozenName);
            if (original == null || sprite == null) return null;
            SpriteRenderer frozen = original.GetComponent<SpriteRenderer>();
            if (frozen == null || frozen.sprite == null) return null;
            GameObject replacement = new GameObject(frozenName + "恢复", typeof(SpriteRenderer));
            replacement.transform.SetParent(original.transform.parent, false);
            replacement.transform.localPosition = original.transform.localPosition;
            replacement.transform.localRotation = original.transform.localRotation;
            Vector3 scale = original.transform.localScale;
            replacement.transform.localScale = new Vector3(
                scale.x * frozen.sprite.bounds.size.x / sprite.bounds.size.x,
                scale.y * frozen.sprite.bounds.size.y / sprite.bounds.size.y, scale.z);
            SpriteRenderer renderer = replacement.GetComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sharedMaterial = frozen.sharedMaterial;
            renderer.sortingOrder = frozen.sortingOrder + 1;
            renderer.color = new Color(1f, 1f, 1f, 0f);
            restoredLayers.Add(renderer);
            frozenLayers.Add(frozen);
            return renderer;
        }

        /// <summary>优先使用关卡配置中的动画帧，未配置时使用随游戏提供的默认图片。</summary>
        private static Sprite[] GetNestFrames(Sprite[] configured)
        {
            if (configured != null && configured.Length == 5 && System.Array.TrueForAll(configured, frame => frame != null))
                return configured;
            Sprite[] defaults = new Sprite[5];
            for (int i = 0; i < defaults.Length; i++)
            {
                defaults[i] = Resources.Load<Sprite>("NestAnimation/NestFrame" + (i + 1));
                if (defaults[i] == null) return null;
            }
            return defaults;
        }

        /// <summary>春季画面出现后，小鸟探头一次，然后回到初始姿态。</summary>
        private IEnumerator AnimateNest()
        {
            yield return new WaitForSeconds(1.6f);
            int[] order = { 0, 1, 2, 3, 4, 3, 2, 1, 0 };
            foreach (int frame in order)
            {
                restoredNest.sprite = nestAnimationFrames[frame];
                yield return new WaitForSeconds(0.18f);
            }
        }

        private IEnumerator FadeToSpring()
        {
            float elapsed = 0f;
            float initialLight = sceneLight != null ? sceneLight.color.a : 0f;
            while (elapsed < 1.8f)
            {
                elapsed += Time.deltaTime;
                float opacity = Mathf.Clamp01(elapsed / 1.5f);
                foreach (SpriteRenderer layer in restoredLayers) layer.color = new Color(1f, 1f, 1f, opacity);
                if (snow != null) snow.color = new Color(1f, 1f, 1f, 1f - Mathf.Clamp01(elapsed / 1.8f));
                if (sceneLight != null) sceneLight.color = new Color(1f, 1f, 1f, Mathf.Lerp(initialLight, 1f, Mathf.Clamp01(elapsed / 1.8f)));
                yield return null;
            }
            foreach (SpriteRenderer layer in restoredLayers) layer.color = Color.white;
            foreach (SpriteRenderer layer in frozenLayers) layer.enabled = false;
            if (snow != null) snow.color = new Color(1f, 1f, 1f, 0f);
        }
    }
}
