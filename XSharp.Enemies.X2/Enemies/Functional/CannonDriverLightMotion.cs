using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Projectile 02 steering at $04:CC7D..CCDE. Collision service returns remain explicit inputs.</summary>
[XSharp.Serialization.Serializable]
internal sealed class CannonDriverLightMotion
{
    private short horizontal, upward;
    internal void Displace(Vector delta) => Origin += delta;

    internal Vector Origin
    {
        get; private set;
    }
    internal Vector Velocity => (FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(-upward));
    internal ushort Heading { get; private set; } = 0x1000;
    internal byte Lifetime { get; private set; } = 128;
    internal byte Routine { get; private set; } = 2;
    internal byte Step
    {
        get; private set;
    }
    internal byte EffectTimer
    {
        get; private set;
    }
    internal bool Finished
    {
        get; private set;
    }
    internal bool RequestsEffect
    {
        get; private set;
    }
    internal bool RequestsDraw
    {
        get; private set;
    }
    internal byte Counter => Routine == 4 && (Step == 2 || RequestsEffect) ? EffectTimer : Lifetime;
    internal CannonDriverLightMotion(Vector initial, short initialHorizontal = 0, short initialUpward = 0)
    {
        Origin = initial;
        horizontal = initialHorizontal;
        upward = initialUpward;
    }

    internal void Advance(Vector player, bool outside = false, bool blocked = false, bool hitPlayer = false)
    {
        Advance(() => player, () => outside, _ => blocked ? (byte) 1 : (byte) 0, () => hitPlayer);
    }

    /// <summary>Cull before aiming; sample terrain and player contact only after native movement.</summary>
    internal void Advance(Func<Vector> player, Func<bool> outside, Func<Vector, byte> terrain, Func<bool> hitPlayer,
        Action<Vector>? effect = null)
    {
        RequestsEffect = RequestsDraw = false;
        if (Finished)
            return;
        if (Routine == 4)
        {
            if (Step == 4)
            {
                Finished = true;
                return;
            }
            if (Step == 0)
            {
                EffectTimer = 20;
                RequestsEffect = true;
                effect?.Invoke(Origin);
                Step = 2;
                return;
            }
            if (--EffectTimer == 0)
                Finished = true;
            return;
        }
        if (outside())
        {
            Routine = 4;
            Step = 4;
            return;
        }
        var data = CannonDriver.Data.Art.OriginalAnimation;
        var target = player();
        byte aim = NativeAim32.Select((ushort) Origin.X.Floor(), (ushort) Origin.Y.Floor(),
            (ushort) target.X.Floor(), (ushort) target.Y.Floor(), i => (byte) data.Read(0x06B04F + i, true));
        Heading = unchecked((ushort) (Heading + (((aim - (Heading >> 8)) & 16) == 0 ? 64 : -64)));
        int index = (Heading >> 8) & 31;
        horizontal = unchecked((short) data.Read(0x06F2A4 + index * 4, false));
        upward = unchecked((short) data.Read(0x06F2A6 + index * 4, false));
        Origin = (FixedSingle.FromRawValue(unchecked(((Origin.X.RawValue >> 8) + horizontal) << 8)),
            FixedSingle.FromRawValue(unchecked(((Origin.Y.RawValue >> 8) - upward) << 8)));
        if (terrain(Origin) != 0 || hitPlayer() || --Lifetime == 0)
        {
            Routine = 4;
            Step = 0;
        }
        else
            RequestsDraw = true;
    }
}
