using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;
using static XSharp.Engine.Players.X1BoomerangCutterData;

namespace XSharp.Engine.Players;

[Serializable]
internal sealed class X1BoomerangCutterControl
{
    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public int Heading { get; private set; }
    public int Timer { get; private set; }
    public int Phase { get; private set; }
    public bool Upgraded { get; private set; }
    public bool HitTarget { get; private set; }
    private int entry, remaining;
    private Vector recent, middle, oldest;
    private X3BusterAnimationScript Script => Upgraded ? Charged[0] : Normal[1];
    public byte Image => Script.Entries[entry].Frame;
    public byte TrailImage => Charged[1].Entries[entry].Frame;
    [field: XSharp.Serialization.NamedSnapshotOnly]
    public Vector TrailPosition { get; private set; }
    public bool Returning => !Upgraded && Phase == 2;

    public void Begin(Vector player, bool right, bool charged, int offset, SnesObjectSlot slot = default)
    {
        Upgraded = charged;
        Heading = ((right ? 8 : 24) + offset) & 31;
        Origin = slot.ApplyFractions(player.RoundToFloor());
        TrailPosition = recent = middle = oldest = Origin.RoundToFloor();
        Phase = entry = 0;
        HitTarget = false;
        Timer = charged ? 10 : 17;
        remaining = Script.Entries[0].Duration;
        SetVelocity();
    }

    // $84:A07C uses integer coordinates and compares eight times the
    // shorter leg against 1, 3, 5 and 7 times the longer leg.
    internal static int DirectionTo(Vector origin, Vector player)
    {
        int x = player.X.Floor() - origin.X.Floor(), y = origin.Y.Floor() - player.Y.Floor();
        int index = (x < 0 ? 32 : 0) | (y < 0 ? 16 : 0);
        x = System.Math.Abs(x);
        y = System.Math.Abs(y);
        if (x > y) { (x, y) = (y, x); index += 8; }
        for (int odd = 1; odd < 8 && odd * y < x * 8; odd += 2) index++;
        return Angles[index];
    }

    private void SetVelocity()
    {
        // $82:84F2 sign-extends each right shift before adding twice the component.
        int Scale(int value) => Upgraded ? 4 * value : 2 * value + (value >> 2);
        Velocity = new(FixedSingle.FromSubpixels(Scale(Vectors[2 * Heading])),
            FixedSingle.FromSubpixels(-Scale(Vectors[2 * Heading + 1])));
    }

    public void Contact() => HitTarget = true;

    public void Step(Vector player)
    {
        if (Upgraded)
        {
            oldest = middle;
            middle = recent;
            recent = Origin.RoundToFloor();
            // $83:A2C6 shifts the pre-move center into the owner history.
            // $87:82FE reads the old child marker before $87:8319 advances
            // the pose. Keep that sample for the later effect dispatch.
            TrailPosition = (TrailImage & 1) == 0 ? oldest : recent;
            if (Phase == 0 && --Timer == 0) { Phase = 2; Timer = 28; }
            else if (Phase == 2)
            {
                Heading = (Heading + 1) & 31;
                SetVelocity();
                if (--Timer == 0) Phase = 4;
            }
        }
        else if (Phase == 0)
        {
            if (--Timer == 0)
            {
                Phase = 2;
                Timer = 2;
                Heading = (Heading + (Heading < 16 ? -1 : 1)) & 31;
                // $82:8474 computes temporary words, but only the next
                // steering tick copies them into the actor's velocity.
            }
        }
        else if (--Timer == 0)
        {
            Timer = 2;
            int turn = (DirectionTo(Origin, player) - Heading) & 31;
            Heading = (Heading + (turn < 16 ? 1 : -1)) & 31;
            SetVelocity();
        }
        Origin += Velocity;
        if (--remaining == 0)
        {
            entry = (Script.Entries[entry].Flags & 128) != 0 ? Script.Loop : entry + 1;
            remaining = Script.Entries[entry].Duration;
        }
    }
}
