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
using STS2RitsuLib.Scaffolding.Content;

namespace STS2Ezio.Scripts;

[RegisterRelic(typeof(EzioOffWeaponRelicPool))]
public sealed class ChanneledCinquedea : ModRelicTemplate
{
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
        var existing = player.Creature.GetPower<CinquedeaTraumaAmpPower>();
        if (existing != null)
            await PowerCmd.Remove(existing);
        await EzioSts2ApiCompat.ApplyPower<CinquedeaTraumaAmpPower>(player.Creature, 1m, player.Creature, null);
    }

    public override Task AfterSideTurnStart(CombatSide side, Sts2CombatState combatState)
    {
        if (side != Owner.Creature.Side)
            return Task.CompletedTask;
        if (Owner is not Player player || player.Character is not EzioCharacter)
            return Task.CompletedTask;
        if (player.GetRelic<CondottieroWarhammer>() == null)
            return Task.CompletedTask;
        if (player.Creature.CombatState == null || CombatManager.Instance.IsOverOrEnding)
            return Task.CompletedTask;

        var tenets = player.GetRelic<TheThreeTenets>();
        if (tenets == null)
            return Task.CompletedTask;

        Flash();
        tenets.AddSyncPercent(15);
        return Task.CompletedTask;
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

        if (ownerPlayer.GetRelic<CaptainSword>() != null)
        {
            await EzioSts2ApiCompat.ApplyPower<PoisonPower>(target, 2m, ownerPlayer.Creature, cardSource);
            return;
        }

        if (ownerPlayer.GetRelic<CondottieroWarhammer>() != null)
            return;

        if (!result.WasTargetKilled || result.OverkillDamage <= 0)
            return;

        await EzioSts2ApiCompat.ApplyPower<StrengthPower>(ownerPlayer.Creature, result.OverkillDamage, ownerPlayer.Creature,
            cardSource);
    }
}
