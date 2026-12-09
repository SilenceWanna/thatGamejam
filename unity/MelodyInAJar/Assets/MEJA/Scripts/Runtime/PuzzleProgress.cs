using System;
using System.Collections.Generic;

namespace MEJA
{
    /// <summary>独立于界面和 Unity 场景的收集、排序与提示次数规则。</summary>
    public sealed class PuzzleProgress
    {
        private readonly HashSet<SoundFragment> collected = new HashSet<SoundFragment>();
        private readonly SoundFragment?[] slots;
        private readonly SoundFragment[] answer;
        private readonly int maximumHints;

        public bool Revealed { get; private set; }
        public bool Completed { get; private set; }
        public int HintsUsed { get; private set; }
        public int HintsRemaining => Math.Max(0, maximumHints - HintsUsed);
        public int CollectedCount => collected.Count;
        public int SlotCount => slots.Length;
        public bool AllCollected => collected.Count == answer.Length;

        /// <summary>以关卡配置的正确顺序和提示额度初始化新的一局。</summary>
        public PuzzleProgress(SoundFragment[] correctOrder, int hintCount)
        {
            if (correctOrder == null || correctOrder.Length == 0 || new HashSet<SoundFragment>(correctOrder).Count != correctOrder.Length)
                throw new ArgumentException("乐段顺序必须非空且没有重复项。");
            if (hintCount < 0) throw new ArgumentOutOfRangeException(nameof(hintCount));
            answer = (SoundFragment[])correctOrder.Clone();
            slots = new SoundFragment?[answer.Length];
            maximumHints = hintCount;
        }

        public bool HasCollected(SoundFragment id) => collected.Contains(id);
        public SoundFragment? GetSlot(int index) => slots[index];

        /// <summary>第一次按 F 显现所有声音。</summary>
        public bool Reveal()
        {
            if (Revealed || Completed) return false;
            Revealed = true;
            return true;
        }

        /// <summary>显现后才能收集配置中存在且尚未收集的乐段。</summary>
        public bool Collect(SoundFragment id)
        {
            if (!Revealed || Completed || Array.IndexOf(answer, id) < 0) return false;
            return collected.Add(id);
        }

        /// <summary>成功开始播放提示后扣除一次独立的提示机会。</summary>
        public bool UseHint()
        {
            if (Completed || HintsRemaining == 0) return false;
            HintsUsed++;
            return true;
        }

        /// <summary>将已收集的乐段放入槽位，拖动已放置乐段时交换位置。</summary>
        public bool Place(SoundFragment id, int index)
        {
            if (Completed || !HasCollected(id) || index < 0 || index >= slots.Length) return false;
            int previous = Array.IndexOf(slots, id);
            if (previous == index) return false;
            if (previous >= 0) slots[previous] = slots[index];
            slots[index] = id;
            return true;
        }

        /// <summary>点击已放置的元素时移出槽位，收集状态保持不变。</summary>
        public bool Remove(int index)
        {
            if (Completed || index < 0 || index >= slots.Length || !slots[index].HasValue) return false;
            slots[index] = null;
            return true;
        }

        /// <summary>重置按钮只清空排列。</summary>
        public void Clear() { Array.Clear(slots, 0, slots.Length); }

        /// <summary>只有集齐且填满后才允许演奏，错误后仍可无限次重试。</summary>
        public bool CanPerform()
        {
            if (Completed || !AllCollected) return false;
            foreach (SoundFragment? slot in slots) if (!slot.HasValue) return false;
            return true;
        }

        /// <summary>在演奏自然结束后判断顺序，只有正确答案会完成关卡。</summary>
        public bool FinishPerformance()
        {
            if (!CanPerform()) return false;
            for (int i = 0; i < answer.Length; i++) if (slots[i] != answer[i]) return false;
            Completed = true;
            return true;
        }
    }
}
