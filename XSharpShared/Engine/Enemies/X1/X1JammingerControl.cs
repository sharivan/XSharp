using System;
using System.Buffers.Binary;
using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X1;

/// <summary>X1 USA83:DD67..DF7E. Integer table-driven pursuit, quadrant
/// deceleration, delayed contact reaction and horizontal home-distance escape.</summary>
[XSharp.Serialization.Serializable]
public sealed class X1JammingerControl
{
    private int x, y;
    private ushort homeX;
    private byte accelerationX, accelerationY, quadrant;
    public byte Phase { get; private set; }
    public byte Subphase { get; private set; }
    public byte Counter { get; private set; }
    public byte Angle { get; private set; }
    public ushort HomeX => homeX;
    public byte SlowdownHorizontal => accelerationX;
    public byte SlowdownUpward => accelerationY;
    public byte Quadrant => quadrant;
    public short Horizontal { get; private set; }
    public short Upward { get; private set; }
    public bool Alive { get; private set; }
    public bool Visible { get; private set; }
    public Vector Origin => new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
    public Vector Velocity => new(FixedSingle.FromSubpixels(Horizontal), FixedSingle.FromSubpixels(-Upward));
    public NativeSpriteAnimation Animation { get; } = new();

    // The native routine dispatches $01 on the next update. Starting with
    // Initialize would overwrite the slowdown, aim and animation cursor.
    public static X1JammingerControl FromActiveRecord(ReadOnlySpan<byte> record)
    {
        if (record.Length != 64 || record[0] != 1 || record[10] != 0x36 ||
            record[1] is not (2 or 4 or 6 or 8 or 10 or 12) || record[2] > 1 ||
            record[1] == 4 && record[0x36] is not (0 or 2 or 4 or 6))
            throw new ArgumentException("Invalid active Jamminger record.", nameof(record));

        var body = new X1JammingerControl
        {
            x = record[4] | record[5] << 8 | record[6] << 16,
            y = record[7] | record[8] << 8 | record[9] << 16,
            Horizontal = BinaryPrimitives.ReadInt16LittleEndian(record[0x1A..]),
            Upward = BinaryPrimitives.ReadInt16LittleEndian(record[0x1C..]),
            // $83:DE30 and $83:DE43 store the adjustments in reverse axis order.
            accelerationX = record[0x1F], accelerationY = record[0x1E],
            Phase = record[1], Subphase = record[2], Counter = record[0x34],
            quadrant = record[0x36], homeX = BinaryPrimitives.ReadUInt16LittleEndian(record[0x37..]),
            Alive = true
        };
        // Both selectors cycle through five images. Walk the known scripts
        // instead of trusting a pointer into an arbitrary animation table.
        ushort cursor = BinaryPrimitives.ReadUInt16LittleEndian(record[0x14..]);
        body.Select((record[0x17] & 127) >= 5 ? 1 : 0);
        for (int tick = 0; tick < 10; tick++)
        {
            var animation = body.Animation;
            if (animation.ScriptAddress == cursor && animation.Remaining == record[0x13] &&
                animation.Frame == (record[0x17] & 127))
                return body;
            body.Animate();
        }
        throw new ArgumentException("Unknown Jamminger animation cursor.", nameof(record));
    }

    public void Initialize(Vector origin)
    {
        x = Wrap(origin.X.RawValue >> 8); y = Wrap(origin.Y.RawValue >> 8);
        homeX = (ushort) origin.X.Floor();
        Phase = 2; Subphase = Counter = Angle = accelerationX = accelerationY = quadrant = 0;
        Horizontal = Upward = 0; Alive = true; Visible = false;
        Select(0);
        Animate(); // The root executes848EEA even on the initialization update.
    }

    /// <param name="contact">Successful contact from the preceding actor update,
    /// corresponding to byte35 written after the native state dispatch.</param>
    public void Advance(Vector target, bool contact = false)
    {
        if (!Alive) return;
        switch (Phase)
        {
            case 2:
                Aim(target); FastVelocity(); Move();
                if (Distance((ushort) (x >> 8), (ushort) target.X.Floor()) < 64 &&
                    Distance((ushort) (y >> 8), (ushort) target.Y.Floor()) < 64)
                {
                    Aim(target);
                    accelerationX = Acceleration(X1JammingerData.Horizontal(Angle));
                    accelerationY = Acceleration(X1JammingerData.Upward(Angle));
                    FastVelocity(); quadrant = (byte) ((Angle >> 2) & 6);
                    Phase = 4; Counter = 32;
                }
                break;
            case 4:
                Horizontal = unchecked((short) (Horizontal + (quadrant < 4 ? -accelerationX : accelerationX)));
                Upward = unchecked((short) (Upward + (quadrant is 2 or 4 ? accelerationY : -accelerationY)));
                Move();
                if (--Counter == 0) { Phase = 6; Counter = 30; }
                if (contact) BeginLaughing();
                break;
            case 6:
                if (--Counter == 0)
                {
                    Phase = 8; Aim(target);
                    Horizontal = (short) (X1JammingerData.Horizontal(Angle) >> 1);
                    Upward = (short) (X1JammingerData.Upward(Angle) >> 1);
                }
                break;
            case 8:
                Move();
                if (contact) BeginLaughing();
                break;
            case 10:
                if (Subphase == 0)
                {
                    y = Wrap(y - Upward); // Horizontal speed is retained, but not applied.
                    if (--Counter == 0) { Subphase = 1; Counter = 60; }
                }
                else if (--Counter == 0)
                {
                    Select(0); Phase = 2; Subphase = 0;
                }
                break;
            case 12:
                if (Subphase == 0) { Select(0); Upward = 0x300; Subphase = 1; }
                Animate(); // The escape state has an additional animation call.
                y = Wrap(y - Upward);
                break;
        }
        Animate();
        if (Phase != 12 && Distance((ushort) (x >> 8), homeX) >= 160)
        {
            Phase = 12; Subphase = 0;
        }
    }

    private void BeginLaughing()
    {
        Select(1); Upward = 0x400; Counter = 12; Phase = 10; Subphase = 0;
    }
    private void Aim(Vector target) => Angle = NativeAim32.Select((ushort) (x >> 8), (ushort) (y >> 8),
        (ushort) target.X.Floor(), (ushort) target.Y.Floor(), X1JammingerData.Octant);
    private void FastVelocity()
    {
        short vx = X1JammingerData.Horizontal(Angle), vy = X1JammingerData.Upward(Angle);
        Horizontal = unchecked((short) (vx + (vx >> 1)));
        Upward = unchecked((short) (vy + (vy >> 1)));
    }
    private static byte Acceleration(short velocity)
    {
        int shifted = (ushort) velocity >> 4;
        return unchecked((byte) ((shifted & 0x80) != 0 ? -shifted : shifted));
    }
    private static int Distance(ushort a, ushort b) => a >= b ? a - b : b - a;
    private static int Wrap(int value) => value & 0xFFFFFF;
    private void Move() { x = Wrap(x + Horizontal); y = Wrap(y - Upward); }
    private void Select(int selector) => Animation.Set(X1JammingerData.AnimationTable, selector, X1JammingerData.Read);
    private void Animate() => Animation.Advance(0xAF0000, X1JammingerData.Read);
    public void UpdateViewport(int left, int top, int width = 256, int height = 224, bool retire = true)
    {
        if (retire && ((ushort) (Origin.X.Floor() - left + 64) >= width + 128 ||
                       (ushort) (Origin.Y.Floor() - top + 64) >= height + 128)) Alive = false;
        Visible = Alive && (ushort) (Origin.X.Floor() - left + 32) < width + 64 &&
            (ushort) (Origin.Y.Floor() - top + 16) < height + 32;
    }
}
