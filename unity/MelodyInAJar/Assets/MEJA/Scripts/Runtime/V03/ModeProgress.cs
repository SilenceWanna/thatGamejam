using UnityEngine;

namespace MEJA.V03
{
    public enum GrayboxPage { Menu, Rhythm, FreePlay }

    /// <summary>保存本次运行的模式解锁和入口，不写入磁盘。</summary>
    public static class ModeProgress
    {
        public const string SceneName = "SCN_MEJA_v03_Graybox";
        public static GrayboxPage Page { get; private set; } = GrayboxPage.Menu;
        public static bool PracticeCompleted { get; private set; }
        public static bool RhythmUnlocked { get; private set; }
        public static bool FreePlayUnlocked { get; private set; }
        public static int LastHitCount { get; private set; }
        public static int LastMissCount { get; private set; }

        /// <summary>每次启动游戏时清空临时进度，避免上一次编辑器播放状态残留。</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetSession()
        {
            Page = GrayboxPage.Menu;
            PracticeCompleted = RhythmUnlocked = FreePlayUnlocked = false;
            LastHitCount = LastMissCount = 0;
        }

        /// <summary>基础练习完成后开放跑图，重复完成不会清除进度。</summary>
        public static void CompletePractice() { PracticeCompleted = true; RhythmUnlocked = true; }
        /// <summary>跑图结束后保存统计，并开放自由演奏。</summary>
        public static void CompleteRhythm(int hit, int miss)
        {
            LastHitCount = hit; LastMissCount = miss; FreePlayUnlocked = true;
        }
        /// <summary>灰盒测试专用：跳过解锁条件，不伪造完成成绩。</summary>
        public static void DebugUnlock() { RhythmUnlocked = true; FreePlayUnlocked = true; }
        /// <summary>指定下一次进入灰盒场景时打开的页面。</summary>
        public static void Select(GrayboxPage page) { Page = page; }
    }
}
