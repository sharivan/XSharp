using XSharp.Math.Fixed;
using Vector = XSharp.Math.Fixed.Geometry.Vector;

namespace XSharp.Bosses.X3;

/// <summary>X3 USA event $59. Starts at the grounded-player gate after room admission.
/// Positions and velocities use engine coordinates (downward positive). The host resolves
/// terrain, player contact, incoming weapon damage and projectile slot availability.</summary>
[XSharp.Serialization.Serializable]
public sealed class GravityBeetleControl
{
    public enum Phase
    {
        Waiting, EntryDelay, Descending, EntryLanding, EntrancePose, Filling,
        Ready, PlayerWait, Crouching, Jumping, Landing,
        SingleThrow, DoubleThrow, GravityField, DashWindup, Dashing, DashStop, RestoringPalette,
        Stunned, Interrupted, Defeated
    }

    public enum ShotKind { Horizontal, Vertical, Field, DashContact }

    public readonly record struct ResolvedHit(byte Weapon, int Damage, bool AlternateResponse = false);

    public readonly record struct Input(Vector Player, Vector Camera = default, bool EntryBlocked = false,
        bool PlayerGrounded = false, bool PlayerDelaysJump = false, bool Grounded = false, bool Wall = false,
        Vector? ResolvedOrigin = null, bool DashContact = false, bool PaletteRestored = false,
        bool ProjectilePoolFull = false, bool FieldCleared = false, byte FrameCounter = 0, ResolvedHit? Hit = null);

    /// <summary>A projectile $22 request is consumed even if allocation fails.</summary>
    public readonly record struct Projectile(ShotKind Kind, Vector Origin, Vector Velocity, bool Allocated);
    public readonly record struct Output(Projectile? Shot = null, bool HealthPulse = false,
        bool ReleasePlayer = false, bool Landed = false, bool Defeated = false);

    public Phase State { get; private set; }
    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public bool FacingRight { get; private set; }
    public bool FieldActive { get; private set; }
    public int Health { get; private set; }
    public int Receiver { get; private set; }
    public int ContactDamage { get; private set; }
    public int RecoveryTicks { get; private set; }
    public int LandingChecks { get; private set; }

    /// <summary>Shared $09D6 state. The host may synchronize it before each actor update.</summary>
    public ushort RandomSeed { get; set; }

    private int timer, acceleration, savedReceiver;
    private bool airborne, descending, previousMarker, firstThrown, secondThrown, healthFlag;
    private int Sign => FacingRight ? 1 : -1;

    public GravityBeetleControl() { }

    public GravityBeetleControl(Vector eventOrigin)
    {
        Origin = eventOrigin;
    }

    public Output Tick(Input input)
    {
        if (State == Phase.Defeated)
            return default;
        if (State == Phase.Waiting)
        {
            if (!input.EntryBlocked && input.PlayerGrounded)
            {
                Face(input.Player);
                Origin = input.Camera.RoundToFloor() + (208, -32);
                Velocity = (0, 3);
                ContactDamage = 3;
                Receiver = savedReceiver = 0x14;
                timer = 8;
                State = Phase.EntryDelay;
                SetScript(4);
            }
            return default; // $13:F342 selects the script without advancing it.
        }

        Output output;
        if (State is Phase.EntryDelay or Phase.Descending or Phase.EntryLanding or Phase.EntrancePose or Phase.Filling)
            output = EnterRoom(input);
        else
        {
            if (input.FieldCleared)
                FieldActive = false;
            if (RecoveryTicks > 0 && --RecoveryTicks == 0)
                Receiver = savedReceiver;
            output = Fight(input);
            healthFlag = false; // $04:CB74 strips the high bit after the body update.
            if (input.Hit is ResolvedHit hit)
            {
                ResolveHit(hit);
                if (State == Phase.Defeated)
                    output = output with { Defeated = true };
            }
        }
        AdvanceScript();
        return output;
    }

    // $13:F35D..F3E9
    private Output EnterRoom(Input input)
    {
        switch (State)
        {
            case Phase.EntryDelay:
                if (--timer == 0)
                    State = Phase.Descending;
                break;
            case Phase.Descending:
                Origin += Velocity;
                if (Origin.Y.Floor() <= input.Camera.Y.Floor() + 152)
                    break;
                ResolveTerrain(input);
                if (input.Grounded)
                {
                    State = Phase.EntryLanding;
                    timer = 20;
                }
                break;
            case Phase.EntryLanding:
                if (timer > 0)
                    timer--;
                else
                {
                    SetScript(13);
                    State = Phase.EntrancePose;
                }
                break;
            case Phase.EntrancePose:
                if (EndMarker)
                {
                    State = Phase.Filling;
                    timer = 2;
                }
                break;
            case Phase.Filling:
                if (--timer != 0)
                    break;
                timer = 2;
                if (Health < 32)
                {
                    Health++;
                    return new(HealthPulse: true);
                }
                Ready(input.Player);
                return new(ReleasePlayer: true);
        }
        return default;
    }

    // $13:F495 dispatches by action, with a second dispatch for each action's substate.
    private Output Fight(Input input)
    {
        switch (State)
        {
            case Phase.Ready:
                if (input.PlayerDelaysJump)
                {
                    State = Phase.PlayerWait;
                    timer = 30;
                    SetScript(13);
                }
                else
                {
                    State = Phase.Crouching;
                    Velocity = (Sign, FieldActive ? -6 : -4);
                    acceleration = 64;
                    SetScript(2);
                }
                break;
            case Phase.PlayerWait:
                if (EndMarker && --timer == 0)
                    State = Phase.Ready;
                break;
            case Phase.Crouching:
                if (EndMarker)
                {
                    airborne = true;
                    descending = false;
                    Fall();
                    State = Phase.Jumping;
                    SetScript(3);
                }
                break;
            case Phase.Jumping:
                Fall();
                if (!descending && Velocity.Y > 0)
                {
                    descending = true;
                    acceleration = 32;
                    SetScript(4);
                }
                ResolveTerrain(input);
                if (input.Grounded)
                {
                    State = Phase.Landing;
                    SetScript(5);
                    return new(Landed: true);
                }
                if (input.Wall)
                    Velocity = (0, Velocity.Y);
                break;
            case Phase.Landing:
                if (EndMarker)
                    Decide(input.Player);
                break;
            case Phase.SingleThrow:
            case Phase.DoubleThrow:
            case Phase.GravityField:
                return Throw(input);
            case Phase.DashWindup:
                if (EndMarker)
                {
                    State = Phase.Dashing;
                    ContactDamage = 6;
                    Velocity = (4 * Sign, 0);
                    SetScript(9);
                }
                break;
            case Phase.Dashing:
                Origin += Velocity;
                if ((input.FrameCounter & 3) == 0)
                    Draw(); // $13:F979 and F9A0 draw before the effect slot check.
                ResolveTerrain(input);
                if (input.Wall || input.DashContact)
                {
                    State = Phase.DashStop;
                    SetScript(10);
                    if (!input.Wall)
                        return Request(input, ShotKind.DashContact, input.Player.RoundToFloor(), default);
                }
                break;
            case Phase.DashStop:
                if (EndMarker)
                {
                    State = Phase.RestoringPalette;
                    SetScript(0);
                }
                break;
            case Phase.RestoringPalette:
                if (input.PaletteRestored)
                {
                    Ready(input.Player);
                    Receiver = savedReceiver = 0x14;
                }
                break;
            case Phase.Stunned:
                if (airborne)
                {
                    Fall();
                    ResolveTerrain(input);
                }
                else if (--timer == 0)
                {
                    RecoveryTicks = 90;
                    Ready(input.Player);
                }
                break;
            case Phase.Interrupted:
                ContactDamage = 3;
                Receiver = savedReceiver = 0x14;
                Ready(input.Player);
                break;
        }
        return default;
    }

    // $02:D6F8 applies acceleration before integrating. Only moving states call this.
    private void Fall()
    {
        Velocity += new Vector(0, FixedSingle.FromSubpixels(acceleration));
        Origin += Velocity;
    }

    private void ResolveTerrain(Input input)
    {
        if (input.ResolvedOrigin is Vector corrected)
            Origin = corrected;
        if (input.Grounded)
            airborne = false;
    }

    private void Face(Vector player)
    {
        FacingRight = unchecked((short) (player.X.Floor() - Origin.X.Floor())) >= 0;
    }

    // $04:BE35 uses the high byte of three times the shared word.
    private int Draw()
    {
        int high = (RandomSeed * 3 >> 8) & 255;
        int low = (RandomSeed + high) & 255;
        RandomSeed = (ushort) ((high << 8) | low);
        return low;
    }

    private void Ready(Vector player)
    {
        Face(player);
        LandingChecks = System.Math.Max(1, Draw() & 3);
        State = Phase.Ready;
    }

    // $13:F560..F5BF. A nonzero count keeps the landing substate on script zero.
    private void Decide(Vector player)
    {
        Face(player);
        if (--LandingChecks != 0)
        {
            SetScript(0);
            return;
        }
        if ((Draw() & 3) == 0 || FieldActive)
        {
            State = Phase.DashWindup;
            Receiver = savedReceiver = 0x0D;
            SetScript(8);
            return;
        }
        int x = Origin.X.Floor() & 255;
        int rawHealth = Health | (healthFlag ? 128 : 0);
        if (((rawHealth - 16) & 128) != 0 && x is >= 80 and < 176)
            State = Phase.GravityField;
        else
            State = (Draw() & 1) == 0 ? Phase.SingleThrow : Phase.DoubleThrow;
        firstThrown = secondThrown = previousMarker = false;
    }

    // $13:F692..F743 and $13:F8A9..F978. The second shot requires a cleared
    // marker between the two throws, even when the first allocation failed.
    private Output Throw(Input input)
    {
        int script = State == Phase.SingleThrow ? 6 : State == Phase.DoubleThrow ? 7 : 11;
        if (Script != script)
        {
            SetScript(script);
            return default;
        }

        bool release = ReleaseMarker && !previousMarker;
        previousMarker = ReleaseMarker;
        var origin = Origin.RoundToFloor();
        if (release && !firstThrown)
        {
            firstThrown = true;
            if (State == Phase.GravityField)
            {
                FieldActive = true;
                return Request(input, ShotKind.Field, origin + (0, -32), (0, -2));
            }
            return Request(input, ShotKind.Horizontal, origin + (Sign * 18, -11), (Sign * 3, 0));
        }
        if (release && State == Phase.DoubleThrow && !secondThrown)
        {
            secondThrown = true;
            return Request(input, ShotKind.Vertical, origin + (-Sign * 14, -19), (0, -3));
        }
        if (EndMarker)
        {
            SetScript(0);
            Ready(input.Player);
        }
        return default;
    }

    private static Output Request(Input input, ShotKind kind, Vector position, Vector velocity)
    {
        return new(Shot: new Projectile(kind, position, velocity, !input.ProjectilePoolFull));
    }

    // $13:F3F7..F493. The host supplies the resolved native collision result.
    private void ResolveHit(ResolvedHit hit)
    {
        if (hit.Damage < 0)
            throw new ArgumentOutOfRangeException(nameof(hit));
        Health = System.Math.Max(0, Health - hit.Damage);
        healthFlag = true;
        bool weakness = hit.Weapon is 0x0B or 0x14 or 0x1C;
        if (Health == 0)
        {
            State = Phase.Defeated;
            SetScript(12);
        }
        else if (hit.AlternateResponse)
        {
            if (weakness)
            {
                State = Phase.Interrupted;
                SetScript(12);
            }
        }
        else if (hit.Damage > 0)
        {
            if (weakness)
            {
                State = Phase.Stunned;
                timer = 30;
                if (airborne)
                    Velocity = default;
                SetScript(12);
            }
            Receiver = 1;
            RecoveryTicks = 60;
        }
    }

    // Assembly $5B, table $3F:B288. The body reads the current marker before
    // the shared animation step. Each script used here loops back to its start.
    public int Script { get; private set; }
    public int FrameTicks { get; private set; }
    public int Pose => Scripts[Script][poseIndex].Pose;
    public bool EndMarker => poseIndex == Scripts[Script].Length - 1;
    public bool ReleaseMarker => Scripts[Script][poseIndex].Release;
    private int poseIndex;

    private void SetScript(int script)
    {
        Script = script;
        poseIndex = 0;
        FrameTicks = Scripts[script][0].Duration;
    }

    private void AdvanceScript()
    {
        if (--FrameTicks != 0)
            return;
        poseIndex = EndMarker ? 0 : poseIndex + 1;
        FrameTicks = Scripts[Script][poseIndex].Duration;
    }

    private readonly record struct Step(int Pose, int Duration, bool Release = false);

    private static readonly Step[][] Scripts =
    [
        [new(0, 255)],
        [], // Script 1 is unused by the reviewed body.
        [
            new(0, 6), new(1, 6), new(2, 12), new(3, 4), new(4, 4), new(6, 6)
        ],
        [new(6, 255)],
        [new(7, 255)],
        [new(3, 6), new(8, 6), new(1, 6), new(0, 6)],
        [
            new(0, 6), new(1, 6), new(9, 6), new(10, 6), new(11, 36), new(12, 4),
            new(13, 4), new(14, 4), new(15, 36, true), new(14, 6), new(16, 6), new(1, 6),
            new(2, 6), new(1, 6), new(0, 6)
        ],
        [
            new(0, 6), new(1, 6), new(9, 6), new(10, 6), new(11, 36), new(12, 4),
            new(13, 4), new(14, 4), new(15, 36, true), new(14, 6), new(16, 6), new(1, 6),
            new(8, 20), new(5, 5), new(17, 36, true), new(3, 6), new(2, 6), new(1, 6),
            new(0, 6)
        ],
        [
            new(0, 6), new(1, 4), new(9, 6), new(10, 6), new(11, 36), new(10, 4),
            new(9, 4), new(23, 4), new(24, 4)
        ],
        [new(25, 255)],
        [
            new(20, 4), new(19, 4), new(21, 4), new(26, 36), new(22, 6), new(1, 6),
            new(8, 6), new(1, 6), new(0, 6)
        ],
        [
            new(0, 6), new(1, 6), new(8, 6), new(27, 2), new(28, 2), new(29, 2),
            new(30, 2), new(31, 2), new(32, 2), new(33, 2), new(34, 2), new(35, 2),
            new(36, 2), new(27, 2), new(28, 2), new(29, 2), new(30, 2), new(31, 2),
            new(32, 2), new(33, 2), new(34, 2), new(35, 2), new(36, 2), new(3, 4),
            new(4, 4), new(18, 6, true), new(37, 36), new(18, 6), new(4, 6), new(3, 6),
            new(2, 6), new(1, 6)
        ],
        [new(20, 255)],
        [
            new(0, 16), new(20, 4), new(19, 4), new(21, 4), new(26, 36), new(22, 6),
            new(1, 6), new(8, 6), new(1, 6), new(0, 60)
        ],
    ];
}
