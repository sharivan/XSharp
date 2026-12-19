using System.Buffers.Binary;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X1;

/// <summary>X1 USA Rev 1. The falling deck and wreck use different sheets and
/// draw schedules, but both apply gravity and move even on the allocation tick.</summary>
[XSharp.Serialization.Serializable]
internal sealed class HighwayImpactDebrisMotion
{
    // Transposed from the six columns at $86:DF16 and $86:DF4C.
    // Offsets and initial speeds are signed whole pixels, gravity is in 1/256 px.
    private readonly record struct Launch(byte Pose, sbyte X, sbyte Y, sbyte VX, sbyte Up, byte Gravity);
    private static readonly Launch[] Deck =
    [
        new(2, 2, -22, 1, 0, 48), new(3, 22, -22, 1, 1, 72), new(2, 35, -22, 2, 1, 56),
        new(3, 60, -22, 1, 2, 72), new(2, 64, -22, -2, -1, 66), new(1, -70, 10, -3, 0, 80),
        new(3, -60, 12, 1, 2, 48), new(1, 58, 10, 1, 1, 68), new(3, 74, 14, 1, 0, 64)
    ];
    private static readonly Launch[] Wreck =
    [
        new(2, -16, -32, 3, 3, 64), new(2, -8, -32, -3, 3, 64), new(4, -17, 10, -1, 2, 72),
        new(1, -31, 18, -2, 0, 56), new(2, -47, 18, 0, 1, 64), new(3, 23, 19, 2, 1, 72),
        new(2, 32, 19, 2, 5, 68), new(3, 21, 21, 1, 7, 64), new(1, -13, 19, -1, 3, 68),
        new(2, -47, 19, -2, 4, 72), new(3, 32, 16, 1, 8, 64), new(2, 32, 16, 2, 4, 64),
        new(3, 32, 16, 4, 2, 64)
    ];

    internal byte Kind { get; private set; }
    internal byte Variant { get; private set; }
    internal byte Attributes { get; private set; }
    internal Vector Origin { get; private set; }
    internal short Horizontal { get; private set; }
    internal short Upward { get; private set; }
    internal byte Gravity { get; private set; }
    internal Vector Velocity => new(FixedSingle.FromSubpixels(Horizontal), FixedSingle.FromSubpixels(-Upward));
    internal byte Visibility { get; private set; }
    internal bool Visible => (Visibility & 0x80) != 0;
    internal bool Alive { get; private set; } = true;
    internal bool Initialized { get; private set; }

    // $84:8F07 selects a single static entry once. Neither routine calls
    // $84:8EEA, so the timer and cursor remain unchanged for the whole flight.
    private Launch Piece => (Kind == 0x24 ? Deck : Wreck)[Variant];
    internal byte Sheet => Kind == 0x24 ? (byte)0x27 : (byte)0x36;
    internal byte Timer => Kind == 0x24 ? (byte)8 : (byte)1;
    internal byte Image => (byte)(Piece.Pose + (Kind == 0x24 ? 0 : 3));
    internal ushort Cursor => (ushort)((Kind == 0x24 ? 0xB732 : 0xBE84) + 5 * (Piece.Pose - 1));
    internal byte AnimationFlags => Initialized ? (byte)0x80 : (byte)0;

    internal static bool Supports(byte kind, byte variant) =>
        kind == 0x24 ? variant < Deck.Length : kind == 0x25 && variant < Wreck.Length;

    internal HighwayImpactDebrisMotion(Vector origin, byte kind, byte variant, byte attributes,
        byte retainedGravity = 0)
    {
        if (!Supports(kind, variant))
            throw new ArgumentOutOfRangeException(nameof(variant));
        Origin = origin;
        Kind = kind;
        Variant = variant;
        Attributes = attributes;
        Gravity = retainedGravity;
    }

    internal static HighwayImpactDebrisMotion? Restore(ReadOnlySpan<byte> record)
    {
        if (record.Length != 32 || record[0] != 1 || record[1] != 1 || !Supports(record[10], record[11]))
            return null;
        static FixedSingle Position(ReadOnlySpan<byte> bytes) =>
            FixedSingle.FromPixelsAndSubPixels(BinaryPrimitives.ReadUInt16LittleEndian(bytes[1..]), bytes[0]);

        var motion = new HighwayImpactDebrisMotion((Position(record[4..]), Position(record[7..])),
            record[10], record[11], record[17])
        {
            Initialized = true,
            Visibility = record[14],
            Horizontal = BinaryPrimitives.ReadInt16LittleEndian(record[26..]),
            Upward = BinaryPrimitives.ReadInt16LittleEndian(record[28..]),
            Gravity = record[30]
        };
        return record[15] == motion.AnimationFlags && record[19] == motion.Timer &&
            BinaryPrimitives.ReadUInt16LittleEndian(record[20..]) == motion.Cursor &&
            record[22] == motion.Sheet && (record[23] & 127) == motion.Image && record[24] == 0
            ? motion : null;
    }

    internal bool Advance(byte logicCounter, int cameraX, int cameraY)
    {
        if (!Alive) return false;
        Visibility &= 0x7F;
        if (!Initialized)
        {
            // $82:F690 / $82:F6F6 write only integer position words. Reuse
            // the two fractional bytes supplied by the previous slot owner.
            var piece = Piece;
            Origin += (piece.X, piece.Y);
            Horizontal = (short)(piece.VX << 8);
            Upward = (short)(piece.Up << 8);
            Gravity = piece.Gravity;
            Initialized = true;
        }

        // $82:81E8 integrates before $82:806E tests the outer window.
        Upward = unchecked((short)(Upward - Gravity));
        Origin += Velocity;
        int dx = Origin.X.Floor() - cameraX;
        int dy = Origin.Y.Floor() - cameraY;
        if (unchecked((ushort)(dx + 64)) >= 384 || unchecked((ushort)(dy + 64)) >= 352)
        {
            Alive = Initialized = false;
            Visibility = 0;
            return false;
        }

        // $82:F754 skips the draw test on alternate wreck updates. In
        // particular, the two fragments below the first deck still move.
        if (Kind == 0x24 || ((logicCounter ^ Variant) & 1) != 0)
            Visibility = unchecked((ushort)(dx + 32)) < 320 && unchecked((ushort)(dy + 16)) < 256
                ? (byte)0x81 : (byte)0;
        return true;
    }
}
