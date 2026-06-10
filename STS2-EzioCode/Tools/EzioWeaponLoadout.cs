using System;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Random;

namespace STS2Ezio.Scripts;

/// <summary>
/// 开局主/副武器遗物类型表与掷骰。必须在 <see cref="Player.InitializeSeed"/> 之后调用，
/// 否则 <see cref="Player.PlayerRng"/> 仍为占位种子 <c>0</c>，主武器索引会固定（例如永远抽不到船长剑）。
/// 掷骰使用由本局 <paramref name="runSeed"/> 与 <see cref="Player.NetId"/> 派生的独立 <see cref="Rng"/>，不占用玩家 Rewards 计数。
/// </summary>
public static class EzioWeaponLoadout
{
    public static readonly Type[] MainWeaponTypes = [typeof(VenetianFalchion), typeof(CaptainSword), typeof(CondottieroWarhammer)];

    public static readonly Type[] OffWeaponTypes = [typeof(ChanneledCinquedea), typeof(ButcherKnife)];

    public static RelicModel RollMainWeapon(Player player, string runSeed) => Roll(player, MainWeaponTypes, runSeed, "main");

    public static RelicModel RollOffWeapon(Player player, string runSeed) => Roll(player, OffWeaponTypes, runSeed, "off");

    private static RelicModel Roll(Player player, Type[] types, string runSeed, string slotTag)
    {
        if (types.Length == 0)
            throw new InvalidOperationException("Ezio weapon relic type list is empty.");
        Type picked;
        if (types.Length == 1)
        {
            picked = types[0];
        }
        else
        {
            var subSeed = (uint)StringHelper.GetDeterministicHashCode($"{runSeed}:STS2-Ezio:{slotTag}:{player.NetId}");
            var rng = new Rng(subSeed, nameof(EzioWeaponLoadout));
            picked = rng.NextItem(types)
                     ?? throw new InvalidOperationException("RNG failed to pick Ezio weapon relic.");
        }

        return ModelDb.GetById<RelicModel>(ModelDb.GetId(picked));
    }
}
