using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MEJA
{
    /// <summary>玩法需要的输入动作；同一帧内多次读取按下状态应得到相同结果。</summary>
    public interface IGameInputSource
    {
        int MoveAxis { get; }
        bool JumpPressed { get; }
        bool RevealPressed { get; }
        bool CollectPressed { get; }
        bool PausePressed { get; }
        bool RestartPressed { get; }
        bool StartPressed { get; }
    }

    /// <summary>自由演奏使用的声部触发输入；其他输入来源可按需实现。</summary>
    public interface IVoiceInputSource
    {
        bool VoicePressed(int index);
    }

    /// <summary>统一提供当前输入来源；将来可替换为手柄、触屏或组合输入。</summary>
    public static class GameInput
    {
        public static IGameInputSource Current { get; private set; } = new KeyboardGameInput();

        /// <summary>替换输入来源；替换方负责维护输入来源的生命周期。</summary>
        public static void SetSource(IGameInputSource source)
        {
            Current = source ?? throw new ArgumentNullException(nameof(source));
        }

        /// <summary>恢复默认的键鼠输入，也用于重新进入播放模式时清理旧输入来源。</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void ResetToKeyboard()
        {
            Current = new KeyboardGameInput();
        }
    }

    /// <summary>将键盘和鼠标操作转换为游戏动作，不处理界面的鼠标点击。</summary>
    public sealed class KeyboardGameInput : IGameInputSource, IVoiceInputSource
    {
        public int MoveAxis
        {
            get
            {
                Keyboard keyboard = Keyboard.current;
                bool left = keyboard != null && (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed);
                bool right = keyboard != null && (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed);
                return (right ? 1 : 0) - (left ? 1 : 0);
            }
        }

        public bool JumpPressed => Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
        public bool RevealPressed => Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame;
        public bool CollectPressed => Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
        public bool PausePressed => Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
        public bool RestartPressed => Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame;
        public bool StartPressed => (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame) ||
                                    (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);

        /// <summary>数字键 1～4 分别触发四条声部。</summary>
        public bool VoicePressed(int index)
        {
            Keyboard keyboard=Keyboard.current;
            if (keyboard==null) return false;
            return index switch {
                0 => keyboard.digit1Key.wasPressedThisFrame,
                1 => keyboard.digit2Key.wasPressedThisFrame,
                2 => keyboard.digit3Key.wasPressedThisFrame,
                3 => keyboard.digit4Key.wasPressedThisFrame,
                _ => false
            };
        }
    }
}
