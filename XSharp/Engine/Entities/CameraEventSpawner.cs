using System.Linq;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

/// <summary>Placements sharing the X1 item and terrain object pool.</summary>
public interface IX1StageObject { }

/// <summary>Stream proximity placements from the bands exposed by camera movement.</summary>
public sealed class CameraEventSpawner : Entity, ICameraUpdateObserver
{
    private CameraEventScanner scanner = new();

    protected override Box GetHitbox()
    {
        return Box.EMPTY_BOX;
    }

    internal static void Ensure(BaseEngine engine)
    {
        if (engine.Entities.OfType<CameraEventSpawner>().Any())
            return;
        engine.Entities.Create<CameraEventSpawner>().Target.Spawn();
    }

    internal void RestartScan(System.Predicate<Entity> include = null)
    {
        scanner = new();
        Scan(include);
    }

    // X3 camera type 3 and 03:C837 both allocate from 02:D8A7.
    internal static bool TryReserveX3Enemy(Enemies.Enemy enemy)
    {
        if (!enemy.UseX3CameraEventSlot) return true;
        var slots = SnesObjectPoolController.GetOrCreate(Engine, 0x0D18, 64, 15, Content.OriginalGame.X3);
        if (!slots.TryReserveUntilDeath(enemy, out var slot)) return false;
        enemy.CameraEventSlotAddress = slot.Address;
        enemy.Origin = slot.ApplyFractions(enemy.ProximitySpawnOrigin);
        return true;
    }

    public void OnCameraUpdated() => Scan(null);

    private void Scan(System.Predicate<Entity> include)
    {
        var bands = scanner.Step((ushort) Engine.Camera.Left.Floor(), (ushort) Engine.Camera.Top.Floor());
        if (bands.Length == 0)
            return;
        var candidates = Engine.Entities.Where(e => e.SpawnOnCameraColumn && e.SpawnOnNear && !e.Alive && !e.Spawning && (include == null || include(e)));
        foreach (var entity in CameraEventScanner.InScanOrder(bands, candidates, static e =>
            ((ushort) e.ProximitySpawnOrigin.X.Floor(), (ushort) e.ProximitySpawnOrigin.Y.Floor())))
        {
            // Re-entering a column is the rearm condition. The touch-mode
            // cooldown would miss a quick reversal until the next crossing.
            if (entity is Items.Item { Collected: true } ||
                entity.Dead && !entity.Respawnable && !entity.KilledOnOffscreen)
                continue;
            // Placement, not the last moving/death position, identifies the original event.
            var position = entity.ProximitySpawnOrigin;
            entity.Origin = position;
            if (!entity.CanSpawnFromProximity())
                continue;
            // X1's camera events overwrite the integer coordinates of the
            // first free enemy slot, leaving both subpixels from its owner.
            if (entity.UseX1CameraEventSlot)
            {
                var pool = entity is IX1StageObject
                    ? SnesObjectPoolController.GetOrCreate(Engine, 0x1628, 48, 16)
                    : SnesObjectPoolController.GetOrCreate(Engine, 0x0E68, 64, 15);
                if (!pool.TryReserveUntilDeath(entity, out var slot))
                    continue;
                entity.CameraEventSlotAddress = slot.Address;
                entity.Origin = slot.ApplyFractions(position);
            }
            else if (entity is Enemies.Enemy enemy && (Engine.UseOriginalObjectSlots && !Engine.Content.AdmitCameraEnemy(Engine, enemy)
                || !TryReserveX3Enemy(enemy)))
                continue;
            else if (Engine.UseOriginalObjectSlots && Engine.CurrentGame == Content.OriginalGame.X3 &&
                    entity is Logical.CameraGroup or Triggers.CameraLockTrigger or Triggers.ChangeDynamicPropertyTrigger
                        or Triggers.CheckpointTriggerOnce or Triggers.PlayerCrossingTrigger)
            {
                // Type 2 controllers have a separate bank of 16 small slots.
                var events = SnesObjectPoolController.GetOrCreate(Engine, 0x1D18, 16, 16, Content.OriginalGame.X3);
                if (!events.TryReserveUntilDeath(entity, out var slot)) continue;
                entity.CameraEventSlotAddress = slot.Address;
            }
            entity.Spawn();
        }
    }
}
