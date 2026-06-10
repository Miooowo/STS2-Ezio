using Godot;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes.Cards.Holders;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace STS2Ezio.Scripts;

/// <summary>信仰烙下选敌：悬停/聚焦选敌卡时突出对应场上敌人。</summary>
internal static class BrandingFaithEnemyHighlight
{
    private const float DimFactor = 0.28f;
    private const float HighlightFactor = 1.35f;
    private const float HighlightScale = 1.06f;

    private static readonly Dictionary<NCreature, Color> SavedModulates = new();
    private static readonly Dictionary<NCreature, Vector2> SavedScales = new();

    public static void Apply(Creature? highlightedEnemy)
    {
        Restore();

        var room = NCombatRoom.Instance;
        if (room == null || highlightedEnemy is not { IsAlive: true, IsEnemy: true })
            return;

        var targetNode = room.GetCreatureNode(highlightedEnemy);
        foreach (var node in room.CreatureNodes)
        {
            if (!GodotObject.IsInstanceValid(node) || node.Entity.IsPlayer || !node.Entity.IsEnemy || !node.Entity.IsAlive)
                continue;

            SavedModulates[node] = ((CanvasItem)node).Modulate;
            SavedScales[node] = ((Control)node).Scale;

            if (node == targetNode)
            {
                ((CanvasItem)node).Modulate = new Color(HighlightFactor, HighlightFactor, HighlightFactor, 1f);
                ((Control)node).Scale = SavedScales[node] * HighlightScale;
                BrightenVisuals(node.Visuals);
            }
            else
            {
                ((CanvasItem)node).Modulate = new Color(DimFactor, DimFactor, DimFactor, 1f);
            }
        }
    }

    public static void Restore()
    {
        foreach (var (node, color) in SavedModulates)
        {
            if (!GodotObject.IsInstanceValid(node))
                continue;
            ((CanvasItem)node).Modulate = color;
            if (SavedScales.TryGetValue(node, out var scale))
                ((Control)node).Scale = scale;
            RestoreVisuals(node.Visuals);
        }

        SavedModulates.Clear();
        SavedScales.Clear();
    }

    private static void BrightenVisuals(NCreatureVisuals? visuals)
    {
        if (visuals == null || !GodotObject.IsInstanceValid(visuals))
            return;
        ((CanvasItem)visuals).Modulate = new Color(1.15f, 1.15f, 1.12f, 1f);
    }

    private static void RestoreVisuals(NCreatureVisuals? visuals)
    {
        if (visuals == null || !GodotObject.IsInstanceValid(visuals))
            return;
        ((CanvasItem)visuals).Modulate = Colors.White;
    }

    /// <summary>鼠标/焦点离开某张选敌卡后，若仍有其它选敌卡处于悬停/聚焦则保持高亮。</summary>
    public static void RefreshAfterHolderBlur(NCardHolder blurredHolder)
    {
        var focusOwner = blurredHolder.GetViewport()?.GuiGetFocusOwner();
        for (Node? n = focusOwner; n != null; n = n.GetParent())
        {
            if (n is NCardHolder holder && holder.CardModel is BrandingEnemyPickCard pick)
            {
                Apply(pick.MarkedEnemy);
                return;
            }
        }

        Restore();
    }
}
