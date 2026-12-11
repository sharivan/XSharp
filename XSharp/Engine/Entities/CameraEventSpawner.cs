using System.Linq;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

/// <summary>Opt-in column streaming for reviewed placements. Ordinary authored proximity stays camera-area based.</summary>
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

    public void OnCameraUpdated()
    {
        var bands = scanner.Step((ushort) Engine.Camera.Left.Floor(), (ushort) Engine.Camera.Top.Floor());
        foreach (var entity in Engine.Entities.Where(e => e.SpawnOnCameraColumn && e.SpawnOnNear && !e.Alive && !e.Spawning).ToArray())
        {
            if (entity.Dead && !entity.Respawnable && !entity.KilledOnOffscreen)
                continue;
            // Placement, not the last moving/death position, identifies the original event.
            var position = entity.ProximitySpawnOrigin;
            if (!bands.Any(b => b.Contains((ushort) position.X.Floor(), (ushort) position.Y.Floor())))
                continue;
            entity.Origin = position;
            if (!entity.CanSpawnFromProximity())
                continue;
            // X1's camera events overwrite the integer coordinates of the
            // first free enemy slot, leaving both subpixels from its owner.
            if (entity.UseX1CameraEventSlot)
            {
                var enemies = SnesObjectPoolController.GetOrCreate(Engine, 0x0E68, 64, 15);
                if (!enemies.TryReserveUntilDeath(entity, out var slot))
                    continue;
                entity.Origin = slot.ApplyFractions(position);
            }
            entity.Spawn();
        }
    }
}
