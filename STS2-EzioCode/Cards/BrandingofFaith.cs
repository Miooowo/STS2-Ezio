using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Monsters;

namespace STS2Ezio.Scripts;

/// <summary>「信仰烙下之时」流程：选敌 → 若干次二选一「同心」（基础 3 次，佣兵队长战锤可消耗「鹰的指引」增加）→【死亡并非残酷】。仅由【刺客三诫】在同步率满额时触发。</summary>
public static class BrandingOfFaithFlow
{
    public static BlockingPlayerChoiceContext? ChoiceContext { get; set; }

    public static Creature? CurrentVictim { get; set; }

    /// <summary>流程内伤害不累计同步率。</summary>
    public static bool SuppressSync { get; set; }

    public static async Task<bool> RunAsync(Player player)
    {
        var brandingStarted = false;
        var ctx = new BlockingPlayerChoiceContext();
        ChoiceContext = ctx;
        SuppressSync = true;
        EzioCombatContext.InBrandingOfFaith = true;
        try
        {
            var combat = player.Creature.CombatState;
            if (combat == null || CombatManager.Instance.IsOverOrEnding)
                return false;

            var enemies = combat.HittableEnemies.ToList();
            if (enemies.Count == 0)
                return false;

            Creature victim;
            if (enemies.Count == 1)
            {
                victim = enemies[0];
            }
            else
            {
                var pickCards = new List<CardModel>();
                foreach (var e in enemies)
                {
                    var marker = EzioSts2ApiCompat.CreateCard<BrandingEnemyPickCard>(combat, player);
                    if (marker == null)
                        return false;
                    marker.MarkedEnemy = e;
                    pickCards.Add(marker);
                }

                var pickPrompt = LocString.GetIfExists("relics", "THE_THREE_TENETS.brandingPickEnemy")
                    ?? new LocString("card_selection", "TO_TRANSFORM");
                var prefs = new CardSelectorPrefs(pickPrompt, 1, 1);
                var picked = (await CardSelectCmd.FromSimpleGrid(ctx, pickCards, player, prefs)).FirstOrDefault();
                if (picked is not BrandingEnemyPickCard pick || pick.MarkedEnemy is not { IsAlive: true } ve)
                    return false;
                victim = ve;
            }

            CurrentVictim = victim;
            brandingStarted = true;

            var concentricRounds = 3;
            if (player.GetRelic<CondottieroWarhammer>() != null)
            {
                var eagleStacks = player.Creature.GetPowerAmount<EaglesGuidancePower>();
                var extraRounds = Math.Min(3, eagleStacks / 2);
                if (extraRounds > 0)
                    await EzioSts2ApiCompat.ApplyPower<EaglesGuidancePower>(
                        player.Creature, -(2m * extraRounds), player.Creature, null, ctx);
                concentricRounds += extraRounds;
            }

            for (var i = 0; i < concentricRounds; i++)
            {
                if (!victim.IsAlive)
                    break;

                var arrow = EzioSts2ApiCompat.CreateCard<ArrowofFaith>(combat, player);
                var edge = EzioSts2ApiCompat.CreateCard<EdgeofFaith>(combat, player);
                if (arrow == null || edge == null)
                    break;
                var options = new List<CardModel> { arrow, edge };
                var chosen = await CardSelectCmd.FromChooseACardScreen(ctx, options, player);
                if (chosen is KnowledgeDemon.IChoosable ch)
                    await ch.OnChosen();
                else
                    break;
            }

            if (victim.IsAlive)
            {
                var finisher = EzioSts2ApiCompat.CreateCard<DeathIsNotCruel>(combat, player);
                if (finisher != null)
                    await CardCmd.AutoPlay(ctx, finisher, victim);
            }

            return true;
        }
        finally
        {
            SuppressSync = false;
            EzioCombatContext.InBrandingOfFaith = false;
            if (brandingStarted && player.GetRelic<CondottieroWarhammer>() != null && player.GetRelic<ButcherKnife>() != null)
            {
                var tenets = player.GetRelic<TheThreeTenets>();
                if (tenets != null)
                {
                    tenets.AddSyncPercent(15);
                    player.GetRelic<ButcherKnife>()?.Flash();
                }
            }
            ChoiceContext = null;
            CurrentVictim = null;
        }
    }
}
