using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;

namespace XSharp.Enemies.X2;

internal enum RoadRiderPhase
{
    Driving,
    Rising,
    Falling
}

/// <summary>$02:A970..AA72. Velocities use signed 8.8 units, with positive Y upward in the controller.</summary>
[XSharp.Serialization.Serializable]
internal sealed class RoadRiderMotion
{
    internal Vector Origin { get; private set; }
    internal Vector Velocity => (FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(-upward));
    internal Direction Facing { get; private set; }
    internal RoadRiderPhase Phase { get; private set; }
    internal int Frame { get; private set; }
    internal int Age { get; private set; }
    internal bool Crashed { get; private set; }
    internal bool GroundContact => onFloor;

    private int horizontal, upward;
    private bool onFloor, ceiling, side, uphill;
    private int grade, previousGrade;

    internal void Reset(Vector origin, int playerX, bool enterFromBehind, Func<Vector, CollisionData> terrain)
    {
        Age = horizontal = upward = Frame = 0;
        Crashed = uphill = false;
        Phase = RoadRiderPhase.Driving;
        Origin = origin;
        bool playerLeft = playerX < origin.X.Floor();
        Facing = playerLeft ? Direction.LEFT : Direction.RIGHT;
        if (enterFromBehind)
        {
            Facing = playerLeft ? Direction.RIGHT : Direction.LEFT;
            horizontal = playerLeft ? 0x300 : -0x300;
            Origin += (playerLeft ? -256 : 256, 0);
        }
        ResolveTerrain(Origin, false, terrain);
        previousGrade = grade;
    }

    internal void Advance(int playerX, Func<Vector, CollisionData> terrain, bool boost = false)
    {
        if (Crashed)
            return;
        Age++;
        var before = Origin;
        bool previousSide = side;
        bool airborne = Phase != RoadRiderPhase.Driving;
        switch (Phase)
        {
            case RoadRiderPhase.Driving:
                if (!onFloor)
                    Phase = RoadRiderPhase.Falling;
                else
                    Drive(playerX, boost);
                break;
            case RoadRiderPhase.Rising:
                Frame = 2;
                if (!ceiling)
                    MoveInAir();
                if (ceiling || upward < 0)
                    Phase = RoadRiderPhase.Falling;
                break;
            case RoadRiderPhase.Falling:
                Frame = 0;
                if (onFloor)
                {
                    Phase = RoadRiderPhase.Driving;
                    airborne = false;
                    upward = 0;
                    // $02:A9F8 installs $2000 in +$1E before $00:D919.
                    // The high byte subtracts $20 from VX on this same
                    // visit, regardless of the rider's facing.
                    horizontal -= 0x20;
                }
                MoveInAir();
                upward = System.Math.Max(upward, -0x580);
                break;
        }

        previousGrade = grade;
        ResolveTerrain(before, airborne, terrain);
        // A954 consumes the flags saved by A923, before this update's sweep.
        Crashed = previousSide;
    }

    private void MoveInAir()
    {
        if (Phase != RoadRiderPhase.Driving)
            upward -= 0x40;
        Origin += Velocity;
    }

    private void Drive(int playerX, bool boost)
    {
        int sign = Facing == Direction.RIGHT ? 1 : -1;
        // AA45 applies its extra correction only after passing the player.
        if ((playerX >= Origin.X.Floor()) != (sign > 0) && (horizontal < -0x400 || horizontal >= 0x400))
            horizontal -= sign * 0x60;

        if (grade != previousGrade)
        {
            Frame = grade == 4 ? 0 : 2;
            if (grade == 4 && uphill)
            {
                upward = RideChaserDrive.CrestSpeed(previousGrade, horizontal);
                Phase = RoadRiderPhase.Rising;
            }
        }

        Origin = RideChaserDrive.Advance(Origin, grade, Facing, boost, ref horizontal, upward, out uphill);
    }

    private void ResolveTerrain(Vector before, bool airborne, Func<Vector, CollisionData> terrain)
    {
        Origin = RideChaserDrive.ResolveTerrain(Origin, before, upward, airborne, terrain,
            out side, out onFloor, out ceiling, out grade);
    }
}
