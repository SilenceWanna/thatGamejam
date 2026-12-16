using UnityEditor;

/// <summary>等 Unity 完成启动时的搜索索引初始化，再在隔离副本进入播放模式。</summary>
public static class GrayboxBatchCheck
{
    private static void AfterStartup(EditorApplication.CallbackFunction run)
    {
        EditorApplication.delayCall += () => EditorApplication.delayCall += run;
    }

    public static void Structure() => AfterStartup(GrayboxQuickCheck.Run);
    public static void Curve() => AfterStartup(GrayboxSpectrumCurveCheck.Run);
    public static void Idle() => AfterStartup(GrayboxIdleCheck.Run);
    public static void Physics() => AfterStartup(GrayboxPhysicsSpectrumCheck.Run);
    public static void Timbre() => AfterStartup(GrayboxTimbreCheck.Run);
    public static void Mute() => AfterStartup(GrayboxMuteSpectrumCheck.Run);
    public static void Keyboard() => AfterStartup(KeyboardInputCheck.Run);
    public static void LateCue() => AfterStartup(GrayboxLateCueCheck.Run);
    public static void ReturnRoute() => AfterStartup(GrayboxReturnRouteCheck.Run);
    public static void LateSwitchRoute() => AfterStartup(GrayboxLateSwitchRouteCheck.Run);
    public static void ThreeRounds() => AfterStartup(GrayboxThreeRoundsCheck.Run);
}
