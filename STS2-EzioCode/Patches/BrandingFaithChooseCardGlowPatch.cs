using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.Nodes.Cards.Holders;
using MegaCrit.Sts2.Core.Nodes.Screens.CardSelection;

namespace STS2Ezio.Scripts.Patches;

[HarmonyPatch(typeof(NChooseACardSelectionScreen), "_Ready")]
internal static class BrandingFaithChooseCardGlowPatch
{
    private static void Postfix(NChooseACardSelectionScreen __instance)
    {
        Callable.From(() => ApplyGoldGlows(__instance)).CallDeferred();
    }

    private static void ApplyGoldGlows(NChooseACardSelectionScreen screen)
    {
        var cardRow = screen.GetNodeOrNull<Control>("CardRow");
        if (cardRow == null)
            return;

        foreach (var node in cardRow.GetChildren())
        {
            if (node is not NGridCardHolder holder || holder.CardNode == null)
                continue;
            if (!holder.CardModel.ShouldGlowGold)
                continue;

            holder.CardNode.CardHighlight.Modulate = NCardHighlight.gold;
            holder.CardNode.CardHighlight.AnimShow();
        }
    }
}
