using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;
using MegaCrit.Sts2.Core.HoverTips;

namespace STS2Ezio.Scripts;

[RegisterRelic(typeof(EzioMainWeaponRelicPool))]
public sealed class VenetianFalchion : ModRelicTemplate
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromCard<ActingInTheDark>(),
        HoverTipFactory.FromPower<AssassinMarkPower>(),
    ];
    public override RelicRarity Rarity => RelicRarity.Rare;

    public override RelicAssetProfile AssetProfile => new(
        IconPath: $"res://STS2-Ezio/images/relics/{GetType().Name}.png",
        IconOutlinePath: $"res://STS2-Ezio/images/relics/{GetType().Name}.png",
        BigIconPath: $"res://STS2-Ezio/images/relics/{GetType().Name}.png");

    public override async Task AfterDamageGiven(
        PlayerChoiceContext choiceContext,
        Creature? dealer,
        DamageResult result,
        ValueProp props,
        Creature target,
        CardModel? cardSource)
    {
        if (AssassinMarkFlow.IsPursuitSuppressed)
            return;
        if (Owner is not Player ezioPlayer || ezioPlayer.Character is not EzioCharacter)
            return;
        if (dealer is null || ReferenceEquals(dealer, ezioPlayer.Creature))
            return;
        if (!target.IsEnemy || !props.IsPoweredAttack() || result.TotalDamage <= 0)
            return;
        var mark = target.GetPower<AssassinMarkPower>();
        if (mark is not { Amount: >= 1 })
            return;
        var combat = ezioPlayer.Creature.CombatState;
        if (combat == null)
            return;

        AssassinMarkFlow.EnterPursuitSuppress();
        try
        {
            await EzioSts2ApiCompat.ApplyPower<AssassinMarkPower>(target, -1m, ezioPlayer.Creature, null);
            var card = EzioSts2ApiCompat.CreateCard<ActingInTheDark>(combat, ezioPlayer);
            if (card == null)
                return;
            card.AddModKeyword(ModKeywordRegistry.GetCardKeyword(EzioKeyWord.pursuit));
            try
            {
                await CardCmd.AutoPlay(choiceContext, card, target);
            }
            finally
            {
                card.RemoveModKeyword(EzioKeyWord.pursuit);
            }
        }
        finally
        {
            AssassinMarkFlow.ExitPursuitSuppress();
        }
    }
}
