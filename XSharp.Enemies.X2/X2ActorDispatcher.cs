using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Enemies.X2;

/// <summary>Optional X2 content owns its event streaming, independently of player physics and devices.</summary>
public sealed partial class X2ActorDispatcher : Entity, ICameraUpdateObserver, ILogicClockSource, IX2LogicClockReceiver, IX2ProjectileSlotSource, IX2CameraActorSlotSource
{
    private static readonly short[] PararoidDebrisHorizontal = [-292, -170, -170, -134, 134, 170, 170, 292];
    private static readonly short[] PararoidDebrisUpward = [918, 1176, 1176, 1386, 1386, 918, 918, 918];
    private static readonly int[] PararoidDebrisOffsets = [-12, -6, -6, -2, 2, 6, 6, 12];
    private static readonly byte[] PararoidDebrisSubtypes = [5, 4, 4, 4, 4, 4, 3, 3];
    [Serializable]
    private sealed class FragmentRequest
    {
        internal Vector Origin;
        internal Direction Direction;
        internal byte[] Subtypes = [];
    }

    private X2EventScanner scanner = new();
    private ContentObjectSlotPool enemySlots = null!;
    private ContentObjectSlotPool projectileSlots = null!;
    [XSharp.Serialization.NotSerializable] private bool poolsPreparedBeforeSpawn;
    // $1F59 survives the stage 05 scanner's exit and resets with the stage pool.
    [XSharp.Serialization.NamedSnapshotOnly] internal byte CompletedScans;
    [XSharp.Serialization.NamedSnapshotOnly] internal byte ScramblerCount;
    private byte initialLogicCounter;
    private long initialLogicFrame;
    private List<FragmentRequest> pendingFragments = [];
    public override int ControllerPriority => 199;
    public override bool UpdateAfterCamera => true;
    protected override Box GetHitbox()
    {
        return Box.EMPTY_BOX;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        CheckTouchingEntities = false;
        scanner = new();
        if (!poolsPreparedBeforeSpawn)
        {
            InitializeRabbitPool();
            TubamailCount = 0;
            CompletedScans = 0;
            ScramblerCount = 0;
            ice = null;
            enemySlots = new(0xD18, 64, 15, Engine.UseOriginalObjectSlots);
            projectileSlots = new(0x1318, 64, 8, Engine.UseOriginalObjectSlots);
        }
        poolsPreparedBeforeSpawn = false;
        initialLogicCounter = 0;
        initialLogicFrame = Engine.FrameCounter;
        SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40);
    }

    /// <summary>One-time source-state import for paired replay; no subsequent frame corrections are accepted.</summary>
    public void ImportInitialEnemyPool(ReadOnlySpan<byte> lowWram)
    {
        enemySlots.ImportInitialState(lowWram);
        projectileSlots.ImportInitialState(lowWram);
        InitializeRabbitPool(lowWram);
        ice = Engine.CurrentStage == 6 && lowWram[0x1FAD] == 6 ? IceBlockMemory.Import(lowWram) : null;
        TubamailCount = lowWram[0x1F61];
        CompletedScans = Engine.CurrentStage == 5 && lowWram[0x1FAD] == 5 && lowWram[0x1F59] <= 3
            ? lowWram[0x1F59] : (byte)0;
        AlignLogicClock(lowWram[0x9CC]);
    }

    // A READY or partial import supplies a phase without replacing live actor slots.
    public void AlignLogicClock(byte counter)
    {
        initialLogicCounter = counter;
        initialLogicFrame = Engine.FrameCounter;
    }

    internal byte CurrentLogicCounter => unchecked((byte) (initialLogicCounter + Engine.FrameCounter - initialLogicFrame));
    byte ILogicClockSource.LogicCounter => CurrentLogicCounter;

    internal static bool SharesCameraScan(BaseEngine engine) =>
        engine.UseOriginalObjectSlots && engine.CurrentGame == XSharp.Engine.Content.OriginalGame.X2 &&
        engine.Content.HasCameraEnemyAdmission(engine.CurrentGame);

    // 00:DD51 calls 00:DA70. Type 3 takes the first free 64-byte slot at
    // 00:DAE5, before the actor's initialization can allocate linked parts.
    internal static bool AdmitCameraEnemy(BaseEngine engine, Enemy enemy)
    {
        var placement = enemy as IX2PlacedEnemy;
        if (placement is not { UsesNativeStreaming: true } &&
            (enemy is not XSharp.Enemies.Common.ContentEnemy content ||
             !content.Definition.Art.Game.Equals("X2", StringComparison.OrdinalIgnoreCase)))
            return true;
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        dispatcher.PrepareEarlyPools();
        if (!dispatcher.enemySlots.TryAllocate(enemy.Index, out var slot)) return false;
        if (enemy is RideroidG pilot && dispatcher.enemySlots.UsesNativeSlots)
            pilot.CameraAdmission = RideroidAdmission.Pending;
        if (placement != null)
        {
            placement.AssignNativeSlot(slot);
            enemy.Visible = true;
        }
        else
        {
            enemy.Origin = slot.ApplyFractions(enemy.Origin);
            enemy.DeathEvent += dispatcher.ReleaseCameraEnemy;
        }
        return true;
    }

    bool IX2CameraActorSlotSource.TryReserveCameraActorUntilDeath(Sprite actor, out SnesObjectSlot slot)
    {
        PrepareEarlyPools();
        if (!enemySlots.TryAllocate(actor.Index, out slot)) return false;
        actor.DeathEvent += ReleaseCameraEnemy;
        return true;
    }

    private void ReleaseCameraEnemy(Entity actor)
    {
        actor.DeathEvent -= ReleaseCameraEnemy;
        if (actor is RideroidG pilot)
            pilot.CameraAdmission = default;
        // $02:B550 sets +$2F on the first terrain probe. Spotlights
        // preserve it before the same record can become a falling block.
        if (actor is Scrambler { ProbedTerrain: true } && enemySlots.UsesNativeSlots &&
            enemySlots.TryGetOwnedSlot(actor.Index, out _))
            enemySlots.WriteRetainedByte(actor.Index, 0x2F, 1);
        enemySlots.Release(actor.Index, actor.Origin);
    }

    internal int BlockProbeExtension(Sprite actor) =>
        enemySlots.UsesNativeSlots && enemySlots.ReadRetainedByte(actor.Index, 0x2F) != 0 ? 0 : 4;

    internal bool AllocateEnemySlot(IX2PlacedEnemy actor)
    {
        if (!enemySlots.TryAllocate(actor.Actor.Index, out var slot))
            return false;
        actor.AssignNativeSlot(slot);
        return true;
    }

    internal void ReleaseEnemySlot(Sprite actor)
    {
        actor.DeathEvent -= ReleaseCameraEnemy;
        if (actor is DiskBoy08 body && enemySlots.UsesNativeSlots &&
            enemySlots.TryGetOwnedSlot(actor.Index, out _) && body.NativeControl?.Motion is { } motion)
            enemySlots.WriteRetainedByte(actor.Index, 0x34, motion.ProximityBand);
        enemySlots.Release(actor.Index, actor.Origin);
    }

    internal void ClearBlockProbe(Sprite actor)
    {
        if (enemySlots.UsesNativeSlots)
            enemySlots.WriteRetainedByte(actor.Index, 0x2F, 0);
    }

    internal byte ReadCannonDriverRetainedHealth(Sprite actor)
    {
        return enemySlots.ReadRetainedByte(actor.Index, 0x27);
    }

    internal void StoreCannonDriverRetainedHealth(Sprite actor, byte health)
    {
        enemySlots.WriteRetainedByte(actor.Index, 0x27, health);
    }

    // $80:D1C1 scans the main pool by ascending address. Keep the slot pool
    // authoritative across save/load, including actors in recycled low slots.
    internal ushort LinkedEnemyAddress(Sprite actor) =>
        enemySlots != null && enemySlots.TryGetOwnedSlot(actor.Index, out var slot) ? slot.Address : (ushort)0;

    internal int LinkedEnemyPriority(Sprite actor)
    {
        ushort address = LinkedEnemyAddress(actor);
        return address == 0 ? 0 : 100 + (address - 0x0D18) / 0x40;
    }

    // Camera placement reserves the record before OnSpawn can bind the
    // controller. Query the owning pool again when a layer changes or a
    // recycled actor returns. Managed entity indices need not be in slot order.
    internal static int? CameraEnemyAddress(Sprite actor)
    {
        if (Engine?.UseOriginalObjectSlots != true || actor.Index < 0) return null;
        foreach (var entry in Engine.Entities)
            if (entry is X2ActorDispatcher dispatcher && dispatcher.enemySlots != null &&
                dispatcher.enemySlots.TryGetOwnedSlot(actor.Index, out var slot))
                return slot.Address;
        return null;
    }

    internal bool HasFreeEnemySlot => enemySlots.HasFree;
    private void PrepareEarlyPools()
    {
        if (enemySlots != null)
            return;
        enemySlots = new(0xD18, 64, 15, Engine.UseOriginalObjectSlots);
        projectileSlots = new(0x1318, 64, 8, Engine.UseOriginalObjectSlots);
        poolsPreparedBeforeSpawn = true;
    }
    internal bool AllocateLinkedEnemy(Sprite actor, out SnesObjectSlot slot)
    {
        PrepareEarlyPools();
        // Camera admission may already own the body slot. Scripted spawns
        // still need an allocation when their control initializes.
        return enemySlots.TryGetOwnedSlot(actor.Index, out slot) || enemySlots.TryAllocate(actor.Index, out slot);
    }
    internal bool SpawnCannonDriverFragment(Vector origin, Direction facing, byte subtype)
    {
        if (subtype is < 0x8B or > 0x92)
            throw new ArgumentOutOfRangeException(nameof(subtype));
        var small = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool;
        if (!small.HasFree || Engine.Entities.Count >= Consts.MAX_ENTITIES)
            return false;
        var fragment = Engine.Entities.Create<CannonDriverFragment>().Target;
        if (!small.TryAllocate(fragment.Index, out var slot))
            throw new InvalidOperationException("Cannon Driver piece allocation changed.");
        fragment.Initialize(origin, facing, subtype, slot);
        fragment.Spawn();
        return true;
    }
    internal bool SpawnCannonDriverTrail(Vector origin, Direction facing)
    {
        var small = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool;
        if (!small.HasFree || Engine.Entities.Count >= Consts.MAX_ENTITIES)
            return false;
        var effect = Engine.Entities.Create<CannonDriverTrail>().Target;
        if (!small.TryAllocate(effect.Index, out var slot))
            throw new InvalidOperationException("Cannon Driver firing effect allocation changed.");
        effect.Initialize(origin, facing, slot);
        effect.Spawn();
        return true;
    }
    /// <summary>B5C4 reserves before its caller draws RNG/configures position.</summary>
    internal CannonDriverAmbient? ReserveCannonDriverAmbient()
    {
        var small = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool;
        if (!small.HasFree || Engine.Entities.Count >= Consts.MAX_ENTITIES)
            return null;
        var effect = Engine.Entities.Create<CannonDriverAmbient>().Target;
        if (!small.TryAllocate(effect.Index, out var slot))
            throw new InvalidOperationException("Cannon Driver ambient allocation changed.");
        effect.Reserve(slot);
        return effect;
    }
    bool IX2ProjectileSlotSource.HasFreeProjectileSlot
    {
        get
        {
            PrepareEarlyPools();
            return projectileSlots.HasFree;
        }
    }

    bool IX2ProjectileSlotSource.ReserveProjectile(Sprite actor, out SnesObjectSlot slot)
    {
        PrepareEarlyPools();
        if (!projectileSlots.TryAllocate(actor.Index, out slot)) return false;
        actor.DeathEvent += ReleaseExternalProjectile;
        return true;
    }

    private void ReleaseExternalProjectile(Entity actor)
    {
        actor.DeathEvent -= ReleaseExternalProjectile;
        projectileSlots.Release(actor.Index, actor.Origin);
    }

    internal void ReleaseProjectileSlot(Sprite actor)
    {
        projectileSlots.Release(actor.Index, actor.Origin);
    }

    internal bool SpawnCannonDriverHeavy(CannonDriverLaunch launch, Direction facing, ICannonDriverProjectileOwner? owner)
    {
        if (launch.Id != 1)
            throw new ArgumentOutOfRangeException(nameof(launch));
        PrepareEarlyPools();
        if (!projectileSlots.HasFree || Engine.Entities.Count >= Consts.MAX_ENTITIES)
            return false;
        var shot = Engine.Entities.Create<CannonDriverHeavyProjectile>().Target;
        if (!projectileSlots.TryAllocate(shot.Index, out var slot))
            throw new InvalidOperationException("Cannon Driver heavy allocation changed.");
        byte timer = 0;
        sbyte x = 0, y = 0;
        if (projectileSlots.UsesNativeSlots)
        {
            timer = projectileSlots.ReadRetainedByte(shot.Index, 0x39);
            x = unchecked((sbyte) projectileSlots.ReadRetainedByte(shot.Index, 0x29));
            y = unchecked((sbyte) projectileSlots.ReadRetainedByte(shot.Index, 0x2A));
        }
        shot.Initialize(launch, facing, slot, owner, timer, x, y);
        shot.Spawn();
        return true;
    }
    internal void StoreCannonDriverHeavyRetained(Sprite actor, CannonDriverHeavyMotion motion)
    {
        projectileSlots.WriteRetainedByte(actor.Index, 0x39, motion.Timer);
        projectileSlots.WriteRetainedWord(actor.Index, 0x1A, unchecked((ushort) motion.Horizontal));
    }
    internal bool SpawnCannonDriverLight(CannonDriverLaunch launch, Direction facing, ICannonDriverProjectileOwner? owner)
    {
        if (launch.Id != 2)
            throw new ArgumentOutOfRangeException(nameof(launch));
        PrepareEarlyPools();
        if (!projectileSlots.HasFree || Engine.Entities.Count >= Consts.MAX_ENTITIES)
            return false;
        var shot = Engine.Entities.Create<CannonDriverLightProjectile>().Target;
        if (!projectileSlots.TryAllocate(shot.Index, out var slot))
            throw new InvalidOperationException("Cannon Driver light allocation changed.");
        short vx = 0, up = 0;
        sbyte x = 0, y = 0;
        if (projectileSlots.UsesNativeSlots)
        {
            vx = unchecked((short) projectileSlots.ReadRetainedWord(shot.Index, 0x1A));
            up = unchecked((short) projectileSlots.ReadRetainedWord(shot.Index, 0x1C));
            x = unchecked((sbyte) projectileSlots.ReadRetainedByte(shot.Index, 0x29));
            y = unchecked((sbyte) projectileSlots.ReadRetainedByte(shot.Index, 0x2A));
        }
        shot.Initialize(launch, facing, slot, owner, vx, up, x, y);
        shot.Spawn();
        return true;
    }
    internal void StoreCannonDriverLightRetained(Sprite actor, CannonDriverLightMotion motion)
    {
        projectileSlots.WriteRetainedWord(actor.Index, 0x1A, unchecked((ushort) (motion.Velocity.X.RawValue >> 8)));
        projectileSlots.WriteRetainedWord(actor.Index, 0x1C, unchecked((ushort) -(motion.Velocity.Y.RawValue >> 8)));
        projectileSlots.WriteRetainedWord(actor.Index, 0x39, motion.Heading);
        projectileSlots.WriteRetainedByte(actor.Index, 0x3D, motion.Counter);
    }
    // $05:8C2C leaves +34 untouched. The first chooser at $05:8CC7 writes it.
    // $01:BDED calls $00:DA22, then copies +$11 into +$34. The
    // Reploid's resident Moth sheet uses OBJ attributes $2B. Releasing
    // the owner leaves them for the next user of this main actor slot.
    internal void InitializeReploidAttributes(HangedReploid body)
    {
        if (enemySlots is { UsesNativeSlots: true } && enemySlots.TryGetOwnedSlot(body.Index, out _))
            enemySlots.WriteRetainedByte(body.Index, 0x34, 0x2B);
    }

    internal byte ReadDiskBoyBand(DiskBoy08 body) =>
        enemySlots.UsesNativeSlots ? enemySlots.ReadRetainedByte(body.Index, 0x34) : (byte)0;

    internal DiskBoyShield? SpawnDiskBoyShield(DiskBoyControl owner)
    {
        if (!enemySlots.HasFree || Engine.Entities.Count >= Consts.MAX_ENTITIES - 8)
            return null;
        var shield = Engine.Entities.Create<DiskBoyShield>().Target;
        if (!enemySlots.TryAllocate(shield.Index, out var slot))
            throw new InvalidOperationException("Disk Boy shield allocation changed.");
        // $05:8E65 reserves the child without writing coordinates. The setup
        // visit at $05:8E90 keeps both words until the first live follow.
        if (enemySlots.UsesNativeSlots)
            shield.Origin = new Vector(unchecked((short)enemySlots.ReadRetainedWord(shield.Index, 5)),
                unchecked((short)enemySlots.ReadRetainedWord(shield.Index, 8)));
        shield.Initialize(owner, slot);
        shield.Spawn();
        return shield;
    }
    internal bool SpawnDiskBoyProjectile(DiskBoy08 body)
    {
        if (!projectileSlots.HasFree || Engine.Entities.Count >= Consts.MAX_ENTITIES - 8)
            return false;
        var shot = Engine.Entities.Create<DiskBoyProjectile>().Target;
        if (!projectileSlots.TryAllocate(shot.Index, out var slot))
            throw new InvalidOperationException("Disk Boy disk allocation changed.");
        var owner = body.NativeControl;
        shot.Initialize(owner, slot);
        shot.Spawn();
        if (slot.Address != 0)
        {
            // $05:8E65..8E7D copies the facing and body address, leaving
            // XY intact until $05:902F..903E on the next projectile pass.
            int x = unchecked((short)projectileSlots.ReadRetainedWord(shot.Index, 5));
            int y = unchecked((short)projectileSlots.ReadRetainedWord(shot.Index, 8));
            shot.Origin = slot.ApplyFractions(new Vector(x, y));
            shot.Direction = owner.Motion.Facing;
            shot.Visible = false;
            projectileSlots.WriteRetainedWord(shot.Index, 0x37, owner.Slot.Address);
        }
        return true;
    }
    internal void SpawnDiskBoyFragments(Vector origin, Direction facing)
    {
        // $05:8CA4 walks D5F0 backwards. Each successful allocation draws its
        // flip now; the small-object phase later consumes two velocity draws.
        byte[] parts = [0x7E, 0x7E, 0x7D, 0x7D, 0x7C, 0x7C, 0x7B, 0x7B, 0x7A];
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool;
        foreach (byte subtype in parts)
        {
            if (!pool.HasFree || Engine.Entities.Count >= Consts.MAX_ENTITIES)
                continue;
            var fragment = Engine.Entities.Create<DiskBoyFragment>().Target;
            if (!pool.TryAllocate(fragment.Index, out var slot))
                throw new InvalidOperationException("Disk Boy fragment allocation changed.");
            Direction flip = (Engine.RNG.NextValue() & 64) != 0 ? facing.Oposite() : facing;
            fragment.Initialize(origin, flip, subtype, slot);
            fragment.Spawn();
        }
    }

    internal bool SpawnGarakutaPiece(GarakutaRobot owner, GarakutaRobotControl control, byte subtype)
    {
        if (!projectileSlots.HasFree || Engine.Entities.Count >= Consts.MAX_ENTITIES)
            return false;
        var piece = Engine.Entities.Create<GarakutaPiece>().Target;
        if (!projectileSlots.TryAllocate(piece.Index, out var slot))
            throw new InvalidOperationException("The checked Garakuta projectile slot became unavailable.");
        piece.Initialize(owner, subtype, slot);
        control.SetPiece(subtype, piece);
        piece.Spawn();
        return true;
    }

    internal bool SpawnHangedReploidProjectile(Vector origin, Direction facing)
    {
        if (!projectileSlots.HasFree || Engine.Entities.Count >= Consts.MAX_ENTITIES)
            return false;
        var shot = Engine.Entities.Create<HangedReploidProjectile>().Target;
        if (!projectileSlots.TryAllocate(shot.Index, out var slot))
            throw new InvalidOperationException("The checked Hanged Reploid projectile slot became unavailable.");
        shot.Initialize(origin, facing, slot);
        shot.Spawn();
        return true;
    }

    internal void QueueHangedReploidFragments(Vector origin, Direction direction, bool intact = false)
    {
        pendingFragments.Add(new()
        {
            Origin = origin.RoundToFloor(),
            Direction = direction,
            Subtypes = intact ? [0x99, 0x98, 0x97, 0x96, 0x95, 0x94] : [0x98, 0x97, 0x96, 0x95, 0x94]
        });
    }

    internal bool SpawnPararoidScrap(Vector origin, Direction facing)
    {
        if (!projectileSlots.HasFree || Engine.Entities.Count >= Consts.MAX_ENTITIES)
            return false;
        PararoidS38Scrap shot = Engine.Entities.Create<PararoidS38Scrap>();
        if (!projectileSlots.TryAllocate(shot.Index, out var slot))
            throw new InvalidOperationException("The checked Pararoid projectile slot became unavailable.");
        shot.Origin = origin.RoundToFloor();
        shot.LaunchFacing = facing;
        shot.AssignSlot(slot);
        shot.Spawn();
        return true;
    }

    internal void SpawnPararoidGlass(Vector center)
    {
        // $01:C87A requests the seven $37 fragments before releasing $33/1E.
        // The later $01:F068 pass chooses the velocities of admitted pieces.
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool;
        ReadOnlySpan<byte> selectors = [0x34, 0x35, 0x35, 0x35, 0x36, 0x36, 0x36];
        foreach (byte selector in selectors)
        {
            if (!pool.HasFree || !Engine.Entities.TryCreate<PararoidS38Debris>(out var created)) break;
            var fragment = created.Target;
            if (!pool.TryAllocate(fragment.Index, out var slot))
                throw new InvalidOperationException("Small object allocation changed during Pararoid glass creation.");
            fragment.InitializeGlass(slot, center, selector);
            fragment.Spawn();
        }
    }

    internal bool SpawnPararoidDust(Vector origin)
    {
        var slots = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40);
        if (!slots.Pool.HasFree || !Engine.Entities.TryCreate<PararoidS38Dust>(out var created))
            return false;
        var dust = created.Target;
        if (!slots.TryReserveUntilDeath(dust, out var slot))
            throw new InvalidOperationException("Small object allocation changed during Pararoid dust creation.");
        // $04:9096 only advances the generator after reserving a slot.
        ReadOnlySpan<int> offsets = [-28, -21, -12, 0, 0, 12, 21, 28];
        int choice = Engine.RNG.NextValue() & 7;
        dust.Initialize(slot, origin.RoundToFloor() + (offsets[choice], 0), choice);
        dust.Spawn();
        return true;
    }

    internal bool SpawnPararoidDebris(Vector origin)
    {
        var small = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool;
        if (!small.HasFree || !Engine.Entities.TryCreate<PararoidS38Debris>(out var created))
            return false;
        var fragment = created.Target;
        if (!small.TryAllocate(fragment.Index, out var slot))
            throw new InvalidOperationException("Small object allocation changed during Pararoid debris creation.");
        // $06:C437 has eight records of velocity X/Y, origin X offset and render flags.
        int choice = Engine.RNG.NextValue() & 7;
        byte subtype = PararoidDebrisSubtypes[Engine.RNG.NextValue() & 7];
        fragment.Initialize(slot, origin.RoundToFloor() + (PararoidDebrisOffsets[choice], 0), subtype,
            PararoidDebrisHorizontal[choice], PararoidDebrisUpward[choice], choice < 4 ? Direction.RIGHT : Direction.LEFT);
        fragment.Spawn();
        return true;
    }

    internal bool SpawnAclandaProjectile(Aclanda owner, AclandaProjectileKind kind, Vector origin, Vector velocity)
    {
        if (!projectileSlots.HasFree)
            return false;
        AclandaProjectile shot = Engine.Entities.Create<AclandaProjectile>(new
        {
            Origin = new Vector(origin.X.Floor(), origin.Y.Floor()),
            Owner = owner,
            Kind = kind,
            FacingRight = owner.Direction == Direction.RIGHT,
            LaunchVelocity = velocity
        });
        if (projectileSlots.TryAllocate(shot.Index, out var slot))
        {
            shot.AssignNativeSlot(slot);
            shot.Spawn();
            return true;
        }
        return false;
    }

    internal bool SpawnSeaCanthllerProjectile(SeaCanthllerEncounter encounter, bool volley, int subtype, Vector origin, Vector velocity)
    {
        if (!projectileSlots.HasFree || Engine.Entities.Count >= Consts.MAX_ENTITIES)
            return false;
        var shot = Engine.Entities.Create<SeaCanthllerProjectile>().Target;
        if (!projectileSlots.TryAllocate(shot.Index, out var slot))
            throw new InvalidOperationException("Projectile allocation changed during Sea Canthller's attack.");
        // The launcher writes only whole pixels. Both pending projectiles
        // and initialized ones therefore expose the reused slot's fractions.
        shot.Origin = slot.ApplyFractions(origin);
        shot.Encounter = Engine.Entities.GetReferenceTo(encounter);
        shot.Volley = volley;
        shot.Subtype = subtype;
        // $03:9384 and $03:93F8 do not write either speed on allocation.
        // Both records still expose the old words during the pending visit.
        if (projectileSlots.UsesNativeSlots)
            shot.Velocity = new Vector(
                FixedSingle.FromSubpixels(unchecked((short) projectileSlots.ReadRetainedWord(shot.Index, 0x1A))),
                FixedSingle.FromSubpixels(-unchecked((short) projectileSlots.ReadRetainedWord(shot.Index, 0x1C))));
        // $03:DE08 keeps those words. Only the bubble copies the linked
        // body's velocity on setup at $01:D0C4.
        shot.LaunchVelocity = volley && projectileSlots.UsesNativeSlots ? shot.Velocity : velocity;
        shot.AssignNativeSlot(slot);
        shot.Spawn();
        return true;
    }

    internal void ReleaseSeaCanthllerProjectile(SeaCanthllerProjectile shot, Vector velocity)
    {
        if (!shot.Spawning && projectileSlots.TryGetOwnedSlot(shot.Index, out _))
        {
            projectileSlots.WriteRetainedWord(shot.Index, 0x1A, unchecked((ushort) (velocity.X.RawValue >> 8)));
            projectileSlots.WriteRetainedWord(shot.Index, 0x1C, unchecked((ushort) (-velocity.Y.RawValue >> 8)));
        }
        ReleaseProjectileSlot(shot);
    }

    internal void QueueScriverFragments(Vector origin, Direction direction)
    {
        pendingFragments.Add(new()
        {
            Origin = origin,
            Direction = direction,
            Subtypes = [8, 8, 8, 9, 10]
        });
    }

    internal void QueueGarakutaFragments(Vector origin, Direction direction, byte layer)
    {
        if (layer is < 1 or > 2)
            throw new ArgumentOutOfRangeException(nameof(layer));
        // $07:A617 decrements the index before allocation: part 1 precedes part 0.
        // The terminal third break skips this helper entirely ($07:A482).
        pendingFragments.Add(new()
        {
            Origin = origin.RoundToFloor(),
            Direction = direction,
            Subtypes = [(byte) (layer * 2 + 0x26), (byte) (layer * 2 + 0x25)]
        });
    }

    internal void QueueSlidameFragments(Vector origin, Direction direction, bool device, bool anchored = false)
    {
        // Reserve while both linked attachments still own their slots.
        // The later small-object pass can retire them before initialization.
        ReserveFragments(new()
        {
            Origin = origin.RoundToFloor(),
            Direction = direction,
            Subtypes = device ? [7] : anchored ? [6, 6, 6] : [6, 6, 6, 7, 7]
        });
    }

    internal void SpawnExplosion(Vector origin)
    {
        // $08:E0F0 queues before $00:DA97 tries the small-effect pool.
        bool nativePlayed = Engine.PlayCommonSound(XSharp.Engine.Players.CommonAudioAction.EnemyExplosion, XSharp.Engine.Content.OriginalGame.X2,
            "Enemy explosion", typeof(X2EnemyExplosion).FullName);
        SpawnExplosionEffect(Engine, origin, nativePlayed);
    }

    internal void SpawnSilentExplosion(Vector origin)
    {
        SpawnExplosionEffect(Engine, origin, soundHandled: true);
    }

    internal static void SpawnExplosionEffect(BaseEngine engine, Vector origin, bool soundHandled)
    {
        if (engine.Entities.Count >= Consts.MAX_ENTITIES)
            return;
        var small = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        if (!small.HasFree)
            return;
        X2EnemyExplosion effect = engine.Entities.Create<X2EnemyExplosion>(new
        {
            Origin = new Vector(origin.X.Floor(), origin.Y.Floor())
        });
        if (!small.TryAllocate(effect.Index, out var slot))
            throw new InvalidOperationException("Small object allocation changed during death explosion.");
        effect.AssignSlot(slot);
        effect.SetPreparedSound(soundHandled);
        effect.Spawn();
    }

    internal void QueueAclandaFragments(Vector origin, Direction direction, bool head)
    {
        if (head)
            origin += new Vector(direction == Direction.RIGHT ? -16 : 16, -29);
        pendingFragments.Add(new()
        {
            Origin = new Vector(origin.X.Floor(), origin.Y.Floor()),
            Direction = direction,
            Subtypes = head ? [22, 22, 22, 22, 23] : [24, 24, 25, 25, 26, 26, 27, 27, 28, 28]
        });
    }

    private X2IntroBikeSignal? introBike;
    internal void EnableIntroBike() => introBike ??= new();
    internal bool IntroBikeReleased => introBike?.Released == true;

    protected override void OnThink()
    {
        base.OnThink();
        if (ride == null && introBike != null && Engine.CurrentCheckpoint is not { Point: > 0 } &&
            Engine.Player is { Alive: true } player && introBike.Advance(player.Origin))
            Engine.PlayNativeSound(XSharp.Engine.Content.OriginalGame.X2, 0x29, "Vehicle Breakup", GetType().FullName);
        foreach (var request in pendingFragments)
            ReserveFragments(request);
        pendingFragments.Clear();
    }

    private static void ReserveFragments(FragmentRequest request)
    {
        var small = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool;
        foreach (byte subtype in request.Subtypes)
        {
            if (!small.HasFree || Engine.Entities.Count >= Consts.MAX_ENTITIES)
                break;
            X2EnemyDebris fragment = Engine.Entities.Create<X2EnemyDebris>(new
            {
                request.Origin,
                request.Direction,
                FragmentSubtype = subtype
            });
            if (!small.TryAllocate(fragment.Index, out var slot))
                throw new InvalidOperationException("Small object allocation changed during fragment creation.");
            fragment.AssignNativeSlot(slot);
            if (subtype is not (6 or 7))
                fragment.InitializeNative(subtype);
            fragment.Spawn();
        }
    }

    public void OnCameraUpdated()
    {
        if (SharesCameraScan(Engine)) return;
        var scroll = Engine.Camera.EventScroll;
        var bands = scanner.Step((ushort) scroll.X.Floor(), (ushort) scroll.Y.Floor());
        if (bands.Length == 0) return;
        var candidates = Engine.Entities.OfType<IX2PlacedEnemy>().Where(p => p.UsesNativeStreaming);
        foreach (var placement in XSharp.Engine.Levels.CameraEventScanner.InScanOrder(bands, candidates,
            static p => (p.PlacementX, p.PlacementY)))
        {
            var actor = placement.Actor;
            if (actor.Dead && !actor.Respawnable && !actor.KilledOnOffscreen)
                continue;
            if (actor.Alive || actor.Spawning)
                continue;
            // Match the shared camera scan. Test the authored side at the
            // original placement before consuming an enemy slot.
            actor.Origin = new Vector(placement.PlacementX, placement.PlacementY);
            if (actor.CanSpawnFromProximity() && AllocateEnemySlot(placement))
            {
                actor.Visible = true;
                actor.Spawn();
            }
        }
    }
}
