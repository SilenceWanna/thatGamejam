using UnityEngine;

namespace MEJA.V03
{
    /// <summary>统一低频红橙、中频黄绿、高频蓝紫的灰盒颜色。</summary>
    public static class SpectrumPalette
    {
        public static Gradient Create(float alpha, float brightness)
        {
            var gradient=new Gradient();
            gradient.SetKeys(new[] {
                new GradientColorKey(new Color(1f,.25f,.12f)*brightness,0f),
                new GradientColorKey(new Color(1f,.8f,.18f)*brightness,.3f),
                new GradientColorKey(new Color(.3f,.9f,.45f)*brightness,.5f),
                new GradientColorKey(new Color(.3f,.55f,1f)*brightness,.75f),
                new GradientColorKey(new Color(.75f,.35f,1f)*brightness,1f)},
                new[] {new GradientAlphaKey(alpha,0),new GradientAlphaKey(alpha,1)});
            return gradient;
        }
    }
}
