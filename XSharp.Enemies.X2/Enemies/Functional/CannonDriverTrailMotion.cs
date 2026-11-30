using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Small type0D, X2 USA $01:EC32..EC60. A stationary firing effect, independent of its projectile.</summary>
[XSharp.Serialization.Serializable]
internal sealed class CannonDriverTrailMotion
{
    internal Vector Origin
    {
        get;
    }
    internal byte Routine { get; private set; } = 2;
    internal bool RequestsDraw
    {
        get; private set;
    }
    internal bool Finished
    {
        get; private set;
    }
    internal NativeSpriteAnimation Animation { get; } = new();

    internal CannonDriverTrailMotion(Vector origin)
    {
        Origin = origin;
        var data = CannonDriver.Data.Art.OriginalAnimation;
        Animation.Set(data.Table, 3, data.Read);
    }
    internal void Advance()
    {
        RequestsDraw = false;
        if (Finished)
            return;
        if (Routine == 4)
        {
            Finished = true;
            return;
        }
        // The end marker is checked before advancing, so the update which first
        // reaches frame7 still draws. Removal is its own following routine.
        if ((Animation.Flags & 128) != 0)
        {
            Routine = 4;
            return;
        }
        var data = CannonDriver.Data.Art.OriginalAnimation;
        Animation.Advance(data.Table & 0xFF0000, data.Read);
        RequestsDraw = true;
    }
}
