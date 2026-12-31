using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>X3 stage 00, $02:E81B..EAC4. Body coordinates are in the
/// unscrolled plane. Only their projection is used by the receiver.</summary>
[XSharp.Serialization.Serializable]
public sealed class MaohControl
{
    public const byte EventId = 0x50;
    public const int Home = 6912, Top = 315;
    public enum Phase { Waiting, Rising, Filling, Choosing, Vertical, Aiming, Oscillating }

    public readonly record struct Step(byte Cue = 0, bool Shake = false, bool Start = false);
    public Phase State { get; private set; }
    public bool AcceptsShots => State >= Phase.Vertical;
    public int Fill { get; private set; }
    public int Y => height >> 8;
    public int Lift => Top - Y;
    public Vector Origin => new(Home + Projection, FixedSingle.FromSubpixels(height));
    public int Projection { get; private set; }
    public int Arm { get; private set; } = -1;
    public Vector Thrust { get; private set; }
    public int Timer { get; private set; }
    public int Oscillations { get; private set; }

    private int height = 472 << 8, velocity, acceleration;
    internal int Command { get; private set; }

    internal void Hold() => Command = 1;
    internal void Retract() => Command = 2;
    internal void Finish()
    {
        Command = 0;
        Arm = -1;
    }

    public Step Advance(Vector player, int cameraX, int planeX, bool ready, byte clock, Func<byte> random)
    {
        // $02:E876 loads +$3C every visit, before adjusting +$05.
        Projection = (cameraX & 511) - (planeX & 255);
        switch (State)
        {
            case Phase.Waiting:
                if (!ready || player.X.Floor() < Home - 2) return default;
                State = Phase.Rising;
                return new(Shake: true);
            case Phase.Rising:
                if (Y > Top)
                    height -= 256;
                else
                {
                    Timer = 2;
                    State = Phase.Filling;
                }
                return (clock & 31) == 0 ? new(0x48) : default;
            case Phase.Filling:
                if (--Timer != 0) return default;
                Timer = 2;
                if (Fill == 32)
                {
                    State = Phase.Choosing;
                    return new(Start: true);
                }
                Fill++;
                return new(0x15);
            case Phase.Choosing:
                Choose(player, random);
                break;
            case Phase.Vertical:
            case Phase.Aiming:
                if (Arm < 0) State = Phase.Choosing;
                break;
            case Phase.Oscillating:
                // Positive velocity subtracts from the Q8 position in $02:D812.
                if (System.Math.Abs(velocity) >= 256) acceleration = -acceleration;
                velocity += acceleration;
                height -= velocity;
                if (Timer != 0) Timer--;
                else if (Y == Top) State = Phase.Choosing;
                break;
        }
        return default;
    }

    private void Choose(Vector player, Func<byte> random)
    {
        // $02:E9B2 always consumes the first draw, including the cap at two.
        if ((random() & 1) == 0 && Oscillations != 2)
        {
            Oscillations++;
            Timer = 96;
            velocity = 0;
            acceleration = 16;
            State = Phase.Oscillating;
            return;
        }

        Oscillations = 0;
        if ((random() & 1) != 0)
        {
            State = Phase.Vertical;
            Thrust = (0, 4);
            Arm = 1 - (random() & 1);
        }
        else
        {
            State = Phase.Aiming;
            Arm = player.X.Floor() < Home + 128 ? 0 : 1;
            var source = Origin + (Arm == 0 ? -80 : 80, 0);
            var speed = X3BossProjectiles.DirectionVector(X3BossProjectiles.Aim(source, player));
            Thrust = new(speed.X, speed.Y < 0 ? -speed.Y : speed.Y);
        }
    }

    // $04:CEDC, offsets at $06:E4A5. The recovery row reflects only
    // column four. A leader receives shots only during an active swing.
    public static int Response(int receiver, int column)
    {
        if ((uint)column >= 38) return 0;
        if (receiver == 1) return column == 4 ? 128 : 0;
        if (receiver == 13) return column is 8 or 12 or 21 or 30 ? 0 : 128;
        if (receiver != 16) return 0;
        ReadOnlySpan<byte> row = [2,3,30,4,18,4,3,3,2,3,15,2,0,3,128,9,5,1,5,30,3,0,3,3,2,5,9,2,2,9,1,18,9,3,30,9,6,127];
        return row[column];
    }
}
