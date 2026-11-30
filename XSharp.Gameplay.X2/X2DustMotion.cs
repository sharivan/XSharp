using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

/// <summary>Free smoke motion from small dispatcher 31, $01:F177..F1B7, without devices.</summary>
[Serializable]
public sealed class X2DustMotion
{
    public Vector Origin
    {
        get; private set;
    }
    public short VelocityY
    {
        get; private set;
    }
    private short gravity;
    public void Initialize(Vector origin, bool slow = false)
    {
        Origin = origin;
        VelocityY = 0;
        gravity = slow ? (short) 8 : (short) 16;
    }
    public void Step()
    {
        VelocityY = unchecked((short) (VelocityY + gravity));
        int y = ((Origin.Y.RawValue >> 8) - VelocityY) << 8 >> 8;
        Origin = new Vector(Origin.X, FixedSingle.FromSubpixels(y));
    }
}
