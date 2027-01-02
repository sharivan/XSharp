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
        (Physics is StrictMegaManXPhysicsProfile || Physics is MegaManX2PhysicsProfile && (Falling || TakingDamage && UsesX23RecoilClock) ||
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
        // X2 $08:9A4D still integrates recoil on a slope. Do not add
        // a diagonal walking displacement before the vertical probe.
        if (collider == worldCollider && collider.LandedOnSlope && TakingDamage &&
            Physics is MegaManX2PhysicsProfile && UsesX23RecoilClock)
            return true;
        bool burner = Physics is MegaManX2PhysicsProfile && sceneControlPrepared && sceneControlPose == PlayerState.DASH;
        if (!Physics.UseOriginalSlopeContact || collider != worldCollider || (Velocity.Y != 0 && !burner) ||
            !(Walking || Standing || Dashing || PostDashing))
            return false;

        int reach = collider.Underwater || Physics is MegaManX2PhysicsProfile && iceSlopeSpeed != 0 ? 6 : 4;
        if (TrySampleSlope(collider, dx, out var material, out var correction, reach))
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
            correction <= reach &&
            TrySampleSlope(collider, 0, out _, out var currentCorrection) && currentCorrection == 0)
        {
            motion = (dx, correction);
            return true;
        }
        // At a descending lip the center has left the slope but the rear
        // foot can still reach the solid base. Only follow it within the
        // grounded probe depth, preserving the fractional Y coordinate.
        if ((Physics is StrictMegaManXPhysicsProfile || Physics is MegaManX2PhysicsProfile && iceSlopeSpeed != 0) &&
            dx != 0 && material == CollisionData.NONE &&
            collider.LandedOnSlope && TrySampleSlope(collider, 0, out _, out var oldCorrection) && oldCorrection == 0)
        {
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

    // If the center hasn't penetrated the incline, the outer probes
    // still see $39/$3A as flat support ($08:D461..D4E8). The one-based
    // probe clears the overlap but leaves +$2F clear for the next visit.
    [XSharp.Serialization.NamedSnapshotOnly] private long x2RecoilFloorReachFrame = -1;

    private bool ResolveX2RecoilEdge(SpriteCollider collider)
    {
        var box = collider.Box;
        int y = box.Bottom.Floor();
        int column = box.Origin.X.Floor() >> 4;
        bool BaseAt(int x) => (x >> 4) != column &&
            Engine.World.ForegroundLayout.GetMapAtCell(y >> 4, x >> 4)?.CollisionData is
                CollisionData.UP_SLOPE_BASE or CollisionData.DOWN_SLOPE_BASE or
                CollisionData.SLIPPERY_UP_SLOPE_BASE or CollisionData.SLIPPERY_SLOPE_BASE;
        if (!BaseAt(box.Left.Floor()) && !BaseAt(box.Right.Floor())) return false;
        collider.Translate((0, -(y & (MAP_SIZE - 1)) - 1));
        // The edge restores the center probe's reach before +$5E
        // acknowledges support. The next step still integrates the old VY.
        x2RecoilFloorReachFrame = FrameCounter + 1;
        return true;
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
}
