using UnityEngine;

namespace MEJA
{
    /// <summary>让云朵按原关卡的距离和周期平滑往返。</summary>
    public sealed class CloudMotion : MonoBehaviour
    {
        private Vector3 startPosition;
        private float elapsed;

        /// <summary>保存云朵的初始位置，作为往返运动的起点。</summary>
        private void Start() { startPosition = transform.localPosition; }

        /// <summary>用正弦曲线平滑改变云朵位置。</summary>
        private void Update()
        {
            elapsed += Time.deltaTime;
            float progress = (1f - Mathf.Cos(elapsed * Mathf.PI / 6f)) * 0.5f;
            transform.localPosition = startPosition + Vector3.right * (0.5f * progress);
        }
    }
}
