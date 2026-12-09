using System;
using UnityEngine;

namespace MEJA
{
    public enum SoundFragment { Wind, Sprout, Rain, Bird }

    /// <summary>集中保存春季乐段、提示、界面与音效素材，后续替换时可直接修改配置资源。</summary>
    [CreateAssetMenu(menuName = "MEJA/春季音序器配置")]
    public sealed class SpringPuzzleConfig : ScriptableObject
    {
        [Serializable]
        public sealed class Fragment
        {
            public SoundFragment id;
            public Vector2 position;
            public bool followsCloud;
            public Sprite icon;
            public AudioClip note;
        }

        public Fragment[] fragments;
        public SoundFragment[] correctOrder = { SoundFragment.Wind, SoundFragment.Sprout, SoundFragment.Rain, SoundFragment.Bird };
        public int maximumHints = 3;
        public float bpm = 120f;
        public Sprite topMask, bottomMask, bar, slot, reset, menu, hintText;
        public Sprite[] hintTops;
        public AudioClip glassAmbience, waterAmbience, windAmbience, mainTheme, hint, fullMelody;
        [Tooltip("通关时播放的旋律；留空时沿用 Full Melody，不影响已有配置。")]
        public AudioClip restoredMelody;
        public AudioClip scan, collect, pickUp, place, remove, cancel, confirm, hintClick, hintDenied, wrong, correct, click;
        public Sprite backgroundRestored, midgroundRestored, treeRestored, archRestored;
        public Sprite nestRestored, flowersRestored, groundRestored;
        [Tooltip("鸟巢探头动画的 5 张图片，按顺序填写；留空时使用内置素材。")]
        public Sprite[] nestAnimationFrames;

        /// <summary>通关旋律未单独配置时，沿用原来的完整乐句。</summary>
        public AudioClip RestoredMelody => restoredMelody != null ? restoredMelody : fullMelody;

        /// <summary>按片段标识查找对应的图标、乐段和位置。</summary>
        public Fragment GetFragment(SoundFragment id)
        {
            foreach (Fragment fragment in fragments)
                if (fragment.id == id) return fragment;
            throw new ArgumentException("未知的乐段: " + id);
        }

        /// <summary>声音显现时的光晕颜色，与网页版四种自然声音保持一致。</summary>
        public static Color GetFragmentGlowColor(SoundFragment id)
        {
            switch (id)
            {
                case SoundFragment.Wind: return new Color32(189, 142, 72, 31);
                case SoundFragment.Sprout: return new Color32(99, 144, 128, 31);
                case SoundFragment.Rain: return new Color32(120, 149, 171, 31);
                case SoundFragment.Bird: return new Color32(86, 183, 173, 31);
                default: throw new ArgumentException("未知的乐段: " + id);
            }
        }
    }
}
