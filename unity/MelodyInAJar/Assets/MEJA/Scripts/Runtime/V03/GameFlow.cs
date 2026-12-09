using UnityEngine;
using UnityEngine.SceneManagement;

namespace MEJA.V03
{
    /// <summary>在原基础练习、灰盒模式页和标题页之间切换。</summary>
    public static class GameFlow
    {
        /// <summary>返回本次运行的模式选择页。</summary>
        public static void OpenMenu() { OpenGraybox(GrayboxPage.Menu); }
        /// <summary>解锁后进入节奏跑图。</summary>
        public static void OpenRhythm() { if (ModeProgress.RhythmUnlocked) OpenGraybox(GrayboxPage.Rhythm); }
        /// <summary>解锁后进入自由演奏。</summary>
        public static void OpenFreePlay() { if (ModeProgress.FreePlayUnlocked) OpenGraybox(GrayboxPage.FreePlay); }
        /// <summary>加载原有春季关卡作为基础练习。</summary>
        public static void OpenPractice() { ResetTime(); SceneManager.LoadScene("SpringLevel"); }
        /// <summary>返回原有标题页。</summary>
        public static void OpenTitle() { ResetTime(); SceneManager.LoadScene("Title"); }

        /// <summary>重开当前灰盒页面会重建音源、节点和 DSP 时钟。</summary>
        public static void RetryGraybox() { OpenGraybox(ModeProgress.Page); }

        private static void OpenGraybox(GrayboxPage page)
        {
            ResetTime(); ModeProgress.Select(page); SceneManager.LoadScene(ModeProgress.SceneName);
        }

        private static void ResetTime() { Time.timeScale = 1f; AudioListener.pause = false; }
    }
}
