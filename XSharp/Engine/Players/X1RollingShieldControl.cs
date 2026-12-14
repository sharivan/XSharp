using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Engine.Players.X1RollingShieldData;

namespace XSharp.Engine.Players;

[XSharp.Serialization.Serializable]
internal sealed class X1RollingShieldControl
{
    private int entry, remaining, selector;
    private bool bounced;
    private int pulseTick;
    public int PaletteIndex => pulseTick / 2;
    public bool Charged { get; private set; }
    public bool Finished { get; private set; }
    public bool Active => selector == 1 && !Finished;
    public Vector Velocity { get; private set; }
    private X3BusterAnimationScript Script => (Charged ? Shield : Normal)[selector];
    public int Image => (Charged ? 5 : 0) + Script.Entries[entry].Frame;

    private void Select(int next)
    {
        selector = next;
        entry = 0;
        remaining = Script.Entries[0].Duration;
    }

    public void Begin(bool charged, bool right)
    {
        pulseTick = 0;
        Charged = charged;
        Finished = bounced = false;
        Velocity = charged ? Vector.NULL_VECTOR : new(FixedSingle.FromSubpixels(right ? Speed : -Speed), 0);
        Select(0);
    }

    public void End()
    {
        if (!Charged) Finished = true;
        else if (selector != 2) Select(2);
    }

    // The controller tests the script's terminal flag before advancing its timer.
    public void Step(bool wall, bool grounded)
    {
        if (Finished) return;
        if (selector != 1 && (Script.Entries[entry].Flags & 128) != 0)
        {
            if (selector == 2) Finished = true;
            else Select(1);
            return;
        }
        // $83:9D20 initializes a two-update countdown on the first active tick.
        // The dissipating shield keeps its last palette.
        if (Active && Charged) pulseTick = (pulseTick + 1) % 10;
        if (Active && !Charged)
        {
            if (wall)
            {
                if (bounced) { End(); return; }
                bounced = true;
                Velocity = new(-Velocity.X, Velocity.Y);
            }
            Velocity = new(Velocity.X, grounded ? 0 :
                FixedSingle.Min(4, Velocity.Y + FixedSingle.FromSubpixels(Gravity)));
        }
        if (--remaining > 0) return;
        entry = (Script.Entries[entry].Flags & 128) != 0 ? Script.Loop : entry + 1;
        remaining = Script.Entries[entry].Duration;
    }
}
