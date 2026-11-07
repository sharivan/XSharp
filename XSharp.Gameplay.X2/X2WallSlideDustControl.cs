using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;
namespace XSharp.Gameplay.X2;

/// <summary>X2 $08:9BBE/9C60 and C171: wall-slide delay and aligned four-update dust emission.</summary>
[Serializable]
public sealed class X2WallSlideDustControl
{
    private bool sliding;
    private int age;
    public Vector? Step(bool isSliding, bool submerged, byte logicCounter, Vector unresolvedPlayerPosition,
        bool wallOnRight, bool freeSlot, Func<ushort> draw)
    {
        if (!isSliding) { sliding = false; age = 0; return null; }
        if (!sliding) { sliding = true; age = 0; return null; }
        age = System.Math.Min(age + 1, 8);
        if (age < 8 || submerged || (logicCounter & 3) != 0 || !freeSlot) return null;
        int jitter = draw() & 3;
        return new Vector(unresolvedPlayerPosition.X.Floor() + (wallOnRight ? 12 : -12) + jitter, unresolvedPlayerPosition.Y.Floor() + 12);
    }
}
