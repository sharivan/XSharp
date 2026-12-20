using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X1;

public enum StormEagleRoomPhase { CheckEntrance, Waiting, Aligning, Finished }
[Flags]
public enum StormEagleRoomEvent { None = 0, Retire = 1, HoldPlayer = 2, SpawnBoss = 4 }

/// <summary>X1 type 2 event $20 at $87:FD4F. Outputs requests to the room host only.</summary>
[XSharp.Serialization.Serializable]
public sealed class StormEagleRoomControl
{
    public const int BossId = 0x52;
    public StormEagleRoomPhase Phase { get; private set; }
    public int EntranceX { get; private set; }
    public bool Refight { get; private set; }
    public int RequestedLeft => Refight ? 0x1060 : 0x1B60;
    public int? RequestedTop => Refight ? null : 47;

    public void Initialize(int entranceX, bool refight)
    {
        EntranceX = entranceX;
        Refight = refight;
        Phase = StormEagleRoomPhase.CheckEntrance;
    }

    public StormEagleRoomEvent Advance(int playerX, int cameraLeft, bool freeEnemySlot)
    {
        var result = StormEagleRoomEvent.None;
        switch (Phase)
        {
            case StormEagleRoomPhase.CheckEntrance:
                // The first check only arms the event if X has not passed it already.
                if (playerX > EntranceX)
                {
                    Phase = StormEagleRoomPhase.Finished;
                    return StormEagleRoomEvent.Retire;
                }
                Phase = StormEagleRoomPhase.Waiting;
                break;
            case StormEagleRoomPhase.Waiting:
                if (playerX > EntranceX)
                {
                    Phase = StormEagleRoomPhase.Aligning;
                    result = StormEagleRoomEvent.HoldPlayer;
                    // $87:FDA7 also checks alignment on the crossing update.
                    goto case StormEagleRoomPhase.Aligning;
                }
                break;
            case StormEagleRoomPhase.Aligning:
                if (cameraLeft == RequestedLeft && freeEnemySlot)
                {
                    Phase = StormEagleRoomPhase.Finished;
                    return result | StormEagleRoomEvent.SpawnBoss;
                }
                break;
        }
        return result;
    }
}

public enum StormEagleAttack { Wind, Dive, Tornado, Egg }
public enum StormEaglePhase
{
    Admission, EntryDelay, Entrance, Descending, Landing, Filling, ReleaseDelay,
    BeginAttack, WindDescent, Wind, WindRest, Climb, Dive, BelowScreen, Return, Hover,
    TornadoDescent, TornadoWindup, TornadoRecovery, EggClimb, EggRelease, EggRecovery,
    Defeat, Retired
}

public enum StormEagleEmission { None, WindEffect, Tornado, Egg }

/// <summary>HealthAfterHit is the low seven bits returned by the host's accepted weapon pass.</summary>
public readonly record struct StormEagleInput(Vector Player, Vector Camera,
    bool AlreadyCleared = false, bool MusicEnabled = true, byte? HealthAfterHit = null,
    bool DefeatFinished = false);

public readonly record struct StormEagleStep
{
    public bool ReleasePlayer { get; init; }
    public bool HealthTick { get; init; }
    public bool ChangeCameraBounds { get; init; }
    public bool HitCue { get; init; }
    public bool StartDefeat { get; init; }
    public byte Music { get; init; }
    public byte Sound { get; init; }
    public int PlayerShiftX { get; init; }
    public StormEagleEmission Request { get; init; }
    public Vector RequestOrigin { get; init; }
    public bool RequestFacesRight { get; init; }
}

/// <summary>
/// X1 USA $87:D85C. One call is an actor update. The floor service returns a corrected
/// position for a landing or null in free flight. The caller allocates effects and children.
/// </summary>
[XSharp.Serialization.Serializable]
public sealed class StormEagleControl
{
    public StormEaglePhase Phase { get; private set; }
    public StormEagleAttack Attack { get; private set; }
    public Vector Origin { get; private set; }
    public Vector StoredVelocity { get; private set; }
    public bool FacesRight { get; private set; }
    public bool Airborne { get; private set; }
    public bool Refight { get; private set; }
    public int MinCameraX { get; private set; }
    public int MaxCameraX { get; private set; }
    public int Health { get; private set; }
    public int Timer { get; private set; }
    public int PendingDives { get; private set; }
    public int HitCooldown { get; private set; }
    public int ReceiverRow => HitCooldown > 0 ? 5 : 7;
    public int Selector { get; private set; }
    public int PoseTick { get; private set; }
    private int effectTimer;
    private int Sign => FacesRight ? 1 : -1;

    public void Initialize(bool refight, Vector slotPosition = default, bool initiallyFacingRight = false)
    {
        Refight = refight;
        Origin = slotPosition;
        StoredVelocity = Vector.NULL_VECTOR;
        FacesRight = initiallyFacingRight;
        Airborne = false;
        Timer = Health = PendingDives = HitCooldown = effectTimer = 0;
        MinCameraX = MaxCameraX = 0;
        Phase = StormEaglePhase.Admission;
        Attack = StormEagleAttack.Wind;
        Pose(-1);
    }

    public StormEagleStep Advance(StormEagleInput input, Func<ushort> nextRandom,
        Func<Vector, Vector?>? resolveLanding = null, Func<StormEagleStep, byte?>? afterMotion = null)
    {
        StormEagleStep output = default;
        int left = input.Camera.X.Floor();
        int top = input.Camera.Y.Floor();
        switch (Phase)
        {
            case StormEaglePhase.Admission:
                if (!Refight && input.AlreadyCleared)
                {
                    Phase = StormEaglePhase.Retired;
                    return output;
                }
                Phase = StormEaglePhase.EntryDelay;
                Timer = 60;
                if (input.MusicEnabled)
                    output = output with { Music = 0x2E };
                goto case StormEaglePhase.EntryDelay;
            case StormEaglePhase.EntryDelay:
                if (--Timer == 0)
                    Phase = StormEaglePhase.Entrance;
                return output;
            case StormEaglePhase.Entrance:
                Place(left + 208, top);
                StoredVelocity = (0, 1);
                Airborne = true;
                Pose(5);
                Phase = StormEaglePhase.Descending;
                return output;
            case StormEaglePhase.Descending:
                MoveY();
                output = AdvancePose();
                if (Land(resolveLanding))
                {
                    Pose(11);
                    Phase = StormEaglePhase.Landing;
                }
                return output;
            case StormEaglePhase.Landing:
                // Selector $0B first reads the end marker after 24 + 6 + 12 + 5 ticks.
                if (++PoseTick == 47)
                    Phase = StormEaglePhase.Filling;
                return output;
            case StormEaglePhase.Filling:
                if ((++Timer & 1) != 0)
                {
                    output = output with { HealthTick = true, Sound = 0x0C };
                    if (++Health == 32)
                    {
                        MinCameraX = (left & 0xFF00) - 256;
                        MaxCameraX = MinCameraX + 512;
                        Timer = 30;
                        Phase = StormEaglePhase.ReleaseDelay;
                        output = output with { ChangeCameraBounds = true, Music = input.MusicEnabled ? (byte)0x1E : (byte)0 };
                    }
                }
                return output;
            case StormEaglePhase.ReleaseDelay:
                if (--Timer != 0)
                    return output;
                Phase = StormEaglePhase.BeginAttack;
                return output with { ReleasePlayer = true };
            case StormEaglePhase.Defeat:
                if (!input.DefeatFinished)
                    return output;
                Phase = StormEaglePhase.Retired;
                if (!Refight)
                    return output;
                MinCameraX = 0x0D00;
                MaxCameraX = 0x1200;
                return output with { ChangeCameraBounds = true, Music = 0x1B };
            case StormEaglePhase.Retired:
                return output;
        }

        output = AdvanceAttack(input, nextRandom, resolveLanding);
        // $87:D9A1 runs the attack before the common weapon pass.
        if ((afterMotion?.Invoke(output) ?? input.HealthAfterHit) is byte hp)
        {
            Health = hp;
            if (hp == 0)
            {
                Face(input.Player);
                Pose(10);
                Phase = StormEaglePhase.Defeat;
                return output with { HitCue = true, StartDefeat = true };
            }
            if (HitCooldown == 0)
            {
                HitCooldown = 60;
                output = output with { HitCue = true };
            }
        }
        if (HitCooldown != 0)
            HitCooldown--;
        return output;
    }

    private StormEagleStep AdvanceAttack(StormEagleInput input, Func<ushort> nextRandom,
        Func<Vector, Vector?>? resolveLanding)
    {
        StormEagleStep output = default;
        int top = input.Camera.Y.Floor();
        switch (Phase)
        {
            case StormEaglePhase.BeginAttack:
                Begin(input.Player, nextRandom);
                break;
            case StormEaglePhase.WindDescent:
            case StormEaglePhase.TornadoDescent:
                output = AdvancePose();
                MoveY();
                Face(input.Player);
                if (Land(resolveLanding))
                {
                    BeginGroundAttack();
                    output = default; // The new selector replaces this tick's previous marker before $DE3F.
                }
                break;
            case StormEaglePhase.Wind:
                output = AdvancePose();
                if (--effectTimer == 0)
                {
                    effectTimer = 3;
                    output = Request(output, StormEagleEmission.WindEffect, 0, 26);
                }
                if (input.Player.Y.Floor() - Origin.Y.Floor() < 16 &&
                    (input.Player.X.Floor() >= Origin.X.Floor()) == FacesRight)
                    output = output with { PlayerShiftX = 2 * Sign };
                if (--Timer == 0)
                {
                    Pose(0);
                    Timer = 40;
                    Phase = StormEaglePhase.WindRest;
                }
                break;
            case StormEaglePhase.WindRest:
                AdvancePose();
                if (--Timer == 0)
                    Choose(nextRandom);
                break;
            case StormEaglePhase.Climb:
                output = AdvancePose();
                MoveY();
                if (top - Origin.Y.Floor() >= 48)
                {
                    int height = input.Player.Y.Floor() - Origin.Y.Floor();
                    int direction = (nextRandom() & 1) != 0 ? 1 : -1;
                    Place(input.Player.X.Floor() - direction * height, Origin.Y.Floor());
                    StoredVelocity = (4 * direction, 4);
                    Pose(2);
                    Phase = StormEaglePhase.Dive;
                    output = new StormEagleStep { Sound = 0x0E };
                }
                Face(input.Player);
                break;
            case StormEaglePhase.Dive:
                AdvancePose();
                Origin += StoredVelocity;
                if (Origin.Y.Floor() - top >= 272)
                {
                    Timer = 40;
                    Phase = StormEaglePhase.BelowScreen;
                }
                break;
            case StormEaglePhase.BelowScreen:
                if (--Timer != 0)
                    break;
                Place(Origin.X.Floor(), top - 48);
                Pose(5);
                if (PendingDives != 0)
                    Phase = StormEaglePhase.BeginAttack;
                else
                {
                    SetVertical(1);
                    Phase = StormEaglePhase.Return;
                }
                break;
            case StormEaglePhase.Return:
                MoveY();
                output = AdvancePose();
                Face(input.Player);
                if (Origin.Y.Floor() - top >= 64)
                {
                    Phase = StormEaglePhase.Hover;
                    Timer = 24;
                }
                break;
            case StormEaglePhase.Hover:
            case StormEaglePhase.EggRecovery:
                output = AdvancePose();
                Face(input.Player);
                if (--Timer == 0)
                    Choose(nextRandom);
                break;
            case StormEaglePhase.TornadoWindup:
                if (++PoseTick == 16)
                {
                    output = Request(output, StormEagleEmission.Tornado, 39 * Sign, -10);
                    Phase = StormEaglePhase.TornadoRecovery;
                }
                break;
            case StormEaglePhase.TornadoRecovery:
                if (++PoseTick == 180)
                    Choose(nextRandom);
                break;
            case StormEaglePhase.EggClimb:
                output = AdvancePose();
                MoveY();
                Face(input.Player);
                if (--Timer == 0)
                {
                    StartEggRelease();
                    output = default;
                }
                break;
            case StormEaglePhase.EggRelease:
                if (++PoseTick == 78)
                    output = Request(output, StormEagleEmission.Egg, 18 * Sign, -6);
                if (PoseTick == 89)
                {
                    Pose(5);
                    Timer = 20;
                    Phase = StormEaglePhase.EggRecovery;
                }
                break;
        }
        return output;
    }

    private void Begin(Vector player, Func<ushort> nextRandom)
    {
        switch (Attack)
        {
            case StormEagleAttack.Wind:
            case StormEagleAttack.Tornado:
                Face(player);
                if (Attack == StormEagleAttack.Wind)
                {
                    effectTimer = 3;
                    Timer = (nextRandom() & 3) switch { 0 => 120, 2 => 360, _ => 240 };
                }
                if (!Airborne)
                {
                    BeginGroundAttack();
                    break;
                }
                int center = (MinCameraX + MaxCameraX + 256) / 2;
                if (Attack == StormEagleAttack.Wind)
                    SetVertical(1);
                if (System.Math.Abs(center - Origin.X.Floor()) >= 240)
                {
                    Choose(nextRandom);
                    break;
                }
                SetVertical(1);
                Phase = Attack == StormEagleAttack.Wind ? StormEaglePhase.WindDescent : StormEaglePhase.TornadoDescent;
                break;
            case StormEagleAttack.Dive:
                if (!Airborne)
                    Pose(5);
                Airborne = true;
                SetVertical(-1.5);
                Phase = StormEaglePhase.Climb;
                if (PendingDives == 0)
                {
                    if ((nextRandom() & 15) < 4)
                        break;
                    PendingDives = 6 + (nextRandom() & 3);
                }
                PendingDives--;
                break;
            case StormEagleAttack.Egg:
                Face(player);
                if (Airborne)
                    StartEggRelease();
                else
                {
                    Airborne = true;
                    SetVertical(-1);
                    Pose(5);
                    Timer = 90;
                    Phase = StormEaglePhase.EggClimb;
                }
                break;
        }
    }

    private void BeginGroundAttack()
    {
        if (Attack == StormEagleAttack.Wind)
        {
            Pose(1);
            Phase = StormEaglePhase.Wind;
        }
        else
        {
            Pose(3);
            Phase = StormEaglePhase.TornadoWindup;
        }
    }

    private void StartEggRelease()
    {
        Pose(6);
        Phase = StormEaglePhase.EggRelease;
    }

    // $87:DE1F subtracts weights from the high end of the previous attack's row.
    public static StormEagleAttack SelectAttack(StormEagleAttack previous, ushort random)
    {
        var (egg, tornado, dive) = previous switch
        {
            StormEagleAttack.Wind => (10, 14, 30),
            StormEagleAttack.Dive => (16, 26, 28),
            StormEagleAttack.Tornado => (6, 6, 16),
            StormEagleAttack.Egg => (2, 18, 22),
            _ => throw new ArgumentOutOfRangeException(nameof(previous))
        };
        int draw = random & 31;
        return draw < egg ? StormEagleAttack.Egg : draw < tornado ? StormEagleAttack.Tornado
            : draw < dive ? StormEagleAttack.Dive : StormEagleAttack.Wind;
    }

    private void Choose(Func<ushort> nextRandom)
    {
        Attack = SelectAttack(Attack, nextRandom());
        Phase = StormEaglePhase.BeginAttack;
    }

    private void Pose(int selector)
    {
        Selector = selector;
        PoseTick = 0;
    }

    private StormEagleStep AdvancePose()
    {
        PoseTick = (PoseTick + 1) % (Selector switch { 1 => 22, 2 => 4, _ => 32 });
        // $87:DE3F requests the cue on entry to a flagged image, never during its hold.
        return (Selector, PoseTick) switch
        {
            (5, 26) => new StormEagleStep { Sound = 0x58 },
            (1, 18) => new StormEagleStep { Sound = 0x59 },
            _ => default
        };
    }

    private StormEagleStep Request(StormEagleStep result, StormEagleEmission kind, int x, int y) =>
        result with { Request = kind, RequestOrigin = Origin.RoundToFloor() + (x, y), RequestFacesRight = FacesRight };

    private bool Land(Func<Vector, Vector?>? resolve)
    {
        if (resolve?.Invoke(Origin) is not Vector position)
            return false;
        Origin = position;
        Airborne = false;
        return true;
    }

    private void Face(Vector player) => FacesRight = player.X.Floor() >= Origin.X.Floor();
    private void Place(int x, int y) => Origin += (x - Origin.X.Floor(), y - Origin.Y.Floor());
    private void SetVertical(FixedSingle y) => StoredVelocity = (StoredVelocity.X, y);
    private void MoveY() => Origin += (0, StoredVelocity.Y);
}
