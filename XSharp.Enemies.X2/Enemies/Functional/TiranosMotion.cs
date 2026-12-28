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
                else if (!Support(8, material) || ResolvePatrolTerrain(material))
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

    private bool ResolvePatrolTerrain(Func<int, int, CollisionData> material)
    {
        // $03:C8D9 calls the full solver even when walking horizontally.
        // A side hit starts a turn, but the corrected X still samples the floor.
        // $08:CE4C tries the center and then each inset. $06:D4F9
        // supplies a radius of 13 and a vertical inset of 8 from 16.
        int x = Origin.X.Floor() + Sign * 13, y = Origin.Y.Floor();
        bool Wall(int py) => ((int)material(x, py) & 0x3F) >= 0x33;
        bool blocked = Wall(y) || Wall(y - 8) || Wall(y + 8);
        if (blocked)
            Origin += ((Sign < 0 ? 16 : -1) - (x & 15), 0);
        ResolveFloor(material);
        return blocked;
    }

    // $03:CA76 runs after a successful primary allocation. At rest
    // there is no lateral step, so only the floor can change position.
    internal void OnRoundAllocated(Func<int, int, CollisionData> material) => ResolveFloor(material);

    private bool ResolveFloor(Func<int, int, CollisionData> material)
    {
        // $03:C7F2 suppresses lookahead until $03:C82D clears +$2F.
        // The stopped body's drop also gets the four-pixel reach.
        int x = Origin.X.Floor(), y = Origin.Y.Floor();
        int sample = y + 16 + (Phase == TiranosPhase.Fall ? 0 : 4);
        ReadOnlySpan<int> offsets = [0, -13, 13];
        foreach (int offset in offsets)
        {
            int value = (int)material(x + offset, sample) & 0x3F;
            int height = value is 0x3E or 0x3F ? 2 : 0;
            if (offset == 0 && value is 0x39 or 0x3A &&
                SnesSlopeSurface.TryGetHeight(material(x, sample - 16), x & 15, out int upper))
            {
                // $08:D432 re-enters the upper ramp with penetration $80
                // when the center reaches its base, even at height 16.
                height = upper - 16;
            }
            else if (value is >= 1 and <= 12)
            {
                // $08:D26A..D425 only accept slopes at the center foot.
                if (offset != 0 || !SnesSlopeSurface.TryGetHeight((CollisionData)value, x & 15, out height)
                    || (sample & 15) < height)
                    continue;
            }
            else if (value != (int)CollisionData.TOP_LADDER && value < 0x33)
                continue;
            // Change the integer word only. The nominal foot finishes
            // one pixel above the surface regardless of the probe depth.
            Origin += (0, (sample & ~15) + height - 17 - y);
            return true;
        }
        return false;
    }

    private void Fall(Func<int, int, CollisionData> material)
    {
        // $00:D98D stores an upward velocity. The $0800 comparison at $03:C7FD
        // limits positive upward speed, so a long descent can exceed eight pixels.
        downward += 32;
        Origin += Velocity;
        if (!ResolveFloor(material))
            return;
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
