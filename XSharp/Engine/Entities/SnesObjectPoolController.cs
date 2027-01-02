using System;
using System.Linq;
using XSharp.Engine.Parity;
using XSharp.Engine.Content;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

/// <summary>Optional X2 content owns the eight enemy projectile slots at $1318.</summary>
public interface IX2ProjectileSlotSource
{
    bool HasFreeProjectileSlot { get; }
    bool ReserveProjectile(Sprite actor, out SnesObjectSlot slot);
}

/// <summary>Shares an optionally bounded original object pool between optional content modules without dependencies between them.</summary>
public sealed partial class SnesObjectPoolController : Entity
{
    // The same WRAM range can serve unrelated roles in different games.
    private OriginalGame? addressSpace;
    internal bool BelongsToGame(OriginalGame game) => addressSpace == null || addressSpace == game;
    public int StartAddress
    {
        get; set;
    }
    public int SlotSize
    {
        get; set;
    }
    public int Capacity
    {
        get; set;
    }
    public ContentObjectSlotPool Pool
    {
        get => field ??= new(StartAddress, SlotSize, Capacity, Engine.UseOriginalObjectSlots);
        private set;
    }
    protected override bool ContactsEnabledByDefault => false;

    protected override Box GetHitbox()
    {
        return Box.EMPTY_BOX;
    }

    public bool TryReserveUntilDeath(Entity actor, out SnesObjectSlot slot)
    {
        if (!Pool.TryAllocate(actor.Index, out slot))
            return false;
        ReadX1Record(actor);
        actor.DeathEvent += ReleaseSlot;
        return true;
    }

    // $00:DB02 chooses a record before the arm actor exists. Use this
    // controller's own index only during synchronous factory initialization.
    // Never predict the new entity's index or reserve a second record.
    internal T TryCreateX2ArmPart<T>(object initParams) where T : Weapons.BusterWeapon, new()
    {
        if (!Pool.UsesNativeSlots || Pool.TryGetOwnedSlot(Index, out _) || !Pool.TryAllocate(Index, out var slot))
            return null;
        bool transferred = false;
        try
        {
            if (!Engine.Entities.TryCreate<T>(out var created, initParams))
                return null;
            var part = created.Target;
            if (!Pool.TryTransferOwner(Index, part.Index))
            {
                // Never spawn or notify the player about an unowned actor.
                Engine.Entities.Remove(part);
                return null;
            }
            transferred = true;
            part.DeathEvent += ReleaseSlot;
            part.Origin = slot.ApplyFractions(part.Origin);
            return part;
        }
        finally
        {
            if (!transferred)
                Pool.ReleaseController(Index);
        }
    }

    internal Vector RetainedVelocity(Entity actor) => new(
        XSharp.Math.Fixed.FixedSingle.FromSubpixels((short)Pool.ReadRetainedWord(actor.Index, 26)),
        XSharp.Math.Fixed.FixedSingle.FromSubpixels(-(short)Pool.ReadRetainedWord(actor.Index, 28)));

    internal void ReserveAtUntilDeath(Entity actor, int index)
    {
        if (!Pool.TryAllocateAt(actor.Index, index, out var slot))
            throw new InvalidOperationException("Small-effect slot already occupied.");
        actor.Origin = slot.ApplyFractions(actor.Origin);
        if (Pool.UsesNativeSlots && StartAddress == 0x1928 && SlotSize == 32 && Capacity == 31 &&
            Engine.CurrentGame == OriginalGame.X1 && BelongsToGame(OriginalGame.X1))
        {
            RetainX1EffectFacing(actor);
            ReadX1Record(actor);
        }
        if (actor is Sprite sprite and IX1MovingPoolEffect)
        {
            // Until the small-effect dispatcher initializes this record,
            // even a pending birth exposes the previous controller's speeds.
            sprite.Velocity = RetainedVelocity(actor);
        }
        actor.DeathEvent += ReleaseSlot;
    }

    public bool TryRestoreUntilDeath(Entity actor, ushort address, ReadOnlySpan<byte> record)
    {
        if (!Pool.TryRestoreOwner(actor.Index, address, record))
            return false;
        actor.CameraEventSlotAddress = address;
        ReadX1Record(actor);
        actor.DeathEvent += ReleaseSlot;
        return true;
    }

    internal void TransferUntilDeath(Entity source, Entity successor)
    {
        if (successor.CameraEventSlotAddress != 0 || !Pool.TryGetOwnedSlot(source.Index, out var slot) ||
            source.CameraEventSlotAddress != slot.Address || !Pool.TryTransferOwner(source.Index, successor.Index))
            throw new InvalidOperationException("Cannot transfer an unowned slot or replace a live slot owner.");

        source.DeathEvent -= ReleaseSlot;
        source.CameraEventSlotAddress = 0;
        successor.CameraEventSlotAddress = slot.Address;
        successor.DeathEvent += ReleaseSlot;
    }

    private void ReleaseSlot(Entity actor)
    {
        if (addressSpace == OriginalGame.X3 && StartAddress == 0x0D18 && Pool.UsesNativeSlots &&
            actor is Objects.Breakable { GroupBroken: true, KilledOnOffscreen: false } block)
        {
            // 07:BA87 keeps the slot until the delayed foreground edit.
            actor.DeathEvent -= ReleaseSlot;
            block.HoldTerrainSlot(4);
            return;
        }
        ReleaseSlot(actor, actor.Origin);
    }

    internal void ReleaseSlot(Entity actor, Vector origin)
    {
        actor.DeathEvent -= ReleaseSlot;
        if (actor.CameraEventSlotAddress >= StartAddress && actor.CameraEventSlotAddress < StartAddress + SlotSize * Capacity)
            actor.CameraEventSlotAddress = 0;
        if (addressSpace == OriginalGame.X2 && StartAddress == 0x10D8 && actor is Weapons.BusterWeapon buster &&
            TryReleaseX2BusterSlot(buster))
            return;
        // $02:D928 and $02:D933 leave +$12 intact. Effect $07:F6C8
        // and projectile $07:FE67 initialize attributes without a queue.
        if (addressSpace == OriginalGame.X3 && StartAddress is 0x1818 or 0x1318 && Pool.UsesNativeSlots &&
            actor is Sprite { Alive: true, ReleasedQueue: byte queue } && Pool.TryGetOwnedSlot(actor.Index, out _))
            Pool.WriteRetainedByte(actor.Index, 0x12, queue);
        // $02:D917 leaves +$2F intact in the X3 enemy pool. The next
        // owner can read that byte before its first terrain contact.
        if (addressSpace == OriginalGame.X3 && StartAddress == 0x0D18 && Pool.UsesNativeSlots &&
            actor is Enemies.Enemy enemy && Pool.TryGetOwnedSlot(actor.Index, out _))
            Pool.WriteRetainedByte(actor.Index, 0x2F, (byte)(enemy.IgnoresTriadThunderField ? 1 : 0));
        // X1's stage objects and recovery items share $1628. The next
        // occupant can expose both old speeds until its launch update.
        bool stageMotion = StartAddress == 0x1628 && SlotSize == 48 && Engine.CurrentGame == OriginalGame.X1 &&
            actor is IX1StageObject or Items.Item { UseX1RecoveryMotion: true };
        if (Pool.UsesNativeSlots && actor is Sprite sprite &&
            (stageMotion || addressSpace == OriginalGame.X2 && StartAddress == 0x0CC8 ||
                StartAddress == 0x1928 && actor is IX1MovingPoolEffect ||
                addressSpace == null && StartAddress == 0x1518 && actor is Items.Item { X2StagePickup: true } ||
                addressSpace == OriginalGame.X3 && StartAddress == 0x1518 && actor is Items.Item { X3StagePickup: true }))
        {
            // The X2 stage allocator leaves vertical contact flags for
            // the next pickup's rising and falling terrain probes.
            if (actor is Items.Item { X2StagePickup: true } health)
            {
                byte flags = Pool.ReadRetainedByte(actor.Index, 0x2B);
                int contact = (health.X2HealthFloorContact ? 4 : 0) | (health.X2HealthCeilingContact ? 8 : 0);
                Pool.WriteRetainedByte(actor.Index, 0x2B, (byte)((flags & ~12) | contact));
            }
            if (addressSpace == OriginalGame.X3 && actor is Items.Item drop &&
                (drop.X3LaunchedRecovery || drop is Items.SubTankItem { X3PlacedTank: true }))
                Pool.WriteRetainedByte(actor.Index, 0x2B, drop.X3RecoveryContact);
            if (actor is IX1GravityPoolEffect effect)
                Pool.WriteRetainedByte(actor.Index, 0x1E, effect.StoredGravity);
            Pool.WriteRetainedWord(actor.Index, 26, unchecked((ushort)(sprite.Velocity.X.RawValue >> 8)));
            Pool.WriteRetainedWord(actor.Index, 28, unchecked((ushort)(-sprite.Velocity.Y.RawValue >> 8)));
        }
        if (Pool.UsesNativeSlots && Engine.CurrentGame == OriginalGame.X1 && BelongsToGame(OriginalGame.X1))
        {
            if (TryReleaseX1Region(actor))
                return;
            origin = RetainX1Record(actor, origin);
        }
        Pool.Release(actor.Index, origin);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
    }

    // $00:DB02 scans $10D8..$1317. Both X2 buster adapters and special
    // weapons must see the same owners, including imported WRAM occupants.
    public static SnesObjectPoolController X2PlayerWeapons(BaseEngine engine) =>
        engine.UseOriginalObjectSlots ? GetOrCreate(engine, 0x10D8, 64, 9, OriginalGame.X2) : null;

    // A collision query must not create an entity for an empty weapon pool.
    internal static SnesObjectPoolController FindX1PlayerWeapons(BaseEngine engine)
    {
        for (var e = engine.Entities.FirstEntity; e != null; e = e.next)
            if (e is SnesObjectPoolController { addressSpace: null,
                StartAddress: 0x1228, SlotSize: 64, Capacity: 8 } slots)
                return slots;
        return null;
    }

    internal static SnesObjectPoolController FindX2PlayerWeapons(BaseEngine engine) =>
        FindPlayerWeapons(engine, OriginalGame.X2);

    // $CEBA visits weapons before the lower-address $0B48 readers.
    // $CF00 visits late weapons after enemies, before the small-object pass.
    internal static int? X2WeaponSubmissionIndex(Weapons.Weapon shot, bool late = false) =>
        Engine.CurrentGame == OriginalGame.X2 && Engine.UseOriginalObjectSlots &&
        FindX2PlayerWeapons(Engine)?.Pool.TryGetOwnedSlot(shot.Index, out var slot) == true
            ? slot.Address - (late ? 0 : 0x1318) : null;

    internal static SnesObjectPoolController FindX3PlayerWeapons(BaseEngine engine) =>
        FindPlayerWeapons(engine, OriginalGame.X3);

    private static SnesObjectPoolController FindPlayerWeapons(BaseEngine engine, OriginalGame game)
    {
        for (var e = engine.Entities.FirstEntity; e != null; e = e.next)
            if (e is SnesObjectPoolController { StartAddress: 0x10D8, SlotSize: 64, Capacity: 9 } slots &&
                slots.addressSpace == game)
                return slots;
        return null;
    }

    // $02:D8DE scans eight X3 enemy projectiles, separately from the
    // player weapons at $10D8 and the identically addressed X2 pool.
    public static SnesObjectPoolController X3EnemyProjectiles(BaseEngine engine) =>
        engine.UseOriginalObjectSlots ? GetOrCreate(engine, 0x1318, 64, 8, OriginalGame.X3) : null;

    // Call after checking availability and creating the actor, before Spawn.
    // The launch routine writes only the integer part of each coordinate.
    public void ReserveX3Projectile<T>(T shot) where T : Sprite, IEnemyProjectile
    {
        if (addressSpace != OriginalGame.X3 || StartAddress != 0x1318 || !TryReserveUntilDeath(shot, out var slot))
            throw new InvalidOperationException("Expected a free X3 enemy projectile slot.");
        shot.CameraEventSlotAddress = slot.Address;
        shot.Origin = slot.ApplyFractions(shot.Origin);
    }

    // $00:DCC0 scans the fifteen body slots in ascending order. A
    // lower slot can have a newer entity and still claim the next
    // projectile before a higher slot. Preserve every other pass.
    internal static void OrderX3Bodies(Span<Entity> actors)
    {
        static int Address(Entity actor)
        {
            int slot = actor.CameraEventSlotAddress;
            return slot is >= 0x0D18 and < 0x10D8 && (slot - 0x0D18) % 64 == 0 &&
                actor.ControllerPriority == 0 ? slot : 0;
        }

        for (int i = 1; i < actors.Length; i++)
        {
            var actor = actors[i];
            int slot = Address(actor);
            if (slot == 0) continue;
            int insert = i;
            for (int j = i - 1; j >= 0; j--)
            {
                int previous = Address(actors[j]);
                if (previous == 0) continue;
                if (previous <= slot) break;
                actors[insert] = actors[j];
                insert = j;
            }
            actors[insert] = actor;
        }
    }

    public static int X3ProjectilePriority(ushort address) =>
        address is >= 0x1318 and < 0x1518 ? -100 + (address - 0x1318) / 64 : 0;

    // $02:D83F scans sixteen 48-byte stage objects before the effect pool.
    public static SnesObjectPoolController X3StageObjects(BaseEngine engine) =>
        engine.UseOriginalObjectSlots ? GetOrCreate(engine, 0x1518, 48, 16, OriginalGame.X3) : null;

    public static SnesObjectPoolController X2StageControllers(BaseEngine engine)
        => GetOrCreate(engine, 0x1D18, 16, 16, OriginalGame.X2);

    public static SnesObjectPoolController X3StageControllers(BaseEngine engine)
        => GetOrCreate(engine, 0x1D18, 16, 16, OriginalGame.X3);

    public static SnesObjectPoolController X2Vehicle(BaseEngine engine) =>
        engine.UseOriginalObjectSlots
            ? GetOrCreate(engine, 0x0CC8, 0x50, 1, OriginalGame.X2, leaveRoomForActor: true)
            : null;

    public static SnesObjectPoolController GetOrCreate(BaseEngine engine, int startAddress, int slotSize, int capacity)
        => GetOrCreate(engine, startAddress, slotSize, capacity, null);

    // The first effect in a pool needs an extra entity for the pool controller.
    // Existing pools may still allocate the last available engine entity.
    internal static bool TryGetEffectPool(BaseEngine engine, int startAddress, int slotSize, int capacity,
        out ContentObjectSlotPool pool)
    {
        pool = null;
        if (engine.Entities.Count >= Consts.MAX_ENTITIES)
            return false;
        if (!engine.UseOriginalObjectSlots)
            return true;
        pool = GetOrCreate(engine, startAddress, slotSize, capacity, null, leaveRoomForActor: true)?.Pool;
        return pool is { HasFree: true };
    }

    internal static SnesObjectPoolController GetOrCreate(BaseEngine engine, int startAddress, int slotSize,
        int capacity, OriginalGame? addressSpace) =>
        GetOrCreate(engine, startAddress, slotSize, capacity, addressSpace, leaveRoomForActor: false);

    private static SnesObjectPoolController GetOrCreate(BaseEngine engine, int startAddress, int slotSize,
        int capacity, OriginalGame? addressSpace, bool leaveRoomForActor)
    {
        ArgumentNullException.ThrowIfNull(engine);
        foreach (var candidate in engine.Entities.OfType<SnesObjectPoolController>())
        {
            if (candidate.addressSpace != addressSpace) continue;
            if (candidate.StartAddress == startAddress && candidate.SlotSize == slotSize && candidate.Capacity == capacity)
                return candidate;
            if (startAddress < candidate.StartAddress + candidate.SlotSize * candidate.Capacity && candidate.StartAddress < startAddress + slotSize * capacity)
                throw new InvalidOperationException("Native object pool ranges must not overlap.");
        }
        if (leaveRoomForActor && engine.Entities.Count >= Consts.MAX_ENTITIES - 1)
            return null;
        // Validate new pools before allocating an entity. Cached requests,
        // including each part of a volley, need no scratch pool.
        var validated = new ContentObjectSlotPool(startAddress, slotSize, capacity, engine.UseOriginalObjectSlots);
        SnesObjectPoolController controller = engine.Entities.Create<SnesObjectPoolController>(new
        {
            StartAddress = startAddress,
            SlotSize = slotSize,
            Capacity = capacity
        });
        controller.addressSpace = addressSpace;
        controller.Pool = validated;
        controller.Spawn();
        return controller;
    }

    /// <summary>Check a live X2 player weapon without creating a pool.
    /// X3 uses the same addresses in a separate address space.</summary>
    public static bool HasX2PlayerWeaponSlot(Weapons.Weapon shot) => X2PlayerWeaponOwner(shot) != null;

    private static SnesObjectPoolController X2PlayerWeaponOwner(Weapons.Weapon shot)
    {
        if (!Engine.UseOriginalObjectSlots || Engine.CurrentGame != OriginalGame.X2 ||
            Engine.Player == null || shot.Shooter != Engine.Player ||
            shot is not INativeWeaponAttack { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X2 })
            return null;
        var slots = FindX2PlayerWeapons(Engine);
        return slots != null && slots.Pool.TryGetOwnedSlot(shot.Index, out _) ? slots : null;
    }

    public static Vector? X2BusterSlotVelocity(Weapons.Weapon shot) => X2PlayerWeaponOwner(shot)?.RetainedVelocity(shot);

    // The optional native adapter releases explicitly. Core weapons use
    // DeathEvent. In both cases $00:DB67 leaves the two speed words intact.
    public static bool TryReleaseX2BusterSlot(Weapons.Weapon shot)
    {
        if (X2PlayerWeaponOwner(shot) is not { } slots)
            return false;
        if (!shot.Alive)
        {
            // A canceled reservation never ran gun placement or setup.
            slots.Pool.ReleaseController(shot.Index);
            return true;
        }
        slots.Pool.WriteRetainedWord(shot.Index, 0x1A, unchecked((ushort)(shot.Velocity.X.RawValue >> 8)));
        slots.Pool.WriteRetainedWord(shot.Index, 0x1C, unchecked((ushort)(-shot.Velocity.Y.RawValue >> 8)));
        slots.Pool.Release(shot.Index, shot.Origin);
        return true;
    }
}
