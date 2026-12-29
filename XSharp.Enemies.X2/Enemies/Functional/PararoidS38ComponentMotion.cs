using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Enemies.X2;

/// <summary>Attached type-15 component actions ($04:8B5F..9071) and type-14/04 center actions at $8A84.</summary>
[Serializable]
internal sealed class PararoidS38ComponentMotion
{
    internal byte Subtype
    {
        get;
    }
    internal byte State
    {
        get; private set;
    }
    internal Vector Origin
    {
        get; private set;
    }
    internal NativeSpriteAnimation Animation { get; } = new();

    internal PararoidS38ComponentMotion(byte subtype, Vector origin)
    {
        // Adapter tag 84 distinguishes type 14/04 from decorative type 15/04.
        if (subtype is not (0 or 2 or 4 or 6 or 8 or 10 or 0x84))
            throw new ArgumentOutOfRangeException(nameof(subtype));
        Subtype = subtype;
        Origin = origin;
        Set(InitialSelector);
    }

    internal void Advance(Vector delayedPosition, byte chassisPose, bool chassisPoseChanged)
    {
        // Native copies integer coordinates and leaves the component's fractions untouched.
        Origin = delayedPosition.RoundToFloor() + (Origin - Origin.RoundToFloor());
        if (State == 0)
        {
            if (chassisPoseChanged)
                State = chassisPose;
        }
        else
        {
            int selector = State switch
            {
                2 => InitialSelector,
                4 => MovingSelector,
                6 => Subtype == 10 ? 0x22 : MovingSelector + 1,
                8 => -1,
                10 => Subtype == 10 ? 0x1F : MovingSelector + 2,
                _ => throw new InvalidOperationException("Unsupported chassis pose.")
            };
            if (selector >= 0)
                Set(selector);
            State = 0;
        }
        var scripts = Scripts;
        Animation.Advance(scripts.Table & 0xFF0000, scripts.Read);
    }

    internal void LowerFeet(Vector origin)
    {
        // $04:8FD3 selects action 0C as soon as descent starts. It
        // still copies the chassis words after the position ring stops.
        State = 12;
        Origin = origin.RoundToFloor() + (Origin - Origin.RoundToFloor());
        var scripts = Scripts;
        Animation.Advance(scripts.Table & 0xFF0000, scripts.Read);
    }

    [XSharp.Serialization.NamedSnapshotOnly] private int fallingSpeed;
    internal FixedSingle FallSpeed => FixedSingle.FromSubpixels(fallingSpeed);

    // $04:8F7B resets both speeds, then $00:D98D integrates gravity on
    // the same visit. $00:D813 tests a wider window than $00:D859.
    internal bool AdvanceFall(Vector camera, byte tick, out bool visible)
    {
        State = 2;
        fallingSpeed += 0x40;
        Origin += (0, FallSpeed);
        var scripts = Scripts;
        Animation.Advance(scripts.Table & 0xFF0000, scripts.Read);
        int x = Origin.X.Floor() - camera.X.Floor();
        int y = Origin.Y.Floor() - camera.Y.Floor();
        visible = (tick & 1) == 0 && (uint)(x + 32) < 320 && (uint)(y + 16) < 256;
        return (uint)(x + 64) < 384 && (uint)(y + 64) < 352;
    }

    private int InitialSelector => Subtype switch { 0x84 => 4, 10 => 0x29, _ => 0x19 + Subtype / 2 };
    private int MovingSelector => Subtype switch { 0x84 => 1, 10 => 0x1E, _ => 0x0A + Subtype / 2 * 3 };

    private void Set(int selector)
    {
        var scripts = Scripts;
        Animation.Set(scripts.Table, selector, scripts.Read);
    }

    private XSharp.Enemies.Common.OriginalAnimationMetadata Scripts => Subtype == 0x84
        ? PararoidS38CenterVisual.Data.Art.OriginalAnimation : PararoidS38Part.Data.Art.OriginalAnimation;
}
