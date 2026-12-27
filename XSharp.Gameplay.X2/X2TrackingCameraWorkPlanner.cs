using XSharp.Engine.Entities;

namespace XSharp.Gameplay.X2;

public readonly record struct X2ForegroundCameraWork(ushort X, ushort Y, ushort PlayerX, int IntrinsicMasterCycles);

/// <summary>
/// X2 USA routine 2, active tracking without shake. Inputs are integer
/// coordinates at the start of $CF26 JSR. Neither game state nor the supplied
/// bounds controller is advanced. The returned work already includes the
/// foreground tile producer. Other modes and death handling are outside scope.
/// </summary>
public static class X2TrackingCameraWorkPlanner
{
    // $CF29 JSR through $D24F RTS only when $1F42 is clear.
    public const int NoBackgroundAdjustmentMasterCycles = 194;

    public static X2ForegroundCameraWork AppendForeground(X2CameraTileQueue queue, NativeCameraBoundsControl bounds,
        ushort previousX, ushort previousY, ushort playerX, ushort playerY, ushort previousPlayerX, ushort previousPlayerY)
    {
        ArgumentNullException.ThrowIfNull(queue);
        ArgumentNullException.ThrowIfNull(bounds);
        if (bounds.FollowSpeed > short.MaxValue)
            throw new NotSupportedException("The X2 camera tracking speed must be nonnegative.");

        // $DDDC..DE13 around the three calls, $DE41..DE5D, common RTS
        // at $E103 and $E26C. Direct page is $1E58 during tracking.
        int clocks = 1292 + 42 + 42;
        int x = Follow(playerX, previousX, bounds.LeftTarget, bounds.RightTarget, bounds.FollowSpeed, ref clocks);
        int y = Follow(playerY, previousY, bounds.TopTarget, bounds.BottomTarget, bounds.FollowSpeed, ref clocks);

        // $E08F..E0CE. The minimum comparison also runs at equality.
        var limits = bounds.Effective;
        if (Difference(limits.MaxX, x) >= 0)
            clocks += 98;
        else
        {
            x = limits.MaxX;
            clocks += 348;
            if (Difference(playerX + 8, x + 256) >= 0)
            {
                playerX = unchecked((ushort) (x + 248));
                clocks += 110;
            }
        }
        if (Difference(limits.MinX, x) < 0)
            clocks += 98;
        else
        {
            x = limits.MinX;
            clocks += 268;
            if (Difference(playerX - 8, x) < 0)
            {
                playerX = unchecked((ushort) (x + 8));
                clocks += 110;
            }
        }

        // $E0CF..E103. The bottom clamp returns without testing the top.
        if (Difference(limits.MaxY, y) < 0)
        {
            y = limits.MaxY;
            if (Difference(playerY - 32, y + 224) >= 0)
                throw new NotSupportedException("The X2 fall check requires a separate health and damage path.");
            clocks += 348;
        }
        else
        {
            clocks += 98;
            if (Difference(limits.MinY, y) < 0)
                clocks += 98;
            else
            {
                clocks += 130;
                y = limits.MinY;
            }
        }

        var requested = bounds.Requested;
        int step = bounds.TransitionStep;
        clocks += Bound(limits.MinX, requested.MinX, x, playerX, previousPlayerX, bounds.LeftTarget, step, false, false);
        clocks += Bound(limits.MaxX, requested.MaxX, x, playerX, previousPlayerX, bounds.RightTarget, step, true, false);
        clocks += Bound(limits.MinY, requested.MinY, y, playerY, previousPlayerY, bounds.TopTarget, step, false, true);
        clocks += Bound(limits.MaxY, requested.MaxY, y, playerY, previousPlayerY, bounds.BottomTarget, step, true, true);
        clocks += queue.AppendLayer(previousX, previousY, (ushort) x, (ushort) y);
        return new((ushort) x, (ushort) y, playerX, clocks);
    }

    private static int Follow(int player, int camera, int near, int far, int speed, ref int clocks)
    {
        // $DE9E and $DEBD test the nearer threshold first.
        int delta = Difference(player - camera, near);
        if (delta < 0)
            clocks += 298;
        else
        {
            delta = Difference(player - camera, far);
            clocks += delta > 0 ? 474 : delta == 0 ? 368 : 378;
            delta = System.Math.Max(delta, 0);
        }

        // $DE60 and $DE7F use BMI for positive movement and BPL for negative.
        clocks += delta < 0 ? 304 : 298;
        if (delta >= speed || delta < -speed)
            clocks += 32;
        return unchecked((ushort) (camera + System.Math.Clamp(delta, -speed, speed)));
    }

    // $E166..E26B. Count the branches taken by the existing bounds controller.
    // The host calls CompleteUpdate itself once, after sampling the old limits.
    private static int Bound(int current, int requested, int camera, int player, int previous, int target,
        int step, bool maximum, bool vertical)
    {
        if (current == requested)
            return 98;
        if ((Difference(requested, camera) < 0) == maximum)
        {
            int candidate = camera + (maximum ? -step : step);
            return (Difference(candidate, requested) < 0) != maximum ? 334 : 388;
        }

        int clocks = vertical ? 40 : 0; // STA $0000 at $E204 and $E247.
        int screen = unchecked((ushort) (player - camera));
        int carry = screen >= target ? 1 : 0;
        if (unchecked((ushort) (screen - target + 2 + carry)) < 4)
            return clocks + 442;

        int motion = Difference(player, previous);
        if ((motion < 0) == maximum)
        {
            motion = 0;
            clocks += 18;
        }
        int next = camera + motion + (maximum ? step : -step);
        return clocks + 678 + ((Difference(next, requested) < 0) != maximum ? 32 : 0);
    }

    private static int Difference(int a, int b) => unchecked((short) (a - b));
}
