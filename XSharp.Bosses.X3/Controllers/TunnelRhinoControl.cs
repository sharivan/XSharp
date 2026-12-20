using XSharp.Math.Fixed;
using Vector = XSharp.Math.Fixed.Geometry.Vector;

namespace XSharp.Bosses.X3;

/// <summary>X3 event 55. One Tick dispatches one body update. The host supplies
/// world probes, accepted weapon damage and random bytes in consumption order.</summary>
[XSharp.Serialization.Serializable]
public sealed partial class TunnelRhinoControl
{
    public enum Phase
    {
        Room, WaitForPlayer, Drop, Landing, Display, Fill,
        ChargeStart, Windup, Charge, Brake, Impact, Wait, Delay,
        VolleyStart, VolleyWindup, VolleySingle, VolleyLoop, VolleyPair, VolleyFinish,
        SpreadStart, Spread, SpreadEnd, RushStart, RushWindup, Rush, RushImpact,
        RushEnd, Stagger, RushStagger, Defeated, Dismissed
    }

    public readonly record struct Terrain(bool Ground, bool Wall, Vector Correction, bool Ceiling = false);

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
        public bool RequestMusic { get; init; }
        public int FrameCounter { get; init; }
        // Live callbacks take precedence over the injected values below.
        public Func<Vector, Terrain>? Probe { get; init; }
        public Func<Vector, bool>? Overlap { get; init; }
        public Func<int, (int Weapon, int Damage)>? ResolveHit { get; init; }
        public Func<int>? NextRandom { get; init; }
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
        public int EntryCommand { get; internal set; }
        public int? Music { get; internal set; }
        public List<int> Sounds { get; } = [];
        public bool DashEffect { get; internal set; }
        public Vector DashEffectOrigin { get; internal set; }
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

    // $3F:B8D8, assembly $25. Every last step has bit 7. Its signed
    // displacement loops to the start or holds the last pose.
    private readonly record struct Step(int Duration, int Pose, bool Fire = false);

    private static readonly Step[][] Scripts =
    [
        [new(255, 0)],
        [new(6, 0), new(4, 1), new(4, 2), new(6, 5)],
        [new(3, 6), new(3, 7), new(3, 8), new(3, 9)],
        [new(2, 6), new(2, 7), new(2, 8), new(2, 9)],
        [new(6, 5), new(4, 2), new(4, 1), new(6, 0)],
        [new(4, 5), new(4, 10), new(4, 4), new(6, 11), new(4, 23), new(4, 37), new(6, 23),
         new(4, 13, true), new(4, 14), new(4, 13), new(8, 15), new(6, 16), new(6, 17),
         new(6, 4), new(6, 3), new(7, 0)],
        [new(6, 0), new(4, 3), new(4, 4), new(6, 12), new(4, 24), new(4, 38), new(6, 24)],
        [new(6, 24), new(4, 18, true), new(4, 19), new(4, 18), new(8, 20), new(6, 21),
         new(6, 22), new(6, 12), new(6, 4), new(6, 3), new(6, 0)],
        [new(255, 1)],
        [new(255, 25)],
        [new(255, 25)],
        [new(6, 0), new(4, 1), new(4, 2), new(6, 5), new(2, 6), new(2, 7), new(2, 8), new(2, 9),
         new(2, 6), new(2, 7), new(2, 8), new(2, 9), new(2, 6), new(2, 7), new(2, 8), new(2, 9),
         new(4, 5), new(4, 10), new(4, 3), new(4, 4), new(4, 11), new(4, 23), new(4, 37), new(4, 23), new(255, 11)],
        [new(3, 26), new(3, 27), new(3, 28)],
        [new(3, 29), new(3, 30), new(3, 31)],
        [new(3, 32), new(3, 33), new(3, 34)],
        [new(3, 35), new(3, 36)]
    ];

    private static int StepIndex(int selector, int age)
    {
        var steps = Scripts[selector];
        for (int i = 0; i < steps.Length - 1; i++)
            if ((age -= steps[i].Duration) < 0)
                return i;
        return steps.Length - 1;
    }

    public static int GetFrame(int selector, int age) => Scripts[selector][StepIndex(selector, age)].Pose;

    public static int AdvanceSelector(int selector, int age)
    {
        int duration = 0;
        foreach (var step in Scripts[selector])
            duration += step.Duration;
        if (++age < duration)
            return age;
        return selector is 2 or 3 or 5 or 6 or 7 or >= 12 ? 0 : duration - Scripts[selector][^1].Duration;
    }

    public int Frame => GetFrame(Selector, SelectorAge);
    public bool FireMarker => Scripts[Selector][StepIndex(Selector, SelectorAge)].Fire;
    public bool EndMarker => StepIndex(Selector, SelectorAge) == Scripts[Selector].Length - 1;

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
                    output.EntryCommand = 0x5D;
                    if (input.RequestMusic)
                        output.Music = 0x27;
                    State = Phase.WaitForPlayer;
                }
                return output;
            case Phase.WaitForPlayer:
                if (input.TransitionBusy || !input.PlayerGrounded)
                    return output;
                // $02:E13F runs before the camera-relative relocation.
                Face(input.Player);
                Origin = input.Camera.RoundToFloor() + new Vector(208, -32) + (Origin - Origin.RoundToFloor());
                StoredVelocity = (0, 3);
                ContactDamage = 3;
                normalReceiver = Receiver = 0x18;
                State = Phase.Drop;
                Select(8);
                break;
            case Phase.Drop:
                Origin += StoredVelocity;
                if (Origin.Y.Floor() > input.Camera.Y.Floor() + 152 && Probe(input, output).Ground)
                {
                    State = Phase.Landing;
                    TicksLeft = 20;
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
                    output.Sounds.Add(0x15);
                }
                else
                {
                    State = Phase.ChargeStart;
                    TicksLeft = 30;
                    output.ReleasePlayer = true;
                    if (input.RequestMusic)
                        output.Music = 0x1A;
                }
                break;
            default:
                // $02:DF64 restores the saved receiver before the action.
                if (FlashTicks > 0 && --FlashTicks == 0)
                    Receiver = normalReceiver;
                Fight(input, output);
                if (!holdingPlayer && input.PlayerState == 0x1E)
                    output.ReleasePlayer = true;
                // $3F:E7A7 checks the new receiver and corrected position.
                var (weapon, damage) = input.ResolveHit?.Invoke(Receiver) ?? (input.Weapon, input.Damage);
                if (damage > 0)
                    React(weapon, damage, output);
                break;
        }

        SelectorAge = AdvanceSelector(Selector, SelectorAge);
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

    private Terrain Probe(Input input, Output output)
    {
        output.ProbeTerrain = true;
        var terrain = input.Probe?.Invoke(Origin) ?? new Terrain(input.Ground, input.Wall, input.Correction);
        Origin += terrain.Correction;
        wallContact = terrain.Wall;
        return terrain;
    }

    private static int RandomByte(Input input, Output output)
    {
        output.RandomReads++;
        return input.NextRandom?.Invoke() ?? (output.RandomReads == 1 ? input.Roll : input.SecondRoll);
    }

    private void Move(Input input, Output output)
    {
        Origin += (StoredVelocity.X, 0);
        // $3F:EC7D checks the frame counter before any contact correction.
        if ((input.FrameCounter & 3) == 0)
        {
            output.DashEffect = true;
            output.DashEffectOrigin = Origin;
        }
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
                    brake = (RandomByte(input, output) & 1) != 0;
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
                Move(input, output);
                if (forceWall || !brake)
                {
                    Probe(input, output);
                    if (wallContact)
                    {
                        forceWall = false;
                        State = Phase.Impact;
                        TicksLeft = 60;
                        output.ShakeTicks = 50;
                        output.Sounds.Add(0x49);
                    }
                }
                else if ((speed < 0) != RightHalf)
                {
                    State = Phase.Brake;
                    Select(5);
                    output.Sounds.Add(0x72);
                }
                break;
            case Phase.Brake:
                Move(input, output);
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
                    output.Sounds.Add(0x70);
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
                Move(input, output);
                if (input.Overlap?.Invoke(Origin) ?? input.OverlapsPlayer)
                    Emit(input, output, DrillKind.Carry, 0);
                Probe(input, output);
                if (wallContact)
                {
                    State = Phase.RushImpact;
                    TicksLeft = 60;
                    output.ShakeTicks = 60;
                    output.Sounds.Add(0x49);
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
            if ((RandomByte(input, output) & 3) != 0)
            {
                brake = (RandomByte(input, output) & 1) != 0;
                State = Phase.ChargeStart;
                return;
            }
        }
        brake = false;
        State = OutstandingDrills == 0 ? Phase.VolleyStart : Phase.ChargeStart;
    }

    private void React(int weapon, int damage, Output output)
    {
        Health = System.Math.Max(0, Health - damage);
        if (Health == 0)
        {
            State = Phase.Defeated;
            output.BeginDefeat = true;
            Select(10);
            return;
        }
        if (TunnelRhinoContact.IsWeakness(weapon))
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
        output.Sounds.Add(0x21);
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
}
