using System;
using System.Buffers.Binary;
using System.Numerics;

namespace XSharp.Engine.Parity;

internal readonly record struct X3BreakSlot(ushort Page, byte[] Data);
internal readonly record struct X3CrablasterBreakVisit(int CpuMasterCycles, ushort Seed, ulong Effects,
    ushort Items, byte Queue, ushort Command, byte? EventFlag);

/// <summary>US X3 $07:B7CB, including the Catfish row-seven recovery roll.</summary>
internal readonly record struct X3CrablasterBreakClock(ushort Page, ushort PlayerX, byte StageState, byte Queue,
    ulong Effects, ushort Items)
{
    // The caller already knows the position of a successful allocation.
    // Each first-free search visits every preceding occupied slot.
    internal static int ClaimCycles(int index, bool explosion) => (explosion ? 2026 : 2414) + 174 * index;

    private static int Pan(ushort x, ushort player) => unchecked((short)(x - player)) >> 1;

    // All work outside the five short-effect searches. A successful
    // row-seven reward also tells the live sweep which branch won.
    internal static int OutsideClaims(ushort x, ushort player, bool small, int reward, bool linked)
    {
        int pan = Pan(x, player);
        int position = pan < -127 ? 58 : pan is < 0 or >= 127 ? 18 : 0;
        int roll = 154 + (small ? 1638 : 1742);
        int search = reward == 16 ? 2344 : 174 * reward;
        int release = (linked ? 516 : 368) + 86;
        return 324 + 3 * 16 + position + roll + search + release;
    }

    public X3CrablasterBreakVisit Advance(Span<byte> body, ushort seed, ReadOnlySpan<X3BreakSlot> slots,
        ReadOnlySpan<byte> bank06)
    {
        if (Page is < 0x0D18 or >= 0x10D8 || (Page - 0x0D18) % 64 != 0 ||
            body.Length != 64 || body[10] != 17 || body[1] != 4 || body[2] != 0 ||
            bank06.Length != 0x8000 || bank06[0x3C26 + StageState] != 1 || (Queue & 0xE1) != 0 ||
            Effects >> 40 != 0)
            throw new ArgumentException("Expected a Crablaster entering the Catfish destruction branch.");

        ulong effects = Effects;
        ushort items = Items;
        int next = 0;
        // The entry and four immediate selectors precede four calls to
        // $02:D96D. Each orientation draw precedes the search for a slot.
        int clocks = 0;
        body[17] |= body[16];
        for (int i = 0; i < 4; ++i)
        {
            byte selector = bank06[0x269F + 4 * body[10] + i];
            if (selector >= 128)
                throw new NotSupportedException("Expected a direct fragment selector.");
            seed = SnesRandom.NextSeed(seed);
            int index = BitOperations.TrailingZeroCount(~effects);
            if (index == 40)
            {
                clocks += 8482;
                continue;
            }
            clocks += ClaimCycles(index, false);
            effects |= 1UL << index;
            var piece = Claim(body, slots, ref next, 0x1818 + 32 * index, 32);
            piece[10] = 0x2B;
            piece[11] = selector;
            piece[17] = (byte)((seed & 0xC0) ^ body[17]);
            piece[18] = body[18];
            piece[22] = body[22];
            piece[24] = body[24];
        }

        // $04:D6E0 queues the positional command even if $02:D859 fails.
        ushort x = BinaryPrimitives.ReadUInt16LittleEndian(body[5..]);
        int pan = Pan(x, PlayerX);
        ushort command = unchecked((ushort)((System.Math.Clamp(pan, -127, 127) << 8) | 0x23));
        int explosion = BitOperations.TrailingZeroCount(~effects);
        if (explosion == 40)
            clocks += 8456;
        else
        {
            clocks += ClaimCycles(explosion, true);
            effects |= 1UL << explosion;
            var effect = Claim(body, slots, ref next, 0x1818 + 32 * explosion, 32);
            effect[10] = 2;
            effect[11] = 5;
            effect[22] = 8;
            effect[24] = 0;
        }

        // $04:D5E5 walks row seven at $06:B473. Only the two health
        // buckets are populated. The roll still occurs with a full pool.
        seed = SnesRandom.NextSeed(seed);
        int row = 0x3473 + 7 * 8;
        if (bank06[row] != 0 || bank06[row + 1] + bank06[row + 2] != 256)
            throw new NotSupportedException("Expected the two Catfish recovery buckets.");
        bool small = (seed & 255) < bank06[row + 1];
        int reward = BitOperations.TrailingZeroCount(~(uint)items);
        if (reward != 16)
        {
            items |= (ushort)(1 << reward);
            var item = Claim(body, slots, ref next, 0x1518 + 48 * reward, 48);
            item[10] = 2;
            item[11] = small ? (byte)2 : (byte)0;
        }
        if (next != slots.Length)
            throw new ArgumentException("Unexpected extra allocation.");

        // $02:D917 retires an event-backed enemy and clears the link target.
        bool linked = BinaryPrimitives.ReadUInt16LittleEndian(body[12..]) != 0;
        clocks += OutsideClaims(x, PlayerX, small, reward, linked);
        body[..4].Clear();
        body.Slice(14, 2).Clear();
        return new(clocks, seed, effects, items, (byte)((Queue + 2) & 30), command, linked ? (byte)0 : null);
    }

    private static Span<byte> Claim(ReadOnlySpan<byte> body, ReadOnlySpan<X3BreakSlot> slots,
        ref int next, int address, int size)
    {
        if (next >= slots.Length || slots[next].Page != address || slots[next].Data.Length != size)
            throw new ArgumentException("Missing the first available pool record.");
        Span<byte> slot = slots[next++].Data;
        if (slot[0] != 0 || slot[1] != 0)
            throw new ArgumentException("An occupied record cannot be allocated.");
        slot[0] = 1;
        body.Slice(5, 2).CopyTo(slot[5..]);
        body.Slice(8, 2).CopyTo(slot[8..]);
        return slot;
    }
}
