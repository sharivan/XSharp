using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Enemies.X2;

/// <summary>Native decorative actions at $04:8CC8/$8D5D and type-14/04 center actions at $8A84.</summary>
[Serializable]
internal sealed class PararoidS38ComponentMotion
{
    private byte subtype;
    internal byte State { get; private set; }
    internal Vector Origin { get; private set; }
    internal NativeSpriteAnimation Animation { get; } = new();

    internal PararoidS38ComponentMotion(byte subtype, Vector origin)
    {
        // Adapter tag 84 distinguishes type 14/04 from decorative type 15/04.
        if (subtype is not (2 or 4 or 0x84)) throw new ArgumentOutOfRangeException(nameof(subtype));
        this.subtype = subtype;
        Origin = origin;
        Set(subtype == 0x84 ? 4 : subtype == 2 ? 0x1A : 0x1B);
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
                2 => subtype == 0x84 ? 4 : subtype == 2 ? 0x1A : 0x1B,
                4 => subtype == 0x84 ? 1 : subtype == 2 ? 0x0D : 0x10,
                6 => subtype == 0x84 ? 2 : subtype == 2 ? 0x0E : 0x11,
                8 => -1,
                10 => subtype == 0x84 ? 3 : subtype == 2 ? 0x0F : 0x12,
                _ => throw new InvalidOperationException("Unsupported chassis pose.")
            };
            if (selector >= 0) Set(selector);
            State = 0;
        }
        var scripts = Scripts;
        Animation.Advance(scripts.Table & 0xFF0000, scripts.Read);
    }

    private void Set(int selector)
    {
        var scripts = Scripts;
        Animation.Set(scripts.Table, selector, scripts.Read);
    }

    private XSharp.Enemies.Common.OriginalAnimationMetadata Scripts => subtype == 0x84
        ? PararoidS38CenterVisual.Data.Art.OriginalAnimation : PararoidS38Part.Data.Art.OriginalAnimation;
}
