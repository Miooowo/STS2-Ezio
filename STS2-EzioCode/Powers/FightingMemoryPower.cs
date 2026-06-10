using System.Linq;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace STS2Ezio.Scripts;

[RegisterPower]
public sealed class FightingMemoryPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: "res://icon.svg",
        BigIconPath: "res://icon.svg");

    public override async Task AfterDamageReceived(
        PlayerChoiceContext choiceContext,
        Creature target,
        DamageResult result,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        if (Owner is not { IsAlive: true, IsPlayer: true } || Owner.Player is not Player ownerPlayer)
            return;
        if (!ReferenceEquals(target, Owner) || target is not { IsAlive: true })
            return;
        if (!props.IsPoweredAttack())
            return;
        if (dealer is not { IsAlive: true, IsEnemy: true })
            return;

        var combat = Owner.CombatState;
        Creature? attackTarget = dealer is { IsAlive: true, IsEnemy: true }
            ? dealer
            : combat?.HittableEnemies.FirstOrDefault(e => e is { IsAlive: true });
        if (attackTarget == null)
            return;

        var ezioPile = EzioCardPile.Type.GetPile(ownerPlayer);
        var counter = ezioPile.Cards.FirstOrDefault(c => c is CounterKill);
        if (counter == null)
            return;

        if (!counter.Keywords.Contains(CardKeyword.Exhaust))
            CardCmd.ApplyKeyword(counter, CardKeyword.Exhaust);

        Flash();
        Entry.Logger.Info("[FightingMemory] AfterDamageReceived attack trigger; auto-playing CounterKill from Ezio pile.");
        await CardCmd.AutoPlay(choiceContext, counter, attackTarget);
    }

    public override async Task AfterSideTurnStart(CombatSide side, Sts2CombatState combatState)
    {
        if (side != Owner.Side)
            return;

        if (Amount <= 1m)
        {
            await PowerCmd.Remove(this);
            return;
        }

        var nextAmount = Amount - 1m;
        await PowerCmd.Remove(this);
        await EzioSts2ApiCompat.ApplyPower<FightingMemoryPower>(Owner, nextAmount, Owner, null);
    }
}
