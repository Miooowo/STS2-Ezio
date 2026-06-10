using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace STS2Ezio.Scripts;

/// <summary>STS2 0.104+ API 差异封装（PowerCmd.Apply 需 <see cref="PlayerChoiceContext"/> 等）。</summary>
internal static class EzioSts2ApiCompat
{
    public static Task<T?> ApplyPower<T>(
        Creature target,
        decimal amount,
        Creature? applier,
        CardModel? cardSource,
        PlayerChoiceContext? choiceContext = null,
        bool silent = false)
        where T : PowerModel
    {
#if !STS2_AT_LEAST_0_104_0
        return PowerCmd.Apply<T>(target, amount, applier, cardSource, silent);
#else
        return PowerCmd.Apply<T>(
            choiceContext ?? new ThrowingPlayerChoiceContext(),
            target,
            amount,
            applier,
            cardSource,
            silent);
#endif
    }

    public static Task<CardPileAddResult> AddGeneratedCardToCombat(
        CardModel card,
        PileType pileType,
        Player owner,
        CardPilePosition position = CardPilePosition.Bottom)
    {
#if !STS2_AT_LEAST_0_105_0
        _ = owner;
        return CardPileCmd.AddGeneratedCardToCombat(card, pileType, addedByPlayer: true, position);
#else
        return CardPileCmd.AddGeneratedCardToCombat(card, pileType, owner, position);
#endif
    }

    public static T? CreateCard<T>(Sts2CombatState? combatState, Player owner)
        where T : CardModel
    {
        if (combatState is CombatState combat)
            return combat.CreateCard<T>(owner);
        return null;
    }
}
