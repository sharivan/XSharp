using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X1;

// Type 2 event $20. Admission is independent of door traversal and of the boss spawn column.
public sealed class EagleRoom : LogicalEntity
{
    internal StormEagleRoomControl Control { get; private set; }

    [Precache]
    internal static void Precache() => Engine.PrecacheEntityAssets<Eagle>();

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckTouchingEntities = false;
        Control = new();
        Control.Initialize(Origin.X.Floor(), Engine.CurrentStage == 10);
    }

    internal static void SetBounds(Vector origin, int left, int lastLeft, int? top = null)
    {
        var camera = Engine.Camera;
        var edges = top.HasValue ? CameraConstraintEdges.All : CameraConstraintEdges.Left | CameraConstraintEdges.Right;
        Engine.SetCameraConstraints(origin, Array.Empty<Vector>(),
            new CameraConstraintRequest(left, lastLeft + camera.Width, top ?? 0, (top ?? 0) + camera.Height, edges));
    }

    protected override void OnThink()
    {
        base.OnThink();
        var player = Engine.Player;
        if (!Enabled || player is not { Alive: true, Dying: false } || player.Spawning) return;
        int left = Engine.Camera.LeftTop.X.Floor();
        int x = player.Origin.X.Floor();
        var pool = left == Control.RequestedLeft && (Control.Phase == StormEagleRoomPhase.Aligning || x > Control.EntranceX)
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x0E68, 64, 15) : null;
        var request = Control.Advance(x, left, pool?.Pool.HasFree == true);
        if ((request & StormEagleRoomEvent.Retire) != 0)
        {
            Kill();
            return;
        }
        if ((request & StormEagleRoomEvent.HoldPlayer) != 0)
        {
            if (!Control.Refight && Engine.GameManager?.Context is CampaignContext campaign &&
                (campaign.DefeatedMavericks.TryGetValue(OriginalGame.X1, out var stages) && stages.Contains(5) ||
                 Engine.HasNativeStageExitWeapon(OriginalGame.X1, 5)))
            {
                Kill();
                return;
            }
            player.InputLocked = player.Invincible = true;
            player.StopMoving();
            SetBounds(Origin, Control.RequestedLeft, Control.RequestedLeft, Control.RequestedTop);
        }
        if ((request & StormEagleRoomEvent.SpawnBoss) == 0) return;
        if (Engine.Entities.TryCreate<Eagle>(out var reference))
        {
            var actor = reference.Target;
            if (!pool.TryReserveUntilDeath(actor, out var slot))
                throw new InvalidOperationException("Lost Storm Eagle enemy slot.");
            actor.Origin = slot.ApplyFractions(Origin);
            actor.Spawn();
        }
        else player.InputLocked = player.Invincible = false;
        Kill();
    }
}
