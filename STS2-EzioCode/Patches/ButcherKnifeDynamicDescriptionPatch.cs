using System.Collections.Generic;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace STS2Ezio.Scripts.Patches;

/// <summary>
/// 屠刀遗物描述按主武器切换（<c>.description_venetian_main</c> / <c>.description_condottiero_main</c> / <c>.description_captain_main</c>）。
/// <see cref="RelicModel.Description"/> 非 virtual，故在 <see cref="RelicModel.DynamicDescription"/> 上 Postfix。
/// </summary>
[HarmonyPatch(typeof(RelicModel), nameof(RelicModel.DynamicDescription), MethodType.Getter)]
internal static class ButcherKnifeDynamicDescriptionPatch
{
    private static void Postfix(RelicModel __instance, ref LocString __result)
    {
        if (__instance is not ButcherKnife)
            return;
        if (!__instance.IsMutable)
            return;
        if (__instance.Owner is not Player p || p.Character is not EzioCharacter)
            return;

        string suffix;
        if (p.GetRelic<CaptainSword>() != null)
            suffix = ".description_captain_main";
        else if (p.GetRelic<CondottieroWarhammer>() != null)
            suffix = ".description_condottiero_main";
        else if (p.GetRelic<VenetianFalchion>() != null)
            suffix = ".description_venetian_main";
        else
            suffix = ".description";

        var description = new LocString("relics", __instance.Id.Entry + suffix);
        __instance.DynamicVars.AddTo(description);
        var prefix = EnergyIconHelper.GetPrefix(__instance);
        description.Add("energyPrefix", prefix);
        description.Add("singleStarIcon", "[img]res://images/packed/sprite_fonts/star_icon.png[/img]");
        foreach (KeyValuePair<string, object> variable in description.Variables)
        {
            if (variable.Value is EnergyVar energyVar)
                energyVar.ColorPrefix = prefix;
        }

        __result = description;
    }
}
