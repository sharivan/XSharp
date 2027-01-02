using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X2;

/// <summary>Optional X2 camera pool state shared across separate Rabbit placements.</summary>
public interface IRabbitRideArmorSlot
{
    bool HasImportedVehicle { get; }
    byte VerticalFraction { get; set; }
    int ReceiverOrder(Enemy enemy);
    bool OwnsMarker(RabbitRideArmor marker);
}

/// <summary>The X2 player vehicle at $0CC8. The pilot and an enemy-occupied
/// vehicle retain their own controller in the optional enemy module.</summary>
public sealed partial class RabbitRideArmor : Sprite, ILiftVehicle, ICameraShakeSource,
    INativeWeaponAttack, IWeaponAttackIdentity, ICameraEnemyMarker
{
    private EntityReference<Player> rider;
    private EntityReference<VerticalLift> lift;
    private EntityReference<SnesObjectPoolController> fistPool;
    private SteppedShakeControl landingShake = new();
    private Keys held, pressed;
    private bool approachFromRight, slotBusy, fistDenied;

    // $01:A8E3 aliases these three live phases. $01:A8F8 stores the
    // incoming phase in +30 when the strike window closes.
    private enum PunchPhase : byte { Pending, Active = 2, LethalContact = 6, SurvivingContact = 8 }
    [XSharp.Serialization.NamedSnapshotOnly] private PunchPhase punchPhase;
    [XSharp.Serialization.NotSerializable] private bool punchInhibited;

    /// <summary>Use the event as an approach marker. Authored body coordinates are the default.</summary>
    public bool OffsetFromApproach { get; set; }
    bool ICameraEnemyMarker.RequiresEnemySlot => OffsetFromApproach && Engine.CurrentGame == OriginalGame.X2;
    bool ICameraEnemyMarker.HasPendingEnemySlot => Spawning && !MarkedToRemove &&
        OriginalSlot(Engine)?.OwnsMarker(this) == true;
    public RabbitRideArmorControl Control { get; private set; } = new();
    public RabbitRideArmorState Phase => Control.State;
    public int PhaseAge => Control.Age;
    public Player Rider => rider;
    public bool PublishesEventScroll => true;
    public bool CameraShakeActive => landingShake.Active;
    public Vector CameraShakeOffset => new(0, landingShake.Offset);
    // $00:E085 halves the result of the $00:E135 landing pulse for BG2.
    public Vector GetBackgroundShakeOffset(Vector foreground) => new(0, foreground.Y / 2);
    public OriginalGame WeaponGame => OriginalGame.X2;
    public byte NativeWeaponIndex => Control.PunchKind;
    public WeaponAttackIdentity AttackIdentity => new("ride_armor",
        NativeWeaponIndex == 0x1A ? "charged_punch" : "punch");
    public bool PunchActive => Rider != null && Control.PunchActive && !fistDenied;

    [Precache(PerLevel = true)]
    internal static void Precache()
    {
        PrecacheVisuals();
        PrecacheDestruction();
        Engine.PrecacheObjectBank("Objects/X2/RabbitEffects.bin",
            [IX2DustEmitter.RabbitLandingSheet, IX2DustEmitter.RabbitLinkedSheet],
            18, 11, 0, 0, 17, 2, 46, typeof(RabbitRideArmor).Assembly);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.RIGHT;
        KillOnOffscreen = true;
        CreateVisuals();
    }

    public override void Place(bool respawnable = true, Direction spawnOnlyOnDirection = Direction.BOTH)
    {
        if (OffsetFromApproach)
            SpawnOnCameraColumn = true;
        base.Place(respawnable, spawnOnlyOnDirection);
    }

    // $03:97DE checks the singleton when the event fires. Count a queued
    // allocation immediately, but never count a dormant level placement.
    public static bool SlotOccupied(BaseEngine engine) =>
        OriginalSlot(engine)?.HasImportedVehicle == true || ActiveBody(engine) != null || RideChaser.ActiveBody(engine) != null;

    public static RabbitRideArmor? ActiveBody(BaseEngine engine) =>
        engine.Entities.OfType<RabbitRideArmor>().FirstOrDefault(armor =>
            (armor.Alive || armor.Spawning) && !armor.MarkedToRemove && !armor.slotBusy);

    private static IRabbitRideArmorSlot? OriginalSlot(BaseEngine engine) =>
        engine.UseOriginalObjectSlots && engine.CurrentGame == OriginalGame.X2
            ? engine.Entities.OfType<IRabbitRideArmorSlot>().FirstOrDefault() : null;

    public override void Spawn()
    {
        slotBusy = OffsetFromApproach && SlotOccupied(Engine);
        approachFromRight = Engine.Player is { } player && player.Origin.X.Floor() >= Origin.X.Floor();
        base.Spawn();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        // A pending marker may have been cancelled before the enemy pass.
        if (slotBusy && SlotOccupied(Engine))
        {
            RetireForProximity();
            return;
        }
        slotBusy = false;
        if (OffsetFromApproach)
        {
            // The camera can queue this marker during READY. $03:97EE
            // samples the player only when the initializer actually runs.
            if (SpawnOnCameraColumn)
                approachFromRight = Engine.Player is { } player && player.Origin.X.Floor() >= Origin.X.Floor();
            // $03:980F..9812 clears +1 through +4. The singleton keeps +7
            // independently of the temporary enemy record's two fractions.
            if (OriginalSlot(Engine) is { } slot)
                Origin = Origin.RoundToFloor() + (0, FixedSingle.FromSubpixels(slot.VerticalFraction));
            // $03:97E6..980C retains the comparison carry on the left branch.
            Origin += (approachFromRight ? -31 : 32, -16);
            Direction = approachFromRight ? Direction.RIGHT : Direction.LEFT;
        }
        Control = new();
        landingShake = new();
        rider = null;
        lift = null;
        fistPool = null;
        fistDenied = punchInhibited = false;
        punchPhase = PunchPhase.Pending;
        useFragmentBursts = false;
        held = pressed = Keys.NONE;
        CheckTouchingEntities = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = true;
        Invincible = true;
        Health = RabbitRideArmorControl.MaxHealth;
    }

    protected override bool RestorePropertyOnSpawn(string name) =>
        !(OffsetFromApproach && name is nameof(Origin) or nameof(Direction)) &&
        base.RestorePropertyOnSpawn(name);

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        useCombinedThrust = false;
        Control.Reset(Direction.GetHorizontalSignal());
        RefreshVisuals();
    }

    // $06:B2BA and B2B0. The open sensor is ten pixels behind the chassis.
    // Terrain reaches +27 in both records. A departing rider leaves the
    // seated collision record in place until the next idle initialization.
    protected override Box GetHitbox() => Control.OpenSensorShape
        ? new((-10, 0), (-16, -6), (16, 6))
        : new((0, -6), (-15, -33), (15, 33));

    protected override Box GetCollisionBox() => Control.OpenSensorShape
        ? new((0, 4), (-17, -23), (17, 23))
        : new((0, -6), (-15, -33), (15, 33));

    // $03:8739 installs $06:B2C4 on the hidden pilot, separate from the hull.
    Box? IPlayerVehicle.RiderHitbox => new Box((0, 1), (-17, -32), (17, 32));
    protected override FixedSingle GetCollisionBoxHeadHeight() => 10;
    protected override FixedSingle GetCollisionBoxLegsHeight() => 10;

    bool ILiftVehicle.AcceptsLiftContact => !Control.Destroyed && Phase != RabbitRideArmorState.Exploding;

    void ILiftVehicle.OnLiftContact(VerticalLift source)
    {
        lift = Engine.Entities.GetReferenceTo(source);
        SynchronizeRider();
    }

    private Direction LiftContact => !NoClip && CheckCollisionWithSolidSprites
        ? lift?.Target?.GetVehicleContact(this) ?? Direction.NONE : Direction.NONE;

    // $03:8070 tests the singleton before dispatching its action. $03:8AB1
    // retains it 64 pixels beyond the narrower type-three camera window.
    private bool UsesRabbitCameraWindow => OffsetFromApproach && Engine.CurrentGame == OriginalGame.X2;
    protected override bool AutomaticallyRetireOffscreen => !UsesRabbitCameraWindow;

    private bool RetireOutsideWindow()
    {
        if (UsesRabbitCameraWindow && KillOnOffscreen &&
            (unchecked((ushort) (Origin.X.Floor() - Engine.Camera.Left.Floor() + 128)) >= 512 ||
             unchecked((ushort) (Origin.Y.Floor() - Engine.Camera.Top.Floor() + 128)) >= 480))
        {
            RetireForProximity();
            return true;
        }
        return false;
    }

    protected override void OnFrame()
    {
        if (advancedBeforePlayer || !RetireOutsideWindow())
            base.OnFrame();
    }

    public bool TryMount(Player player)
    {
        if (!Alive || MarkedToRemove || Rider != null || !Control.CanMount ||
            player is not { Alive: true, MarkedToRemove: false } || player.Health <= 0 ||
            player.TakingDamage || player.CrossingBossDoor || player.ScriptedWalking ||
            !Touches(Hitbox.RoundOriginToFloor(), player.Hitbox.RoundOriginToFloor()))
            return false;

        var stored = player.Velocity;
        if (!player.MountVehicle(this))
            return false;
        player.Velocity = stored;
        rider = Engine.Entities.GetReferenceTo(player);
        Control.Mount();
        SynchronizeRider();
        RefreshVisuals();
        return true;
    }

    bool IPlayerVehicle.AllowsWeaponSwitch => true;

    public void ReadRiderInput(Player player, Keys input, Keys edge)
    {
        if (Rider != player || advancedBeforePlayer) return;
        held = input;
        pressed = edge;
    }

    public void RiderDetached(Player player)
    {
        if (Rider != player) return;
        rider = null;
        held = pressed = Keys.NONE;
        Control.Detach();
        Invincible = true;
        ReleasePunch();
    }

    private void SynchronizeRider()
    {
        if (Rider is not { } player) return;
        player.Origin = Origin.RoundToFloor() + (player.Origin - player.Origin.RoundToFloor());
        player.Direction = Direction;
    }

    public bool ConsumeForEnemy()
    {
        if (Rider != null || Control.Overheating || !Alive || MarkedToRemove)
            return false;
        Kill();
        return true;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (!advancedBeforePlayer && !Engine.Paused && !MarkedToRemove)
            AdvanceControl(beforePlayer: false);
    }

    protected override byte? OriginalObjectQueue => 4;
    protected override int? ObjectSubmissionIndex => 0x0CC8;
    private bool useCombinedThrust;

    private void AdvanceControl(bool beforePlayer)
    {
        // The camera marker posts $0CC8 after the singleton pass.
        // The next $00:CE92 initializes the body before idle can run.
        if (OffsetFromApproach && SpawnOnCameraColumn && Engine.UpdatePlayerPhysicsBeforeActors && FrameCounter < 2)
            return;

        Control.Step(held, pressed, Landed, BlockedUp, BlockedLeft || BlockedRight, (int) SimulationFrame);
        pressed = Keys.NONE;
        Direction = Control.Facing == -1 ? Direction.LEFT : Direction.RIGHT;
        Velocity = (FixedSingle.FromSubpixels(Control.VelocityX), FixedSingle.FromSubpixels(Control.VelocityY));

        if (Control.Flashing && !Control.OverheatPulse)
            IX2DustEmitter.RequestRabbitEffect(this, thrust: false);
        useCombinedThrust = Control.ThrustThisFrame && !IX2DustEmitter.RequestRabbitEffect(this, thrust: true);

        if (Control.BoardingEffectThisFrame)
            IX2DustEmitter.RequestRabbitBoarding(this);
        if (Control.LandingThisFrame)
        {
            landingShake.Begin(10, 2, 1);
            if (Control.Mounted)
                IX2DustEmitter.RequestRabbitLanding(this);
        }
        landingShake.Advance();

        if (Control.EjectThisFrame && !Control.OccupiedAtBreakup && Rider != null)
        {
            SynchronizeRider();
            LaunchRider(beforePlayer);
        }
        if (Control.Destroyed)
        {
            Kill();
            return;
        }
        if (Control.CanMount)
            TryMount(Engine.Player);

        Invincible = Rider == null || !Control.CanTakeDamage;
        UpdatePunchSlot();
        foreach (byte command in Control.SoundCommands)
            Engine.PlayNativeSound(OriginalGame.X2, command, "Rabbit Ride Armor " + Phase, GetType().FullName);
    }

    public override FixedSingle GetGravity() => FixedSingle.FromSubpixels(RabbitRideArmorControl.Gravity);
    protected override bool ClearHorizontalVelocityOnBlockedMotion => false;

    protected override Vector IntegratePhysicsVelocity(bool landed, bool blockedUp) =>
        (FixedSingle.FromSubpixels(Control.MovementX), FixedSingle.FromSubpixels(Control.MovementY));

    protected override void DoPhysics()
    {
        if (Control.MoveThisFrame && !advancedBeforePlayer)
            base.DoPhysics();
    }

    protected override void OnPostThink()
    {
        base.OnPostThink();
        if (!Alive || MarkedToRemove || Engine.Paused) return;
        if (!advancedBeforePlayer)
            CompleteVehicleMotion(beforePlayer: false);
        advancedBeforePlayer = false;
        if (Phase == RabbitRideArmorState.Exploding)
            AdvanceDestruction();
        RefreshVisuals();
        InvisibleOnNextFrame = !Control.Visible;
        if (Control.Flashing)
            PaletteName = "flashingPalette";
        else if (PaletteName == "flashingPalette")
            PaletteName = RabbitRideArmorVisuals.SheetName;
        if (Rider != null)
            ResolveCombat();
    }

    protected override void OnDeath()
    {
        // Both $03:9979 (pilot transfer) and $00:DB5C (retirement)
        // leave +7 intact. A refused or cancelled marker never owned it.
        if (OffsetFromApproach && Alive && !slotBusy && OriginalSlot(Engine) is { } slot)
            slot.VerticalFraction = unchecked((byte) (Origin.Y.RawValue >> 8));
        ReleasePunch();
        Rider?.DismountVehicle((0, -FixedSingle.FromSubpixels(RabbitRideArmorControl.JumpSpeed)));
        base.OnDeath();
    }

    // $00:DB02 may reject a new fist. Its action and sound still run.
    private void UpdatePunchSlot()
    {
        punchInhibited = false;
        if (Control.PunchRequestedThisFrame)
        {
            ReleasePunch();
            fistDenied = false;
            if (SnesObjectPoolController.X2PlayerWeapons(Engine) is { } pool)
            {
                fistDenied = !pool.Pool.TryAllocate(Index, out _);
                if (!fistDenied)
                {
                    fistPool = Engine.Entities.GetReferenceTo(pool);
                    pool.Pool.WriteRetainedByte(Index, 0x0A, 0x19);
                }
            }
        }
        if (!Control.PunchActive)
        {
            if (!Control.PunchRequestedThisFrame)
                ReleasePunch();
            return;
        }
        if (fistDenied)
            return;
        var record = fistPool?.Target?.Pool;
        if (punchPhase == PunchPhase.Pending)
        {
            punchPhase = PunchPhase.Active;
            record?.WriteRetainedByte(Index, 0x0E, 1);
            record?.WriteRetainedWord(Index, 0x1A, 0);
        }
        // $01:A906 promotes the existing weapon. $01:A90A clears the
        // previous visit's inhibit before any receiver may test this fist.
        if (NativeWeaponIndex == 0x1A)
            record?.WriteRetainedByte(Index, 0x0A, 0x1A);
        record?.WriteRetainedByte(Index, 0x30, 0);
        // $01:A90C mirrors the current source orientation on every visit.
        record?.WriteRetainedByte(Index, 0x11, (byte) (Control.Facing > 0 ? 0x40 : 0));
        record?.WriteRetainedWord(Index, 0x20, (ushort) (0xBA3D + 4 * Control.PunchStage));
    }

    private void ReleasePunch()
    {
        if (fistPool?.Target is { } pool && pool.Pool.TryGetOwnedSlot(Index, out var slot))
        {
            pool.Pool.WriteRetainedByte(Index, 0x30, (byte) punchPhase);
            pool.Pool.WriteRetainedWord(Index, 0x2C, 0);
            // $01:A8FD releases before copying the source position. An
            // interrupted stroke keeps the last active visit's integers.
            var last = new Vector(unchecked((short) pool.Pool.ReadRetainedWord(Index, 5)),
                unchecked((short) pool.Pool.ReadRetainedWord(Index, 8)));
            pool.Pool.Release(Index, slot.ApplyFractions(last));
        }
        fistPool = null;
        punchPhase = PunchPhase.Pending;
        punchInhibited = false;
    }

    /// <summary>$08:DB23 inhibits later receivers for this visit, including
    /// when an accepted numeric response took zero health.</summary>
    public void NotifySurvivingPunchContact()
    {
        if (!PunchActive)
            return;
        punchPhase = PunchPhase.SurvivingContact;
        punchInhibited = true;
        fistPool?.Target?.Pool.WriteRetainedByte(Index, 0x30, 1);
    }

    // The optional enemy module can join the $08:D79A scan for its own
    // reserved receivers. A free record can contain old data, so require
    // live owners of both weapons and use the buster controller's CanHit.
    public ushort? DeferredBusterSlot(Enemy receiver, Weapon shot) =>
        Alive && !MarkedToRemove && PunchActive && Engine.Player == Rider &&
        Engine.UpdatePlayerPhysicsBeforeActors && !Engine.Paused && !Engine.FreezingSprites &&
        shot.Alive && !shot.MarkedToRemove && shot.Shooter == Rider &&
        (shot is BusterWeapon || !shot.CheckTouchingEntities) &&
        shot is INativeWeaponAttack { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X2,
            NativeWeaponIndex: 0 or 1 or 3 or 6 } &&
        fistPool?.Target?.Pool is { UsesNativeSlots: true } pool && pool.TryGetOwnedSlot(Index, out _) &&
        pool.TryGetOwnedSlot(shot.Index, out var slot) && OriginalSlot(Engine)?.ReceiverOrder(receiver) is < int.MaxValue
            ? slot.Address : null;

    // $08:D7AC..D7CE selects the first eligible overlap, even if its
    // response byte is zero. A missed or inhibited fist imposes no limit.
    private static Weapon? FirstBuster(Enemy enemy, int before)
    {
        if (enemy is not IX2BusterTarget target)
            return null;
        Weapon? first = null;
        foreach (var shot in Engine.Entities.OfType<Weapon>())
        {
            if (target.DeferredBusterSlot(shot) is not ushort address || address >= before || !shot.CanHit(enemy))
                continue;
            first = shot;
            before = address;
        }
        return first;
    }

    private void ResolveCombat()
    {
        bool attacking = PunchActive && !punchInhibited;
        if (!attacking && Invincible) return;
        var body = Hitbox.RoundOriginToFloor();
        var punch = attacking
            ? new Box(Origin.RoundToFloor() + (Control.PunchX, Control.PunchY),
                (-Control.PunchHalfWidth, -Control.PunchHalfHeight),
                (Control.PunchHalfWidth, Control.PunchHalfHeight))
            : Box.EMPTY_BOX;
        // $00:D1C1 visits type-three records by ascending address. Keep
        // the original enumeration order for actors without a native slot.
        var candidates = Engine.Entities.OfType<Enemy>();
        int? fistAddress = null;
        if (attacking && OriginalSlot(Engine) is { } slots)
        {
            if (fistPool?.Target?.Pool is { } weapons && weapons.TryGetOwnedSlot(Index, out var fist))
                fistAddress = fist.Address;
            candidates = candidates.Where(enemy => enemy.Alive && !enemy.MarkedToRemove && enemy.Health > 0)
                .OrderBy(slots.ReceiverOrder);
        }
        foreach (var enemy in candidates)
        {
            if (!enemy.Alive || enemy.MarkedToRemove || enemy.Health <= 0)
                continue;
            bool overlaps = attacking && TouchesPart(punch, enemy);
            if (fistAddress is int address && FirstBuster(enemy, overlaps ? address : int.MaxValue) is { } shot)
            {
                shot.Hit(enemy);
                if (!enemy.Alive || enemy.MarkedToRemove || enemy.Health <= 0)
                    continue;
            }
            else if (overlaps)
            {
                var before = enemy.Health;
                Hurt(enemy, Control.PunchDamage);
                bool damaged = enemy.Health < before;
                if (damaged)
                {
                    if (enemy.Health > 0)
                        NotifySurvivingPunchContact();
                    else
                        punchPhase = PunchPhase.LethalContact; // $08:DB31 permits another target.
                }
                if (punchInhibited)
                    attacking = false;
                if (damaged)
                    continue;
            }
            ResolveBodyContact(enemy, body);
            // A surviving punch may inhibit only itself. A later receiver
            // can still select a buster after the hull became invincible.
            if (Invincible && !attacking && !fistAddress.HasValue)
                break;
        }
    }

    /// <summary>Some receivers check the hull again after a nonlethal punch.</summary>
    public void ResolveBodyContact(Enemy enemy) => ResolveBodyContact(enemy, Hitbox.RoundOriginToFloor());

    private void ResolveBodyContact(Enemy enemy, Box body)
    {
        if (!Invincible && !enemy.OwnsPlayerCollisionPass && enemy.ContactDamage > 0 && TouchesPart(body, enemy))
            enemy.Hurt(this, enemy.ContactDamage);
    }

    private static bool TouchesPart(Box source, Entity target)
    {
        for (int i = 0; i < target.HitboxPartCount; i++)
        {
            var part = target.GetHitboxPart(i).RoundOriginToFloor();
            if (part.Width > 0 && part.Height > 0 && Touches(source, part))
                return true;
        }
        return false;
    }

    private static bool Touches(Box a, Box b) =>
        a.Left <= b.Right && b.Left <= a.Right && a.Top <= b.Bottom && b.Top <= a.Bottom;

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (Rider == null || !Control.CanTakeDamage || damage <= 0 || damage >= 128 ||
            !base.OnTakeDamage(attacker, ref damage))
            return false;
        damage = damage.Ceil();
        return true;
    }

    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        Control.TakeDamage(damage.Ceil(), attacker.Origin.X.Floor() < Origin.X.Floor() ? 1 : -1);
        Invincible = true;
        base.OnTakeDamagePost(attacker, damage);
    }

    // Lethal contact starts the warning countdown before ejection and retirement.
    protected override bool OnBreak() => false;
}
