namespace XSharp.Gameplay.X2;

/// <summary>Bank $06 contact geometry at the $08:D865 miss path.</summary>
internal readonly record struct X2ContactBox(ushort X, ushort Y, int OffsetX, int OffsetY,
    int HalfWidth, int HalfHeight, bool Right)
{
    internal static X2ContactBox Player(ushort x, ushort y, ushort descriptor, byte flags) =>
        descriptor switch
        {
            0xA153 => new(x, y, 0, -1, 6, 14, (flags & 64) != 0),
            0xB045 => new(x, y, 0, 5, 6, 8, (flags & 64) != 0),
            _ => throw new NotSupportedException("Expected an ordinary X2 player contact box.")
        };

    internal int FlightMisses(bool wasVisible, X2PlayerDispatchState player, ReadOnlySpan<X2ArmFlightActor> weapons)
    {
        if (!wasVisible)
            return 264 + 356; // $D752 and $D79A skip both lists.
        var target = Player((ushort)(player.Motion.XRaw >> 8), (ushort)(player.Motion.YRaw >> 8),
            player.Descriptor20, player.Flags11);
        int clocks = 510 + Miss(target) + 2186;
        foreach (var weapon in weapons)
        {
            if (weapon.Address is < 0x10D8 or >= 0x1318 || ((weapon.Address - 0x10D8) & 63) != 0 ||
                !weapon.Submitted || weapon.Variant > 2)
                throw new NotSupportedException("Expected active X2 arm weapon slots.");
            bool core = weapon.Variant == 0;
            // $06:BA4D and $06:BA51. Replace the empty-header
            // branch and test only the weapon's own integer center.
            clocks += 132 + Miss(new((ushort)(weapon.XRaw >> 8), (ushort)(weapon.YRaw >> 8),
                core ? -2 : 0, 0, core ? 15 : 8, core ? 18 : 8, (weapon.Flags & 64) != 0));
        }
        return clocks;
    }

    private int CenterX => X + (Right ? -OffsetX : OffsetX);

    internal int Miss(X2ContactBox other, bool horizontalOnly = false)
    {
        int dx = unchecked((short)(CenterX - other.CenterX));
        int clocks = 2200 + (Right ? 32 : 0) + (other.Right ? 32 : 0)
            + (OffsetX < 0 ? 18 : 0) + (other.OffsetX < 0 ? 18 : 0) + (dx < 0 ? 54 : 0);
        if (System.Math.Abs(dx) > HalfWidth + other.HalfWidth) return clocks;

        if (horizontalOnly)
            throw new NotSupportedException("This contact needs the vertical positions.");

        // $D911 falls through on equality. The two centers are
        // sign-extended before the facing adjustment on X only.
        int dy = unchecked((short)(Y + OffsetY - other.Y - other.OffsetY));
        if (System.Math.Abs(dy) <= HalfHeight + other.HalfHeight)
            throw new NotSupportedException("Contact requires an impact handler.");
        return clocks + 724 + (OffsetY < 0 ? 18 : 0) + (other.OffsetY < 0 ? 18 : 0) + (dy < 0 ? 54 : 0);
    }
}
