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
    private List<FragmentRequest> pendingScriverDeaths = [];
    public override int ControllerPriority => 199;
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false; CheckTouchingEntities = false;
        scanner = new();
        pendingScriverDeaths.Clear();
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
        foreach (var actor in Engine.Entities.OfType<Scriver>().Where(actor => actor.UseOriginalControl && actor.Respawnable))
        {
            if (actor.Alive || actor.Spawning || Engine.FrameCounter - actor.DeathFrame < actor.MinimumIntervalToRespawn && actor.Dead)
                continue;
            if (bands.Any(band => band.Contains(actor.PlacementX, actor.PlacementY)))
            {
                actor.Visible = true;
                actor.Spawn();
            }
        }
    }
}
