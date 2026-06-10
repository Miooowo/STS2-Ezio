using System;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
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

/// <summary>主武器：船长剑。回合结束 +10% 同步率；造成伤害时施加 2 层中毒，并按当前中毒层数的一半造成生命损失。</summary>
[RegisterRelic(typeof(EzioMainWeaponRelicPool))]
public sealed class CaptainSword : ModRelicTemplate
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    public override RelicAssetProfile AssetProfile => new(
        IconPath: $"res://STS2-Ezio/images/relics/{GetType().Name}.png",
        IconOutlinePath: $"res://STS2-Ezio/images/relics/{GetType().Name}.png",
        BigIconPath: $"res://STS2-Ezio/images/relics/{GetType().Name}.png");

    public override Task AfterTurnEnd(PlayerChoiceContext choiceContext, CombatSide side)
    {
        if (side != Owner.Creature.Side)
            return Task.CompletedTask;
        if (Owner is not Player player || player.Character is not EzioCharacter)
            return Task.CompletedTask;
        if (player.Creature.CombatState == null || CombatManager.Instance.IsOverOrEnding)
            return Task.CompletedTask;

        var tenets = player.GetRelic<TheThreeTenets>();
        if (tenets == null)
            return Task.CompletedTask;

        Flash();
        tenets.AddSyncPercent(10);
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
        if (Owner is not Player ezioPlayer || ezioPlayer.Character is not EzioCharacter)
            return;
        if (!ReferenceEquals(dealer, ezioPlayer.Creature))
            return;
        if (!target.IsEnemy || !props.IsPoweredAttack() || result.TotalDamage <= 0)
            return;

        Flash();
        await EzioSts2ApiCompat.ApplyPower<PoisonPower>(target, 2m, ezioPlayer.Creature, cardSource);

        var stacks = target.GetPowerAmount<PoisonPower>();
        if (stacks <= 0)
            return;

        var loss = Math.Floor(stacks / 2m);
        if (loss <= 0m || !target.IsAlive)
            return;

        await CreatureCmd.Damage(choiceContext, target, loss, ValueProp.Unblockable | ValueProp.Unpowered,
            ezioPlayer.Creature);
    }
}
