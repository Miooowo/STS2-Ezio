using System.Collections.Generic;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Cards.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;
using MegaCrit.Sts2.Core.HoverTips;

namespace STS2Ezio.Scripts;

[RegisterCard(typeof(EzioCardPool))]
public class CounterKill : ModCardTemplate
{
    private const int BaseCost = 6;
    private const CardType CardKind = CardType.Attack;
    private const CardRarity CardRarityKind = CardRarity.Token;
    private const TargetType TargetKind = TargetType.AnyEnemy;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: "res://STS2-Ezio/images/char_select_ezio.png");

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(22, ValueProp.Move)
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [CardKeyword.Retain, ModKeywordRegistry.GetCardKeyword(EzioKeyWord.assassination)];

    public CounterKill() : base(BaseCost, CardKind, CardRarityKind, TargetKind, showInCardLibrary: false)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target == null)
            return;

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        if (Keywords.Contains(CardKeyword.Exhaust) && Owner != null)
            await EzioCardPile.AddGeneratedCardToPile<CounterKill>(Owner);
    }

    public override (PileType, CardPilePosition) ModifyCardPlayResultPileTypeAndPosition(
        CardModel card,
        bool isAutoPlay,
        ResourceInfo resources,
        PileType pileType,
        CardPilePosition position)
    {
        if (!ReferenceEquals(card, this))
            return (pileType, position);

        // 被标记为消耗（例如格斗记忆自动打出）时，改为移出牌堆。
        if (Keywords.Contains(CardKeyword.Exhaust))
            return (PileType.None, position);

        // 常规打出后回到艾吉奥牌堆。
        return (EzioCardPile.Type, position);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(6);
    }
}
