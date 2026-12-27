using System.Buffers.Binary;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

public readonly record struct X2SupportedHealthWork(int HandlerMasterCycles,
    X2SupportedHealthPickup State, X2Cx4SpriteRecord Sprite);

/// <summary>
/// X2 USA item $02, parameter $80, routine $02/$04/$01. One supported
/// permanent small health pickup, with a downward stored velocity and
/// clear $28 and $2F. The handler for $F5D6 includes its trampoline.
/// The host supplies a living, collectible player and non-full priority list.
/// </summary>
[Serializable]
public readonly record struct X2SupportedHealthPickup(ushort X, ushort Y, byte Flags11, byte Remaining,
    byte AnimationFlags, byte FrameFlags, ushort ScriptAddress)
{
    /// <summary>
    /// Old camera, player just after $08:9428, collision bytes in whole
    /// pixels, and the animation script bank. The item does not move or
    /// upload tiles on this path. Use the returned state for the next visit.
    /// </summary>
    public X2SupportedHealthWork Visit(ReadOnlySpan<byte> bank2F, ushort cameraX, ushort cameraY,
        ushort playerX, ushort playerY, byte playerFlags11, ushort playerDescriptor20,
        Func<ushort, ushort, byte> readTile)
    {
        ArgumentNullException.ThrowIfNull(readTile);
        if (bank2F.Length != 0x8000)
            throw new ArgumentException("Supply the complete X2 script bank.", nameof(bank2F));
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
        clocks += Miss(playerX, playerY, playerFlags11, playerDescriptor20);
        var state = Advance(bank2F, ref clocks);
        return new(X2MainActorWorkPlanner.LongHandler(clocks), state,
            new(0x12, (byte) (state.FrameFlags & 127), (byte) (Flags11 & 0xC0), Y));
    }

    private int Miss(ushort playerX, ushort playerY, byte playerFlags11, ushort descriptor)
    {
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
        if (System.Math.Abs(dy) <= (dash ? 14 : 20))
            throw new NotSupportedException("The X2 item entered its collection path.");
        return clocks + 802 - (dash ? 18 : 0) - (dy >= 0 ? 54 : 0);
    }

    private X2SupportedHealthPickup Advance(ReadOnlySpan<byte> bank, ref int clocks)
    {
        // $08:C673. A negative script flag adds the signed jump stored
        // immediately after the three-byte entry to that word's address.
        int offset = ScriptAddress - 0x8000;
        if (offset < 0 || offset + 3 > bank.Length || Remaining == 0 || Remaining > bank[offset] ||
            AnimationFlags != bank[offset + 1] || FrameFlags != (bank[offset + 2] | 0x80))
            throw new InvalidDataException("Inconsistent X2 pickup animation.");
        if (Remaining > 1)
        {
            clocks += 232;
            return this with { Remaining = (byte) (Remaining - 1) };
        }
        offset += 3;
        clocks += 806;
        if ((AnimationFlags & 128) != 0)
        {
            if (offset + 2 > bank.Length)
                throw new InvalidDataException("Missing X2 pickup animation jump.");
            offset += BinaryPrimitives.ReadInt16LittleEndian(bank[offset..]);
            clocks += 108;
        }
        if (offset < 0 || offset + 3 > bank.Length || bank[offset] == 0)
            throw new InvalidDataException("Invalid X2 pickup animation target.");
        int low = offset & 255;
        clocks += low == 255 ? 12 : low == 254 ? 6 : 0;
        return this with { Remaining = bank[offset], AnimationFlags = bank[offset + 1],
            FrameFlags = (byte) (bank[offset + 2] | 0x80), ScriptAddress = (ushort) (offset + 0x8000) };
    }
}
