using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;

namespace STS2Ezio.Scripts.Patches;

[HarmonyPatch(typeof(CardModel), nameof(CardModel.Title), MethodType.Getter)]
internal static class BrandingEnemyPickCardTitlePatch
{
    private static bool Prefix(CardModel __instance, ref string __result)
    {
        if (__instance is not BrandingEnemyPickCard pick)
            return true;
        var monster = pick.MarkedEnemy?.Monster;
        if (monster == null)
            return true;

        __result = monster.Title.GetFormattedText();
        return false;
    }
}

[HarmonyPatch(typeof(CardModel), nameof(CardModel.CreateOverlay))]
[HarmonyBefore("content_asset_override_card_create_overlay")]
internal static class BrandingEnemyPickCardCreateOverlayPatch
{
    private static bool Prefix(CardModel __instance, ref Control __result)
    {
        if (__instance is not BrandingEnemyPickCard pick)
            return true;

        __result = BrandingEnemyPickCardOverlayFactory.TryCreate(pick)
            ?? new Control { MouseFilter = Control.MouseFilterEnum.Ignore };
        return false;
    }
}

[HarmonyPatch(typeof(NCard), "Reload")]
internal static class BrandingEnemyPickCardHidePortraitPatch
{
    private static void Postfix(NCard __instance)
    {
        if (__instance.Model is not BrandingEnemyPickCard pick || !pick.HasBuiltInOverlay)
            return;

        var portrait = __instance.GetNodeOrNull<TextureRect>("%Portrait");
        if (portrait != null)
        {
            portrait.Visible = false;
            ((CanvasItem)portrait).Modulate = Colors.Transparent;
        }
    }
}
