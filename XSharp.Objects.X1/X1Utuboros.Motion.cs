using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X1;

public sealed partial class X1Utuboros
{
    private void Advance(Player player)
    {
        switch (Action)
        {
            case 0: // $82:BFCB. Two setup visits, then sixty leftward moves.
                if (Step == 0)
                {
                    rightward = -384;
                    upward = 0;
                    Step = 2;
                }
                else if (Step == 2)
                {
                    Step = 4;
                    timer = 60;
                }
                else
                {
                    if (--timer == 0) Select(2);
                    MoveBody();
                }
                break;
            case 2: Pursue(player); break;
            case 4: Turn(player); break;
            case 6: Submerge(); break;
            case 8: Emerge(); break;
        }
    }

    private void Select(int next)
    {
        Action = next;
        Step = 0;
    }

    private void MoveBody(bool verticalOnly = false)
    {
        Velocity = new Vector(FixedSingle.FromSubpixels(verticalOnly ? 0 : rightward), FixedSingle.FromSubpixels(-upward));
        Origin += Velocity;
    }

    // $84:A07C. Each octant uses the odd multiples of the longer leg.
    private int Bearing(Player player)
    {
        int dx = player.Origin.X.Floor() - Origin.X.Floor(), dy = Origin.Y.Floor() - player.Origin.Y.Floor();
        int x = System.Math.Abs(dx), y = System.Math.Abs(dy);
        int major = System.Math.Max(x, y), minor = System.Math.Min(x, y);
        int heading = 0;
        while (heading < 4 && (2 * heading + 1) * major < minor * 8)
            heading++;
        if (x > y) heading = 8 - heading;
        if (dy < 0) heading = 16 - heading;
        return (dx < 0 ? -heading : heading) & 31;
    }

    private void Pursue(Player player)
    {
        if (Step == 0)
        {
            Step = 1;
            timer = 200;
            int heading = Bearing(player);
            if (right)
            {
                if (heading < 6 || heading >= 24) heading = 6;
                else if (heading >= 11) heading = 10;
                else if (heading == 8) heading = player.Origin.Y.Floor() < Origin.Y.Floor() ? 7 : 9;
                (rightward, upward) = heading switch
                {
                    6 => (354, 146), 7 => (376, 74), 9 => (376, -74), _ => (354, -146)
                };
            }
            else
            {
                if (heading < 8 || heading >= 27) heading = 26;
                else if (heading < 22) heading = 22;
                else if (heading == 24) heading = player.Origin.Y.Floor() < Origin.Y.Floor() ? 25 : 23;
                (rightward, upward) = heading switch
                {
                    22 => (-354, -146), 23 => (-376, -74), 25 => (-376, 74), _ => (-354, 146)
                };
            }
            pose = elapsed = 0;
            return;
        }
        var bounds = Engine.CameraConstraintsBox;
        int lookAhead = Origin.X.Floor() + (right ? 96 : -96);
        if (lookAhead < bounds.Left || lookAhead >= bounds.Right)
        {
            forced = true;
            Select(4);
            return;
        }
        if (--timer == 0)
        {
            Select(4);
            return;
        }
        if (Horizontal)
        {
            int lookUp = Origin.Y.Floor() - 80;
            if (lookUp < bounds.Top && upward > 0 ||
                lookUp >= bounds.Bottom - Engine.Camera.Height && upward < 0)
                upward = -upward;
        }
        MoveBody();
        if (count != 0 && --count == 0) pose = 0;
    }

    // $86:EE37. Shift each signed component separately. Odd negative
    // components round down, unlike dividing the magnitude before negation.
    private static int HalfRate(int heading)
    {
        ReadOnlySpan<int> quadrant = [0, 124, 228, 307, 361, 409, 457, 496, 512];
        int n = heading & 15;
        int value = quadrant[n <= 8 ? n : 16 - n];
        return ((heading & 16) != 0 ? -value : value) >> 1;
    }

    private void LoadTurn()
    {
        rightward = HalfRate(angle);
        upward = HalfRate(angle + 8);
        timer = 8;
    }

    private void Turn(Player player)
    {
        if (Step == 0)
        {
            bool targetRight = player.Origin.X.Floor() >= Origin.X.Floor();
            if (targetRight == right)
            {
                targetRight = !targetRight;
                if (!forced)
                {
                    Select(2);
                    return;
                }
                forced = false;
            }

            // $86:CCB6/BA select one of the two arcs in each direction.
            int y = Origin.Y.Floor();
            bool over = y >= player.Origin.Y.Floor() && y >= (Horizontal ? 928 : 512) ||
                Health < 36 && y >= (Horizontal ? 1120 : 576);
            (angle, stride) = (targetRight, over) switch
            {
                (true, false) => (23, -1), (true, true) => (25, 1),
                (false, false) => (9, 1), _ => (7, -1)
            };
            elapsed = turn = pose = 0;
            Step = 1;
            LoadTurn();
            return;
        }
        if (--timer == 0)
        {
            if (++turn == 15)
            {
                right = !right;
                pose = 0;
                Select(2);
                return;
            }
            angle += stride;
            LoadTurn();
        }
        MoveBody();
        pose = ++elapsed / 12 % 6;
    }

    private void Submerge()
    {
        if (Step == 0)
        {
            rightward = 0;
            upward = -384;
            Step = 2;
            StartSand(16);
            pose = 6;
            elapsed = 0;
            return;
        }
        if (Step == 2)
        {
            if (Origin.Y.Floor() >= (Horizontal ? 1312 : 768))
            {
                Step = 4;
                timer = 200;
            }
        }
        else
        {
            if (--timer == 0) Select(8);
            if ((Clock & 1) != 0) upward = -upward;
        }
        MoveBody(verticalOnly: true);
        pose = 6 + ++elapsed / 6 % 2;
        WaterSound();
    }

    private void Emerge()
    {
        switch (Step)
        {
            case 0:
                // $82:BF35 consumes a draw before the center word replaces
                // the temporary offset. Preserve X's fractional slot byte.
                Engine.RNG.NextValue();
                Origin += (Engine.Camera.Left.Floor() + 128 - Origin.X.Floor(), 0);
                right = Engine.CameraConstraintsBox.Center.X >= Origin.X.Floor();
                (rightward, upward) = (right ? 354 : -354, 256);
                Step = 2;
                pose = 0;
                return;
            case 2:
                if (Material(new(0, (ushort)Origin.X.Floor(), (ushort)(Origin.Y.Floor() - 32))) == 13)
                {
                    Step = 4;
                    timer = 60;
                    StartSand(-24);
                }
                MoveBody(verticalOnly: true);
                break;
            case 4:
                if (--timer == 0)
                {
                    Step = 6;
                    timer = 120;
                }
                break;
            case 6:
                if (--timer == 0)
                {
                    passThrough = false;
                    Select(4);
                }
                MoveBody();
                break;
        }
        WaterSound();
    }

    // $82:C35C. Both actions advance even when the event bank is full.
    private void StartSand(int dy)
    {
        var events = Engine.UseOriginalObjectSlots ? CameraEventSpawner.X1EventSlots(Engine) : null;
        if (events is { Pool.HasFree: false } ||
            !Engine.Entities.TryCreate<X1UtuborosSandEmitter>(out var reference))
            return;
        var emitter = reference.Target;
        if (events != null)
        {
            if (!events.TryReserveUntilDeath(emitter, out var slot))
                throw new InvalidOperationException("The X1 event pool changed during allocation.");
            emitter.EventSlot = (slot.Address - 0x1D08) / 16;
        }
        emitter.Origin = PixelOrigin + (0, dy);
        emitter.Spawn();
    }

    private void WaterSound()
    {
        if ((Clock & 15) == 0)
            Engine.PlayNativeSound(OriginalGame.X1, 0x35, "Utuboros water", GetType().FullName);
    }
}
