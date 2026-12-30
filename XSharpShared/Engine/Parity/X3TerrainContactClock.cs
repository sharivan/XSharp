using System;
using System.Buffers.Binary;

namespace XSharp.Engine.Parity;

internal readonly record struct X3TerrainContact(int CpuMasterCycles, ushort X, ushort Y, byte Flags);

/// <summary>
/// X3 USA $04:C0F7 through $04:C116. Both axes include the indexed
/// terrain lookups. Only compute the whole-pixel position, contact
/// mask and CPU work, leaving scratch and actor side effects untouched.
/// </summary>
internal static class X3TerrainContactClock
{
    private static ushort Word(ReadOnlySpan<byte> data, int offset) =>
        BinaryPrimitives.ReadUInt16LittleEndian(data[offset..]);

    public static X3TerrainContact Advance(ushort page, ReadOnlySpan<byte> actor, byte control,
        ReadOnlySpan<byte> bank06, Func<int, int, byte> material, Action<X3TerrainLookupClock>? observe = null)
    {
        if (actor.Length < 0x30 || page > 0x1FD0)
            throw new ArgumentException("Expected the first 48 bytes of a low WRAM actor.", nameof(actor));
        ushort x = Word(actor, 5), y = Word(actor, 8), pointer = Word(actor, 0x20);
        // Only the initial LDA $20 uses the caller's direct page.
        int clocks = (page & 255) == 0 ? 236 : 242;
        if (pointer == 0) return new(clocks, x, y, actor[0x2B]);
        if (pointer is < 0x8000 or > 0xFFF6 || bank06.Length != 0x8000)
            throw new ArgumentException("Expected a descriptor in the upper half of bank $06.", nameof(bank06));
        var box = bank06[(pointer - 0x8000 + 5)..];
        bool flipped = (actor[0x11] & 0x40) != 0;
        int cx = flipped ? -box[0] : box[0], cy = box[1];
        int width = box[2], height = box[3], inset = box[4];
        byte flags = 0;

        bool Solid(sbyte sx, sbyte sy)
        {
            var lookup = new X3TerrainLookupClock(false, true, sx, sy);
            clocks += lookup.CpuMasterCycles;
            observe?.Invoke(lookup);
            return material((x + sx) & 65535, (y + sy) & 65535) switch
            {
                0 => false,
                0x3B => true,
                _ => throw new NotSupportedException("The contact requires a different terrain handler.")
            };
        }

        // Replace the empty exit with setup through the first JSR.
        clocks += 130;
        int mirror = flipped ? 24 : 0;
        int dx = x - Word(actor, 0x22);
        if (dx == 0)
            clocks += 298;
        else
        {
            // $C1F0 tests the whole word, then BIT $00 selects a side
            // from the low byte. The response tests the offset itself.
            bool west = unchecked((sbyte)dx) < 0;
            clocks += 552 + mirror + (west ? 16 : 0);
            sbyte sx = unchecked((sbyte)(cx + (west ? -width : width)));
            for (int i = 0; i < 3; i++)
            {
                int corner = i == 0 ? 0 : i == 1 ? inset - height : height - inset;
                sbyte sy = unchecked((sbyte)(cy + corner));
                if (!Solid(sx, sy))
                {
                    clocks += (i == 2 ? 1018 : 1180) + (sx < 0 ? 10 : 0);
                    continue;
                }
                // $C316. The last probe falls through without BNE.
                clocks += (sx < 0 ? 1418 : 1494) + (control != 0 ? 190 : 0) - (i == 2 ? 22 : 0);
                x = unchecked((ushort)(x + (sx < 0 ? 16 : -1) - ((x + sx) & 15)));
                flags = (byte)(sx < 0 ? 2 : 1);
                break;
            }
        }

        // $C126 uses the sign of the 16-bit difference. Only equal
        // integer positions consult the native positive-up speed.
        int dy = unchecked((short)(y - Word(actor, 0x24)));
        int speed = unchecked((short)Word(actor, 0x1C));
        bool top = dy < 0 || (dy == 0 && speed > 0);
        int extension = actor[0x2F] != 0 ? 0 : control != 0 ? 6 : 4;
        sbyte edge = unchecked((sbyte)(cy + (top ? -height : height)));
        sbyte offset = unchecked((sbyte)(edge + (top ? 0 : extension)));
        clocks += mirror;
        if (top)
            clocks += 454 + (dy == 0 ? 66 : 0);
        else
            clocks += 644 + (dy != 0 ? 0 : speed == 0 ? 98 : 76)
                + (control != 0 ? 18 : 0) + (actor[0x2F] != 0 ? 18 : 0);

        for (int i = 0; i < 3; i++)
        {
            int corner = i == 0 ? 0 : i == 1 ? -width : width;
            // $C529 sign-extends the edge before adding lookahead.
            if (!top && edge < 0) clocks += 32;
            if (!Solid(unchecked((sbyte)(cx + corner)), offset))
            {
                // $C469 and $C5D3 clear the player's surface response.
                if (control != 0) clocks += 168;
                if (i != 2) clocks += mirror;
                if (top) clocks += i == 2 ? 1000 : 1100;
                else clocks += i == 0 ? 1632 : i == 1 ? 1568 : 1468;
                continue;
            }

            // $C481 and $C5EB. The player's floor response clears
            // the extra speed words. $C97C also tests bit seven.
            clocks += top ? 1290 : 2120 + (control != 0 ? 124 : 0) + (control >= 128 ? 58 : 0);
            if (i == 2) clocks -= 22;
            y = unchecked((ushort)(y + (top ? 16 : extension - 1) - ((y + offset) & 15)));
            flags |= (byte)(top ? 8 : 4);
            break;
        }
        return new(clocks, x, y, flags);
    }
}
