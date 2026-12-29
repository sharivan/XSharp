using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Fixed record $0CC8 mode $0E. The hidden body publishes
/// a single terminal marker. Its slot can retire while the rescue waits
/// for X, then for the message, then for the departing character.</summary>
[XSharp.Serialization.Serializable]
public sealed class MosquitusRescueControl
{
    public enum State : byte
    {
        Start, Wounded = 2, Waiting = 4, Arrival = 6, Dialogue = 8, Prepare = 10,
        Launch = 12, Rise = 14, Release = 16, Complete
    }

    public const int Scripts = 0x3FCC74;
    private const int WoundedScripts = 0x3FD0E8;
    private NativeSpriteAnimation pose = new();
    private bool terminal;

    public State Phase { get; private set; }
    public Vector Origin { get; private set; }
    public Vector Arrival { get; private set; }
    public int Timer { get; private set; }
    public bool FacingRight { get; private set; }
    public bool BeginArrival { get; private set; }
    public bool RequestDialogue { get; private set; }
    public bool Visible { get; private set; }
    public int Remaining => pose.Remaining;
    public int Script => pose.ScriptAddress;
    public int Flags => pose.Flags;
    public int Image => pose.Frame;
    public int Group => Phase < State.Launch ? 0x4B : 0x4A;
    public int SheetImage => Group == 0x4B ? pose.Frame - 14 : pose.Frame - 60 + 6;

    private void Select(State state, int selector, Func<int, bool, int> read)
    {
        Phase = state;
        pose.Set(Group == 0x4B ? WoundedScripts : Scripts, selector, read);
    }

    public void Advance(Vector player, Vector camera, bool retired, bool idle,
        bool printing, bool speaking, Func<int, bool, int> read)
    {
        RequestDialogue = BeginArrival = false;
        terminal |= retired;
        switch (Phase)
        {
            case State.Start:
                Origin = player.RoundToFloor();
                Timer = 120;
                FacingRight = Origin.X.Floor() <= camera.X.Floor() + 128;
                Visible = true;
                Select(State.Wounded, 0x1D, read);
                break;
            case State.Wounded:
                if ((pose.Flags & 128) != 0) Select(State.Waiting, 0x1C, read);
                else pose.Advance(0x3F0000, read);
                break;
            case State.Waiting:
                if (terminal && --Timer == 0)
                {
                    bool left = Origin.X.Floor() <= camera.X.Floor() + 128;
                    Arrival = (Origin.X.Floor() + (left ? 48 : -48), camera.Y.Floor());
                    BeginArrival = true;
                    Select(State.Arrival, 0x1F, read);
                }
                else pose.Advance(0x3F0000, read);
                break;
            case State.Arrival:
                if (idle)
                {
                    Phase = State.Dialogue;
                    RequestDialogue = true;
                }
                break;
            case State.Dialogue:
                if (!printing) Select(State.Prepare, 0x1C, read);
                else if (speaking || pose.Flags != 0) pose.Advance(0x3F0000, read);
                break;
            case State.Prepare:
                Select(State.Launch, 0x7F, read);
                break;
            case State.Launch:
                if ((pose.Flags & 128) != 0) Select(State.Rise, 0x7D, read);
                else pose.Advance(0x3F0000, read);
                break;
            case State.Rise:
                // $03:A9EE reads the previous submission flag after
                // integrating once more. The following visit grants the item.
                Origin -= (0, FixedSingle.FromSubpixels(0xAA6));
                if (!Visible) Phase = State.Release;
                Visible = Origin.Y.Floor() >= camera.Y.Floor() - 32;
                break;
            case State.Release:
                Phase = State.Complete;
                break;
        }
    }
}
