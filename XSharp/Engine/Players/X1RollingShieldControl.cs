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
    [XSharp.Serialization.NamedSnapshotOnly] private bool startPending, activationPending, retractionPending, onGround;
    [field: XSharp.Serialization.NamedSnapshotOnly] public bool ImpactPending { get; private set; }
    public int PaletteIndex => pulseTick / 2;
    // $83:9D6A restores $85:BF00 to OBJ palette 3 through $82:8000.
    // The frozen pulse counter still identifies the previous active row.
    public int DrawPalette => selector == 2 ? 0 : PaletteIndex;
    public bool DrawRequested => !startPending && !Finished;
    public bool CanHit => Active && !retractionPending && !ImpactPending;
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
        startPending = activationPending = retractionPending = onGround = false;
        Charged = charged;
        Finished = bounced = ImpactPending = false;
        Velocity = charged ? Vector.NULL_VECTOR : new(FixedSingle.FromSubpixels(right ? Speed : -Speed), 0);
        Select(0);
    }

    // $83:92FF and $83:9C66 load resources without installing a sequence
    // or submitting the slot. The first inner visit installs sequence zero.
    public void BeginSlot(bool charged, bool right)
    {
        Begin(charged, right);
        startPending = true;
    }

    public void RequestEnd()
    {
        if (!Charged) ImpactPending = !Finished;
        else if (selector != 2) retractionPending = true;
    }

    // One weapon-slot visit. Return true only for an ordinary movement step.
    public bool Visit(bool wall, bool grounded)
    {
        if (Finished) return false;
        if (ImpactPending)
        {
            End();
            return false;
        }
        if (retractionPending)
        {
            startPending = activationPending = retractionPending = false;
            End();
            return false;
        }
        if (startPending)
        {
            startPending = false;
            return false;
        }
        if (selector == 0 && Terminal && !activationPending)
        {
            // Both startup handlers advance the old sequence once after
            // seeing its marker. The movement/sustain handler runs next.
            activationPending = true;
            Advance();
            return false;
        }
        bool moving = Active && !Charged;
        if (moving && onGround != grounded)
        {
            // $83:93BB / $83:93F0 skip both the wall test and animation
            // advancement on a change of support.
            onGround = grounded;
            if (!grounded) Velocity = new(Velocity.X, 0);
            return false;
        }
        if (moving && wall && bounced)
        {
            // $83:93D4 / $83:940D schedule outer routine 8. The ordinary
            // image still goes through the view check on this visit.
            RequestEnd();
            return false;
        }
        Step(wall, grounded);
        if (activationPending && Charged) Pulse(); // $83:9D47 also runs on entry.
        activationPending = false;
        return moving && !Finished;
    }

    public void End()
    {
        if (!Charged) { ImpactPending = false; Finished = true; }
        else if (selector != 2) Select(2);
    }

    private bool Terminal => (Script.Entries[entry].Flags & 128) != 0;
    private void Pulse() => pulseTick = (pulseTick + 1) % 10;

    // Advance the installed script independently of the slot dispatch.
    public void Step(bool wall, bool grounded)
    {
        if (Finished) return;
        if (selector != 1 && Terminal)
        {
            if (selector == 2) Finished = true;
            else Select(1);
            return;
        }
        // $83:9D20 leaves the sustained image installed without a timer step.
        if (Active && Charged) { Pulse(); return; }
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
        Advance();
    }

    private void Advance()
    {
        if (--remaining > 0) return;
        entry = Terminal ? Script.Loop : entry + 1;
        remaining = Script.Entries[entry].Duration;
    }
}
