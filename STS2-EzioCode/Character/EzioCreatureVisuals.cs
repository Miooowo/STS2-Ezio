using System;
using System.Linq;
using Godot;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace STS2Ezio.Scripts;

/// <summary>
/// 玩家攻击动画期间：在 Spine 时间轴约第 <see cref="StepBehindFrame"/> / <see cref="SpineTimelineFps"/> 秒
/// 将角色视觉中心移到当前目标身后，约第 <see cref="ReturnFrame"/> 帧回到攻击开始时的站位。
/// 攻击动画名需包含 <see cref="AttackNameContains"/>（不区分大小写）；请在 Spine 中核对实际攻击 clip 名称。
/// </summary>
public partial class EzioCreatureVisuals : NCreatureVisuals
{
    [Export] public string AttackNameContains { get; set; } = "attack";

    [Export] public int StepBehindFrame { get; set; } = 11;

    [Export] public int ReturnFrame { get; set; } = 50;

    [Export] public float SpineTimelineFps { get; set; } = 55f;

    [Export] public float PastEnemyDistance { get; set; } = 96f;
    [Export] public float BehindVerticalLift { get; set; } = 36f;
    [Export] public float EnemyHalfWidthFactor { get; set; } = 1f;
    [Export] public int RecentTargetFrameWindow { get; set; } = 240;

    [Export] public bool ForceIdleLoopOnSpawn { get; set; } = true;
    [Export] public int IdleEnsureRetryFrames { get; set; } = 180;

    private enum Phase
    {
        Idle,
        SteppedBehind,
        Returned
    }

    private Phase _phase;
    private string? _lastAnimName;
    private float _lastTrackTime = -1f;
    private Vector2 _attackBaseGlobal;
    private Vector2 _attackVfxGlobalSnapshot;
    private bool _idleEnsured;
    private int _idleRetryCount;
    private NCreature? _lastTargetedEnemy;
    private long _lastTargetedEnemyFrame = -1;
    private NTargetManager? _targetManager;

    public override void _Ready()
    {
        base._Ready();
        _phase = Phase.Idle;
        _lastAnimName = null;
        _lastTrackTime = -1f;
        _idleEnsured = false;
        _idleRetryCount = 0;
        HookTargetManager();
    }

    public override void _ExitTree()
    {
        base._ExitTree();
        UnhookTargetManager();
    }

    public override void _Process(double delta)
    {
        base._Process(delta);
        _ = delta;
        EnsureIdleLoopIfNeeded();
        PollAttackReposition();
    }

    private void HookTargetManager()
    {
        _targetManager = NTargetManager.Instance;
        if (_targetManager == null)
            return;
        _targetManager.CreatureHovered += OnCreatureHovered;
        _targetManager.TargetingEnded += OnTargetingEnded;
    }

    private void UnhookTargetManager()
    {
        if (_targetManager == null)
            return;
        _targetManager.CreatureHovered -= OnCreatureHovered;
        _targetManager.TargetingEnded -= OnTargetingEnded;
        _targetManager = null;
    }

    private void OnCreatureHovered(NCreature creature)
    {
        if (creature.Entity.IsPlayer)
            return;
        _lastTargetedEnemy = creature;
        _lastTargetedEnemyFrame = GetTree().GetFrame();
    }

    private void OnTargetingEnded()
    {
        // 目标选中后会结束 targeting；这里不立刻清空，供随后的攻击动画使用。
    }

    private void EnsureIdleLoopIfNeeded()
    {
        if (_idleEnsured || !ForceIdleLoopOnSpawn)
            return;
        if (_idleRetryCount++ > IdleEnsureRetryFrames)
        {
            _idleEnsured = true;
            return;
        }
        if (!HasSpineAnimation || SpineBody?.GetSkeleton() == null)
            return;
        if (!SpineBody.HasAnimation("idle_loop"))
        {
            _idleEnsured = true;
            return;
        }
        try
        {
            var state = SpineBody.GetAnimationState();
            // 一旦动画状态可访问，就强制切到 idle_loop，避免进场静止。
            state.SetAnimation("idle_loop", loop: true, trackId: 0);
            _idleEnsured = true;
        }
        catch
        {
            // Spine track 尚未就绪，下帧继续重试，直到超出 IdleEnsureRetryFrames。
        }
    }

    private void PollAttackReposition()
    {
        if (!HasSpineAnimation || SpineBody?.GetSkeleton() == null)
            return;

        string animName;
        float t;
        try
        {
            var track = SpineBody.GetAnimationState().GetCurrent(0);
            if (track == null)
                return;
            var anim = track.GetAnimation();
            if (anim == null)
                return;
            animName = anim.GetName();
            t = track.GetTrackTime();
        }
        catch
        {
            return;
        }

        if (!IsAttackAnimation(animName))
        {
            if (_phase != Phase.Idle)
                GlobalPosition = _attackBaseGlobal;
            _phase = Phase.Idle;
            _lastAnimName = animName;
            _lastTrackTime = t;
            return;
        }

        var newAttackCycle = !IsAttackAnimation(_lastAnimName ?? string.Empty) || t < _lastTrackTime - 0.15f;
        if (newAttackCycle)
        {
            _attackBaseGlobal = GlobalPosition;
            _attackVfxGlobalSnapshot = ((Node2D)VfxSpawnPosition).GlobalPosition;
            _phase = Phase.Idle;
        }

        _lastAnimName = animName;
        _lastTrackTime = t;

        var fps = Mathf.Max(1f, SpineTimelineFps);
        var tStep = StepBehindFrame / fps;
        var tReturn = ReturnFrame / fps;

        if (_phase == Phase.Idle && t >= tStep)
            TryStepBehind();

        if (_phase == Phase.SteppedBehind && t >= tReturn)
            ReturnHome();
    }

    private bool IsAttackAnimation(string name) =>
        !string.IsNullOrEmpty(AttackNameContains) &&
        name.Contains(AttackNameContains, StringComparison.OrdinalIgnoreCase);

    private void TryStepBehind()
    {
        var target = TryGetEnemyVisualTarget();
        if (target == null)
            return;

        var enemyCenter = target.VfxSpawnPosition;
        var toEnemy = enemyCenter - _attackVfxGlobalSnapshot;
        if (toEnemy.LengthSquared() < 4f)
            toEnemy = Vector2.Right * 80f;
        var dir = toEnemy.Normalized();
        var enemyHalfWidth = Mathf.Abs(target.Visuals.Bounds.Size.X * target.Visuals.Scale.X) * 0.5f;
        var desiredVfxGlobal = enemyCenter + dir * (PastEnemyDistance + enemyHalfWidth * EnemyHalfWidthFactor);
        // 绕后时轻微上抬，避免人物重心落在目标下沿附近看起来“偏低”。
        desiredVfxGlobal += Vector2.Up * BehindVerticalLift;
        var delta = desiredVfxGlobal - _attackVfxGlobalSnapshot;
        GlobalPosition = _attackBaseGlobal + delta;
        _phase = Phase.SteppedBehind;
    }

    private void ReturnHome()
    {
        GlobalPosition = _attackBaseGlobal;
        _phase = Phase.Returned;
    }

    private NCreature? TryGetEnemyVisualTarget()
    {
        var selfCreature = GetParent() as NCreature;
        if (selfCreature == null || !selfCreature.Entity.IsPlayer)
            return null;

        if (_lastTargetedEnemy != null &&
            GodotObject.IsInstanceValid(_lastTargetedEnemy) &&
            _lastTargetedEnemyFrame >= 0 &&
            GetTree().GetFrame() - _lastTargetedEnemyFrame <= RecentTargetFrameWindow &&
            !_lastTargetedEnemy.Entity.IsPlayer)
            return _lastTargetedEnemy;

        var room = NCombatRoom.Instance;
        if (room == null)
            return null;

        var focused = room.FocusedControlFromTopBar;
        if (focused != null)
        {
            for (Node? p = focused; p != null; p = p.GetParent())
            {
                if (p is NCreature n && !n.Entity.IsPlayer)
                    return n;
            }
        }

        return room.CreatureNodes.FirstOrDefault(c =>
            GodotObject.IsInstanceValid(c) && !c.Entity.IsPlayer);
    }
}
