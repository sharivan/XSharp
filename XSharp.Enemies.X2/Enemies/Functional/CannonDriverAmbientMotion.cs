using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Small type10/subtype14/state10: end test, animation, signed movement, draw ($03:EBC3).</summary>
[XSharp.Serialization.Serializable]
internal sealed class CannonDriverAmbientMotion
{
    internal Vector Origin
    {
        get; private set;
    }
    internal bool Finished
    {
        get; private set;
    }
    internal bool RequestsDraw
    {
        get; private set;
    }
    internal NativeSpriteAnimation Animation { get; } = new();
    internal CannonDriverAmbientMotion(Vector origin)
    {
        Origin = origin;
        var data = CannonDriverAmbient.Data.Art.OriginalAnimation;
        Animation.Set(data.Table, 0, data.Read);
    }
    internal void Advance() => Advance((0, -1.5));

    internal void Advance(Vector velocity)
    {
        RequestsDraw = false;
        if (Finished)
            return;
        if ((Animation.Flags & 128) != 0)
        {
            Finished = true;
            return;
        }
        var data = CannonDriverAmbient.Data.Art.OriginalAnimation;
        Animation.Advance(data.Table & 0xFF0000, data.Read);
        // $03:EBC3 calls the signed common integrator, including on
        // the transition that sets the terminal animation flag.
        Origin = (FixedSingle.FromSubpixels((Origin.X.RawValue + velocity.X.RawValue) >> 8),
            FixedSingle.FromSubpixels((Origin.Y.RawValue + velocity.Y.RawValue) >> 8));
        RequestsDraw = true;
    }
}
