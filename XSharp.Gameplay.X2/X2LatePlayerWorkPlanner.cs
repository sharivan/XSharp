using XSharp.Engine.Collision;

namespace XSharp.Gameplay.X2;

/// <summary>
/// Predicted integer position and contact byte at $00:CF1E. A null
/// Contacts2B means the routine did not write the old contact byte.
/// </summary>
public readonly record struct X2LatePlayerWork(int IntrinsicMasterCycles, ushort X, ushort Y, byte? Contacts2B);

/// <summary>
/// X2 USA, $00:CF1A JSL through the return to $CF1E with $1F2E = $80.
/// Counts intrinsic CPU master clocks. Supply integer positions from
/// +22/+24 and +05/+08, the signed +1C word (positive is up), and the
/// other player fields as they stand after the first player call.
/// The tile reader takes world pixels and returns the collision byte.
/// This optional timing calculation does not mutate player or stage state.
/// </summary>
public static class X2LatePlayerWorkPlanner
{
    // Both $06:A153 and $06:B045 use (0,-1), half extents (6,17)
    // and an eight-pixel inset in the collision shape at +5..+9.
    private const int HalfWidth = 6, CenterY = -1, HalfHeight = 17, Inset = 8;

    // $CEA8..CEB4 with the temporary position override at $14 clear.
    private const int ReturnPosition = 24 + 22 + 42;

    public static X2LatePlayerWork Measure(ushort previousX, ushort previousY, ushort x, ushort y,
        short velocityY, byte flags11, byte floorState2F, byte skip64, ushort descriptor20,
        Func<ushort, ushort, byte> readTile)
    {
        // $08:C314 selects D = $09D8. The two direct-page reads of +64
        // and +20 each pay the unaligned-page penalty until $CD6B.
        int clocks = 62 + 30 + 22 + 24 + 14 + 22 + 30 + 36 + 44;
        if (skip64 != 0)
            return new(clocks + 22, x, y, null);

        // BNE falls through to JSL $CD5E. Include $CD7B PLD, PLP, RTL.
        clocks += 16 + 62 + 22 + 30 + 22 + 38 + 36 + 28 + 44;
        if (descriptor20 == 0)
            return new(clocks + 22, x, y, null);
        if (descriptor20 is not (0xA153 or 0xB045))
            throw new NotSupportedException("Unreviewed X2 player terrain descriptor.");
        ArgumentNullException.ThrowIfNull(readTile);

        // $CD64..CD7B clears the contacts and calls both axes. BIT +11
        // selects either BVC taken, or EOR and INC on the center offset.
        clocks += 16 + 290;
        int facing = (flags11 & 0x40) != 0 ? 16 + 14 : 6;
        byte contacts = 0;
        clocks += Horizontal(previousX, ref x, y, facing, readTile, ref contacts,
            HalfWidth, CenterY, HalfHeight - Inset, player: true);
        clocks += Vertical(previousY, x, ref y, velocityY, floorState2F, facing, readTile, ref contacts);
        return new(clocks, x, y, contacts);
    }

    // $08:CE4C uses terrain bytes +6..+9 of the current actor's descriptor.
    internal static int Horizontal(ushort previousX, ref ushort x, ushort y, int facing,
        Func<ushort, ushort, byte> readTile, ref byte contacts, int halfWidth, int centerY,
        int edgeY, bool player)
    {
        // $CE4C..CE57 compares the integer words. BIT $00 at $CE65 then
        // tests bit 7 of the displacement, independently of facing.
        int clocks = 182 + 64; // Entry and $CEA5 REP, RTS.
        if (x == previousX)
            return clocks + 6;

        bool left = ((x - previousX) & 0x80) != 0;
        int dx = left ? -halfWidth : halfWidth;
        ushort sampleX = unchecked((ushort) (x + dx));
        clocks += 122 + facing + (left ? 40 + 74 : 46 + 52);
        for (int probe = 0; probe < 3; probe++)
        {
            // $CE73, $CE7F, $CE93. Center first, then inset top and bottom.
            int dy = centerY + (probe == 0 ? 0 : probe == 1 ? -edgeY : edgeY);
            clocks += (probe == 0 ? 144 : 256) + 410 + Lookup(dx, dy);
            int tile = readTile(sampleX, unchecked((ushort) (y + dy))) & 0x3F;
            if (tile is 0x11 or 0x3E or 0x3F)
                throw new NotSupportedException("X2 mud and spike side handlers require additional state.");

            // $CEFD table. $CF7D uses the one-based local column at $0C.
            bool hit = tile >= 0x33;
            if (hit)
            {
                // $CF9F skips the +$A7 word clear when $1F2E is zero.
                clocks += 156 + (left ? 6 : 92) + (player ? 346 : 270);
                int column = (sampleX & 15) + 1;
                x = unchecked((ushort) (x + (left ? 17 - column : -column)));
                contacts |= (byte) (left ? 2 : 1);
            }
            else
                clocks += 16 + 42; // $D351

            // $CECF..CEF4 sets or clears the directional bit. Only the
            // first two probes have a caller-side early-out branch.
            clocks += 100 + (left ? 32 : 22) + 28 + (hit ? 16 : 22) + 180 + ReturnPosition;
            if (probe != 2)
                clocks += hit ? 22 : 16;
            if (hit)
                break;
        }
        return clocks;
    }

    // $01:8E98 uses $08:CD5E with $06:B69C while a crystal forms.
    // X and Y are stationary before the probes. $1F2E is clear.
    internal static X2LatePlayerWork CrystalFloor(ushort x, ushort y, bool right,
        Func<ushort, ushort, byte> readTile)
    {
        byte contacts = 0;
        int clocks = 372 + 298 + 108; // Entry, equal-X path and return.
        clocks += Vertical(y, x, ref y, 0, 0, right ? 30 : 6, readTile, ref contacts, objectRadius: 16, objectBottom: 21);
        return new(clocks, x, y, contacts);
    }

    // $01:98DF/$01:9973 probe a stationary or extending $06:B790 hook
    // before applying its owner's displacement. Only +$2D sees side tiles.
    internal static X2LatePlayerWork StrikeTip(ushort previousX, ushort x, ushort y, bool right,
        Func<ushort, ushort, byte> readTile, out byte side, bool charged = false)
    {
        byte contacts = 0, material = 0;
        int facing = right ? 30 : 6;
        int clocks = 372 + 46 + 108;
        // $06:BA17 uses a mirrored four-pixel displacement and
        // radius eight. $06:B790 centers the ordinary seven-pixel tip.
        clocks += Horizontal(previousX, ref x, y, facing, (a, b) => material = readTile(a, b),
            ref contacts, charged ? 12 : 7, 0, 5, player: false);
        side = material;
        clocks += Vertical(y, x, ref y, 0, 0, facing, readTile, ref contacts, objectRadius: charged ? 8 : 7, objectBottom: 8, objectCenterX: charged ? (right ? 4 : -4) : 0);
        return new(clocks, x, y, contacts);
    }

    // $06:C491 has center (1,-3), half extents (9,19) and an
    // eight-pixel inset. The mirrored center leaves eight pixels
    // to the leading edge for both pursuit directions.
    internal static X2LatePlayerWork Garakuta(ushort previousX, ushort previousY, ushort x, ushort y,
        short velocity, bool right, Func<ushort, ushort, byte> readTile)
    {
        byte contacts = 0;
        int facing = right ? 30 : 6;
        int clocks = 372 + 46 + 108;
        clocks += Horizontal(previousX, ref x, y, facing, readTile, ref contacts, 8, -3, 11, player: false);
        clocks += Vertical(previousY, x, ref y, velocity, 0, facing, readTile, ref contacts,
            objectRadius: 9, objectBottom: 16, objectCenterX: right ? -1 : 1);
        return new(clocks, x, y, contacts);
    }

    private static int Vertical(ushort previousY, ushort x, ref ushort y, short velocityY, byte floorState,
        int facing, Func<ushort, ushort, byte> readTile, ref byte contacts, int objectRadius = 0, int objectBottom = 0,
        int objectCenterX = 0)
    {
        bool actor = objectRadius != 0;
        // $CD8D compares integer positions. Equal pixels use the sign
        // of +1C instead, including the stationary $CD7E check of $14.
        bool floor;
        int clocks;
        if (y != previousY)
        {
            floor = ((y - previousY) & 0x8000) == 0;
            clocks = 76 + 16 + (floor ? 22 : 16);
        }
        else
        {
            floor = velocityY <= 0;
            clocks = 76 + 22 + (velocityY == 0 ? 60 + 54 : 54 + (floor ? 16 + 22 : 22));
        }

        // $CDE2..CDF9 uses six extra pixels for a player with +2F clear.
        // $CD95 takes the opposite edge without adding any reach.
        int reach = floor && floorState == 0 ? (actor ? 4 : 6) : 0;
        int dy = actor ? objectBottom + reach : CenterY + (floor ? HalfHeight + reach : -HalfHeight);
        int radius = actor ? objectRadius : HalfWidth;
        if (actor) clocks -= 18; // $CDEA bypasses LDY #$0006.
        clocks += floor ? 118 + (reach == 0 ? 70 : 52) + 296 : 264;
        ushort sampleY = unchecked((ushort) (y + dy));
        for (int probe = 0; probe < 3; probe++)
        {
            int dx = objectCenterX + (probe == 0 ? 0 : probe == 1 ? -radius : radius);
            // The left floor probe also clears bit 7 of $08 at $CE17.
            clocks += facing + (probe == 0 ? 76 : (floor && probe == 1 ? 186 : 122) + 128);
            clocks += Lookup(dx, dy);
            ushort sampleX = unchecked((ushort)(x + dx));
            byte material = readTile(sampleX, sampleY);
            int tile = material & 63;
            if (actor && tile is not (0 or 0x0F or 0x10 or 0x13 or >= 0x33 and <= 0x36 or >= 0x3B and <= 0x3D))
                throw new NotSupportedException("The X2 weapon expects a dry, flat contact area.");
            int correction = 0;
            bool under = floor && tile is 0x39 or 0x3A;
            if (under)
            {
                // $D432 looks one cell above the slope support. Only
                // a center probe reaches $D4C3 and forces $0E to $80.
                if (material != tile)
                    throw new NotSupportedException("The X2 slope support requires surface drift.");
                material = readTile(sampleX, unchecked((ushort)(sampleY - 16)));
                tile = material & 63;
                if (tile is < 1 or > 12)
                    throw new NotSupportedException("Expected a slope above an X2 support map.");
                if (probe == 0)
                {
                    clocks += 3958;
                    correction = -16;
                }
            }
            (int handler, bool hit) result;
            if (floor && tile is >= 1 and <= 12)
            {
                if (material != tile)
                    throw new NotSupportedException("X2 slope drift needs the stored speed and a second side pass.");
                if (under && probe != 0)
                {
                    // $D4CD keeps the upper material and snaps to the
                    // lower cell edge. The left lookup extends signed X.
                    result = (3680 + (dx < 0 ? 32 : 0), true);
                }
                else
                {
                    result = FloorSlope(tile, probe == 0, sampleX & 15, sampleY & 15, under, out int height);
                    correction += height;
                }
            }
            else
                result = VerticalHandler(floor, tile);
            var (handler, hit) = result;

            // $D14E..D1A9 or $D00E..D043, including JSR (table,X).
            // Ground contact also runs $D5A9 with the negative player flag.
            clocks += handler + ReturnPosition;
            // $D22A skips both dry-air constants on an actor. $D242
            // and $D5A9 skip the player adjustment and the two STZs.
            if (actor) clocks -= hit ? 32 + 58 : 168;
            clocks += floor
                ? 212 + 508 + 234 + (hit ? 274 + 154 : 22 + 120)
                : 486 + (hit ? 228 : 22 + 120);
            if (probe != 2)
                clocks += hit ? 22 : 16;
            if (hit)
            {
                int row = (sampleY & 15) + 1;
                y = unchecked((ushort) (y + (floor ? reach - row + correction : 17 - row)));
                contacts |= (byte) (floor ? 4 : 8);
                break;
            }
        }
        return clocks + 64; // REP, RTS at $CE49 or $CDDF.
    }

    // $08:D26A..D350 and $D454..D4D0. Center and side visits use
    // separate entry paths. A side slope never supplies floor contact.
    // Include the local return but leave $CEA8 to the common caller.
    private static (int Clocks, bool Hit) FloorSlope(int kind, bool center,
        int column, int row, bool fromBelow, out int height)
    {
        if (!SnesSlopeSurface.TryGetHeight((CollisionData)kind, column, out height))
            throw new ArgumentOutOfRangeException(nameof(kind));
        bool hit = center && (fromBelow || row >= height);
        (int contact, int miss, int side) = kind switch
        {
            1 => (754, 284, 122),
            2 => (784, 314, 122),
            3 => (688, 236, 104),
            4 => (636, 206, 104),
            5 or 6 or 7 => (844, 368, 190),
            8 => (822, 346, 168),
            9 or 10 or 11 => (774, 344, 190),
            12 => (752, 322, 168),
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };
        return (hit ? contact : center ? miss : side, hit);
    }

    private static (int Clocks, bool Hit) VerticalHandler(bool floor, int tile) => (floor, tile) switch
    {
        // $D1AA and $D044 dispatch on the low six collision bits.
        (_, 0 or 0x0F or 0x10) => (280, false), // $D22A / $D0C4
        (_, 0x0D or 0x0E) => (344, false), // $D4EB / $D0F1
        (true, 0x13 or >= 0x33 and <= 0x36 or >= 0x3B and <= 0x3D) => (546, true), // $D242
        (false, >= 0x33 and <= 0x3D) => (294, true), // $D0DC
        (false, 0x11) => (98, false), // $D10F
        (false, >= 1 and <= 0x0C or 0x13) or (_, 0x12 or >= 0x14 and <= 0x32) => (58, false), // $D351
        _ => throw new NotSupportedException("Unreviewed X2 vertical terrain handler.")
    };

    private static int Lookup(int dx, int dy)
    {
        // $CB6F with X16 and D=0. Prologue, coordinate setup, the
        // $CC3C layout lookup and $CBB2..CBCC including JSR and RTS.
        // Each negative byte replaces a taken BPL with BPL and DEC dp.
        const int extend = 16 + 38 - 22;
        return 126 + 686 + 910 + 474 + (dx < 0 ? extend : 0) + (dy < 0 ? extend : 0);
    }
}
