using XSharp.Enemies.Common.Native;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X1;

public sealed partial class X1Anglerge : ISceneOverlayEntity
{
    private int rightSlope, scanExtent, scanBottom;
    private byte detection, segment, segmentTime;
    private bool scanReserved;

    private void ResetAction()
    {
        Action = Step = 0;
        StartFlow = false;
    }

    // $82:B07B..B13A. Suction and expulsion adjust the accumulated X
    // position directly. Neither request adds velocity to the next tick.
    private void Flow(Player player)
    {
        if (Step == 0)
        {
            Step = 1;
            StartFlow = true;
            timer = 120;
            StrongFlow = false;
            if (Action == 6)
            {
                int mode = Engine.RNG.NextValue() & (detection != 0 ? 0 : 3);
                detection = 0;
                StrongFlow = mode == 0 && weakDelay == 0;
            }
            return;
        }

        StartFlow = false;
        if ((Clock & 3) == 0)
            EmitBubble(false);
        if ((Clock & 31) == 0)
            Sound(Action == 4 ? (byte) 0x31 : (byte) 0x32);
        if (--timer == 0)
        {
            ResetAction();
            return;
        }
        if (!CanAffect(player) || player.InputLocked || player.IsCaptured)
            return;
        if (player.Origin.X.Floor() <= Origin.X.Floor() - 160)
        {
            ResetAction();
            return;
        }
        int angle = Bearing(PixelOrigin + (16, 9), player.Origin);
        if (angle is < 21 or >= 28)
            return;
        int amount = Action == 4
            ? player.Landed ? 448 : 512
            : player.Landed ? StrongFlow ? -768 : -320 : StrongFlow ? -1024 : -512;
        player.Origin += (FixedSingle.FromSubpixels(amount), 0);
    }

    private static bool CanAffect(Player player) =>
        player is { Alive: true, NoClip: false, Dying: false, Invincible: false, MountedVehicle: null } && player.Health > 0;

    private static int Bearing(Vector from, Vector to) => NativeAim32.SelectX1(
        (ushort) from.X.Floor(), (ushort) from.Y.Floor(), (ushort) to.X.Floor(), (ushort) to.Y.Floor());

    private void EmitBubble(bool rising)
    {
        // Failed reservations consume no random numbers.
        if (rising)
        {
            var sand = X1OceanActors.CreateSmall<X1AnglergeSand>(Engine, PixelOrigin, i => new { NativeSlot = i });
            if (sand is not null)
                sand.Target.Origin += (Engine.RNG.NextValue() & 63, 48);
            return;
        }
        var effect = X1OceanActors.CreateSmall<X1AnglergeBubble>(Engine, PixelOrigin, i => new { NativeSlot = i });
        if (effect is null)
            return;
        var bubble = effect.Target;
        bubble.Variant = Action == 6 ? (byte) 255 : (byte) (Engine.RNG.NextValue() & 28);
        int dy = Engine.RNG.NextValue() & 15;
        bubble.Origin += ((Engine.RNG.NextValue() & 7) - 12, dy);
    }

    private void Burst()
    {
        if (Step != 0)
        {
            if (--timer == 0)
                ResetAction();
            return;
        }
        Step = 2;
        timer = 255;
        ReadOnlySpan<byte> routes = [0, 0, 2, 2, 2, 4, 4, 6];
        byte route = routes[Engine.RNG.NextValue() & 7];
        for (byte i = 4; i > 0;)
        {
            byte variant = --i;
            var p = PixelOrigin + (variant >= 2 ? 45 : 57, (variant & 1) != 0 ? -10 : 28);
            if (X1OceanActors.Create<X1AnglergeMissile>(Engine, p, new { Body = this, Variant = variant, Route = route },
                X1OceanPool.Hostile) is null)
                break;
        }
    }

    // $82:B13B..B341. The second and third setup visits are distinct
    // from the first step of the sweep. The last extension keeps the
    // preceding bottom edge rather than adding another six pixels.
    private void Scan(Player player)
    {
        if (!HasAntenna)
        {
            scanReserved = false;
            ResetAction();
            return;
        }
        switch (Step)
        {
            case 0:
                Step = 2;
                detection = segment = 0;
                LeftSlope = rightSlope = -128;
                scanExtent = 2;
                scanBottom = Origin.Y.Floor() - 32 + scanExtent;
                return;
            case 2:
                Step = 4;
                return;
            case 4:
                scanExtent += 6;
                if (scanExtent >= 192)
                {
                    Step = 6;
                    return;
                }
                scanBottom = Origin.Y.Floor() - 32 + scanExtent;
                break;
            case 6:
                LeftSlope -= 4;
                rightSlope += 4;
                if (rightSlope >= -64)
                {
                    Step = 8;
                    segmentTime = 1;
                }
                break;
            case 8:
                Sweep();
                break;
            case 10:
                if (--timer == 0)
                {
                    Step = 12;
                    return;
                }
                break;
            case 12:
                LeftSlope += 4;
                rightSlope -= 4;
                if (rightSlope < LeftSlope)
                {
                    scanReserved = false;
                    ResetAction();
                    return;
                }
                break;
        }
        if (Detect(player))
            detection++;
    }

    private void Sweep()
    {
        ReadOnlySpan<byte> durations = [60, 90, 30, 30, 60];
        if (detection != 0 || --segmentTime == 0)
        {
            if (detection != 0 || segment >= durations.Length)
            {
                Step = 10;
                timer = 16;
                return;
            }
            segmentTime = durations[segment++];
        }
        if ((segment & 1) != 0)
        {
            if (LeftSlope < -396) return;
            LeftSlope -= 4;
            rightSlope -= 3;
        }
        else
        {
            if (rightSlope >= -3) return;
            rightSlope += 3;
            LeftSlope += 4;
        }
    }

    private bool Detect(Player player)
    {
        if (!CanAffect(player) || player.Origin.Y.Floor() >= scanBottom)
            return false;
        // $82:B58B/B5B6 convert the two 8.8 slopes to a pair of inclusive
        // bearing limits. The test uses opposite corners of the player.
        ReadOnlySpan<int> thresholds = [-32, -96, -160, -224, -352, -399];
        int upper = 15, lower = 23;
        foreach (int threshold in thresholds)
        {
            if (LeftSlope < threshold) upper++;
            if (rightSlope >= threshold) lower--;
        }
        var source = PixelOrigin - (0, 32);
        return Bearing(source, player.Origin + (8, 16)) <= upper &&
               Bearing(source, player.Origin - (8, 16)) >= lower;
    }

    public bool TryScanSpan(int worldY, out int left, out int right)
    {
        left = right = 0;
        if (Phase != 2 || Action != 2 || Step == 0)
            return false;
        int x = Origin.X.Floor() + (LeftSlope < -256 ? 0 : 3);
        int y = Origin.Y.Floor() - 32 + (LeftSlope < -256 ? 6 : 10);
        if (worldY < y || worldY >= System.Math.Max(y + 1, scanBottom))
            return false;
        int n = worldY - y + 1;
        left = System.Math.Max(Engine.Camera.Left.Floor(), x + (n * LeftSlope >> 8));
        right = System.Math.Min(Engine.Camera.Right.Floor() - 1, x + (n * rightSlope >> 8));
        return left <= right;
    }

    public void RenderSceneOverlay(IRenderTarget target)
    {
        if (Phase != 2 || Action != 2 || Step < 4)
            return;
        // The window exposes the $231D backdrop. A translucent overlay
        // preserves the player and actors above the foreground on both hosts.
        var color = new Color(232, 192, 64, 108);
        for (int y = Engine.Camera.Top.Floor(); y < Engine.Camera.Bottom.Floor(); y++)
            if (TryScanSpan(y, out int left, out int right))
                Engine.FillRectangle(new Box(left, y, right - left + 1, 1), color);
    }
}
