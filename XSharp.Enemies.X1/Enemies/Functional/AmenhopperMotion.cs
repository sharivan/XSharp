using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

internal readonly record struct AmenhopperTerrainQuery(Vector Previous, Vector Moved, short Horizontal, short Upward, byte Gravity, bool Airborne);
internal readonly record struct AmenhopperTerrainResult(Vector Origin, byte Contact, byte TerrainBelow, bool? Airborne = null);

/// <summary>
/// X1 USA $82:AB0F..AE10. Terrain resolution, water scrolling, original RNG and
/// visual-effect allocation are explicit inputs. Does not enable a live actor.
/// </summary>
[XSharp.Serialization.Serializable]
internal sealed class AmenhopperMotion
{
    internal Vector Origin
    {
        get; private set;
    }
    internal ushort AnchorX
    {
        get;
    }
    internal Direction Facing
    {
        get; private set;
    }
    internal byte Mode
    {
        get; private set;
    }
    internal byte Step
    {
        get; private set;
    }
    internal short Horizontal
    {
        get; private set;
    }
    internal short Upward
    {
        get; private set;
    }
    internal byte Gravity
    {
        get; private set;
    }
    internal byte Drag
    {
        get; private set;
    }
    internal byte Wait
    {
        get; private set;
    }
    internal byte DropClock { get; private set; } = 60;
    internal bool JumpedFromLand
    {
        get; private set;
    }
    internal bool Airborne
    {
        get; private set;
    }
    internal bool InitializesHealthAndCollider
    {
        get; private set;
    }
    internal NativeSpriteAnimation Animation { get; } = new();

    internal AmenhopperMotion(Vector origin, Direction facing)
    {
        Origin = origin;
        AnchorX = unchecked((ushort) origin.X.Floor());
        Facing = facing;
    }

    internal void Advance(ushort playerX, byte waterOffset,
        Func<AmenhopperTerrainQuery, AmenhopperTerrainResult> resolve,
        Func<Vector, byte> terrain, Func<ushort> random,
        Func<Vector, bool> splash, Func<Vector, bool> projectile)
    {
        InitializesHealthAndCollider = false;
        // Native22/24 are captured at actor entry, before water alignment or
        // animation preparation can adjust the origin during this update.
        var frameOrigin = Origin;
        switch (Mode)
        {
            case 0:
                InitializesHealthAndCollider = true;
                Set(4);
                Mode = 2;
                break;
            case 2:
                Fall();
                break;
            case 4:
                Water();
                break;
            case 6:
                Animate();
                if (--Wait == 0)
                {
                    Face(playerX);
                    Mode = 8;
                    JumpedFromLand = true;
                }
                else if (Wait == 40)
                    DropProjectile();
                break;
            case 8:
                Jump();
                break;
            default:
                throw new InvalidOperationException("Invalid Amenhopper native mode.");
        }

        void Fall()
        {
            if (Step == 0)
            {
                Upward = 0;
                Gravity = 64;
                Airborne = true;
                Set(4);
                Step = 2;
            }
            if (Step == 2)
            {
                Animate();
                var contact = Move(0);
                if (Upward < -2048)
                    Upward = -2048;
                if ((contact.Contact & 4) != 0)
                {
                    Step = 6;
                    Set(5);
                }
                else if (contact.TerrainBelow is 13 or 14)
                {
                    Step = 4;
                    Set(5);
                    int surface = SnapWater(waterOffset);
                    splash((Origin.X.Floor(), surface));
                }
            }
            else if (Step == 4)
            {
                Animate();
                if ((Animation.Flags & 128) != 0)
                {
                    Mode = 4;
                    Step = 0;
                }
            }
            else if (Step == 6)
            {
                Animate();
                if ((Animation.Flags & 128) != 0)
                {
                    Mode = 6;
                    Step = 0;
                    Wait = JumpedFromLand ? (byte) 120 : (byte) 1;
                }
            }
            else
                throw new InvalidOperationException("Invalid Amenhopper fall step.");
        }

        void Water()
        {
            SnapWater(waterOffset);
            if (Step == 0)
            {
                Face(playerX);
                Step = 2;
                Set(1);
                Gravity = 0;
                Drag = 28;
                Horizontal = Facing == Direction.RIGHT ? (short) 1120 : (short) -1120;
                Upward = 0;
            }
            if (Step == 2)
            {
                Animate();
                if ((Animation.Flags & 128) != 0)
                {
                    Set(2);
                    Step = Facing == Direction.RIGHT ? (byte) 6 : (byte) 4;
                }
                return;
            }
            if (Step is not (4 or 6))
                throw new InvalidOperationException("Invalid Amenhopper water step.");
            Animate();
            Integrate(Step == 4 ? Drag : -Drag);
            if (--DropClock == 0)
            {
                DropClock = 60;
                DropProjectile();
            }
            // ADE2 runs after movement but before the native terrain service.
            var contact = Resolve();
            bool left = Step == 4;
            if ((contact.Contact & (left ? 2 : 1)) != 0)
            {
                byte obstacle = terrain(Origin.RoundToFloor() + (left ? -26 : 26, -32));
                if (obstacle < 0x34)
                {
                    Mode = 8;
                    Step = 0;
                    JumpedFromLand = false;
                    return;
                }
                Facing = left ? Direction.RIGHT : Direction.LEFT;
                Step = left ? (byte) 6 : (byte) 4;
                Horizontal = unchecked((short) -Horizontal);
            }
            if (Horizontal == 0)
                Step = 0;
        }

        void Jump()
        {
            switch (Step)
            {
                case 0:
                    Step = 2;
                    Horizontal = Facing == Direction.RIGHT ? (short) 320 : (short) -320;
                    Upward = 1057;
                    Gravity = 64;
                    Set(3);
                    if (!JumpedFromLand)
                        SnapWater(waterOffset);
                    break;
                case 2:
                    Animate();
                    if ((Animation.Flags & 128) != 0)
                    {
                        Origin += (0, -6);
                        Step = 4;
                    }
                    if (!JumpedFromLand)
                        SnapWater(waterOffset);
                    break;
                case 4:
                    Integrate(0);
                    Animate();
                    Resolve();
                    if (Upward < 0)
                    {
                        Mode = 2;
                        Step = 0;
                    }
                    break;
                default:
                    throw new InvalidOperationException("Invalid Amenhopper jump step.");
            }
        }

        // Native helpers subtract gravity and change X velocity before adding
        // signed8.8 motion to the24-bit origins. The source supplies launch
        // velocities directly; there is no oblique target-solving operation.
        void Integrate(int accelerationX)
        {
            Upward = unchecked((short) (Upward - Gravity));
            Horizontal = unchecked((short) (Horizontal + accelerationX));
            Origin = (FixedSingle.FromRawValue(unchecked(((Origin.X.RawValue >> 8) + Horizontal) << 8)),
                FixedSingle.FromRawValue(unchecked(((Origin.Y.RawValue >> 8) - Upward) << 8)));
        }
        AmenhopperTerrainResult Resolve()
        {
            var result = resolve(new(frameOrigin, Origin, Horizontal, Upward, Gravity, Airborne));
            Origin = result.Origin;
            Airborne = result.Airborne ?? Airborne;
            return result;
        }
        AmenhopperTerrainResult Move(int accelerationX)
        {
            Integrate(accelerationX);
            return Resolve();
        }
        void DropProjectile()
        {
            if ((random() & 31) < 11)
                projectile(Origin.RoundToFloor());
        }
    }

    private int SnapWater(byte offset)
    {
        int surface = unchecked((ushort) (Origin.Y.Floor() + 7)) & 0xFFF0;
        Origin = (Origin.X, (FixedSingle) unchecked((ushort) (surface + offset - 7)) + (Origin.Y - Origin.Y.Floor()));
        return surface;
    }
    private void Face(ushort playerX)
    {
        ushort x = unchecked((ushort) Origin.X.Floor());
        ushort distance = unchecked((ushort) (x - AnchorX));
        if (x < AnchorX)
            distance = unchecked((ushort) -distance);
        ushort target = distance >= 128 ? AnchorX : playerX;
        Facing = target >= x ? Direction.RIGHT : Direction.LEFT;
    }
    private void Set(int selector)
    {
        var data = Amenhopper.Data.Art.OriginalAnimation;
        Animation.Set(data.Table, selector, data.Read);
    }
    private void Animate()
    {
        var data = Amenhopper.Data.Art.OriginalAnimation;
        Animation.Advance(data.Table & 0xFF0000, data.Read);
    }
}
