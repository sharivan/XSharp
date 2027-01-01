namespace XSharp.Gameplay.X2;

/// <summary>Host for the early $0D18 visit and its later $1818 support.
/// The existing Reploid work routines advance the pose, contact checks,
/// motion probes and slot claims. The owner retains the action between
/// visits and presents the two submissions to the separate pool scans.</summary>
internal sealed class X2EntryReploid(X2PendingEnemy placement, byte fractionX, byte fractionY)
{
    private int xRaw = (placement.X << 8) | fractionX, yRaw = (placement.Y << 8) | fractionY;
    private short speedX, speedY;
    private byte hop, wait;
    private bool alerted, right;
    private X2ReploidSupport? support;
    private X2PlayerAnimationState pose;

    internal X2PendingEnemy Placement => placement;
    internal X2Cx4SpriteRecord? Body { get; private set; }
    internal X2ReploidSupport? Support => support;
    internal bool Pending => pose.Remaining == 0;
    internal bool Exploding { get; private set; }
    internal bool Retiring { get; private set; }
    internal byte Action { get; private set; }
    internal byte Step { get; private set; }
    internal byte Cue { get; private set; }
    internal int XRaw => xRaw;
    internal int YRaw => yRaw;
    internal X2PlayerAnimationState Pose => pose;

    internal void BeginBurst()
    {
        Action = 2;
        Body = null;
        Retiring = true;
    }

    internal int Visit(X2NormalGameplayClock clock, Func<ushort, ushort, byte> tile, ref ulong small,
        X2AirborneBusterTask? arm, ReadOnlySpan<X2ArmFlightActor> weapons)
    {
        Cue = 0;
        ushort x = (ushort)(xRaw >> 8), y = (ushort)(yRaw >> 8);
        ushort left = clock.CameraX, top = clock.CameraY;
        var player = clock.Player;
        var visible = Body.HasValue;
        X2ReploidWork work;
        if (Pending)
            work = X2ReploidWork.Initialize([]);
        else if (Action == 0)
        {
            work = X2ReploidWork.RequestSupport(x, y, left, top, pose, [], ref small, out support);
            if (support.HasValue) Action = 2;
        }
        else if (Action == 2 && support is { } child)
        {
            // $BE9A writes only the integer X. Gravity used the old X.
            int sway = (pose.Flags & 127) / 2;
            if (sway > 2) throw new NotSupportedException("Unknown X2 hanging pose.");
            ushort before = x;
            x = unchecked((ushort)(placement.X + 1 - sway));
            xRaw = (x << 8) | (xRaw & 255);
            work = X2ReploidWork.Hanging(x, y, left, top, visible, pose, [], player, ref child,
                ref alerted, weapons, beforeSway: before);
            support = work.KeepSupport(ref small, child);
            if (work.ReleasedBody) Action = 4;
        }
        else if (Action == 4 && Step == 0 && support is { } linked)
        {
            work = X2ReploidWork.Unlink(x, y, left, top, visible, pose, [], player, linked, ref small, weapons);
            support = null;
            Step = 2;
        }
        else if (Action == 4 && Step == 2)
        {
            work = X2ReploidWork.Fall(x, yRaw, speedY, left, top, visible, pose, [], player, tile,
                out yRaw, out speedY, out bool landed, weapons);
            if (landed) Step = 4;
        }
        else if (Action == 4 && Step is 4 or 6 or 8 or 12)
        {
            work = X2ReploidWork.PrepareHop(Step, x, y, right, visible, left, top, pose, [], player,
                weapons, out byte next, out right, hop: hop, wait: wait);
            // $BFCA turns once at the start of the three jumps. $C043
            // advances the five-byte speed-table index without turning.
            if (next == 8 && Step != 8)
            {
                hop = Step == 6 ? (byte)0 : (byte)(hop + 5);
                speedX = (short)((right ? 1 : -1) * (hop == 10 ? 768 : 384));
                speedY = (short)(hop == 10 ? 896 : 512);
            }
            if (next == 10) Cue = 8;
            if (Step == 12 && (pose.Flags & 128) != 0 && wait != 0) --wait;
            Step = next;
        }
        else if (Action == 4 && Step == 10)
        {
            work = X2ReploidWork.Jump(xRaw, yRaw, speedX, speedY, right, visible, left, top, pose, [],
                player, tile, out var jump, weapons);
            xRaw = jump.XRaw;
            yRaw = jump.YRaw;
            speedX = jump.VelocityX;
            speedY = jump.VelocityY;
            if (jump.Landed)
            {
                Cue = 9;
                wait = hop == 10 ? (byte)120 : (byte)0;
                Step = 12;
            }
        }
        else throw new NotSupportedException("Unexpected X2 entrance Reploid action.");

        if (work.Depleted is { } hit)
        {
            var receiver = new XSharp.Math.Fixed.Geometry.Box(hit.X - hit.HalfWidth,
                hit.Y + hit.OffsetY - hit.HalfHeight, hit.HalfWidth * 2, hit.HalfHeight * 2);
            // $08:DB28 also accepts a draining satellite even after its
            // core has left the pool. The sweep keeps the incoming record.
            if (arm == null || !arm.ConfirmPrimaryDepletion(receiver) &&
                !(work.ReleasedBody && arm.ConfirmSatelliteDepletion(receiver, out _, out _)))
                throw new NotSupportedException("Expected a live X2 arm contact.");
            if (!work.ReleasedBody)
            {
                Exploding = true;
                Action = 0;
            }
        }
        pose = work.Animation;
        Retiring = work.Retiring;
        // $01:BE3B unlinks the support and writes four to both
        // routine and action. The landing or jump step survives.
        if (Retiring) Action = 4;
        Body = work.Sprite?.InEnemySlot(placement.Slot);
        return work.HandlerMasterCycles;
    }

    internal X2ReploidWork VisitSupport(X2NormalGameplayClock clock)
    {
        if (support is not { } child)
            throw new InvalidOperationException("No linked X2 Reploid support.");
        var work = X2ReploidWork.VisitSupport(ref child, clock.CameraX, clock.CameraY, []);
        support = child;
        return work;
    }
}
