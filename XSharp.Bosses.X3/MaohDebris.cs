using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>$02:F02D requests four $2B records at the impact point.
/// The effect sweep consumes a pair of random speeds per admitted slot.</summary>
public sealed class MaohDebris : X3WeaponFragment
{
    [Precache]
    internal static void Precache() { }

    protected override string Sheet => Maoh.Sheet;
    protected override int Image => Selector + 3;
    protected override byte? OriginalObjectQueue => 2;
    public override byte? OriginalObjectPriority => 3;
    public override byte? OriginalObjectPalette => 4;

    internal static void Emit(Vector origin, bool right)
    {
        var slots = Engine.UseOriginalObjectSlots
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40) : null;
        for (byte selector = 6; selector <= 9; selector++)
        {
            if (slots is { Pool.HasFree: false } || !Engine.Entities.TryCreate<MaohDebris>(out var created))
                break;
            var piece = created.Target;
            if (slots != null)
            {
                if (!slots.Pool.TryAllocate(piece.Index, out var slot))
                    throw new InvalidOperationException("Maoh impact occupancy changed during the enemy pass.");
                piece.NativeSlot = slot;
            }
            piece.Origin = origin.RoundToFloor() + (0, 16);
            piece.InitialDirection = right ? Direction.RIGHT : Direction.LEFT;
            piece.PaletteName = Maoh.Sheet;
            piece.InitialAnimationName = "Original";
            piece.Selector = selector;
            piece.AlternateSlot = (selector & 1) != 0;
            piece.Spawn();
        }
    }
}
