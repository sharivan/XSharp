using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

/// <summary>Stage 03's scripted Sea Canthller encounter. The type 2A parts provide its sprite and targets.</summary>
public sealed class SeaCanthller : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(SeaCanthller),
        new(EnemyMotion.Fly, EnemyAttack.None, EnemyDefense.Normal, Health: 6, Damage: 0,
            Speed: 1, Range: 192, Period: 1, Active: 1, JumpSpeed: 0, ShotSpeed: 1),
        nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    public override int ControllerAge => ActiveEncounter?.Age ?? base.ControllerAge;

    // The companion entity owns the saved encounter and its part references.
    // Keep this body's binary layout readable by saves of the earlier actor.
    [NotSerializable] private SeaCanthllerEncounter? encounter;
    internal SeaCanthllerEncounter? ActiveEncounter => encounter ??= Engine.Entities.OfType<SeaCanthllerEncounter>()
        .FirstOrDefault(candidate => candidate.Body.Target == this && !candidate.MarkedToRemove);

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<SeaCanthllerEncounter>();
        Engine.PrecacheEntityAssets<SeaCanthllerPart>();
        Engine.PrecacheEntityAssets<SeaCanthllerProjectile>();
        Engine.PrecacheEntityAssets<SeaCanthllerSearchlight>();
        Engine.PrecacheEntityAssets<X2EnemyExplosion>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X2, "Song-15");
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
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
        active.Advance(Engine.Player?.Origin.X.Floor() ?? Origin.X.Floor(), Health <= 0);
        Origin = active.Route.Origin;
        Velocity = active.Route.Velocity;
        if (active.Route.Removed) Kill();
    }

    protected override void DoPhysics()
    {
        if (ActiveEncounter == null) base.DoPhysics();
    }

    protected override void OnDeath()
    {
        ActiveEncounter?.RemoveParts();
        encounter = null;
        base.OnDeath();
    }

    internal void LosePart()
    {
        if (Health > 0) Health--;
    }
}

internal sealed class SeaCanthllerEncounter : Entity
{
    private const string SourceRevision = "637079014421563283CDED6AEAA0604597B2E33C";
    private readonly List<EntityReference<SeaCanthllerPart>> parts = [];
    internal EntityReference<SeaCanthller> Body { get; private set; } = null!;
    internal SeaCanthllerRoute Route { get; } = new();
    internal int Age { get; private set; }
    private bool partsSpawned;
    private bool applyNativeMaps;
    private int volleyCount;

    private static readonly int[] VolleyX = [-10, -4, 3]; // $06:CCEA

    internal void Initialize(SeaCanthller body)
    {
        Body = Engine.Entities.GetReferenceTo(body);
        Route.Reset(body.Origin);
        applyNativeMaps = body.Origin == (384, 1216) && Engine.CurrentLevelPackage is { Game: OriginalGame.X2, Stage: 3 } package &&
            package.Entries.TryGetValue("level.json", out var level) && level.TryGetProperty("sourceSha1", out var revision) &&
            string.Equals(revision.GetString(), SourceRevision, StringComparison.OrdinalIgnoreCase);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = false;
        KillOnOffscreen = false;
    }
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    internal void Advance(int playerX, bool broken)
    {
        Age++;
        if (!partsSpawned)
        {
            if (Engine.Entities.Count > Consts.MAX_ENTITIES - 8) return;
            for (int i = 7; i >= 0; i--)
            {
                var reference = Engine.Entities.Create<SeaCanthllerPart>();
                var part = reference.Target;
                part.Part = i;
                part.Body = Body;
                part.Origin = Route.Origin;
                part.Spawn();
                parts.Add(reference);
            }
            partsSpawned = true;
            return;
        }

        var dispatcher = X2EnemyFactories.EnsureDispatcher(Engine);
        var update = Route.Advance(playerX, (dispatcher.CurrentLogicCounter & 7) == 0, Engine.RNG.NextValue, broken);
        if (applyNativeMaps && update.Gate is { } gate) MoveGate(gate);
        if (update.Sound != 0)
            Engine.PlayNativeSound(OriginalGame.X2, update.Sound,
                update.Sound == 0x70 ? "Sea Canthller movement" : "Sea Canthller gate movement",
                typeof(SeaCanthller).FullName, "Song-15");
        if (update.Burst)
        {
            // $07:DC0B consumes two draws for each of the four destruction effects.
            for (int i = 0; i < 4; i++)
            {
                int dx = (Engine.RNG.NextValue() & 63) - 32;
                int dy = (Engine.RNG.NextValue() & 31) - 16;
                dispatcher.SpawnExplosion(Route.Origin + (dx, dy));
            }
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

    internal void RemoveParts()
    {
        foreach (var reference in parts)
            reference.Target?.Kill();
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
        => X2EnemyFactories.EnsureDispatcher(Engine).SpawnSeaCanthllerProjectile(this, false, 0,
            origin + (60, 0), Route.Velocity);

    internal void ReleaseVolley() => volleyCount--;
}
