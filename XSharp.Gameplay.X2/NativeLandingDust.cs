using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X2;

/// <summary>Small $09/00 starts the stationary dust script on its first visit.</summary>
public sealed class NativeLandingDust : NativeWallSlideDust
{
    public override byte NativeDispatchId => 9;
    protected override bool AdvanceAnimationOnSpawn => true;
}

/// <summary>Lifetime of the independent $10/13 companion. The supplied
/// vehicle sheet has no dedicated sequence for $1E images 36..40.</summary>
public sealed class RabbitLandingSlot : Entity
{
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckTouchingEntities = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        // Five four-visit cells, then the marker. Retire on the next visit.
        if (FrameCounter >= 20) Kill();
    }

    protected override void OnDeath()
    {
        SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool.Release(Index, Origin);
        base.OnDeath();
    }
}
