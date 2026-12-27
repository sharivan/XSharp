using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Engine.Consts;
using static XSharp.Engine.Functions;

namespace XSharp.Engine.Entities;

public partial class Player
{
    // X1 $84:9242 and X2 $08:D26A resolve the integer foot sample
    // before the fall controller reads the saved floor bit next update.
    // X2 can also touch down on the last update of a slide kick.
    // A walking step still needs immediate support.
    private bool DeferSlopeContact => Physics.UseOriginalSlopeContact &&
        (Physics is StrictMegaManXPhysicsProfile || Physics is MegaManX2PhysicsProfile && Falling ||
         X2SlideKickFloorProbe);

    private bool X2SlideKickFloorProbe => Physics is MegaManX2PhysicsProfile &&
        wallKickFromSlide && GoingUp && !WallJumping && Velocity.Y > 0;

    // A side probe can report a block even when the center is already on the slope.
    // With no requested motion, floor snapping would pull the player up to the neighboring tile.
    private bool HasSlopeSupportForFloorAdjustment =>
        Physics.UseOriginalSlopeContact && worldCollider != null &&
        (worldCollider.LandedOnSlope ||
         RequestedPhysicsOrigin == Origin && (Standing || Walking) &&
         TrySampleSlope(worldCollider, 0, out _, out var correction) && correction == 0);

    // $84:935D maps all twelve slope side handlers to LDA00/RTS at977A.
    protected internal override CollisionFlags GetHorizontalCollisionIgnoreFlags(SpriteCollider collider)
        => Physics.UseOriginalSlopeContact && collider == worldCollider
            ? CollisionFlags.SLOPE : base.GetHorizontalCollisionIgnoreFlags(collider);

    protected override bool TryGetSlopeMotion(SpriteCollider collider, FixedSingle dx, out Vector motion)
    {
        motion = (dx, 0);
        // A side probe can touch the incline before the falling center does.
        // Let the vertical sweep integrate the fall once, without walking downhill.
        if (DeferSlopeContact &&
            collider == worldCollider && collider.LandedOnSlope && Falling && Velocity.Y > 0 && !WasLanded)
            return true;
        if (!Physics.UseOriginalSlopeContact || collider != worldCollider || Velocity.Y != 0 ||
            !(Walking || Standing || Dashing || PostDashing))
            return false;

        if (TrySampleSlope(collider, dx, out var material, out var correction))
        {
            // A diagonal sweep against a wall can shorten both axes. X2
            // resolves X first, then writes only integer Y ($08:D2AC).
            // The final center probe must keep the incoming Y fraction.
            if (dx == 0 && Physics is MegaManX2PhysicsProfile && resolvedWallContact != Direction.NONE)
                correction += FixedSingle.FromRawValue((int)RequestedPhysicsOrigin.Y.RawFracPart) -
                    FixedSingle.FromRawValue((int)collider.Box.Origin.Y.RawFracPart);
            motion = (dx, correction);
            return true;
        }
        // The center can move from the last slope sample onto a level tile in
        // one update. Follow its surface within the same grounded probe range.
        if (dx != 0 && material.IsSolidBlock() && correction > 0 &&
            correction <= (collider.Underwater ? 6 : 4) &&
            TrySampleSlope(collider, 0, out _, out var currentCorrection) && currentCorrection == 0)
        {
            motion = (dx, correction);
            return true;
        }
        // At a descending lip the center has left the slope but the rear
        // foot can still reach the solid base. Only follow it within the
        // grounded probe depth, preserving the fractional Y coordinate.
        if (Physics is StrictMegaManXPhysicsProfile && dx != 0 && material == CollisionData.NONE &&
            collider.LandedOnSlope && TrySampleSlope(collider, 0, out _, out var oldCorrection) && oldCorrection == 0)
        {
            int reach = collider.Underwater ? 6 : 4;
            var rear = dx > 0 ? collider.DownCollider.Left : collider.DownCollider.Right - 1;
            var point = new Vector((rear + dx).Floor(), collider.Box.Bottom.Floor() + reach);
            var surface = Engine.World.ForegroundLayout.GetMapFrom(point)?.CollisionData;
            var distance = GetMapBoundingBox(GetMapCellFromPos(point)).Top - collider.Box.Bottom.Floor();
            if (surface is CollisionData.DOWN_SLOPE_BASE or CollisionData.UP_SLOPE_BASE or CollisionData.SLIPPERY_UP_SLOPE_BASE or CollisionData.SLIPPERY_SLOPE_BASE &&
                distance > 0 && distance <= reach)
            {
                motion = (dx, distance);
                return true;
            }
        }
        return collider.LandedOnSlope;
    }

    // X3 $04:C17B still probes the center first on a stationary update.
    // A falling sweep can stop on an outer probe before the center reaches
    // the slope. Re-evaluate with grounded reach and preserve the Y fraction.
    private void ResolveRestingSlopeSupport()
    {
        if (Physics is not MegaManX3PhysicsProfile || !Standing || !CheckCollisionWithWorld ||
            NoClip || Static || Velocity != Vector.NULL_VECTOR || HasSolidContact(Direction.DOWN) ||
            CheckCollisionWithSolidSprites && SpriteCollider.Landed)
            return;

        var collider = WorldCollider;
        if (collider.Landed && !collider.BlockedUp &&
            TrySampleSlope(collider, 0, out _, out var correction) && correction != 0 &&
            correction < (collider.Underwater ? 6 : 4))
            Origin += (0, correction);
    }

    private void ResolveX2WallKickSlopeSupport()
    {
        if (!X2SlideKickFloorProbe || !UsesOriginalFloorTiming || !CheckCollisionWithWorld ||
            Static || NoClip || WasLanded || Physics.WallSlideFloorSnapDistance == 0 ||
            HasSolidContact(Direction.DOWN) || CheckCollisionWithSolidSprites && SpriteCollider.Landed)
            return;

        // $08:BA57 clears +$2F and $08:9B7A returns to jump without setting
        // it. On the first downward step $08:CDE4 still adds six pixels.
        // The sample is one-based and must exceed the height ($08:D27B).
        // The collider bottom already points one pixel past the native foot.
        int reach = Physics.WallSlideFloorSnapDistance - 1;
        if (TrySampleSlope(WorldCollider, 0, out _, out var correction, reach) && correction >= 0)
        {
            Origin += (0, correction);
            WasLanded = true;
        }
    }

    private bool TrySampleSlope(SpriteCollider collider, FixedSingle dx, out CollisionData material,
        out FixedSingle correction, int? probeReach = null)
    {
        material = CollisionData.NONE;
        correction = 0;
        // $84:9242..92AB marks only the center probe for slope contact. The
        // side probes may support blocks, but must not lift X onto a slope.
        // Grounded probing extends by four pixels (six in the native water mode).
        int reach = probeReach ?? (collider.Underwater ? 6 : 4);
        var point = new Vector((collider.Box.Origin.X + dx).Floor(), collider.Box.Bottom.Floor() + reach);
        var map = Engine.World.ForegroundLayout.GetMapFrom(point);
        if (map?.CollisionData is CollisionData.UP_SLOPE_BASE or CollisionData.DOWN_SLOPE_BASE or CollisionData.SLIPPERY_UP_SLOPE_BASE or CollisionData.SLIPPERY_SLOPE_BASE)
        {
            point -= (0, MAP_SIZE);
            map = Engine.World.ForegroundLayout.GetMapFrom(point);
        }
        if (map == null) return false;
        material = map.CollisionData;
        var cell = GetMapBoundingBox(GetMapCellFromPos(point));
        var distanceToTileTop = cell.Top - collider.Box.Bottom.Floor();
        int pixelX = (int)(point.X - cell.Left);
        if (!SnesSlopeSurface.TryGetHeight(material, pixelX, out int height))
        {
            correction = distanceToTileTop;
            return false;
        }
        // The integer correction preserves the incoming fractional Y byte.
        // A slope underneath the leading edge cannot replace center support.
        correction = distanceToTileTop + height;
        return correction.Abs <= reach;
    }
}
