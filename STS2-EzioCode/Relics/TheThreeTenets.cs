using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace STS2Ezio.Scripts;

/// <summary>
/// 刺客三诫：跨战斗累积同步率（遗物计数器）；攻击触发刺杀、反制击杀命中带白袍焦点的敌人、击杀攻击目标时提升。
/// 己方回合开始时若同步率达到 100%，释放「信仰烙下之时」并清零同步率。
/// </summary>
[RegisterRelic(typeof(EzioRelicPool))]
[RegisterCharacterStarterRelic(typeof(EzioCharacter))]
public class TheThreeTenets : ModRelicTemplate
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    public override bool ShowCounter => true;

    public override int DisplayAmount => SyncPercent;

    protected override IEnumerable<DynamicVar> CanonicalVars => [];

    public override RelicAssetProfile AssetProfile => new(
        IconPath: $"res://STS2-Ezio/images/relics/{GetType().Name}.png",
        IconOutlinePath: $"res://STS2-Ezio/images/relics/{GetType().Name}.png",
        BigIconPath: $"res://STS2-Ezio/images/relics/{GetType().Name}.png");

    // private const string SyncHoverLocEntry = "STS2_EZIO_THREE_TENETS_SYNC.description";

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        EzioTipFactory.Static(EzioStaticHoverTip.SyncRate),
        EzioTipFactory.Static(EzioStaticHoverTip.BrandingOfFaith),
        HoverTipFactory.FromCard<EdgeofFaith>(),
        HoverTipFactory.FromCard<ArrowofFaith>(),
        HoverTipFactory.FromCard<DeathIsNotCruel>(),
    ];

    [SavedProperty]
    public int SyncPercent { get; set; }

    public override async Task AfterSideTurnStart(CombatSide side, Sts2CombatState combatState)
    {
        if (side != Owner.Creature.Side)
            return;
        if (Owner is not Player player)
            return;
        if (player.Character is not EzioCharacter)
            return;
        if (SyncPercent < 100)
            return;
        if (player.Creature.CombatState == null || CombatManager.Instance.IsOverOrEnding)
            return;

        Flash();
        if (await BrandingOfFaithFlow.RunAsync(player))
        {
            SyncPercent = 0;
            InvokeDisplayAmountChanged();
        }
    }

    public override Task AfterDamageGiven(
        PlayerChoiceContext choiceContext,
        Creature? dealer,
        DamageResult result,
        ValueProp props,
        Creature target,
        CardModel? cardSource)
    {
        if (BrandingOfFaithFlow.SuppressSync)
            return Task.CompletedTask;
        if (Owner is not Player ownerPlayer)
            return Task.CompletedTask;
        if (ownerPlayer.Character is not EzioCharacter)
            return Task.CompletedTask;
        if (cardSource is null || dealer is not { IsPlayer: true } || dealer.Player != Owner)
            return Task.CompletedTask;
        if (!target.IsEnemy || !props.IsPoweredAttack() || result.TotalDamage <= 0)
            return Task.CompletedTask;

        if (cardSource.HasModKeyword(EzioKeyWord.assassination))
            TryAddSync(5);

        if (cardSource is CounterKill && target.GetPower<WhiteRobeFocusPower>() != null)
            TryAddSync(5);

        if (result.WasTargetKilled)
            TryAddSync(10);

        return Task.CompletedTask;
    }

    /// <summary>供其它遗物（如船长剑）在回合结束等时机增加同步率。</summary>
    public void AddSyncPercent(int delta) => TryAddSync(delta);

    private void TryAddSync(int delta)
    {
        if (delta <= 0 || SyncPercent >= 100)
            return;
        SyncPercent = System.Math.Min(100, SyncPercent + delta);
        InvokeDisplayAmountChanged();
    }
}
