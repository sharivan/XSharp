using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>X1's rising dash dust ($31/00). It shares its cells with stationary
/// smoke, but the first pass only primes the sequence and clears the speeds.</summary>
public sealed class X1DashDust : X1ExpandingSmoke, IX1GravityPoolEffect
{
    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;
    byte IX1GravityPoolEffect.StoredGravity => 0x10;
    protected override bool PrimeWithoutAdvancing => true;

    public static X1DashDust Emit(Player player) => Emit(player.PixelOrigin + (0, 15), player.Direction);

    internal static X1DashDust Emit(Vector origin, Direction direction)
    {
        if (Engine.FindFreeX1SmallEffectSlot(31) is not int slot)
            return null;
        X1DashDust dust = Engine.Entities.Create<X1DashDust>();
        if (dust == null)
            return null;
        dust.NativeSlot = slot;
        dust.Origin = origin;
        Engine.RetainX1SmallEffectPosition(dust, slot);
        dust.Spawn();
        // $82:F90D preserves the facing stored at the request, even
        // when the player turns before the next smoke submission.
        dust.Direction = direction;
        return dust;
    }

    protected override void AdvanceSmoke(bool initial)
    {
        // $82:F905 calls $84:8F07 on birth. On later passes it tests the
        // previous animation flags before integrating this update's speed.
        if (initial)
        {
            Velocity = Vector.NULL_VECTOR;
            Visible = false;
            return;
        }
        if (Flags != 0 && Remaining == 1)
        {
            Kill();
            return;
        }
        Velocity -= (0, FixedSingle.FromSubpixels(0x10));
        PlaceWithoutCollision(Origin + Velocity);
        ShowSmoke(Direction == Direction.RIGHT);
    }

    protected override void DoPhysics() { }
}
