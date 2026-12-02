using XSharp.Engine;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.Common.Native;

/// <summary>Engine bridge for direct ROM-derived controls. Provides native script playback and
/// explicit collision sweeps; it does not supply a generic AI or an implicit movement tick.</summary>
public abstract class OriginalAnimatedEnemy : ContentEnemy
{
    public sealed override bool UsesGenericController => false;
    protected NativeSpriteAnimation OriginalAnimation = new();
    private int originalAge;
    public override int ControllerAge => originalAge;
    protected void SetOriginalAnimation(int selector)
    {
        var data = Definition.Art.OriginalAnimation ?? throw new InvalidDataException("Missing original animation metadata.");
        OriginalAnimation.Set(data.Table, selector, data.Read);
    }
    protected void AdvanceOriginalAnimation()
    {
        var data = Definition.Art.OriginalAnimation;
        OriginalAnimation.Advance(data.Table & 0xFF0000, data.Read);
    }
    protected override void OnCreate()
    {
        base.OnCreate();
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        originalAge = 0;
        OriginalAnimation = new();
        InitializeOriginalControl();
        SyncOriginalAnimation();
    }
    protected override void OnPostSpawn()
    {
        Vector origin = Origin, velocity = Velocity;
        Direction direction = Direction;
        base.OnPostSpawn();
        Origin = origin;
        Velocity = velocity;
        Direction = direction;
    }
    protected sealed override void UpdateController()
    {
        originalAge++;
        ThinkOriginalControl();
        if (!MarkedToRemove)
            SyncOriginalAnimation();
    }
    protected abstract void InitializeOriginalControl();
    protected abstract void ThinkOriginalControl();
    private void SyncOriginalAnimation()
    {
        SetCurrentAnimationByName("Original", OriginalAnimation.Frame);
        Animating = false;
    }
    protected void MoveOriginal(short velocityX, short velocityY)
    {
        Velocity = (FixedSingle.FromSubpixels(velocityX), FixedSingle.FromSubpixels(-velocityY));
        base.DoPhysics();
    }
    protected override void DoPhysics()
    {
    }
    protected override Vector IntegratePhysicsVelocity(bool landed, bool blockedUp)
    {
        return Velocity;
    }

    protected override bool ClearHorizontalVelocityOnBlockedMotion => false;
    public override FixedSingle GetGravity()
    {
        return 0;
    }

    protected byte CollisionAt(Vector point)
    {
        return (byte) (Engine.World.ForegroundLayout.GetMapFrom(point + Consts.WORLD_OFFSET)?.CollisionData ?? 0);
    }
}
