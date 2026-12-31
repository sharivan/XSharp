using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Acid = XSharp.Bosses.X3.ToxicSeahorseProjectileControl;
using Kind = XSharp.Bosses.X3.ToxicSeahorseProjectileControl.EffectKind;

namespace XSharp.Bosses.X3;

/// <summary>$10/0D spray, $10 splash and $2B/00 acid fragments. Initialize only after slot admission.</summary>
[XSharp.Serialization.Serializable]
public sealed class ToxicSeahorseEffectControl
{
    public bool Active { get; private set; }
    public bool Visible { get; private set; }
    public bool FacingRight { get; private set; }
    public bool Flipped { get; private set; }
    public int Image { get; private set; }
    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public Kind Effect { get; private set; }
    public int Age { get; private set; }
    private int slot;

    public void Initialize(Acid.Effect effect, int slotIndex, Func<byte> draw)
    {
        Effect = effect.Kind;
        slot = slotIndex;
        Origin = effect.Origin;
        FacingRight = effect.FacingRight;
        Active = true;
        Visible = false;
        Velocity = default;
        Image = 0;
        Age = 0;
        Flipped = false;
        switch (Effect)
        {
            case Kind.Spray:
                // $39:AA37 consumes this draw on allocation, before $02:F263 runs.
                Velocity = (0, FixedSingle.FromSubpixels(-256 - draw()));
                break;
            case Kind.Splash:
                // $39:A9AD already selected script 4 at allocation. $BB is the floor splash.
                FacingRight = false;
                Flipped = effect.Floor;
                Image = 7;
                break;
            case Kind.Fragments:
            case Kind.FrozenFragments:
                Age = -1; // $02:FD2B initializes the fragment on its first dispatch.
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(effect));
        }
    }

    public void Advance(Vector camera, Func<byte> draw)
    {
        if (!Active) return;
        Visible = false;
        switch (Effect)
        {
            case Kind.Spray:
                // $06:D912 selects group $17 script 0. Initialization alone has no OBJ.
                // $02:F35B tests the old marker, advances, moves, then submits.
                if (Age == 0)
                {
                    Age = 1;
                    return;
                }
                if (Age > 24)
                {
                    Active = false;
                    return;
                }
                Origin += Velocity;
                Image = Age++ - 1; // The common Smoke sequence expands all 24 ticks.
                Visible = InWindow(camera, 32);
                return;
            case Kind.Splash:
                // $02:F2CE tests the old marker before advancing $3F:B8CD.
                if (Age == 6)
                {
                    Active = false;
                    return;
                }
                Image = 7 + ++Age / 3;
                Visible = InWindow(camera, 32);
                return;
            default:
                if (Age == -1)
                {
                    // $02:FD6B, $06:DAE6 and $06:DAF6. Slot order determines RNG order.
                    ReadOnlySpan<int> horizontal = [-512, -256, 128, 384, -640, -384, 256, 512];
                    ReadOnlySpan<int> upward = [768, 1024, 1408, 640, 896, 1152, 1280, 512];
                    Velocity = (FixedSingle.FromSubpixels(horizontal[(draw() & 14) >> 1]),
                        FixedSingle.FromSubpixels(-upward[(draw() & 14) >> 1]));
                    Age = 0;
                    return;
                }
                if (!InWindow(camera, 64))
                {
                    Active = false;
                    return;
                }
                Velocity += (0, FixedSingle.FromSubpixels(48));
                Origin += Velocity;
                Age = (Age + 1) & 255;
                Visible = ((Age ^ slot) & 1) != 0 && InWindow(camera, 32);
                return;
        }
    }

    private bool InWindow(Vector camera, int margin) =>
        unchecked((ushort)(Origin.X.Floor() - camera.X.Floor() + margin)) < 256 + 2 * margin &&
        unchecked((ushort)(Origin.Y.Floor() - camera.Y.Floor() + margin)) < 224 + 2 * margin;
}
