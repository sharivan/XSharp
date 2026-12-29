using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Projectile 20 $05:8FFB..9144. Separate fixed flight, brake, rise/pause and aimed flight.</summary>
[XSharp.Serialization.Serializable]
internal sealed class DiskBoyProjectileMotion
{
    private short horizontal, upward;
    private byte brake, gravity;
    internal byte Brake => brake;
    internal byte Gravity => gravity;
    internal byte State
    {
        get; private set;
    }
    internal byte Wait
    {
        get; private set;
    }
    internal byte Lifetime { get; private set; } = 100;
    internal bool Finished
    {
        get; private set;
    }
    internal void Displace(Vector delta) => Origin += delta;

    internal Vector Origin
    {
        get; private set;
    }
    internal Vector Velocity => (FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(-upward));
    internal Direction Facing
    {
        get;
    }
    internal NativeSpriteAnimation Animation { get; } = new();
    internal DiskBoyProjectileMotion(Vector owner, Direction facing)
    {
        Facing = facing;
        horizontal = (short) (1024 * facing.GetHorizontalSignal());
        Origin = owner.RoundToFloor() + (36 * facing.GetHorizontalSignal(), -10);
        var data = DiskBoy08.Data.Art.OriginalAnimation;
        Animation.Set(data.Table, 10, data.Read);
    }
    internal void Advance(Vector player)
    {
        if (Finished)
            return;
        var data = DiskBoy08.Data.Art.OriginalAnimation;
        Animation.Advance(data.Table & 0xFF0000, data.Read);
        switch (State)
        {
            case 0:
                Move();
                if (Facing == Direction.LEFT ? Origin.X.Floor() < player.X.Floor() : Origin.X.Floor() >= player.X.Floor())
                {
                    brake = 24;
                    gravity = 8;
                    State = 2;
                }
                break;
            case 2:
                horizontal = unchecked((short) (horizontal - brake * Facing.GetHorizontalSignal()));
                upward = unchecked((short) (upward + gravity));
                Move();
                if (Facing == Direction.LEFT ? horizontal >= 0 : horizontal < 0)
                {
                    horizontal = 0;
                    brake = 0;
                    Wait = 30;
                    State = 4;
                }
                break;
            case 4:
                upward = unchecked((short) (upward - gravity));
                Move();
                if (--Wait == 0)
                {
                    int aim = NativeAim32.Select((ushort) Origin.X.Floor(), (ushort) Origin.Y.Floor(),
                        (ushort) player.X.Floor(), (ushort) player.Y.Floor(), i => (byte) data.Read(0x06B04F + i, true));
                    horizontal = unchecked((short) (2 * (short) data.Read(0x06F324 + aim * 4, false)));
                    upward = unchecked((short) (2 * (short) data.Read(0x06F326 + aim * 4, false)));
                    brake = gravity = 0;
                    State = 6;
                }
                break;
            case 6:
                Move();
                break;
            default:
                throw new InvalidOperationException("Invalid native disk state.");
        }
        if (--Lifetime == 0)
            Finished = true;
    }
    internal bool RequestsDraw(byte counter)
    {
        return !Finished && (Lifetime >= 30 || (counter & 1) != 0);
    }

    private void Move()
    {
        Origin += Velocity;
    }
}
