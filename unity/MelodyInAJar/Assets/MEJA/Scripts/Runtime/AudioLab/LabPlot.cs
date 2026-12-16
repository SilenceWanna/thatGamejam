using UnityEngine;
using UnityEngine.UI;

namespace MEJA.AudioLab
{
    /// <summary>共用的频谱画布。原始图按屏幕像素保峰，方案 A 按 32 个对数频段绘制。</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class LabPlot : MaskableGraphic
    {
        private float[] values;
        private static readonly Color Grid = new Color32(50, 67, 79, 255);
        private static readonly Color Mint = new Color32(103, 229, 188, 255);
        private static readonly Color Gold = new Color32(255, 201, 113, 255);

        public void Show(float[] data)
        {
            values = data;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            if (values == null) return;
            Rect rect = rectTransform.rect;
            bool bars = values.Length == ProfileABands.Count;
            // 125 Hz 到 16 kHz 正好跨越七个八度，与横轴的八个刻度对应。
            int divisions = bars ? 7 : 4;
            for (int i = 0; i <= divisions; i++)
            {
                float x = rect.xMin + rect.width * i / divisions;
                Quad(vh, x, x + 1, rect.yMin, rect.yMax, Grid, Grid);
            }
            for (int i = 0; i <= 3; i++)
            {
                float y = rect.yMin + rect.height * i / 3f;
                Quad(vh, rect.xMin, rect.xMax, y, y + 1, Grid, Grid);
            }
            if (bars) DrawBands(vh, rect);
            else DrawRaw(vh, rect);
        }

        private void DrawBands(VertexHelper vh, Rect rect)
        {
            float step = rect.width / values.Length;
            for (int i = 0; i < values.Length; i++)
            {
                float x = rect.xMin + step * i;
                Color top = Color.Lerp(Mint, new Color32(127, 179, 255, 255), i / 31f);
                Color bottom = Color.Lerp(new Color32(36, 76, 88, 255), top, .22f);
                float h = Mathf.Max(2f, values[i] * rect.height);
                Quad(vh, x + 3, x + step - 3, rect.yMin, rect.yMin + h, bottom, top);
            }
        }

        // 限制到可见宽度后再绘制，缩小时不丢掉相邻细峰，也不会画出与基线分离的悬空线段。
        private void DrawRaw(VertexHelper vh, Rect rect)
        {
            float pixels = Mathf.Max(.01f, rectTransform.lossyScale.x);
            int columns = Mathf.Clamp(Mathf.FloorToInt(rect.width * pixels), 1, values.Length);
            float width = rect.width / columns;
            float bottom = rect.yMin;
            for (int x = 0; x < columns; x++)
            {
                float max = 0;
                int end = (x + 1) * values.Length / columns;
                for (int k = x * values.Length / columns; k < end; k++)
                    max = Mathf.Max(values[k], max);
                float left = rect.xMin + x * width;
                float height = Mathf.Max(1.5f / pixels, Mathf.Min(1, max / 60f) * rect.height);
                Quad(vh, left, left + width, bottom, bottom + height, new Color32(204, 141, 63, 255), Gold);
            }
        }

        private static void Quad(VertexHelper vh, float left, float right, float bottom, float top,
            Color32 lower, Color32 upper)
        {
            int i = vh.currentVertCount;
            vh.AddVert(new Vector3(left, bottom), lower, Vector2.zero);
            vh.AddVert(new Vector3(left, top), upper, Vector2.zero);
            vh.AddVert(new Vector3(right, top), upper, Vector2.zero);
            vh.AddVert(new Vector3(right, bottom), lower, Vector2.zero);
            vh.AddTriangle(i, i + 1, i + 2);
            vh.AddTriangle(i, i + 2, i + 3);
        }
    }
}
