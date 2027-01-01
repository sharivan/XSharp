using XSharp.Engine;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>X2 USA $04:915E..94C3. Coordinates and velocity use positive Y down.</summary>
[XSharp.Serialization.Serializable]
internal sealed class FishernMotion
{
    private enum Stroke
    {
        Cruise, Track, Approach, Coast, Evade, LongEvade
    }

    private enum Turn
    {
        None, Start, Brake, Pivot, Accelerate
    }

    private enum Pose
    {
        Swim, Glide, Pivot
    }

    private Stroke stroke;
    private Turn turn;
    private Pose pose;
    private int poseAge, horizontal, vertical, remaining, choices;
    private int homeY, targetY, verticalSign;
    private bool started, turnedAtObstacle;
    private int Sign => Facing == Direction.RIGHT ? 1 : -1;

    internal int Age { get; private set; }
    internal int CruiseRemaining { get; private set; } = 20;
    internal Vector Origin { get; private set; }
    internal Vector Velocity => (FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(vertical));
    internal Direction Facing { get; private set; }
    internal bool Turning => turn != Turn.None;

    // $2F:B6A4, selectors 0..2. The final pivot pose precedes its end flag.
    internal int Frame => pose switch
    {
        Pose.Swim => poseAge % 3,
        Pose.Glide => 3 + poseAge / 5 % 3,
        _ => poseAge switch { < 7 => 6, < 14 => 7, < 21 => 8, _ => 9 }
    };

    internal FishernMotion(Vector origin, Vector player, bool shiftOnApproach)
    {
        if (shiftOnApproach && origin.X.Floor() >= player.X.Floor())
            origin += (-288, 0);
        Origin = origin;
        homeY = origin.Y.Floor();
        Facing = origin.X.Floor() < player.X.Floor() ? Direction.RIGHT : Direction.LEFT;
    }

    internal void Advance(Vector player, Func<ushort> nextRandom, Func<Vector, byte> collisionAt,
        Func<Vector, (Vector Origin, bool Corner)>? sweep = null)
    {
        Age++;
        if (Turning)
            AdvanceTurn(sweep);
        else
        {
            bool corner = Move(sweep);
            Swim();
            CheckForward(collisionAt, corner);
        }

        // $04:9491 and $04:94AA stop vertical motion without snapping to the home row.
        int depth = Origin.Y.Floor() - homeY;
        if ((collisionAt(Origin + (0, -16)) == 0x0E && vertical < 0) || depth <= -72 || depth > 72)
            vertical = 0;

        if (!Turning && CruiseRemaining == 0)
        {
            Choose(player, nextRandom);
            CruiseRemaining = 20;
        }
    }

    private bool Move(Func<Vector, (Vector Origin, bool Corner)>? sweep)
    {
        if (sweep == null)
        {
            Origin += Velocity;
            return false;
        }
        var result = sweep(Velocity);
        Origin = result.Origin;
        return result.Corner;
    }

    private void SetPose(Pose next)
    {
        pose = next;
        poseAge = 0;
    }

    private void Swim()
    {
        if (!started)
        {
            started = true;
            if (stroke == Stroke.Cruise)
            {
                horizontal = Sign * 512;
                vertical = 0;
                SetPose(Pose.Swim);
            }
            else
            {
                // $04:9308 holds the previous vector for 14 updates.
                if (stroke != Stroke.Coast)
                {
                    horizontal = Sign * 256;
                    vertical = verticalSign * (stroke is Stroke.Evade or Stroke.LongEvade ? -512 : 512);
                }
                remaining = stroke is Stroke.Coast or Stroke.LongEvade ? 14 : 6;
            }
        }

        if (stroke == Stroke.Cruise)
            CruiseRemaining--;
        else if (stroke == Stroke.Track ? System.Math.Abs(Origin.Y.Floor() - targetY) < 8 : --remaining == 0)
        {
            stroke = Stroke.Cruise;
            started = false;
        }
        poseAge++;
    }

    private void CheckForward(Func<Vector, byte> collisionAt, bool corner)
    {
        // $04:9238 probes the far cell first. A clear path rearms the turn.
        bool Blocked(int distance) => unchecked((sbyte) (collisionAt(Origin + (Sign * distance, 0)) - 14)) >= 0;
        if (!Blocked(64) && !Blocked(16))
            turnedAtObstacle = false;
        else if (!turnedAtObstacle)
            turn = Turn.Start;
        else
        {
            if (stroke == Stroke.Track)
                started = false;
            if (corner)
                turn = Turn.Start;
        }
    }

    private void Choose(Vector player, Func<ushort> nextRandom)
    {
        if (++choices == 3)
        {
            choices = 0;
            if ((player.X.Floor() - Origin.X.Floor()) * Sign <= 0)
            {
                turn = Turn.Start;
                return;
            }
        }

        int roll = nextRandom() & 15;
        targetY = player.Y.Floor();
        int delta = targetY - Origin.Y.Floor();
        verticalSign = delta < 0 ? -1 : 1;
        // $06:C505 and $06:C515. The far table never selects an evasive stroke.
        stroke = System.Math.Abs(delta) < 56
            ? roll switch { < 2 => Stroke.Track, < 6 => Stroke.Approach, < 9 => Stroke.Coast,
                < 13 => Stroke.Evade, _ => Stroke.LongEvade }
            : roll switch { < 4 => Stroke.Track, < 10 => Stroke.Approach, _ => Stroke.Coast };
        started = false;
    }

    private void AdvanceTurn(Func<Vector, (Vector Origin, bool Corner)>? sweep)
    {
        switch (turn)
        {
            case Turn.Start:
                horizontal = Sign * 512;
                vertical = 0;
                turnedAtObstacle = true;
                SetPose(Pose.Glide);
                turn = Turn.Brake;
                goto case Turn.Brake;
            case Turn.Brake:
                horizontal -= Sign * 32;
                // $04:939A sets Z with BIT before the right-facing
                // subtraction. For a left-facing placement the flags
                // word is zero, so the first step pivots at -480.
                if (Facing == Direction.LEFT || horizontal == 0)
                {
                    SetPose(Pose.Pivot);
                    turn = Turn.Pivot;
                }
                Move(sweep);
                break;
            case Turn.Pivot:
                // $04:93BF tests the script end, not the image number.
                // Durations 7, 7, 7 and 6 include the entry update.
                if (poseAge >= 27)
                {
                    Facing = Facing == Direction.LEFT ? Direction.RIGHT : Direction.LEFT;
                    SetPose(Pose.Glide);
                    turn = Turn.Accelerate;
                }
                break;
            case Turn.Accelerate:
                horizontal += Sign * 32;
                if (horizontal == Sign * 512)
                {
                    turn = Turn.None;
                    stroke = Stroke.Cruise;
                }
                Move(sweep);
                break;
        }
        poseAge++;
    }
}
