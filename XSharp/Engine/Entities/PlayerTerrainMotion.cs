using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

using static XSharp.Engine.Consts;

namespace XSharp.Engine.Entities;

public partial class Player
{
    // X1 $84:9242, X3 $04:C17B. The first supporting probe wins. Only
    // the centre can land on a slope, even when the feet span two tiles.
    private CollisionData FootMaterial(bool resolveSlopeBase = false)
    {
        if (NoClip || Static || !CheckCollisionWithWorld || OnLadder ||
            Velocity.Y < 0 || HasSolidContact(Direction.DOWN))
            return CollisionData.NONE;

        var box = CollisionBox;
        int y = (box.Bottom - WORLD_OFFSET.Y).Floor();
        int x = (box.Origin.X - WORLD_OFFSET.X).Floor();
        var layout = Engine.World.ForegroundLayout;
        // X1 $84:9832..9845 and X2 $08:D451 publish the cell above
        // a $39/$3A base before testing for a center or edge probe.
        // Floor effects still use the lower material for belt direction.
        CollisionData Support(CollisionData lower, int column) =>
            (resolveSlopeBase && lower is CollisionData.UP_SLOPE_BASE or CollisionData.DOWN_SLOPE_BASE) ||
            (Physics is MegaManX2PhysicsProfile && lower is CollisionData.SLIPPERY_UP_SLOPE_BASE or CollisionData.SLIPPERY_SLOPE_BASE)
                ? layout.GetMapAtCell((y >> 4) - 1, column)?.CollisionData ?? CollisionData.NONE
                : lower;
        var surface = layout.GetMapAtCell(y >> 4, x >> 4)?.CollisionData ?? CollisionData.NONE;
        if (surface.IsMud()) return surface;
        if (surface.IsSolidBlock() && (y & 15) == 0)
        {
            // X3 $04:C892 redispatches the center to the cell above a base.
            // A slope of height 16 still owns this foot, even though the
            // exclusive bottom is already in the next row.
            if (Physics is MegaManX3PhysicsProfile or MegaManX2PhysicsProfile &&
                surface is CollisionData.UP_SLOPE_BASE or CollisionData.DOWN_SLOPE_BASE or
                    CollisionData.SLIPPERY_UP_SLOPE_BASE or CollisionData.SLIPPERY_SLOPE_BASE &&
                TrySampleSlope(WorldCollider, 0, out var slope, out var correction) && correction == 0)
                return slope;
            return Support(surface, x >> 4);
        }
        if (surface.IsSlope() && SnesSlopeSurface.TryGetHeight(surface, x & 15, out int height) && (y & 15) == height)
            return surface;

        if ((y & 15) != 0) return CollisionData.NONE;
        int leftColumn = (box.Left - WORLD_OFFSET.X).Floor() >> 4;
        var left = layout.GetMapAtCell(y >> 4, leftColumn)?.CollisionData ?? CollisionData.NONE;
        if (left.IsSolidBlock() || left.IsMud()) return Support(left, leftColumn);
        int rightColumn = (box.Right - WORLD_OFFSET.X).Floor() >> 4;
        var right = layout.GetMapAtCell(y >> 4, rightColumn)?.CollisionData ?? CollisionData.NONE;
        return right.IsSolidBlock() || right.IsMud() ? Support(right, rightColumn) : CollisionData.NONE;
    }

    private int iceSlopeSpeed, iceFloorSpeed;

    private bool SinkingInMud
    {
        get
        {
            if (!CheckCollisionWithWorld) return false;
            var box = CollisionBox;
            int x = (box.Origin.X - WORLD_OFFSET.X).Floor() >> 4;
            int y = (box.Bottom - WORLD_OFFSET.Y).Floor();
            var layout = Engine.World.ForegroundLayout;
            return layout.GetMapAtCell(y >> 4, x)?.CollisionData.IsMud() == true ||
                (y & 15) == 0 && layout.GetMapAtCell((y - 1) >> 4, x)?.CollisionData.IsMud() == true;
        }
    }

    // $84:92AC tests the leading side only on a whole-pixel step. $84:93FF
    // averages integer X toward the previous position, leaving fractions alone.
    private void ApplyMudResistance(Vector before)
    {
        int dx = Origin.X.Floor() - before.X.Floor();
        if (dx == 0 || NoClip || Static || !CheckCollisionWithWorld) return;
        var box = CollisionBox;
        int x = ((dx > 0 ? box.Right : box.Left) - WORLD_OFFSET.X).Floor() >> 4;
        int y = (box.Bottom - WORLD_OFFSET.Y).Floor();
        var layout = Engine.World.ForegroundLayout;
        if (layout.GetMapAtCell((y - 8) >> 4, x)?.CollisionData.IsMud() == true ||
            layout.GetMapAtCell((y - 16) >> 4, x)?.CollisionData.IsMud() == true ||
            layout.GetMapAtCell((y - 26) >> 4, x)?.CollisionData.IsMud() == true)
            Origin -= (dx - dx / 2, 0);
    }

    // $04:C5EB keeps existing level drift, otherwise it transfers the
    // remaining slope term or takes VX. $04:C767/C7D6 rearm the slope.
    private void SampleIce(CollisionData surface)
    {
        if (surface.IsSlipperySlope())
        {
            int shape = (int)surface & 0x3F;
            int sign = shape is 1 or 2 or >= 5 and <= 8 ? -1 : 1;
            iceSlopeSpeed = System.Math.Clamp(iceSlopeSpeed + sign * 1024, -1024, 1024);
            iceFloorSpeed = 0;
        }
        else if (surface.IsSlipperyFloor())
        {
            if (iceFloorSpeed == 0)
                iceFloorSpeed = iceSlopeSpeed != 0 ? iceSlopeSpeed : (int)(Velocity.X * 256);
            iceSlopeSpeed = 0;
        }
        else if (surface != CollisionData.NONE)
            iceSlopeSpeed = iceFloorSpeed = 0;
    }

    // $08:C624 / $04:B876 apply slope drift separately from walk speed.
    private int IceDisplacement(Vector before)
    {
        if (iceSlopeSpeed == 0 && iceFloorSpeed == 0)
            return 0;
        if (NoClip || Static || OnLadder || !CheckCollisionWithWorld)
        {
            iceSlopeSpeed = iceFloorSpeed = 0;
            return 0;
        }

        iceSlopeSpeed -= System.Math.Clamp(iceSlopeSpeed, -8, 8);
        if (iceFloorSpeed == 0)
            return iceSlopeSpeed;

        int dx = Origin.X.Floor() - before.X.Floor();
        int positiveLoss = dx == 0 ? 15 : 16;
        int negativeLoss = 16;
        if (Physics is MegaManX3PhysicsProfile)
        {
            // $04:B892 adds the slope term first. $04:B8AC tests the sign
            // of the wrapped word and preserves SBC carry in both ADCs.
            ushort previous = unchecked((ushort)before.X.Floor());
            ushort current = unchecked((ushort)(Origin.X + FixedSingle.FromSubpixels(iceSlopeSpeed)).Floor());
            dx = unchecked((short)(current - previous));
            int carry = current >= previous ? 1 : 0;
            positiveLoss = 16 - carry;
            negativeLoss = 16 + carry;
        }
        if (iceFloorSpeed > 0)
            iceFloorSpeed = dx > 0 ? 0 : System.Math.Max(0, iceFloorSpeed - positiveLoss);
        else
            iceFloorSpeed = dx < 0 ? 0 : System.Math.Min(0, iceFloorSpeed + negativeLoss);
        return iceSlopeSpeed + iceFloorSpeed;
    }

    // $84:98FA / $08:D557 / $04:C92A displace after the floor
    // correction. The quarter slopes at $84:977D use a whole pixel.
    private int ConveyorDisplacement(CollisionData surface) => Physics is MegaManX3PhysicsProfile
        ? X3ProjectileTerrain.ConveyorDisplacement(surface)
        : surface switch
        {
            CollisionData.LEFT_CONVEYOR => -128,
            CollisionData.RIGHT_CONVEYOR => 128,
            >= CollisionData.LEFT_CONVEYOR_SLOPE_16_12 and <= CollisionData.LEFT_CONVEYOR_SLOPE_4_0 => -256,
            >= CollisionData.RIGHT_CONVEYOR_SLOPE_12_16 and <= CollisionData.RIGHT_CONVEYOR_SLOPE_0_4 => 256,
            _ => 0
        };

    /// <summary>Allow the encounter that owns a waiting player to run only
    /// the belt pass, after checking its approach condition.</summary>
    public bool TryAdvanceEncounterConveyor(Entity owner, Direction direction)
    {
        if (!IsEncounterHeldBy(owner)) return false;
        int push = ConveyorDisplacement(FootMaterial());
        if (push == 0 || direction != (push > 0 ? Direction.RIGHT : Direction.LEFT)) return false;
        var before = Origin.X;
        ApplyFloorDisplacement(push);
        return push > 0 ? Origin.X > before : Origin.X < before;
    }

    // X2 $08:9481 consumes the last slope sample before $00:CF10.
    // Include it in the same sweep for normal actions and $5C/$5E.
    private void IntegratePlayerMotion()
    {
        if (Physics is MegaManX2PhysicsProfile && iceSlopeSpeed != 0 && !Engine.Paused)
            AddExternalVelocity((FixedSingle.FromSubpixels(IceDisplacement(Origin)), 0));
        base.DoPhysics();
    }

    private void ApplyFloorMotion(Vector before)
    {
        ApplyMudResistance(before);
        // X3 $04:806E integrates the previous visit's drift before the
        // late $00:D9F7 terrain pass samples the destination for next time.
        bool x3 = Physics is MegaManX3PhysicsProfile;
        if (x3)
            ApplyFloorDisplacement(IceDisplacement(before));

        var surface = FootMaterial();
        int push = ConveyorDisplacement(surface);
        if (!x3 && surface.IsSlipperyFloor() && Velocity.X != 0 &&
            Origin.X != before.X && (Origin.X > before.X) == (Velocity.X > 0))
        {
            // Preserve the driven X1/X2 speed without adding it to the walk.
            iceFloorSpeed = (int)(Velocity.X * 256);
            iceSlopeSpeed = 0;
        }
        else
        {
            SampleIce(surface);
            if (!x3 && (Physics is not MegaManX2PhysicsProfile || iceSlopeSpeed == 0))
                push += IceDisplacement(before);
        }
        if (surface.IsMud())
        {
            // $84:992C / $08:D589 / $04:C95C add $20 to the Y fraction.
            // The next solid tile terminates the descent.
            Origin += (0, FixedSingle.FromSubpixels(32));
            return;
        }
        ApplyFloorDisplacement(push);
    }

    private void ApplyFloorDisplacement(int push)
    {
        if (push == 0) return;

        var delta = Move(WorldCollider, (FixedSingle.FromSubpixels(push), 0), true, false);
        if (CheckCollisionWithSolidSprites)
            delta = Move(SpriteCollider, delta, true, false);
        var next = Origin + delta;
        OnBeforeMove(ref next);
        Origin = next;
    }
}
