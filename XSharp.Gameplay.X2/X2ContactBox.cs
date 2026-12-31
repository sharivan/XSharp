namespace XSharp.Gameplay.X2;

/// <summary>Bank $06 contact geometry at the $08:D865 miss path.</summary>
internal readonly record struct X2ContactBox(ushort X, ushort Y, int OffsetX, int OffsetY,
    int HalfWidth, int HalfHeight, bool Right)
{
    internal static X2ContactBox Player(ushort x, ushort y, ushort descriptor, byte flags) =>
        descriptor switch
        {
            0xA153 => new(x, y, 0, -1, 6, 14, (flags & 64) != 0),
            0xB045 => new(x, y, 0, 5, 6, 8, (flags & 64) != 0),
            _ => throw new NotSupportedException("Expected an ordinary X2 player contact box.")
        };

    internal int FlightMisses(bool wasVisible, X2PlayerDispatchState player, ReadOnlySpan<X2ArmFlightActor> weapons)
    {
        return PlayerMiss(wasVisible, player) + WeaponScan(wasVisible, weapons, out _);
    }

    internal int PlayerMiss(bool wasVisible, X2PlayerDispatchState player)
    {
        if (!wasVisible) return 264;
        // $08:D761 tests $0A62 before dispatching the player contact box.
        if (player.DamageGate8A != 0) return 414;
        var target = Player((ushort)(player.Motion.XRaw >> 8), (ushort)(player.Motion.YRaw >> 8),
            player.Descriptor20, player.Flags11);
        return 510 + Miss(target);
    }

    // $08:D79A searches the live weapon headers in physical address order.
    // On depletion $08:DB28 leaves a first charged shot live for later actors.
    internal int WeaponScan(bool wasVisible, ReadOnlySpan<X2ArmFlightActor> weapons,
        out bool depleted, byte receiverHealth = 0)
    {
        depleted = false;
        if (!wasVisible) return 356;
        int clocks = 2186;
        int prior = -1;
        foreach (var weapon in weapons)
        {
            int slot = (weapon.Address - 0x10D8) >> 6;
            if ((uint)slot >= 9 || ((weapon.Address - 0x10D8) & 63) != 0 || weapon.Variant > 2)
                throw new NotSupportedException("Expected active X2 arm weapon slots.");
            ushort x = (ushort)(weapon.XRaw >> 8), y = (ushort)(weapon.YRaw >> 8);
            bool right = (weapon.Flags & 64) != 0;
            if (weapon.Group == 0x26 && weapon.Variant == 0)
            {
                // $06:BA39. The last invisible visit is still present.
                clocks += weapon.InhibitContact ? 54 : 132 + Miss(new(x, y, 0, 4, 20, 20, right));
                continue;
            }
            bool satellite = weapon.Group == 0x54 && weapon.Variant != 0;
            if (weapon.Group == 0x54)
            {
                // $08:D7AC reads the occupied word and +$30, not the drawing
                // queue. A draining satellite can still hit the support.
                if (weapon.Released) continue;
                if (weapon.InhibitContact)
                {
                    clocks += 54;
                    continue;
                }
                if (!satellite)
                {
                    clocks += 132 + Miss(new(x, y, -2, 0, 15, 18, right));
                    continue;
                }
            }
            if ((!satellite && (weapon.Group != 0x9E || weapon.Variant != 0)) || slot <= prior)
                throw new NotSupportedException("Expected ordered X2 charged arm shots.");
            prior = slot;
            X2ContactBox projectile;
            if (satellite)
                projectile = new(x, y, 0, 0, 8, 8, right); // $06:BA51
            else
            {
                // D7B6 checks +$30 on creation and retirement.
                if (weapon.PrimaryHitbox is not { } box)
                {
                    clocks += 54;
                    continue;
                }
                // $06:B688/B68C. Use the same descriptor as the damage check.
                int offset = unchecked((short)(box.Center.X.Floor() - x));
                projectile = new(x, y, right ? -offset : offset, 0,
                    box.Width.Floor() / 2, box.Height.Floor() / 2, right);
            }
            int work = Probe(projectile, false, out bool intersects);
            if (!intersects)
            {
                clocks += 132 + work;
                continue;
            }
            // $06:F4BF. Type 02 takes ten damage from id $1D.
            int damage = satellite ? 10 : 8;
            if (receiverHealth == 0 || receiverHealth > damage || Right || OffsetX != 0 || !((OffsetY, HalfWidth, HalfHeight)
                is (-34, 6, 15) or (0, 5, 16)))
                throw new NotSupportedException("Contact requires another impact handler.");
            depleted = true;
            // $08:E191 repeats the same intersection. The half-overlap
            // calculation only runs on axes extending beyond the receiver.
            int dx = unchecked((short)(CenterX - projectile.CenterX));
            int dy = unchecked((short)(Y + OffsetY - y));
            // DA9B distinguishes exact depletion from overkill. DB40
            // uses projectile speed, falling back to raw X on a zero vx.
            int recoil = 1914 + (receiverHealth == damage ? 16 : 0) + (weapon.VelocityX switch
            {
                < 0 => 64,
                > 0 => 0,
                _ => x < X ? 90 : 176
            });
            int horizontal = System.Math.Abs(dx) <= HalfWidth ? 480 : dx < 0 ? 922 : 994;
            int vertical = System.Math.Abs(dy) <= HalfHeight ? 262 :
                702 + (dy < 0 ? 0 : 72) - (OffsetY < 0 ? 16 : 0);
            return clocks - 2186 + 202 * slot + 2 * work + recoil + 168 + horizontal + vertical + 446;
        }
        return clocks;
    }

    private int CenterX => X + (Right ? -OffsetX : OffsetX);

    internal int Miss(X2ContactBox other, bool horizontalOnly = false)
    {
        int clocks = Probe(other, horizontalOnly, out bool intersects);
        if (intersects) throw new NotSupportedException("Contact requires an impact handler.");
        return clocks;
    }

    internal int Probe(X2ContactBox other, bool horizontalOnly, out bool intersects)
    {
        intersects = false;
        int dx = unchecked((short)(CenterX - other.CenterX));
        int clocks = 2200 + (Right ? 32 : 0) + (other.Right ? 32 : 0)
            + (OffsetX < 0 ? 18 : 0) + (other.OffsetX < 0 ? 18 : 0) + (dx < 0 ? 54 : 0);
        if (System.Math.Abs(dx) > HalfWidth + other.HalfWidth) return clocks;

        if (horizontalOnly)
            throw new NotSupportedException("This contact needs the vertical positions.");

        // $D911 falls through on equality. The two centers are
        // sign-extended before the facing adjustment on X only.
        int dy = unchecked((short)(Y + OffsetY - other.Y - other.OffsetY));
        intersects = System.Math.Abs(dy) <= HalfHeight + other.HalfHeight;
        return clocks + 724 + (OffsetY < 0 ? 18 : 0) + (other.OffsetY < 0 ? 18 : 0) + (dy < 0 ? 54 : 0);
    }
}
