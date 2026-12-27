using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;
namespace XSharp.Gameplay.X2;

public readonly record struct X2WallSlideDustEmission(Vector Origin, bool FacingRight);

/// <summary>X2 $08:9BBE/9C60 and C171: wall-slide delay and aligned four-update dust emission.</summary>
[Serializable]
public sealed class X2WallSlideDustControl
{
    private bool sliding;
    private int age;
    public X2WallSlideDustEmission? Step(bool isSliding, bool submerged, byte logicCounter, Vector unresolvedPlayerPosition,
        bool wallOnRight, bool freeSlot, Func<ushort> draw)
    {
        if (!isSliding)
        {
            sliding = false;
            age = 0;
            return null;
        }
        if (!sliding)
        {
            sliding = true;
            age = 0;
            return null;
        }
        age = System.Math.Min(age + 1, 8);
        if (age < 8 || submerged || (logicCounter & 3) != 0 || !freeSlot)
            return null;
        int dx = HorizontalOffset(wallOnRight, draw());
        // C19C copies the native slide-facing flag (away from the retained wall).
        // The engine's visual direction may already have changed with current input.
        return new(new Vector(unresolvedPlayerPosition.X.Floor() + dx,
            unresolvedPlayerPosition.Y.Floor() + 12), !wallOnRight);
    }

    internal static int HorizontalOffset(bool wallOnRight, ushort sample) =>
        (wallOnRight ? 12 : -12) + (sample & 3);
}
