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

/// <summary>多槽五指剑节律：默认在额外行动期间提高攻击伤害；船长剑主武器时对中毒增伤；佣兵队长战锤主武器时在信仰烙下之时内增伤。</summary>
[RegisterPower]
public sealed class CinquedeaTraumaAmpPower : ModPowerTemplate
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
            if (p.GetRelic<CaptainSword>() != null)
                return new LocString("powers", base.Id.Entry + ".description_captain_main");
            if (p.GetRelic<CondottieroWarhammer>() != null)
                return new LocString("powers", base.Id.Entry + ".description_condottiero_main");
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

        if (player.GetRelic<CaptainSword>() != null)
        {
            if (target.GetPowerAmount<PoisonPower>() > 0)
                return 1.15m;
            return 1m;
        }

        if (player.GetRelic<CondottieroWarhammer>() != null)
        {
            if (EzioCombatContext.InBrandingOfFaith)
                return 1.15m;
            if (EzioCombatContext.IsExtraActionTraumaContext(player))
                return 1.5m;
            return 1m;
        }

        if (!EzioCombatContext.IsExtraActionTraumaContext(player))
            return 1m;
        return 1.5m;
    }
}
