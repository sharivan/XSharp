using XSharp.Engine;
using XSharp.Engine.Entities.Logical;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X2;

/// <summary>The isolated $1B owner before a gravity or emission task
/// starts. The bounds are those of the packaged placement.</summary>
internal sealed class X2EntryMagneticField(X2MagneticFieldTask owner, Box bounds)
{
    internal X2MagneticFieldTask Owner => owner;

    internal static X2EntryMagneticField? Read(BaseEngine engine, byte stage, X2MagneticFieldTask owner)
    {
        if (stage != 1 || owner.Subtype != 0) return null;
        MagneticField? field = null;
        foreach (var actor in engine.Entities.OfType<MagneticField>())
        {
            // The placement replaces the integer origin of a recycled slot.
            if (actor.Origin.X.Floor() != owner.X || actor.Origin.Y.Floor() != owner.Y) continue;
            if (field != null) return null;
            field = actor;
        }
        if (field is not { Alternating: false, StartDownward: false, InitialDelay: 10 }) return null;
        var box = field.FieldBounds;
        if (box.Left < 0 || box.Top < 0 || box.Right <= box.Left || box.Bottom <= box.Top ||
            box.Left != box.Left.Floor() || box.Top != box.Top.Floor() ||
            box.Right != box.Right.Floor() || box.Bottom != box.Bottom.Floor()) return null;
        return new(owner, box);
    }

    internal int Visit(ref ulong occupied, ushort x, ushort y, X2GraphicsTransferQueue queue)
    {
        int clocks = owner.VisitEntry(occupied, x, y, bounds, queue);
        if (owner.Retired) occupied &= ~(1UL << owner.Slot);
        return clocks;
    }
}
