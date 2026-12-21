using XSharp.Engine.Entities;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Engine.Consts;
using static XSharp.Engine.Functions;

namespace XSharp.Engine.Collision;

public class PixelCollisionChecker : CollisionChecker
{
    public PixelCollisionChecker()
    {
    }

    protected override CollisionFlags GetCollisionVectorFlags()
    {
        Vector vec = TestVector.RoundToFloor();
        CollisionFlags result = CollisionFlags.NONE;

        if (CheckWithWorld)
        {
            foreach (var pose in World.ForegroundLayout.StaticPoses)
                foreach (var obstacle in pose.PlacedBoxes)
                {
                    var flags = TestCollision(obstacle, CollisionData.SOLID, vec, ComputePlacements ? placements : null, ref slopeTriangle, IgnoreFlags);
                    result |= flags;
                }
            Map map = World.ForegroundLayout.GetMapFrom(vec);
            if (map != null)
            {
                Box mapBox = GetMapBoundingBox(GetMapCellFromPos(vec));
                CollisionData collisionData = map.CollisionData;

                CollisionFlags collisionResult = TestCollision(mapBox, collisionData, vec, ComputePlacements ? placements : null, ref slopeTriangle, IgnoreFlags);
                if (collisionResult != CollisionFlags.NONE)
                    result |= collisionResult;
            }
        }

        if (CheckWithSolidSprites)
        {
            resultSet.Clear();
            Engine.partition.Query(resultSet, vec);
            foreach (var entity in resultSet)
            {
                if (entity is Sprite sprite && sprite.CollisionData.IsSolidBlock() && !IgnoreSprites.Contains(sprite))
                {
                    var hitbox = sprite.Hitbox.RoundOriginToFloor();
                    var collisionData = sprite.CollisionData;
                    CollisionFlags collisionResult = TestCollision(hitbox, collisionData, vec, ComputePlacements ? placements : null, ref slopeTriangle, IgnoreFlags);
                    if (collisionResult == CollisionFlags.NONE)
                        continue;

                    result |= collisionResult;
                }
            }
        }

        return result;
    }

    protected override CollisionFlags GetCollisionBoxFlags()
    {
        Box box = TestBox.RoundOriginToFloor();
        CollisionFlags result = CollisionFlags.NONE;
        if (CheckWithWorld)
        {
            var layout = World.ForegroundLayout;
            Cell start = GetMapCellFromPos(box.LeftTop);
            Cell end = GetMapCellFromPos(box.RightBottom);
            int lastRow = layout.MapRowCount - 1, lastCol = layout.MapColCount - 1;
            int startRow = System.Math.Min(System.Math.Max(start.Row, 0), lastRow);
            int startCol = System.Math.Min(System.Math.Max(start.Col, 0), lastCol);
            int endRow = System.Math.Min(System.Math.Max(end.Row, 0), lastRow);
            int endCol = System.Math.Min(System.Math.Max(end.Col, 0), lastCol);

            foreach (var pose in layout.StaticPoses)
                foreach (var obstacle in pose.PlacedBoxes)
                {
                    var flags = TestCollision(obstacle, CollisionData.SOLID, box, ComputePlacements ? placements : null, ref slopeTriangle, IgnoreFlags);
                    result |= flags;
                }
            for (int row = startRow; row <= endRow; row++)
            {
                for (int col = startCol; col <= endCol; col++)
                {
                    Map map = layout.GetMapAtCell(row, col);
                    if (map != null)
                    {
                        Box mapBox = GetMapBoundingBox(row, col);
                        CollisionData collisionData = map.CollisionData;

                        CollisionFlags collisionResult = TestCollision(mapBox, collisionData, box, ComputePlacements ? placements : null, ref slopeTriangle, IgnoreFlags);
                        if (collisionResult == CollisionFlags.NONE)
                            continue;

                        result |= collisionResult;
                    }
                }
            }
        }

        if (CheckWithSolidSprites)
        {
            resultSet.Clear();
            Engine.partition.Query(resultSet, box);
            foreach (var entity in resultSet)
            {
                if (entity is Sprite sprite && sprite.CollisionData.IsSolidBlock() && !IgnoreSprites.Contains(sprite))
                {
                    var hitbox = sprite.Hitbox.RoundOriginToFloor();
                    CollisionFlags collisionResult = TestCollision(hitbox, sprite.CollisionData, box, ComputePlacements ? placements : null, ref slopeTriangle, IgnoreFlags);
                    if (collisionResult == CollisionFlags.NONE)
                        continue;

                    result |= collisionResult;
                }
            }
        }

        return result;
    }

    // Warning! It can be terribly slow if you use small steps. Recommended step size is 1 (one pixel).
    public bool MoveContactSolid(Vector dir, FixedSingle maxDistance)
    {
        var direction = dir.GetDirection();
        var deltaDir = GetStepVector(dir, STEP_SIZE);
        var startBox = TestBox;

        bool contact = false;
        var distance = STEP_SIZE;
        TestBox = startBox + deltaDir.TruncFracPart();
        int i = 1;
        for (; distance <= maxDistance; i++, distance += STEP_SIZE, TestBox = startBox + (deltaDir * i).TruncFracPart())
        {
            if (GetCollisionFlags().CanBlockTheMove(direction))
            {
                contact = true;
                break;
            }
        }

        TestBox = startBox + (deltaDir * (i - 1)).TruncFracPart();
        return contact;
    }

    public CollisionFlags GetTouchingFlags(Direction direction)
    {
        Vector dir = Vector.NULL_VECTOR;

        if ((direction & Direction.LEFT) != 0)
            dir += STEP_LEFT_VECTOR;
        else if ((direction & Direction.RIGHT) != 0)
            dir += STEP_RIGHT_VECTOR;

        if ((direction & Direction.UP) != 0)
            dir += STEP_UP_VECTOR;
        else if ((direction & Direction.DOWN) != 0)
            dir += STEP_DOWN_VECTOR;

        TestBox += dir;
        var flags = GetCollisionFlags();
        TestBox -= dir;

        return flags;
    }
}