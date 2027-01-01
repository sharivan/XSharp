using System;

namespace XSharp.Engine.Parity;

internal readonly record struct X3ActorCollider(ushort X, ushort Y, byte Flags, ushort Descriptor)
{
    public ReadOnlySpan<byte> Read(ReadOnlySpan<byte> bank06)
    {
        if (bank06.Length != 0x8000 || Descriptor is < 0x8000 or > 0xFFFC)
            throw new NotSupportedException("Expected a four-byte X3 collider in bank $06.");
        return bank06.Slice(Descriptor - 0x8000, 4);
    }
}

internal readonly record struct X3PairResult(bool Hit, short? OverlapX, short? OverlapY);

/// <summary>X3 USA $04:CC5C. The first actor uses D, the second uses
/// the index register. Both origins have already been floored.</summary>
internal readonly record struct X3ActorPairClock(ushort Page, X3ActorCollider First, X3ActorCollider Second)
{
    public X3PairResult Advance(ReadOnlySpan<byte> bank06, out int clocks)
    {
        int penalty = (Page & 255) == 0 ? 0 : 6;
        if (First.Descriptor == 0 || Second.Descriptor == 0)
        {
            clocks = (First.Descriptor == 0 ? 172 : 240) + penalty;
            return default;
        }

        var first = First.Read(bank06);
        var second = Second.Read(bank06);
        int rx = (first[2] + second[2]) & 255;
        int ry = (first[3] + second[3]) & 255;
        clocks = 2170 + 5 * penalty;
        int dx = First.X + Offset(first[0], First.Flags, 64, ref clocks)
               - Second.X - Offset(second[0], Second.Flags, 64, ref clocks);
        bool crosses = Axis(dx, rx, ref clocks, out short x);
        // A horizontal miss leaves the vertical radius sum at $02.
        if (!crosses) return new(false, x, (short)ry);

        clocks += 832;
        int dy = First.Y + Offset(first[1], First.Flags, 128, ref clocks)
               - Second.Y - Offset(second[1], Second.Flags, 128, ref clocks);
        bool hit = Axis(dy, ry, ref clocks, out short y);
        return new(hit, x, y);
    }

    private static int Offset(byte value, byte flags, int bit, ref int clocks)
    {
        int signed = unchecked((sbyte)value);
        if (signed < 0) clocks += 18;
        if ((flags & bit) == 0) return signed;
        clocks += 32;
        return -signed;
    }

    private static bool Axis(int delta, int radius, ref int clocks, out short overlap)
    {
        int distance = unchecked((short)delta);
        if (distance < 0) clocks += 54;
        int depth = radius - System.Math.Abs(distance);
        overlap = (short)(distance < 0 ? depth + 1 : -(depth + 1));
        return depth >= 0;
    }
}

// Lethal feedback for Earth Commander, the rotor and Crablaster. The
// repeated comparison at $04:D784 belongs to X3ActorPairClock.
internal readonly record struct X3DefeatFeedbackClock(short Vx, bool Right, bool WeaponAtOrRight = false)
{
    public int Cycles(X3PairResult impact, int radiusX, int radiusY, bool raised = false)
    {
        if (impact is not { Hit: true, OverlapX: short x, OverlapY: short y } || x == 0 || y == 0)
            throw new ArgumentException("Expected a confirmed contact.", nameof(impact));
        // $04:CFA8 reads the retained horizontal speed. $04:D794 and
        // $D81A compare the penetration depths with the weapon radii.
        // Deeper contacts copy the weapon origin directly.
        // With zero speed $04:CFB6 compares integer origins, before
        // either hitbox offset. Equality follows the right-hand path.
        int recoil = Vx switch
        {
            < 0 => 256 + 200,
            > 0 => 192 + 200,
            _ => 176 + 306 + (WeaponAtOrRight ? 86 : 0)
        };
        int horizontal = System.Math.Abs((int)x) > radiusX ? 586 :
            512 + 612 - (Right ? 0 : 24) - (x > 0 ? 72 : 0);
        // Only the rotor's receiver has a negative vertical offset.
        int vertical = System.Math.Abs((int)y) > radiusY ? 114 + 220 :
            702 + 72 + (y < 0 ? 72 : 0) - (raised ? 16 : 0);
        return 668 + 244 + 154 + recoil + horizontal + vertical + 374;
    }
}

internal readonly record struct X3ReceiverWeapon(byte Family, byte Disabled, X3ActorCollider Collider);

/// <summary>$04:CB74 through the empty return or the jump to $CEDC.
/// Charge only visited weapon slots. Damage runs after this handoff.</summary>
internal readonly record struct X3ReceiverScanClock(ushort Page, byte Health, byte Disabled,
    byte Visible, byte Exclusion, X3ActorCollider Collider)
{
    public (byte Health, ushort Slot) Advance(ReadOnlySpan<byte> bank06, ReadOnlySpan<X3ReceiverWeapon?> shots,
        out int clocks, Action<ushort, X3PairResult>? observe = null)
    {
        int penalty = (Page & 255) == 0 ? 0 : 6;
        byte health = (byte)(Health & 127);
        clocks = 190 + 2 * penalty;
        if (health == 0) return (0, 0);
        clocks += 40 + penalty;
        if (Disabled != 0) return (health, 0);
        clocks += 40 + penalty;
        if (Visible == 0) return (health, 0);
        if (shots.Length != 9) throw new ArgumentException("Expected all nine X3 weapon slots.", nameof(shots));

        clocks += 12;
        for (int i = 0; i < shots.Length; i++)
        {
            if (shots[i] is not { } weapon)
            {
                clocks += 202;
                continue;
            }
            if (weapon.Disabled != 0)
            {
                clocks += 256;
                continue;
            }
            if (weapon.Family is 0x0C or 0x15)
            {
                clocks += weapon.Family == 0x0C ? 250 : 282;
                return (health, 0);
            }
            if (weapon.Family == 0x12)
            {
                if (Exclusion != 0)
                {
                    clocks += 366 + penalty;
                    continue;
                }
                clocks += penalty - 8;
            }

            ushort slot = (ushort)(0x10D8 + 64 * i);
            var pair = new X3ActorPairClock(Page, Collider, weapon.Collider);
            var result = pair.Advance(bank06, out int comparison);
            observe?.Invoke(slot, result);
            clocks += comparison + (result.Hit ? 296 : 474);
            if (result.Hit) return (health, slot);
        }
        return (health, 0);
    }
}
