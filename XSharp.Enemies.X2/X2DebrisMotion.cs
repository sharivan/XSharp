using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Enemies.X2;

/// <summary>Scriver/Aclanda fragment initialization and free flight, X2 USA $01:F068..F138.</summary>
[Serializable]
internal sealed class X2DebrisMotion
{
    // $06:EE38/EE48. Selection uses the low three bits after masking with $000E.
    private static readonly short[] Horizontal = [-512, -256, 128, 384, -640, -384, 256, 512];
    private static readonly short[] Vertical = [768, 1024, 1408, 640, 896, 1152, 1280, 512];
    internal Vector Origin { get; private set; }
    internal short VelocityX { get; private set; }
    internal short VelocityY { get; private set; }
    internal byte Counter { get; private set; }
    internal X2AnimationCursor Animation { get; private set; } = new ScriverAnimation();

    internal void Initialize(Vector origin, byte subtype, Func<ushort> draw)
    {
        if (subtype is not (>= 8 and <= 10) and not (>= 22 and <= 28)) throw new ArgumentOutOfRangeException(nameof(subtype));
        Origin = origin; Counter = 0;
        VelocityX = Horizontal[(draw() & 14) >> 1];
        VelocityY = Vertical[(draw() & 14) >> 1];
        Animation = subtype >= 22 ? new AclandaAnimation() : new ScriverAnimation();
        Animation.Set((byte)(subtype >= 22 ? subtype - 5 : subtype - 1));
    }

    internal bool Step(int cameraX, int cameraY)
    {
        Counter = unchecked((byte)(Counter + 1));
        if (unchecked((ushort)(Origin.X.Floor() - cameraX + 64)) >= 384 ||
            unchecked((ushort)(Origin.Y.Floor() - cameraY + 64)) >= 352)
            return false;
        VelocityY = unchecked((short)(VelocityY - 48));
        Origin = new Vector(Coordinate((Origin.X.RawValue >> 8) + VelocityX),
            Coordinate((Origin.Y.RawValue >> 8) - VelocityY));
        Animation.Advance();
        return true;
    }

    // F0DF caches native slot parity; F127..F138 alternates draw requests.
    // D859 applies the tighter draw window after flight, independently of D813 removal.
    internal bool RequestsDraw(ushort slotAddress, int cameraX, int cameraY) =>
        ((Counter & 1) != (((slotAddress - 0x1818) >> 5) & 1)) &&
        unchecked((ushort)(Origin.X.Floor() - cameraX + 32)) < 320 &&
        unchecked((ushort)(Origin.Y.Floor() - cameraY + 16)) < 256;

    // The engine's fixed point is signed. Sign-extend native 24-bit position
    // before converting so a particle just above Y=0 remains at a negative Y.
    private static FixedSingle Coordinate(int value) => FixedSingle.FromSubpixels(value << 8 >> 8);
}
