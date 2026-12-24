using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

using static XSharp.Engine.Consts;

namespace XSharp.Engine.Entities;

public partial class Player
{
    // X1 $84:9242, X3 $04:C17B. The first supporting probe wins. Only
    // the centre can land on a slope, even when the feet span two tiles.
    private CollisionData FootMaterial()
    {
        if (NoClip || Static || !CheckCollisionWithWorld || OnLadder ||
            Velocity.Y < 0 || HasSolidContact(Direction.DOWN))
            return CollisionData.NONE;

        var box = CollisionBox;
        int y = (box.Bottom - WORLD_OFFSET.Y).Floor();
        int x = (box.Origin.X - WORLD_OFFSET.X).Floor();
        var layout = Engine.World.ForegroundLayout;
        var surface = layout.GetMapAtCell(y >> 4, x >> 4)?.CollisionData ?? CollisionData.NONE;
        if (surface.IsMud()) return surface;
        if (surface.IsSolidBlock() && (y & 15) == 0)
            return surface;
        if (surface.IsSlope() && SnesSlopeSurface.TryGetHeight(surface, x & 15, out int height) && (y & 15) == height)
            return surface;

        if ((y & 15) != 0) return CollisionData.NONE;
        var left = layout.GetMapAtCell(y >> 4, (box.Left - WORLD_OFFSET.X).Floor() >> 4)?.CollisionData ?? CollisionData.NONE;
        if (left.IsSolidBlock() || left.IsMud()) return left;
        var right = layout.GetMapAtCell(y >> 4, (box.Right - WORLD_OFFSET.X).Floor() >> 4)?.CollisionData ?? CollisionData.NONE;
        return right.IsSolidBlock() || right.IsMud() ? right : CollisionData.NONE;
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

    // $08:C624 / $04:B876 apply slope drift separately from walk speed.
    // $04:B8AC also integrates the stored velocity from level ice.
    private int IceDisplacement(CollisionData surface, Vector before)
    {
        if (iceSlopeSpeed == 0 && iceFloorSpeed == 0 && ((int)surface & 128) == 0)
            return 0;
        if (surface.IsSlipperySlope())
        {
            int shape = (int)surface & 0x3F;
            int sign = shape is 1 or 2 or >= 5 and <= 8 ? -1 : 1;
            iceSlopeSpeed = System.Math.Clamp(iceSlopeSpeed + sign * 1024, -1024, 1024);
            iceFloorSpeed = 0;
        }
        else if (surface.IsSlipperyFloor())
        {
            // The walking controller can clear VX before the stop tick.
            // Remember the last driven speed, without adding it to the walk.
            if (Velocity.X != 0 && Origin.X != before.X && (Origin.X > before.X) == (Velocity.X > 0))
            {
                iceFloorSpeed = (int)(Velocity.X * 256);
                iceSlopeSpeed = 0;
                return 0;
            }
            if (iceFloorSpeed == 0)
                iceFloorSpeed = iceSlopeSpeed != 0 ? iceSlopeSpeed : (int)(Velocity.X * 256);
            iceSlopeSpeed = 0;
        }
        else if (surface != CollisionData.NONE || NoClip || Static || OnLadder || !CheckCollisionWithWorld)
        {
            iceSlopeSpeed = iceFloorSpeed = 0;
            return 0;
        }

        if (iceSlopeSpeed != 0)
            iceSlopeSpeed -= System.Math.Clamp(iceSlopeSpeed, -8, 8);

        int dx = Origin.X.Floor() - before.X.Floor();
        if (iceFloorSpeed > 0)
            // The carry from the integer X subtraction survives until ADC #$FFF0.
            iceFloorSpeed = dx > 0 ? 0 : System.Math.Max(0, iceFloorSpeed - (dx == 0 ? 15 : 16));
        else if (iceFloorSpeed < 0)
            iceFloorSpeed = dx < 0 ? 0 : System.Math.Min(0, iceFloorSpeed + 16);
        return iceSlopeSpeed + iceFloorSpeed;
    }

    // $84:98FA / $08:D557 / $04:C92A displace after the floor
    // correction. The quarter slopes at $84:977D use a whole pixel.
    private static int ConveyorDisplacement(CollisionData surface) => surface switch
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

    private void ApplyFloorMotion(Vector before)
    {
        ApplyMudResistance(before);
        var surface = FootMaterial();
        int push = ConveyorDisplacement(surface) + IceDisplacement(surface, before);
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
