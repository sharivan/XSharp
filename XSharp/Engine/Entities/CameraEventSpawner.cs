using System.Linq;
using XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

/// <summary>Placements sharing the X1 item and terrain object pool.</summary>
public interface IX1StageObject { }

/// <summary>Camera-placed X3 controllers sharing the item records at $1518.</summary>
public interface IX3StageObject { }

/// <summary>Optional content controllers sharing the X1 type 2 event slots.</summary>
public interface IX1CameraEventController { }

/// <summary>Camera-placed effects reserve a small-effect record at admission.</summary>
public interface IX1CameraEffectPlacement
{
    bool TryReserveEffectSlot();
}

/// <summary>Optional X2 type-one content sharing the small effects pass.</summary>
public interface IX2CameraEffectPlacement { }

/// <summary>X2 family zero shares the item bank with scenery controllers.</summary>
public interface IX2CameraItemPlacement { }

/// <summary>Optional stage logic sharing the 16 X2 camera event records.</summary>
public interface IX2CameraControllerPlacement { }

/// <summary>A non-hostile placement whose camera record can occupy a transient enemy slot.</summary>
public interface ICameraEnemyMarker
{
    bool RequiresEnemySlot { get; }

    /// <summary>READY can defer a reservation until the first enemy pass.
    /// A script-spawned body has no transient camera record to wait for.</summary>
    bool HasPendingEnemySlot => false;
}

/// <summary>Stream proximity placements from the bands exposed by camera movement.</summary>
public sealed class CameraEventSpawner : Entity, ICameraUpdateObserver
{
    private CameraEventScanner scanner = new();

    // Broken terrain is no longer a live sprite. Keep its remaining controller
    // updates on the gameplay clock and in the existing snapshot dictionary.
    [NotStartupable]
    public Breakable[] PendingTerrain
    {
        get => GetConfigurationValue<Breakable[]>(nameof(PendingTerrain), []);
        private set => SetConfigurationValue(nameof(PendingTerrain), value);
    }

    // The regular actor pass at 00:D9D5 precedes the camera pass at 00:DA2D.
    // Advance existing timers before any new admission or break in this update.
    public override int ControllerPriority => -1;

    internal static void AdmitBrokenTerrain(Breakable block)
    {
        if (block.RestorationUpdates != 0 || block.SlotUpdates != 0) return;
        if (!block.UseX3CameraEventSlot)
        {
            block.RestoreBroken(1);
            return;
        }

        // 03:C837 allocates after the ordinary actor pass. 07:B9D8 runs next
        // update and initializes HP but not +36. DEC starts one update later.
        var pool = X3EnemySlots.Pool;
        if (!pool.TryAllocate(block.Index, out var slot)) return;
        block.CameraEventSlotAddress = slot.Address;
        block.Origin = slot.ApplyFractions(block.ProximitySpawnOrigin);
        int timer = pool.ReadRetainedByte(block.Index, 0x36);
        block.RestoreBroken(1);
        block.HoldTerrainSlot(1 + (timer == 0 ? 256 : timer));
    }

    internal static void TrackTerrain(Breakable block)
    {
        // The bounded X3 pool belongs to gameplay even when the sprite has
        // since moved into a menu. Only standalone effects use the local clock.
        var layout = block.SlotUpdates > 0 ? null : Engine.EntityLayout(block);
        var scanner = Engine.Entities.OfType<CameraEventSpawner>().First(e =>
            ReferenceEquals(Engine.EntityLayout(e), layout));
        if (!scanner.PendingTerrain.Contains(block))
            scanner.PendingTerrain = [.. scanner.PendingTerrain, block];
    }

    protected override void OnThink()
    {
        base.OnThink();
        static bool Pending(Breakable block) =>
            block is { Index: >= 0 } && (block.RestorationUpdates > 0 || block.SlotUpdates > 0);

        bool finished = false;
        foreach (var block in PendingTerrain)
        {
            if (Pending(block)) block.AdvanceBrokenTerrain();
            finished |= !Pending(block);
        }
        if (finished)
            PendingTerrain = PendingTerrain.Where(Pending).ToArray();
    }

    protected override bool ContactsEnabledByDefault => false;

    protected override Box GetHitbox()
    {
        return Box.EMPTY_BOX;
    }

    internal static void Ensure(BaseEngine engine)
    {
        if (engine.Entities.OfType<CameraEventSpawner>().Any(scanner => !engine.IsInterfaceEntity(scanner)))
            return;
        engine.Entities.Create<CameraEventSpawner>().Target.Spawn();
    }

    internal void RestartScan(System.Predicate<Entity> include = null)
    {
        scanner = new();
        // Restored views and short transfers populate the whole viewport.
        // Only the first ordinary camera update models the READY strips.
        Scan(include, scanner);
    }

    // X3 camera type 3 and 03:C837 both allocate from 02:D8A7.
    internal static SnesObjectPoolController X3EnemySlots =>
        SnesObjectPoolController.GetOrCreate(Engine, 0x0D18, 64, 15, Content.OriginalGame.X3);

    internal static bool TryReserveX3Enemy(Entity enemy)
    {
        if (!enemy.UseX3CameraEventSlot) return true;
        if (!X3EnemySlots.TryReserveUntilDeath(enemy, out var slot)) return false;
        enemy.CameraEventSlotAddress = slot.Address;
        enemy.Origin = slot.ApplyFractions(enemy.ProximitySpawnOrigin);
        return true;
    }

    /// <summary>Allocate a separate X3 enemy record as $02:D8A7 does for cargo
    /// and replacements. The caller sets the deployment and starts the actor.</summary>
    public static bool TryCreateX3Enemy<T>(Vector position, out T actor) where T : Enemies.Enemy, new()
    {
        actor = null;
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES) return false;
        var slots = Engine.UseOriginalObjectSlots ? X3EnemySlots : null;
        if (slots is { Pool.HasFree: false } || !Engine.Entities.TryCreate<T>(out var reference))
            return false;

        actor = reference.Target;
        actor.Origin = position.RoundToFloor();
        if (slots != null)
        {
            if (!slots.TryReserveUntilDeath(actor, out var slot))
                throw new System.InvalidOperationException("X3 enemy slot changed during allocation.");
            actor.CameraEventSlotAddress = slot.Address;
            actor.Origin = slot.ApplyFractions(position);
        }
        return true;
    }

    /// <summary>An X3 enemy that changes form in its own slot retains its
    /// camera allocation until the successor leaves play.</summary>
    public static void TransferX3EnemySlot(Entity source, Entity successor)
    {
        if (!source.UseX3CameraEventSlot || source.CameraEventSlotAddress == 0) return;
        X3EnemySlots.TransferUntilDeath(source, successor);
    }

    public void OnCameraUpdated() => Scan(null);

    public static SnesObjectPoolController X1EventSlots(BaseEngine engine)
        => engine.CurrentLevel == 0 ? IntroEventSlots(engine)
            : SnesObjectPoolController.GetOrCreate(engine, 0x1D08, 16, 16, Content.OriginalGame.X1);

    internal static SnesObjectPoolController IntroEventSlots(BaseEngine engine)
    {
        // $80:D39B visits sixteen controllers. The highway light is already
        // resident when the first moving column exposes a trigger.
        var events = SnesObjectPoolController.GetOrCreate(engine, 0x1D08, 16, 16, Content.OriginalGame.X1);
        if (events.Pool.IsVacant(0) && engine.Entities.OfType<Logical.HighwayLight>()
            .FirstOrDefault(e => e.Spawning && !e.MarkedToRemove && !engine.IsInterfaceEntity(e)) is { } light)
            light.ReserveController(events);
        return events;
    }

    // Forced blank fills the map one row at a time. Keep this scan
    // separate from the gameplay camera, which is still at the checkpoint.
    internal void ScanX3OpeningPalettes(int step)
    {
        var fill = new CameraEventScanner();
        if (step > 0)
        {
            var scroll = Engine.Camera.EventScroll;
            fill.Reset((ushort)scroll.X.Floor(), unchecked((ushort)(scroll.Y.Floor() - step)));
        }
        Scan(static e => e is Logical.PaletteAnimation, fill);
    }

    private void Scan(System.Predicate<Entity> include, CameraEventScanner view = null)
    {
        if (Engine.IsInterfaceEntity(this)) return;
        var scroll = Engine.Camera.EventScroll;
        bool preloadX2 = view == null && Engine.CurrentGame == Content.OriginalGame.X2 && Engine.UpdatePlayerPhysicsBeforeActors;
        var bands = (view ?? scanner).Step((ushort) scroll.X.Floor(), (ushort) scroll.Y.Floor(), preloadX2);
        if (bands.Length == 0)
            return;
        var candidates = Engine.Entities.Where(e => !e.Alive && !e.Spawning &&
            (e.SpawnOnCameraColumn && e.SpawnOnNear || e is ChillPenguin { CanReserveDoorSlot: true }) &&
            !Engine.IsInterfaceEntity(e) && (include == null || include(e)));
        foreach (var entity in CameraEventScanner.InScanOrder(bands, candidates, static e =>
        {
            var marker = e is ArmorCapsule body ? body.CameraActivationMarker : e.ProximitySpawnOrigin;
            return ((ushort) marker.X.Floor(), (ushort) marker.Y.Floor());
        }))
        {
            // Re-entering a column is the rearm condition. The touch-mode
            // cooldown would miss a quick reversal until the next crossing.
            if (entity is Items.Item { Collected: true } ||
                entity.Dead && !entity.Respawnable && !entity.KilledOnOffscreen)
                continue;
            // Placement, not the last moving/death position, identifies the original event.
            var position = entity.ProximitySpawnOrigin;
            entity.Origin = position;
            if (entity is ChillPenguin { CanReserveDoorSlot: true } penguin)
            {
                penguin.ReserveDoorSlot();
                continue;
            }
            if (!entity.CanReserveCameraEvent())
                continue;
            if (Engine.UseOriginalObjectSlots && Engine.CurrentGame == Content.OriginalGame.X1 &&
                entity is Triggers.CameraLockTrigger { X1RegionIndex: not null } or Triggers.ChangeDynamicPropertyTrigger
                    or Logical.BackgroundTransition or IX1CameraEventController
                    or Triggers.PlayerCrossingTrigger or Triggers.CheckpointTriggerOnce { Activation: not Triggers.CheckpointActivation.Touch })
            {
                // X1 type 2 uses the same 16 controllers for crossings,
                // locks and palette changes. Only the highway preloads a light.
                var events = X1EventSlots(Engine);
                if (!events.TryReserveUntilDeath(entity, out var slot)) continue;
                entity.CameraEventSlotAddress = slot.Address;
            }
            else if (Engine.UseOriginalObjectSlots && entity is Logical.PaletteAnimation { IsOstrichSand: true })
            {
                // $00:DC59 admits $32 after the trail's last dispatch. The
                // late spawn pass can claim the slot freed on this same tick.
                entity.CameraEventSlotAddress = 0;
            }
            else if (Engine.UseOriginalObjectSlots &&
                (Engine.CurrentGame == Content.OriginalGame.X2 &&
                    entity is Logical.PaletteAnimation or Logical.ItemTracerTarget or Logical.MagneticField or
                        X2Bg3ScrollSlot or IX2CameraEffectPlacement ||
                 Engine.CurrentGame == Content.OriginalGame.X3 && entity is Logical.PaletteAnimation))
            {
                // X2's timed scenery uses the event bank ($08:DE4A). Ordinary
                // palette programs share small-effect records with other actors.
                bool controller = Engine.CurrentGame == Content.OriginalGame.X2 &&
                    entity is Logical.PaletteAnimation { UseControllerSlot: true };
                var slots = controller
                    ? SnesObjectPoolController.GetOrCreate(Engine, 0x1D18, 16, 16, Engine.CurrentGame)
                    : SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40);
                if (!slots.TryReserveUntilDeath(entity, out var slot)) continue;
                entity.CameraEventSlotAddress = slot.Address;
                if (!controller)
                    entity.Origin = slot.ApplyFractions(position);
            }
            else if (entity is IX2CameraItemPlacement && Engine.UseOriginalObjectSlots &&
                     Engine.CurrentGame == Content.OriginalGame.X2)
            {
                var items = SnesObjectPoolController.GetOrCreate(Engine, 0x1518, 48, 16);
                if (!items.TryReserveUntilDeath(entity, out var slot)) continue;
                entity.CameraEventSlotAddress = slot.Address;
                entity.Origin = slot.ApplyFractions(position);
            }
            else if (entity is IX1CameraEffectPlacement effect)
            {
                if (!effect.TryReserveEffectSlot()) continue;
            }
            else if (entity is Logical.PaletteAnimation { UseControllerSlot: false } && entity.UseX1CameraEventSlot)
            {
                // X1 $80:DD5F -> $82:82D3. Event type 1 shares the effect
                // pool with debris. It must never hold a fortress gate shut.
                if (Engine.FindFreeX1SmallEffectSlot(31) is not int index) continue;
                Engine.RetainX1SmallEffectPosition(entity, index);
                entity.CameraEventSlotAddress = (ushort)(0x1928 + index * 32);
            }
            else if (entity is (Logical.ElectricDischarge or Logical.PowerPlantLight or
                Logical.PaletteAnimation { UseControllerSlot: true }) && Engine.UseOriginalObjectSlots &&
                Engine.CurrentGame == Content.OriginalGame.X1)
            {
                var events = SnesObjectPoolController.GetOrCreate(Engine, 0x1D08, 16, 16, Content.OriginalGame.X1);
                if (!events.TryReserveUntilDeath(entity, out var slot)) continue;
                entity.CameraEventSlotAddress = slot.Address;
            }
            else if (entity.UseX1CameraEventSlot)
            {
                // X1 replaces the integer coordinates of the first free
                // actor slot, retaining both subpixels from its owner.
                var pool = entity is IX1StageObject or Items.Item { X1PlacedAmmo: true }
                    ? SnesObjectPoolController.GetOrCreate(Engine, 0x1628, 48, 16)
                    : SnesObjectPoolController.GetOrCreate(Engine, 0x0E68, 64, 15);
                if (!pool.TryReserveUntilDeath(entity, out var slot))
                    continue;
                entity.CameraEventSlotAddress = slot.Address;
                entity.Origin = slot.ApplyFractions(position);
                // The speed pair survives reservation. The X1 heart and
                // sub-tank handlers clear it after setup ($81:E9E8/E51A).
                if (entity is Items.Item placed &&
                    (placed.X1PlacedAmmo || placed is Items.PlacedTankItem { NativeTiming: true }))
                    placed.Velocity = pool.RetainedVelocity(placed);
            }
            else if (entity is X2SinkingPlatform sinking)
            {
                if (!sinking.TryReserve(position)) continue;
            }
            else if (entity is X2VerticalDoor door)
            {
                if (!door.TryReserve(position)) continue;
            }
            else if (entity is X2CrabShutter shutter)
            {
                if (!shutter.TryReserve(position)) continue;
            }
            else if (entity is X2WaterDescent drain)
            {
                if (!drain.TryReserve(position)) continue;
            }
            else if (entity is Items.Item pickup && Engine.UseOriginalObjectSlots &&
                (pickup.X2PlacedHealth || pickup.X2PlacedTank || pickup.X2PlacedLife))
            {
                if (!pickup.TryReserveX2Health(position)) continue;
            }
            else if (entity is (Items.Item { X3PlacedPickup: true } or DopplerPad or IX3StageObject) &&
                SnesObjectPoolController.X3StageObjects(Engine) is { } objects)
            {
                if (!objects.TryReserveUntilDeath(entity, out var slot)) continue;
                entity.CameraEventSlotAddress = slot.Address;
                entity.Origin = slot.ApplyFractions(position);
            }
            else if (entity is (VerticalLift or ShaftLift or X3PropellerTransfer or X3GravityWellPlatform or X3RideArmorFloor or
                    VileLift or VileFloor or HUD.VileCountdown) &&
                !TryReserveX3Enemy(entity))
                continue;
            else if (entity is ArmorCapsule capsule && (!capsule.TryReserveX2CameraSlot() || !capsule.TryReserveX3CameraSlot()))
                continue;
            else if (Engine.UseOriginalObjectSlots && entity is (Enemies.Enemy or ICameraEnemyMarker { RequiresEnemySlot: true }) &&
                !Engine.Content.AdmitCameraEnemy(Engine, entity))
                continue;
            else if (entity is Enemies.Enemy enemy && !TryReserveX3Enemy(enemy))
                continue;
            else if (Engine.UseOriginalObjectSlots && Engine.CurrentGame is Content.OriginalGame.X2 or Content.OriginalGame.X3 &&
                    (entity is Logical.CameraGroup or Triggers.CameraLockTrigger or Triggers.ChangeDynamicPropertyTrigger
                        or Triggers.CheckpointTriggerOnce or Triggers.PlayerCrossingTrigger or Logical.BackgroundTransition ||
                        Engine.CurrentGame == Content.OriginalGame.X2 && entity is IX2CameraControllerPlacement ||
                        Engine.CurrentGame == Content.OriginalGame.X3 && entity is
                            (Logical.ScrollingOverlay { Snowfall: true, SpawnOnCameraColumn: true } or
                             Logical.X3BeetleSky or Logical.ForegroundBlend { UsesPlayerBand: true })))
            {
                // Type 2 uses a separate bank of 16 controllers in both games.
                var events = SnesObjectPoolController.GetOrCreate(Engine, 0x1D18, 16, 16, Engine.CurrentGame);
                if (!events.TryReserveUntilDeath(entity, out var slot)) continue;
                entity.CameraEventSlotAddress = slot.Address;
            }
            entity.Spawn();
        }
    }
}
