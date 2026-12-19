using System.Buffers.Binary;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>X1 Rev 1 small effects $22 (impact) and $23 (falling debris).
/// Advance once per small-pool dispatch, including the allocation update.</summary>
[XSharp.Serialization.Serializable]
public sealed class HighwayCollapseEffectMotion
{
    // $86:DA5F. One random draw selects eight pieces, read backwards by $82:EA5C.
    private static ReadOnlySpan<byte> Bursts =>
    [
         0,  1,  2,  3,  4,  5,  6,  7,
         8,  9, 10, 11, 12, 13, 14, 15,
         3,  2,  1,  0, 15, 14, 13, 12,
         7,  6,  5,  4,  8,  9, 10, 11,
        15, 13, 11,  9,  7,  5,  3,  1,
        14, 12, 10,  8,  6,  4,  2,  0,
        12, 13, 14, 15,  7,  6,  5,  4,
        11, 10,  9,  8,  3,  2,  1,  0
    ];

    // $86:DEC6, $86:DEE6 and $86:DF06. Speeds use 256 units per pixel.
    private static ReadOnlySpan<short> LaunchX =>
        [0, -384, -256, 128, -256, 480, 384, -640, 512, -496, -1024, 384, -768, 288, 512, -384];
    private static ReadOnlySpan<short> LaunchY =>
        [512, 128, -384, -256, 768, 768, -320, -544, 384, 480, 128, -384, 480, 1056, 304, -560];
    private static ReadOnlySpan<byte> Accelerations =>
        [48, 64, 56, 52, 72, 55, 80, 60, 68, 72, 66, 54, 64, 64, 64, 64];

    public static byte DebrisVariant(byte random, int index)
    {
        if ((uint)index >= 8) throw new ArgumentOutOfRangeException(nameof(index));
        return Bursts[(random & 7) * 8 + 7 - index];
    }

    public Vector Origin { get; private set; }
    public Vector Velocity => new(FixedSingle.FromSubpixels(Horizontal), FixedSingle.FromSubpixels(-Upward));
    public short Horizontal { get; private set; }
    public short Upward { get; private set; }
    public byte Gravity { get; private set; }
    public byte Variant { get; private set; }
    public byte Attributes { get; private set; }
    public byte Palette { get; private set; }
    public byte Sheet { get; private set; }
    public byte Image { get; private set; }
    public byte Timer { get; private set; }
    public ushort Cursor { get; private set; }
    public byte AnimationFlags { get; private set; }
    public byte Visibility { get; private set; }
    public bool Visible => (Visibility & 0x80) != 0;
    public bool Debris { get; private set; }
    public bool Initialized { get; private set; }
    public bool Alive { get; private set; } = true;

    public HighwayCollapseEffectMotion(Vector origin, bool debris, byte variant, byte attributes,
        byte palette = 0, Vector retainedVelocity = default, byte retainedGravity = 0)
    {
        if (debris ? (variant & 0x7F) >= 16 : variant >= 8)
            throw new ArgumentOutOfRangeException(nameof(variant));
        Origin = origin;
        Debris = debris;
        Variant = variant;
        Attributes = attributes;
        Palette = palette;
        Horizontal = unchecked((short)(retainedVelocity.X.RawValue >> 8));
        Upward = unchecked((short)(-retainedVelocity.Y.RawValue >> 8));
        Gravity = retainedGravity;
    }

    // Restore the animation cursor itself. Replaying the first dispatch here
    // would consume a tick before the first movie input, even for hidden FX.
    internal static HighwayCollapseEffectMotion? RestoreImpact(ReadOnlySpan<byte> record)
    {
        if (record.Length != 32 || record[0] != 1 || record[1] != 1 || record[10] != 0x22 ||
            record[11] >= Impacts.Length || record[22] != 0x17)
            return null;

        var animation = Impacts[record[11]];
        ushort cursor = BinaryPrimitives.ReadUInt16LittleEndian(record[20..]);
        int delta = cursor - animation.Address;
        int frame = delta / 3;
        if (delta < 0 || delta % 3 != 0 || frame >= animation.Images.Length - 1 ||
            (record[23] & 127) != animation.Images[frame] || record[19] == 0 || record[19] > animation.Delays[frame])
            return null;

        static FixedSingle Position(ReadOnlySpan<byte> bytes) =>
            FixedSingle.FromSubpixels(bytes[0] + (BinaryPrimitives.ReadUInt16LittleEndian(bytes[1..]) << 8));
        return new(new Vector(Position(record[4..]), Position(record[7..])), false, record[11], record[17], record[0x18])
        {
            Initialized = true,
            Visibility = record[14],
            AnimationFlags = record[15],
            Timer = record[19],
            Cursor = cursor,
            Sheet = record[22],
            Image = animation.Images[frame],
            impactFrame = (byte)frame,
            Horizontal = BinaryPrimitives.ReadInt16LittleEndian(record[26..]),
            Upward = BinaryPrimitives.ReadInt16LittleEndian(record[28..]),
            Gravity = record[30]
        };
    }

    public bool Advance(byte logicCounter, int cameraX, int cameraY)
    {
        if (!Alive) return false;
        // $80:D344 clears only the draw bit. A skipped draw preserves bit 0.
        Visibility &= 0x7F;
        if (!Initialized)
        {
            Initialized = true;
            if (Debris) InitializeDebris();
            else
            {
                // $82:F618 does not integrate or clear the previous slot's speeds.
                Sheet = 0x17;
                Attributes |= 0x34;
                Palette = 0;
                SetImpactFrame(0);
            }
        }

        if (!Debris)
        {
            if (--Timer == 0)
            {
                SetImpactFrame(++impactFrame);
                if ((AnimationFlags & 0x80) != 0)
                    return Retire();
            }
            // $82:808F only hides an impact outside the extended draw window.
            Visibility = Inside(cameraX, cameraY, 96, 80, 448, 384) ? (byte)0x81 : (byte)0;
            return true;
        }

        // $82:F63E advances animation and integrates gravity even on hidden
        // updates. Only the draw turn calls $82:80B4 and checks for retirement.
        if (--Timer == 0) Timer = Sheet == 0x37 ? (byte)8 : (byte)2;
        Upward = unchecked((short)(Upward - Gravity));
        Origin += Velocity;
        if (((Variant ^ logicCounter) & 1) == 0) return true;
        if (!Inside(cameraX, cameraY, 32, 16, 320, 256)) return Retire();
        Visibility = 0x81;
        return true;
    }

    private bool Inside(int cameraX, int cameraY, int left, int top, int width, int height) =>
        unchecked((ushort)(Origin.X.Floor() - cameraX + left)) < width &&
        unchecked((ushort)(Origin.Y.Floor() - cameraY + top)) < height;

    private void InitializeDebris()
    {
        int index = Variant & 0x7F;
        Horizontal = LaunchX[index];
        Upward = LaunchY[index];
        Gravity = Accelerations[index];
        // The high bit selects the alternate graphics bank. The byte-sized
        // doubled index used for the velocity table discards that bit.
        bool alternate = (Variant & 0x80) != 0;
        Sheet = alternate ? (byte)0x49 : (byte)0x37;
        int pose = index % 3;
        Image = (byte)((alternate ? 4 : 1) + pose);
        Cursor = (ushort)((alternate ? 0xC2BF : 0xBEA5) + pose * 5);
        Timer = alternate ? (byte)2 : (byte)8;
        AnimationFlags = 0x80;
    }

    private byte impactFrame;

    // $AF:AE30. The terminal entry updates the cursor, image and countdown
    // before $82:F632 removes the effect, so it never gets a draw turn.
    private static readonly (ushort Address, byte[] Images, byte[] Delays)[] Impacts =
    [
        (0xAE40, [3, 4, 5, 6, 7, 31, 31], [6, 5, 5, 3, 3, 2, 2]),
        (0xAE57, [0, 1, 2], [5, 2, 2]),
        (0xAE62, [8, 9, 10, 11, 12, 13, 14, 8, 9, 10, 11, 12, 13, 14, 14],
            [3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3]),
        (0xAE91, [15, 16, 17, 18, 19, 20], [6, 6, 6, 6, 6, 6]),
        (0xAEA5, [21, 22, 23, 24, 25, 26, 26], [6, 6, 6, 6, 6, 6, 255]),
        (0xAEBC, [27, 28, 29, 30, 30], [2, 2, 2, 1, 2]),
        (0xAECD, [0, 0], [2, 2]),
        (0xAED5, [27, 28, 29, 30], [8, 8, 8, 8])
    ];

    private void SetImpactFrame(int frame)
    {
        var animation = Impacts[Variant];
        Cursor = (ushort)(animation.Address + frame * 3);
        Image = animation.Images[frame];
        Timer = animation.Delays[frame];
        AnimationFlags = frame == animation.Images.Length - 1 ? (byte)0x80 : (byte)0;
    }

    private bool Retire()
    {
        // $82:8398 clears the routine and visibility words, retaining motion.
        Alive = Initialized = false;
        AnimationFlags = Visibility = 0;
        return false;
    }
}
