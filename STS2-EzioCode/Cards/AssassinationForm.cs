using System.Collections.Generic;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace STS2Ezio.Scripts;

/// <summary>刺杀形态：获得缓冲与潜行暗杀；受击低血时再触发（见 <see cref="AssassinationFormPower"/>）。</summary>
[RegisterCard(typeof(EzioCardPool))]
public sealed class AssassinationForm : ModCardTemplate
{
    private const int BaseCost = 3;
    private const CardType CardKind = CardType.Power;
    private const CardRarity CardRarityKind = CardRarity.Rare;
    private const TargetType TargetKind = TargetType.Self;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: "res://STS2-Ezio/images/char_select_ezio.png");

    // public override IEnumerable<CardKeyword> CanonicalKeywords =>
    //     [ModKeywordRegistry.GetCardKeyword(EzioKeyWord.assassination)];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromPower<BufferPower>(),
        HoverTipFactory.FromPower<StealthAssassinationPower>(),
        HoverTipFactory.FromPower<AssassinationFormPower>(),
    ];

    public AssassinationForm() : base(BaseCost, CardKind, CardRarityKind, TargetKind, showInCardLibrary: true)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (Owner?.Creature is not { IsAlive: true } creature)
            return;

        await EzioSts2ApiCompat.ApplyPower<BufferPower>(creature, 1m, creature, this, choiceContext);
        await EzioSts2ApiCompat.ApplyPower<StealthAssassinationPower>(creature, 1m, creature, this, choiceContext);
        await EzioSts2ApiCompat.ApplyPower<AssassinationFormPower>(creature, 1m, creature, this, choiceContext);
    }
}
