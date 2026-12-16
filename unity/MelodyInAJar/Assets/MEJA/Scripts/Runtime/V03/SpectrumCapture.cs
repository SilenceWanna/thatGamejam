using System;
using System.Threading;
using UnityEngine;

namespace MEJA.V03
{
    /// <summary>
    /// 挂在跑图音乐的 AudioSource 或演奏台的 AudioListener 上，只读取经过该处的声音。
    /// 音频线程负责合并声道，主线程取出完整的分析窗，不在音频回调中分配内存或计算 FFT。
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SpectrumCapture : MonoBehaviour
    {
        internal const int Capacity = 32768;
        private readonly float[] history = new float[Capacity];
        private long published;
        private int revision;
        public long Samples => Volatile.Read(ref published);
        internal volatile bool Suspended;

        // 单写入者。奇数表示正在写入，偶数表示整个音频块已发布。绝不修改传给扬声器的 data。
        private void OnAudioFilterRead(float[] data, int channels)
        {
            if (Suspended || channels <= 0) return;
            Interlocked.Increment(ref revision);
            long cursor = published;
            for (int i = 0; i < data.Length; i += channels)
            {
                float sum = 0;
                for (int c = 0; c < channels; c++) sum += data[i + c];
                history[(int)(cursor++ % Capacity)] = sum / channels;
            }
            Volatile.Write(ref published, cursor);
            Interlocked.Increment(ref revision);
        }

        /// <summary>复制以 end 为右开边界的单声道窗口。开头补零，若写入恰好重叠，等下帧再读。</summary>
        internal bool TryCopyWindow(long origin, long end, float[] window)
        {
            int before = Volatile.Read(ref revision);
            long latest = Samples;
            if ((before & 1) != 0 || end > latest || end < origin || latest - end > Capacity - window.Length)
                return false;

            int length = (int)Math.Min(window.Length, end - origin);
            int padding = window.Length - length;
            if (padding > 0) Array.Clear(window, 0, padding);
            int start = (int)((end - length) % Capacity);
            int first = Math.Min(length, Capacity - start);
            Array.Copy(history, start, window, padding, first);
            if (length > first) Array.Copy(history, 0, window, padding + first, length - first);

            Thread.MemoryBarrier();
            return Volatile.Read(ref revision) == before;
        }
    }
}
