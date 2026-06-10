using System.Collections.Generic;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace STS2Ezio.Scripts;

/// <summary>仅用于「信仰烙下之时」在 SimpleGrid 中代表一名可选敌人（绑定 MarkedEnemy）。</summary>
[RegisterCard(typeof(EzioCardPool))]
public sealed class BrandingEnemyPickCard : ModCardTemplate
{
    private const int BaseCost = -1;
    private const CardType CardKind = CardType.Skill;
    private const CardRarity CardRarityKind = CardRarity.Token;
    private const global::MegaCrit.Sts2.Core.Entities.Cards.TargetType TargetKindEnum =
        global::MegaCrit.Sts2.Core.Entities.Cards.TargetType.None;

    public Creature? MarkedEnemy { get; set; }

    public override bool HasBuiltInOverlay => MarkedEnemy?.Monster != null;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: "res://STS2-Ezio/images/char_select_ezio.png");

    protected override IEnumerable<DynamicVar> CanonicalVars => [];

    public BrandingEnemyPickCard() : base(BaseCost, CardKind, CardRarityKind, TargetKindEnum, showInCardLibrary: false)
    {
    }

    public override bool CanBeGeneratedInCombat => true;
}
