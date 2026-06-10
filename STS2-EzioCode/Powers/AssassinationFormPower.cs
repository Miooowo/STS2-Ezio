using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace STS2Ezio.Scripts;

/// <summary>刺杀形态被动：受击后若生命低于 30%，再获得 1 层缓冲与 1 层潜行暗杀（每回合最多 1 次）。</summary>
[RegisterPower]
public sealed class AssassinationFormPower : ModPowerTemplate
{
    private sealed class Data
    {
        public bool TriggeredLowHpThisTurn;
    }

    private const float LowHpThreshold = 0.3f;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: "res://icon.svg",
        BigIconPath: "res://icon.svg");

    protected override object InitInternalData() => new Data();

    public override Task AfterSideTurnStart(CombatSide side, Sts2CombatState combatState)
    {
        if (side == Owner.Side)
            GetInternalData<Data>().TriggeredLowHpThisTurn = false;
        return Task.CompletedTask;
    }

    public override async Task AfterDamageReceived(
        PlayerChoiceContext choiceContext,
        Creature target,
        DamageResult result,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        if (!ReferenceEquals(target, Owner) || Owner is not { IsAlive: true })
            return;
        if (dealer is not { IsAlive: true, IsEnemy: true })
            return;
        if (!props.IsPoweredAttack() || result.WasFullyBlocked)
            return;

        var data = GetInternalData<Data>();
        if (data.TriggeredLowHpThisTurn)
            return;

        var ratio = Owner.MaxHp > 0 ? (double)Owner.CurrentHp / Owner.MaxHp : 1.0;
        if (ratio >= LowHpThreshold)
            return;

        data.TriggeredLowHpThisTurn = true;
        Flash();

        await EzioSts2ApiCompat.ApplyPower<BufferPower>(Owner, 1m, Owner, null, choiceContext);
        await EzioSts2ApiCompat.ApplyPower<StealthAssassinationPower>(Owner, 1m, Owner, null, choiceContext);
    }
}
