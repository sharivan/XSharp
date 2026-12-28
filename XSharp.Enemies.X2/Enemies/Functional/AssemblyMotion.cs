using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>The five $1518 items in a batch share a single $7F:CD70 byte.</summary>
[XSharp.Serialization.Serializable]
internal sealed class AssemblyBatch
{
    internal int Index { get; init; }
    internal bool Loaded { get; set; }
    internal bool Damaged { get; set; }
    internal bool Launched { get; set; }
    internal bool Touched { get; set; }
}

/// <summary>$07:F22A. Motion in 8.8 units, with positive vertical speed up.</summary>
[XSharp.Serialization.Serializable]
internal sealed class AssemblyMotion
{
    private static readonly int[] Stops = [5820, 6094, 6180, 6276]; // $06:E651
    private static readonly (int X, int Up)[] Slopes =
        [(5704, 256), (5824, 0), (5920, -256), (6048, 0), (6400, 0)];

    private int x = 5552 * 256, y = 972 * 256, horizontal, up, animation;
    private int Delay => (Piece + 1) * 2;
    internal int Piece { get; }
    internal int State { get; private set; } = 2;
    internal int Action { get; private set; }
    internal int Stop { get; private set; }
    internal int Slope { get; private set; }
    internal int Timer { get; private set; }
    internal int Station { get; private set; }
    internal int Flag { get; private set; }
    internal int Pose => animation / 2;
    internal AssemblyBatch Batch { get; }
    internal Vector Origin => (FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
    internal Vector Velocity => (FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(-up));
    internal bool Middle => Piece == 2;
    internal bool Running => State == 4;

    internal AssemblyMotion(int piece, AssemblyBatch batch)
    {
        Piece = piece;
        Timer = Delay;
        Batch = batch;
    }

    internal void Advance(bool waitForSlot = false)
    {
        if (State == 2)
        {
            if (--Timer == 0) State = 4;
            return;
        }
        if (State == 6)
        {
            State = Action = 0;
            return;
        }
        switch (Action)
        {
            case 0:
                if (waitForSlot) break;
                horizontal = 0x410;
                up = 0;
                Brake();
                break;
            case 2:
                if (horizontal >= 256)
                {
                    horizontal -= 40;
                    Move();
                }
                else if (Timer > 0)
                    Timer--;
                else
                {
                    Timer = !Batch.Loaded ? 30 : Station < 8 ? 90 : 60;
                    Flag = 1;
                    Station += 2;
                    Action = 4;
                }
                break;
            case 4:
                if (--Timer != 0) break;
                if (Stop != 6 && Stop != 8) Batch.Damaged = false;
                Timer = Delay;
                if (Stop == 8 || Stop == 6 && (Batch.Launched || Batch.Loaded && !Batch.Damaged))
                {
                    horizontal = up = 0;
                    Flag = 64;
                    Action = 10;
                }
                else
                {
                    Flag = 0;
                    Action = 6;
                }
                break;
            case 6:
            case 8:
                if (Timer > 0)
                    Timer--;
                else if ((x >> 8) >= Stops[Stop / 2])
                {
                    Stop += 2;
                    Brake();
                }
                else
                {
                    if (Action == 6)
                    {
                        horizontal += 40;
                        if (horizontal >= 1024) Action = 8;
                    }
                    Move();
                }
                break;
            case 10:
                if (Timer > 0) Timer--;
                else
                {
                    up -= 64;
                    Move();
                    if (y >= 1024 * 256)
                    {
                        Stop = Slope = 0;
                        State = 6;
                    }
                }
                break;
        }

        // $F4D9 samples after movement, including the last falling visit.
        if (Slope / 4 < Slopes.Length && x >> 8 >= Slopes[Slope / 4].X)
        {
            up = Slopes[Slope / 4].Up;
            Slope += 4;
        }
        animation = (animation + 1) % 18;
    }

    private void Brake()
    {
        Timer = 12 - Delay;
        Action = 2;
    }

    private void Move()
    {
        x += horizontal;
        y -= up;
    }
}

/// <summary>$02:E268. The cutting mask is a separate small object, not a body pose.</summary>
[XSharp.Serialization.Serializable]
internal sealed class AssemblyCoverMotion
{
    private int station, timer;
    internal int State { get; private set; } = 2;
    internal int Pose { get; private set; }

    internal void Advance(int currentStation)
    {
        if (State == 2)
        {
            if (station != currentStation)
            {
                State = 4;
                // $02:E2E9 falls through to $08:C673 after changing
                // programs, consuming the first tick of the next delay.
                timer = station == 0 ? 39 : 38;
            }
        }
        else if (State == 4)
        {
            // $0F bit 7 is consumed one visit after entering the last pose.
            if (Pose == (station == 0 ? 5 : station == 2 ? 11 : 16))
            {
                State = Pose == 16 ? 6 : 2;
                station = currentStation;
            }
            else if (--timer == 0)
            {
                Pose++;
                timer = 7;
            }
        }
        else State = 0;
    }
}
