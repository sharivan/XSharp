using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Enemies.X2;

/// <summary>Native type-15 decorative component actions at $04:8CC8 and $04:8D5D.</summary>
[Serializable]
internal sealed class PararoidS38ComponentMotion
{
    private byte subtype;
    internal byte State { get; private set; }
    internal Vector Origin { get; private set; }
    internal NativeSpriteAnimation Animation { get; } = new();

    internal PararoidS38ComponentMotion(byte subtype, Vector origin)
    {
        if (subtype is not (2 or 4)) throw new ArgumentOutOfRangeException(nameof(subtype));
        this.subtype = subtype;
        Origin = origin;
        Set(subtype == 2 ? 0x1A : 0x1B);
    }

    internal void Advance(Vector delayedPosition, byte chassisPose, bool chassisPoseChanged)
    {
        // Native copies integer coordinates and leaves the component's fractions untouched.
        Origin = delayedPosition.RoundToFloor() + (Origin - Origin.RoundToFloor());
        if (State == 0)
        {
            if (chassisPoseChanged) State = chassisPose;
        }
        else
        {
            int selector = State switch
            {
                2 => subtype == 2 ? 0x1A : 0x1B,
                4 => subtype == 2 ? 0x0D : 0x10,
                6 => subtype == 2 ? 0x0E : 0x11,
                8 => -1,
                10 => subtype == 2 ? 0x0F : 0x12,
                _ => throw new InvalidOperationException("Unsupported chassis pose.")
            };
            if (selector >= 0) Set(selector);
            State = 0;
        }
        var scripts = PararoidS38Part.Data.Art.OriginalAnimation;
        Animation.Advance(scripts.Table & 0xFF0000, scripts.Read);
    }

    private void Set(int selector)
    {
        var scripts = PararoidS38Part.Data.Art.OriginalAnimation;
        Animation.Set(scripts.Table, selector, scripts.Read);
    }
}
