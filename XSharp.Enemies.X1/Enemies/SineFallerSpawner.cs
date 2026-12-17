using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>X1 81:FC47. Count only frames spent inside the placement's activation square.</summary>
[Entity("logic_sine_faller_spawner")]
public sealed class SineFallerSpawner : Entity
{
    private int remaining;

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<SineFaller>();
        Engine.PrecacheEntityAssets<SnesObjectPoolController>();
    }

    protected override Box GetHitbox() => new Box(-1, -1, 2, 2);

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = false;
        KillOnOffscreen = true;
        remaining = 1;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Player is { Alive: true } player)
            Advance(player.Origin, Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
    }

    internal void Advance(Vector player, int left, int top)
    {
        if (System.Math.Abs(Origin.X.Floor() - player.X.Floor()) >= 128 ||
            System.Math.Abs(Origin.Y.Floor() - player.Y.Floor()) >= 128 || --remaining != 0)
            return;

        // The native event reloads its timer even if no enemy slot was free.
        remaining = 420;
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES)
            return;
        var slots = Engine.UseOriginalObjectSlots
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x0E68, 64, 15) : null;
        if (slots is { Pool.HasFree: false } || Engine.Entities.Count >= Consts.MAX_ENTITIES)
            return;

        SineFaller enemy = Engine.Entities.Create<SineFaller>(new { Origin = new Vector(left + 144, top) });
        if (slots != null)
        {
            if (!slots.TryReserveUntilDeath(enemy, out var slot))
            {
                enemy.Kill();
                return;
            }
            enemy.Origin = slot.ApplyFractions(enemy.Origin);
        }
        enemy.EmitterOrigin = Origin;
        enemy.Spawn();
    }
}
