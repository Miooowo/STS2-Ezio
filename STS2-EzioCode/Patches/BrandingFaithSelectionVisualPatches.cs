using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Cards.Holders;
using MegaCrit.Sts2.Core.Nodes.Screens.CardSelection;

namespace STS2Ezio.Scripts.Patches;

[HarmonyPatch(typeof(NCardHolder), "OnFocus")]
internal static class BrandingEnemyPickCardFocusHighlightPatch
{
    private static void Postfix(NCardHolder __instance)
    {
        if (__instance.CardModel is not BrandingEnemyPickCard pick)
            return;
        BrandingFaithEnemyHighlight.Apply(pick.MarkedEnemy);
    }
}

[HarmonyPatch(typeof(NCardHolder), "DoCardHoverEffects")]
internal static class BrandingEnemyPickCardHoverHighlightPatch
{
    private static void Postfix(NCardHolder __instance, bool isHovered)
    {
        if (__instance.CardModel is not BrandingEnemyPickCard pick)
            return;

        if (isHovered)
            BrandingFaithEnemyHighlight.Apply(pick.MarkedEnemy);
        else
            Callable.From(() => BrandingFaithEnemyHighlight.RefreshAfterHolderBlur(__instance)).CallDeferred();
    }
}

[HarmonyPatch(typeof(NCardHolder), "OnUnfocus")]
internal static class BrandingEnemyPickCardUnfocusHighlightPatch
{
    private static void Postfix(NCardHolder __instance)
    {
        if (__instance.CardModel is not BrandingEnemyPickCard)
            return;

        Callable.From(() => BrandingFaithEnemyHighlight.RefreshAfterHolderBlur(__instance)).CallDeferred();
    }
}

[HarmonyPatch(typeof(NSimpleCardSelectScreen), "_ExitTree")]
internal static class BrandingEnemyPickScreenExitHighlightPatch
{
    private static void Postfix()
    {
        BrandingFaithEnemyHighlight.Restore();
    }
}
