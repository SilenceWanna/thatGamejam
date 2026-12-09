using UnityEngine;
using UnityEngine.SceneManagement;

namespace MEJA
{
    /// <summary>以 1280×720 的比例显示整个游戏区域，窗口尺寸变化时保持画面完整。</summary>
    [RequireComponent(typeof(Camera))]
    public sealed class GameViewport : MonoBehaviour
    {
        private Camera gameCamera;
        private int lastWidth;
        private int lastHeight;

        /// <summary>为已创建的标题和关卡摄像机自动启用画面适配。</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Register()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != "Title" && scene.name != "SpringLevel" && scene.name != V03.ModeProgress.SceneName) return;
            Camera camera = Camera.main;
            if (camera != null && camera.GetComponent<GameViewport>() == null)
                camera.gameObject.AddComponent<GameViewport>();
        }

        private void Awake()
        {
            gameCamera = GetComponent<Camera>();
            CreateBackgroundCamera();
            UpdateViewport();
        }

        /// <summary>窗口大小变化时重新计算游戏画面所在区域。</summary>
        private void LateUpdate()
        {
            if (lastWidth != Screen.width || lastHeight != Screen.height) UpdateViewport();
        }

        /// <summary>根据窗口宽高计算居中的 16:9 区域。</summary>
        public static Rect CalculateRect(float width, float height)
        {
            if (width <= 0f || height <= 0f) return new Rect(0f, 0f, 1f, 1f);
            float screenAspect = width / height;
            float gameAspect = 1280f / 720f;
            if (screenAspect > gameAspect)
            {
                float viewportWidth = gameAspect / screenAspect;
                return new Rect((1f - viewportWidth) / 2f, 0f, viewportWidth, 1f);
            }
            float viewportHeight = screenAspect / gameAspect;
            return new Rect(0f, (1f - viewportHeight) / 2f, 1f, viewportHeight);
        }

        private void UpdateViewport()
        {
            lastWidth = Screen.width;
            lastHeight = Screen.height;
            gameCamera.rect = CalculateRect(lastWidth, lastHeight);
        }

        /// <summary>先清空整个窗口，再由游戏摄像机绘制居中的场景。</summary>
        private void CreateBackgroundCamera()
        {
            GameObject background = new GameObject("画面留边", typeof(Camera));
            background.transform.SetParent(transform, false);
            Camera camera = background.GetComponent<Camera>();
            camera.depth = gameCamera.depth - 100f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            camera.cullingMask = 0;
            camera.orthographic = true;
            camera.targetDisplay = gameCamera.targetDisplay;
        }
    }
}
