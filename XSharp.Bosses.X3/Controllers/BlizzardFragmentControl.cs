using System;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>
/// X3 small effect $2B for Blizzard Buffalo's broken ice. Initialize on the
/// admitted slot's first dispatch, then advance once per subsequent dispatch.
/// </summary>
[XSharp.Serialization.Serializable]
public sealed class BlizzardFragmentControl
{
    public const int Count = 5;
    public const int SlotCount = 40;

    // Signed 8.8 speeds indexed by independent draws at $02:FD6F and $02:FD7C.
    private static readonly int[] HorizontalSpeeds = [-512, -256, 128, 384, -640, -384, 256, 512];
    private static readonly int[] UpwardSpeeds = [768, 1024, 1408, 640, 896, 1152, 1280, 512];

    public bool Active { get; private set; }
    public bool Visible { get; private set; }
    public bool FacingRight { get; private set; }
    public int SlotIndex { get; private set; }
    public int Group => 0x62;
    public int Script { get; private set; }
    public int Frame => Script + 10;
    public int Remaining { get; private set; }
    public int Age { get; private set; }
    public int Horizontal { get; private set; }
    public int Upward { get; private set; }
    public bool FallFlag { get; private set; }
    public Vector Origin => new(FixedSingle.FromRawValue(x256 << 8), FixedSingle.FromRawValue(y256 << 8));
    public Vector Velocity => new(FixedSingle.FromSubpixels(Horizontal), FixedSingle.FromSubpixels(-Upward));

    private int x256, y256;

    /// <summary>Request order at $08:9E3C. An unavailable slot skips only that request.</summary>
    public static int VariantAt(int index) => index switch
    {
        >= 0 and < 4 => 0x0F + index,
        4 => 0x0E,
        _ => throw new ArgumentOutOfRangeException(nameof(index))
    };

    /// <summary>
    /// Supply a zero-based small-effect slot and the host's shared X3 draw.
    /// The integer spawn position comes from the ice. A reused slot may retain
    /// its own coordinate fractions, supplied in previousSlotOrigin.
    /// </summary>
    public void Initialize(Vector origin, int variant, bool facingRight, int slotIndex, Func<byte> draw,
        Vector previousSlotOrigin = default)
    {
        if (variant is < 0x0E or > 0x12)
            throw new ArgumentOutOfRangeException(nameof(variant));
        if (slotIndex is < 0 or >= SlotCount)
            throw new ArgumentOutOfRangeException(nameof(slotIndex));
        ArgumentNullException.ThrowIfNull(draw);

        int horizontal = HorizontalSpeeds[(draw() & 0x0E) >> 1];
        int upward = UpwardSpeeds[(draw() & 0x0E) >> 1];
        x256 = (origin.X.Floor() << 8) | ((previousSlotOrigin.X.RawValue >> 8) & 255);
        y256 = (origin.Y.Floor() << 8) | ((previousSlotOrigin.Y.RawValue >> 8) & 255);
        FacingRight = facingRight;
        SlotIndex = slotIndex;
        Script = variant;
        Remaining = 255;
        Age = 0;
        Horizontal = horizontal;
        Upward = upward;
        Active = true;
        Visible = FallFlag = false;
    }

    public void Advance(Vector camera)
    {
        if (!Active) return;

        // $02:FD95 latches bit 6 from the incoming speed before the cull.
        if (Upward <= 0) FallFlag = true;
        Age = (Age + 1) & 255;
        Visible = false;
        int left = camera.X.Floor();
        int top = camera.Y.Floor();
        if (!InWindow(left, top, 64))
        {
            Active = false;
            return;
        }

        // $02:D6F8 applies gravity before $02:D78E integrates the position.
        Upward = unchecked((short)(Upward - 0x30));
        x256 = unchecked(x256 + Horizontal);
        y256 = unchecked(y256 - Upward);
        if (--Remaining == 0) Remaining = 255;

        // $02:FDE2 alternates submissions by slot parity. $02:D636 checks
        // the smaller display window only after movement.
        Visible = ((Age ^ SlotIndex) & 1) != 0 && InWindow(left, top, 32);
    }

    private bool InWindow(int left, int top, int margin) =>
        unchecked((ushort)((x256 >> 8) - left + margin)) < 256 + 2 * margin &&
        unchecked((ushort)((y256 >> 8) - top + margin)) < 224 + 2 * margin;
}
