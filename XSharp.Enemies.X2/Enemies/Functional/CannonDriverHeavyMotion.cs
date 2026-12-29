using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Projectile 01 at $02:D638..D74E. Trail allocation and native collision returns are host inputs.</summary>
[XSharp.Serialization.Serializable]
internal sealed class CannonDriverHeavyMotion
{
    internal void Displace(Vector delta) => Origin += delta;

    internal Vector Origin
    {
        get; private set;
    }
    internal short Horizontal
    {
        get;
    }
    internal byte State
    {
        get; private set;
    }
    internal byte Step
    {
        get; private set;
    }
    internal byte Timer
    {
        get; private set;
    }
    internal byte Routine { get; private set; } = 2;
    internal bool Finished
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
    internal bool ExplosionInitialized
    {
        get; private set;
    }
    internal byte ContactDamage => ExplosionInitialized ? (byte) 2 : (byte) 4;
    internal Vector EffectOrigin => Origin.RoundToFloor() + (0, 8);
    internal NativeSpriteAnimation Animation { get; } = new();
    internal CannonDriverHeavyMotion(Vector initial, short horizontal, byte recycledTimer = 0)
    {
        Origin = initial;
        Horizontal = horizontal;
        Timer = recycledTimer;
        var data = CannonDriver.Data.Art.OriginalAnimation;
        Animation.Set(data.Table, 5, data.Read);
    }
    internal void Advance(Func<bool> allocateTrail, byte terrain = 0, bool damaged = false, bool hitPlayer = false, bool outside = false)
    {
        Advance(allocateTrail, _ => terrain, () => damaged, () => hitPlayer, () => outside);
    }

    /// <summary>Terrain is sampled after movement; receivers follow animation in native helper order.</summary>
    internal void Advance(Func<bool> allocateTrail, Func<Vector, byte> terrain, Func<bool> damaged,
        Func<bool> hitPlayer, Func<bool> outside, Action<Vector>? explode = null)
    {
        RequestsExplosion = RequestsDraw = false;
        if (Finished)
            return;
        if (Routine == 4)
        {
            Finished = true;
            return;
        }
        switch (State)
        {
            case 0:
                if (allocateTrail())
                {
                    Timer = 64;
                    State = 2;
                }
                break;
            case 2:
                Origin = new(FixedSingle.FromRawValue(unchecked(((Origin.X.RawValue >> 8) + Horizontal) << 8)), Origin.Y);
                if (terrain(Origin) >= 0x33 || --Timer == 0)
                {
                    State = 4;
                    Step = 0;
                }
                break;
            case 4:
                if (Step == 0)
                {
                    RequestsExplosion = ExplosionInitialized = true;
                    explode?.Invoke(EffectOrigin);
                    Step = 1;
                }
                else if ((Animation.Flags & 128) != 0)
                    Routine = 4;
                break;
        }
        var data = CannonDriver.Data.Art.OriginalAnimation;
        Animation.Advance(data.Table & 0xFF0000, data.Read);
        if (damaged() || hitPlayer())
        {
            State = 4;
            Step = 0;
        }
        else if (outside())
            Routine = 4;
        else
            RequestsDraw = true;
    }
}
