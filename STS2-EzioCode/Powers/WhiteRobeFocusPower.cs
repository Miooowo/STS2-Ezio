using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace STS2Ezio.Scripts;

[RegisterPower]
public sealed class WhiteRobeFocusPower : ModPowerTemplate
{
    private static readonly object MoveMapLock = new();
    private static readonly Dictionary<MoveState, MonsterModel> MoveOwners = [];

    internal Creature? RedirectTarget { get; private set; }

    public override PowerType Type => PowerType.Debuff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: "res://icon.svg",
        BigIconPath: "res://icon.svg");

    public override Task BeforeApplied(Creature target, decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (applier is { IsPlayer: true, IsAlive: true })
            RedirectTarget = applier;
        return Task.CompletedTask;
    }

    public override async Task AfterTurnEnd(PlayerChoiceContext choiceContext, CombatSide side)
    {
        if (side != CombatSide.Enemy)
            return;

        await PowerCmd.Remove(this);
    }

    internal static void TrackMonsterMove(MonsterModel monster)
    {
        if (monster?.NextMove == null)
            return;

        lock (MoveMapLock)
        {
            MoveOwners[monster.NextMove] = monster;
        }
    }

    internal static MonsterModel? ResolveOwner(MoveState moveState)
    {
        lock (MoveMapLock)
        {
            return MoveOwners.TryGetValue(moveState, out var model) ? model : null;
        }
    }
}

[HarmonyPatch(typeof(MonsterModel), nameof(MonsterModel.RollMove))]
internal static class WhiteRobeFocusTrackRollMovePatch
{
    private static void Postfix(MonsterModel __instance)
    {
        WhiteRobeFocusPower.TrackMonsterMove(__instance);
    }
}

[HarmonyPatch(typeof(MonsterModel), nameof(MonsterModel.SetMoveImmediate), typeof(MoveState), typeof(bool))]
internal static class WhiteRobeFocusTrackSetMovePatch
{
    private static void Postfix(MonsterModel __instance)
    {
        WhiteRobeFocusPower.TrackMonsterMove(__instance);
    }
}

[HarmonyPatch(typeof(MoveState), nameof(MoveState.PerformMove))]
internal static class WhiteRobeFocusPerformMovePatch
{
    private static void Prefix(MoveState __instance, ref IEnumerable<Creature> targets)
    {
        var monster = WhiteRobeFocusPower.ResolveOwner(__instance);
        if (monster?.Creature is not { IsAlive: true, IsEnemy: true })
            return;

        var redirectedTargets = targets
            .Select(target =>
            {
                var focus = target.GetPower<WhiteRobeFocusPower>();
                if (focus?.RedirectTarget is { IsAlive: true, IsPlayer: true } redirect && target != redirect)
                    return redirect;
                return target;
            })
            .Distinct()
            .ToList();

        if (redirectedTargets.Count == 0)
            return;

        targets = redirectedTargets;
    }
}
