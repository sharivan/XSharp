using XSharp.Enemies.Common.Native;
using XSharp.Engine.Collision;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>
/// Fixed actor $0CC8, mode $0C. The first appearance suspends ordinary
/// enemies. Once the actor leaves the screen the timer and the link
/// are checked independently on every visit before the enemy pass.
/// </summary>
[XSharp.Serialization.Serializable]
public sealed class RexPartnerControl
{
    public enum Step : byte
    {
        Start, Fall = 2, Land = 4, FirstMessage = 6, Turn = 8, Run = 10,
        Watch = 12, Approach = 14, LastMessage = 16, Prepare = 18,
        Launch = 20, Rise = 22, Release = 24, Done
    }

    public const int Scripts = 0x3FCC74;
    // $06:B413, the second descriptor, centers the probe three
    // pixels below the actor. Box stores offsets from that center.
    private static readonly Box Terrain = ((0, 3), (-6, -21), (6, 21));
    private static readonly Vector Drop = new(0, FixedSingle.FromSubpixels(0xAA6));
    private NativeSpriteAnimation pose = new();
    public Step Phase { get; private set; }
    public int Timer { get; private set; }
    public Vector Origin { get; private set; }
    public bool Submitted { get; private set; }
    public int Image => pose.Frame;
    public int Flags => pose.Flags;
    public int Remaining => pose.Remaining;
    public bool Right => Phase == Step.Run;
    public bool RestrictEnemies => Phase < Step.Watch;
    public bool SignalGate { get; private set; }
    public int Message { get; private set; }
    public bool RequestApproach { get; private set; }
    public int Target => Origin.X.Floor() - 48;

    public void Advance(Layout terrain, Vector camera, bool linked, bool printing, bool speaking,
        bool approaching, bool arrived, Func<int, bool, int> read)
    {
        SignalGate = RequestApproach = false;
        Message = 0;
        switch (Phase)
        {
            case Step.Start:
                Origin = camera.RoundToFloor() + (192, 0);
                Timer = 0x0708;
                Enter(Step.Fall, 0x7D);
                break;
            case Step.Fall:
                // $03:B077 compares the integrated word first.
                if (unchecked((short)(camera.Y.Floor() + 128 - (Origin.Y + Drop.Y).Floor())) >= 0)
                    Origin += Drop;
                else
                {
                    var landing = X3ProjectileTerrain.ProbeBothAxes(terrain, Origin, Drop, Terrain, 8);
                    Origin = landing.Position;
                    if ((landing.Flags & 4) != 0)
                    {
                        Enter(Step.Land, 0x7E);
                        break;
                    }
                }
                Next();
                break;
            case Step.Land:
                if ((Flags & 128) == 0) Next();
                else
                {
                    // $03:B13D is an eight-bit store. The timer's high
                    // byte survives. A failed window is not retried.
                    Timer = (Timer & 0xFF00) | 0x3C;
                    Message = 0x48;
                    Enter(Step.FirstMessage, 0x87);
                }
                break;
            case Step.FirstMessage:
            case Step.LastMessage:
                if (!printing) Enter(Phase == Step.FirstMessage ? Step.Turn : Step.Prepare, 0x50);
                else if (speaking || Flags != 0) Next();
                break;
            case Step.Turn:
                Enter(Step.Run, 0x5C);
                Submitted = InWindow();
                goto case Step.Run;
            case Step.Run:
                Origin += (FixedSingle.FromSubpixels(0x178), 0);
                if (Submitted) Next();
                else
                {
                    // The offscreen pass has already integrated motion.
                    // Replace only the integer part before polling the link.
                    Origin += (3000 - Origin.X.Floor(), 0);
                    Phase = Step.Watch;
                    return;
                }
                break;
            case Step.Watch:
                SignalGate = Timer != 0 && --Timer == 0;
                if (linked) return;
                SignalGate = RequestApproach = true;
                Enter(Step.Approach, 0x50);
                break;
            case Step.Approach:
                if (approaching && arrived)
                {
                    Message = 0x49;
                    Enter(Step.LastMessage, 0x87);
                }
                else
                {
                    RequestApproach = !approaching;
                    Next();
                }
                break;
            case Step.Prepare:
                Enter(Step.Launch, 0x7F);
                break;
            case Step.Launch:
                if ((Flags & 128) == 0) Next();
                else Enter(Step.Rise, 0x7D);
                break;
            case Step.Rise:
                Origin -= Drop;
                if (!Submitted)
                {
                    Phase = Step.Release;
                    return;
                }
                break;
            case Step.Release:
                Phase = Step.Done;
                return;
            case Step.Done:
                return;
        }
        Submitted = InWindow();

        bool InWindow() => (uint)(Origin.X.Floor() - camera.X.Floor() + 32) < 320 &&
            (uint)(Origin.Y.Floor() - camera.Y.Floor() + 32) < 288;
        void Enter(Step phase, int selector)
        {
            Phase = phase;
            pose.Set(Scripts, selector, read);
        }
        void Next() => pose.Advance(0x3F0000, read);
    }
}
