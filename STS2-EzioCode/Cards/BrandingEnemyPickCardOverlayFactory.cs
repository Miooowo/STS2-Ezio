using Godot;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace STS2Ezio.Scripts;

/// <summary>
/// 在卡面肖像区渲染怪物 <c>idle_loop</c>（直接挂载 <see cref="NCreatureVisuals"/>，避免 SubViewport 在卡牌 overlay 内不刷新）。
/// </summary>
internal static class BrandingEnemyPickCardOverlayFactory
{
    private const float PortraitWidth = 250f;
    private const float PortraitHeight = 190f;
    private const float PortraitOffsetLeft = -125f;
    private const float PortraitOffsetTop = -168f;
    private const float PortraitOffsetBottom = 22f;
    private const float TargetFillHeightRatio = 0.82f;
    private const float FeetAnchorYRatio = 0.92f;
    private const int MaxSetupAttempts = 45;

    public static Control? TryCreate(BrandingEnemyPickCard card)
    {
        var monster = card.MarkedEnemy?.Monster;
        if (monster == null)
            return null;

        var clipHost = new Control
        {
            MouseFilter = Control.MouseFilterEnum.Ignore,
            ClipChildren = Control.ClipChildrenMode.Only,
            ZIndex = 5,
        };
        clipHost.SetAnchorsPreset(Control.LayoutPreset.Center);
        clipHost.AnchorLeft = 0.5f;
        clipHost.AnchorTop = 0.5f;
        clipHost.AnchorRight = 0.5f;
        clipHost.AnchorBottom = 0.5f;
        clipHost.OffsetLeft = PortraitOffsetLeft;
        clipHost.OffsetTop = PortraitOffsetTop;
        clipHost.OffsetRight = -PortraitOffsetLeft;
        clipHost.OffsetBottom = PortraitOffsetBottom;

        var visuals = monster.CreateVisuals();
        clipHost.AddChild(visuals);

        var monsterRef = monster;
        clipHost.TreeEntered += () => BeginSetup(clipHost, visuals, monsterRef, 0);
        if (clipHost.IsInsideTree())
            Callable.From(() => BeginSetup(clipHost, visuals, monsterRef, 0)).CallDeferred();

        return clipHost;
    }

    private static void BeginSetup(Control clipHost, NCreatureVisuals visuals, MonsterModel monster, int attempt)
    {
        if (!GodotObject.IsInstanceValid(clipHost) || !GodotObject.IsInstanceValid(visuals))
            return;

        if (!clipHost.IsInsideTree())
        {
            clipHost.TreeEntered += () => BeginSetup(clipHost, visuals, monster, attempt);
            return;
        }

        if (!visuals.IsNodeReady())
        {
            visuals.TreeEntered += () => BeginSetup(clipHost, visuals, monster, attempt);
            return;
        }

        if (!visuals.HasSpineAnimation || visuals.SpineBody == null)
        {
            if (attempt < MaxSetupAttempts)
                Callable.From(() => BeginSetup(clipHost, visuals, monster, attempt + 1)).CallDeferred();
            return;
        }

        var animController = visuals.SpineBody;
        monster.GenerateAnimator(animController);
        visuals.SetUpSkin(monster);

        try
        {
            animController.GetAnimationState()?.SetAnimation("idle_loop", loop: true, trackId: 0);
        }
        catch
        {
            if (attempt < MaxSetupAttempts)
            {
                Callable.From(() => BeginSetup(clipHost, visuals, monster, attempt + 1)).CallDeferred();
                return;
            }
        }

        ApplyPortraitLayout(visuals);
        ((CanvasItem)visuals).Modulate = Colors.White;
        ((CanvasItem)visuals).Visible = true;
        clipHost.Visible = true;
    }

    private static void ApplyPortraitLayout(NCreatureVisuals visuals)
    {
        var rect = visuals.Bounds.GetRect();
        if (rect.Size.X < 0.001f || rect.Size.Y < 0.001f)
        {
            visuals.Scale = Vector2.One * 0.5f;
            visuals.Position = new Vector2(PortraitWidth * 0.5f, PortraitHeight * FeetAnchorYRatio);
            return;
        }

        var targetHeight = PortraitHeight * TargetFillHeightRatio;
        var scale = Mathf.Clamp(targetHeight / rect.Size.Y, 0.15f, 2.5f);

        var centerX = rect.Position.X + rect.Size.X * 0.5f;
        var bottomY = rect.Position.Y + rect.Size.Y;

        visuals.Scale = new Vector2(scale, scale);
        visuals.Position = new Vector2(
            PortraitWidth * 0.5f - centerX * scale,
            PortraitHeight * FeetAnchorYRatio - bottomY * scale);
    }
}
