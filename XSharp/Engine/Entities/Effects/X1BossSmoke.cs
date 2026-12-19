using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

// X1 small effect $09/$80. Reuse the engine's smoke art.
public sealed class X1BossSmoke : Smoke, IX1MovingPoolEffect
{
    public int NativeSlot { get; set; }
    internal bool DriftRight { get; set; }
    public override bool InitializeInCurrentUpdate => Engine.UpdatePlayerPhysicsBeforeActors;

    // $83:D80D allocates before drawing direction. Failed allocation
    // must not shift the next gameplay random value.
    public static void EmitWithRandomDrift(Vector origin)
    {
        if (Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES) is not int slot)
            return;
        X1BossSmoke smoke = Engine.Entities.Create<X1BossSmoke>();
        if (smoke == null)
            return;
        smoke.NativeSlot = slot;
        smoke.Origin = origin;
        Engine.RetainX1SmallEffectPosition(smoke, slot);
        smoke.DriftRight = (Engine.RNG.NextValue() & 1) == 0;
        smoke.Spawn();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        // $81:F06B retires by speed even beyond the camera's live area.
        KillOnOffscreen = false;
        Velocity = (FixedSingle.FromSubpixels(DriftRight ? 192 : -192), -2);
        AdvanceDrift();
    }

    protected override void OnThink()
    {
        base.OnThink();
        AdvanceDrift();
    }

    // $81:F06B integrates the old velocity before testing the sign of
    // the new value. Zero ends a left drift but not a right drift.
    private void AdvanceDrift()
    {
        PlaceWithoutCollision(Origin + Velocity);
        var speed = Velocity.X + FixedSingle.FromSubpixels(DriftRight ? -6 : 6);
        if (DriftRight ? speed < 0 : speed >= 0)
            Kill();
        else
            Velocity = (speed, -2);
    }

    protected override void DoPhysics() { }

    protected override void OnAnimationEnd(Animation animation)
    {
        // Lifetime follows deceleration, independently of the shared atlas.
        if (FrameCounter < 32)
            animation.Start(0);
    }
}
