using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;

namespace XSharp.Engine.Entities.Effects;

// X1 small effect $09/$80. Reuse the engine's smoke art.
internal sealed class X1BossSmoke : Smoke, IX1SmallPoolEffect
{
    public int NativeSlot { get; set; }
    internal bool DriftRight { get; set; }
    public override bool InitializeInCurrentUpdate => Engine.UpdatePlayerPhysicsBeforeActors;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        // The native effect moves once in the allocation update.
        Origin += (FixedSingle.FromSubpixels(DriftRight ? 192 : -192), -2);
    }

    protected override void OnThink()
    {
        base.OnThink();
        int speed = 186 - 6 * (int) FrameCounter;
        if (speed <= 0)
        {
            KillOnNextFrame();
            return;
        }
        Velocity = (FixedSingle.FromSubpixels(DriftRight ? speed : -speed), -2);
    }

    protected override void OnAnimationEnd(Animation animation)
    {
        // Lifetime follows deceleration, independently of the shared atlas.
        if (FrameCounter < 32)
            animation.Start(0);
    }
}
