using XSharp.Engine.Entities;
using XSharp.Engine;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Enemies.X2;

/// <summary>Optional X2 content owns its event streaming, independently of player physics and devices.</summary>
public sealed class X2ActorDispatcher : Entity, ICameraUpdateObserver
{
    [Serializable]
    private sealed class FragmentRequest
    {
        internal Vector Origin;
        internal Direction Direction;
    }

    private X2EventScanner scanner = new();
    private X2EnemySlotPool enemySlots = new();
    private X2EnemySlotPool projectileSlots = new(0x1318, 8);
    private byte initialLogicCounter;
    private long initialLogicFrame;
    private List<FragmentRequest> pendingScriverDeaths = [];
    public override int ControllerPriority => 199;
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false; CheckTouchingEntities = false;
        scanner = new();
        enemySlots = new();
        projectileSlots = new(0x1318, 8);
        initialLogicCounter = 0; initialLogicFrame = Engine.FrameCounter;
        pendingScriverDeaths.Clear();
    }

    /// <summary>One-time source-state import for paired replay; no subsequent frame corrections are accepted.</summary>
    public void ImportInitialEnemyPool(ReadOnlySpan<byte> lowWram)
    {
        enemySlots.ImportInitialState(lowWram); projectileSlots.ImportInitialState(lowWram);
        initialLogicCounter = lowWram[0x9CC]; initialLogicFrame = Engine.FrameCounter;
    }
    internal byte CurrentLogicCounter => unchecked((byte)(initialLogicCounter + Engine.FrameCounter - initialLogicFrame));

    internal bool AllocateEnemySlot(IX2PlacedEnemy actor)
    {
        if (!enemySlots.TryAllocate(actor.Actor.Index, out var slot)) return false;
        actor.AssignNativeSlot(slot); return true;
    }

    internal void ReleaseEnemySlot(Sprite actor) => enemySlots.Release(actor.Index, actor.Origin);
    internal bool HasFreeEnemySlot => enemySlots.HasFree;
    internal void ReleaseProjectileSlot(Sprite actor) => projectileSlots.Release(actor.Index, actor.Origin);

    internal void SpawnAclandaProjectile(Aclanda owner, byte subtype, Vector origin, Vector velocity)
    {
        if (!projectileSlots.HasFree) return;
        AclandaProjectile shot = Engine.Entities.Create<AclandaProjectile>(new
        {
            Origin = new Vector(origin.X.Floor(), origin.Y.Floor()), Owner = owner, Subtype = subtype,
            FacingRight = owner.Direction == Direction.RIGHT, LaunchVelocity = velocity
        });
        if (projectileSlots.TryAllocate(shot.Index, out var slot))
        {
            shot.AssignNativeSlot(slot); shot.Spawn();
        }
    }

    internal void QueueScriverFragments(Vector origin, Direction direction)
    {
        pendingScriverDeaths.Add(new() { Origin = origin, Direction = direction });
    }

    protected override void OnThink()
    {
        base.OnThink();
        foreach (var request in pendingScriverDeaths)
            foreach (byte subtype in new byte[] { 8, 8, 8, 9, 10 })
            {
                // Other small-object classes still need to share the native
                // 40-slot capacity and retained slot bytes with these fragments.
                if (Engine.Entities.OfType<X2ScriverDebris>().Count(fragment => fragment.Alive || fragment.Spawning) >= 40)
                    break;
                X2ScriverDebris fragment = Engine.Entities.Create<X2ScriverDebris>(new
                {
                    request.Origin, request.Direction
                });
                fragment.InitializeNative(subtype);
                fragment.Spawn();
            }
        pendingScriverDeaths.Clear();
    }

    public void OnCameraUpdated()
    {
        var bands = scanner.Step((ushort)Engine.Camera.Left.Floor(), (ushort)Engine.Camera.Top.Floor());
        foreach (var placement in Engine.Entities.OfType<IX2PlacedEnemy>().Where(placement => placement.UsesNativeStreaming))
        {
            var actor = placement.Actor;
            if (!actor.Respawnable) continue;
            if (actor.Alive || actor.Spawning || Engine.FrameCounter - actor.DeathFrame < actor.MinimumIntervalToRespawn && actor.Dead)
                continue;
            if (bands.Any(band => band.Contains(placement.PlacementX, placement.PlacementY)) && AllocateEnemySlot(placement))
            {
                actor.Visible = true;
                actor.Spawn();
            }
        }
    }
}
