using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X2;

/// <summary>Dash smoke initializes stationary, then rises with native 1/16-pixel upward acceleration.</summary>
public sealed class NativeDashDust : NativeWallSlideDust
{
    private X2DustMotion motion = new();
    public override byte NativeDispatchId => 0x31;
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        motion.Initialize(Origin);
        Velocity = Vector.NULL_VECTOR;
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (!Alive || MarkedToRemove)
            return;
        motion.Step();
        Origin = motion.Origin;
        Velocity = new Vector(0, FixedSingle.FromSubpixels(-motion.VelocityY));
        SyncVisibility(); // Native smoke moves before D859 checks its draw window.
    }
}

/// <summary>Stationary dash spark, removed when the dash ends or its native script completes.</summary>
public sealed class NativeDashSpark : NativeWallSlideDust
{
    private EntityReference<Player> playerOwner = null!;
    public Player PlayerOwner
    {
        get => playerOwner; set => playerOwner = Engine.Entities.GetReferenceTo(value);
    }
    public NativeDashSpark() : base(96, 1) { }
    public override byte NativeDispatchId => 0x0B;
    protected override byte AnimationSheet => 96;
    protected override byte AnimationId => 1;
    protected override string VisualAnimation => "DashSparkEffect";
    protected override int VisualFrame => System.Math.Min(OriginalState.AnimationFrame - 5, 6);
    protected override void OnThink()
    {
        if (PlayerOwner?.Dashing != true)
        {
            Kill();
            return;
        }
        base.OnThink();
    }
}
