using XSharp.Enemies.Common.Native;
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
    internal FixedSingle ArrivalStep => FixedSingle.FromSubpixels(-speed);
    public int ArrivalY => 160 + ((Timer & 1) == 0 ? -distance : distance);
    // $07:8D16/$8D8F stop at 24. The independent color pass at
    // $07:8BF1 still runs until both rows reach white.
    public int Convergence => Phase == FusionPhase.Flash ? 24 :
        Phase == FusionPhase.Merge ? System.Math.Min(Timer, 24) : 0;

    // $05:8E52 waits for the stage transfer before $02:E1FD starts
    // restoring colors. Both $1E countdowns and their setup visits follow.
    private const int RevealVisits = 19 + 254 + 30 + 31 + 1;
    public int RevealWhite => Phase == FusionPhase.Reveal
        ? System.Math.Clamp(31 - (RevealVisits - Timer - 17) / 8, 0, 31) : 0;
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
                if ((++Timer & 7) == 0) speed >>= 1;
                if ((Timer & 1) != 0) distance -= speed;
                else if (distance < 4) { distance = 0; Timer = 0; Phase = FusionPhase.Dialogue; }
                break;
            case FusionPhase.Dialogue:
                if (!speaking) Phase = FusionPhase.Merge;
                break;
            case FusionPhase.Merge:
                if (++Timer == 30) { Timer = 0; Phase = FusionPhase.Flash; }
                break;
            case FusionPhase.Flash:
                // $07:8C32 expands a window from column 176 to both edges.
                // $07:8C5E checks the edge before moving it.
                if (FlashRadius >= 176) Enter(FusionPhase.Reveal, RevealVisits, 0);
                else
                {
                    Timer++;
                    FlashRadius += Timer < 16 ? 1 : Timer < 32 ? 2 : 4;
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
                if (player.X.Floor() >= 160) Enter(FusionPhase.Orbs, 30, 1);
                else if ((random() & 1) != 0) Phase = FusionPhase.Hook;
                else
                {
                    volleys = 1 + (random() & 3);
                    Enter(FusionPhase.Aim, 20, 2);
                }
                break;
            case FusionPhase.Aim:
                if (--Timer != 0) break;
                stationary = player.Y.Floor() >= Y.Floor();
                if (stationary) Charge();
                else { Phase = FusionPhase.Rise; Timer = 80; fallSpeed = 0; }
                break;
            case FusionPhase.Rise:
                if (System.Math.Abs(player.Y.Floor() - Y.Floor()) < 32) Charge();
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
                else { Phase = FusionPhase.Aim; Timer = 1; }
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
                if (--Timer == 0) { step = new(Launch: true); Phase = FusionPhase.Tracking; }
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
