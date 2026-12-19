using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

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

    internal void Advance(int playerX, Func<Vector, CollisionData> terrain)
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
                    Drive(playerX);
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

    private void Drive(int playerX)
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
                // A381..A3C9, CX4 command 05 with the grade divisor at 06:B324.
                int divisor = previousGrade < 2 ? 236 : 251;
                upward = (0x10000 / divisor * System.Math.Abs(horizontal)) >> 8;
                Phase = RoadRiderPhase.Rising;
            }
        }

        // A4CA..A5E2, normal-speed column of $06:B2FC..B323.
        // Flat terrain integrates before clamping. Descents clamp before integration.
        uphill = grade != 4 && ((grade & 1) == 0) == (sign > 0);
        if (grade == 4)
        {
            horizontal += sign * 0x20;
            Origin += Velocity;
            horizontal = sign * System.Math.Min(sign * horizontal, 0x400);
            return;
        }

        if (uphill)
        {
            int threshold = grade < 2 ? 0x380 : 0x3C0;
            horizontal += horizontal < sign * threshold ? 0x20 : -0x20;
        }
        else
        {
            int limit = grade < 2 ? 0x480 : 0x440;
            horizontal = sign * horizontal >= limit ? sign * limit : horizontal + sign * 0x20;
        }
        Origin += Velocity;
    }

    // $06:B2F3, terrain center (0,0), half extents (12,12), side inset 11.
    // CD5E resolves sides before the vertical probes and retains both subpixels.
    private void ResolveTerrain(Vector before, bool airborne, Func<Vector, CollisionData> terrain)
    {
        int x = Origin.X.Floor(), y = Origin.Y.Floor();
        var fraction = Origin - Origin.RoundToFloor();
        side = onFloor = ceiling = false;
        grade = 4;
        if (x != before.X.Floor())
        {
            int edge = x > before.X.Floor() ? 12 : -12;
            int probe = x + edge;
            if (Solid(probe, y) || Solid(probe, y - 1) || Solid(probe, y + 1))
            {
                x += edge < 0 ? 16 - (probe & 15) : -(probe & 15) - 1;
                side = true;
            }
        }

        int dy = y - before.Y.Floor();
        if (dy < 0 || dy == 0 && upward > 0)
        {
            int top = y - 12;
            if (Solid(x, top) || Solid(x - 12, top) || Solid(x + 12, top))
            {
                y += 16 - (top & 15);
                ceiling = true;
            }
        }
        else
        {
            int probe = y + 12 + (airborne ? 0 : 4);
            ReadOnlySpan<int> offsets = [0, -12, 12];
            foreach (int offset in offsets)
            {
                int sample = probe;
                var tile = terrain((x + offset, sample));
                int material = (int) tile & 63;
                // A slope base redirects the center sample to the map above it.
                bool slopeBase = material is 0x39 or 0x3A;
                if (slopeBase && offset == 0)
                {
                    sample -= 16;
                    tile = terrain((x, sample));
                    material = (int) tile & 63;
                }
                int height = 0;
                if (material is >= 1 and <= 12)
                {
                    if (offset != 0 || !SnesSlopeSurface.TryGetHeight(tile, x & 15, out height) ||
                        !slopeBase && (sample & 15) < height)
                        continue;
                    grade = material switch { <= 2 => 0, <= 4 => 1, <= 8 => 2, _ => 3 };
                }
                else if (material != (int) CollisionData.TOP_LADDER && material < 0x33)
                    continue;
                y = (sample & ~15) + height - 13;
                onFloor = true;
                break;
            }
        }
        Origin = new Vector(x, y) + fraction;

        bool Solid(int px, int py) => ((int) terrain((px, py)) & 63) >= 0x33;
    }
}
