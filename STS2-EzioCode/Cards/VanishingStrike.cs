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

namespace STS2Ezio.Scripts;

/// <summary>Common 占位攻击牌，使卡池满足战斗奖励稀有度掷骰；可后续替换为正式设计。</summary>
[RegisterCard(typeof(EzioCardPool))]
public sealed class VanishingStrike : ModCardTemplate
{
    private const int BaseCost = 1;
    private const CardType CardKind = CardType.Attack;
    private const CardRarity CardRarityKind = CardRarity.Common;
    private const TargetType TargetKind = TargetType.AnyEnemy;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: "res://STS2-Ezio/images/char_select_ezio.png");

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(9, ValueProp.Move)
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [ModKeywordRegistry.GetCardKeyword(EzioKeyWord.assassination)];

    public VanishingStrike() : base(BaseCost, CardKind, CardRarityKind, TargetKind, showInCardLibrary: true)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this)
            .Targeting(cardPlay.Target!)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
    }
}
