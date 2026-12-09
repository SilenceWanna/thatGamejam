using MEJA;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MEJA.Editor
{
    /// <summary>在已创建的春季关卡中添加场景贴图、站立面和可操作角色。</summary>
    public static class SpringStageCreator
    {
        private const string LevelPath = "Assets/MEJA/Scenes/SpringLevel.unity";
        private const string MaterialPath = "Assets/MEJA/Art/SpriteUnlit.mat";
        private const string StageName = "春季关卡";

        /// <summary>手动执行一次关卡组装；场景已有内容时避免重复创建。</summary>
        [MenuItem("MEJA/添加春季场景和角色")]
        public static void CreateSpringStage()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorUtility.DisplayDialog("请先停止播放", "请退出播放模式后再添加春季场景。", "确定");
                return;
            }
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(LevelPath) == null)
            {
                EditorUtility.DisplayDialog("找不到关卡", "请先创建标题页和关卡背景。", "确定");
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.OpenScene(LevelPath);
            if (GameObject.Find(StageName) != null)
            {
                EditorUtility.DisplayDialog("关卡已创建", "春季场景和角色已经存在，可以直接播放检查。", "确定");
                return;
            }

            Material material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            Sprite[] art = new Sprite[SpringLevelLayout.FrozenArt.Length];
            Sprite[] frames = new Sprite[19];
            for (int i = 0; i < art.Length; i++)
                art[i] = LoadSprite("Assets/MEJA/Art/Spring/" + SpringLevelLayout.FrozenArt[i].Image + ".png", false);
            for (int i = 0; i < frames.Length; i++)
                frames[i] = LoadSprite("Assets/MEJA/Art/Player/Player_" + i.ToString("00") + ".png", true);
            if (material == null || System.Array.Exists(art, item => item == null) ||
                System.Array.Exists(frames, item => item == null))
            {
                EditorUtility.DisplayDialog("素材尚未就绪", "请等待素材导入完成，然后再试一次。", "确定");
                return;
            }

            GameObject stage = new GameObject(StageName);
            GameObject scenery = new GameObject("场景美术");
            scenery.transform.SetParent(stage.transform, false);
            for (int i = 0; i < art.Length; i++) CreateArt(scenery.transform, SpringLevelLayout.FrozenArt[i], art[i], material);
            CreateTerrain(stage.transform);
            CreatePlayer(stage.transform, frames, material);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            EditorUtility.DisplayDialog("春季场景已创建", "点击播放，使用 A、D 和空格移动跳跃。", "确定");
        }

        /// <summary>完整导入单张图片；人物动作额外使用脚底中心作为锚点。</summary>
        private static Sprite LoadSprite(string path, bool bottomPivot)
        {
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) return null;
            int alignment = (int)(bottomPivot ? SpriteAlignment.BottomCenter : SpriteAlignment.Center);
            TextureImporterSettings settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            if (importer.textureType != TextureImporterType.Sprite ||
                importer.spriteImportMode != SpriteImportMode.Single ||
                settings.spriteAlignment != alignment || importer.spritePixelsPerUnit != 100f ||
                importer.maxTextureSize < 2048)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.ReadTextureSettings(settings);
                settings.spriteAlignment = alignment;
                importer.SetTextureSettings(settings);
                importer.spritePixelsPerUnit = 100f;
                importer.maxTextureSize = Mathf.Max(2048, importer.maxTextureSize);
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        /// <summary>按照设计稿的中心、尺寸、锚点和前后关系摆放场景贴图。</summary>
        private static void CreateArt(Transform parent, SpringLevelLayout.ArtLayer layer, Sprite sprite, Material material)
        {
            GameObject artwork = new GameObject(layer.Image, typeof(SpriteRenderer));
            artwork.transform.SetParent(parent, false);
            SpriteRenderer renderer = artwork.GetComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sharedMaterial = material;
            renderer.sortingOrder = layer.Order;
            renderer.color = new Color(1f, 1f, 1f, layer.Alpha);
            float centerX = layer.X + (0.5f - layer.OriginX) * layer.Width;
            float centerY = layer.Y + (0.5f - layer.OriginY) * layer.Height;
            artwork.transform.position = SpringLevelLayout.ToWorld(centerX, centerY);
            artwork.transform.localScale = new Vector3(
                layer.Width / SpringLevelLayout.PixelsPerUnit / sprite.bounds.size.x,
                layer.Height / SpringLevelLayout.PixelsPerUnit / sprite.bounds.size.y, 1f);
            if (layer.Image == "v2Cloud") artwork.AddComponent<CloudMotion>();
        }

        /// <summary>建立不可见地面和可从下方穿过的树枝、石拱站立面。</summary>
        private static void CreateTerrain(Transform parent)
        {
            GameObject terrain = new GameObject("站立区域");
            terrain.transform.SetParent(parent, false);

            GameObject ground = new GameObject("地面", typeof(BoxCollider2D));
            ground.transform.SetParent(terrain.transform, false);
            ground.transform.position = SpringLevelLayout.ToWorld(640f, 625f);
            ground.GetComponent<BoxCollider2D>().size = new Vector2(12.8f, 1.9f);

            GameObject branch = new GameObject("树枝斜坡", typeof(EdgeCollider2D), typeof(PlatformEffector2D));
            branch.transform.SetParent(terrain.transform, false);
            EdgeCollider2D edge = branch.GetComponent<EdgeCollider2D>();
            edge.points = new[] { SpringLevelLayout.ToWorld(8f, 411f), SpringLevelLayout.ToWorld(338f, 317f) };
            edge.usedByEffector = true;
            branch.GetComponent<PlatformEffector2D>().useOneWay = true;

            GameObject arch = new GameObject("石拱顶部", typeof(BoxCollider2D), typeof(PlatformEffector2D));
            arch.transform.SetParent(terrain.transform, false);
            arch.transform.position = SpringLevelLayout.ToWorld(1130.5f, 345f);
            BoxCollider2D archCollider = arch.GetComponent<BoxCollider2D>();
            archCollider.size = new Vector2(2.85f, 0.18f);
            archCollider.usedByEffector = true;
            arch.GetComponent<PlatformEffector2D>().useOneWay = true;
        }

        /// <summary>在原始出生点创建碰撞体和独立人物图层，统一跳跃速度与角色比例。</summary>
        private static void CreatePlayer(Transform parent, Sprite[] frames, Material material)
        {
            GameObject player = new GameObject("角色", typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(SpringPlayerMotor));
            player.transform.SetParent(parent, false);
            player.transform.position = SpringLevelLayout.ToWorld(SpringLevelLayout.SpawnX, SpringLevelLayout.GroundY);
            Rigidbody2D body = player.GetComponent<Rigidbody2D>();
            body.gravityScale = (SpringLevelLayout.Gravity / SpringLevelLayout.PixelsPerUnit) / Mathf.Abs(Physics2D.gravity.y);
            body.freezeRotation = true;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            BoxCollider2D collider = player.GetComponent<BoxCollider2D>();
            collider.size = new Vector2(0.4f, 0.69f);
            collider.offset = new Vector2(0f, 0.345f);

            GameObject image = new GameObject("人物动作", typeof(SpriteRenderer));
            image.transform.SetParent(player.transform, false);
            image.transform.localScale = new Vector3(0.4f, 0.4f, 1f);
            SpriteRenderer renderer = image.GetComponent<SpriteRenderer>();
            renderer.sprite = frames[8];
            renderer.sharedMaterial = material;
            renderer.sortingOrder = 40;
            player.GetComponent<SpringPlayerMotor>().Configure(renderer, frames);
        }
    }
}
