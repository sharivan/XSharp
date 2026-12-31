using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

/// <summary>Stage 03's scripted Sea Canthller encounter. The type 2A parts provide its sprite and targets.</summary>
public sealed class SeaCanthller : ContentEnemy
{
    public static EnemyDefinition Data
    {
        get;
    } = new(typeof(SeaCanthller),
        new(EnemyMotion.Fly, EnemyAttack.None, EnemyDefense.Normal, Health: 6, Damage: 0,
            Speed: 1, Range: 192, Period: 1, Active: 1, JumpSpeed: 0, ShotSpeed: 1),
        nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public override int ControllerAge => ActiveEncounter?.Age ?? base.ControllerAge;
    public override bool OwnsWeaponCollisionPass => true;

    // $06:CB2C. The body has a separate receiver even though only the
    // linked parts draw. Direction.RIGHT mirrors the signed X offset.
    protected override Box GetHitbox() => new(0, 0, -48, -14, 82, 26);

    // The companion entity owns the saved encounter and its part references.
    // Keep this body's binary layout readable by saves of the earlier actor.
    [NotSerializable] private SeaCanthllerEncounter? encounter;
    [NotSerializable] private X2ActorDispatcher? dispatcher;
    private X2ActorDispatcher? SlotOwner => !Engine.UseOriginalObjectSlots ? null :
        (dispatcher ??= Engine.Entities.OfType<X2ActorDispatcher>().FirstOrDefault());
    public override int ControllerPriority => LinkedPriority(this);
    internal int LinkedPriority(Sprite actor) => SlotOwner?.LinkedEnemyPriority(actor) ?? 0;

    internal SeaCanthllerEncounter? ActiveEncounter => encounter ??= Engine.Entities.OfType<SeaCanthllerEncounter>()
        .FirstOrDefault(candidate => candidate.Body.Target == this && !candidate.MarkedToRemove);

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        X2PlayerWaitAdapter.Precache(Engine);
        Engine.PrecacheEntityAssets<SeaCanthllerEncounter>();
        Engine.PrecacheEntityAssets<SeaCanthllerPart>();
        Engine.PrecacheEntityAssets<SeaCanthllerProjectile>();
        Engine.PrecacheEntityAssets<SeaCanthllerSearchlight>();
        Engine.PrecacheEntityAssets<X2EnemyExplosion>();
        Engine.PrecacheEntityAssets<X2EnemyDebris>();
        Engine.PrecacheEntityAssets<SmallAmmoRecover>();
        Engine.PrecacheEntityAssets<BigAmmoRecover>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X2, "Song-15");
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        if (Engine.UseOriginalObjectSlots)
        {
            // A camera placement already owns its $29 record. Scripted
            // placements must obtain one before $07:D776 initializes the body.
            dispatcher = X2EnemyFactories.EnsureDispatcher(Engine);
            if (!dispatcher.AllocateLinkedEnemy(this, out var slot))
            {
                Kill();
                return;
            }
            Origin = slot.ApplyFractions(Origin);
        }
        encounter = Engine.Entities.Create<SeaCanthllerEncounter>().Target;
        encounter.Initialize(this);
        encounter.Spawn();
        Origin = encounter.Route.Origin;
        Velocity = Vector.NULL_VECTOR;
        Direction = Direction.RIGHT;
        Visible = false;
        HitResponse = HitResponse.IGNORE;
        CheckTouchingEntities = false;
        KillOnOffscreen = false;
    }

    protected override void UpdateController()
    {
        if (ActiveEncounter is not { } active)
        {
            base.UpdateController();
            return;
        }
        // $07:D776 ends at $D7BE. Only the body initializes on this
        // visit. $D7BF and the first $D80E are separate later visits,
        // irrespective of whether the host enforces a slot limit.
        if (FrameCounter == 0)
            return;
        bool moving = active.PartsSpawned;
        active.Advance(Engine.Player?.Origin.X.Floor() ?? Origin.X.Floor(), Health <= 0);
        Origin = active.Route.Origin;
        Velocity = active.Route.Velocity;
        // $07:D827 forces +0E to 1. $08:D79A uses row zero after
        // motion and before the linked pieces, even under broken art.
        // The hull never spends the six-part budget on a weapon hit.
        if (moving && active.Route.LinkedParts == SeaCanthllerRoute.PartPhase.Active)
        {
            HitResponse = HitResponse.REFLECT;
            X2RoomEnemy.FirstX2Weapon(this)?.Hit(this);
        }
        else
            HitResponse = HitResponse.IGNORE;
        if (active.Route.Removed)
            Kill();
    }

    protected override void DoPhysics()
    {
        if (ActiveEncounter == null)
            base.DoPhysics();
    }

    // The body health is a count of intact parts. The encounter owns the
    // sinking and final removal after the last part brings the count to zero.
    protected override bool OnBreak()
    {
        return false;
    }

    protected override void OnDeath()
    {
        ActiveEncounter?.RemoveParts(this);
        encounter = null;
        SlotOwner?.ReleaseEnemySlot(this);
        dispatcher = null;
        base.OnDeath();
    }

    internal void LosePart()
    {
        if (Health > 0)
            Health--;
    }
}

internal sealed class SeaCanthllerEncounter : Entity, IPlayerControlSource, IPlayerPoseEffect
{
    private const string SourceRevision = "637079014421563283CDED6AEAA0604597B2E33C";
    private readonly List<EntityReference<SeaCanthllerPart>> parts = [];
    internal EntityReference<SeaCanthller> Body { get; private set; } = null!;
    internal SeaCanthllerRoute Route { get; } = new();
    internal int Age
    {
        get; private set;
    }
    private bool partsSpawned;
    internal bool PartsSpawned => partsSpawned;
    private bool applyNativeMaps;
    private int volleyCount;
    [NamedSnapshotOnly] private EntityReference<Player>? waitingPlayer;
    [NamedSnapshotOnly] private X2PlayerWaitControl? gateWait;

    private static readonly int[] VolleyX = [-10, -4, 3]; // $06:CCEA

    internal void Initialize(SeaCanthller body)
    {
        Body = Engine.Entities.GetReferenceTo(body);
        Route.Reset(body.Origin);
        applyNativeMaps = body.PixelOrigin == (384, 1216) && Engine.CurrentLevelPackage is { Game: OriginalGame.X2, Stage: 3 } package &&
            package.Entries.TryGetValue("level.json", out var level) && level.TryGetProperty("sourceSha1", out var revision) &&
            string.Equals(revision.GetString(), SourceRevision, StringComparison.OrdinalIgnoreCase);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = false;
        KillOnOffscreen = false;
    }
    protected override Box GetHitbox()
    {
        return Box.EMPTY_BOX;
    }

    internal void Advance(int playerX, bool broken)
    {
        Age++;
        if (!partsSpawned)
        {
            if (Engine.Entities.Count > Consts.MAX_ENTITIES - 8)
                return;
            // $07:D7BF resets the loop to seven on *each* attempt. Claims
            // already published before $00:DAE5 fails stay live in the pool.
            var pool = Engine.UseOriginalObjectSlots ? X2EnemyFactories.EnsureDispatcher(Engine) : null;
            for (int i = 7; i >= 0; i--)
            {
                if (pool is { HasFreeEnemySlot: false })
                    return;
                var reference = Engine.Entities.Create<SeaCanthllerPart>();
                var part = reference.Target;
                part.Part = i;
                part.Body = Body;
                if (pool == null)
                    part.Origin = Route.Origin;
                else
                {
                    if (!pool.AllocateLinkedEnemy(part, out var slot))
                        throw new InvalidOperationException("Sea Canthller part allocation changed.");
                    part.Origin = slot.ApplyFractions(Route.Origin);
                }
                part.Spawn();
                parts.Add(reference);
            }
            partsSpawned = true;
            return;
        }

        var dispatcher = X2EnemyFactories.EnsureDispatcher(Engine);
        var update = Route.Advance(playerX, dispatcher.CurrentLogicCounter, Engine.RNG.NextValue, broken);
        if (update.SignalHunter)
            XSharp.Engine.Entities.Objects.X2HunterGate.SignalSeaExit(Engine);
        if (broken || update.Player == SeaCanthllerRoute.PlayerRequest.Release)
        {
            gateWait = null;
            waitingPlayer = null;
        }
        else if (update.Player == SeaCanthllerRoute.PlayerRequest.Wait && Engine.Player is { } player && CanWait(player))
        {
            // $08:DCDD posts $9E for the next player pass. It does not
            // replace physical input, grant invulnerability or move X here.
            waitingPlayer = Engine.Entities.GetReferenceTo(player);
            gateWait = new();
        }
        if (applyNativeMaps && update.Gate is { } gate)
            MoveGate(gate);
        switch (update.Sound)
        {
            case 0x23:
                if (!Engine.PlayCommonSound(CommonAudioAction.EnemyExplosion, OriginalGame.X2, "Enemy explosion", typeof(SeaCanthller).FullName))
                    Engine.PlaySound(2, "Enemy Die (1)");
                break;
            case 0x26:
                Engine.PlayNativeSound(OriginalGame.X2, 0x26, "Heavy Blast B", typeof(SeaCanthller).FullName);
                break;
            case 0x70:
            case 0x5D:
                Engine.PlayNativeSound(OriginalGame.X2, update.Sound,
                    update.Sound == 0x70 ? "Sea Canthller movement" : "Sea Canthller gate movement",
                    typeof(SeaCanthller).FullName, "Song-15");
                break;
        }
        if (update.Trail is { } trail)
            dispatcher.SpawnSilentExplosion(trail);
        if (update.Drops is { Count: > 0 } drops)
            SpawnAmmoDrops(Engine, drops);
    }

    private static bool CanWait(Player player) => player.Physics is MegaManX2PhysicsProfile &&
        player.Alive && player.Health > 0 && !player.Dying && !player.PlayerSpawning && !player.Teleporting &&
        !player.NoClip && !player.IsCaptured && player.MountedVehicle == null && !player.CrossingBossDoor;

    // $08:DCFC defers the request while $42 owns +$A5 bit 4.
    // $08:B505 consumes the pending bit on the last Shoryuken step.
    public bool ControlsPlayer(Player player) => gateWait != null && ReferenceEquals(player, waitingPlayer?.Target) &&
        CanWait(player) && !player.Shoryukening && !player.TakingDamage;

    public PlayerControlFrame AdvancePlayerControl(Player player) => X2PlayerWaitAdapter.Advance(player, gateWait!);

    public PlayerPoseOverlay? GetPlayerPose(Player player) =>
        ControlsPlayer(player) ? X2PlayerWaitAdapter.SelectPose(Engine, gateWait!) : null;

    internal static void SpawnAmmoDrops(BaseEngine engine, IReadOnlyList<SeaCanthllerRoute.AmmoDrop> drops)
    {
        // $08:DFD0 tests the shared stage pool after each selection. The
        // route consumes all twelve RNG calls regardless of free space.
        if (engine.Entities.Count >= Consts.MAX_ENTITIES)
            return;
        var pool = engine.UseOriginalObjectSlots
            ? SnesObjectPoolController.GetOrCreate(engine, 0x1518, 0x30, 16)
            : null;
        foreach (var drop in drops)
        {
            if (engine.Entities.Count >= Consts.MAX_ENTITIES || pool is { Pool.HasFree: false })
                break;
            Item item = drop.Large
                ? engine.DropBigAmmoRecover(drop.Origin, Consts.ITEM_DURATION_FRAMES)
                : engine.DropSmallAmmoRecover(drop.Origin, Consts.ITEM_DURATION_FRAMES);
            if (pool == null)
                continue;
            if (pool.TryReserveUntilDeath(item, out var slot))
                item.Origin = slot.ApplyFractions(drop.Origin);
            else
                item.Kill();
        }
    }

    private static void MoveGate(SeaCanthllerRoute.GateMove gate)
    {
        // Stage 03's $04:DE84 directory selects one foreground map for each strip.
        (int X, int Y, int Map) location = gate.Selector switch
        {
            0 => (296, 1160, 4),
            2 => (904, 1352, 6),
            4 => (3176, 712, 153),
            _ => throw new ArgumentOutOfRangeException(nameof(gate))
        };
        Vector position = (location.X + gate.X, location.Y + gate.Y);
        var layout = Engine.World.ForegroundLayout;
        if (layout.GetSceneFrom(position) != null)
            layout.SetMapLocal(position, Engine.ResolveLevelMap("ForegroundTilemap", location.Map));
    }

    internal void RemoveParts(SeaCanthller owner)
    {
        // Restoring a retired handle produces a null list entry. A reused
        // slot can also point to a drop, an effect or a different encounter.
        foreach (var reference in parts)
            if (reference is not null &&
                Engine.Entities.GetItemByIndex(reference.TargetIndex) is SeaCanthllerPart part &&
                ReferenceEquals(part.Body?.Target, owner))
                part.Kill();
        parts.Clear();
        Kill();
    }

    internal void LaunchVolley(Vector origin)
    {
        var dispatcher = X2EnemyFactories.EnsureDispatcher(Engine);
        while (volleyCount < VolleyX.Length && dispatcher.SpawnSeaCanthllerProjectile(this, true, volleyCount,
            origin + (VolleyX[volleyCount], -15), Vector.NULL_VECTOR))
        {
            volleyCount++;
            Engine.PlayNativeSound(OriginalGame.X2, 0x13, "Sea Canthller projectile launch",
                typeof(SeaCanthllerPart).FullName, "Song-15");
        }
        Route.Attack = 0;
    }

    internal void LaunchBubble(Vector origin)
    {
        X2EnemyFactories.EnsureDispatcher(Engine).SpawnSeaCanthllerProjectile(this, false, 0,
                origin + (60, 0), Route.Velocity);
    }

    internal void ReleaseVolley()
    {
        volleyCount--;
    }
}
