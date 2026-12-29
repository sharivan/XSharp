using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>$81:9BB5 requests the stationary $10/$0D form of the
/// $17 smoke script. Its first display pass only primes the clock.</summary>
public sealed class X1WallSlideDust : X1ExpandingSmoke
{
    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;
    protected override bool PrimeWithoutAdvancing => true;
    protected override byte? OriginalObjectQueue => 2;

    internal static void Emit(Player player, Vector unresolved, Direction wall)
    {
        if (Engine.FindFreeX1SmallEffectSlot(31) is not int slot ||
            !Engine.Entities.TryCreate<X1WallSlideDust>(out var reference))
            return;
        var dust = reference.Target;
        dust.NativeSlot = slot;
        int jitter = Engine.RNG.NextValue() & 3;
        dust.Origin = unresolved.RoundToFloor() + ((wall == Direction.RIGHT ? 12 : -12) + jitter, 12);
        Engine.RetainX1SmallEffectPosition(dust, slot);
        dust.Spawn();
        dust.Direction = player.Direction == Direction.RIGHT ? Direction.LEFT : Direction.RIGHT;
    }

    protected override void AdvanceSmoke(bool initial)
    {
        if (initial)
        {
            Visible = false;
            return;
        }
        base.AdvanceSmoke(false);
    }
}
