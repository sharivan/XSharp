using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;
using Body = XSharp.Bosses.X2.WireSpongeControl;

namespace XSharp.Bosses.X2;

/// <summary>X2 Wire Sponge body and seed probes. The host supplies native world pixels.</summary>
public static class WireSpongeTerrain
{
    public static Body.Contacts Resolve(Body body, Func<int, int, CollisionData> materialAt) =>
        ResolveProjectile(body.XRaw, body.YRaw, body.VelocityX, body.VelocityY,
            WireSpongeContact.CollisionBox(body.CurrentShape, body.FacingRight), 4, body.Flight, materialAt);

    // $06:C989/C993/C99D and $06:DF3D. Pass the mirrored terrain box relative
    // to the moved actor. The caller retains both fractional position bytes.
    public static Body.Contacts ResolveProjectile(int xRaw, int yRaw, int horizontal, int upward,
        Box box, int inset, bool flight, Func<int, int, CollisionData> materialAt)
    {
        var hit = X2FlatTerrain.Resolve(xRaw, yRaw, xRaw - horizontal, yRaw + upward, upward,
            box.Center.X.Floor(), box.Center.Y.Floor(), box.Width.Floor() / 2, box.Height.Floor() / 2,
            inset, materialAt, flight);
        return new(hit.Wall, hit.Floor, hit.Ceiling,
            hit.Wall ? unchecked((ushort)(hit.X256 >> 8)) : null,
            hit.Floor || hit.Ceiling ? unchecked((ushort)(hit.Y256 >> 8)) : null);
    }
}
