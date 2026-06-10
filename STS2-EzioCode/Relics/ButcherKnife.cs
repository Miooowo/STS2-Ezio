using System.Linq;
using System.Runtime.CompilerServices;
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
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace STS2Ezio.Scripts;

/// <summary>副武器：屠刀。按主武器分支提供不同战斗收益。</summary>
[RegisterRelic(typeof(EzioOffWeaponRelicPool))]
public sealed class ButcherKnife : ModRelicTemplate
{
    private sealed class GeneratedPursuitMarker
    {
    }

    private static readonly ConditionalWeakTable<CardModel, GeneratedPursuitMarker> GeneratedPursuitCards = new();

    private int _venetianPursuitTriggersThisTurn;

    public override RelicRarity Rarity => RelicRarity.Rare;

    public override RelicAssetProfile AssetProfile => new(
        IconPath: $"res://STS2-Ezio/images/relics/{GetType().Name}.png",
        IconOutlinePath: $"res://STS2-Ezio/images/relics/{GetType().Name}.png",
        BigIconPath: $"res://STS2-Ezio/images/relics/{GetType().Name}.png");

    public override async Task BeforeCombatStart()
    {
        if (Owner is not Player player || player.Character is not EzioCharacter)
            return;
        if (player.Creature.CombatState == null)
            return;

        var existing = player.Creature.GetPower<ButcherKnifeCombatPower>();
        if (existing != null)
            await PowerCmd.Remove(existing);
        await EzioSts2ApiCompat.ApplyPower<ButcherKnifeCombatPower>(player.Creature, 1m, player.Creature, null);
    }

    public override Task AfterSideTurnStart(CombatSide side, Sts2CombatState combatState)
    {
        if (side != Owner.Creature.Side)
            return Task.CompletedTask;
        _venetianPursuitTriggersThisTurn = 0;
        return Task.CompletedTask;
    }

    public override async Task AfterDeath(PlayerChoiceContext choiceContext, Creature creature, bool wasRemovalPrevented,
        float deathAnimLength)
    {
        if (wasRemovalPrevented || !creature.IsEnemy)
            return;
        if (Owner is not Player ezioPlayer || ezioPlayer.Character is not EzioCharacter)
            return;
        if (ezioPlayer.GetRelic<VenetianFalchion>() == null)
            return;
        if (_venetianPursuitTriggersThisTurn >= 2)
            return;

        var combat = ezioPlayer.Creature.CombatState;
        if (combat == null || CombatManager.Instance.IsOverOrEnding)
            return;
        var victim = FindLowestHpRatioEnemy(combat);
        if (victim == null)
            return;
        var pursuitCard = PickOwnedActingInTheDark(ezioPlayer);
        if (pursuitCard == null)
        {
            pursuitCard = EzioSts2ApiCompat.CreateCard<ActingInTheDark>(combat, ezioPlayer);
            if (pursuitCard == null)
                return;
            MarkGeneratedPursuitCard(pursuitCard);
            await EzioCardPile.AddGeneratedCardToPile(pursuitCard);
        }
        _venetianPursuitTriggersThisTurn++;
        Flash();
        AssassinMarkFlow.EnterPursuitSuppress();
        try
        {
            pursuitCard.AddModKeyword(ModKeywordRegistry.GetCardKeyword(EzioKeyWord.pursuit));
            try
            {
                await CardCmd.AutoPlay(choiceContext, pursuitCard, victim);
            }
            finally
            {
                pursuitCard.RemoveModKeyword(EzioKeyWord.pursuit);
            }
        }
        finally
        {
            AssassinMarkFlow.ExitPursuitSuppress();
        }
    }

    public override async Task AfterDamageGiven(
        PlayerChoiceContext choiceContext,
        Creature? dealer,
        DamageResult result,
        ValueProp props,
        Creature target,
        CardModel? cardSource)
    {
        if (Owner is not Player ownerPlayer || ownerPlayer.Character is not EzioCharacter)
            return;
        if (!ReferenceEquals(dealer, ownerPlayer.Creature))
            return;
        if (!target.IsEnemy || !props.IsPoweredAttack() || result.TotalDamage <= 0)
            return;
        if (cardSource is not { Type: CardType.Attack })
            return;
        if (ownerPlayer.GetRelic<CaptainSword>() == null)
            return;
        if (!HasNoOtherAliveEnemyAllies(target))
            return;

        Flash();
        await EzioSts2ApiCompat.ApplyPower<PoisonPower>(target, 4m, ownerPlayer.Creature, cardSource);
    }

    internal static Creature? FindLowestHpRatioEnemy(Sts2CombatState combatState)
    {
        return combatState.HittableEnemies
            .Where(e => e.IsAlive && e.IsEnemy)
            .OrderBy(GetHpRatio)
            .ThenBy(e => e.CurrentHp)
            .FirstOrDefault();
    }

    internal static bool HasNoOtherAliveEnemyAllies(Creature target)
    {
        var combat = target.CombatState;
        if (combat == null)
            return false;
        return !combat.Enemies.Any(e => !ReferenceEquals(e, target) && e.IsAlive && e.Side == target.Side);
    }

    private static decimal GetHpRatio(Creature creature)
    {
        if (creature.MaxHp <= 0)
            return decimal.MaxValue;
        return creature.CurrentHp / (decimal)creature.MaxHp;
    }

    private static ActingInTheDark? PickOwnedActingInTheDark(Player player)
    {
        var candidates = CardPile.GetCards(player, PileType.Draw, PileType.Hand, PileType.Discard, PileType.Exhaust, EzioCardPile.Type)
            .OfType<ActingInTheDark>()
            .Where(c => ReferenceEquals(c.Owner, player))
            .ToList();
        if (candidates.Count == 0)
            return null;
        return player.RunState.Rng.CombatTargets.NextItem(candidates);
    }

    internal static bool IsGeneratedPursuitCard(CardModel card) => GeneratedPursuitCards.TryGetValue(card, out _);

    private static void MarkGeneratedPursuitCard(CardModel card)
    {
        if (GeneratedPursuitCards.TryGetValue(card, out _))
            return;
        GeneratedPursuitCards.Add(card, new GeneratedPursuitMarker());
    }
}
