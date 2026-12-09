using System.Collections;
using UnityEngine;

namespace MEJA
{
    /// <summary>第一次显现声音时，从角色位置扩散光波。</summary>
    public sealed class RevealPulse : MonoBehaviour
    {
        /// <summary>创建一条逐渐放大并淡出的圆形光波。</summary>
        public static void Show(Vector3 position, Material material)
        {
            GameObject root = new GameObject("显现光波", typeof(LineRenderer), typeof(RevealPulse));
            root.transform.position = position + Vector3.up * 0.25f;
            LineRenderer line = root.GetComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.loop = true;
            line.positionCount = 64;
            line.widthMultiplier = 0.02f;
            line.sharedMaterial = material;
            line.sortingOrder = 45;
            for (int i = 0; i < line.positionCount; i++)
            {
                float angle = i * Mathf.PI * 2f / line.positionCount;
                line.SetPosition(i, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f));
            }
            root.GetComponent<RevealPulse>().StartCoroutine(Animate(line));
        }

        private static IEnumerator Animate(LineRenderer line)
        {
            float elapsed = 0f;
            while (elapsed < 0.9f)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / 0.9f);
                line.transform.localScale = Vector3.one * Mathf.Lerp(0.3f, 7.8f, t);
                Color color = new Color(0.82f, 0.88f, 0.68f, 0.65f * (1f - t));
                line.startColor = color;
                line.endColor = color;
                yield return null;
            }
            Destroy(line.gameObject);
        }
    }
}
