using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace STS2Ezio.Scripts;

/// <summary>主武器：佣兵队长战锤（英文 Condottiero War Hammer）。「信仰烙下之时」内各段攻击固定增伤；友方能力牌叠「鹰的指引」与同步率。</summary>
[RegisterRelic(typeof(EzioMainWeaponRelicPool))]
public sealed class CondottieroWarhammer : ModRelicTemplate
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    public override RelicAssetProfile AssetProfile => new(
        IconPath: $"res://STS2-Ezio/images/relics/{GetType().Name}.png",
        IconOutlinePath: $"res://STS2-Ezio/images/relics/{GetType().Name}.png",
        BigIconPath: $"res://STS2-Ezio/images/relics/{GetType().Name}.png");

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (Owner is not Player ezio || ezio.Character is not EzioCharacter)
            return;
        if (ezio.Creature.CombatState == null || CombatManager.Instance.IsOverOrEnding)
            return;

        var card = cardPlay.Card;
        if (card.Type != CardType.Power)
            return;

        var actor = card.Owner;
        if (ReferenceEquals(actor, ezio))
            return;
        if (actor.Creature.Side != ezio.Creature.Side)
            return;

        var cur = ezio.Creature.GetPowerAmount<EaglesGuidancePower>();
        if (cur >= EaglesGuidancePower.MaxStacks)
            return;

        Flash();
        await EzioSts2ApiCompat.ApplyPower<EaglesGuidancePower>(ezio.Creature, 1m, ezio.Creature, card);

        if (!BrandingOfFaithFlow.SuppressSync)
        {
            var tenets = ezio.GetRelic<TheThreeTenets>();
            tenets?.AddSyncPercent(10);
        }
    }
}
