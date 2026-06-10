using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.CardPiles;
using STS2RitsuLib.Content;
using STS2RitsuLib.Interop.AutoRegistration;

namespace STS2Ezio.Scripts;

[RegisterOwnedCardPile(
    LocalPileStem,
    Scope = ModCardPileScope.CombatOnly,
    Style = ModCardPileUiStyle.BottomRight,
    IconPath = "res://STS2-Ezio/images/energy_ezio_big.png")]
public sealed class EzioCardPile
{
    public const string LocalPileStem = "ezio_deck";

    public static string QualifiedId => ModContentRegistry.GetQualifiedCardPileId(Entry.ModId, LocalPileStem);

    public static PileType Type => ModCardPileRegistry.GetPileType(QualifiedId);

    public static async Task AddGeneratedCardToPile(CardModel card)
    {
        if (card.Owner == null)
            return;
        await EzioSts2ApiCompat.AddGeneratedCardToCombat(card, Type, card.Owner, CardPilePosition.Bottom);
    }

    public static async Task AddGeneratedCardToPile<TCard>(Player owner)
        where TCard : CardModel
    {
        var combat = owner.Creature.CombatState;
        if (combat == null)
            return;

        var generated = EzioSts2ApiCompat.CreateCard<TCard>(combat, owner);
        if (generated == null)
            return;
        await AddGeneratedCardToPile(generated);
    }
}
