using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Enemy projectile 04, $07:E509..E5CB. The pieces home toward their owner,
/// not X, and keep their initialized animation pose without advancing its script.</summary>
[XSharp.Serialization.Serializable]
internal sealed class GarakutaPieceMotion
{
    internal Vector Origin
    {
        get; private set;
    }
    internal Vector Velocity
    {
        get; private set;
    }
    internal byte Arrivals
    {
        get; private set;
    }
    internal byte Subtype
    {
        get; private set;
    }
    internal Direction Facing
    {
        get; private set;
    }
    internal NativeSpriteAnimation Animation { get; } = new();
    internal GarakutaPieceMotion(Vector origin, Direction facing, byte subtype, Func<ushort> random)
    {
        if (subtype > 3)
            throw new ArgumentOutOfRangeException(nameof(subtype));
        Subtype = subtype;
        Facing = facing;
        Origin = origin + ((random() & 255) - 128, 64);
        var data = GarakutaRobot.Data.Art.OriginalAnimation;
        Animation.Set(data.Table, subtype + 4, data.Read);
    }
    internal void Advance(Vector owner)
    {
        var data = GarakutaRobot.Data.Art.OriginalAnimation;
        int direction = NativeAim32.Select((ushort) Origin.X.Floor(), (ushort) Origin.Y.Floor(),
            (ushort) owner.X.Floor(), (ushort) owner.Y.Floor(), i => (byte) data.Read(0x06B04F + i, true));
        short vx = unchecked((short) data.Read(0x06F2A4 + direction * 4, false));
        short vy = unchecked((short) data.Read(0x06F2A6 + direction * 4, false));
        Velocity = (FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
        Origin += Velocity;
        if (System.Math.Abs(owner.X.Floor() - Origin.X.Floor()) < 2 && System.Math.Abs(owner.Y.Floor() - Origin.Y.Floor()) < 2)
            Arrivals++;
    }
}
