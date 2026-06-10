using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Cards.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace STS2Ezio.Scripts;

[RegisterCard(typeof(EzioCardPool))]
public sealed class ArrowofFaith : ModCardTemplate, KnowledgeDemon.IChoosable
{
    private const int BaseCost = -1;
    private const CardType CardKind = CardType.Attack;
    private const CardRarity CardRarityKind = CardRarity.Token;
    private const TargetType TargetKind = TargetType.None;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: "res://STS2-Ezio/images/char_select_ezio.png");

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(BrandingFaithBonusDamage.BaseDamage, ValueProp.Move)
    ];

    protected override bool ShouldGlowGoldInternal =>
        BrandingFaithBonusDamage.ArrowGetsBonus(BrandingOfFaithFlow.CurrentVictim);

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [ModKeywordRegistry.GetCardKeyword(EzioKeyWord.assassination)];

    public override bool CanBeGeneratedInCombat => true;

    public override int MaxUpgradeLevel => 0;

    public ArrowofFaith() : base(BaseCost, CardKind, CardRarityKind, TargetKind, showInCardLibrary: false)
    {
    }

    public async Task OnChosen()
    {
        var ctx = BrandingOfFaithFlow.ChoiceContext ?? new BlockingPlayerChoiceContext();
        var victim = BrandingOfFaithFlow.CurrentVictim;
        if (victim is not { IsAlive: true, IsEnemy: true })
            return;

        var dmg = BrandingFaithBonusDamage.ResolveArrowDamage(victim);

        await DamageCmd.Attack(dmg)
            .FromCard(this)
            .Targeting(victim)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(ctx);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target is not Creature t || !t.IsAlive)
            return;
        var dmg = BrandingFaithBonusDamage.ResolveArrowDamage(t);
        await DamageCmd.Attack(dmg)
            .FromCard(this)
            .Targeting(t)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }
}
