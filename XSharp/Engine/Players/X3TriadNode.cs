using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>X3 USA $01:9A0B actor 09. Update node zero before the two satellite nodes.</summary>
[Serializable]
internal sealed class X3TriadNode
{
    internal readonly record struct Input(Vector Player, bool HoldingShot, bool Linked = true,
        bool LeaderRestarted = false, bool Eligible = true, bool Cancel = false,
        int CameraX = 0, int CameraY = 0, int Width = 256, int Height = 224);

    private X3WeaponAnimation animation = new();
    private Vector previousPlayer;
    private int held;
    private bool repeat;
    private bool linkLost;
    // $01:9B7E clears the entire byte on link loss. Normal expiry
    // branches two bytes further to $01:9B80, leaving bit 7 intact.
    internal byte SlotFlags => linkLost ? (byte)0 : repeat ? (byte)0xC0 : (byte)0x80;
    public int Index { get; private set; }
    public int Repeats { get; private set; }
    public int Phase { get; private set; }
    public int Timer { get; private set; }
    public byte Routine { get; private set; }
    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public bool Flipped { get; private set; }
    public bool Visible { get; private set; }
    public bool CanDamage => Routine == 2 && Phase is 2 or 4;
    public byte Image => animation.Frame;
    public int? ArcRequested { get; private set; }
    public bool Restarted { get; private set; }
    public byte? Sound { get; private set; }

    public void Begin(int index, Input input, SnesObjectSlot slot = default)
    {
        if ((uint)index > 2) throw new System.ArgumentOutOfRangeException(nameof(index));
        Index = index;
        previousPlayer = input.Player.RoundToFloor();
        Origin = slot.ApplyFractions(previousPlayer + (0, -8));
        Repeats = held = 0;
        Flipped = Restarted = repeat = linkLost = false;
        ArcRequested = null;
        Sound = index == 0 ? (byte)0x3C : null;
        Routine = 2;
        Launch(false);
        Draw(input);
    }

    private void Launch(bool reverse)
    {
        int i = 2 * Index + (reverse ? 6 : 0);
        if (reverse) Flipped = !Flipped;
        var table = X3TriadThunderData.Vectors;
        // $01:9C53 calls $01:8CB3 on both components, exchanging the two lower nodes.
        int sign = Flipped ? -1 : 1;
        Velocity = new(FixedSingle.FromSubpixels(sign * table[i]), FixedSingle.FromSubpixels(-sign * table[i + 1]));
        animation.Set(11, 0);
        Phase = 0;
        Timer = reverse ? 16 : 8;
        Restarted = reverse;
    }

    private void Draw(Input input)
    {
        int x = Origin.X.Floor() - input.CameraX, y = Origin.Y.Floor() - input.CameraY;
        Visible = x >= -32 && x < input.Width + 32 && y >= -32 && y < input.Height + 32;
    }

    private void Follow(Vector player)
    {
        var current = player.RoundToFloor();
        Origin += current - previousPlayer;
        previousPlayer = current;
    }

    private void Discharge(RNG rng)
    {
        ArcRequested = Index | 16;
        Phase = 6;
        Timer = 10 + (rng.NextValue() & 7);
        Velocity = Vector.NULL_VECTOR;
        animation.Set(11, 2);
    }

    // $01:9BE4 accumulates held input even during phase 2. The transition to
    // phase 4 clears the request bit, leaving the counter intact.
    private void CheckShot(Input input)
    {
        if (!input.Eligible || !input.HoldingShot)
        {
            held = 0;
            repeat = false;
        }
        else if (held < 128)
        {
            held++;
            if (held is >= 4 and < 128) repeat = true;
        }
    }

    public void Step(Input input, RNG rng, System.Func<bool> debitRepeat, bool interrupted = false)
    {
        Sound = null;
        ArcRequested = null;
        Restarted = false;
        if (Routine == 0) return;
        if (Routine == 10) { Routine = 0; Visible = false; return; }
        if (input.Cancel) { Routine = 10; return; }
        if (interrupted)
        {
            // $01:9CD0 enters $9B7E without the ordinary player delta.
            linkLost = true;
            Discharge(rng);
            Draw(input);
            return;
        }
        switch (Phase)
        {
            case 0:
                animation.Advance();
                Origin += Velocity;
                Follow(input.Player);
                if (--Timer == 0)
                {
                    Phase = 2;
                    Timer = 30;
                    animation.Set(11, 1);
                }
                break;
            case 2:
            case 4:
                CheckShot(input);
                Follow(input.Player);
                if (!input.Linked) { linkLost = true; Discharge(rng); break; }
                animation.Advance();
                if (--Timer != 0) break;
                if (Phase == 2)
                {
                    Phase = 4;
                    Timer = 38;
                    repeat = false;
                    ArcRequested = Index;
                    break;
                }
                // $01:9C17 charges the leader only. The other two read its new phase.
                bool restart = Index == 0
                    ? input.Eligible && Repeats < 3 && repeat && debitRepeat()
                    : input.LeaderRestarted;
                if (!restart)
                {
                    if (Index == 0) repeat = false; // $01:9C4E
                    Discharge(rng);
                    break;
                }
                Repeats++;
                held = Repeats == 3 ? 128 : 0;
                Launch(true);
                break;
            case 6:
                if (Timer > 0) { Timer--; Follow(input.Player); break; }
                if (!Visible) { Routine = 10; return; }
                // $01:9BC8 limits upward-positive VY before $02:D6F8 accelerates.
                Velocity = new(0, FixedSingle.Min(Velocity.Y, 4) + FixedSingle.FromSubpixels(32));
                Origin += Velocity;
                break;
        }
        Draw(input);
    }
}
