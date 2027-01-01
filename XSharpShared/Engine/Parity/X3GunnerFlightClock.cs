using System;
using XSharp.Enemies.Common.Native;

namespace XSharp.Engine.Parity;

/// <summary>
/// X3 USA $04:F62B, reinforced straight missile. Both collision services
/// miss. The movement, window, terrain, scan, pair and tick have their
/// own clocks. Smoke allocation precedes the late effect pass.
/// </summary>
internal readonly record struct X3GunnerFlightClock(int Age, bool Right, short Vx, short Vy, bool Steered)
{
    internal int Measure(ushort x, ushort y, ushort targetX, ushort targetY, int? puff)
    {
        if (Age is < 1 or >= 48 || (Age % 5 == 0) != puff.HasValue || puff is < 0 or >= 40)
            throw new NotSupportedException("Unpriced missile lifetime or exhaust allocation.");

        int clocks = 154 + 62 + 108 + 370 + 428 + 182 + 146;
        if (Age >= 10)
        {
            // $04:D308 shares the 32-way selector. Its index carries
            // both signs, the axis swap and the number of additions.
            int index = NativeAim32.Select(x, y, targetX, targetY, static i => (byte)i);
            bool left = (index & 32) != 0, down = (index & 16) != 0;
            int steps = index & 7;
            clocks += 1606 - 220 + (left ? 130 : 0) + (down ? 130 : 0) + ((index & 8) != 0 ? 222 : 0);
            // Fourth addition falls through to PLD without a last CMP.
            clocks += 240 * steps - (steps == 4 ? 92 : 0);

            // $04:F6FD rejects the two vertical axes before the sign
            // checks. A horizontal heading proposes a zero Y velocity.
            if ((index & 15) == 0) clocks += down ? 70 : 38;
            else if (left != (Vx < 0)) clocks += 258;
            else if (!Steered) clocks += 468;
            else clocks += (down && (index & 15) != 8) != (Vy < 0) ? 448 : 580;
        }
        // $04:F732 searches from slot zero. Right-facing exhaust
        // passes both INY instructions at $F7A1.
        if (puff is int slot) clocks += 2740 + 174 * slot + (Right ? 22 : 0);
        return clocks;
    }
}
