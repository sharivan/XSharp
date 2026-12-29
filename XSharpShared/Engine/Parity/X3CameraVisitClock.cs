using System;
using System.Buffers.Binary;

namespace XSharp.Engine.Parity;

internal readonly record struct X3CameraVisitWork(int Primary, int Secondary, X3CameraStripWork Strips)
{
    public int CpuMasterCycles => Primary + Secondary + Strips.CpuMasterCycles;
}

/// <summary>
/// X3 USA ordinary camera calls at $DFC6 and $E0C6, through each RTS.
/// The two dispatch costs exclude their strip builders. The caller owns
/// the intervening $DD27 call, the three JSRs and any transfer payload.
/// Counts use unaligned direct pages and slow memory access timings.
/// </summary>
internal static class X3CameraVisitClock
{
    private static int Word(ReadOnlySpan<byte> data, int offset) =>
        BinaryPrimitives.ReadUInt16LittleEndian(data[offset..]);
    private static void Put(Span<byte> data, int offset, int value) =>
        BinaryPrimitives.WriteUInt16LittleEndian(data[offset..], unchecked((ushort)value));
    private static int Signed(int value) => unchecked((short)value);
    private static int Wrap(int value) => unchecked((ushort)value);

    /// <summary>
    /// Sample before $DFC6, after the player and actor walkers. Publish the
    /// camera and clamp words. Queue content and stack scratch are omitted.
    /// </summary>
    internal static X3CameraVisitWork Advance(Span<byte> memory)
    {
        if (memory.Length != 8192)
            throw new ArgumentException("Expected X3 low WRAM.", nameof(memory));
        if (memory[0x1F2B] != 0)
            return new(0, 0, new(0, 0, []));

        // The page transition and the death callback can run additional
        // work. Do not publish either plane if the visit cannot be timed.
        Span<byte> lenses = stackalloc byte[128];
        memory.Slice(0x1E58, 128).CopyTo(lenses);
        var foreground = lenses[..64];
        var background = lenses[64..];
        int playerX = Word(memory, 0x9DD);
        int playerY = Word(memory, 0x9E0);
        int first = Primary(foreground, ref playerX, playerY, Word(memory, 0x9FA), Word(memory, 0x9FC),
            (memory[0x9FF] & 127) != 0);
        int second = Secondary(background, Word(foreground, 5), Word(foreground, 8), out bool releasePage);
        var strips = X3CameraStripClock.FromPlanes(foreground, background);
        lenses.CopyTo(memory[0x1E58..]);
        Put(memory, 0x9DD, playerX);
        Put(memory, 0xB5, Word(foreground, 5));
        Put(memory, 0xB7, Word(foreground, 8));
        Put(memory, 0xB9, Word(background, 5));
        Put(memory, 0xBB, Word(background, 8));
        if (releasePage)
            Put(memory, 0x1F3A, 0);
        return new(first, second, strips);
    }

    // $DFC6 and $E0C6 share the direct-page switch and indexed call
    // (204), strip gate (52 or 92), two word publications and pulls (262).
    private static int Dispatch(bool draw) => 204 + (draw ? 92 : 52) + 262;

    private static int Primary(Span<byte> plane, ref int x, int y, int oldX, int oldY, bool live)
    {
        int work = Dispatch(plane[0] != 0);
        switch (plane[1])
        {
            case 0: // $E004 also supplies the initial requested limits.
                SavePosition(plane);
                Put(plane, 0x18, Word(plane, 0x10));
                Put(plane, 0x16, Word(plane, 0x0E));
                Put(plane, 0x26, Word(plane, 0x14));
                Put(plane, 0x20, Word(plane, 0x12));
                Put(plane, 0x0A, 2);
                Put(plane, 0x0C, 8);
                plane[1] = 2;
                work += 6 * 76 + 2 * 62 + 46 + 42;
                break;
            case 2:
                SavePosition(plane);
                Put(plane, 0x1A, -Word(plane, 0x0C));
                work += 474; // save pair, negate speed, four calls, jump
                work += Track(plane, y, 8, 0x28);
                work += Track(plane, x, 5, 0x2C);
                work += Clamp(plane, ref x, y, live);
                break;
            case 4:
                work += 42;
                break;
            default:
                throw new NotSupportedException("Unknown primary camera mode.");
        }

        work += Offset(plane, 0) + Offset(plane, 1) + 46;
        work += AdvanceLimit(plane, 0x0E, 0x16, 5, 0x2C, x, oldX, false);
        work += AdvanceLimit(plane, 0x10, 0x18, 5, 0x2E, x, oldX, true);
        work += AdvanceLimit(plane, 0x12, 0x20, 8, 0x28, y, oldY, false);
        work += AdvanceLimit(plane, 0x14, 0x26, 8, 0x2A, y, oldY, true);
        return work + 42;
    }

    private static void SavePosition(Span<byte> plane)
    {
        Put(plane, 0x22, Word(plane, 5));
        Put(plane, 0x24, Word(plane, 8));
    }

    private static int Track(Span<byte> plane, int player, int axis, int target)
    {
        // $E088/$E0A7 test the near target first. Exact equality at
        // the far edge returns before testing its sign.
        int before = Word(plane, axis);
        int offset = player - before;
        int delta = Signed(offset - Word(plane, target));
        int work = 298;
        if (delta >= 0)
        {
            delta = Signed(offset - Word(plane, target + 2));
            work = delta == 0 ? 368 : delta < 0 ? 378 : 474;
            delta = System.Math.Max(0, delta);
        }

        // $E04A/$E069 reload a positive speed at equality. The negative
        // path only reloads if the signed delta is strictly smaller.
        int limit = Word(plane, delta < 0 ? 0x1A : 0x0C);
        bool capped = delta < 0 ? Signed(delta - limit) < 0 : Signed(delta - limit) >= 0;
        Put(plane, axis, before + (capped ? limit : delta));
        return work + (delta < 0 ? 304 : 298) + (capped ? 32 : 0);
    }

    private static int Clamp(Span<byte> plane, ref int x, int y, bool live)
    {
        // $E2A2 applies the right limit before the left, including
        // transient inverted horizontal limits during room transfers.
        int work = 42;
        int right = Word(plane, 0x10), left = Word(plane, 0x0E);
        if (Signed(right - Word(plane, 5)) < 0)
        {
            Put(plane, 5, right);
            work += 348;
            if (Signed(x + 8 - right - 256) >= 0)
            {
                x = Wrap(right + 248);
                work += 110;
            }
        }
        else work += 98;
        if (Signed(left - Word(plane, 5)) >= 0)
        {
            Put(plane, 5, left);
            work += 268;
            if (Signed(x - 8 - left) < 0)
            {
                x = Wrap(left + 8);
                work += 110;
            }
        }
        else work += 98;
        int bottom = Word(plane, 0x14), top = Word(plane, 0x12);
        if (Signed(bottom - Word(plane, 8)) < 0)
        {
            Put(plane, 8, bottom);
            work += 348;
            if (Signed(y - 32 - bottom - 224) >= 0)
            {
                if (live)
                    throw new NotSupportedException("Camera fall calls the player death service.");
                work += 80;
            }
        }
        else if (Signed(top - Word(plane, 8)) >= 0)
        {
            Put(plane, 8, top);
            work += 98 + 130;
        }
        else work += 98 + 98;
        return work;
    }

    private static int Offset(Span<byte> plane, int axis)
    {
        // The first counter ends the effect. The second toggles the
        // sign flag. A negative flag suppresses the offset completely.
        int mask = 1 << axis;
        if ((plane[0x30] & mask) == 0)
            return 84;
        int work = 124 + 22 + 44;
        if (--plane[0x31 + axis] == 0)
        {
            plane[0x30] &= (byte)~mask;
            return work + 22 + 16 + 44 + 22 + 42;
        }
        work += 16 + 44;
        if (--plane[0x38 + axis] == 0)
        {
            plane[0x3C + axis] ^= 0x80;
            plane[0x38 + axis] = plane[0x36 + axis];
            work += 16 + 136;
        }
        else work += 22;
        if (plane[0x3C + axis] >= 128)
            return work + 30 + 22 + 22 + 42;
        int position = axis == 0 ? 5 : 8;
        Put(plane, position, Word(plane, position) + plane[0x3A + axis]);
        return work + 30 + 16 + 30 + 32 + 32 + 22 + 38 + 40 + 38 + 42;
    }

    // $E379 reads requests after the clamp and offsets. Moving a
    // boundary away from the camera also considers the player's last
    // integer displacement. The vertical branches save the residual.
    private static int AdvanceLimit(Span<byte> plane, int current, int request, int axis, int follow,
        int player, int previous, bool maximum)
    {
        int desired = Word(plane, request);
        if (desired == Word(plane, current))
            return 98;
        int position = Word(plane, axis);
        int speed = (maximum ? -1 : 1) * Word(plane, 0x0A);
        int work = 130;
        int candidate;
        bool beyond;
        if ((Signed(desired - position) < 0) == maximum)
        {
            candidate = position + speed;
            beyond = (Signed(candidate - desired) < 0) == maximum;
            work += 16 + 128 + (beyond ? 76 : 22);
        }
        else
        {
            // The carry from the target subtraction enters ADC #2.
            int delta = Wrap(player - position);
            int target = Word(plane, follow);
            int residual = Wrap(delta - target + (delta >= target ? 3 : 2));
            work += 22 + 144 + (axis == 8 ? 40 : 0) + 48;
            if (residual < 4)
            {
                Put(plane, current, desired);
                return work + 22 + 38 + 38;
            }
            int motion = Signed(player - previous);
            bool retain = maximum ? motion >= 0 : motion < 0;
            candidate = position + (retain ? motion : 0) - speed;
            beyond = (Signed(candidate - desired) < 0) != maximum;
            work += 16 + 94 + (retain ? 22 : 40) + 142 + (beyond ? 54 : 22);
        }
        Put(plane, current, beyond ? desired : candidate);
        return work + 38;
    }

    private static int Secondary(Span<byte> plane, int x, int y, out bool releasePage)
    {
        releasePage = false;
        int work = Dispatch(plane[0] != 0);
        if (plane[0x12] == 0)
        {
            SavePosition(plane);
            work += 198;
        }
        else work += 52;
        int dx = Word(plane, 0x0A), dy = Word(plane, 0x0C);
        switch (plane[1])
        {
            case 0:
                plane[1] = 2;
                return work + 132;
            case 2:
                x = (x >> 1) + dx;
                y = (y >> 1) + dy;
                work += 2 * 232;
                break;
            case 4:
                x += dx;
                y += dy;
                work += 2 * 130 + 24;
                break;
            case 6:
                return work + Page(plane, out releasePage);
            case 0x0A:
                x = Word(plane, 5);
                y = Word(plane, 8);
                work += 24;
                break;
            case 0x0C:
                return work + 42;
            case 0x0E:
                x = (x >> 1) + dx;
                y += dy;
                work += 232 + 22 + 130 + 24;
                break;
            case 0x10:
                x += dx;
                y = (y >> 1) + dy;
                work += 130 + 232 + 24;
                break;
            case 0x12:
                x = Word(plane, 0x0E);
                y = Word(plane, 0x10);
                work += 180 + 76 + (x != Word(plane, 0x22) ? 22 :
                    16 + 76 + (y != Word(plane, 0x24) ? 22 : 16));
                break;
            case 0x14:
                x = (x >> 1) + dx;
                y = 256;
                work += 24 + 40 + 232 + 24;
                break;
            default:
                throw new NotSupportedException("Expected ordinary background scrolling without forced rows.");
        }
        return work + Approach(plane, 5, 0x22, x) + Approach(plane, 8, 0x24, y) + 42;
    }

    private static int Page(Span<byte> plane, out bool release)
    {
        release = false;
        if (plane[2] == 0)
        {
            Put(plane, 0x1C, Word(plane, 8));
            Put(plane, 8, Word(plane, 8) + 256);
            plane[2] = 2;
            return 76 + 240;
        }
        if (plane[2] != 2)
            throw new NotSupportedException("Unknown background page phase.");
        Put(plane, 8, Word(plane, 8) - 16);
        release = Word(plane, 8) == Word(plane, 0x1C);
        if (release)
        {
            plane[1] = plane[3];
            // $E216/$E218 are word clears despite the byte request.
            Put(plane, 2, 0);
        }
        return 76 + 216 + (release ? 132 : 0);
    }

    // $E118 can skip a page for a large gap. Only negative short
    // corrections fall through without a branch over the opposite path.
    private static int Approach(Span<byte> plane, int axis, int prior, int goal)
    {
        int from = Word(plane, prior);
        int delta = Signed(goal - from);
        int magnitude = System.Math.Abs(delta);
        int work = delta < 0 ? 196 : 152;
        if (magnitude >= 16)
        {
            int sign = delta < 0 ? -1 : 1;
            bool page = magnitude >= 264;
            goal = page ? goal - sign * 256 : from + sign * 16;
            work += -6 + 24 + (page ? 16 : 22) + 114 + (page || delta >= 0 ? 22 : 0);
        }
        Put(plane, axis, goal);
        return work;
    }
}
