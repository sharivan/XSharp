namespace XSharp.Gameplay.X2;

/// <summary>
/// $05:8E18..8E52. Hop and landing with an attached, hidden shield.
/// Covers motion and contact misses. Both handlers include the long
/// trampolines. The landing animation precedes the next attack choice.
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
        var work = Move(x, yRaw, velocityY, right, wasVisible, floorState2F, cameraX, cameraY,
            player, weapons, readTile, out var landing);
        if (landing.HasValue) throw new NotSupportedException("Disk Boy needs a terrain response.");
        return work;
    }

    // $8E18..8E43. Probe once, then charge either the miss or the snap
    // and cue. The low byte of the integrated position survives both.
    internal static X2DiskBoyHopWork Move(ushort x, int yRaw, short velocityY, bool right,
        bool wasVisible, byte floorState2F, ushort cameraX, ushort cameraY,
        X2PlayerDispatchState player, ReadOnlySpan<X2ArmFlightActor> weapons,
        Func<ushort, ushort, byte> readTile, out (ushort Y, X2PlayerAnimationState Pose)? landing,
        ReadOnlySpan<byte> bank2F = default)
    {
        landing = null;
        int clocks = Integrate(x, yRaw, velocityY, cameraX, cameraY, out ushort y, out ushort previousY);
        if (velocityY >= -64)
        {
            // $8E1E switches step on the first negative velocity. The
            // downward check starts on the following visit.
            clocks += velocityY < 0 ? 180 : 140;
        }
        else
        {
            var floor = X2ActorFloorWork.Measure(x, y, 11, 18, right, y == previousY, false, floorState2F, readTile);
            clocks += 62 + floor.IntrinsicMasterCycles;
            if (floor.Landed)
            {
                // $8E2D..8E33, cue, $8E39..8E3B and $8E3F..8C8C.
                clocks += 78 + X2MainActorWorkPlanner.PositionedCue(x, (ushort)(player.Motion.XRaw >> 8)) + 78 + 134;
                var pose = X2ActorAnimationWork.Set(bank2F, 0x7D, 2, ref clocks);
                landing = (floor.Y, pose);
                var work = SubmitLanding(x, floor.Y, right, wasVisible, cameraX, cameraY, player, weapons, clocks, pose);
                return new(work.HandlerMasterCycles, HiddenShieldMasterCycles, work.Sprite);
            }
            clocks += 156;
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
            outsideX || outsideY ? null : new(0x7D, 4, (byte)(right ? 0x40 : 0), y) { X = x });
    }

    // $8E25..8E43. Read Y after motion and before snapping to the floor.
    // The caller retains the low byte and queues sound 9 on this visit only.
    internal static X2DiskBoyGuardWork Land(ushort x, int yRaw, short velocityY, bool right,
        bool wasVisible, byte floorState2F, ushort cameraX, ushort cameraY,
        X2PlayerDispatchState player, ReadOnlySpan<X2ArmFlightActor> weapons,
        Func<ushort, ushort, byte> readTile, ReadOnlySpan<byte> bank2F, out ushort floorY)
    {
        if (velocityY >= -64)
            throw new ArgumentOutOfRangeException(nameof(velocityY));
        var work = Move(x, yRaw, velocityY, right, wasVisible, floorState2F, cameraX, cameraY,
            player, weapons, readTile, out var landing, bank2F);
        if (landing is not { } ground)
            throw new NotSupportedException("Expected a landing during the descending step.");
        floorY = ground.Y;
        return new(work.BodyMasterCycles, ground.Pose, work.Sprite);
    }

    // $8E44..8E52. The final marker enters the intact shield wait
    // through $8C83. There is no new proximity check or random draw.
    internal static X2DiskBoyGuardWork Recover(ushort x, ushort y, bool right, bool wasVisible,
        ushort cameraX, ushort cameraY, X2PlayerDispatchState player,
        ReadOnlySpan<X2ArmFlightActor> weapons, X2PlayerAnimationState previous, ReadOnlySpan<byte> bank2F)
    {
        RequireActive(x, y, cameraX, cameraY);
        int clocks = 0;
        var pose = X2ActorAnimationWork.Advance(previous, bank2F, ref clocks);
        if ((pose.Flags & 128) != 0)
        {
            // The guard handler still decrements the newly loaded timer.
            // $8C83..$8E44, $8E48..$8C83, $8D4F and the return to $8D65.
            clocks += X2DiskBoyGuardWork.WaitingClocks + 92 + 76 + 62 + 216 + 176 + 92;
            pose = X2ActorAnimationWork.Set(bank2F, 0x7D, 8, ref clocks);
        }
        else
            clocks += 76 + 474 + 258 + 62 + 30 + 22 + 42 + 30 + 16;
        return SubmitLanding(x, y, right, wasVisible, cameraX, cameraY, player, weapons, clocks, pose);
    }

    private static X2DiskBoyGuardWork SubmitLanding(ushort x, ushort y, bool right, bool wasVisible,
        ushort cameraX, ushort cameraY, X2PlayerDispatchState player, ReadOnlySpan<X2ArmFlightActor> weapons,
        int clocks, X2PlayerAnimationState pose)
    {
        var body = new X2ContactBox(x, y, -1, 2, 9, 16, right);
        clocks += body.FlightMisses(wasVisible, player, weapons) + 22;
        return X2DiskBoyGuardWork.Submit(clocks, pose, x, y, right, cameraX, cameraY);
    }

    private static int Integrate(ushort x, int yRaw, short velocityY, ushort cameraX, ushort cameraY,
        out ushort y, out ushort previousY)
    {
        if ((uint)yRaw > 0xFFFFFF)
            throw new ArgumentOutOfRangeException(nameof(yRaw));
        if (velocityY is > (0x507 - 64) or < -0x600)
            throw new ArgumentOutOfRangeException(nameof(velocityY));
        y = (ushort)(yRaw >> 8);
        previousY = unchecked((ushort)((yRaw + velocityY) >> 8));
        RequireActive(x, previousY, cameraX, cameraY);
        // $8C1F, $8C79 outer window, $8C83 action table, $D98D.
        return 76 + 474 + 258 + (velocityY < 0 ? 1064 : 1024);
    }

    // $05:8C79 checks the old integer origin before motion. $8EBA
    // observes mode 04 via $8FD8 even if the shield was hidden.
    internal static X2DiskBoyHopWork? BeginRetirement(ushort x, ushort y, ushort cameraX, ushort cameraY)
    {
        bool outsideX = unchecked((ushort)(x - cameraX + 64)) >= 384;
        if (!outsideX && unchecked((ushort)(y - cameraY + 64)) < 352)
            return null;
        int body = 76 + (outsideX ? 326 : 474) + 22 + 112;
        int shield = 76 + 384 + 22 + 90;
        return new(X2MainActorWorkPlanner.LongHandler(body), X2MainActorWorkPlanner.LongHandler(shield), null);
    }

    // $05:8E53 releases the placement through $00:DB4B. The shield
    // enters $00:DB5C directly from $05:8FB6 and only clears its slot.
    internal static X2DiskBoyHopWork Retire(bool linked)
    {
        const int clear = 76 + 32 + 202;
        return new(X2MainActorWorkPlanner.LongHandler(clear + 82 + (linked ? 170 : 22)),
            X2MainActorWorkPlanner.LongHandler(clear), null);
    }

    private static void RequireActive(ushort x, ushort y, ushort cameraX, ushort cameraY)
    {
        if (BeginRetirement(x, y, cameraX, cameraY).HasValue)
            throw new NotSupportedException("Disk Boy left the active window.");
    }
}
