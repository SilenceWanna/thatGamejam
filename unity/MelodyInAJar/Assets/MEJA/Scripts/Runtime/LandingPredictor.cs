using System.Collections.Generic;
using UnityEngine;

namespace MEJA
{
    /// <summary>根据当前速度预测角色脚底下一次穿过的站立面；实际落地仍由物理碰撞决定。</summary>
    public static class LandingPredictor
    {
        public readonly struct Surface
        {
            public readonly float Left, Right, Height;
            public Surface(float left, float right, float height)
            {
                Left = Mathf.Min(left, right);
                Right = Mathf.Max(left, right);
                Height = height;
            }
        }

        public readonly struct Prediction
        {
            public readonly Vector2 Position;
            public readonly float Seconds;
            public Prediction(Vector2 position, float seconds) { Position = position; Seconds = seconds; }
        }

        /// <summary>读取关卡中的地面、平台与斜坡碰撞体，将斜坡分段近似为水平站立面。</summary>
        public static List<Surface> ReadSurfaces(Transform terrain)
        {
            var surfaces = new List<Surface>();
            if (terrain == null) return surfaces;
            foreach (Collider2D collider in terrain.GetComponentsInChildren<Collider2D>())
            {
                if (!collider.enabled || collider.isTrigger) continue;
                if (collider is EdgeCollider2D edge)
                {
                    Vector2[] points = edge.points;
                    for (int i = 0; i + 1 < points.Length; i++)
                    {
                        Vector2 start = edge.transform.TransformPoint(points[i] + edge.offset);
                        Vector2 end = edge.transform.TransformPoint(points[i + 1] + edge.offset);
                        if (Mathf.Abs(start.x - end.x) < 0.0001f) continue;
                        const int segments = 16;
                        for (int part = 0; part < segments; part++)
                        {
                            float a = (float)part / segments;
                            float b = (float)(part + 1) / segments;
                            surfaces.Add(new Surface(Mathf.Lerp(start.x, end.x, a), Mathf.Lerp(start.x, end.x, b),
                                Mathf.Lerp(start.y, end.y, (a + b) * 0.5f)));
                        }
                    }
                }
                else if (collider is BoxCollider2D box)
                {
                    Bounds bounds = box.bounds;
                    surfaces.Add(new Surface(bounds.min.x, bounds.max.x, bounds.max.y));
                }
            }
            return surfaces;
        }

        /// <summary>从所有候选站立面中选择最早到达且与角色宽度重叠的落点。</summary>
        public static Prediction? Predict(Vector2 feet, Vector2 velocity, float gravity, float halfWidth,
            float minX, float maxX, IReadOnlyList<Surface> surfaces)
        {
            if (gravity <= 0f || surfaces == null) return null;
            Prediction? best = null;
            foreach (Surface surface in surfaces)
            {
                // Unity 的 Y 轴向上：height = feet.y + velocity.y * t - gravity * t² / 2。
                float discriminant = velocity.y * velocity.y + 2f * gravity * (feet.y - surface.Height);
                if (discriminant < 0f) continue;
                float time = (velocity.y + Mathf.Sqrt(discriminant)) / gravity;
                if (time < 0f) continue;
                float x = Mathf.Clamp(feet.x + velocity.x * time, minX, maxX);
                if (x + halfWidth < surface.Left || x - halfWidth > surface.Right) continue;
                if (!best.HasValue || time < best.Value.Seconds)
                    best = new Prediction(new Vector2(x, surface.Height), time);
            }
            return best;
        }
    }
}
