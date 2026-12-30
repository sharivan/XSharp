namespace XSharp.Gameplay.X2;

/// <summary>
/// $05:8E18 and $8E25. Timing for an existing hop and its hidden attached
/// shield, after the body has integrated gravity. No landing, hit, broken
/// link or outstanding disk. Both handlers include their long trampolines.
/// </summary>
public readonly record struct X2DiskBoyHopWork(int BodyMasterCycles, int ShieldMasterCycles,
    X2Cx4SpriteRecord? Sprite)
{
    internal static int HiddenShieldMasterCycles => X2MainActorWorkPlanner.LongHandler(694);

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
            var floor = X2ActorFloorWork.Measure(x, y, 11, 18, right, y == previousY, false, floorState2F, readTile);
            if (floor.Landed) throw new NotSupportedException("Disk Boy needs a terrain response.");
            clocks += 156 + 62 + floor.IntrinsicMasterCycles;
        }

        // $06:D5D7 has separate combat and terrain dimensions.
        var body = new X2ContactBox(x, y, -1, 2, 9, 16, right);
        clocks += body.FlightMisses(wasVisible, player, weapons);

        // $8C94 tail-calls $D859. The hop script retains frame 4 while
        // airborne. $8EBA checks the shield's link and exits on owner +$37.
        bool outsideX = unchecked((ushort)(x - cameraX + 32)) >= 320;
        bool outsideY = unchecked((ushort)(y - cameraY + 16)) >= 256;
        clocks += 22 + 32 + (outsideX ? 294 : outsideY ? 458 : 842);
        return new(X2MainActorWorkPlanner.LongHandler(clocks), HiddenShieldMasterCycles,
            outsideX || outsideY ? null : new(0x7D, 4, (byte)(right ? 0x40 : 0), y));
    }
}
