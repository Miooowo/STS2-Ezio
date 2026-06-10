using HarmonyLib;
using MegaCrit.Sts2.addons.mega_text;
using MegaCrit.Sts2.Core.Entities.Cards;
using STS2RitsuLib.CardPiles.Nodes;

namespace STS2Ezio.Scripts;

[HarmonyPatch(typeof(NModCardPileButton), nameof(NModCardPileButton._Process))]
internal static class EzioCardPileCountFixPatch
{
    private static readonly AccessTools.FieldRef<NModCardPileButton, CardPile?> PileRef =
        AccessTools.FieldRefAccess<NModCardPileButton, CardPile?>("_pile");

    private static readonly AccessTools.FieldRef<NModCardPileButton, MegaLabel> CountLabelRef =
        AccessTools.FieldRefAccess<NModCardPileButton, MegaLabel>("_countLabel");

    private static readonly AccessTools.FieldRef<NModCardPileButton, Godot.Control?> CountContainerRef =
        AccessTools.FieldRefAccess<NModCardPileButton, Godot.Control?>("_countContainer");

    private static void Postfix(NModCardPileButton __instance)
    {
        var def = __instance.Definition;
        if (def == null || def.Id != EzioCardPile.QualifiedId)
            return;

        var pile = PileRef(__instance);
        var label = CountLabelRef(__instance);
        if (pile == null || label == null)
            return;

        var container = CountContainerRef(__instance);
        if (container != null && !container.Visible)
            container.Visible = true;

        var countText = pile.Cards.Count.ToString();
        if (!label.Visible)
            label.Visible = true;
        if (label.Text != countText)
        {
            label.SetTextAutoSize(countText);
            label.PivotOffset = label.Size * 0.5f;
        }
    }
}
