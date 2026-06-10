using System.Collections.Generic;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Cards.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace STS2Ezio.Scripts;

[RegisterCard(typeof(EzioCardPool))]
public sealed class DeathIsNotCruel : ModCardTemplate
{
    private const int BaseCost = -1;
    private const CardType CardKind = CardType.Attack;
    private const CardRarity CardRarityKind = CardRarity.Token;
    private const TargetType TargetKind = TargetType.AnyEnemy;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: "res://STS2-Ezio/images/char_select_ezio.png");

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(42, ValueProp.Move)
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [ModKeywordRegistry.GetCardKeyword(EzioKeyWord.assassination)];

    public override bool CanBeGeneratedInCombat => true;

    public override int MaxUpgradeLevel => 0;

    public DeathIsNotCruel() : base(BaseCost, CardKind, CardRarityKind, TargetKind, showInCardLibrary: false)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target is null || !cardPlay.Target.IsAlive)
            return;
        await DamageCmd.Attack(42)
            .FromCard(this)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }
}
