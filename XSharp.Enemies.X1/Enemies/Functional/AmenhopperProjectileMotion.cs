using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>
/// X1 USA pool1428/type0C, $82:8D97..8E71. Receivers and terrain are explicit
/// native-context inputs; a nonnull weapon result requests the source drop row.
/// </summary>
[XSharp.Serialization.Serializable]
internal sealed class AmenhopperProjectileMotion
{
    private static readonly byte[] DistanceLimits = [24, 48, 80, 128]; // $86:C13D
    internal Vector Origin
    {
        get; private set;
    }
    internal ushort AnchorY
    {
        get; private set;
    }
    internal byte Mode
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
    internal byte Remaining
    {
        get; private set;
    }
    internal byte Contact
    {
        get; private set;
    }
    internal bool InitializesHealthAndCollider
    {
        get; private set;
    }
    internal bool RequestsExplosion
    {
        get; private set;
    }
    internal bool RequestsDraw
    {
        get; private set;
    }
    internal bool Finished
    {
        get; private set;
    }
    internal NativeSpriteAnimation Animation { get; } = new();

    internal AmenhopperProjectileMotion(Vector origin) => Origin = origin;

    internal void Advance(Func<ushort> random,
        Func<AmenhopperTerrainQuery, AmenhopperTerrainResult> resolve,
        Func<bool> hitPlayer, Func<byte?> weaponDropRow, Action<byte> drop,
        Func<bool> drawWindow)
    {
        InitializesHealthAndCollider = RequestsExplosion = RequestsDraw = false;
        if (Finished)
            return;
        switch (Mode)
        {
            case 0:
                InitializesHealthAndCollider = true;
                Mode = 2;
                Upward = 0;
                Gravity = 64;
                var data = Amenhopper.Data.Art.OriginalAnimation;
                Animation.Set(data.Table, 6, data.Read);
                AnchorY = unchecked((ushort) Origin.Y.Floor());
                Remaining = DistanceLimits[random() & 3];
                Terrain(Origin);
                if (Contact != 0)
                {
                    Mode = 6;
                    Contact = 0;
                }
                break;
            case 2:
                byte below = Terrain(Move());
                if (below is 13 or 14)
                {
                    Mode = 4;
                    Gravity = 32;
                }
                if (Upward < -1024)
                    Upward = -1024;
                CheckDistance();
                break;
            case 4:
                var previous = Move();
                Animate();
                Terrain(previous);
                if (Upward < -512)
                    Upward = -512;
                CheckDistance();
                break;
            case 6:
                Remaining = unchecked((byte) (Remaining - 1));
                break;
            default:
                throw new InvalidOperationException("Invalid Amenhopper projectile native mode.");
        }
        // Native order: terrain/depth/ground timer, player, weapon/drop, draw.
        // Leaving the draw window removes silently; it is not an impact.
        if (Contact != 0 || Remaining == 0 || hitPlayer())
        {
            Explode();
            return;
        }
        if (weaponDropRow() is byte row)
        {
            drop(row);
            Explode();
            return;
        }
        RequestsDraw = drawWindow();
        if (!RequestsDraw)
            Finished = true;

        byte Terrain(Vector previous)
        {
            var result = resolve(new(previous, Origin, 0, Upward, Gravity, false));
            Origin = result.Origin;
            Contact = result.Contact;
            return result.TerrainBelow;
        }
        Vector Move()
        {
            var before = Origin;
            Upward = unchecked((short) (Upward - Gravity));
            Origin = (Origin.X, FixedSingle.FromRawValue(unchecked(((Origin.Y.RawValue >> 8) - Upward) << 8)));
            return before;
        }
        void Explode()
        {
            RequestsExplosion = Finished = true;
        }
    }
    private void CheckDistance()
    {
        // E64 executes with M8 after its callers' SEP20. Native subtraction
        // compares only the low byte of integer displacement, including wrap.
        byte distance = unchecked((byte) (Origin.Y.Floor() - AnchorY));
        if (distance >= Remaining)
            Remaining = 0;
    }
    private void Animate()
    {
        var data = Amenhopper.Data.Art.OriginalAnimation;
        Animation.Advance(data.Table & 0xFF0000, data.Read);
    }
}
