using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

/// <summary>X2 USA command zero with ordinary four-entry-aligned HUD reservations.
/// The caller owns the 544-byte object table across consecutive commands.</summary>
internal static class X2SpriteProjection
{
    internal const int OamSize = 544;
    internal const int HudSlots = 16;

    internal static int Project(Span<byte> oam, ReadOnlySpan<byte> image, ushort cameraX, ushort cameraY,
        int reserved, ReadOnlySpan<X2Cx4SpriteRecord> records)
    {
        if (oam.Length != OamSize) throw new ArgumentException("Expected a 544-byte OAM table.", nameof(oam));
        if ((uint)reserved >= 128 || (reserved & 3) != 0)
            throw new ArgumentOutOfRangeException(nameof(reserved));
        if (records.Length > 64) throw new ArgumentOutOfRangeException(nameof(records));

        int cursor = reserved;
        foreach (var actor in records)
        {
            if (actor.X is not ushort x)
                throw new ArgumentException("A timing-only record cannot be projected.", nameof(records));
            // Both input words are sign extended before the CX4 subtraction.
            int originX = unchecked((short)x - (short)cameraX);
            int originY = unchecked((short)actor.Y - (short)cameraY);
            var parts = Cx4SpriteWork.ComponentData(image, actor.Group, actor.Frame);
            for (int i = 1; i < parts.Length; i += 4)
            {
                int flags = parts[i], side = (flags & 0x20) != 0 ? 16 : 8;
                int dx = unchecked((sbyte)parts[i + 1]), dy = unchecked((sbyte)parts[i + 2]);
                int left = originX + ((actor.Flags & 0x40) != 0 ? -dx - side : dx);
                int top = originY + ((actor.Flags & 0x80) != 0 ? -dy - side : dy);
                int offset = cursor * 4;
                // $00:73 writes X before $86 rejects a vertical miss. A
                // clipped last part can change an otherwise stale X byte.
                oam[offset] = unchecked((byte)left);
                if (top is < -15 or >= 224) continue;
                oam[offset + 1] = unchecked((byte)top);
                oam[offset + 2] = unchecked((byte)(parts[i + 3] + actor.TilePage));
                oam[offset + 3] = (byte)(((flags & 0xCE) | (actor.Flags & 0x3F)) ^ (actor.Flags & 0xC0));

                // $97..B9, $CF..D9. An unfinished group also replaces
                // its whole high byte, leaving unused bit pairs clear.
                int high = 512 + (cursor >> 2), shift = (cursor & 3) * 2;
                if (shift == 0) oam[high] = 0;
                int pair = ((left >> 8) & 1) | ((flags >> 4) & 2);
                oam[high] |= (byte)(pair << shift);
                if (++cursor == 128) return cursor - reserved;
            }
        }
        // $DA..EC hides the remaining slots without erasing their other fields.
        for (int i = cursor; i < 128; i++) oam[4 * i + 1] = 240;
        return cursor - reserved;
    }

    /// <summary>$00:D4BB with the optional $00:D5D1 weapon meter.
    /// The empty run writes a final partial segment even at exact multiples of eight.</summary>
    internal static void HealthMeter(Span<byte> oam, byte life, byte capacity, byte? selectedEnergy = null)
    {
        if (oam.Length != OamSize) throw new ArgumentException("Expected a 544-byte OAM table.", nameof(oam));
        if (capacity is 0 or > 32) throw new ArgumentOutOfRangeException(nameof(capacity));
        oam.Slice(512, HudSlots / 4).Fill(0xAA);
        var meters = oam[..(4 * HudSlots)];
        Meter(meters, 8, 0x34, 0x86, System.Math.Min(life & 127, capacity), capacity);
        // $00:D5E3 reuses the last hidden life entry as the weapon
        // icon. Nine entries remain at $601C, even for an empty weapon.
        if (selectedEnergy.HasValue)
            Meter(meters[28..], 24, 0x36, 0x28, System.Math.Min(selectedEnergy.Value & 63, 28), 28);
    }

    private static void Meter(Span<byte> oam, byte x, byte attributes, byte icon, int energy, int capacity)
    {
        for (int i = 0; i < oam.Length; i += 4)
        {
            oam[i] = x;
            oam[i + 1] = 224;
            oam[i + 2] = 0x80;
            oam[i + 3] = attributes;
        }
        oam[1] = 80;
        oam[2] = icon;
        int y = 80, slot = 1;
        for (int filled = energy; filled > 0; filled -= 8)
        {
            y -= 2 * System.Math.Min(filled, 8);
            oam[4 * slot++ + 1] = (byte)y;
        }
        for (int empty = capacity - energy; empty >= 0; empty -= 8)
        {
            y -= 2 * System.Math.Min(empty, 8);
            oam[4 * slot + 1] = (byte)y;
            oam[4 * slot++ + 2] = 0x82;
        }
        oam[4 * slot + 1] = (byte)(y - 16);
        oam[4 * slot + 2] = 0x84;
    }
}
