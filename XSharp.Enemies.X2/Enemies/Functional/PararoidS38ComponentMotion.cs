using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Enemies.X2;

/// <summary>Attached type-15 component actions ($04:8CC8..8F71) and type-14/04 center actions at $8A84.</summary>
[Serializable]
internal sealed class PararoidS38ComponentMotion
{
    private byte subtype;
    internal byte Subtype => subtype;
    internal byte State { get; private set; }
    internal Vector Origin { get; private set; }
    internal NativeSpriteAnimation Animation { get; } = new();

    internal PararoidS38ComponentMotion(byte subtype, Vector origin)
    {
        // Adapter tag 84 distinguishes type 14/04 from decorative type 15/04.
        if (subtype is not (2 or 4 or 6 or 8 or 0x84)) throw new ArgumentOutOfRangeException(nameof(subtype));
        this.subtype = subtype;
        Origin = origin;
        Set(InitialSelector);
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
                2 => InitialSelector,
                4 => MovingSelector,
                6 => MovingSelector + 1,
                8 => -1,
                10 => MovingSelector + 2,
                _ => throw new InvalidOperationException("Unsupported chassis pose.")
            };
            if (selector >= 0) Set(selector);
            State = 0;
        }
        var scripts = Scripts;
        Animation.Advance(scripts.Table & 0xFF0000, scripts.Read);
    }

    private int InitialSelector => subtype == 0x84 ? 4 : 0x19 + subtype / 2;
    private int MovingSelector => subtype == 0x84 ? 1 : 0x0D + (subtype / 2 - 1) * 3;

    private void Set(int selector)
    {
        var scripts = Scripts;
        Animation.Set(scripts.Table, selector, scripts.Read);
    }

    private XSharp.Enemies.Common.OriginalAnimationMetadata Scripts => subtype == 0x84
        ? PararoidS38CenterVisual.Data.Art.OriginalAnimation : PararoidS38Part.Data.Art.OriginalAnimation;
}
