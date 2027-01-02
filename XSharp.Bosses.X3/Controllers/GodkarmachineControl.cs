using XSharp.Enemies.Common.Native;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

public enum FusionPhase
{
    Arrival, Dialogue, Merge, Flash, Reveal, Filling, Idle, Aim, Rise, Fire, Drop, Recover,
    Close, Hook, Waiting, Punch, Returning, Orbs, Tracking, Defeated
}

public readonly record struct FusionStep(bool Start = false, bool Impact = false, bool Wave = false,
    bool Launch = false, bool Grab = false, bool Punch = false, bool Charge = false);

/// <summary>X3 $07:8AA3 (arrival) and $05:8E14 (combat). Coordinates relative to the lower room.</summary>
[XSharp.Serialization.Serializable]
public sealed class GodkarmachineControl
{
    public const int Scripts = 0x3FC78F;
    private NativeSpriteAnimation animation = new();
    private int distance = 240, speed = 32, volleys;
    private bool stationary;
    private FixedSingle fallSpeed;
    public FixedSingle Y { get; private set; } = 138;
    public FusionPhase Phase { get; private set; }
    public int Timer { get; private set; }
    public int FlashRadius { get; private set; }
    public int Fill { get; private set; }
    public int Pose => animation.Frame;
    public FixedSingle ArrivalStep => FixedSingle.FromSubpixels(-speed);
    public int ArrivalY => 160 + ((Timer & 1) == 0 ? -distance : distance);
    // $07:8D16/$8D8F stop at 24. The independent color pass at
    // $07:8BF1 still runs until both rows reach white.
    public int Convergence => Phase == FusionPhase.Flash ? 24 :
        Phase == FusionPhase.Merge ? System.Math.Min(Timer, 24) : 0;

    private const int MergeVisits = 30;
    private static int WidenBy(int visit) => visit < 16 ? 1 : visit < 32 ? 2 : 4;
    // $2126/7 are live writes. The image with this update's buffered
    // OAM/CGRAM already contains the next window dispatch. Keep the
    // controller radius independent of this presentation lead.
    internal int? DisplayRadius => Phase switch
    {
        FusionPhase.Merge when Timer == MergeVisits - 1 => 0,
        FusionPhase.Flash => FlashRadius >= 176 ? FlashRadius : FlashRadius + WidenBy(Timer + 1),
        _ => null
    };

    // $07:8C2A enables the window after the last color pass. The
    // following $07:8C5B/6D writes normally land near the first line.
    // The player's idle script can select new tiles on this dispatch
    // or consume an upload queued by the preceding dispatch. Image 2
    // reuses resident tiles and avoids the second delay.
    public int WindowWriteLine(X3PlayerWaitControl wait)
    {
        if (!DisplayRadius.HasValue || FlashRadius >= 176) return 0;
        var (transfer, select) = wait?.IdleImageEvents ?? default;
        // Each stage rounds to the visible line independently. See the
        // paired late-advance trials in x3-godkarmachine-introduction.md.
        var (enable, first, later) = (transfer, select) switch
        {
            (0 or 1, _) => (20, 12, 9),
            (_, 0 or 1) => (16, 8, 5),
            (_, 2) => (14, 6, 2),
            _ => (13, 4, 1)
        };
        if (Phase == FusionPhase.Merge) return enable;
        return FlashRadius == 0 ? first : later;
    }

    // $05:8E52 waits for the stage transfer before $02:E1FD starts
    // restoring colors. Both $1E countdowns and their setup visits follow.
    private const int TransferVisits = 19;
    private const int PostRestoreVisits = 30 + 31 + 1;
    private const int RevealVisits = TransferVisits + 254 + PostRestoreVisits;
    private int RevealAge => RevealVisits - Timer;
    // $07:8BD5 sets $1F5F bit 7. $05:8F1D clears it after both rows finish.
    public bool HoldStageColors => Phase is FusionPhase.Merge or FusionPhase.Flash ||
        Phase == FusionPhase.Reveal && Timer > PostRestoreVisits;
    // $05:8E8B selects the preceding BG2 page. The camera at
    // $00:E1BB moves at most 16 pixels on each visit, including setup.
    public int LowerBodyOffset => Phase == FusionPhase.Reveal
        ? System.Math.Clamp(256 - (RevealAge - TransferVisits + 1) * 16, 0, 256) : 0;
    // Match the WRAM write. As with the two officers it reaches CGRAM
    // on the next display, one visit after the controller's decision.
    public int RevealWhite => Phase == FusionPhase.Reveal
        ? System.Math.Clamp(31 - (RevealAge - 16) / 8, 0, 31) : 0;
    public bool Fighting => Phase >= FusionPhase.Idle && Phase < FusionPhase.Defeated;

    public static int Damage(int column)
    {
        ReadOnlySpan<byte> table = [1,1,16,2,8,4,1,1,2,1,1,2,0,1,128,1,1,2,1,1,5,0,1,128,1,2,3,1,3,2,128,3,2,1,2,1,1,0];
        return (uint)column < table.Length ? table[column] : 0;
    }

    public void Defeat() => Phase = FusionPhase.Defeated;

    public FusionStep Advance(Vector player, Func<byte> random, Func<int, bool, int> read,
        bool speaking = false, bool tracking = false, bool firstReady = false, bool returned = false)
    {
        FusionStep step = default;
        switch (Phase)
        {
            case FusionPhase.Arrival:
                // The parent checks $7FCD90 before the officers. They post
                // their landing on the even visit and it is read one pass later.
                if (Timer > 0 && (Timer & 1) == 0 && distance == 0)
                {
                    Timer = 0;
                    Phase = FusionPhase.Dialogue;
                    break;
                }
                if ((++Timer & 7) == 0) speed >>= 1;
                if ((Timer & 1) != 0) distance -= speed;
                else if (distance < 4) distance = 0;
                break;
            case FusionPhase.Dialogue:
                if (!speaking) Phase = FusionPhase.Merge;
                break;
            case FusionPhase.Merge:
                if (++Timer == MergeVisits) { Timer = 0; Phase = FusionPhase.Flash; }
                break;
            case FusionPhase.Flash:
                // $07:8C32 expands a window from column 176 to both edges.
                // $07:8C5E checks the edge before moving it.
                if (FlashRadius >= 176) Enter(FusionPhase.Reveal, RevealVisits, 0);
                else
                {
                    FlashRadius += WidenBy(++Timer);
                }
                break;
            case FusionPhase.Reveal:
                if (--Timer == 0) { Phase = FusionPhase.Filling; Timer = 2; }
                break;
            case FusionPhase.Filling:
                if (--Timer != 0) break;
                Timer = 2;
                if (Fill < 32) Fill++;
                else { Enter(FusionPhase.Idle, 10, 0); step = new(Start: true); }
                break;
            case FusionPhase.Idle:
                if (--Timer != 0) break;
                // $05:8FFC selects only the action. Its first dispatch
                // consumes the next RNG draw or starts the orb animation.
                if ((player.X.Floor() & 255) >= 160) Phase = FusionPhase.Orbs;
                else if ((random() & 1) != 0) Phase = FusionPhase.Hook;
                else Phase = FusionPhase.Aim;
                break;
            case FusionPhase.Aim:
                if (volleys == 0)
                {
                    volleys = 1 + (random() & 3);
                    Enter(FusionPhase.Aim, 20, 2);
                    break;
                }
                // $05:9050 returns even when the counter just reached zero.
                if (Timer > 0) { Timer--; break; }
                stationary = (player.Y.Floor() & 255) >= (Y.Floor() & 255);
                if (stationary) Charge();
                else { Phase = FusionPhase.Rise; Timer = 80; fallSpeed = 0; }
                break;
            case FusionPhase.Rise:
                if (player.Y.Floor() - Y.Floor() is >= -32 and < 32) Charge();
                else
                {
                    Y--;
                    if (--Timer == 0) Phase = FusionPhase.Drop;
                }
                break;
            case FusionPhase.Fire:
                if (Fired()) step = new(Wave: true);
                if ((animation.Flags & 128) != 0)
                {
                    Phase = stationary ? FusionPhase.Recover : FusionPhase.Drop;
                    Timer = 48;
                }
                break;
            case FusionPhase.Drop:
                fallSpeed += FixedSingle.FromSubpixels(64);
                Y += fallSpeed;
                if (Y >= 138)
                {
                    Y = 138;
                    Phase = FusionPhase.Recover;
                    Timer = 48;
                    step = new(Impact: true);
                }
                break;
            case FusionPhase.Recover:
                if (--Timer != 0) break;
                if (--volleys == 0) Enter(FusionPhase.Close, 30, 3);
                else Phase = FusionPhase.Aim;
                break;
            case FusionPhase.Close:
                if (--Timer == 0) Idle();
                break;
            case FusionPhase.Hook:
                // $05:9016 only chooses the attack. $05:9164 starts
                // the wind-up on the next body visit.
                if (Timer == 0) Enter(FusionPhase.Hook, 1, 5);
                else if (Fired()) { step = new(Grab: true); Phase = FusionPhase.Waiting; }
                break;
            case FusionPhase.Waiting:
                if (firstReady) Enter(FusionPhase.Punch, 0, 6);
                else if (returned) Idle();
                break;
            case FusionPhase.Punch:
                if (Fired()) { step = new(Punch: true); Phase = FusionPhase.Returning; }
                break;
            case FusionPhase.Returning:
                if (returned) Idle();
                break;
            case FusionPhase.Orbs:
                if (Timer == 0) Enter(FusionPhase.Orbs, 30, 1);
                else if (--Timer == 0) { step = new(Launch: true); Phase = FusionPhase.Tracking; }
                break;
            case FusionPhase.Tracking:
                if (!tracking) Idle();
                break;
        }
        if (Phase >= FusionPhase.Reveal && Phase < FusionPhase.Defeated) animation.Advance(0x3F0000, read);
        return step;

        bool Fired() => animation.ConsumeEventFlags(64) != 0;
        void Enter(FusionPhase phase, int timer, int selector)
        {
            Phase = phase;
            Timer = timer;
            animation.Set(Scripts, selector, read);
        }
        void Charge() { Enter(FusionPhase.Fire, 0, 4); step = new(Charge: true); }
        void Idle() => Enter(FusionPhase.Idle, 60, 0);
    }
}
