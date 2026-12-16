using UnityEngine;

namespace MEJA.V03
{
    /// <summary>在固定的关卡坐标中绘制镜像频谱曲线，不参与物理碰撞。</summary>
    public sealed class SpectrumCurve
    {
        private const int SegmentsPerBand = 8;
        private readonly LineRenderer upperLine;
        private readonly LineRenderer lowerLine;

        public SpectrumCurve(Transform parent, Material material)
        {
            var root = new GameObject("音乐频谱曲线（无碰撞）");
            root.transform.SetParent(parent, false);
            upperLine = CreateLine(root.transform, material, "上方曲线");
            lowerLine = CreateLine(root.transform, material, "下方曲线");
        }

        /// <summary>把低至高频固定在路径的起点至终点，在中轴上下对称绘制。</summary>
        public void Draw(Vector2[] profile, float[] bands, float gain, float height)
        {
            if (profile == null || profile.Length < 2 || bands == null || bands.Length < 2) return;
            int count = (bands.Length - 1) * SegmentsPerBand + 1;
            upperLine.positionCount = count;
            lowerLine.positionCount = count;
            upperLine.enabled = lowerLine.enabled = true;
            float left = profile[0].x;
            float right = profile[profile.Length - 1].x;
            float centerY = profile[0].y;
            for (int i = 0; i < count; i++)
            {
                float progress = (float)i / (count - 1);
                float bandIndex = progress * (bands.Length - 1);
                int index = Mathf.Min(Mathf.FloorToInt(bandIndex), bands.Length - 2);
                // 方案 A 已经将分贝转换为 0–1 的高度。默认直接使用该高度，避免再次压缩。
                float strength = SmoothBand(bands, index, bandIndex - index);
                float amplitude = Mathf.Clamp01(strength * gain) * height;
                float x = Mathf.Lerp(left, right, progress);
                upperLine.SetPosition(i, new Vector3(x, centerY + amplitude, .01f));
                lowerLine.SetPosition(i, new Vector3(x, centerY - amplitude, .01f));
            }
        }

        /// <summary>音乐结束时隐藏曲线，避免保留最后一帧的频谱。</summary>
        public void Clear()
        {
            upperLine.enabled = false;
            lowerLine.enabled = false;
        }

        private static LineRenderer CreateLine(Transform parent, Material material, string name)
        {
            var item = new GameObject(name, typeof(LineRenderer));
            item.transform.SetParent(parent, false);
            LineRenderer line = item.GetComponent<LineRenderer>();
            line.sharedMaterial = material;
            line.useWorldSpace = true;
            line.sortingOrder = 2;
            line.widthMultiplier = .09f;
            line.colorGradient = SpectrumPalette.Create(.9f, .95f);
            return line;
        }

        // 单调三次插值穿过每个频段。相邻段斜率变号时水平收尾，避免在两点之间冒出额外的峰。
        private static float SmoothBand(float[] bands, int index, float t)
        {
            float a = bands[Mathf.Max(0, index - 1)];
            float b = bands[index];
            float c = bands[index + 1];
            float d = bands[Mathf.Min(bands.Length - 1, index + 2)];
            float incoming = Tangent(b - a, c - b);
            float outgoing = Tangent(c - b, d - c);
            float u = 1f - t;
            return b + (c - b) * t * t * (3f - 2f * t) + t * u * (u * incoming - t * outgoing);
        }

        private static float Tangent(float left, float right)
        {
            return left * right <= 0 ? 0 : 2f * left * right / (left + right);
        }
    }
}
