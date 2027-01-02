using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Objects.X2;

/// <summary>Stage fragments live with the optional X2 enemy dispatcher.</summary>
public interface IRideChaserEffects
{
    void BreakVehicle(Vector origin);
    void Burst(Vector origin);
}

/// <summary>X2 $0CC8 selector 1. The Cheval visits its controller before
/// the player, then the weapon scan reads the completed integer movement.</summary>
public sealed partial class RideChaser : Sprite, IPlayerVehicle, IPlayerUpdateObserver, ICameraShakeSource, IMovieActorState, IX2ObjectLayout
{
    // Native OBJ group $22. Keep the original order including transparent margins.
    private static readonly X2ObjectPiece[] Pieces00 =
    [
        new(8, -12, 16), new(-23, -6, 16), new(0, -20, 8), new(-23, 3, 8), new(-17, -6, 16), new(-21, -14, 16),
        new(6, 4, 8), new(-8, -12, 16), new(14, 4, 16), new(-7, -11, 16), new(-5, -6, 8), new(-2, -1, 8),
        new(-17, -9, 16)
    ];
    private static readonly X2ObjectPiece[] Pieces01 =
    [
        new(-24, -7, 16), new(-1, -31, 8), new(7, -23, 16), new(-23, 3, 8), new(-18, -7, 16), new(-5, -7, 8),
        new(-21, -15, 16), new(13, -7, 16), new(-9, -23, 16), new(-7, -15, 16), new(5, -7, 8), new(-17, -13, 16),
        new(-2, -5, 8)
    ];
    private static readonly X2ObjectPiece[] Pieces02 =
    [
        new(-23, -6, 16), new(-28, -7, 8), new(12, -9, 8), new(-17, -6, 16), new(-4, -9, 16), new(-20, -21, 16),
        new(-4, -25, 16), new(12, -25, 16), new(-20, -5, 16), new(-23, 3, 8)
    ];
    private static readonly X2ObjectPiece[] Pieces19 =
    [
        new(8, -4, 8), new(16, -4, 8), new(8, -12, 8), new(22, -6, 8), new(14, -6, 8), new(-23, -6, 16),
        new(0, -20, 8), new(-23, 3, 8), new(-17, -6, 16), new(-21, -14, 16), new(6, 4, 8), new(-8, -12, 16),
        new(14, 4, 16), new(-7, -11, 16), new(-5, -6, 8), new(-2, -1, 8), new(-17, -9, 16)
    ];
    private static readonly X2ObjectPiece[] Pieces32 =
    [
        new(7, -23, 8), new(7, -15, 8), new(15, -15, 8), new(20, -18, 8), new(12, -18, 8), new(-24, -7, 16),
        new(-1, -31, 8), new(-23, 3, 8), new(-18, -7, 16), new(-5, -7, 8), new(-21, -15, 16), new(13, -7, 16),
        new(-9, -23, 16), new(-7, -15, 16), new(5, -7, 8), new(-17, -13, 16), new(-2, -5, 8)
    ];
    private static readonly X2ObjectPiece[] Pieces31 =
    [
        new(-4, -17, 8), new(-4, -25, 8), new(4, -25, 8), new(12, -25, 8), new(4, -17, 8), new(12, -17, 8),
        new(17, -26, 8), new(20, -25, 8), new(9, -26, 8), new(-23, -6, 16), new(-28, -7, 8), new(12, -9, 8),
        new(-17, -6, 16), new(-4, -9, 16), new(-20, -21, 16), new(20, -17, 8), new(-20, -5, 16), new(-23, 3, 8)
    ];
    private static readonly X2ObjectPiece[] Pieces0E =
    [
        new(3, -2, 8), new(11, 11, 8), new(3, 6, 8), new(11, 3, 8), new(19, 3, 8), new(0, -7, 8),
        new(6, -13, 16), new(-19, -6, 16), new(-19, 3, 8), new(-13, -6, 16), new(-15, -13, 16), new(-3, -11, 16),
        new(-4, -6, 8), new(2, -1, 8), new(-13, -9, 16)
    ];
    private static readonly X2ObjectPiece[] Pieces0F =
    [
        new(5, 2, 8), new(-8, 8, 8), new(0, 8, 8), new(-8, -8, 16), new(12, 10, 8), new(12, -5, 16),
        new(3, -12, 16)
    ];
    private static readonly X2ObjectPiece[] Pieces10 =
    [
        new(-2, -14, 16), new(6, 2, 8), new(10, 5, 8), new(11, -1, 8), new(-2, 2, 8), new(-13, -2, 16),
        new(-5, -10, 8), new(-6, 5, 8), new(2, 5, 8)
    ];
    private static readonly X2ObjectPiece[] Pieces11 =
    [
        new(-12, -14, 16), new(-12, 2, 8), new(-16, 5, 8), new(-17, -1, 8), new(-4, 2, 8), new(-1, -2, 16),
        new(-1, -10, 8), new(0, 5, 8), new(-8, 5, 8)
    ];
    private static readonly X2ObjectPiece[] Pieces12 =
    [
        new(-13, 3, 8), new(-21, 3, 8), new(-29, 3, 8), new(-8, -7, 8), new(-22, -13, 16), new(3, -6, 16),
        new(11, 3, 8), new(-3, -6, 16), new(-1, -13, 16), new(-13, -11, 16), new(-4, -6, 8), new(-10, -1, 8),
        new(-3, -9, 16)
    ];

    System.ReadOnlySpan<X2ObjectPiece> IX2ObjectLayout.ObjectPieces => CurrentAnimation.CurrentFrame switch
    {
        0 => Pieces00,
        1 => Pieces01,
        2 => Pieces02,
        3 => Pieces19,
        4 => Pieces32,
        5 => Pieces31,
        6 => Pieces0E,
        7 => Pieces0F,
        8 => Pieces10,
        9 => Pieces11,
        10 => Pieces12,
        _ => default
    };

    private enum Phase { Setup, Idle, Start, Drive, Rise, Fall, Turn, Terminal }
    private Phase phase;
    private int age, horizontal, upward, grade, previousGrade, shotTimer, pitch, pitchAge;
    [NamedSnapshotOnly] private int damageTimer;
    [NamedSnapshotOnly] private int warningTick;
    [NamedSnapshotOnly] private int warningPeriod;
    private bool floor, side, ceiling, extraSide, airborne, uphill, tilt;
    private Keys held, pressed;
    private EntityReference<Player> rider;
    private SteppedShakeControl shake = new();
    [NotSerializable] private bool advancedBeforePlayer;

    public Player Rider => rider;
    public bool Boosted { get; private set; }
    public Vector IntegerDisplacement { get; private set; }
    public bool PublishesEventScroll => true;
    public bool CameraShakeActive => shake.Active;
    public void CancelCrashShake() => shake.Begin(0, 3, 1);
    public Vector CameraShakeOffset => new(shake.Offset, 0);
    public override byte? OriginalObjectPalette => PaletteName == RideChaserVisuals.Flash ? (byte)0 : (byte)7;
    protected override byte? OriginalObjectQueue => 4;
    // $00:CE92 submits $0CC8 before the $0D18 enemy scan in the same queue.
    protected override int? ObjectSubmissionIndex => 0x0CC8;
    object IMovieActorState.DescribeMovieActor() => new
    {
        pool = "vehicle", dispatch = 1, ownedSlots = new[] { 0x0CC8 }, facingRight = Direction == Direction.RIGHT,
        controller = new
        {
            phase = phase.ToString(), age, mounted = Rider != null, horizontal, upward, grade, previousGrade,
            floor, side, extraSide, ceiling, airborne, uphill, Boosted, pitch, pitchAge, shotTimer,
            damageTimer, warningTick, warningPeriod, shakeRemaining = shake.Remaining
        }
    };
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override Box GetHitbox() => new(-13, -11, 26, 22);
    // $02:A3D6 restores control without setting the player's hit timer.
    int IPlayerVehicle.DismountInvincibilityFrames => 0;
    Box? IPlayerVehicle.RiderHitbox => GetHitbox();
    protected override void DoPhysics() { }

    public static RideChaser? ActiveBody(BaseEngine engine) =>
        engine.Entities.OfType<RideChaser>().FirstOrDefault(body =>
            (body.Alive || body.Spawning) && !body.MarkedToRemove);

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheNativeSoundContext(OriginalGame.X2, "Song-17");
        RideChaserVisuals.Precache(Engine);
        RideChaserPilot.Precache(Engine);
        Engine.PrecacheEntityAssets<RideChaserAttack>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.RIGHT;
        if (Engine.GetSpriteSheetByName(RideChaserVisuals.Sheet)?.GetFrameSequence("Original") == null) return;
        SpriteSheetName = PaletteName = RideChaserVisuals.Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    internal void ReserveVehicle(SnesObjectPoolController pool)
    {
        if (!pool.TryReserveUntilDeath(this, out var slot))
            throw new InvalidOperationException("The checked vehicle slot became unavailable.");
        // $03:F5E8 writes the integer coordinates. $02:A02B leaves both
        // speeds intact, so $08:CD85 may still select the ceiling probe.
        Origin = slot.ApplyFractions(Origin);
        horizontal = (short)pool.Pool.ReadRetainedWord(Index, 26);
        upward = (short)pool.Pool.ReadRetainedWord(Index, 28);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Animating = Visible = KillOnOffscreen = CheckTouchingEntities = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Direction = Direction.RIGHT;
        Health = 10;
        if (PaletteName == RideChaserVisuals.Flash) PaletteName = RideChaserVisuals.Sheet;
        damageTimer = warningTick = warningPeriod = 0;
        phase = Phase.Setup;
        age = shotTimer = pitch = 0;
        pitchAge = 16;
        floor = side = ceiling = extraSide = airborne = uphill = tilt = Boosted = false;
        held = pressed = Keys.NONE;
        rider = null;
        shake = new();
    }

    protected override bool OnPreThink()
    {
        advancedBeforePlayer = false;
        return base.OnPreThink();
    }

    void IPlayerUpdateObserver.BeforePlayerUpdate(Player player)
    {
        if (!Engine.UpdatePlayerPhysicsBeforeActors || advancedBeforePlayer || !Alive ||
            MarkedToRemove || Engine.Paused || Engine.FreezingSprites) return;
        held = player.Keys;
        pressed = held & ~player.LastKeys;
        Advance(beforePlayer: true);
        advancedBeforePlayer = true;
    }

    void IPlayerUpdateObserver.AfterPlayerMotion(Player player) { }

    public void ReadRiderInput(Player player, Keys input, Keys edge)
    {
        if (Rider != player || advancedBeforePlayer) return;
        held = input;
        pressed = edge;
    }

    public void RiderDetached(Player player)
    {
        // $02:A000 already latched both input words. The same jump edge
        // can still reach $02:A67A after $02:A77F released the rider.
        if (Rider == player) rider = null;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (!advancedBeforePlayer && !MarkedToRemove && !Engine.Paused && !Engine.FreezingSprites)
            Advance(beforePlayer: false);
    }

    protected override void OnDeath()
    {
        Rider?.DismountVehicle((0, -FixedSingle.FromSubpixels(0x553)));
        base.OnDeath();
    }

    private void Advance(bool beforePlayer)
    {
        var before = Origin;
        IntegerDisplacement = Vector.NULL_VECTOR;
        pilotRebound = false;
        if (Rider == null) held = pressed = Keys.NONE;
        if (phase == Phase.Setup)
        {
            Resolve(before);
            previousGrade = grade;
            phase = Phase.Idle;
            return;
        }
        if (phase == Phase.Terminal)
        {
            Finish(beforePlayer);
            return;
        }
        if (unchecked((ushort) (PixelOrigin.X.Floor() - Engine.Camera.Left.Floor() + 128)) >= 512 ||
            unchecked((ushort) (PixelOrigin.Y.Floor() - Engine.Camera.Top.Floor() + 128)) >= 480)
        {
            Kill();
            return;
        }

        // $02:A083 acknowledges the hit on the following vehicle visit.
        bool flash = damageTimer == 121;
        if (flash)
        {
            Cue(0x0D);
            // $02:A07D restores the unflipped attributes before the first
            // puff. Facing is merged at $02:A0C8 for subsequent emissions.
            if (Health > 0) IX2DustEmitter.RequestVehicleHit(this, false);
            if (Health == 0)
            {
                damageTimer = 0;
                warningPeriod = warningTick = 30;
            }
        }

        // $02:A074 saves the previous union, including contacts added
        // by actors in the later enemy scan.
        bool hitWall = side || extraSide;
        extraSide = false;
        if (grade != previousGrade && phase is not (Phase.Turn or Phase.Rise))
        {
            // $02:A305 loads the complete $B4EF or $B4E4 row even
            // when the previous hull transition still has a tick left.
            StartPitch(grade != 4);
            pitchAge = 0;
        }
        // Losing support at $02:A174 bypasses the hull countdown ($08:C673).
        // The mounted player's animation still advances on this visit.
        bool advanceHull = phase != Phase.Drive || floor;
        if (held.HasUp() && pressed.HasJump()) Release(beforePlayer);
        switch (phase)
        {
            case Phase.Idle:
                if (age == 0) age = 1;
                else TryBoard(Engine.Player);
                break;
            case Phase.Start:
                if (age++ == 0)
                {
                    horizontal = upward = 0; // $02:A145, first visit after boarding
                    break;
                }
                if (horizontal is < -512 or >= 512) Enter(Phase.Drive);
                Drive();
                break;
            case Phase.Drive:
                Ground();
                break;
            case Phase.Rise:
            case Phase.Fall:
                Air();
                break;
            case Phase.Turn:
                Turn();
                break;
        }
        pressed = Keys.NONE;
        previousGrade = grade;
        Resolve(before);
        SynchronizeRider();
        if (damageTimer > 0) damageTimer--;
        // $02:A0E8 calls $02:A7C1 after motion on the odd countdowns.
        if (damageTimer >= 100 && (damageTimer & 1) != 0)
            IX2DustEmitter.RequestVehicleHit(this, Facing > 0);
        // $02:A07D restores the normal row every visit. $02:A095 and
        // $02:A81A clear the palette bits for exactly one submission.
        flash |= !hitWall && warningTick == 1;
        if (flash) PaletteName = RideChaserVisuals.Flash;
        else if (PaletteName == RideChaserVisuals.Flash) PaletteName = RideChaserVisuals.Sheet;
        if (hitWall || RideChaserDrive.AdvanceWarning(ref warningTick, ref warningPeriod)) Enter(Phase.Terminal);
        ClampHull();
        IntegerDisplacement = PixelOrigin - before.RoundToFloor();
        Velocity = (FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(-upward));
        AdvancePilot();
        Show(advanceHull);
        CheckBodyContacts();
    }

    // $02:A166 opens the receiver on the transition from startup to driving.
    private bool AcceptsContact => Rider is { Alive: true } && damageTimer == 0 && Health > 0 &&
        phase is Phase.Drive or Phase.Turn or Phase.Rise or Phase.Fall;

    private void CheckBodyContacts()
    {
        if (!AcceptsContact) return;
        foreach (var enemy in Engine.Entities.OfType<Enemy>())
        {
            if (enemy.OwnsPlayerCollisionPass) continue;
            CheckBodyContact(enemy);
            if (!AcceptsContact) return;
        }
    }

    public void CheckBodyContact(Enemy enemy)
    {
        if (!AcceptsContact || !enemy.Alive || enemy.MarkedToRemove ||
            enemy.ContactDamage <= 0 || enemy.ContactDamage >= 128) return;
        var box = Hitbox.RoundOriginToFloor();
        for (int i = 0; i < enemy.HitboxPartCount; i++)
        {
            var part = enemy.GetHitboxPart(i).RoundOriginToFloor();
            if (part.Width <= 0 || part.Height <= 0 || !Overlap(box, part)) continue;
            enemy.Hurt(this, enemy.ContactDamage);
            break;
        }
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (!AcceptsContact || damage <= 0 || damage >= 128 || !base.OnTakeDamage(attacker, ref damage))
            return false;
        damage = damage.Ceil();
        return true;
    }

    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        damageTimer = 121; // $08:DA72, alternate receiver without the Rabbit impulse.
        base.OnTakeDamagePost(attacker, damage);
    }

    protected override bool OnBreak() => false;

    private void Enter(Phase next)
    {
        phase = next;
        age = 0;
    }

    private int Facing => Direction.GetHorizontalSignal();

    private void Drive() =>
        Origin = RideChaserDrive.Advance(Origin, grade, Direction, Boosted, ref horizontal, upward, out uphill);

    private void Ground()
    {
        RideChaserTrail.Request(this, false);
        if (!floor)
        {
            Enter(Phase.Fall);
            return;
        }
        Fire();
        Reverse();
        Boosted = held.HasDash();
        if (Boosted) RideChaserTrail.Request(this, true);
        if (Boosted && horizontal is >= -1536 and < 1536) horizontal += Facing * 128;
        if ((ILogicClockSource.GetTick(this) & 15) == 0) Cue(Boosted ? (byte) 0x77 : (byte) 0x76);
        if (grade == 4 && previousGrade != 4 && uphill)
        {
            upward = RideChaserDrive.CrestSpeed(previousGrade, horizontal);
            Enter(Phase.Rise);
        }
        if (pressed.HasJump())
        {
            upward = 0x56A;
            StartPitch(false);
            pitchAge = 0; // $02:A69C selects the complete recovery on jump.
            Enter(Phase.Rise);
        }
        if (shotTimer != 0) shotTimer--;
        Drive();
    }

    private void Air()
    {
        airborne = true;
        Fire();
        if (phase == Phase.Rise && ceiling)
            Enter(Phase.Fall);
        else
        {
            if (phase == Phase.Fall && floor)
            {
                airborne = false;
                upward = 0;
                // $02:A1E5 selects $2000, a negative horizontal increment.
                horizontal -= 32;
                Enter(Phase.Drive);
            }
            else upward -= 64;
            Origin += (FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(-upward));
            if (phase == Phase.Rise && upward < 0) Enter(Phase.Fall);
            // $02:A1FD clamps only the speed stored for the next pass.
            if (phase == Phase.Fall && upward < -0x580) upward = -0x580;
        }
        Reverse();
    }

    private void Reverse()
    {
        if (!(Facing > 0 ? held.HasLeft() : held.HasRight())) return;
        if (horizontal is < -512 or >= 512) horizontal -= Facing * 96;
        else if (!airborne) Enter(Phase.Turn);
    }

    private void Turn()
    {
        if (age == 0)
        {
            SelectPilot(PilotAction.Turn);
            shotTimer = 0;
            Cue(0x75);
        }
        if (++age == 48)
        {
            Direction = Facing > 0 ? Direction.LEFT : Direction.RIGHT;
            Enter(Phase.Drive);
            // $02:A245 retains the final turning script on flat ground.
            StartPitch(grade != 4, selectPilot: grade != 4);
        }
        horizontal -= Facing * 8;
        Origin += (FixedSingle.FromSubpixels(horizontal), 0);
        if (Facing * horizontal < 0) horizontal = 0;
    }

    private void Fire()
    {
        if (!pressed.HasShot() || Rider is not { } player) return;
        shotTimer = 16;
        RideChaserAttack.Launch(this, player, false, pitch);
    }

    private void Resolve(Vector before)
    {
        Origin = RideChaserDrive.ResolveTerrain(Origin, before, upward, airborne, Terrain,
            out side, out floor, out ceiling, out grade);
    }

    private CollisionData Terrain(Vector point) =>
        Engine.World.ForegroundLayout.GetMapFrom(point + Consts.WORLD_OFFSET)?.CollisionData ?? CollisionData.NONE;

    private void ClampHull()
    {
        if (Engine.NoCameraConstraints || Engine.Camera.NoConstraints) return;
        var limits = Engine.CameraConstraintsBox;
        if (limits.Width < 32) return;
        int x = PixelOrigin.X.Floor();
        Origin += (System.Math.Clamp(x, limits.Left.Floor() + 16, limits.Right.Floor() - 16) - x, 0);
    }

    private static bool Overlap(Box a, Box b) =>
        a.Left <= b.Right && b.Left <= a.Right && a.Top <= b.Bottom && b.Top <= a.Bottom;

    // $05:8AB6 runs after SynchronizeRider. Only the hull integer changes here.
    public void ApplySlopeContact(int correction, bool steep)
    {
        if (phase is Phase.Setup or Phase.Terminal) return;
        Origin += (0, correction);
        if (steep) extraSide = true;
        else floor = true;
    }

    public void CheckWall(Box wall)
    {
        if (phase is not (Phase.Setup or Phase.Terminal) &&
            Overlap(Hitbox.RoundOriginToFloor(), wall.RoundOriginToFloor())) extraSide = true;
    }

    private void TryBoard(Player player)
    {
        if (player is not { Alive: true, MarkedToRemove: false } || player.Health <= 0 ||
            player.CrossingBossDoor || player.ScriptedWalking ||
            !Overlap(Hitbox.RoundOriginToFloor(), player.Hitbox.RoundOriginToFloor()) ||
            !player.MountVehicle(this)) return;
        rider = Engine.Entities.GetReferenceTo(player);
        SelectPilot(PilotAction.Level);
        Enter(Phase.Start);
        SynchronizeRider();
        // Both requests enter the same queue. $03 takes the voice on the
        // following NMI, before the sustained portion of the turn sound.
        Engine.ReportSupersededNativeSound(OriginalGame.X2, 0x75, 3, "Ride Chaser", GetType().FullName, "Song-17");
        Cue(3);
    }

    private void SynchronizeRider()
    {
        if (Rider is not { } player) return;
        player.Origin = PixelOrigin + (player.Origin - player.PixelOrigin);
        player.Direction = phase == Phase.Turn && age >= 24
            ? Facing > 0 ? Direction.LEFT : Direction.RIGHT
            : Direction;
    }

    private void Release(bool beforePlayer)
    {
        if (Rider is not { } player || player.Health <= 0) return;
        RideChaserAttack.Launch(this, player, true, 0);
        Vector launch = (0, -FixedSingle.FromSubpixels(0x553));
        var steering = FixedSingle.FromSubpixels(System.Math.Max(0x178, System.Math.Abs(horizontal)));
        if (beforePlayer) player.DismountVehicleBeforeUpdate(launch, steering);
        else player.DismountVehicle(launch, steering);
    }

    private void Finish(bool beforePlayer)
    {
        if (age == 0)
        {
            Visible = false;
            Engine.Entities.OfType<IRideChaserEffects>().FirstOrDefault()?.BreakVehicle(PixelOrigin);
            Release(beforePlayer);
            Cue(0x29);
            shake.Begin(30, 3, 1);
        }
        else if (age <= 30 && (ILogicClockSource.GetTick(this) & 3) == 0)
        {
            // $02:A288 tail-calls $08:E10B even on the final countdown.
            // The periodic sound precedes the position draws and slot test.
            if ((ILogicClockSource.GetTick(this) & 15) == 0)
                Cue((byte)((Engine.RNG.NextValue() & 1) == 0 ? 0x23 : 0x26));
            int dx = (Engine.RNG.NextValue() & 15) - 16;
            int dy = (Engine.RNG.NextValue() & 15) - 16;
            Engine.Entities.OfType<IRideChaserEffects>().FirstOrDefault()?.Burst(PixelOrigin + (dx, dy));
        }
        shake.Advance();
        if (age++ > 30) Kill();
    }

    internal void Cue(byte id) => Engine.PlayNativeSound(OriginalGame.X2, id, "Ride Chaser",
        GetType().FullName, id >= 0x70 ? "Song-17" : "Common");

    private void StartPitch(bool ascending, bool selectPilot = true)
    {
        if (selectPilot) SelectPilot(ascending ? PilotAction.Lean : PilotAction.Recover);
        tilt = ascending;
        pitchAge = (ascending ? pitch : 2 - pitch) * 8;
    }

    private void Show(bool advanceHull)
    {
        if (CurrentAnimation == null) return;
        if (advanceHull && pitchAge < 16) pitchAge++;
        pitch = tilt ? pitchAge / 8 : 2 - pitchAge / 8;
        int pose = phase == Phase.Turn && age > 0
            ? age switch { < 7 => 6, < 15 => 7, < 24 => 8, < 30 => 9, _ => 10 }
            : pitch + (shotTimer == 0 ? 0 : 3);
        bool combined = false;
        if (Rider is { } player)
        {
            // Legacy packages can still provide only a combined stock rider.
            combined = GetPlayerPose(player) == null;
            player.Visible = (damageTimer & 1) == 0 && !combined && InsideDrawWindow(player);
        }
        SetCurrentAnimationByName("Original", RideChaserVisuals.Image(pose, combined));
        Visible = (damageTimer & 1) == 0 && InsideDrawWindow(this);
    }

    internal static bool InsideDrawWindow(Entity actor) =>
        unchecked((ushort) (actor.PixelOrigin.X.Floor() - Engine.Camera.Left.Floor() + 32)) < 320 &&
        unchecked((ushort) (actor.PixelOrigin.Y.Floor() - Engine.Camera.Top.Floor() + 16)) < 256;
}
