using XSharp.Engine;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>X3 $52. One call per body dispatch. The host resolves terrain, hits and child slots.</summary>
[XSharp.Serialization.Serializable]
public sealed class BlizzardBuffaloControl
{
    public enum Phase
    {
        Waiting, Loading, PreparingEntry, Entering, Braking, Announcing, Filling, WaitingForAction, Choosing,
        PreparingCharge, Charging, ChargePause, ChargeRecovery,
        StartingVolley, Throwing, ThrowRecovery, BetweenThrows,
        PreparingGrab, GrabRun, Carrying, ReleasedRun, Slam, GrabRecovery,
        PreparingBeam, Beam, BeamRecovery, Stagger, Defeated, Finished
    }

    public readonly record struct AcceptedHit(int HealthAfter, byte WeaponColumn);
    public readonly record struct Input(Vector Camera, Vector Player,
        bool AlreadyCleared = false, bool PlayerBusy = false, bool Loading = false, bool SuspendWait = false,
        bool PlayerDefeated = false, bool GrabContact = false, bool Struggle = false,
        bool SideContact = false, Vector? ResolvedOrigin = null, bool ProjectileSlotAvailable = true,
        AcceptedHit? Hit = null, bool MusicEnabled = true,
        Func<Vector, Vector, BlizzardBuffaloTerrain.Contact>? Terrain = null);

    // Enemy projectile $20, subdispatch 0 or 2. AimOffset is the launch bias, not a speed.
    public readonly record struct Projectile(Vector Origin, Direction Facing, int AimOffset, bool Beam, bool Allocated);

    public record struct Result
    {
        public bool LockPlayer, UnlockPlayer, RequestRematchSetup, RequestHelper, RequestTrail;
        public bool Shake, ProbeTerrain, Capture, Release, TurnPlayer, StartDefeat, Remove;
        public byte Cue, Song, DamageCue;
        public Projectile? Shot;
        public Vector? HeldPlayer;
        public Vector TrailOrigin;
    }

    public Phase State { get; private set; }
    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public Direction Facing { get; private set; }
    public int Health { get; private set; }
    public int ContactDamage { get; private set; }
    public int Receiver { get; private set; }
    public int FlashTicks { get; private set; }
    public int Timer { get; private set; }
    public bool Visible { get; private set; }
    public bool UntilWall { get; private set; }
    public int LiveShards { get; private set; }
    public int ShotsRemaining => State is Phase.Throwing or Phase.ThrowRecovery or Phase.BetweenThrows ? counter : 0;

    private readonly bool rematch;
    private bool hasCharged, againstWall;
    private bool staggerHeldBeam;
    public bool HoldsBeam => State == Phase.Beam || State == Phase.Stagger && staggerHeldBeam;
    private int counter, trailClock, normalReceiver, waitStage;
    private int Sign => Facing == Direction.RIGHT ? 1 : -1;

    public BlizzardBuffaloControl(Vector placement, bool rematch = false)
    {
        Origin = placement;
        this.rematch = rematch;
    }

    // $08:9F5E decrements the body count only for ordinary projectile retirements.
    public void RetireShard()
    {
        if (LiveShards > 0)
            LiveShards--;
    }

    public Result Advance(Input input, Func<byte> draw, Action? resolveContacts = null)
    {
        Result result = default;
        switch (State)
        {
            case Phase.Finished:
            case Phase.Defeated:
                return result;
            case Phase.Waiting:
                // $03:C8A1. Stage $0C skips the cleared bit and waits for the player.
                if (!rematch && input.AlreadyCleared)
                {
                    result.Remove = true;
                    State = Phase.Finished;
                    return result;
                }
                if (rematch && input.PlayerBusy)
                    return result;
                result.LockPlayer = true;
                result.RequestRematchSetup = rematch;
                if (input.MusicEnabled)
                    result.Song = 0x27;
                State = Phase.Loading;
                return result;

            case Phase.Loading:
                if (input.Loading)
                    return result;
                // The original faces the player before replacing the placement coordinates.
                Face(input.Player);
                Origin = (input.Camera.X.Floor() + 320, (input.Camera.Y.Floor() & 0xFF00) + (rematch ? 159 : 143));
                Velocity = (-2, 0);
                ContactDamage = 1;
                normalReceiver = Receiver = 0x13;
                Select(Phase.PreparingEntry, 5);
                return result;

            case Phase.PreparingEntry:
                result.RequestHelper = true;
                State = Phase.Entering;
                break;
            case Phase.Entering:
                Move(ref result);
                if (Origin.X.Floor() <= input.Camera.X.Floor() + 192)
                    Select(Phase.Braking, 6);
                break;
            case Phase.Braking:
                if (EndMarker)
                    Select(Phase.Announcing, 14);
                break;
            case Phase.Announcing:
                if (EndMarker)
                {
                    State = Phase.Filling;
                    Timer = 2;
                }
                break;
            case Phase.Filling:
                // $03:C9BE tests for full HP on the next alternate tick after the last increment.
                if (--Timer == 0)
                {
                    Timer = 2;
                    if (Health < 32)
                    {
                        Health++;
                        result.Cue = 0x15;
                    }
                    else
                    {
                        Timer = 30;
                        State = Phase.WaitingForAction;
                        result.UnlockPlayer = true;
                        if (input.MusicEnabled)
                            result.Song = 0x1A;
                    }
                }
                break;
            default:
                if (FlashTicks > 0 && --FlashTicks == 0)
                    Receiver = normalReceiver;
                Fight(input, draw, ref result);
                resolveContacts?.Invoke();
                if (input.Hit is { } hit)
                    ApplyHit(hit, ref result);
                break;
        }

        // $02:D636 and $04:B94A run after state dispatch, even when the selector changed.
        int x = Origin.X.Floor() - input.Camera.X.Floor();
        int y = Origin.Y.Floor() - input.Camera.Y.Floor();
        Visible = x is >= -32 and < 288 && y is >= -32 and < 256;
        TickPose();
        return result;
    }

    private void Fight(Input input, Func<byte> draw, ref Result result)
    {
        switch (State)
        {
            case Phase.WaitingForAction:
                if (input.SuspendWait)
                {
                    if (waitStage == 0)
                    {
                        waitStage++;
                        ContactDamage = 0;
                        SetPose(14);
                    }
                    else if (waitStage == 1)
                    {
                        waitStage++;
                        SetPose(0);
                    }
                }
                else if (--Timer == 0)
                {
                    ContactDamage = 3;
                    waitStage = 0;
                    State = Phase.Choosing;
                }
                Face(input.Player);
                break;
            case Phase.Choosing:
                Choose(input.Player.Y.Floor(), draw, ref result);
                break;

            case Phase.PreparingCharge:
                if (EndMarker)
                {
                    ContactDamage = 5;
                    Select(Phase.Charging, 5);
                }
                break;
            case Phase.Charging:
                Move(ref result);
                Probe(input, ref result);
                if (againstWall)
                {
                    result.Shake = true;
                    result.Cue = 0x49;
                    Timer = 60;
                    State = Phase.ChargePause;
                }
                else if (!UntilWall && --Timer == 0)
                {
                    Timer = 2;
                    State = Phase.ChargePause;
                }
                break;
            case Phase.ChargePause:
                if (--Timer == 0)
                    Select(Phase.ChargeRecovery, 6);
                break;
            case Phase.ChargeRecovery:
            case Phase.GrabRecovery:
                if (EndMarker)
                    Wait();
                break;

            case Phase.StartingVolley:
                Face(input.Player);
                Timer = counter = 3;
                Select(Phase.Throwing, 10);
                break;
            case Phase.Throwing:
                if (ReleaseMarker)
                {
                    // $03:CE2F. A failed allocation still consumes the attempt and queues $70.
                    result.Shot = new Projectile(Origin.RoundToFloor() + (Sign * 32, -20), Facing,
                        (2 - counter) * 32, false, input.ProjectileSlotAvailable);
                    if (input.ProjectileSlotAvailable)
                        LiveShards++;
                    counter--;
                    result.Cue = 0x70;
                    State = Phase.ThrowRecovery;
                }
                break;
            case Phase.ThrowRecovery:
                if (EndMarker)
                    Select(Phase.BetweenThrows, 12);
                break;
            case Phase.BetweenThrows:
                if (EndMarker)
                {
                    Face(input.Player);
                    if (counter > 0)
                        Select(Phase.Throwing, 10);
                    else
                        Wait();
                }
                break;

            case Phase.PreparingGrab:
                if (EndMarker)
                    Select(Phase.GrabRun, 8);
                break;
            case Phase.GrabRun:
                Move(ref result);
                // $03:CC4C sends zero player HP directly to the wall probe at $03:CC67.
                if (!input.PlayerDefeated && input.GrabContact)
                {
                    // $03:CF4D turns both actors when the carry would start on the outer half.
                    int middle = rematch ? 0xE00 : 0x1800;
                    if ((Origin.X.Floor() >= middle) == (Facing == Direction.RIGHT))
                    {
                        Facing = Facing.Oposite();
                        Velocity = (-Velocity.X, 0);
                        result.TurnPlayer = true;
                        Timer = 0;
                    }
                    result.Capture = true;
                    result.HeldPlayer = Origin.RoundToFloor() + (Sign * 24, -6);
                    State = Phase.Carrying;
                }
                else
                {
                    Probe(input, ref result);
                    if (againstWall)
                        Select(Phase.GrabRecovery, 9);
                }
                break;
            case Phase.Carrying:
                Move(ref result);
                result.HeldPlayer = Origin.RoundToFloor() + (Sign * 24, -6);
                if (input.Struggle)
                    counter++;
                if (++Timer >= 30)
                {
                    if (counter >= 5)
                    {
                        State = Phase.ReleasedRun;
                        result.Release = true;
                    }
                    else
                        Timer = counter = 0;
                }
                Probe(input, ref result);
                if (againstWall)
                {
                    result.Release = true;
                    ContactDamage = 5;
                    Timer = 4;
                    State = Phase.Slam;
                }
                break;
            case Phase.ReleasedRun:
                Move(ref result);
                Probe(input, ref result);
                if (againstWall)
                    RecoverGrab();
                break;
            case Phase.Slam:
                if (--Timer == 0)
                    RecoverGrab();
                break;

            case Phase.PreparingBeam:
                if (EndMarker)
                {
                    Timer = 180;
                    result.Shot = new Projectile(Origin.RoundToFloor() + (Sign * 26, 0), Facing,
                        0, true, input.ProjectileSlotAvailable);
                    normalReceiver = Receiver = 0x0D;
                    Select(Phase.Beam, 2);
                }
                break;
            case Phase.Beam:
                if (--Timer == 0)
                    Select(Phase.BeamRecovery, 3);
                break;
            case Phase.BeamRecovery:
                if (EndMarker)
                {
                    hasCharged = false;
                    normalReceiver = Receiver = 0x13;
                    Wait();
                }
                break;
            case Phase.Stagger:
                if (--Timer == 0)
                {
                    Timer = 30;
                    waitStage = 0;
                    FlashTicks = 90;
                    Select(Phase.WaitingForAction, 0);
                }
                else if ((Timer & 7) == 0)
                {
                    Origin += (-Sign * 4, 0);
                    Probe(input, ref result);
                }
                break;
        }
    }

    private void RecoverGrab()
    {
        ContactDamage = 3;
        Select(Phase.GrabRecovery, 9);
    }

    private void Face(Vector player)
    {
        Facing = player.X.Floor() < Origin.X.Floor() ? Direction.LEFT : Direction.RIGHT;
    }

    private void Move(ref Result result)
    {
        Origin += Velocity;
        if (++trailClock == 5)
        {
            trailClock = 0;
            result.RequestTrail = true;
            result.TrailOrigin = Origin.RoundToFloor() + (-Sign * 40, 32);
        }
    }

    private void Probe(Input input, ref Result result)
    {
        result.ProbeTerrain = true;
        if (input.Terrain != null)
        {
            var contact = input.Terrain(Origin, State == Phase.Stagger ? new Vector(-Sign * 4, 0) : Velocity);
            Origin = contact.Position;
            againstWall = contact.SideContact;
            return;
        }
        againstWall = input.SideContact;
        if (input.ResolvedOrigin is { } position)
            Origin = position;
    }

    private void Wait()
    {
        Timer = 30;
        waitStage = 0;
        ContactDamage = 3;
        Select(Phase.WaitingForAction, 0);
    }

    // $03:CAA7, $06:EAA5. The high bit belongs to the low byte of the player's Y.
    private void Choose(int playerY, Func<byte> draw, ref Result result)
    {
        int choice = !hasCharged ? 0
            : !Visible ? ((draw() & 1) == 0 ? 2 : 8)
            : LiveShards != 0 ? 2
            : (playerY & 128) == 0 ? (againstWall ? 10 : 6)
            : (draw() & 3) switch { 0 => 4, 1 => 8, 2 => 6, _ => 2 };
        switch (choice)
        {
            case 4:
                Velocity = (Sign * 3, 0);
                Select(Phase.PreparingGrab, 7);
                return;
            case 6:
                State = Phase.StartingVolley;
                return;
            case 8 when Health < 17 && LiveShards == 0:
                result.Cue = 0x71;
                normalReceiver = Receiver = 0x0D;
                Select(Phase.PreparingBeam, 1);
                return;
            case 10:
                Facing = Facing.Oposite();
                Timer = 30;
                break;
            case 0:
            case 8:
                counter = (draw() & 1) + 1;
                Timer = 120;
                break;
        }

        UntilWall = choice == 2;
        hasCharged = true;
        Velocity = (Sign * 3, 0);
        Select(Phase.PreparingCharge, 4);
    }

    // A weapon may hit from the body pass or via an external physical attack.
    internal Result AcceptHit(AcceptedHit hit)
    {
        Result result = default;
        ApplyHit(hit, ref result);
        return result;
    }

    private void ApplyHit(AcceptedHit hit, ref Result result)
    {
        Health = hit.HealthAfter;
        if (Health == 0)
        {
            result.StartDefeat = true;
            Select(Phase.Defeated, 13);
            return;
        }
        result.DamageCue = 0x21;
        if (BlizzardBuffaloContact.Staggers(hit.WeaponColumn))
        {
            result.Release = true;
            Timer = 30;
            Select(Phase.Stagger, 13);
        }
        FlashTicks = 60;
        Receiver = 1;
    }

    // $3F:B4B7, assembly $61. Store only the controller's cursor in a save.
    private readonly record struct Cel(int Duration, int Frame, bool Release = false);
    private static readonly Cel[][] Scripts =
    [
        [new(255, 0)],
        [new(7, 0), new(7, 1), new(6, 3), new(6, 4), new(6, 5), new(6, 18), new(6, 17), new(6, 8)],
        [new(5, 6), new(5, 7), new(5, 8)],
        [new(6, 17), new(6, 18), new(6, 5), new(6, 4), new(6, 3), new(7, 1), new(7, 0)],
        [new(8, 0), new(8, 1), new(6, 2)],
        [new(255, 2)],
        [new(6, 2), new(7, 1), new(7, 0)],
        [new(8, 0), new(8, 1), new(7, 10), new(7, 11)],
        [new(255, 12)],
        [new(6, 11), new(6, 10), new(8, 2), new(8, 0)],
        [new(7, 0), new(7, 1), new(6, 2), new(6, 3), new(6, 4), new(6, 13), new(6, 14, true), new(6, 15)],
        [new(6, 13), new(6, 14, true), new(6, 15)],
        [new(7, 13), new(7, 2), new(7, 0)],
        [new(255, 16)],
        [new(8, 0), new(7, 1), new(7, 2), new(13, 9), new(7, 10), new(7, 11), new(7, 12),
            new(7, 11), new(7, 10), new(255, 0)]
    ];

    public int Selector { get; private set; }
    public int Remaining { get; private set; }
    private int index;
    public int Frame => Scripts[Selector][index].Frame;
    public bool ReleaseMarker => Scripts[Selector][index].Release;
    public bool EndMarker => Remaining != 0 && index + 1 == Scripts[Selector].Length;

    private void Select(Phase next, int selector)
    {
        // $1F56 mirrors the command, preserved through an interrupt until recovery.
        staggerHeldBeam = next == Phase.Stagger && HoldsBeam;
        State = next;
        SetPose(selector);
    }

    private void SetPose(int selector)
    {
        Selector = selector;
        index = 0;
        Remaining = Scripts[Selector][index].Duration;
    }

    private void TickPose()
    {
        if (--Remaining != 0)
            return;
        index = index + 1 == Scripts[Selector].Length ? Selector switch { 10 => 5, 14 => 9, _ => 0 } : index + 1;
        Remaining = Scripts[Selector][index].Duration;
    }
}
