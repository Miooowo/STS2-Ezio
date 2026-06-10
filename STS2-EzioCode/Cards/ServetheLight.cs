using System.Collections.Generic;
using System.Linq;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Cards.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using MegaCrit.Sts2.Core.HoverTips;

namespace STS2Ezio.Scripts;

[RegisterCharacterStarterCard(typeof(EzioCharacter), 1)]
[RegisterCard(typeof(EzioCardPool))]
public class Serve_the_Light : ModCardTemplate
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [
        HoverTipFactory.FromCard<CounterKill>(),
        HoverTipFactory.FromPower<FightingMemoryPower>()
        // HoverTipFactory.FromPower<TestPower>(),
        // HoverTipFactory.FromKeyword(CardKeyword.Exhaust),
        // ModKeywordRegistry.CreateHoverTip(MyKeywords.Unique), // 自定义关键词
    ];
    private const int BaseCost = 2;
    private const CardType CardKind = CardType.Skill;
    private const CardRarity CardRarityKind = CardRarity.Basic;
    private const TargetType TargetKind = TargetType.AnyAlly;

    public override TargetType TargetType =>
        Owner?.RunState?.CardMultiplayerConstraint == CardMultiplayerConstraint.MultiplayerOnly
            ? TargetType.AnyAlly
            : TargetType.None;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: "res://STS2-Ezio/images/char_select_ezio.png");

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(16, ValueProp.Unpowered)
    ];

    public Serve_the_Light() : base(BaseCost, CardKind, CardRarityKind, TargetKind, showInCardLibrary: true)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (Owner?.Creature == null)
            return;

        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);

        var guardedAlly = cardPlay.Target;
        if (guardedAlly != null)
        {
            await EzioSts2ApiCompat.ApplyPower<InterceptPower>(Owner.Creature, 1m, Owner.Creature, this);
            await EzioSts2ApiCompat.ApplyPower<CoveredPower>(guardedAlly, 1m, Owner.Creature, this);
        }

        var combat = Owner.Creature.CombatState;
        if (combat != null)
        {
            var focusTarget = FindEnemyWithHighestAttackIntentDamage(combat);
            if (focusTarget != null)
                await EzioSts2ApiCompat.ApplyPower<WhiteRobeFocusPower>(focusTarget, 1m, Owner.Creature, this);
        }

        await EzioSts2ApiCompat.ApplyPower<FightingMemoryPower>(Owner.Creature, 1m, Owner.Creature, this);

        var ezioPile = EzioCardPile.Type.GetPile(Owner);
        if (!ezioPile.Cards.Any(c => c is CounterKill))
            await EzioCardPile.AddGeneratedCardToPile<CounterKill>(Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(4);
    }

    /// <summary>当前回合意图中含攻击/即死类意图的敌人中，按意图显示总伤害最高者（同分取先）。</summary>
    private static Creature? FindEnemyWithHighestAttackIntentDamage(Sts2CombatState combat)
    {
        var allies = combat.Allies;
        Creature? best = null;
        var bestScore = -1;
        foreach (var enemy in combat.HittableEnemies)
        {
            if (!enemy.IsAlive || enemy.Monster is not { } monster || !monster.IntendsToAttack)
                continue;
            var score = 0;
            foreach (var intent in monster.NextMove.Intents)
            {
                if (intent is AttackIntent atk)
                    score += atk.GetTotalDamage(allies, enemy);
            }
            if (score > bestScore)
            {
                bestScore = score;
                best = enemy;
            }
        }
        return best;
    }

}
