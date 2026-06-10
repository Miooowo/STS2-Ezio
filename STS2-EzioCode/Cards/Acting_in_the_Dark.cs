using System.Collections.Generic;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Cards.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace STS2Ezio.Scripts;

[RegisterCharacterStarterCard(typeof(EzioCharacter), 5)]
[RegisterCard(typeof(EzioCardPool))]
public class ActingInTheDark : ModCardTemplate
{
    private const int BaseCost = 2;
    private const CardType CardKind = CardType.Attack;
    private const CardRarity CardRarityKind = CardRarity.Basic;
    private const TargetType TargetKind = TargetType.AnyEnemy;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://STS2-Ezio/images/cards/{GetType().Name}.png");

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(18, ValueProp.Move)
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [ModKeywordRegistry.GetCardKeyword(EzioKeyWord.assassination)];

    public ActingInTheDark() : base(BaseCost, CardKind, CardRarityKind, TargetKind, showInCardLibrary: true)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this)
            .Targeting(cardPlay.Target!)
            .Execute(choiceContext);

        if (AssassinMarkFlow.IsPursuitSuppressed)
            return;
        if (Owner is not Player owner || owner.GetRelic<VenetianFalchion>() == null)
            return;
        if (cardPlay.Target is not Creature t || !t.IsAlive || !t.IsEnemy)
            return;
        var cur = t.GetPower<AssassinMarkPower>()?.Amount ?? 0;
        if (cur >= AssassinMarkPower.MaxStacks)
            return;
        await EzioSts2ApiCompat.ApplyPower<AssassinMarkPower>(t, 1m, Owner.Creature, this);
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

        // 屠刀临时生成的「行于黑暗」在本场战斗中始终回到艾吉奥牌堆。
        if (ButcherKnife.IsGeneratedPursuitCard(this))
            return (EzioCardPile.Type, position);

        return (pileType, position);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4);
    }
}
