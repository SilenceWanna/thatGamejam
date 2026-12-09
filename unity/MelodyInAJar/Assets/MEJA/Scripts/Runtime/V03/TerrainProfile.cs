using UnityEngine;

namespace MEJA.V03
{
    /// <summary>构建固定的地面和地下碰撞轮廓；频谱只更新独立线条。</summary>
    public sealed class TerrainProfile
    {
        public readonly EdgeCollider2D SurfaceCollider;
        public readonly EdgeCollider2D UndergroundCollider;
        public readonly Vector2[] SurfacePoints, UndergroundPoints;
        private readonly LineRenderer surfaceLine, undergroundLine;
        private readonly Material material;

        public TerrainProfile(Transform parent, GrayboxConfig config)
        {
            SurfacePoints = config.surfacePoints; UndergroundPoints = config.undergroundPoints; material = config.lineMaterial;
            SurfaceCollider = CreateArea(parent,"地面固定地形",SurfacePoints,out surfaceLine);
            UndergroundCollider = CreateArea(parent,"地下固定地形",UndergroundPoints,out undergroundLine);
            ShowArea(GrayboxArea.Surface);
        }

        /// <summary>只启用当前路径的碰撞体，防止切换时同时落在两条路径。</summary>
        public void ShowArea(GrayboxArea area)
        {
            bool surface = area == GrayboxArea.Surface;
            SurfaceCollider.enabled = surface; UndergroundCollider.enabled = !surface;
            surfaceLine.enabled = surface; undergroundLine.enabled = !surface;
        }

        public Vector2[] Points(GrayboxArea area) => area == GrayboxArea.Surface ? SurfacePoints : UndergroundPoints;

        /// <summary>对相邻控制点线性插值，得到指定横坐标的地面高度。</summary>
        public float Height(GrayboxArea area, float x)
        {
            Vector2[] points = Points(area);
            if (points == null || points.Length < 2) return 0f;
            for (int i=0;i+1<points.Length;i++)
            {
                Vector2 a=points[i], b=points[i+1];
                if (x <= b.x) return Mathf.Lerp(a.y,b.y,Mathf.InverseLerp(a.x,b.x,x));
            }
            return points[points.Length-1].y;
        }

        private EdgeCollider2D CreateArea(Transform parent,string name,Vector2[] points,out LineRenderer line)
        {
            GameObject obj = new GameObject(name,typeof(EdgeCollider2D),typeof(LineRenderer)); obj.transform.SetParent(parent,false);
            EdgeCollider2D edge = obj.GetComponent<EdgeCollider2D>(); edge.points = points;
            line = obj.GetComponent<LineRenderer>(); line.sharedMaterial = material; line.useWorldSpace = true;
            line.sortingOrder = 1; line.widthMultiplier = .11f; line.positionCount = points.Length;
            line.startColor = line.endColor = new Color(.65f,.8f,.86f,.55f);
            for (int i=0;i<points.Length;i++) line.SetPosition(i,new Vector3(points[i].x,points[i].y,0));
            return edge;
        }
    }
}
