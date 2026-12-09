using UnityEngine;

namespace MEJA
{
    /// <summary>春季关卡的美术和碰撞数据，坐标与 Web 版的 1280×720 设计稿一致。</summary>
    public static class SpringLevelLayout
    {
        public const float PixelsPerUnit = 100f;
        public const float GroundY = 530f;
        public const float SpawnX = 1120f;
        public const float MoveSpeed = 290f;
        public const float JumpSpeed = 895f;
        public const float Gravity = 1800f;

        public readonly struct ArtLayer
        {
            public readonly string Image;
            public readonly float X, Y, Width, Height, OriginX, OriginY, Alpha;
            public readonly int Order;

            public ArtLayer(string image, float x, float y, float width, float height, int order,
                float originX = 0.5f, float originY = 0.5f, float alpha = 1f)
            {
                Image = image;
                X = x;
                Y = y;
                Width = width;
                Height = height;
                Order = order;
                OriginX = originX;
                OriginY = originY;
                Alpha = alpha;
            }
        }

        // 图层数字越大越靠前；坐标来自现有关卡配置。
        public static readonly ArtLayer[] FrozenArt =
        {
            new ArtLayer("v2MidgroundFrozen", 858.8f, 287.7f, 843.4f, 576.6f, 10),
            new ArtLayer("v2Light", 640f, 310f, 1280f, 640f, 11, alpha: 0.025f),
            new ArtLayer("v2TreeFrozen", -131.5f, 546.9f, 761.1f, 564.1f, 20, 0f, 1f),
            new ArtLayer("v2ArchFrozen", 703.4f, 570.8f, 670.2f, 299.3f, 21, 0f, 1f),
            new ArtLayer("v2NestFrozen", 146f, 200.6f, 151.9f, 112.8f, 22),
            new ArtLayer("v2FlowersFrozen", 1152.7f, 346.2f, 317.1f, 108f, 23, 0.5f, 1f),
            new ArtLayer("v2Cloud", 800f, 200f, 310f, 155f, 24),
            new ArtLayer("v2GroundFrozen", 640.3f, 271.6f, 1414.3f, 448.5f, 30, 0.5f, 0f),
            new ArtLayer("v2SnowFrozen", 308.5f, 588f, 368.1f, 122.9f, 31, 0.5f, 1f),
            new ArtLayer("v2BushLeft", 0f, 720f, 155f, 176f, 50, 0f, 1f),
            new ArtLayer("v2BushRight", 1280f, 720f, 155f, 176f, 50, 1f, 1f)
        };

        /// <summary>将网页坐标转换到 Unity 世界坐标，原点设在画面中心。</summary>
        public static Vector2 ToWorld(float x, float y)
        {
            return new Vector2((x - 640f) / PixelsPerUnit, (360f - y) / PixelsPerUnit);
        }
    }
}
