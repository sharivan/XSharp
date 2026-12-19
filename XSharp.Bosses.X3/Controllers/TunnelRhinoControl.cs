using XSharp.Math.Fixed;
using Vector = XSharp.Math.Fixed.Geometry.Vector;

namespace XSharp.Bosses.X3;

/// <summary>X3 event 55. One Tick dispatches one body update. The host supplies
/// world probes, accepted weapon damage and random bytes in consumption order.</summary>
[XSharp.Serialization.Serializable]
public sealed class TunnelRhinoControl
{
    public enum Phase
    {
        Room, WaitForPlayer, Drop, Landing, Display, Fill,
        ChargeStart, Windup, Charge, Brake, Impact, Wait, Delay,
        VolleyStart, VolleyWindup, VolleySingle, VolleyLoop, VolleyPair, VolleyFinish,
        SpreadStart, Spread, SpreadEnd, RushStart, RushWindup, Rush, RushImpact,
        RushEnd, Stagger, RushStagger, Defeated, Dismissed
    }

    public readonly record struct Input
    {
        public Vector Camera { get; init; }
        public Vector Player { get; init; }
        public bool Rematch { get; init; }
        public bool CorrectRoom { get; init; }
        public bool AlreadyDefeated { get; init; }
        public bool TransitionBusy { get; init; }
        public int PlayerState { get; init; }
        public bool PlayerGrounded { get; init; }
        public bool PlayerBusy { get; init; }
        public bool PaletteBusy { get; init; }
        public bool Ground { get; init; }
        public bool Wall { get; init; }
        public Vector Correction { get; init; }
        public bool OverlapsPlayer { get; init; }
        public int FreeSlots { get; init; }
        public int Roll { get; init; }
        public int SecondRoll { get; init; }
        public int Weapon { get; init; }
        public int Damage { get; init; }
    }

    public sealed class Output
    {
        public bool LockPlayer { get; internal set; }
        public bool ReleasePlayer { get; internal set; }
        public bool HealthPulse { get; internal set; }
        public bool ProbeTerrain { get; internal set; }
        public bool BeginDefeat { get; internal set; }
        public bool RotatePalette { get; internal set; }
        public bool RestorePalette { get; internal set; }
        public int ShakeTicks { get; internal set; }
        public int RandomReads { get; internal set; }
        public List<Drill> Drills { get; } = [];
    }

    public Phase State { get; private set; }
    public Vector Origin { get; private set; }
    public Vector StoredVelocity { get; private set; }
    public bool FacingRight { get; private set; }
    public int Health { get; private set; }
    public int Receiver { get; private set; }
    public int ContactDamage { get; private set; }
    public int TicksLeft { get; private set; }
    public int FlashTicks { get; private set; }
    public int OutstandingDrills { get; private set; }
    public int Selector { get; private set; }
    public int SelectorAge { get; private set; }

    private bool brake, forceWall, wallContact, holdingPlayer;
    private int normalReceiver, speed;

    // Control markers only, from assembly 25 at $3F:B8D8. The update reads
    // markers first and advances the selected script once on the way out.
    public bool FireMarker => Selector switch
    {
        5 => SelectorAge is >= 32 and < 36,
        7 => SelectorAge is >= 6 and < 10,
        _ => false
    };

    public bool EndMarker => Selector switch
    {
        1 or 4 => SelectorAge >= 14,
        2 => SelectorAge >= 9,
        3 => SelectorAge >= 6,
        5 or 11 => SelectorAge >= 76,
        6 => SelectorAge >= 28,
        7 => SelectorAge >= 56,
        _ => true
    };

    public TunnelRhinoControl() { }
    public TunnelRhinoControl(Vector placement) => Origin = placement;

    public Output Tick(Input input = default)
    {
        var output = new Output();
        switch (State)
        {
            case Phase.Dismissed:
            case Phase.Defeated:
                return output;
            case Phase.Room:
                // $3F:E622. The rematch has a separate room and player-state gate.
                if (input.Rematch ? !input.CorrectRoom : input.AlreadyDefeated)
                    State = Phase.Dismissed;
                else if (!input.Rematch || input.PlayerState == 0)
                {
                    output.LockPlayer = true;
                    State = Phase.WaitForPlayer;
                }
                return output;
            case Phase.WaitForPlayer:
                if (input.TransitionBusy || !input.PlayerGrounded)
                    return output;
                // $02:E13F runs before the camera-relative relocation.
                Face(input.Player);
                Origin = (input.Camera.X.Floor() + 208, input.Camera.Y.Floor() - 32);
                StoredVelocity = (0, 3);
                ContactDamage = 3;
                normalReceiver = Receiver = 0x18;
                State = Phase.Drop;
                Select(8);
                break;
            case Phase.Drop:
                Origin += StoredVelocity;
                if (Origin.Y.Floor() > input.Camera.Y.Floor() + 152)
                {
                    Probe(input, output);
                    if (input.Ground)
                    {
                        State = Phase.Landing;
                        TicksLeft = 20;
                    }
                }
                break;
            case Phase.Landing:
                if (TicksLeft != 0)
                    TicksLeft--;
                else
                {
                    State = Phase.Display;
                    Select(11);
                }
                break;
            case Phase.Display:
                if (EndMarker)
                {
                    State = Phase.Fill;
                    TicksLeft = 2;
                }
                break;
            case Phase.Fill:
                if (--TicksLeft != 0)
                    break;
                TicksLeft = 2;
                if (Health < 32)
                {
                    Health++;
                    output.HealthPulse = true;
                }
                else
                {
                    State = Phase.ChargeStart;
                    TicksLeft = 30;
                    output.ReleasePlayer = true;
                }
                break;
            default:
                // $02:DF64 restores the saved receiver before the action.
                if (FlashTicks > 0 && --FlashTicks == 0)
                    Receiver = normalReceiver;
                Fight(input, output);
                if (!holdingPlayer && input.PlayerState == 0x1E)
                    output.ReleasePlayer = true;
                if (input.Damage > 0)
                    React(input, output);
                break;
        }

        SelectorAge++;
        int loop = Selector switch { 2 => 12, 3 => 8, 5 => 83, 6 => 34, 7 => 62, _ => 0 };
        if (SelectorAge == loop)
            SelectorAge = 0;
        return output;
    }

    private void Select(int selector)
    {
        Selector = selector;
        SelectorAge = 0;
    }

    private void Face(Vector player) =>
        FacingRight = unchecked((short) (player.X.Floor() - Origin.X.Floor())) >= 0;

    private void SetSpeed(int subpixels)
    {
        speed = subpixels;
        // $02:D7F3 moves X alone. The vertical register from entry survives.
        StoredVelocity = (FixedSingle.FromSubpixels(speed), StoredVelocity.Y);
    }

    private void Probe(Input input, Output output)
    {
        output.ProbeTerrain = true;
        Origin += input.Correction;
        wallContact = input.Wall;
    }

    private void Fight(Input input, Output output)
    {
        switch (State)
        {
            case Phase.ChargeStart:
                // $3F:EB27..EB65. These are world X low-byte tests.
                if (wallContact)
                    FacingRight = !RightHalf;
                else
                    Face(input.Player);
                SetSpeed(FacingRight ? 1024 : -1024);
                if (!brake && (speed < 0) == RightHalf)
                {
                    output.RandomReads++;
                    brake = (input.Roll & 1) != 0;
                }
                else
                    brake = false;
                State = Phase.Windup;
                Select(1);
                break;
            case Phase.Windup:
                if (EndMarker)
                {
                    State = Phase.Charge;
                    Select(2);
                }
                break;
            case Phase.Charge:
                Origin += (StoredVelocity.X, 0);
                if (forceWall || !brake)
                {
                    Probe(input, output);
                    if (wallContact)
                    {
                        forceWall = false;
                        State = Phase.Impact;
                        TicksLeft = 60;
                        output.ShakeTicks = 50;
                    }
                }
                else if ((speed < 0) != RightHalf)
                {
                    State = Phase.Brake;
                    Select(5);
                }
                break;
            case Phase.Brake:
                Origin += (StoredVelocity.X, 0);
                if (speed != 0)
                    SetSpeed(speed > 0 ? speed - 64 : speed + 64);
                else if (OutstandingDrills != 0)
                {
                    TicksLeft = 0;
                    WaitForRecovery();
                }
                else
                {
                    wallContact = false;
                    State = Phase.SpreadStart;
                }
                break;
            case Phase.Impact:
            case Phase.RushImpact:
                output.RotatePalette = State == Phase.RushImpact;
                if (--TicksLeft != 0)
                {
                    if (holdingPlayer && input.PlayerGrounded)
                    {
                        holdingPlayer = false;
                        output.ReleasePlayer = true;
                    }
                    else if (!holdingPlayer && input.PlayerState == 0x12)
                    {
                        holdingPlayer = true;
                        output.LockPlayer = true;
                    }
                    break;
                }
                output.ReleasePlayer = holdingPlayer;
                holdingPlayer = false;
                if (State == Phase.Impact)
                    WaitForRecovery();
                else
                {
                    Select(4);
                    State = Phase.RushEnd;
                }
                break;
            case Phase.Wait:
                if (input.PlayerState != 0x74 && !input.PlayerBusy)
                {
                    TicksLeft = 30;
                    State = Phase.Delay;
                }
                break;
            case Phase.Delay:
                if (--TicksLeft == 0)
                {
                    holdingPlayer = false;
                    ContactDamage = 3;
                    Choose(input, output);
                }
                break;
            case Phase.VolleyStart:
                Face(input.Player);
                OutstandingDrills = 3;
                State = Phase.VolleyWindup;
                Select(6);
                break;
            case Phase.VolleyWindup:
                if (EndMarker)
                {
                    State = Phase.VolleySingle;
                    Select(7);
                }
                break;
            case Phase.VolleySingle:
                if (FireMarker)
                {
                    Emit(input, output, DrillKind.Line, 3);
                    State = Phase.VolleyLoop;
                }
                break;
            case Phase.VolleyLoop:
                if (EndMarker)
                    State = Phase.VolleyPair;
                break;
            case Phase.VolleyPair:
                if (FireMarker)
                {
                    Emit(input, output, DrillKind.Line, 2);
                    Emit(input, output, DrillKind.Line, 1);
                    State = Phase.VolleyFinish;
                }
                break;
            case Phase.VolleyFinish:
                if (EndMarker)
                {
                    forceWall = true;
                    brake = false;
                    State = Phase.ChargeStart;
                }
                break;
            case Phase.SpreadStart:
                Face(input.Player);
                State = Phase.Spread;
                break;
            case Phase.Spread:
                if (FireMarker)
                {
                    for (int i = 3; i > 0 && output.Drills.Count < input.FreeSlots; i--)
                        Emit(input, output, DrillKind.Spread, i);
                    // $3F:EA83 writes three even when $EC1A runs out of slots.
                    OutstandingDrills = 3;
                    State = Phase.SpreadEnd;
                }
                break;
            case Phase.SpreadEnd:
                if (EndMarker)
                    WaitForRecovery();
                break;
            case Phase.RushStart:
                output.RotatePalette = true;
                Face(input.Player);
                SetSpeed(FacingRight ? 1280 : -1280);
                TicksLeft = 30;
                brake = true;
                ContactDamage = 5;
                normalReceiver = Receiver = 0x0D;
                Select(1);
                State = Phase.RushWindup;
                break;
            case Phase.RushWindup:
                output.RotatePalette = true;
                if (EndMarker)
                {
                    Select(3);
                    State = Phase.Rush;
                }
                break;
            case Phase.Rush:
                output.RotatePalette = true;
                Origin += (StoredVelocity.X, 0);
                if (input.OverlapsPlayer)
                    Emit(input, output, DrillKind.Carry, 0);
                Probe(input, output);
                if (wallContact)
                {
                    State = Phase.RushImpact;
                    TicksLeft = 60;
                    output.ShakeTicks = 60;
                }
                break;
            case Phase.RushEnd:
            case Phase.RushStagger:
                output.RestorePalette = true;
                if (input.PaletteBusy || State == Phase.RushEnd && !EndMarker)
                    break;
                ContactDamage = 3;
                normalReceiver = Receiver = 0x18;
                if (State == Phase.RushEnd)
                    WaitForRecovery();
                else
                    Choose(input, output);
                break;
            case Phase.Stagger:
                if (--TicksLeft == 0)
                {
                    TicksLeft = 30;
                    FlashTicks = 90;
                    Choose(input, output);
                }
                break;
        }
    }

    private bool RightHalf => (Origin.X.Floor() & 0x80) != 0;

    private void WaitForRecovery()
    {
        State = Phase.Wait;
        Select(0);
    }

    // $3F:EBA1..EBE0. The second roll only applies to a high-health charge.
    private void Choose(Input input, Output output)
    {
        if (Health < 12)
        {
            if (!brake)
            {
                State = Phase.RushStart;
                return;
            }
        }
        else
        {
            output.RandomReads++;
            if ((input.Roll & 3) != 0)
            {
                output.RandomReads++;
                brake = (input.SecondRoll & 1) != 0;
                State = Phase.ChargeStart;
                return;
            }
        }
        brake = false;
        State = OutstandingDrills == 0 ? Phase.VolleyStart : Phase.ChargeStart;
    }

    private void React(Input input, Output output)
    {
        Health = System.Math.Max(0, Health - input.Damage);
        if (Health == 0)
        {
            State = Phase.Defeated;
            output.BeginDefeat = true;
            Select(10);
            return;
        }
        if (input.Weapon is 0x07 or 0x10 or 0x18 or 0x21)
        {
            TicksLeft = 30;
            Select(10);
            if (State is Phase.RushStart or Phase.RushWindup or Phase.Rush or Phase.RushImpact or Phase.RushEnd)
            {
                State = Phase.RushStagger;
                return;
            }
            State = Phase.Stagger;
        }
        FlashTicks = 60;
        Receiver = 1;
    }

    private void Emit(Input input, Output output, DrillKind kind, int number)
    {
        if (output.Drills.Count >= input.FreeSlots)
            return;
        Vector source = kind == DrillKind.Carry ? input.Player : Origin;
        int x = source.X.Floor();
        if (kind == DrillKind.Spread)
            x = AddLow(x, FacingRight ? 4 : -4);
        output.Drills.Add(new Drill(kind, number, (x, source.Y.Floor()), FacingRight));
    }

    private static int AddLow(int value, int delta) => (value & ~255) | ((value + delta) & 255);

    public void NotifyDrillRemoved()
    {
        if (OutstandingDrills != 0)
            OutstandingDrills--;
    }

    public enum DrillKind { Line, Spread, Carry }
    public enum DrillEffect { None, Pulse, MovePlayer, Release, Retire }

    public readonly record struct DrillInput
    {
        public bool OwnerDefeated { get; init; }
        public bool Offscreen { get; init; }
        public bool Ground { get; init; }
        public bool Wall { get; init; }
        public bool Terrain { get; init; }
        public Vector Correction { get; init; }
        public bool DestroyedByHit { get; init; }
    }

    /// <summary>Projectile 26, $08:AB9B. A Release result decrements the
    /// owner's drill count. Carry and owner-defeat removal bypass that path.</summary>
    [XSharp.Serialization.Serializable]
    public sealed class Drill
    {
        private enum Step { Created, Init, Separate, Travel, Embedded, Carry, Removed }

        public DrillKind Kind { get; private set; }
        public int Number { get; private set; }
        public Vector Origin { get; private set; }
        public Vector Velocity => (FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
        public int Selector { get; private set; }
        public int Health { get; private set; }
        public bool Removed => step == Step.Removed;

        private bool right;
        private Step step;
        private int vx, vy, separate, wait, pulse;

        public Drill() { }

        internal Drill(DrillKind kind, int number, Vector origin, bool facingRight)
        {
            Kind = kind;
            Number = number;
            Origin = origin;
            right = facingRight;
        }

        public DrillEffect Tick(DrillInput input = default)
        {
            if (Removed)
                return DrillEffect.None;
            if (step == Step.Created)
            {
                step = Step.Init;
                return DrillEffect.None;
            }
            if (input.OwnerDefeated)
                return Remove(false);

            switch (step)
            {
                case Step.Init:
                    Initialize();
                    break;
                case Step.Separate:
                    if (separate != 0)
                    {
                        separate--;
                        Origin += Velocity;
                    }
                    else if (--wait == 0)
                    {
                        vy = 0;
                        Selector = 12;
                        step = Step.Travel;
                    }
                    break;
                case Step.Travel:
                    if (Kind == DrillKind.Line && vx is not (1024 or -1024))
                        vx += right ? 64 : -64;
                    Origin += Velocity + input.Correction;
                    if (input.Terrain || input.Ground || input.Wall)
                    {
                        if (Kind == DrillKind.Line)
                            vx = right ? 0x50 : -0xB0;
                        else
                        {
                            // $08:AE47 shifts the native, positive-up Y register.
                            vx >>= 2;
                            vy >>= 2;
                        }
                        step = Step.Embedded;
                    }
                    break;
                case Step.Embedded:
                    Origin += Velocity;
                    if (input.Offscreen || input.DestroyedByHit)
                        return Remove(true);
                    return (pulse++ & 31) == 0 ? DrillEffect.Pulse : DrillEffect.None;
                case Step.Carry:
                    vy = unchecked((short) (vy - 64));
                    Origin += Velocity + input.Correction;
                    if (input.Ground)
                        return Remove(false);
                    if (input.Wall)
                        vx = 0;
                    return DrillEffect.MovePlayer;
            }
            return input.DestroyedByHit && Kind != DrillKind.Carry ? Remove(true) : DrillEffect.None;
        }

        private void Initialize()
        {
            switch (Kind)
            {
                case DrillKind.Line:
                    Origin = (Origin.X + (right ? 46 : -46), AddLow(Origin.Y.Floor(), -8));
                    separate = Number == 3 ? 0 : 16;
                    wait = Number == 3 ? 160 : 96;
                    vy = Number switch { 1 => -256, 2 => 256, _ => 0 };
                    Health = 18;
                    Selector = 15;
                    step = Step.Separate;
                    break;
                case DrillKind.Spread:
                    // $86:EFD6, $86:EFE7 and the velocity pairs at $86:E18E.
                    (int x, int y, vx, vy) = Number switch
                    {
                        3 => (-18, -24, -361, 361),
                        2 => (14, -24, 361, 361),
                        _ => (right ? 40 : -40, -8, right ? 512 : -512, 0)
                    };
                    Origin += (x, y);
                    Health = 16;
                    Selector = 11 + Number;
                    step = Step.Travel;
                    break;
                case DrillKind.Carry:
                    vx = right ? 256 : -256;
                    vy = 1024;
                    step = Step.Carry;
                    break;
            }
        }

        private DrillEffect Remove(bool release)
        {
            step = Step.Removed;
            return release ? DrillEffect.Release : DrillEffect.Retire;
        }
    }
}
