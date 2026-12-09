using System.Collections.Generic;
using MEJA;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace MEJA.Editor
{
    /// <summary>把本阶段素材组装成标题页与第一关背景，供后续逐步补充玩法。</summary>
    public static class StarterSceneCreator
    {
        private const string AssetRoot = "Assets/MEJA";
        private const string SceneRoot = AssetRoot + "/Scenes";
        private const string TitlePath = SceneRoot + "/Title.unity";
        private const string LevelPath = SceneRoot + "/SpringLevel.unity";
        private const string MaterialPath = AssetRoot + "/Art/SpriteUnlit.mat";

        /// <summary>首次创建迁移场景，保护已有场景和用户尚未保存的修改。</summary>
        [MenuItem("MEJA/创建标题页和关卡背景")]
        public static void CreateScenes()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(TitlePath) != null ||
                AssetDatabase.LoadAssetAtPath<SceneAsset>(LevelPath) != null)
            {
                EditorUtility.DisplayDialog("场景已存在", "MEJA 场景已创建，请从 Assets/MEJA/Scenes 打开。", "确定");
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            Sprite background = LoadSprite("BackgroundFrozen.png");
            Sprite logo = LoadSprite("TitleLogo.png");
            Sprite prompt = LoadSprite("StartPrompt.png");
            AudioClip music = AssetDatabase.LoadAssetAtPath<AudioClip>(AssetRoot + "/Audio/GlassAmbience.wav");
            AudioClip melody = AssetDatabase.LoadAssetAtPath<AudioClip>(AssetRoot + "/Audio/OpeningMelody.wav");
            Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (background == null || logo == null || prompt == null || music == null || melody == null || shader == null)
            {
                EditorUtility.DisplayDialog("素材尚未就绪", "请等待素材导入完成，然后再试一次。", "确定");
                return;
            }

            if (!AssetDatabase.IsValidFolder(SceneRoot)) AssetDatabase.CreateFolder(AssetRoot, "Scenes");
            Material material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, MaterialPath);
            }

            CreateTitle(background, logo, prompt, music, material);
            CreateLevel(background, material);
            RegisterScenes();
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(TitlePath);
            EditorUtility.DisplayDialog("创建完成", "标题页和第一关背景已创建。点击播放按钮体验。", "确定");
        }

        /// <summary>将原图导入为精灵，确保分辨率与透明边缘可以用于二维场景。</summary>
        private static Sprite LoadSprite(string filename)
        {
            string path = AssetRoot + "/Art/" + filename;
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) return null;
            if (importer.textureType != TextureImporterType.Sprite ||
                importer.spriteImportMode != SpriteImportMode.Single ||
                importer.maxTextureSize < 2048)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.maxTextureSize = Mathf.Max(importer.maxTextureSize, 2048);
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        /// <summary>修复已创建场景中的标题和提示图，保留其他场景内容。</summary>
        [MenuItem("MEJA/修复标题图片")]
        public static void RepairTitleArtwork()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorUtility.DisplayDialog("请先停止播放", "请先点击播放按钮退出游戏，再执行修复。", "确定");
                return;
            }

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(TitlePath) == null)
            {
                EditorUtility.DisplayDialog("找不到标题场景", "请先创建标题页和关卡背景。", "确定");
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.OpenScene(TitlePath);
            GameObject title = GameObject.Find("标题");
            GameObject prompt = GameObject.Find("开始提示");
            SpriteRenderer titleRenderer = title != null ? title.GetComponent<SpriteRenderer>() : null;
            SpriteRenderer promptRenderer = prompt != null ? prompt.GetComponent<SpriteRenderer>() : null;
            if (titleRenderer == null || promptRenderer == null)
            {
                EditorUtility.DisplayDialog("找不到标题图片", "请检查标题场景中是否有“标题”和“开始提示”对象。", "确定");
                return;
            }

            Sprite logo = LoadSprite("TitleLogo.png");
            Sprite startPrompt = LoadSprite("StartPrompt.png");
            if (logo == null || startPrompt == null)
            {
                EditorUtility.DisplayDialog("素材尚未就绪", "请等待素材导入完成，然后再试一次。", "确定");
                return;
            }

            SetArtworkSprite(titleRenderer, logo, 4.4f, 1.65f);
            SetArtworkSprite(promptRenderer, startPrompt, 3.2f, 0.73f);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            EditorUtility.DisplayDialog("修复完成", "标题和开始提示已使用完整图片。现在可以点击播放检查。", "确定");
        }

        /// <summary>替换完整图片并保持其在场景中的设计尺寸。</summary>
        private static void SetArtworkSprite(SpriteRenderer renderer, Sprite sprite, float width, float height)
        {
            renderer.sprite = sprite;
            renderer.transform.localScale = new Vector3(width / sprite.bounds.size.x, height / sprite.bounds.size.y, 1f);
        }

        /// <summary>摆放标题图、操作提示和跨场景延续的背景音乐。</summary>
        private static void CreateTitle(Sprite background, Sprite logo, Sprite prompt, AudioClip music, Material material)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera();
            CreateArtwork("冰冻背景", background, material, 12.8f, 7.2f, 0f, 0);
            CreateArtwork("标题", logo, material, 4.4f, 1.65f, 0.49f, 1);
            CreateArtwork("开始提示", prompt, material, 3.2f, 0.73f, -0.95f, 2);

            GameObject musicObject = new GameObject("标题背景音乐");
            AudioSource source = musicObject.AddComponent<AudioSource>();
            source.clip = music;
            source.loop = true;
            source.playOnAwake = true;
            musicObject.AddComponent<TitleMusic>();

            GameObject controller = new GameObject("标题交互");
            controller.AddComponent<TitleEntry>().Configure(CreateFadeOverlay(0f));
            EditorSceneManager.SaveScene(scene, TitlePath);
        }

        /// <summary>先建立可预览的第一关背景，后续在同一场景添加角色和交互。</summary>
        private static void CreateLevel(Sprite background, Material material)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera();
            CreateArtwork("冰冻背景", background, material, 12.8f, 7.2f, 0f, 0);
            GameObject controller = new GameObject("关卡开场");
            controller.AddComponent<LevelOpening>().Configure(CreateFadeOverlay(1f));
            EditorSceneManager.SaveScene(scene, LevelPath);
        }

        /// <summary>使用固定竖向视野，让 1280×720 美术按比例显示。</summary>
        private static void CreateCamera()
        {
            GameObject cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);
            Camera camera = cameraObject.GetComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 3.6f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
        }

        /// <summary>按照参考画面尺寸缩放素材，并设置前后层级。</summary>
        private static void CreateArtwork(string name, Sprite sprite, Material material, float width, float height, float y, int layer)
        {
            GameObject artwork = new GameObject(name, typeof(SpriteRenderer));
            SpriteRenderer renderer = artwork.GetComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sharedMaterial = material;
            renderer.sortingOrder = layer;
            artwork.transform.position = new Vector3(0f, y, 0f);
            artwork.transform.localScale = new Vector3(width / sprite.bounds.size.x, height / sprite.bounds.size.y, 1f);
        }

        /// <summary>建立铺满游戏画面的黑色遮罩，用于切换场景时的淡入淡出。</summary>
        private static Image CreateFadeOverlay(float alpha)
        {
            GameObject canvasObject = new GameObject("转场画布", typeof(Canvas), typeof(CanvasScaler));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            GameObject imageObject = new GameObject("转场遮罩", typeof(RectTransform), typeof(Image));
            imageObject.transform.SetParent(canvasObject.transform, false);
            RectTransform rect = imageObject.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            Image image = imageObject.GetComponent<Image>();
            image.color = new Color(0f, 0f, 0f, alpha);
            image.raycastTarget = false;
            return image;
        }

        /// <summary>将迁移场景加入构建列表，并保留项目中已有的其他场景。</summary>
        private static void RegisterScenes()
        {
            var scenes = new List<EditorBuildSettingsScene>
            {
                new EditorBuildSettingsScene(TitlePath, true),
                new EditorBuildSettingsScene(LevelPath, true)
            };
            foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
            {
                if (scene.path != TitlePath && scene.path != LevelPath) scenes.Add(scene);
            }
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
