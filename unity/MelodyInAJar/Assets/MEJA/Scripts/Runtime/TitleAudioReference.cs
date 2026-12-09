using UnityEngine;

namespace MEJA
{
    /// <summary>让标题场景在不依赖关卡场景的情况下读取同一份音频配置。</summary>
    public sealed class TitleAudioReference : ScriptableObject
    {
        public SpringPuzzleConfig config;
    }
}
