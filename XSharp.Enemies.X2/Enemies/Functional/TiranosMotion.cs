using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

internal enum TiranosPhase
{
    Fall, Patrol, Turn, Stop, Watch, FaceTarget, Prepare, Shoot, Resume, Drop
}

/// <summary>X2 event 3F. The walking velocity is retained during turns and saved separately while watching.</summary>
[XSharp.Serialization.Serializable]
internal sealed class TiranosMotion
{
    private enum Pose { Walk, Turn, Recoil, Windup, Stand }

    // Assembly 75, $2F:D9EA. The last entry of each selector sets the high flag.
    // Turn and recoil hold their last entry. Windup and walk restart at entry zero.
    private static readonly (int Frame, int Duration)[][] Poses =
    [
        [(0, 2), (1, 2), (2, 2), (3, 2)],
        [(0, 8), (4, 8), (5, 8), (5, 1)],
        [(6, 2), (7, 2), (8, 2), (9, 2), (10, 4), (10, 1)],
        [(11, 3), (12, 5), (13, 8), (12, 5), (0, 12)],
        [(0, 1)]
    ];

    private Pose pose;
    private int index, remaining, horizontal, downward, savedSpeed, shotsLeft;
    private Direction savedFacing;
    internal int Age { get; private set; }
    internal TiranosPhase Phase { get; private set; }
    internal Direction Facing { get; private set; }
    internal Vector Origin { get; private set; }
    internal Vector Velocity => (FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(downward));
    internal int Frame => Poses[(int) pose][index].Frame;
    private bool Terminal => index == Poses[(int) pose].Length - 1;
    private int Sign => Facing.GetHorizontalSignal();

    internal TiranosMotion(Vector origin, Direction facing)
    {
        Origin = origin;
        Facing = facing;
        Select(Pose.Walk);
    }

    internal bool Advance(Vector? player, Func<int, int, CollisionData> material, int activeShots)
    {
        Age++;
        bool fire = false;
        switch (Phase)
        {
            case TiranosPhase.Fall:
            case TiranosPhase.Drop:
                Fall(material);
                break;
            case TiranosPhase.Patrol:
                Origin += Velocity;
                if (InRange(player))
                {
                    // $03:C8BD clears the X fraction with the substate word.
                    Origin = (Origin.X.Floor(), Origin.Y);
                    Phase = TiranosPhase.Stop;
                }
                else if (!Support(8, material) || Wall(material))
                {
                    Phase = TiranosPhase.Turn;
                    Select(Pose.Turn);
                }
                break;
            case TiranosPhase.Turn:
                if (Terminal)
                {
                    Flip();
                    horizontal = -horizontal;
                    Phase = TiranosPhase.Patrol;
                    Select(Pose.Walk);
                }
                break;
            case TiranosPhase.Stop:
                savedFacing = Facing;
                savedSpeed = horizontal;
                horizontal = 0;
                Select(Pose.Stand);
                Phase = TiranosPhase.Watch;
                goto case TiranosPhase.Watch;
            case TiranosPhase.Watch:
                // $08:F625 assigns equality to the left side. Facing is checked before range.
                if (player is { } target && (target.X.Floor() > Origin.X.Floor()) != (Facing == Direction.RIGHT))
                {
                    Phase = TiranosPhase.FaceTarget;
                    Select(Pose.Turn);
                }
                else if (!InRange(player))
                {
                    Phase = TiranosPhase.Resume;
                    if (Facing != savedFacing)
                        Select(Pose.Turn);
                }
                else if (player is { } near && System.Math.Abs(near.Y.Floor() - Origin.Y.Floor()) < 22)
                    Phase = TiranosPhase.Prepare;
                if (!Support(6, material))
                    Phase = TiranosPhase.Drop;
                break;
            case TiranosPhase.FaceTarget:
                if (Terminal)
                {
                    Flip();
                    Phase = TiranosPhase.Watch;
                    Select(Pose.Stand);
                }
                break;
            case TiranosPhase.Prepare:
                Phase = TiranosPhase.Shoot;
                shotsLeft = 3;
                Select(Pose.Windup);
                break;
            case TiranosPhase.Shoot:
                // $03:C9EF checks the owner's count before consuming a request.
                // The final recoil ends the cycle on a fourth eligible flag.
                if (Terminal && activeShots < 3)
                {
                    if (shotsLeft == 0)
                    {
                        Phase = TiranosPhase.Watch;
                        Select(Pose.Stand);
                    }
                    else
                    {
                        shotsLeft--;
                        Select(Pose.Recoil);
                        fire = true;
                    }
                }
                break;
            case TiranosPhase.Resume:
                if (Terminal)
                {
                    Facing = savedFacing;
                    horizontal = savedSpeed;
                    Phase = TiranosPhase.Patrol;
                    Select(Pose.Walk);
                }
                break;
        }
        if (--remaining == 0)
        {
            if (!Terminal)
                index++;
            else if (pose is Pose.Walk or Pose.Windup)
                index = 0;
            remaining = Poses[(int) pose][index].Duration;
        }
        return fire;
    }

    private bool InRange(Vector? player) =>
        player is { } target && System.Math.Abs(target.X.Floor() - Origin.X.Floor()) < 64;

    private void Select(Pose next)
    {
        pose = next;
        index = 0;
        remaining = Poses[(int) pose][0].Duration;
    }

    private void Flip() => Facing = Facing == Direction.RIGHT ? Direction.LEFT : Direction.RIGHT;

    // $03:C8D5 and $03:C9B2 compare the point material with zero. A
    // ladder top keeps patrol and watch active without becoming a wall.
    private bool Support(int offset, Func<int, int, CollisionData> material) =>
        material(Origin.X.Floor() + Sign * offset, Origin.Y.Floor() + 24) != CollisionData.NONE;

    private bool Wall(Func<int, int, CollisionData> material)
    {
        // $08:CE4C tries the center and then each inset. $06:D4F9
        // supplies a radius of 13 and a vertical inset of 8 from 16.
        int x = Origin.X.Floor() + Sign * 13, y = Origin.Y.Floor();
        if (!material(x, y).IsSolidBlock() && !material(x, y - 8).IsSolidBlock() && !material(x, y + 8).IsSolidBlock())
            return false;
        // $08:CF7D puts the sample just outside a solid 16-pixel tile.
        Origin += ((Sign < 0 ? 16 : -1) - (x & 15), 0);
        return true;
    }

    private void Fall(Func<int, int, CollisionData> material)
    {
        // $00:D98D stores an upward velocity. The $0800 comparison at $03:C7FD
        // limits positive upward speed, so a long descent can exceed eight pixels.
        downward += 32;
        Origin += Velocity;
        int x = Origin.X.Floor(), foot = Origin.Y.Floor() + 16;
        if (!material(x, foot).IsSolidBlock() && !material(x - 13, foot).IsSolidBlock() &&
            !material(x + 13, foot).IsSolidBlock())
            return;
        // $08:CD5E places the bottom probe one pixel above the floor.
        // Only the integer Y word changes, preserving both slot fractions.
        Origin = new Vector(x, (foot & ~15) - 17) + (Origin - Origin.RoundToFloor());
        downward = 0;
        if (Phase == TiranosPhase.Drop)
            Phase = TiranosPhase.Resume;
        else
        {
            horizontal = Sign * 384;
            Phase = TiranosPhase.Patrol;
        }
    }
}
