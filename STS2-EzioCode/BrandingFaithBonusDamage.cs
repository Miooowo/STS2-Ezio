using MegaCrit.Sts2.Core.Entities.Creatures;

namespace STS2Ezio.Scripts;

internal static class BrandingFaithBonusDamage
{
    public const int BaseDamage = 6;
    public const int BonusDamage = 9;

    public static bool ArrowGetsBonus(Creature? victim) =>
        victim is { IsAlive: true, IsEnemy: true } && HpRatio(victim) <= 0.5;

    public static bool EdgeGetsBonus(Creature? victim) =>
        victim is { IsAlive: true, IsEnemy: true } && HpRatio(victim) >= 0.5;

    public static int ResolveArrowDamage(Creature? victim) =>
        ArrowGetsBonus(victim) ? BonusDamage : BaseDamage;

    public static int ResolveEdgeDamage(Creature? victim) =>
        EdgeGetsBonus(victim) ? BonusDamage : BaseDamage;

    private static double HpRatio(Creature victim) =>
        victim.MaxHp > 0 ? (double)victim.CurrentHp / victim.MaxHp : 1.0;
}
