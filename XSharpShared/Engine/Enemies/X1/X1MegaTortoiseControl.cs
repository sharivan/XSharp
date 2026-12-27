using System;
using System.Buffers.Binary;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X1;

/// <summary>Stationary X1 enemy $5B, $87:EBFE..ED8C. The attack clock
/// advances independently of projectile allocation and rendering.</summary>
[XSharp.Serialization.Serializable]
public sealed class X1MegaTortoiseControl
{
    public Vector Origin { get; private set; }
    public bool Right { get; private set; }
    public byte Phase { get; private set; }
    public byte Subphase { get; private set; }
    public byte Counter { get; private set; }
    public X1MegaTortoiseClock Animation { get; } = new();

    public void Initialize(Vector origin, bool right)
    {
        Origin = origin;
        Right = right;
        Phase = 2;
        Subphase = Counter = 0;
        Animation.Select(0);
    }

    public static bool TryReadActive(ReadOnlySpan<byte> row, out X1MegaTortoiseControl state)
    {
        state = null;
        if (row.Length != 64 || row[0] != 1 || row[2] > 1 || row[3] != 0 || row[10] != 0x5B ||
            (row[11] & 64) != (row[17] & 64) || row[22] != 0x98 || row[38] != 4 ||
            row[39] is 0 or > 16 || BinaryPrimitives.ReadUInt16LittleEndian(row[32..]) != 0xD4DD ||
            BinaryPrimitives.ReadUInt32LittleEndian(row[26..]) != 0 ||
            row[1] == 6 && row[2] != 0 ||
            row[2] == 1 && (row[52] == 0 || row[52] >= (row[1] == 2 ? 40 : 48)))
            return false;

        static FixedSingle Component(ReadOnlySpan<byte> value) =>
            FixedSingle.FromPixelsAndSubPixels(BinaryPrimitives.ReadUInt16LittleEndian(value[1..]), value[0]);
        var body = new X1MegaTortoiseControl
        {
            Origin = new Vector(Component(row[4..]), Component(row[7..])),
            Phase = row[1], Subphase = row[2], Counter = row[52], Right = (row[17] & 64) != 0
        };
        if (!body.Animation.RestoreBody(row)) return false;
        state = body;
        return true;
    }

    // $82:808F uses a larger margin than $82:80B4 and tests the old
    // scroll. On failure $87:EC2E rearms the placement immediately.
    public bool InRange(int left, int top) =>
        unchecked((ushort)(Origin.X.Floor() - left + 96)) < 448 &&
        unchecked((ushort)(Origin.Y.Floor() - top + 80)) < 384;

    public Vector? Advance(int playerX)
    {
        Animation.Advance();
        // $87:ED71 compares unsigned integer X. Equality is on the right.
        bool ahead = ((ushort)playerX >= (ushort)Origin.X.Floor()) == Right;
        if (Phase == 6)
        {
            if ((Animation.Flags & 128) != 0)
            {
                Animation.Select(1);
                Phase = 4;
                Subphase = 0;
            }
            else if (Animation.Flags != 0)
            {
                // $87:ED12 reverses the two muzzle flags when facing right.
                // $87:ED30..3B writes only the integer words in the child.
                int dx = (Animation.Flags == 1) == Right ? 7 : -7;
                return new Vector(Origin.X.Floor() + dx, Origin.Y.Floor() - 28);
            }
            return null;
        }

        if (Subphase == 0)
        {
            Subphase = 1;
            Counter = Phase == 2 ? (byte)40 : (byte)48;
        }
        if (Phase == 4 && !ahead)
        {
            Animation.Select(0);
            Phase = 2;
            Subphase = 0;
        }
        else if (--Counter == 0)
        {
            if (!ahead)
            {
                // $87:EC98 keeps retrying at one tick until X is in front.
                Counter = 1;
            }
            else
            {
                Animation.Select(Phase == 2 ? 1 : 2);
                Phase = 6;
                Subphase = 0;
            }
        }
        return null;
    }
}
