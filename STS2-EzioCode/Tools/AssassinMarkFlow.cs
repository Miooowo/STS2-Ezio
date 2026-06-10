namespace STS2Ezio.Scripts;

/// <summary>防止印记触发的「行于黑暗」追击再次叠印记或递归触发。</summary>
public static class AssassinMarkFlow
{
    private static int _suppressPursuitDepth;

    public static bool IsPursuitSuppressed => _suppressPursuitDepth > 0;

    public static void EnterPursuitSuppress()
    {
        _suppressPursuitDepth++;
    }

    public static void ExitPursuitSuppress()
    {
        if (_suppressPursuitDepth > 0)
            _suppressPursuitDepth--;
    }
}
