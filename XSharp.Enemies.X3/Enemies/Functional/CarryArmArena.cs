using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Serialized state owned by the stage 01 placement. The engine owns the camera and player.</summary>
[XSharp.Serialization.Serializable]
public sealed class CarryArmArena
{
    internal EntityReference<Player>? Player;
    internal EntityReference<CarryArmPayload>? First, Second;
    internal EntityReference<MetaCapsule>? Capsule;
    internal EntityReference<CarryArmLink>? Link;
    internal List<EntityReference<CarryArmTransport>> Transports = [];
    internal Box PriorBounds, CurrentBounds;
    internal bool OwnsBounds, Scripted, OwnsLayers;
    internal SpriteLayerMode PriorPlayerLayer;
    internal EntityReference<Sprite>? Vehicle;
    internal int PriorVehicleLayer;
    internal Keys Movement;
}

public sealed partial class CarryArm
{
    public CarryArmArena? Arena
    {
        get => GetConfigurationValue<CarryArmArena?>(nameof(Arena), null);
        private set => SetConfigurationValue(nameof(Arena), value);
    }

    public void ReadPhysicalInput(Player player, Keys physical) { }

    public PlayerInputOverlay GetInputOverlay(Player player) =>
        !MarkedToRemove && Arena is { Scripted: true } arena && ReferenceEquals(arena.Player?.Target, player)
            ? new(arena.Movement, Keys.NONE, ReplaceInput: true)
            : default;

    private static bool Active(Entity? entity) =>
        entity is { MarkedToRemove: false } && (entity.Alive || entity.Spawning);

    private bool SampleArena(CarryArmArena arena, CarryArmEncounter encounter)
    {
        var player = Engine.Player;
        if (player is not { Alive: true, MarkedToRemove: false, Dying: false } ||
            arena.Player is not null && !ReferenceEquals(arena.Player.Target, player))
        {
            if (arena.Player is not null)
                Kill();
            return false;
        }
        if (arena.Scripted)
        {
            // A directional overlay goes neutral when the player crosses the
            // requested pixel. It cannot leave a stale WalkTo or input lock.
            var rider = player.MountedVehicle;
            int x = (rider ?? player).Origin.X.Floor();
            if (arena.Movement == Keys.LEFT && x <= CarryArmEncounter.PlayerTargetX ||
                arena.Movement == Keys.RIGHT && x >= CarryArmEncounter.PlayerTargetX)
                arena.Movement = Keys.NONE;
            if (player.InputLocked || arena.Movement != Keys.NONE && player.ResourcesCreated && rider == null &&
                (arena.Movement == Keys.LEFT ? player.BlockedLeft : player.BlockedRight))
                arena.Movement = Keys.NONE;
        }

        encounter.PlayerReady = arena.Scripted && arena.Movement == Keys.NONE;
        encounter.TransitionBusy = Engine.FadingControl?.Fading == true;
        if (encounter.Phase == CarryArmPhase.Deployed)
        {
            encounter.FirstPayloadActive = Active(arena.First?.Target);
            encounter.SecondPayloadActive = Active(arena.Second?.Target);
            encounter.CapsuleActive = Active(arena.Capsule?.Target);
            // $07:B417 checks the projectile slots, not enemy event $0A.
            encounter.ExitProjectileActive = encounter.TimeLeft == 0 &&
                Engine.Entities.OfType<INativeProjectileContact>().Any(shot =>
                    shot.ProjectileGame == OriginalGame.X3 && shot.NativeProjectileId == 0x0A &&
                    shot is Entity entity && Active(entity));
        }
        return true;
    }

    private void DirectPlayer(CarryArmArena arena)
    {
        var player = Engine.Player;
        arena.Scripted = true;
        int x = (player.MountedVehicle ?? player).Origin.X.Floor();
        arena.Movement = x < CarryArmEncounter.PlayerTargetX ? Keys.RIGHT :
            x > CarryArmEncounter.PlayerTargetX ? Keys.LEFT : Keys.NONE;
    }

    private void DispatchArena(CarryArmArena arena, CarryArmEncounter encounter)
    {
        switch (encounter.Request)
        {
            case CarryArmRequest.LockArena:
                arena.Player = Engine.Entities.GetReferenceTo(Engine.Player);
                arena.PriorBounds = Engine.CameraConstraintsBox;
                arena.CurrentBounds = new Box(0x1400, 0x500, Engine.Camera.Width, Engine.Camera.Height);
                Engine.CameraConstraintsBox = arena.CurrentBounds;
                arena.OwnsBounds = true;
                if (Engine.Camera.FocusOn == null && Engine.Camera.Left.Floor() < 0x1400)
                    Engine.Camera.MoveToLeftTop(arena.CurrentBounds.LeftTop);
                DirectPlayer(arena);
                break;
            case CarryArmRequest.ProtectPlayer:
                // $07:B10B saves +$A2 and the ride's priority bits separately.
                // Keep the source setting so later checkpoint overrides still work.
                var player = Engine.Player;
                arena.PriorPlayerLayer = player.SceneLayer;
                player.SetSceneLayer(SpriteLayerMode.AboveHighTiles);
                if (player.MountedVehicle is { } vehicle)
                {
                    arena.Vehicle = Engine.Entities.GetReferenceTo(vehicle);
                    arena.PriorVehicleLayer = vehicle.Layer;
                    vehicle.Layer = 1;
                }
                arena.OwnsLayers = true;
                break;
            case CarryArmRequest.RestorePlayer:
                RestoreLayers(arena);
                break;
            case CarryArmRequest.ReleasePlayer:
                arena.Scripted = false;
                break;
            case CarryArmRequest.SpawnCarrier:
                SpawnCarrier(arena, encounter.FirstPayloadActive);
                break;
            case CarryArmRequest.SpawnCapsule:
                if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 8 ||
                    !Engine.Entities.TryCreate<MetaCapsule>(out var capsule))
                    return;
                capsule.Target.Origin = CarryArmEncounter.CapsuleOrigin;
                capsule.Target.SingleUse = true;
                capsule.Target.CeilingMounted = true;
                arena.Capsule = capsule;
                capsule.Target.Spawn();
                break;
            case CarryArmRequest.RecenterPlayer:
                DirectPlayer(arena);
                break;
            case CarryArmRequest.UnlockArena:
                // $1E6E/$1E70 describe camera-left limits. The engine stores
                // world edges, so include the viewport in the right edge.
                if (arena.OwnsBounds && Engine.CameraConstraintsBox == arena.CurrentBounds)
                {
                    arena.CurrentBounds = new Box(0x0C00, 0x500, 0x1600 - 0x0C00 + Engine.Camera.Width,
                        Engine.Camera.Height);
                    Engine.CameraConstraintsBox = arena.CurrentBounds;
                }
                break;
            case CarryArmRequest.Finish:
                if (arena.OwnsBounds && Engine.CameraConstraintsBox == arena.CurrentBounds)
                    Engine.CameraConstraintsBox = new Box(arena.CurrentBounds.Left, arena.PriorBounds.Top,
                        arena.CurrentBounds.Width, arena.PriorBounds.Height);
                arena.OwnsBounds = false;
                encounter.Disabled = true;
                break;
        }
    }

    private void SpawnCarrier(CarryArmArena arena, bool secondBay)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 8 ||
            !CameraEventSpawner.TryCreateX3Enemy<CarryArmTransport>(Origin, out var head))
            return;

        // $07:9FA4 chooses X before allocating the claw and projectile.
        // Exhausting either pool must not give that random draw back.
        int x = Engine.Camera.Left.Floor() + (Engine.RNG.NextValue() & 255);
        var start = new Vector(x, Engine.Camera.Top.Floor() - 96);
        head.Origin += start - head.Origin.RoundToFloor();
        var pool = SnesObjectPoolController.X3EnemyProjectiles(Engine);
        CarryArmRotor? rotor = null;
        if (!CameraEventSpawner.TryCreateX3Enemy<CarryArmTransport>(start + (0, 24), out var claw) ||
            pool is { Pool.HasFree: false } ||
            (rotor = Engine.CreateX3SmallEffect<CarryArmRotor>(start)) == null ||
            !Engine.Entities.TryCreate<CarryArmPayload>(out var payload))
        {
            // Kill releases a reserved slot only after the spawn request.
            head.Spawn();
            head.Kill();
            claw?.Spawn();
            claw?.Kill();
            rotor?.Spawn();
            rotor?.Kill();
            return;
        }

        var cargo = payload.Target;
        head.Rotor = Engine.Entities.GetReferenceTo(rotor);
        head.Owner = claw.Owner = cargo.Owner = Engine.Entities.GetReferenceTo(this);
        head.SecondBay = cargo.SecondBay = secondBay;
        head.Claw = Engine.Entities.GetReferenceTo(claw);
        head.Cargo = claw.Cargo = payload;
        claw.Head = rotor.Owner = cargo.Transport = Engine.Entities.GetReferenceTo(head);
        cargo.Origin = start + (0, 24 + 42);
        pool?.ReserveX3Projectile(cargo);
        if (secondBay) arena.Second = payload;
        else arena.First = payload;
        arena.Transports.RemoveAll(t => !Active(t.Target));
        arena.Transports.Add(claw.Head);
        head.Spawn();
        claw.Spawn();
        rotor.Spawn();
        cargo.Spawn();
    }

    private static void RestoreLayers(CarryArmArena arena)
    {
        // $07:B212 restores the values when the arm starts rising. The player
        // regains movement much earlier, while the screen is still lowered.
        if (!arena.OwnsLayers) return;
        if (arena.Player?.Target is { Alive: true } player)
            player.SetSceneLayer(arena.PriorPlayerLayer);
        if (arena.Vehicle?.Target is { Alive: true } vehicle)
            vehicle.Layer = arena.PriorVehicleLayer;
        arena.Vehicle = null;
        arena.OwnsLayers = false;
    }

    protected override void OnDeath()
    {
        if (Arena is { } arena)
        {
            arena.Scripted = false;
            if (arena.OwnsBounds && Engine.CameraConstraintsBox == arena.CurrentBounds)
                Engine.CameraConstraintsBox = arena.PriorBounds;
            arena.OwnsBounds = false;
            RestoreLayers(arena);
            arena.Player = null;
            arena.First?.Target?.Kill();
            arena.Second?.Target?.Kill();
            arena.Link?.Target?.Kill();
            arena.Link = null;
            foreach (var head in arena.Transports) head.Target?.Kill();
            arena.Transports.Clear();
            arena.Capsule?.Target?.Kill();
            arena.First = arena.Second = null;
            arena.Capsule = null;
        }
        base.OnDeath();
    }
}
