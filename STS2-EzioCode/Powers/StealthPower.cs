using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace STS2Ezio.Scripts;

/// <summary>
/// 潜行：每层使你受到的敌方伤害降低 25%；达到 10 层时，消耗 10 层并获得 1 层隐匿。
/// </summary>
[RegisterPower]
public sealed class StealthPower : ModPowerTemplate
{
    private sealed class Data
    {
        public bool IsResolvingThreshold;
    }

    private const int ThresholdStacks = 10;
    private const decimal DamageTakenFactorPerStack = 0.75m;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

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
        if (amount <= 0m || Amount <= 0m)
            return 1m;
        if (target != Owner || dealer is not { IsEnemy: true, IsAlive: true })
            return 1m;

        var factor = 1m;
        for (var i = 0; i < (int)Amount; i++)
            factor *= DamageTakenFactorPerStack;
        return factor;
    }

#if STS2_AT_LEAST_0_104_0
    public override async Task AfterPowerAmountChanged(
        PlayerChoiceContext choiceContext,
        PowerModel power,
        decimal amount,
        Creature? applier,
        CardModel? cardSource)
    {
        if (!ReferenceEquals(power, this))
            return;

        await ResolveThreshold(choiceContext, applier, cardSource);
    }
#else
    public override async Task AfterPowerAmountChanged(
        PowerModel power,
        decimal amount,
        Creature? applier,
        CardModel? cardSource)
    {
        if (!ReferenceEquals(power, this))
            return;

        await ResolveThreshold(new ThrowingPlayerChoiceContext(), applier, cardSource);
    }
#endif

    private async Task ResolveThreshold(PlayerChoiceContext choiceContext, Creature? applier, CardModel? cardSource)
    {
        if (Owner is not { IsAlive: true } owner || Amount < ThresholdStacks)
            return;

        var data = GetInternalData<Data>();
        if (data.IsResolvingThreshold)
            return;

        data.IsResolvingThreshold = true;
        try
        {
            while (Amount >= ThresholdStacks)
            {
                Flash();

                for (var i = 0; i < ThresholdStacks && Amount > 0m; i++)
                    await PowerCmd.Decrement(this);

                await EzioSts2ApiCompat.ApplyPower<HiddenPower>(
                    owner,
                    1m,
                    applier ?? owner,
                    cardSource,
                    choiceContext);
            }
        }
        finally
        {
            data.IsResolvingThreshold = false;
        }
    }
}
