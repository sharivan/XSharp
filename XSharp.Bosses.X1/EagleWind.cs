using XSharp.Engine;
using XSharp.Engine.Entities.Effects;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X1;

// $83:F49D, small effect $29. Only successful allocations consume a random offset.
public sealed class EagleWind : X1ExpandingSmoke
{
    private bool right;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + NativeSlot;
    public override bool InitializeInCurrentUpdate => true;

    internal static void Emit(Vector origin, bool right)
    {
        if (Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES) is not int slot ||
            !Engine.Entities.TryCreate<EagleWind>(out var reference)) return;
        var puff = reference.Target;
        puff.NativeSlot = slot;
        puff.right = right;
        puff.Origin = origin;
        Engine.RetainX1SmallEffectPosition(puff, slot);
        puff.Spawn();
    }

    protected override void AdvanceSmoke(bool initial)
    {
        if (initial)
        {
            int sign = right ? 1 : -1;
            PlaceWithoutCollision(Origin + (sign * (Engine.RNG.NextAccumulatorValue() & 255), 0));
            Velocity = (sign * 4, 0);
        }
        else if ((Flags & 128) != 0)
        {
            Kill();
            return;
        }
        else
        {
            Velocity += (FixedSingle.FromSubpixels(right ? -32 : 32), FixedSingle.FromSubpixels(-16));
            PlaceWithoutCollision(Origin + Velocity);
        }
        ShowSmoke(right);
    }
}
