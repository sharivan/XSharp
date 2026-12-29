using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Timing;
using XSharp.Engine.Graphics;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>X1 Intro driver, moving platform and stopped chassis.</summary>
public sealed partial class RoadAttacker : OriginalAnimatedEnemy, ILinkedSpawn, IX1BusterTarget, IPlayerUpdateObserver, IPlayerSolidContactSource, IX1HighwayController, IEntitySnapshotListener
{
    public override byte? OriginalObjectPalette => PaletteName == "flashingPalette" ? (byte)0 : (byte)4;

    void IEntitySnapshotListener.OnSnapshotRestored()
    {
        // Both fields are stored by value. The controller advances Wheels
        // and the renderer must keep reading that same cursor after a load.
        if (motion != null)
            OriginalAnimation = motion.Wheels;
    }

    void IX1HighwayController.Measure(ref X1HighwayMainWork work, int x)
    {
        if (motion is { InDelivery: false })
            work.RoadAttacker(x, motion.Phase, motion.CarryingPlayer, motion.Wheels.Frame, motion.Body.Frame);
    }

    public static EnemyDefinition Data { get; } = new(typeof(RoadAttacker), new(EnemyMotion.Charge, EnemyAttack.Horizontal, EnemyDefense.Normal, Health: 5, Damage: 2, Speed: 2, Range: 240, Period: 100, Active: 72, JumpSpeed: 4, ShotSpeed: 4), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<RoadAttackerShot>();
        Engine.PrecacheEntityAssets<RoadAttackerBody>();
        Engine.PrecacheEntityAssets<RoadAttackerDebris>();
        Engine.PrecacheEntityAssets<RoadAttackerClamp>();
        Engine.PrecacheEntityAssets<SnesObjectPoolController>();
    }
    private RoadAttackerMotion motion;
    private byte? wheelQueue;
    private byte mapPriority = 2;
    protected override byte? OriginalObjectQueue => wheelQueue;
    public override byte? OriginalObjectPriority => mapPriority;
    private EntityReference<RoadAttackerBody> body;
    private bool coasting;
    private EntityReference<RoadAttackerClamp> deliveryClamp;
    public override bool InitializeInCurrentUpdate => Carrier?.Target is RoadAttackerCarrier;

    // The delivery controller runs before its children ($0E68, then $0EA8).
    // EntityFactory can recycle a lower engine index for the car.
    public override int ControllerPriority => Carrier?.Target is RoadAttackerCarrier ? 1 : base.ControllerPriority;

    IEnumerable<Entity> ILinkedSpawn.SpawnCompanions
    {
        get
        {
            yield return body?.Target;
            yield return deliveryClamp?.Target;
        }
    }

    /// <summary>Optional moving anchor that lowers and launches the vehicle.</summary>
    public EntityReference Carrier { get; set; }

    protected override void InitializeOriginalControl()
    {
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        coasting = sampledRider = false;
        shellBlockingSide = Direction.NONE;
        if (importedMotion != null)
        {
            motion = importedMotion;
            importedMotion = null;
            Direction = motion.Right ? Direction.RIGHT : Direction.LEFT;
            OriginalAnimation = motion.Wheels;
            Health = motion.HP;
            coasting = true;
            ContactDamage = 0;
            CollisionData = CollisionData.SOLID;
            Visible = InDisplayWindow(Engine, Origin);
            return;
        }
        Direction = Direction.LEFT;
        motion = new(Origin, Carrier?.Target != null);
        OriginalAnimation = motion.Wheels;
        body = null;
        deliveryClamp = null;
        wheelQueue = null;
        mapPriority = 2;
        // $81:D5E1 runs after the camera allocator, before the shell exists.
        if (!motion.InDelivery && DeferRoadAdmission && !CanEnterRoad())
        {
            // $81:D5CE cleared the shake timer, but rejection returns
            // before $81:D61E can initialize a new wheel script.
            motion = null;
            RetireForProximity();
            return;
        }
        // $81:D5F1..D621. A surviving chassis on queue 6 moves this
        // pair ahead of X. A peer on 2 leaves the back pair available.
        wheelQueue = 6;
        foreach (var entity in Engine.Entities)
            if (entity is RoadAttacker { wheelQueue: 6 } other && IsRoadPeer(other))
            {
                wheelQueue = 2;
                break;
            }
        // $81:D6A5 cancels the delivery if either companion cannot be allocated.
        var slots = RoadAttackerCarrier.EnemySlots(Engine);
        if (motion.InDelivery && (Engine.Entities.Count > Consts.MAX_ENTITIES - 2 ||
            slots != null && slots.Pool.FreeCount < 2))
        {
            Kill();
            return;
        }
        if (Engine.Entities.Count < Consts.MAX_ENTITIES - 1 && slots?.Pool.HasFree != false)
        {
            body = Engine.Entities.Create<RoadAttackerBody>();
            body.Target.Owner = Engine.Entities.GetReferenceTo(this);
            body.Target.Origin = Origin;
            body.Target.DisplayQueue = (byte)(wheelQueue.Value - 2);
            body.Target.Spawn();
            if (slots != null && !slots.TryReserveUntilDeath(body.Target, out body.Target.Slot))
            {
                Kill();
                return;
            }
            if (motion.InDelivery)
            {
                deliveryClamp = Engine.Entities.Create<RoadAttackerClamp>();
                var clamp = deliveryClamp.Target;
                clamp.Carrier = Carrier;
                clamp.Origin = Carrier.Target.Origin.RoundToFloor() - new Vector(0, 33);
                clamp.Spawn();
                if (slots != null && !slots.TryReserveUntilDeath(clamp, out clamp.Slot))
                {
                    clamp.Kill();
                    Kill();
                }
            }
        }
    }

    // $81:D5D1..D612 gates the ordinary road placements. The scripted
    // overhead delivery takes a different path and does not use proximity.
    private bool DeferRoadAdmission => SpawnOnCameraColumn && Engine.UseOriginalObjectSlots;

    public override bool CanSpawnFromProximity() =>
        base.CanSpawnFromProximity() && (DeferRoadAdmission || CanEnterRoad());

    private bool IsRoadPeer(RoadAttacker car) =>
        car != this && !car.MarkedToRemove && (car.Alive || car.Spawning);

    private bool CanEnterRoad()
    {
        if (Engine.Player is not { } player)
            return false;

        var point = Origin.RoundToFloor();
        if (point.X < player.Origin.X.Floor() || CollisionAt(point + (0, 16)) < 0x34)
            return false;

        // $84:A1D5 counts other occupied type 11 slots. Pending actors
        // already own a slot, and the upper shells (type 12) do not count.
        int others = 0;
        foreach (var entity in Engine.Entities)
            if (entity is RoadAttacker car && IsRoadPeer(car) && ++others == 2)
                return false;
        return true;
    }

    protected override bool AutomaticallyRetireOffscreen => false;

    public override bool OwnsWeaponCollisionPass => Engine.UpdatePlayerPhysicsBeforeActors &&
        (SpawnOnCameraColumn || Carrier?.Target is RoadAttackerCarrier);

    protected override void ThinkOriginalControl()
    {
        // $81:D551 dispatches exactly one phase. For a camera placement
        // $81:D5E1 initialized both slots this tick. The first terrain step
        // ($81:D6F1) belongs to the next dispatch. Weapon hits still run.
        if (ControllerAge == 1 && SpawnOnCameraColumn && Carrier?.Target == null && motion.Phase == 2)
        {
            if (Engine.Player is { } player)
                CheckRetirement(player);
            CheckChassisWeapons();
        }
        else
            UpdateCar();

        // $81:D5CC submits the wheels after weapon and retirement checks.
        // The upper shell runs the same test separately at $81:DD19 with
        // its own suspension offset. Hidden cars still run both controllers.
        if (!MarkedToRemove)
            Visible = InDisplayWindow(Engine, Origin);
    }

    private void CheckChassisWeapons()
    {
        if (OwnsWeaponCollisionPass && Alive && !MarkedToRemove && motion.Destruction == 0)
            CheckOriginalWeapons();
    }

    // USA Rev 1 $81:DD0C..DD18 skips contact in hit stun ($0A).
    // Phase $08 retains the stopped shell box until the last burst.
    private bool HasSolidDeck => motion.Phase is 4 or 6 || motion.Phase == 8 && motion.Destruction < 15;

    private bool ResolvesShellContact(Player player) =>
        coasting && HasSolidDeck && Engine.UpdatePlayerPhysicsBeforeActors &&
        player.Physics is StrictMegaManXPhysicsProfile;

    private Direction shellBlockingSide;

    PlayerSolidContact IPlayerSolidContactSource.GetPlayerSolidContact(Player player)
    {
        if (!ResolvesShellContact(player))
            return default;
        if ((player.TakingDamage || player.Falling) &&
            RoadAttackerMotion.OnDeck(player.Hitbox.RoundOriginToFloor(), Hitbox.RoundOriginToFloor()))
            return new(Direction.DOWN);
        return new(shellBlockingSide);
    }

    void IPlayerSolidContactSource.AddResolvedSolids(Player player, EntitySet<Sprite> solids)
    {
        // $81:DE4C tests the completed player move against each updated
        // shell. A sweep against the old decks can turn a side into a floor.
        if (sampledRider && ResolvesShellContact(player) &&
            !RoadAttackerMotion.OnDeck(player.Hitbox.RoundOriginToFloor(), Hitbox.RoundOriginToFloor()))
            solids.Add(this);
    }

    private bool sampledRider;
    private Box riderFeet;

    void IPlayerUpdateObserver.BeforePlayerUpdate(Player player)
    {
        sampledRider = Engine.UpdatePlayerPhysicsBeforeActors && coasting && HasSolidDeck;
        if (sampledRider)
            riderFeet = player.Hitbox.RoundOriginToFloor();
    }

    void IPlayerUpdateObserver.AfterPlayerMotion(Player player)
    {
        if (sampledRider)
            player.ResumeSolidCollision(this);
    }

    private void UpdateCar()
    {
        var player = Engine.Player;
        if (player == null)
            return;
        if (motion.InDelivery)
        {
            if (Carrier?.Target is not { Alive: true, MarkedToRemove: false } carrier)
            {
                RetireForProximity();
                return;
            }
            motion.AdvanceDelivery(carrier.Origin);
            Origin = motion.Origin;
            Velocity = (FixedSingle.FromSubpixels(motion.Horizontal), 0);
            CheckRetirement(player);
            CheckChassisWeapons();
            return;
        }
        var support = Hitbox.RoundOriginToFloor();
        var feet = player.Hitbox.RoundOriginToFloor();
        // $81:DE0C uses the preceding contact for transfer, even on
        // the last walking step off the edge. Test the new feet afterwards.
        bool resolveContact = sampledRider;
        sampledRider = false;
        var previousFeet = resolveContact ? riderFeet : feet;
        // USA Rev 1 $81:DE1C consumes the previous shell contact (+$2C)
        // before the new overlap test, including the takeoff update.
        bool riding = coasting && HasSolidDeck && !player.NoClip &&
            (resolveContact || player.Velocity.Y >= 0) && RoadAttackerMotion.OnDeck(previousFeet, support);
        // $81:DE0C transfers the integer displacement of the shell, including
        // suspension travel. The chassis keeps its own fractional position.
        int previousPhase = motion.Phase;
        var before = motion.ShellOrigin;
        motion.Advance(player.Origin.X.Floor(), riding, CollisionAt, Shoot);
        Direction = motion.Right ? Direction.RIGHT : Direction.LEFT;
        Origin = motion.Origin;
        Velocity = (FixedSingle.FromSubpixels(motion.Horizontal), FixedSingle.FromSubpixels(-motion.Upward));
        // USA Rev 1 $81:D815..D826 tests $86:C8F1 after coasting
        // and before the separate shell resolves solid contact. The stopped
        // chassis and the upper deck have no such damage pass.
        if (previousPhase == 4 && CheckTouchingEntities && player.Alive &&
            !player.NoClip && !player.MarkedToRemove && player.MountedVehicle == null)
        {
            var wheel = new Box(Origin.RoundToFloor() + (Direction.GetHorizontalSignal() * 21, 5), (-12, -1), (12, 1));
            const BoxSide closed = BoxSide.BORDERS | BoxSide.INNER;
            if (wheel.IsOverlaping(player.Hitbox.RoundOriginToFloor(), closed, closed))
                Hurt(player, SimulationProfile.Damage);
        }

        // The chassis processes weapons before the separate shell reads
        // its phase ($81:DD0C). A fresh hit can suppress contact again.
        if (motion.Phase == 4)
            coasting = true;
        if (previousPhase is 2 or 4 or 6 && motion.Phase == previousPhase + 2)
        {
            RoadAttackerDebris.Emit(Engine, Origin, Direction, motion.Phase);
            // $81:DBA0 / DBD2 issue the centered burst after the first two
            // fragment lists, even if no more small slots were available.
            if (motion.Phase is 4 or 6)
                OnExplode();
        }
        if (Health != motion.HP)
            Health = motion.HP;
        CheckChassisWeapons();
        bool supportsPlayer = HasSolidDeck;
        if (riding && supportsPlayer)
            CarryRider(player, support, motion.ShellOrigin - before, resolveContact ? previousFeet : null);
        // $81:DD12 tests the updated phase. On recovery there was no solid
        // to sample before X moved, but the shell can already push him out.
        shellBlockingSide = Direction.NONE;
        if (supportsPlayer && (previousPhase == 2 || resolveContact || previousPhase == 10 && ResolvesShellContact(player)) &&
            player.Alive && !player.MarkedToRemove && !player.NoClip && player.CheckCollisionWithSolidSprites)
        {
            var correction = ResolveDeckContact(player.Hitbox.RoundOriginToFloor(), Hitbox.RoundOriginToFloor(), out shellBlockingSide);
            if (correction != Vector.NULL_VECTOR)
                player.Origin += correction;
        }
        if (coasting)
        {
            ContactDamage = 0;
            CollisionData = supportsPlayer ? CollisionData.SOLID : CollisionData.NONE;
        }
        if (motion.Destruction == 15)
        {
            Break();
            return;
        }
        if (motion.Destruction is 1 or 5 or 10)
            OnExplode();

        CheckRetirement(player);
    }

    // $84:9C0E and $81:DE3C. On driver loss the car becomes solid after
    // player movement. Compare native penetration depths before converting
    // the top of the shell to XSharp's touching-edge convention.
    internal static Vector ResolveDeckContact(Box player, Box deck) =>
        ResolveDeckContact(player, deck, out _);

    private static Vector ResolveDeckContact(Box player, Box deck, out Direction side)
    {
        side = Direction.NONE;
        var left = player.Right - deck.Left;
        var right = deck.Right - player.Left;
        var top = player.Bottom - deck.Top + 1;
        var bottom = deck.Bottom - player.Top;
        var dx = FixedSingle.Min(left, right);
        var dy = FixedSingle.Min(top, bottom);
        if (dx < 0 || dy < 0)
            return Vector.NULL_VECTOR;
        if (dx <= dy)
        {
            // $81:DE94..DEB3 retains the side for the next controller update,
            // even when the inclusive edge requires no displacement.
            side = left <= right ? Direction.RIGHT : Direction.LEFT;
            return (left <= right ? -left : right, 0);
        }
        return top <= bottom ? new Vector(0, 1 - top) : Vector.NULL_VECTOR;
    }

    private void CheckRetirement(Player player)
    {
        // $81:D595 follows the common dispatcher, including lowering and launch.
        if (KillOnOffscreen && (System.Math.Abs(Origin.X.Floor() - player.Origin.X.Floor()) >= 384 ||
            unchecked((ushort)Origin.Y.Floor()) >= 768))
            RetireForProximity();
    }

    private int Shoot()
    {
        Origin = motion.Origin;
        Direction = motion.Right ? Direction.RIGHT : Direction.LEFT;
        // A full projectile pool retries next tick without advancing the RNG.
        return RoadAttackerShot.Emit(Origin, Direction) ? Engine.RNG.NextValue() & 15 : -1;
    }

    // $82:80B4 tests the integer origin before the camera scrolls. The
    // shell only hides outside this window, while its shots can retire.
    internal static bool InDisplayWindow(BaseEngine engine, Vector origin)
    {
        if (engine.Camera is not { } camera)
            return true;
        // $1E4D/$1E50 still include the preceding camera shake here.
        var view = engine.WorldCameraLeftTop;
        int x = origin.X.Floor() - view.X.Floor();
        int y = origin.Y.Floor() - view.Y.Floor();
        return x >= -32 && x < camera.Width.Floor() + 32 && y >= -16 && y < camera.Height.Floor() + 16;
    }

    internal int BodyOffset => motion.BodyOffset;
    internal int BodyFrame => motion.Body.Frame;
    // $0EA8+$38 switches from $86:C8DF to $86:C8E9 on the first
    // coasting update. The deck follows suspension, the damage box does not.
    Box IX1BusterTarget.BusterHitbox => motion?.HasShellDamageBox == true
        ? new Box(Origin + (0, 2), (-28, -8), (28, 8))
        : new Box(Origin + (0, -2), (-24, -12), (24, 12));

    // $81:DE0C adds only integer shell displacement to the player's own fraction.
    public override bool PreserveRiderSubpixels => coasting;

    protected override Box GetHitbox() => coasting ? motion.Deck : new(-24, -14, 48, 24);
    // $81:DA17 emits one centered burst, then indexes $86:C90D in reverse.
    // The last burst runs through Enemy.OnBroke so the drop stays centered.
    protected override Vector ExplosionOrigin => Origin.RoundToFloor() + (motion.Destruction switch
    {
        5 => -16,
        10 => 8,
        15 => -8,
        _ => 0
    }, 0);

    protected override void DropItems() => Engine.DropOriginalX1Item(Origin, 1);

    protected override bool OnBreak() => motion?.Destruction >= 15;
    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        motion.Hit(System.Math.Max(0, Health.Ceil()));
        // A hit outside the chassis pass can invalidate an already solid deck.
        // $81:DD12 skips contact immediately, before X's next movement.
        if (coasting && !HasSolidDeck)
            CollisionData = CollisionData.NONE;
        base.OnTakeDamagePost(attacker, damage);
    }
    private void RetainChassisSlot()
    {
        if (!Alive || OwnedX1EnemyPool() is not { UsesNativeSlots: true } pool)
            return;
        pool.WriteRetainedByte(Index, 0x3B, (byte)(motion?.ShakeRemaining ?? 0));
        if (motion == null)
            return;

        // $81:D54C writes +$3C only when first entering hit shake.
        // An unharmed car must leave the preceding owner's byte intact.
        if (motion.ShakeReturnPhase is int phase)
            pool.WriteRetainedByte(Index, 0x3C, (byte)phase);

        // $84:8F38 writes the script for assembly $1F. $82:8398
        // releases the car before the carrier can reuse its record.
        var wheels = motion.Wheels;
        pool.WriteRetainedByte(Index, 0x13, (byte)wheels.Remaining);
        pool.WriteRetainedWord(Index, 0x14, (ushort)wheels.ScriptAddress);
        pool.WriteRetainedWord(Index, 0x16, (ushort)(0x1F | (wheels.Frame | 0x80) << 8));
        pool.WriteRetainedWord(Index, 0x1A, unchecked((ushort)motion.Horizontal));
        pool.WriteRetainedWord(Index, 0x1C, unchecked((ushort)motion.Upward));
    }

    protected override void OnDeath()
    {
        RetainChassisSlot();
        if (Carrier?.Target is RoadAttackerCarrier carrier && motion?.Destruction >= 15)
            carrier.VehicleRetired();
        body?.Target?.Kill();
        body = null;
        base.OnDeath();
    }
    protected override void Fire(Vector target) => RoadAttackerShot.Emit(Origin, Direction);
}

internal sealed class RoadAttackerBody : Sprite
{
    // $81:DCE0 copies the wheels' attributes, including the palette selected
    // by the current damage pass. Do not cache a flash in the body snapshot.
    public override byte? OriginalObjectPalette => Owner?.Target?.OriginalObjectPalette;
    public override Palette Palette
    {
        get => Owner?.Target?.Palette ?? base.Palette;
        set => base.Palette = value;
    }

    internal byte? DisplayQueue;
    internal byte MapPriority = 2;
    protected override byte? OriginalObjectQueue => DisplayQueue;
    public override byte? OriginalObjectPriority => MapPriority;
    internal EntityReference<RoadAttacker> Owner;
    internal XSharp.Engine.Parity.SnesObjectSlot Slot;
    public override int ControllerPriority => 200;
    [Precache]
    internal static void Precache() { }
    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = RoadAttacker.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        Sync();
    }
    protected override void OnThink()
    {
        base.OnThink();
        Sync();
    }
    private void Sync()
    {
        if (Owner?.Target is not { Alive: true, MarkedToRemove: false } owner)
        {
            Kill();
            return;
        }
        var origin = owner.Origin + (0, owner.BodyOffset);
        Origin = Slot.Address == 0 ? origin : Slot.ApplyFractions(origin);
        Direction = owner.Direction;
        Visible = RoadAttacker.InDisplayWindow(Engine, Origin);
        SetCurrentAnimationByName("Original", owner.BodyFrame);
        Animating = false;
    }
    protected override void DoPhysics() { }
}

/// <summary>X1 enemy-projectile 0A, $82:8BF3..8C4B. Assembly 21 uses the shared
/// stage graphics, not a pose from the Road Attacker assembly.</summary>
internal sealed class RoadAttackerShot : OriginalAnimatedEnemy, IX1HighwayController
{
    public override byte? OriginalObjectPalette => 0;

    void IX1HighwayController.Measure(ref X1HighwayMainWork work, int x) => work.RoadShot(x);

    public RoadAttackerShot()
    {
    }
    public static EnemyDefinition Data
    {
        get;
    } = new(typeof(RoadAttackerShot),
        new(EnemyMotion.Fly, Health: 1, Damage: 1, Speed: 4), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    public Direction Facing
    {
        get; set;
    }
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    internal static bool Emit(Vector origin, Direction facing)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 8)
            return false;

        var slots = Engine.UseOriginalObjectSlots && Engine.CurrentGame == XSharp.Engine.Content.OriginalGame.X1
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x1428, 64, 8) : null;
        if (slots?.Pool.HasFree == false)
            return false;

        RoadAttackerShot shot = Engine.Entities.Create<RoadAttackerShot>();
        shot.Origin = origin + (facing.GetHorizontalSignal() * 24, -12);
        shot.Facing = facing;
        shot.Spawn();
        if (slots != null)
        {
            if (!slots.TryReserveUntilDeath(shot, out var slot))
            {
                shot.Kill();
                return false;
            }
            // The spawner writes integer coordinates only. Fractions
            // belong to the previous projectile, not the moving vehicle.
            shot.Origin = slot.ApplyFractions(shot.Origin);
        }
        return true;
    }

    protected override void InitializeOriginalControl()
    {
        Direction = Facing;
        Velocity = (Direction.GetHorizontalSignal() * 4, 0);
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Invincible = true;
        HitResponse = XSharp.Engine.Entities.Enemies.HitResponse.IGNORE;
        SetOriginalAnimation(0);
    }
    // Contact (even an actual hit) leaves the shot live. Test the display
    // window on initialization and after movement, before the camera advances.
    protected override bool AutomaticallyRetireOffscreen => false;

    private long initializedFrame;

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        initializedFrame = Engine.FrameCounter;
        CheckDisplayWindow();
    }

    // The generic touch pass runs before movement and only damages on
    // sustained contact. Type 0A performs its own test after dispatch.
    protected override void OnContactDamage(Player player) { }

    protected override void ThinkOriginalControl()
    {
        // $82:8C14 sets velocity. Only $82:8C4E integrates it.
        if (Engine.FrameCounter != initializedFrame)
            MoveOriginal((short) (Direction.GetHorizontalSignal() * 0x400), 0);

        // $84:9C0E compares integer centers with the sum of both half
        // extents. Equality counts on either side, even on the first hit.
        const BoxSide closed = BoxSide.BORDERS | BoxSide.INNER;
        if (CheckTouchingEntities && ContactDamage > 0 &&
            Engine.Player is { Alive: true, MarkedToRemove: false, MountedVehicle: null } player &&
            Hitbox.RoundOriginToFloor().IsOverlaping(player.Hitbox.RoundOriginToFloor(), closed, closed))
            base.OnContactDamage(player);

        CheckDisplayWindow();
    }

    private void CheckDisplayWindow()
    {
        if (KillOnOffscreen && !RoadAttacker.InDisplayWindow(Engine, Origin))
            RetireForProximity();
    }
}
