using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

public readonly record struct X2SupportedHealthWork(int HandlerMasterCycles,
    X2SupportedHealthPickup State, X2Cx4SpriteRecord Sprite, bool Queued = true, bool Retired = false,
    uint? SubTanks = null, byte? Command = null, byte? SecondCommand = null);

/// <summary>
/// X2 USA item $02, parameter $80, supported floor or collection. One
/// permanent small health pickup, with a downward stored velocity and
/// clear $28 and $2F. The handler for $F5D6 includes its trampoline.
/// The host supplies a living, collectible player and non-full priority list.
/// </summary>
[Serializable]
public readonly record struct X2SupportedHealthPickup(ushort X, ushort Y, byte Flags11, byte Remaining,
    byte AnimationFlags, byte FrameFlags, ushort ScriptAddress, byte CollectionDelay = 0, bool ReleasePending = false)
{
    /// <summary>
    /// Old camera, player just after $08:9428, collision bytes in whole
    /// pixels, and the animation script bank. The item does not move or
    /// upload tiles on this path. Supply $1FB6..1FB9 as a little-endian
    /// word only at full health to enable the subtank collection path.
    /// Use the returned state until retirement. A queued sprite is
    /// independent of the commands written to the CPU sound queue.
    /// </summary>
    public X2SupportedHealthWork Visit(ReadOnlySpan<byte> bank2F, ushort cameraX, ushort cameraY,
        ushort playerX, ushort playerY, byte playerFlags11, ushort playerDescriptor20,
        Func<ushort, ushort, byte> readTile, uint? fullHealthTanks = null)
    {
        ArgumentNullException.ThrowIfNull(readTile);
        if (bank2F.Length != 0x8000)
            throw new ArgumentException("Supply the complete X2 script bank.", nameof(bank2F));
        if (ReleasePending || CollectionDelay != 0)
            return FinishCollection(cameraX, cameraY);
        // $D813 and $D859. A visible pickup satisfies both rectangles.
        if (unchecked((ushort) (X - cameraX + 32)) >= 320 || unchecked((ushort) (Y - cameraY + 16)) >= 256)
            throw new NotSupportedException("An offscreen X2 pickup needs another draw or retirement path.");
        if (playerDescriptor20 is not (0xA153 or 0xB045))
            throw new NotSupportedException("Expected an ordinary X2 player contact box.");
        // $D386 calls $CD5E with $1F2E clear. Equal old and new pixels
        // skip horizontal probes. $06:E278 has a six-pixel half-height.
        // The first floor probe adds four reach pixels, then $D242 subtracts
        // the one-based tile row. Reject corrections and non-flat handlers.
        ushort floor = unchecked((ushort) (Y + 10));
        int tile = readTile(X, floor) & 63;
        if ((floor & 15) != 3 || tile is not (0x13 or >= 0x33 and <= 0x36 or >= 0x3B and <= 0x3D))
            throw new NotSupportedException("Expected a stationary X2 pickup on a supported floor.");

        // $D42A, $D476, $D534 and $D3ED, including lifetime and descriptor.
        int clocks = 1284 + 268;
        // $D386 and $CD5E..CD7D, $CE4C, $CD8D, $D14E, $D242 and $D5A9.
        clocks += 292 + 526 + 252 + 806 + 3512 + 514 + 96;
        if ((Flags11 & 0x40) != 0) clocks += 24;
        clocks += 842; // $D859, visible in priority list $E9.
        clocks += Contact(playerX, playerY, playerFlags11, playerDescriptor20, out bool hit);
        if (hit)
        {
            if (fullHealthTanks is not uint tanks)
                throw new NotSupportedException("X2 health recovery requires full health and the live subtank state.");
            return Collect(clocks, tanks);
        }
        var animation = X2ActorAnimationWork.Advance(new(Remaining, AnimationFlags, FrameFlags, ScriptAddress),
            bank2F, ref clocks);
        var state = this with { Remaining = animation.Remaining, AnimationFlags = animation.Flags,
            FrameFlags = animation.FrameFlags, ScriptAddress = animation.ScriptAddress };
        return new(X2MainActorWorkPlanner.LongHandler(clocks), state,
            new(0x12, (byte) (state.FrameFlags & 127), (byte) (Flags11 & 0xC0), Y));
    }

    private int Contact(ushort playerX, ushort playerY, byte playerFlags11, ushort descriptor, out bool hit)
    {
        hit = false;
        // $01:D40B and $08:D865. Both X centers are zero. BIT on each
        // facing flag and the signed absolute-value paths still cost time.
        int clocks = 324 + 882 + 1224 + 174;
        if ((playerFlags11 & 0x40) == 0) clocks -= 32;
        if ((Flags11 & 0x40) != 0) clocks += 32;
        int dx = unchecked((short) (X - playerX));
        if (dx >= 0) clocks -= 54;
        if (System.Math.Abs(dx) > 12)
            return clocks + 6; // $D911 taken, no Y probe.

        // $A153 is centered at -1 with radius 14, $B045 at +5 with
        // radius 8. The item's Y center is zero and its radius is 6.
        bool dash = descriptor == 0xB045;
        int dy = unchecked((short) (Y - playerY - (dash ? 5 : -1)));
        hit = System.Math.Abs(dy) <= (dash ? 14 : 20);
        return clocks + 802 - (dash ? 18 : 0) - (dy >= 0 ? 54 : 0) - (hit ? 6 : 0); // $D422
    }

    // $00:8549..8567 with 8-bit indices. This is queue work only.
    private const int Enqueue = 466;

    private X2SupportedHealthWork Collect(int clocks, uint tanks)
    {
        // $D57E falls through and skips $D588's JSL/RTS. The sprite
        // registration at $D576 already happened. Its frame stays put.
        clocks += -6 - 104 + 98 + 76 + 190; // $D580, $D58D, $D59A through $D5AC.
        var sprite = new X2Cx4SpriteRecord(0x12, (byte) (FrameFlags & 127), (byte) (Flags11 & 0xC0), Y);
        for (int shift = 0; shift < 32; shift += 8)
        {
            int value = (byte) (tanks >> shift);
            if (value is < 0x80 or >= 0x8E)
            {
                clocks += (value < 0x80 ? 54 : 86) + 52; // $D5DC..D5E1, loop taken.
                continue;
            }
            clocks += 292 + Enqueue; // $D5AD..D5C6, first unit and $16.
            value++;
            if (value != 0x8E)
            {
                // The low seven bits of the small pickup's +0B are zero.
                clocks += 132;
                value++;
            }
            tanks = (tanks & ~(0xFFu << shift)) | ((uint) value << shift);
            if (value == 0x8E)
            {
                clocks += 6 + 100 + Enqueue + 88; // $D5E6 queues $17, then $D5E1.
                return new(X2MainActorWorkPlanner.LongHandler(clocks), this with { ReleasePending = true },
                    sprite, SubTanks: tanks, Command: 0x16, SecondCommand: 0x17);
            }
            clocks += 134; // $D5D3 enters +2/+3 = 6/6 and sets +26 to four.
            return new(X2MainActorWorkPlanner.LongHandler(clocks), this with { CollectionDelay = 4 },
                sprite, SubTanks: tanks, Command: 0x16);
        }
        clocks += -6 + 88; // The fourth $D5DF falls through to $D5E1.
        return new(X2MainActorWorkPlanner.LongHandler(clocks), this with { ReleasePending = true },
            sprite, SubTanks: tanks);
    }

    private X2SupportedHealthWork FinishCollection(ushort cameraX, ushort cameraY)
    {
        if (CollectionDelay > 4 || (ReleasePending && CollectionDelay != 0))
            throw new NotSupportedException("Unexpected X2 small health release state.");
        // $D42A and $D3ED always run. $D691 calls $DB5C directly, so
        // the placement link remains occupied after the actor is gone.
        int clocks = 182 + 268;
        if (!ReleasePending)
        {
            if (unchecked((ushort) (X - cameraX + 64)) >= 384 || unchecked((ushort) (Y - cameraY + 64)) >= 352)
                throw new NotSupportedException("An X2 pickup left the camera before completing collection.");
            clocks += 160 + 412 + 76; // $D476, $D813 and $D58D.
            if (CollectionDelay > 1)
                return new(X2MainActorWorkPlanner.LongHandler(clocks + 108),
                    this with { CollectionDelay = (byte) (CollectionDelay - 1) }, default, Queued: false);
            clocks += 160 + Enqueue; // $D684..D690.
        }
        clocks += 104 + 184; // $D691 and $00:DB5C.
        return new(X2MainActorWorkPlanner.LongHandler(clocks), default, default, Queued: false,
            Retired: true, Command: ReleasePending ? null : (byte) 0x16);
    }
}
