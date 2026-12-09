using UnityEngine;

namespace MEJA.V03
{
    public enum BeatResult { Pending, Hit, Miss }

    /// <summary>结合目标时间、玩家位置和路径判定一次节点。</summary>
    public static class BeatJudge
    {
        /// <summary>命中需要同时满足时间窗口、节点半径和当前路径；窗口结束后记为错过。</summary>
        public static BeatResult Evaluate(BeatNodeData node, double songTime, float window,
            Vector2 player, Vector2 target, GrayboxArea area)
        {
            return EvaluateAt(node, node != null ? node.time : 0d, songTime, window, player, target, area);
        }

        /// <summary>按本轮安排的目标时间判定；地下切换后可使用重新安排的时间。</summary>
        public static BeatResult EvaluateAt(BeatNodeData node, double targetTime, double songTime, float window,
            Vector2 player, Vector2 target, GrayboxArea area)
        {
            if (node == null) return BeatResult.Miss;
            double delta = songTime - targetTime;
            if (delta > window) return BeatResult.Miss;
            if (delta >= -window && area == node.area && Vector2.Distance(player, target) <= Mathf.Max(0f, node.radius))
                return BeatResult.Hit;
            return BeatResult.Pending;
        }
    }
}
