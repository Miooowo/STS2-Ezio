using System.Collections.Generic;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace STS2Ezio.Scripts;

/// <summary>潜行暗杀：造成伤害 +30%/层；受到敌人攻击伤害 -40%/层（意图显示，见 ColossusPower）。</summary>
[RegisterPower]
public sealed class StealthAssassinationPower : ModPowerTemplate
{
    private const string DamageDecreaseKey = "DamageDecrease";

    private const decimal DamageDealtBonusPerStack = 0.3m;
    private const decimal DamageTakenFactorPerStack = 0.6m;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: "res://icon.svg",
        BigIconPath: "res://icon.svg");

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar(DamageDecreaseKey, DamageTakenFactorPerStack)];

    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props, Creature? dealer,
        CardModel? cardSource)
    {
        if (amount <= 0m || Amount <= 0m)
            return 1m;

        if (dealer == Owner)
            return 1m + DamageDealtBonusPerStack * Amount;

        if (target != Owner || dealer is not { IsEnemy: true })
            return 1m;
        if (!props.IsPoweredAttack())
            return 1m;

        return GetDamageTakenMultiplier();
    }

    private decimal GetDamageTakenMultiplier()
    {
        var factor = 1m;
        for (var i = 0; i < (int)Amount; i++)
            factor *= DamageTakenFactorPerStack;
        return factor;
    }

    public override async Task AfterTurnEnd(PlayerChoiceContext choiceContext, CombatSide side)
    {
        if (side != CombatSide.Enemy || Amount <= 0m)
            return;
        await PowerCmd.Decrement(this);
    }
}
