using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace STS2Ezio.Scripts;

/// <summary>屠刀战斗增益：按主武器分支改写伤害乘区。</summary>
[RegisterPower]
public sealed class ButcherKnifeCombatPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: "res://icon.svg",
        BigIconPath: "res://icon.svg");

    public override LocString Description
    {
        get
        {
            if (!IsMutable || Owner?.Player is not Player p || p.Character is not EzioCharacter)
                return new LocString("powers", base.Id.Entry + ".description");
            if (p.GetRelic<VenetianFalchion>() != null)
                return new LocString("powers", base.Id.Entry + ".description_venetian_main");
            if (p.GetRelic<CondottieroWarhammer>() != null)
                return new LocString("powers", base.Id.Entry + ".description_condottiero_main");
            if (p.GetRelic<CaptainSword>() != null)
                return new LocString("powers", base.Id.Entry + ".description_captain_main");
            return new LocString("powers", base.Id.Entry + ".description");
        }
    }

    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props, Creature? dealer,
        CardModel? cardSource)
    {
        if (Owner.Player is not Player player || player.Character is not EzioCharacter)
            return 1m;
        if (!ReferenceEquals(dealer, Owner))
            return 1m;
        if (target is not { IsAlive: true, IsEnemy: true })
            return 1m;
        if (cardSource is not null && cardSource.Type != CardType.Attack)
            return 1m;
        if (!props.IsPoweredAttack())
            return 1m;

        if (player.GetRelic<VenetianFalchion>() != null)
        {
            if (EzioCombatContext.IsExtraActionTraumaContext(player))
                return 2m;
            return 1m;
        }

        if (player.GetRelic<CondottieroWarhammer>() != null)
        {
            if (!EzioCombatContext.InBrandingOfFaith)
                return 1m;
            var mult = 1.15m;
            if (ButcherKnife.HasNoOtherAliveEnemyAllies(target))
                mult *= 1.3m;
            return mult;
        }

        if (player.GetRelic<CaptainSword>() != null && target.GetPowerAmount<PoisonPower>() > 0)
            return 1.15m;
        return 1m;
    }
}
