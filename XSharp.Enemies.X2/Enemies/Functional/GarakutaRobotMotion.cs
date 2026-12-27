using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>X2 USA $07:A3D5..A60D. Body movement and split/rebuild scheduling;
/// the host supplies the global logic counter, terrain and projectile allocator.</summary>
[XSharp.Serialization.Serializable]
internal sealed class GarakutaRobotMotion
{
    private static readonly byte[] LayerHealth = [6, 6, 10];
    private static readonly byte[] LayerAnimation = [2, 3, 1];
    private static readonly byte[] LayerWait = [0, 90, 75, 60];
    internal Vector Origin
    {
        get; private set;
    }
    internal Vector Velocity => (FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(-upward));
    internal Direction Facing { get; private set; } = Direction.LEFT;
    internal NativeSpriteAnimation Animation { get; } = new();
    internal byte Mode
    {
        get; private set;
    }
    internal byte Step
    {
        get; private set;
    }
    internal byte Layer
    {
        get; private set;
    }
    internal byte Remaining
    {
        get; private set;
    }
    internal byte SpawnIndex
    {
        get; private set;
    }
    internal byte Health { get; private set; } = 6;
    internal byte Gravity { get; private set; } = 64;
    internal byte Contact
    {
        get; private set;
    }
    internal bool Hidden
    {
        get; private set;
    }
    internal int Age
    {
        get; private set;
    }
    private short horizontal, upward;
    private int pursuitDirection = 1;

    internal GarakutaRobotMotion(Vector origin)
    {
        Origin = origin;
        Set(2);
    }

    // $07:A48E enters the release routine without breaking another layer.
    internal void RetireForCamera() => Mode = 4;

    /// <returns>True on the terminal third break. Each earlier break starts another body layer.</returns>
    internal bool BreakLayer()
    {
        if (Mode == 4)
            return true;
        Layer++;
        if (Layer == 3)
        {
            Mode = 4;
            Health = 0;
            Remaining = 60;
            Set(0);
            return true;
        }
        Health = LayerHealth[Layer];
        Remaining = LayerWait[Layer];
        Set(LayerAnimation[Layer]);
        return false;
    }

    internal void Advance(int playerX, byte logicCounter, Func<Vector, CollisionData> terrain,
        Func<byte, bool> allocatePiece, Func<bool> bothArrived, Action removePieces)
    {
        Age++;
        if (Mode == 0)
        {
            pursuitDirection = playerX >= Origin.X.Floor() ? 1 : -1;
            Mode = 2;
            return;
        }
        if (Mode != 2)
            return;
        switch (Step)
        {
            case 0:
                if (Layer != 0)
                {
                    if (Remaining != 0)
                        Remaining--;
                    else
                    {
                        Step = 2;
                        SpawnIndex = 0;
                    }
                }
                break;
            case 2:
                if (allocatePiece((byte) ((Layer - 1) * 2 + SpawnIndex)) && ++SpawnIndex == 2)
                {
                    Health = 127;
                    Hidden = true;
                    Step = 4;
                }
                break;
            case 4:
                if (bothArrived())
                {
                    removePieces();
                    Step = 6;
                }
                break;
            case 6:
                Layer--;
                Health = LayerHealth[Layer];
                Set(LayerAnimation[Layer]);
                Remaining = 90;
                Hidden = false;
                Step = 0;
                break;
        }
        // $07:A599 uses the global counter, including while the body flickers.
        if ((logicCounter & 63) == 0)
            pursuitDirection = playerX >= Origin.X.Floor() ? 1 : -1;
        Facing = pursuitDirection > 0 ? Direction.RIGHT : Direction.LEFT;
        horizontal = (short) (pursuitDirection * 128);
        upward = unchecked((short) (upward - Gravity));
        Origin += Velocity;
        Resolve(terrain);
        if ((Contact & 4) != 0)
        {
            Gravity = 0;
            upward = 0;
        }
        else
            Gravity = 64;
        var data = GarakutaRobot.Data.Art.OriginalAnimation;
        Animation.Advance(data.Table & 0xFF0000, data.Read);
    }

    private void Resolve(Func<Vector, CollisionData> terrain)
    {
        // Both $06:C487 and C491 use the same terrain descriptor: (1,-3), half 9/19.
        int offset = -Facing.GetHorizontalSignal();
        int x = Origin.X.Floor(), y = Origin.Y.Floor();
        var fraction = Origin - Origin.RoundToFloor();
        Contact = 0;
        int foot = y + 20;
        if (upward <= 0 && (Solid(x + offset - 9, foot) || Solid(x + offset, foot) || Solid(x + offset + 9, foot)))
        {
            y = (foot & ~15) - 17;
            Contact |= 4;
        }
        int sign = horizontal > 0 ? 1 : -1, edge = x + offset + sign * 9;
        if (horizontal != 0 && (Solid(edge, y - 20) || Solid(edge, y - 3) || Solid(edge, y + 14)))
        {
            x = (edge & ~15) + (sign < 0 ? 16 : -1) - offset - sign * 9;
            Contact |= (byte) (sign < 0 ? 2 : 1);
        }
        Origin = new Vector(x, y) + fraction;
        bool Solid(int px, int py) => terrain((px, py)).IsSolidBlock();
    }
    private void Set(int selector)
    {
        var data = GarakutaRobot.Data.Art.OriginalAnimation;
        Animation.Set(data.Table, selector, data.Read);
    }
}
