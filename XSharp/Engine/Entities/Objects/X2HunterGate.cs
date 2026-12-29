using System;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Games;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

/// <summary>Bubble Crab's type-one $36 raises the water reference and
/// moves X before it requests the type-three room. The other stages
/// place the larger actor directly.</summary>
public sealed class X2HunterGate : Entity, IX2CameraEffectPlacement, IPlayerControlSource, IMovieActorState
{
    private enum Phase { Waiting, Draining, Approach, Finished }
    private const int FirstLine = 0x2B0;
    private const int LastLine = 0x2E0;
    private static readonly X2CameraLimits Immediate = new(0, 0, 0, 0);
    private Phase phase;
    private bool seaCleared;
    private ushort line;
    private X2HunterApproach approach;
    private EntityReference<Player> owner;

    internal bool SeaCleared => seaCleared;
    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;
    public override int ControllerPriority => 200 + (CameraEventSlotAddress == 0 ? 0 : (CameraEventSlotAddress - 0x1818) / 32);
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    object IMovieActorState.DescribeMovieActor() => new
    {
        pool = "scene", dispatch = 0x36, phase = (int)phase * 2, seaCleared, line,
        approach = approach?.State.ToString(),
        ownedSlots = CameraEventSlotAddress == 0 ? null : new[] { CameraEventSlotAddress }
    };

    internal static void PlaceNative(BaseEngine engine, Vector point)
    {
        if (engine.CurrentGame != OriginalGame.X2 || engine.CurrentStage != 3 ||
            engine.GameManager?.Context is not CampaignContext ||
            engine.Content.GetDefaultActorType(OriginalGame.X2, 0x36) == null ||
            !X2HunterRoomData.TryRead(engine.CurrentStage, out _) || !X2HunterScene.Available) return;
        engine.Entities.Create<X2HunterGate>(new { Origin = point }).Target.Place();
    }

    // The earlier body can leave the stage long before this camera
    // placement activates. Preserve its signal on the dormant marker.
    public static void SignalSeaExit(BaseEngine engine)
    {
        if (engine.CurrentGame != OriginalGame.X2 || engine.CurrentStage != 3) return;
        foreach (var marker in engine.Entities.OfType<X2HunterGate>())
            if (!engine.IsInterfaceEntity(marker)) marker.seaCleared = true;
    }

    protected override bool RestorePropertyOnSpawn(string name) =>
        !(name == nameof(Origin) && CameraEventSlotAddress != 0) && base.RestorePropertyOnSpawn(name);

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        phase = Phase.Waiting;
        owner = null;
        line = 0;
        approach = null;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FreezingSprites || Engine.Paused || Engine.Camera == null) return;
        var player = Engine.Player;
        if (phase == Phase.Waiting)
        {
            var relative = PixelOrigin - Engine.Camera.LeftTop.RoundToFloor();
            if ((ushort)(relative.X.Floor() + 64) >= 384 || (ushort)(relative.Y.Floor() + 64) >= 352)
            {
                RetireForProximity();
                return;
            }
            if (!seaCleared) return;
            if (Engine.GameManager?.Context is not CampaignContext campaign ||
                !campaign.X2HunterRooms.AdmitsDoor(Engine.CurrentStage, campaign.ZeroParts))
            {
                RetireForProximity();
                return;
            }
            if (player is not { Alive: true, Dying: false, Shoryukening: false, PlayerSpawning: false, Teleporting: false } ||
                player.TakingDamage || player.Health <= 0 || (ushort)player.PixelOrigin.Y.Floor() >= FirstLine ||
                !X2HunterRoomData.TryRead(Engine.CurrentStage, out var room) || !player.TryLockSceneInput(this))
                return;
            if (!X2HunterScene.Apply(Engine, X2HunterScene.CrabEntrance))
            {
                player.ReleaseSceneInput(this);
                RetireForProximity();
                return;
            }
            owner = Engine.Entities.GetReferenceTo(player);
            line = FirstLine;
            player.WaterReference = line;
            phase = Phase.Draining;
            var bounds = new Box(room.Camera.X, room.Camera.Y, Consts.SCREEN_WIDTH, Consts.SCREEN_HEIGHT);
            if (NativeCameraBoundsController.FindX2(Engine)?.TrySetSceneBounds(bounds, out _) != true)
                Engine.SetCameraConstraints(bounds.Center, Array.Empty<Vector>(),
                    new CameraConstraintRequest(bounds.Left, bounds.Right, bounds.Top, bounds.Bottom, CameraConstraintEdges.All));
            return;
        }

        if (player != owner?.Target || player is not { Alive: true, Dying: false } || player.Health <= 0)
        {
            Release();
            return;
        }
        if (phase == Phase.Draining)
        {
            var control = NativeCameraBoundsController.FindX2(Engine);
            player.WaterReference = AdvanceLine(ref line, control?.RequestedBounds ?? Immediate,
                control?.EffectiveBounds ?? Immediate, out bool done);
            if (done)
            {
                phase = Phase.Approach;
                approach = new();
            }
        }
        else if (phase == Phase.Approach && approach.State == X2HunterApproach.Phase.Ready)
        {
            // $29:D3B5 releases control and attempts a single allocation.
            // Failure still retires this small actor.
            Release();
            Engine.Content.TryCreateEntity("logic_x2_hunter_room", Engine, PixelOrigin, out _);
        }
    }

    internal static int AdvanceLine(ref ushort line, X2CameraLimits requested, X2CameraLimits effective, out bool done)
    {
        line = unchecked((ushort)(line + 1));
        done = line >= LastLine && requested.MaxX == effective.MaxX && requested.MaxY == effective.MaxY;
        if (done) line = (ushort)(0x1000 | (line & 255));
        return line;
    }

    public bool ControlsPlayer(Player player) =>
        phase is Phase.Draining or Phase.Approach && player == owner?.Target;

    public PlayerControlFrame AdvancePlayerControl(Player player)
    {
        // $08:A734 keeps the current motion state while the water changes.
        if (phase == Phase.Draining)
            return new(player.Velocity, default, player.State, AnimationStart: -1);
        var frame = approach.Advance(player.Origin.X.Floor(), Engine.Camera.Left.Floor(), player.Velocity, player.HasFloorContact);
        if (approach.State is X2HunterApproach.Phase.Walk or X2HunterApproach.Phase.Ready)
            player.Direction = approach.FacingRight ? Direction.RIGHT : Direction.LEFT;
        return frame;
    }

    private void Release()
    {
        owner?.Target?.ReleaseSceneInput(this);
        phase = Phase.Finished;
        Unplace();
        Kill();
    }

    protected override void OnDeath()
    {
        owner?.Target?.ReleaseSceneInput(this);
        base.OnDeath();
    }
}
