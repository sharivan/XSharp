namespace XSharp.Gameplay.X2;

/// <summary>
/// $05:8E18 and $8E25. Timing for an existing hop and its hidden attached
/// shield, after the body has integrated gravity. No landing, hit, broken
/// link or outstanding disk. Both handlers include their long trampolines.
/// </summary>
public readonly record struct X2DiskBoyHopWork(int BodyMasterCycles, int ShieldMasterCycles,
    X2Cx4SpriteRecord? Sprite)
{
    /// <summary>
    /// Use the body's current 16.8 position and signed, upward velocity
    /// after motion. Supply the preceding draw bit, old camera, pre-terrain
    /// player and live $10D8 parts of the double shot. Trail readers belong
    /// to $0B48 and never participate in this contact pass.
    /// </summary>
    public static X2DiskBoyHopWork Measure(ushort x, int yRaw, short velocityY, bool right,
        bool wasVisible, byte floorState2F, ushort cameraX, ushort cameraY,
        X2PlayerDispatchState player, ReadOnlySpan<X2ArmFlightActor> weapons,
        Func<ushort, ushort, byte> readTile)
    {
        if ((uint)yRaw > 0xFFFFFF)
            throw new ArgumentOutOfRangeException(nameof(yRaw));
        if (velocityY is > (0x507 - 64) or < -0x600)
            throw new ArgumentOutOfRangeException(nameof(velocityY));
        ushort y = (ushort)(yRaw >> 8);
        ushort previousY = unchecked((ushort)((yRaw + velocityY) >> 8));
        if (unchecked((ushort)(x - cameraX + 64)) >= 384 ||
            unchecked((ushort)(previousY - cameraY + 64)) >= 352)
            throw new NotSupportedException("Disk Boy left the active window.");

        // $8C1F, $8C79 outer window, $8C83 action table, $D98D.
        int clocks = 76 + 474 + 258 + (velocityY < 0 ? 1064 : 1024);
        if (velocityY >= -64)
        {
            // $8E1E switches step on the first negative velocity. The
            // downward check starts on the following visit.
            clocks += velocityY < 0 ? 180 : 140;
        }
        else
        {
            clocks += 156 + Floor(x, y, y == previousY, right, floorState2F, readTile);
        }

        if (!wasVisible)
            clocks += 264 + 356; // $D752 and $D79A skip both lists.
        else
        {
            // $06:D5D7 has separate combat and terrain dimensions.
            var body = new X2ContactBox(x, y, -1, 2, 9, 16, right);
            var target = X2ContactBox.Player((ushort)(player.Motion.XRaw >> 8), (ushort)(player.Motion.YRaw >> 8),
                player.Descriptor20, player.Flags11);
            clocks += 510 + body.Miss(target) + 2186;
            foreach (var weapon in weapons)
            {
                if (weapon.Address is < 0x10D8 or >= 0x1318 || ((weapon.Address - 0x10D8) & 63) != 0 ||
                    !weapon.Submitted || weapon.Variant > 2)
                    throw new NotSupportedException("Expected active X2 arm weapon slots.");
                bool core = weapon.Variant == 0;
                // $06:BA4D and $06:BA51. Replace the empty-header
                // branch and test only the weapon's own integer center.
                clocks += 132 + body.Miss(new((ushort)(weapon.XRaw >> 8), (ushort)(weapon.YRaw >> 8),
                    core ? -2 : 0, 0, core ? 15 : 8, core ? 18 : 8, (weapon.Flags & 64) != 0));
            }
        }

        // $8C94 tail-calls $D859. The hop script retains frame 4 while
        // airborne. $8EBA checks the shield's link and exits on owner +$37.
        bool outsideX = unchecked((ushort)(x - cameraX + 32)) >= 320;
        bool outsideY = unchecked((ushort)(y - cameraY + 16)) >= 256;
        clocks += 62 + (outsideX ? 294 : outsideY ? 458 : 842);
        return new(X2MainActorWorkPlanner.LongHandler(clocks), X2MainActorWorkPlanner.LongHandler(694),
            outsideX || outsideY ? null : new(0x7D, 4, (byte)(right ? 0x40 : 0), y));
    }

    private static int Floor(ushort x, ushort y, bool sameY, bool right, byte floorState,
        Func<ushort, ushort, byte> readTile)
    {
        // $08:CD5E. No horizontal displacement. $CDE2 adds four
        // pixels of reach at +$2F = 0. Each probe mirrors +5 separately.
        int clocks = 62 + 526 + 252 + (sameY ? 190 : 114) + (floorState == 0 ? 530 : 548) + 64;
        ushort foot = unchecked((ushort)(y + 18 + (floorState == 0 ? 4 : 0)));
        for (int probe = 0; probe < 3; probe++)
        {
            int dx = probe == 0 ? 0 : probe == 1 ? -11 : 11;
            if ((readTile(unchecked((ushort)(x + dx)), foot) & 63) is not (0 or 0x0F or 0x10))
                throw new NotSupportedException("Disk Boy needs a terrain response.");
            clocks += (right ? 24 : 0) + 3238 + (probe == 0 ? 0 : probe == 1 ? 352 : 256);
            clocks += 254 + (probe == 2 ? 0 : 16);
        }
        return clocks;
    }
}
