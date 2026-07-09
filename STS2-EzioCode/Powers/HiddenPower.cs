using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace STS2Ezio.Scripts;

/// <summary>隐匿：本回合内敌人对你造成的伤害降低 100%，并在回合结束时移除。</summary>
[RegisterPower]
public sealed class HiddenPower : ModPowerTemplate
{
    private sealed class Data
    {
        public bool ExpireAtNextTurnEnd = true;
    }

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: "res://icon.svg",
        BigIconPath: "res://icon.svg");

    protected override object InitInternalData() => new Data();

    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        if (amount <= 0m)
            return 1m;
        if (target != Owner || dealer is not { IsEnemy: true, IsAlive: true })
            return 1m;

        return 0m;
    }

    public override async Task AfterTurnEnd(PlayerChoiceContext choiceContext, CombatSide side)
    {
        var data = GetInternalData<Data>();
        if (!data.ExpireAtNextTurnEnd)
            return;

        data.ExpireAtNextTurnEnd = false;
        await PowerCmd.Remove(this);
    }
}
