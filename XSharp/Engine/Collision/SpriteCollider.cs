using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

using static XSharp.Engine.Consts;

namespace XSharp.Engine.Collision;

[Serializable]
public class SpriteCollider
{
    private EntityReference<Sprite> owner;
    private Box box;
    private bool checkCollisionWithWorld;
    private bool checkCollisionWithSolidSprites;
    private FixedSingle headHeight;
    private FixedSingle legsHeight;

    private LanderCollisionChecker leftCollisionChecker;
    private LanderCollisionChecker rightCollisionChecker;
    private LanderCollisionChecker upCollisionChecker;
    private LanderCollisionChecker downCollisionChecker;
    private LanderCollisionChecker innerCollisionChecker;
    private CollisionFlags innerMaskFlags;

    private bool leftMaskComputed;
    private bool upMaskComputed;
    private bool rightMaskComputed;
    private bool innerMaskComputed;
    private bool downMaskComputed;

    public Sprite Owner => owner;

    public Box Box
    {
        get => box;

        set
        {
            box = value;
            UpdateColliders();
        }
    }

    public EntitySet<Sprite> IgnoreSprites
    {
        get;
    }

    public bool CheckCollisionWithWorld
    {
        get => checkCollisionWithWorld;
        set
        {
            checkCollisionWithWorld = value;
            UpdateColliders();
        }
    }

    public bool CheckCollisionWithSolidSprites
    {
        get => checkCollisionWithSolidSprites;
        set
        {
            checkCollisionWithSolidSprites = value;
            UpdateColliders();
        }
    }

    public FixedSingle HeadHeight
    {
        get => headHeight;

        set
        {
            headHeight = value;
            UpdateColliders();
        }
    }

    public FixedSingle LegsHeight
    {
        get => legsHeight;

        set
        {
            legsHeight = value;
            UpdateColliders();
        }
    }

    public bool BlockedLeft => LeftMaskFlags.CanBlockTheMove(Direction.LEFT);

    public Box LeftCollider
    {
        get;
        private set;
    }

    public Box UpCollider
    {
        get;
        private set;
    }

    public Box RightCollider
    {
        get;
        private set;
    }

    public Box DownCollider
    {
        get;
        private set;
    }

    public CollisionFlags LeftMaskFlags
    {
        get
        {
            if (!leftMaskComputed)
            {
                field = leftCollisionChecker.GetTouchingFlags(Direction.LEFT);
                leftMaskComputed = true;
            }

            return field;
        }

        private set;
    }

    public bool BlockedUp => UpMaskFlags.CanBlockTheMove(Direction.UP);

    public CollisionFlags UpMaskFlags
    {
        get
        {
            if (!upMaskComputed)
            {
                field = upCollisionChecker.GetTouchingFlags(Direction.UP);
                upMaskComputed = true;
            }

            return field;
        }

        private set;
    }

    public bool BlockedRight => RightMaskFlags.CanBlockTheMove(Direction.RIGHT);

    public CollisionFlags RightMaskFlags
    {
        get
        {
            if (!rightMaskComputed)
            {
                field = rightCollisionChecker.GetTouchingFlags(Direction.RIGHT);
                rightMaskComputed = true;
            }

            return field;
        }

        private set;
    }

    public bool Landed => LandedOnBlock || LandedOnSlope || LandedOnTopLadder || LandedOnLethalSpike || LandedOnNonLethalSpike;

    public CollisionFlags DownMaskFlags
    {
        get
        {
            EnsureFloorContact();
            return field;
        }
        private set;
    }

    public CollisionFlags InnerMaskFlags
    {
        get
        {
            if (!innerMaskComputed)
            {
                innerMaskFlags = innerCollisionChecker.GetCollisionFlags();
                innerMaskComputed = true;
            }

            return innerMaskFlags;
        }
    }

    public bool UseCollisionPlacements
    {
        get;
        private set;
    }

    public bool TouchingLethalSpikeLeft => BlockedLeft && LeftMaskFlags.IsLethalSpike();

    public bool TouchingNonLethalSpikeLeft => BlockedLeft && LeftMaskFlags.IsNonLethalSpike();

    public bool TouchingLethalSpikeUp => BlockedUp && UpMaskFlags.IsLethalSpike();

    public bool TouchingNonLethalSpikeUp => BlockedUp && UpMaskFlags.IsNonLethalSpike();

    public bool TouchingLethalSpikeRight => BlockedRight && RightMaskFlags.IsLethalSpike();

    public bool TouchingNonLethalSpikeRight => BlockedRight && RightMaskFlags.IsNonLethalSpike();

    public bool LandedOnBlock => DownMaskFlags.IsBlock() || (DownMaskFlags & CollisionFlags.MUD) != 0;

    public bool LandedOnLethalSpike => DownMaskFlags.IsLethalSpike() && !DownMaskFlags.IsBlock() && !DownMaskFlags.IsTopLadder();

    public bool LandedOnNonLethalSpike => DownMaskFlags.IsNonLethalSpike() && !DownMaskFlags.IsBlock() && !DownMaskFlags.IsTopLadder();

    public bool LandedOnSlope => DownMaskFlags.IsSlope() && !DownMaskFlags.IsBlock() && !DownMaskFlags.IsTopLadder() && !DownMaskFlags.IsSpike();

    public bool LandedOnTopLadder => DownMaskFlags.IsTopLadder();

    public RightTriangle LandedSlope
    {
        get
        {
            EnsureFloorContact();
            return field;
        }
        private set;
    }

    public bool Underwater => (InnerMaskFlags & CollisionFlags.WATER) != 0;

    // SHIFT1 is shared by top ladders, nonlethal spikes and conveyors.
    // When placements are available, require the two bits on one material.
    public bool TouchingWaterSurface => InnerMaskFlags.IsWaterSurface() &&
        (!UseCollisionPlacements || innerCollisionChecker.HasPlacement(CollisionData.WATER_SURFACE));

    public SpriteCollider(Sprite owner, Box box, bool useCollisionPlacements = false)
        : this(owner, box, 0, 0, useCollisionPlacements)
    {
    }

    public SpriteCollider(Sprite owner, Box box, FixedSingle headheight, FixedSingle legsHeight, bool useCollisionPlacements = false, bool checkCollisionWithWorld = true, bool checkCollisionWithSolidSprites = false)
    {
        this.owner = owner;
        this.box = box;
        UseCollisionPlacements = useCollisionPlacements;
        headHeight = headheight;
        this.legsHeight = legsHeight;
        this.checkCollisionWithWorld = checkCollisionWithWorld;
        this.checkCollisionWithSolidSprites = checkCollisionWithSolidSprites;

        IgnoreSprites = new EntitySet<Sprite>(owner);

        leftCollisionChecker = new LanderCollisionChecker()
        {
            ComputePlacements = useCollisionPlacements,
            CheckWithWorld = checkCollisionWithWorld,
            CheckWithSolidSprites = checkCollisionWithSolidSprites
        };

        upCollisionChecker = new LanderCollisionChecker()
        {
            ComputePlacements = useCollisionPlacements,
            CheckWithWorld = checkCollisionWithWorld,
            CheckWithSolidSprites = checkCollisionWithSolidSprites
        };

        rightCollisionChecker = new LanderCollisionChecker()
        {
            ComputePlacements = useCollisionPlacements,
            CheckWithWorld = checkCollisionWithWorld,
            CheckWithSolidSprites = checkCollisionWithSolidSprites
        };

        downCollisionChecker = new LanderCollisionChecker()
        {
            ComputePlacements = useCollisionPlacements,
            CheckWithWorld = checkCollisionWithWorld,
            CheckWithSolidSprites = checkCollisionWithSolidSprites
        };

        innerCollisionChecker = new LanderCollisionChecker()
        {
            ComputePlacements = useCollisionPlacements,
            CheckWithWorld = checkCollisionWithWorld,
            CheckWithSolidSprites = checkCollisionWithSolidSprites
        };

        UpdateColliders();
    }

    public void ClearIgnoredSprites()
    {
        IgnoreSprites.Clear();
        IgnoreSprites.Add(Owner);
        if (CheckCollisionWithSolidSprites)
            Owner?.AddIgnoredSolidSprites(IgnoreSprites);
    }

    public void AddIgnoredSprite(Sprite sprite)
    {
        IgnoreSprites.Add(sprite);
    }

    private void UpdateColliders()
    {
        var box = this.box.TruncateOrigin();

        FixedSingle riseExtension = checkCollisionWithWorld && !checkCollisionWithSolidSprites &&
            Owner?.UseInclusiveWorldRiseProbes == true ? STEP_SIZE : 0;
        // Extend the top away from the lower side sample, which already includes its last pixel.
        FixedSingle sideTop = box.Mins.Y + headHeight - 1 - riseExtension;
        LeftCollider = ((box.Left, box.Origin.Y), (0, sideTop), (1, box.Maxs.Y - legsHeight - 1));
        UpCollider = ((box.Origin.X, box.Top - 1), (box.Mins.X, 0), (box.Maxs.X + riseExtension, 1));
        RightCollider = ((box.Right + 1, box.Origin.Y), (-1, sideTop), (0, box.Maxs.Y - legsHeight - 1));
        // Native floor checks sample both endpoints, including +halfWidth.
        // A half-open box otherwise misses that final pixel at a platform's left edge.
        FixedSingle floorRightExtension = checkCollisionWithWorld && Owner?.UseInclusiveWorldFloorProbes == true ? STEP_SIZE : 0;
        DownCollider = ((box.Origin.X, box.Bottom), (box.Mins.X, -1), (box.Maxs.X + floorRightExtension, 0));
        downCollisionChecker.UseThreePointFloorProbes = floorRightExtension > 0 &&
            !checkCollisionWithSolidSprites && Owner?.UseThreePointWorldFloorProbes == true;
        if (downCollisionChecker.UseThreePointFloorProbes)
            downCollisionChecker.LethalSpikeFloorInset = Owner.LethalSpikeFloorInset;

        downCollisionChecker.Setup(DownCollider, CollisionFlags.NONE, IgnoreSprites, checkCollisionWithWorld, checkCollisionWithSolidSprites, UseCollisionPlacements);
        upCollisionChecker.Setup(UpCollider, CollisionFlags.TOP_LADDER | CollisionFlags.SLOPE, IgnoreSprites, checkCollisionWithWorld, checkCollisionWithSolidSprites, UseCollisionPlacements);
        var horizontalIgnore = CollisionFlags.TOP_LADDER | (Owner?.GetHorizontalCollisionIgnoreFlags(this) ?? CollisionFlags.NONE);
        leftCollisionChecker.Setup(LeftCollider, horizontalIgnore, IgnoreSprites, checkCollisionWithWorld, checkCollisionWithSolidSprites, UseCollisionPlacements);
        rightCollisionChecker.Setup(RightCollider, horizontalIgnore, IgnoreSprites, checkCollisionWithWorld, checkCollisionWithSolidSprites, UseCollisionPlacements);
        innerCollisionChecker.Setup(box, CollisionFlags.NONE, IgnoreSprites, checkCollisionWithWorld, checkCollisionWithSolidSprites, UseCollisionPlacements);

        leftMaskComputed = upMaskComputed = rightMaskComputed = innerMaskComputed = downMaskComputed = false;
    }

    private void EnsureFloorContact()
    {
        if (downMaskComputed)
            return;

        // A failed sweep can leave its own ignore flags and placements on the
        // checker without changing Box. Probe the original feet with no mask.
        downCollisionChecker.Setup(DownCollider, CollisionFlags.NONE, checkCollisionWithWorld,
            checkCollisionWithSolidSprites, UseCollisionPlacements);
        DownMaskFlags = downCollisionChecker.ComputeLandedState();
        downMaskComputed = true;
        // LandedOnSlope reads the flags above and accepts slope modifier bits.
        LandedSlope = LandedOnSlope ? downCollisionChecker.SlopeTriangle : RightTriangle.EMPTY;
    }

    public void Translate(Vector delta)
    {
        Box += delta;
    }

    public bool MoveContactSolid(Vector dir, Direction masks = Direction.BOTH, CollisionFlags ignore = CollisionFlags.NONE)
    {
        return MoveContactSolid(dir, QUERY_MAX_DISTANCE, masks, ignore);
    }

    public bool MoveContactSolid(Vector dir, FixedSingle maxDistance, Direction masks = Direction.BOTH, CollisionFlags ignore = CollisionFlags.NONE)
    {
        Vector delta1;
        Vector delta2;
        Box lastBox;
        bool contact = false;

        if (dir.X > 0)
        {
            _ = RightMaskFlags; // Preserve the contact before the sweep changes the probe.
            lastBox = rightCollisionChecker.TestBox;
            rightCollisionChecker.IgnoreFlags = ignore | CollisionFlags.LADDER | CollisionFlags.TOP_LADDER | CollisionFlags.WATER | CollisionFlags.WATER_SURFACE |
                (Owner?.GetHorizontalCollisionIgnoreFlags(this) ?? CollisionFlags.NONE);
            if (masks.HasFlag(Direction.RIGHT))
                contact |= rightCollisionChecker.MoveContactSolid(dir, maxDistance);
            else
                rightCollisionChecker.TestBox += dir;

            delta1 = rightCollisionChecker.TestBox.Origin - lastBox.Origin;
        }
        else if (dir.X < 0)
        {
            _ = LeftMaskFlags; // Preserve the contact before the sweep changes the probe.
            lastBox = leftCollisionChecker.TestBox;
            leftCollisionChecker.IgnoreFlags = ignore | CollisionFlags.LADDER | CollisionFlags.TOP_LADDER | CollisionFlags.WATER | CollisionFlags.WATER_SURFACE |
                (Owner?.GetHorizontalCollisionIgnoreFlags(this) ?? CollisionFlags.NONE);
            if (masks.HasFlag(Direction.LEFT))
                contact |= leftCollisionChecker.MoveContactSolid(dir, maxDistance);
            else
                leftCollisionChecker.TestBox += dir;

            delta1 = leftCollisionChecker.TestBox.Origin - lastBox.Origin;
        }
        else
        {
            delta1 = dir;
        }

        if (dir.Y > 0)
        {
            lastBox = downCollisionChecker.TestBox;
            downCollisionChecker.IgnoreFlags = ignore | CollisionFlags.LADDER | CollisionFlags.TOP_LADDER | CollisionFlags.WATER | CollisionFlags.WATER_SURFACE;
            if (masks.HasFlag(Direction.DOWN))
                contact |= downCollisionChecker.MoveContactSolid(dir, maxDistance);
            else
                downCollisionChecker.TestBox += dir;

            delta2 = downCollisionChecker.TestBox.Origin - lastBox.Origin;
        }
        else if (dir.Y < 0)
        {
            _ = UpMaskFlags; // Preserve the contact before the sweep changes the probe.
            lastBox = upCollisionChecker.TestBox;
            upCollisionChecker.IgnoreFlags = ignore | CollisionFlags.LADDER | CollisionFlags.TOP_LADDER | CollisionFlags.WATER | CollisionFlags.WATER_SURFACE;
            if (masks.HasFlag(Direction.UP))
                contact |= upCollisionChecker.MoveContactSolid(dir, maxDistance);
            else
                upCollisionChecker.TestBox += dir;

            delta2 = upCollisionChecker.TestBox.Origin - lastBox.Origin;
        }
        else
        {
            delta2 = delta1;
        }

        var delta = delta1.GetLength(Metric.MAX) < delta2.GetLength(Metric.MAX) ? delta1 : delta2;
        if (delta != Vector.NULL_VECTOR)
            Box += delta;

        return contact;
    }

    public bool MoveContactFloor(CollisionFlags ignore = CollisionFlags.NONE)
    {
        return MoveContactFloor(QUERY_MAX_DISTANCE, ignore);
    }

    public bool MoveContactFloor(FixedSingle maxDistance, CollisionFlags ignore = CollisionFlags.NONE)
    {
        var lastOrigin = downCollisionChecker.TestBox.Origin;

        downCollisionChecker.IgnoreFlags = ignore;
        bool contact = downCollisionChecker.MoveContactFloor(maxDistance);

        var delta = downCollisionChecker.TestBox.Origin - lastOrigin;
        if (delta != Vector.NULL_VECTOR)
            Box += delta;

        return contact;
    }

    public bool TryMoveContactFloor(FixedSingle maxDistance, CollisionFlags ignore = CollisionFlags.NONE)
    {
        var lastOrigin = downCollisionChecker.TestBox.Origin;

        downCollisionChecker.IgnoreFlags = ignore;
        if (downCollisionChecker.TryMoveContactFloor(maxDistance))
        {
            var delta = downCollisionChecker.TestBox.Origin - lastOrigin;
            if (delta != Vector.NULL_VECTOR)
                Box += delta;

            return true;
        }

        return false;
    }

    public bool TryMoveContactFloor(CollisionFlags ignore = CollisionFlags.NONE)
    {
        return TryMoveContactFloor(QUERY_MAX_DISTANCE * FixedSingle.HALF, ignore);
    }

    public bool TryMoveContactSlope(FixedSingle maxDistance, CollisionFlags ignore = CollisionFlags.NONE)
    {
        var lastOrigin = downCollisionChecker.TestBox.Origin;

        downCollisionChecker.IgnoreFlags = ignore;
        if (downCollisionChecker.TryMoveContactSlope(maxDistance))
        {
            var delta = downCollisionChecker.TestBox.Origin - lastOrigin;
            if (delta != Vector.NULL_VECTOR)
                Box += delta;

            return true;
        }

        return false;
    }

    public bool TryMoveContactSlope(CollisionFlags ignore = CollisionFlags.NONE)
    {
        return TryMoveContactSlope(QUERY_MAX_DISTANCE, ignore);
    }

    public bool AdjustOnTheFloor(CollisionFlags ignore = CollisionFlags.NONE)
    {
        return AdjustOnTheFloor(QUERY_MAX_DISTANCE, ignore);
    }

    public bool AdjustOnTheFloor(FixedSingle maxDistance, CollisionFlags ignore = CollisionFlags.NONE)
    {
        var contactDistance = FixedSingle.Min(STEP_SIZE, maxDistance);
        if (ignore == CollisionFlags.NONE && TryAlignToSolidSpriteSurface(Box.Bottom - contactDistance, Box.Bottom + contactDistance))
            return true;

        var lastOrigin = downCollisionChecker.TestBox.Origin;

        downCollisionChecker.IgnoreFlags = ignore;
        bool contact = downCollisionChecker.AdjustOnTheFloor(maxDistance);

        var delta = downCollisionChecker.TestBox.Origin - lastOrigin;
        if (delta != Vector.NULL_VECTOR)
            Box += delta;

        return contact;
    }

    internal bool TryAlignToSolidSpriteSurface(FixedSingle firstY, FixedSingle lastY)
    {
        if (checkCollisionWithWorld || !checkCollisionWithSolidSprites ||
            !downCollisionChecker.TryGetSolidSpriteSurface(Box, firstY, lastY, out var surfaceY))
            return false;

        Translate((0, surfaceY - Box.Bottom));
        return true;
    }

    public bool AdjustOnTheLadder()
    {
        if (!UseCollisionPlacements)
            return false;

        if (LandedOnTopLadder)
        {
            foreach (var placement in downCollisionChecker.Placements)
            {
                if (placement.CollisionData == CollisionData.TOP_LADDER)
                {
                    var placementBox = placement.ObstableBox;
                    var delta = placementBox.Left - box.Left + (MAP_SIZE - box.Width) * 0.5;

                    if (delta != 0)
                        Box += delta * Vector.RIGHT_VECTOR;

                    return true;
                }
            }
        }
        else
        {
            _ = UpMaskFlags; // Populates the ladder placements on demand.
            foreach (var placement in upCollisionChecker.Placements)
            {
                if (placement.CollisionData == CollisionData.LADDER)
                {
                    var placementBox = placement.ObstableBox;
                    var delta = placementBox.Left - box.Left + (MAP_SIZE - box.Width) * 0.5;

                    if (delta != 0)
                        Box += delta * Vector.RIGHT_VECTOR;

                    return true;
                }
            }
        }

        return false;
    }
}
