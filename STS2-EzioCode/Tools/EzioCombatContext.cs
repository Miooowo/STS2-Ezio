using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Players;

namespace STS2Ezio.Scripts;

/// <summary>跨系统战斗上下文：信仰烙下之时与「额外行动」创伤加成对齐。</summary>
public static class EzioCombatContext
{
    /// <summary>「信仰烙下之时」流程进行中（视为额外行动语境，不插入整回合）。</summary>
    public static bool InBrandingOfFaith { get; set; }

    public static bool IsExtraActionTraumaContext(Player? player)
    {
        if (player == null)
            return false;
        if (InBrandingOfFaith)
            return true;
        if (CombatManager.Instance is not { IsInProgress: true } cm)
            return false;
        return cm.PlayersTakingExtraTurn.Contains(player);
    }
}
