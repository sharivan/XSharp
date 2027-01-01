using System;
using System.Buffers.Binary;

namespace XSharp.Engine.Parity;

internal readonly record struct X3CrablasterGraphics(byte Texture, byte Flags);
internal readonly record struct X3CrablasterSpark(ushort Page, byte Active, ushort X, ushort Y, byte Family,
    byte Type, byte Flags, byte Priority, byte Group, byte Texture, byte Receiver, byte Selector);
internal readonly record struct X3CrablasterImpact(ushort X, ushort Y, byte Routine);
internal readonly record struct X3CrablasterVisit(int CpuMasterCycles, byte Occupied, byte Queue,
    X3CrablasterSpark? First, X3CrablasterSpark? Second, X3CrablasterImpact? Impact);

/// <summary>$07:B68F through the initial volleys. The window, tick,
/// receiver scan and final pair have their own independent clocks.</summary>
internal readonly record struct X3CrablasterClock(ushort Page, ushort PlayerX, byte Shots, byte Queue)
{
    // The script installation at $B967 is a separate display service.
    internal static int Setup(bool right) => right ? 2438 : 2454;

    internal static int FrostImpact(bool right) => 1564 + 1924 + (right ? 24 : 0);

    internal static int? ImpactInset(X3ActorCollider weapon, X3PairResult? overlap, ReadOnlySpan<byte> bank06) =>
        weapon.Descriptor == 0xB9F4 &&
        overlap is { Hit: true, OverlapX: short dx, OverlapY: short dy } &&
        dx < 0 && -dx <= bank06[0x39F6] && System.Math.Abs((int)dy) > bank06[0x39F7] ? -dx >> 1 : null;

    public X3CrablasterVisit Advance(Span<byte> body, X3CrablasterGraphics? graphics, X3AnimationTick? tick,
        X3ActorCollider? frost, X3PairResult? overlap, ReadOnlySpan<byte> bank06, ReadOnlySpan<byte> bank3F)
    {
        if (Page is < 0x0D18 or >= 0x10D8 || (Page - 0x0D18) % 64 != 0 ||
            body.Length != 64 || body[10] != 17 || bank06.Length != 0x8000 || (Queue & 0xE1) != 0)
            throw new ArgumentException("Expected an X3 Crablaster and a word queue cursor.");
        int clocks;
        byte occupied = Shots, queue = Queue;
        X3CrablasterSpark? first = null, second = null;
        X3CrablasterImpact? impact = null;
        X3AnimationTick frame;

        if (body[1] == 0)
        {
            if (graphics is not { } source || tick.HasValue || frost.HasValue || overlap.HasValue)
                throw new NotSupportedException("Unexpected services during Crablaster setup.");
            // $02:E15C selects row $11. $02:E13F tests the sign of the
            // wrapping subtraction before folding in the placement flags.
            var row = bank06.Slice(0x62DE, 5);
            bool right = ((PlayerX - Word(body, 5)) & 0x8000) == 0;
            clocks = Setup(right);
            body[1] = 2;
            body[2] = 4;
            body[17] = (byte)((source.Flags & 0xBF) | (right ? 64 : 0));
            body[16] = (byte)(body[17] | (body[11] & 128));
            body[18] = 6;
            body[22] = row[0];
            body[24] = source.Texture;
            body.Slice(26, 6).Clear();
            BinaryPrimitives.WriteUInt16LittleEndian(body[32..], 0xBDC3);
            row[2..].CopyTo(body[38..]);
            body[47] = body[48] = body[49] = body[53] = 0;
            body[55] = 48;
            body.Slice(56, 4).Clear();
            frame = X3AnimationStart.Install(Page, row[0], 0, bank3F, ref clocks);
        }
        else
        {
            if (body[1] != 2 || body[2] != 4 || body[39] != 12 || body[55] is 0 or > 48 ||
                body[56] > 1 || body[58] != 0 || body[59] != 0 || graphics.HasValue ||
                tick is not { } current || current.Page != Page)
                throw new NotSupportedException("Expected an intact, visible Crablaster volley.");
            frame = current;
            body[17] |= body[16];
            body[14] = 0x81;
            clocks = 228 + 108 + 330; // entry, visible branch, action through scan
            if (--body[55] == 0)
            {
                if (body[56] == 0)
                {
                    // Both allocation attempts precede the hit check. Each
                    // failed scan still visits all eight words in the pool.
                    clocks += FirstVolley;
                    body[55] = 48;
                    first = Fire(body, 0, bank06, ref occupied, ref queue, ref clocks);
                    second = Fire(body, 1, bank06, ref occupied, ref queue, ref clocks);
                    body[56] = 1;
                }
                else
                {
                    clocks += 106;
                    body[2] = body[56] = 0;
                }
            }

            if (frost is { } weapon)
            {
                // $04:D7D8, $D87F. The impact lies halfway into the
                // receiver's left edge, at the projectile's integer Y.
                if (ImpactInset(weapon, overlap, bank06) is not int inset)
                    throw new NotSupportedException("Unexpected Frost Shield impact.");
                int x = Word(body, 5) - bank06[0x3DC5] + inset;
                impact = new(unchecked((ushort)x), weapon.Y, 6);
                body[39] = 128;
                body[1] = 4;
                body[2] = 0;
                clocks += FrostImpact((body[17] & 64) != 0);
            }
            else
            {
                if (overlap.HasValue)
                    throw new NotSupportedException("Missing Frost Shield collider.");
                clocks += 434 + 190; // player comparison and return
            }
        }

        body[15] = frame.Flags;
        body[19] = frame.Timer;
        BinaryPrimitives.WriteUInt16LittleEndian(body[20..], frame.Pointer);
        body[23] = frame.Pose;
        return new(clocks, occupied, queue, first, second, impact);
    }

    // $07:B951 and $07:B9AA each start at the first slot. The
    // common body includes the full scan for either failed allocation.
    internal const int FirstVolley = 3666;

    internal static int ReserveSpark(bool ceiling, ref byte occupied, ref int clocks)
    {
        int i = 0;
        while (i < 8 && (occupied & (1 << i)) != 0) i++;
        if (i == 8) return -1;
        occupied |= (byte)(1 << i);
        clocks += 162 + 174 * i + (ceiling ? 46 : 0);
        return i;
    }

    private static X3CrablasterSpark? Fire(ReadOnlySpan<byte> body, int side, ReadOnlySpan<byte> bank06,
        ref byte occupied, ref byte queue, ref int clocks)
    {
        bool ceiling = (body[16] & 128) != 0;
        int i = ReserveSpark(ceiling, ref occupied, ref clocks);
        if (i < 0) return null;
        queue = (byte)((queue + 2) & 30);
        int selector = side + (ceiling ? 2 : 0);
        int offset = 0x3DCD + 4 * selector;
        ushort x = unchecked((ushort)(Word(body, 5) + Word(bank06, offset)));
        ushort y = unchecked((ushort)(Word(body, 8) + Word(bank06, offset + 2)));
        return new((ushort)(0x1318 + i * 64), 1, x, y, 9, 0, body[16], 6, body[22], body[24], 3, (byte)selector);
    }

    private static ushort Word(ReadOnlySpan<byte> bytes, int offset) =>
        BinaryPrimitives.ReadUInt16LittleEndian(bytes[offset..]);
}
