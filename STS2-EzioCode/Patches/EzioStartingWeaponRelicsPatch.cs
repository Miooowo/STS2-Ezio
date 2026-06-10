using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Saves;
using STS2Ezio.Scripts;

namespace STS2Ezio.Scripts.Patches;

/// <summary>
/// 在 <see cref="Player.InitializeSeed"/> 之后发放主/副武器：此时本局种子已写入 <see cref="Player.PlayerRng"/>，
/// 且可用 <paramref name="seed"/> 做与「是否见过遗物」无关的均匀随机（见 <see cref="EzioWeaponLoadout"/>）。
/// </summary>
[HarmonyPatch(typeof(Player), nameof(Player.InitializeSeed))]
internal static class EzioStartingWeaponRelicsPatch
{
    private static void Postfix(Player __instance, string seed)
    {
        if (__instance.Character is not EzioCharacter)
            return;

        var hasMain = __instance.GetRelic<VenetianFalchion>() != null || __instance.GetRelic<CaptainSword>() != null
            || __instance.GetRelic<CondottieroWarhammer>() != null;
        var hasOff = __instance.GetRelic<ChanneledCinquedea>() != null
            || __instance.GetRelic<ButcherKnife>() != null;
        if (hasMain && hasOff)
            return;

        void Grant(RelicModel canonical)
        {
            var relic = canonical.ToMutable();
            relic.FloorAddedToDeck = 1;
            SaveManager.Instance.MarkRelicAsSeen(relic);
            __instance.AddRelicInternal(relic, -1, silent: true);
        }

        if (!hasMain)
            Grant(EzioWeaponLoadout.RollMainWeapon(__instance, seed));
        if (!hasOff)
            Grant(EzioWeaponLoadout.RollOffWeapon(__instance, seed));
    }
}
