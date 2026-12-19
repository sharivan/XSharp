using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

// X1 small effect $09/$80. Reuse the engine's smoke art.
public sealed class X1BossSmoke : Smoke, IX1GravityPoolEffect
{
    byte IX1GravityPoolEffect.StoredGravity => 0x78; // $81:F01A
    public int NativeSlot { get; set; }
    internal bool DriftRight { get; set; }
    private int exhaustSourceSlot = -1;
    public override bool UpdateAfterCamera => exhaustSourceSlot >= 0;
    // $80:D345 visits each small record once in increasing address order.
    // A car can still see a later puff on its final update. A new puff
    // placed before the car must wait for the next sweep.
    // The armor also allocates at $83:D80D before this sweep. A dying
    // puff must still own its slot then, even with a lower entity index.
    public override int ControllerPriority => 200 + NativeSlot;
    public override bool InitializeInCurrentUpdate => Engine.UpdatePlayerPhysicsBeforeActors && NativeSlot > exhaustSourceSlot;

    // $83:D80D allocates before drawing direction. Failed allocation
    // must not shift the next gameplay random value.
    public static void EmitWithRandomDrift(Vector origin)
    {
        Emit(origin, -1);
    }

    public static void EmitExhaust(Vector vehicleOrigin, int vehicleSlot)
    {
        Emit(vehicleOrigin, vehicleSlot);
    }

    private static void Emit(Vector origin, int sourceSlot)
    {
        if (Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES) is not int slot)
            return;
        X1BossSmoke smoke = Engine.Entities.Create<X1BossSmoke>();
        if (smoke == null)
            return;
        smoke.NativeSlot = slot;
        smoke.exhaustSourceSlot = sourceSlot;
        bool exhaust = sourceSlot >= 0;
        // $82:F5C8 samples two offsets before the vehicle moves. Unlike
        // the damaged armor, exhaust always drifts to the right.
        smoke.Origin = exhaust
            ? origin.RoundToFloor() + (17 + (Engine.RNG.NextValue() & 15), -19 + (Engine.RNG.NextValue() & 15))
            : origin;
        Engine.RetainX1SmallEffectPosition(smoke, slot);
        smoke.DriftRight = exhaust || (Engine.RNG.NextValue() & 1) == 0;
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
