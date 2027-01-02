using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using static XSharp.Engine.Consts;
using static XSharp.Engine.Functions;

namespace XSharp.Engine.Collision;

public class LanderCollisionChecker : PixelCollisionChecker
{
    private PixelCollisionChecker leftChecker;
    private PixelCollisionChecker rightChecker;

    // Derived from the owner's world mask whenever SpriteCollider refreshes it.
    [NotSerializable] internal bool UseThreePointFloorProbes;
    [NotSerializable] internal int LethalSpikeFloorInset;

    public LanderCollisionChecker()
    {
        leftChecker = new PixelCollisionChecker();
        rightChecker = new PixelCollisionChecker();
    }

    internal bool TryGetSolidSpriteSurface(Box rider, FixedSingle firstY, FixedSingle lastY, out FixedSingle surfaceY)
    {
        surfaceY = lastY;
        var sweptFeet = new Box(rider.Left, firstY - STEP_SIZE, rider.Width, lastY - firstY + 2 * STEP_SIZE);
        resultSet.Clear();
        Engine.partition.Query(resultSet, sweptFeet);
        bool found = false;
        foreach (var entity in resultSet)
        {
            if (entity is not Sprite { Alive: true, MarkedToRemove: false } sprite ||
                !sprite.CollisionData.IsSolidBlock() || IgnoreSprites.Contains(sprite))
                continue;

            var support = sprite.Hitbox;
            var feet = rider;
            if (sprite.PreserveRiderSubpixels)
            {
                support = support.RoundOriginToFloor();
                feet = rider.RoundOriginToFloor();
            }
            var top = support.Top + (rider.Bottom - feet.Bottom);
            if (support.Right <= feet.Left || support.Left >= feet.Right || top < firstY || top > surfaceY)
                continue;

            surfaceY = top;
            found = true;
        }
        return found;
    }

    // Native floor dispatch samples the destination column using the stored
    // integer heights. At a tile boundary the sample can be in the base row.
    internal static bool SampleCenterFloor(Vector foot, int reach, out CollisionData material,
        out FixedSingle correction, out Box cell)
    {
        var point = foot + (0, reach);
        var map = World.ForegroundLayout.GetMapFrom(point);
        if (map?.CollisionData is CollisionData.UP_SLOPE_BASE or CollisionData.DOWN_SLOPE_BASE or
            CollisionData.SLIPPERY_UP_SLOPE_BASE or CollisionData.SLIPPERY_SLOPE_BASE)
        {
            point -= (0, MAP_SIZE);
            map = World.ForegroundLayout.GetMapFrom(point);
        }

        material = map?.CollisionData ?? CollisionData.NONE;
        correction = 0;
        cell = default;
        if (map == null)
            return false;

        cell = GetMapBoundingBox(GetMapCellFromPos(point));
        correction = cell.Top - foot.Y;
        if (!SnesSlopeSurface.TryGetHeight(material, (int)(point.X - cell.Left), out int height))
            return false;
        correction += height;
        return true;
    }

    private CollisionFlags ProbeWorldFloor(Box feet)
    {
        CollisionFlags Probe(FixedSingle x, CollisionFlags ignore)
        {
            // Keep the same single-pixel world cells as the swept floor mask.
            var pixel = new Box(x, feet.Top, STEP_SIZE, STEP_SIZE);
            leftChecker.Setup(pixel, ignore, true, false, ComputePlacements);
            var flags = leftChecker.GetCollisionFlags();
            // The one-pixel mask includes its lower edge, the first
            // pixel of the tile on a flat-floor contact.
            if (flags.IsLethalSpike() && (feet.Bottom.Floor() & (MAP_SIZE - 1)) < LethalSpikeFloorInset)
                return CollisionFlags.NONE;
            if (!flags.CanBlockTheMove(Direction.DOWN))
                return CollisionFlags.NONE;

            if (ComputePlacements)
                placements.AddRange(leftChecker.Placements);
            if (flags.IsSlope())
                slopeTriangle = leftChecker.SlopeTriangle;
            return flags;
        }

        // The three-point controller must see the same floor at rest as
        // during movement, including the flat step between two ramp cells.
        var center = new Vector(feet.Origin.X, feet.Top);
        if (!IgnoreFlags.IsSlope() &&
            SampleCenterFloor(center, 0, out var material, out var correction, out var cell) && correction <= 0)
        {
            slopeTriangle = material.MakeSlopeTriangle() + cell.LeftTop;
            if (ComputePlacements)
                placements.Add(new CollisionPlacement(material, slopeTriangle));
            return CollisionFlags.SLOPE;
        }

        var sideIgnore = IgnoreFlags | CollisionFlags.SLOPE;
        var contact = Probe(feet.Origin.X, sideIgnore);
        if (contact != CollisionFlags.NONE)
            return contact;

        contact = Probe(feet.Left, sideIgnore);
        return contact != CollisionFlags.NONE ? contact : Probe(feet.Right - STEP_SIZE, sideIgnore);
    }

    // TODO : In the future, refactor this to make it simpler and more effective at the same time.
    // TODO : Also, this isn't working fine with slopes for now, fix it!
    public CollisionFlags ComputeLandedState()
    {
        Box box = TestBox.RoundOriginToFloor();
        Box bottomMask = box.ClipTop(box.Height - STEP_SIZE);
        Box bottomMaskDisplaced = bottomMask + STEP_DOWN_VECTOR;
        if (UseThreePointFloorProbes)
            return ProbeWorldFloor(bottomMaskDisplaced);

        Box bottomMaskDisplacedHalfLeft = bottomMaskDisplaced.HalfLeft();
        Box bottomMaskDisplacedHalfRight = bottomMaskDisplaced.HalfRight();

        leftChecker.Setup(bottomMaskDisplacedHalfLeft, IgnoreFlags, IgnoreSprites, CheckWithWorld, CheckWithSolidSprites, ComputePlacements);
        rightChecker.Setup(bottomMaskDisplacedHalfRight, IgnoreFlags, IgnoreSprites, CheckWithWorld, CheckWithSolidSprites, ComputePlacements);

        CollisionFlags bottomLeftDisplacedCollisionFlags = leftChecker.GetCollisionFlags();
        CollisionFlags bottomRightDisplacedCollisionFlags = rightChecker.GetCollisionFlags();

        if (!bottomLeftDisplacedCollisionFlags.CanBlockTheMove(Direction.DOWN) && !bottomRightDisplacedCollisionFlags.CanBlockTheMove(Direction.DOWN))
            return CollisionFlags.NONE;

        if (!bottomLeftDisplacedCollisionFlags.IsSlope() && !bottomRightDisplacedCollisionFlags.IsSlope())
        {
            if (!bottomLeftDisplacedCollisionFlags.CanBlockTheMove(Direction.DOWN) && bottomRightDisplacedCollisionFlags.CanBlockTheMove(Direction.DOWN))
            {
                if (ComputePlacements)
                    placements.AddRange(rightChecker.Placements);

                return bottomRightDisplacedCollisionFlags;
            }

            if (bottomLeftDisplacedCollisionFlags.CanBlockTheMove(Direction.DOWN) && !bottomRightDisplacedCollisionFlags.CanBlockTheMove(Direction.DOWN))
            {
                if (ComputePlacements)
                    placements.AddRange(leftChecker.Placements);

                return bottomLeftDisplacedCollisionFlags;
            }

            if (bottomLeftDisplacedCollisionFlags.CanBlockTheMove(Direction.DOWN) && bottomRightDisplacedCollisionFlags.CanBlockTheMove(Direction.DOWN))
            {
                if (ComputePlacements)
                {
                    placements.AddRange(leftChecker.Placements);
                    placements.AddRange(rightChecker.Placements);
                }

                return bottomLeftDisplacedCollisionFlags | bottomRightDisplacedCollisionFlags;
            }
        }
        else
        {
            if (!bottomLeftDisplacedCollisionFlags.IsSlope() && bottomRightDisplacedCollisionFlags.IsSlope())
            {
                if (bottomLeftDisplacedCollisionFlags.CanBlockTheMove(Direction.DOWN))
                {
                    if (ComputePlacements)
                        placements.AddRange(leftChecker.Placements);

                    return bottomLeftDisplacedCollisionFlags;
                }

                if (rightChecker.SlopeTriangle.HCathetusSign > 0)
                {
                    if (ComputePlacements)
                        placements.AddRange(rightChecker.Placements);

                    slopeTriangle = rightChecker.SlopeTriangle;
                    return bottomLeftDisplacedCollisionFlags.GetShiftModifiers() | CollisionFlags.SLOPE;
                }

                return CollisionFlags.NONE;
            }

            if (bottomLeftDisplacedCollisionFlags.IsSlope() && !bottomRightDisplacedCollisionFlags.IsSlope())
            {
                if (bottomRightDisplacedCollisionFlags.CanBlockTheMove(Direction.DOWN))
                {
                    if (ComputePlacements)
                        placements.AddRange(rightChecker.Placements);

                    return bottomRightDisplacedCollisionFlags;
                }

                if (leftChecker.SlopeTriangle.HCathetusSign < 0)
                {
                    if (ComputePlacements)
                        placements.AddRange(leftChecker.Placements);

                    slopeTriangle = leftChecker.SlopeTriangle;
                    return bottomRightDisplacedCollisionFlags.GetShiftModifiers() | CollisionFlags.SLOPE;
                }

                return CollisionFlags.NONE;
            }

            if (bottomLeftDisplacedCollisionFlags.IsSlope() && bottomRightDisplacedCollisionFlags.IsSlope())
            {
                if (ComputePlacements)
                {
                    placements.AddRange(leftChecker.Placements);
                    placements.AddRange(rightChecker.Placements);
                }

                slopeTriangle = leftChecker.SlopeTriangle;
                return bottomLeftDisplacedCollisionFlags | bottomRightDisplacedCollisionFlags;
            }
        }

        return CollisionFlags.NONE;
    }

    // Warning! The following methods can be terribly slow if you use small steps. Recommended step size is 1 (one pixel).

    public bool MoveContactFloor(FixedSingle maxDistance)
    {
        // A sweep can intersect a slope that the foot probes reject. Leave
        // the box at the last tested pixel, never one step past the request.
        for (FixedSingle distance = FixedSingle.ZERO; distance <= maxDistance; distance += STEP_SIZE)
        {
            if (distance > 0)
                TestBox += STEP_DOWN_VECTOR;
            if (ComputeLandedState().CanBlockTheMove(Direction.DOWN))
                return true;
        }

        return false;
    }

    public bool TryMoveContactFloor(FixedSingle maxDistance)
    {
        var lastBox = TestBox;
        if (MoveContactFloor(maxDistance))
            return true;

        TestBox = lastBox;
        return false;
    }

    public bool TryMoveContactSlope(FixedSingle maxDistance)
    {
        var lastBox = TestBox;
        for (FixedSingle distance = FixedSingle.ZERO; distance <= maxDistance; distance += STEP_SIZE, TestBox += STEP_DOWN_VECTOR)
        {
            if (ComputeLandedState().HasFlag(CollisionFlags.SLOPE))
                return true;
        }

        TestBox = lastBox;
        return false;
    }

    public bool AdjustOnTheFloor(FixedSingle maxDistance)
    {
        if (!ComputeLandedState().CanBlockTheMove(Direction.DOWN))
            return false;

        var lastBox = TestBox;

        for (FixedSingle distance = FixedSingle.ZERO; distance <= maxDistance; distance += STEP_SIZE)
        {
            TestBox += STEP_UP_VECTOR;
            if (!ComputeLandedState().CanBlockTheMove(Direction.DOWN))
            {
                TestBox += STEP_DOWN_VECTOR;
                return true;
            }
        }

        TestBox = lastBox;
        return false;
    }
}
