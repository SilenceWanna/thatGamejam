using MEJA;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MEJA.Editor
{
    /// <summary>将收集与音序器组件绑定到已存在的春季场景。</summary>
    public static class SpringPuzzleCreator
    {
        private const string LevelPath = "Assets/MEJA/Scenes/SpringLevel.unity";
        private const string ConfigPath = "Assets/MEJA/SpringPuzzleConfig.asset";
        private const string ArtPath = "Assets/MEJA/Art/";
        private const string AudioPath = "Assets/MEJA/Audio/";

        /// <summary>只添加一次互动系统，保留用户已调整的场景内容。</summary>
        [MenuItem("MEJA/添加收集与音序器")]
        public static void CreatePuzzle()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorUtility.DisplayDialog("请先停止播放", "请退出播放模式后再添加互动系统。", "确定");
                return;
            }
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(LevelPath) == null)
            {
                EditorUtility.DisplayDialog("找不到关卡", "请先创建标题页并添加春季场景和角色。", "确定");
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.OpenScene(LevelPath);
            if (GameObject.Find("收集与音序器") != null)
            {
                EditorUtility.DisplayDialog("互动系统已存在", "可以直接播放检查收集与音序器。", "确定");
                return;
            }
            GameObject playerObject = GameObject.Find("角色");
            SpringPlayerMotor player = playerObject != null ? playerObject.GetComponent<SpringPlayerMotor>() : null;
            SpriteRenderer renderer = playerObject != null ? playerObject.GetComponentInChildren<SpriteRenderer>() : null;
            if (player == null || renderer == null || renderer.sharedMaterial == null)
            {
                EditorUtility.DisplayDialog("找不到角色", "请先选择“MEJA → 添加春季场景和角色”。", "确定");
                return;
            }

            SpringPuzzleConfig config = AssetDatabase.LoadAssetAtPath<SpringPuzzleConfig>(ConfigPath);
            if (config == null)
            {
                config = CreateConfig();
                if (config == null)
                {
                    EditorUtility.DisplayDialog("素材尚未就绪", "请等待素材导入完成，然后再试一次。", "确定");
                    return;
                }
                AssetDatabase.CreateAsset(config, ConfigPath);
            }

            GameObject puzzle = new GameObject("收集与音序器");
            puzzle.AddComponent<SpringPuzzleController>().Configure(config, player, renderer.sharedMaterial);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            EditorUtility.DisplayDialog("互动系统已创建", "点击播放，按 F 显现、靠近后按 E 收集。", "确定");
        }

        /// <summary>集中绑定第一关的素材、声音、正确顺序和互动位置。</summary>
        private static SpringPuzzleConfig CreateConfig()
        {
            SpringPuzzleConfig config = ScriptableObject.CreateInstance<SpringPuzzleConfig>();
            config.fragments = new[]
            {
                Fragment(SoundFragment.Wind, 146f, 200.6f, false, "v2Leaf", "MEJA_Melody_Note01_F_v0.2"),
                Fragment(SoundFragment.Sprout, 1150f, 300f, false, "v2Flower", "MEJA_Melody_Note02_B_v0.2"),
                Fragment(SoundFragment.Rain, 800f, 205f, true, "v2Rain", "MEJA_Melody_Note03_A_v0.2"),
                Fragment(SoundFragment.Bird, 300f, 510f, false, "v2Stone", "MEJA_Melody_Note04_C_v0.2")
            };
            config.topMask = Sprite("Puzzle/v2TopMask");
            config.bottomMask = Sprite("Puzzle/v2BottomMask");
            config.bar = Sprite("Puzzle/v2Bar");
            config.slot = Sprite("Puzzle/v2Slot");
            config.reset = Sprite("Puzzle/v2Reset");
            config.menu = Sprite("Puzzle/v2Menu");
            config.hintText = Sprite("Puzzle/v2HintText");
            config.hintTops = new[] { Sprite("Puzzle/v2Top1"), Sprite("Puzzle/v2Top2"), Sprite("Puzzle/v2Top3"), Sprite("Puzzle/v2Top4") };
            config.glassAmbience = Clip("GlassAmbience");
            config.waterAmbience = Clip("MEJA_AMB_Water_v0.1");
            config.windAmbience = Clip("MEJA_AMB_Wind_v0.1");
            config.mainTheme = Clip("MEJA_BGM_MainTheme_v0.2");
            config.hint = Clip("MEJA_BGM_MainTheme_Hint01_v0.2");
            config.fullMelody = Clip("OpeningMelody");
            config.restoredMelody = config.fullMelody;
            config.scan = Clip("MEJA_SFX_UI_Scan_v0.1");
            config.collect = Clip("MEJA_SFX_Jar_Collect_v0.1");
            config.pickUp = Clip("MEJA_SFX_Jar_PickUp_v0.1");
            config.place = Clip("MEJA_SFX_Jar_Place_v0.1");
            config.remove = Clip("MEJA_SFX_Jar_Remove_v0.1");
            config.cancel = Clip("MEJA_SFX_UI_Cancel_v0.1");
            config.confirm = Clip("MEJA_SFX_UI_Confirm_v0.1");
            config.hintClick = Clip("MEJA_SFX_UI_Hint_v0.1");
            config.hintDenied = Clip("MEJA_SFX_UI_HintDenied_v0.1");
            config.wrong = Clip("MEJA_SFX_Puzzle_Wrong_v0.1");
            config.correct = Clip("MEJA_SFX_Puzzle_Correct_v0.1");
            config.click = Clip("MEJA_SFX_UI_Click_v0.1");
            config.backgroundRestored = Sprite("Restored/v2BackgroundRestored");
            config.midgroundRestored = Sprite("Restored/v2MidgroundRestored");
            config.treeRestored = Sprite("Restored/v2TreeRestored");
            config.archRestored = Sprite("Restored/v2ArchRestored");
            config.nestRestored = Sprite("Restored/v2NestRestored");
            config.flowersRestored = Sprite("Restored/v2FlowersRestored");
            config.groundRestored = Sprite("Restored/v2GroundRestored");

            if (!AllAssetsReady(config))
            {
                Object.DestroyImmediate(config);
                return null;
            }
            return config;
        }

        private static SpringPuzzleConfig.Fragment Fragment(SoundFragment id, float x, float y, bool cloud, string icon, string note)
        {
            return new SpringPuzzleConfig.Fragment
            {
                id = id,
                position = new Vector2(x, y),
                followsCloud = cloud,
                icon = Sprite("Puzzle/" + icon),
                note = Clip(note)
            };
        }

        /// <summary>将整张图片作为单个精灵导入，避免文字与图标被自动切片。</summary>
        private static Sprite Sprite(string name)
        {
            string path = ArtPath + name + ".png";
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) return null;
            if (importer.textureType != TextureImporterType.Sprite ||
                importer.spriteImportMode != SpriteImportMode.Single || importer.maxTextureSize < 2048)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.maxTextureSize = Mathf.Max(2048, importer.maxTextureSize);
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        /// <summary>保留原始声道和采样率，并预加载无损音频以便按节拍播放。</summary>
        private static AudioClip Clip(string name)
        {
            string path = AudioPath + name + ".wav";
            AudioImporter importer = AssetImporter.GetAtPath(path) as AudioImporter;
            if (importer == null) return null;
            AudioImporterSampleSettings settings = importer.defaultSampleSettings;
            if (settings.compressionFormat != AudioCompressionFormat.PCM ||
                settings.loadType != AudioClipLoadType.DecompressOnLoad ||
                settings.sampleRateSetting != AudioSampleRateSetting.PreserveSampleRate ||
                !settings.preloadAudioData || importer.forceToMono || importer.loadInBackground)
            {
                settings.compressionFormat = AudioCompressionFormat.PCM;
                settings.loadType = AudioClipLoadType.DecompressOnLoad;
                settings.sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate;
                settings.preloadAudioData = true;
                importer.defaultSampleSettings = settings;
                importer.forceToMono = false;
                importer.loadInBackground = false;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        }

        /// <summary>检查全部必要素材已导入后再创建配置，避免留下半成品。</summary>
        private static bool AllAssetsReady(SpringPuzzleConfig c)
        {
            foreach (var item in c.fragments) if (item.icon == null || item.note == null) return false;
            foreach (Sprite item in c.hintTops) if (item == null) return false;
            return c.topMask != null && c.bottomMask != null && c.bar != null && c.slot != null &&
                c.reset != null && c.menu != null && c.hintText != null &&
                c.glassAmbience != null && c.waterAmbience != null && c.windAmbience != null &&
                c.mainTheme != null && c.hint != null && c.fullMelody != null &&
                c.scan != null && c.collect != null && c.pickUp != null && c.place != null &&
                c.remove != null && c.cancel != null && c.confirm != null && c.hintClick != null &&
                c.hintDenied != null && c.wrong != null && c.correct != null && c.click != null &&
                c.backgroundRestored != null && c.midgroundRestored != null && c.treeRestored != null &&
                c.archRestored != null && c.nestRestored != null && c.flowersRestored != null && c.groundRestored != null;
        }
    }
}
