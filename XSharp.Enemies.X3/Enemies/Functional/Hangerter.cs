using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 $05:C5C9..C6C6. The hanger stays at its anchor. The suspended
/// Ride Armor and optional linked actor are external to this body.</summary>
public sealed class Hangerter : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Hangerter),
        new(EnemyMotion.Stationary, Health: 5, Damage: 1), nativeAnimation: true)
    {
        PlacementParameters = (variant, origin) => new { Origin = origin, IsLinked = variant != 0 }
    };
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    private EntityReference<ChimeraRideArmor> cargo;
    private int age;
    public override int ControllerAge => age;

    // $03:BD51 creates the linked form with the object reference from $27.
    public bool IsLinked { get; set; }
    public EntityReference LinkedActor { get; set; }
    public bool PendingDestruction { get; private set; }
    public bool ReleaseRequested { get; private set; }
    public Vector ChimeraOrigin => Origin + (0, 32);

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<ChimeraRideArmor>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        age = 0;
        PendingDestruction = ReleaseRequested = false;
        Velocity = Vector.NULL_VECTOR;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        cargo = null;
        if (!IsLinked)
        {
            // $05:C5FB owns one fixed vehicle slot. Include queued spawns.
            if (Acquired || Engine.Entities.OfType<ChimeraRideArmor>().Any(v => (v.Alive || v.Spawning) && !v.MarkedToRemove)
                || !Engine.Entities.TryCreate(out cargo, new { Origin = ChimeraOrigin }))
            {
                Kill();
                return;
            }
            cargo.Target.Spawn();
        }
        ShowHangerFrame();
    }

    private bool Acquired => (Engine.GameManager?.Context.RideArmors & RideArmorModels.Chimera) == RideArmorModels.Chimera;
    public override bool CanSpawnFromProximity() => (IsLinked || !Acquired) && base.CanSpawnFromProximity();

    protected override void OnDeath()
    {
        if (!ReleaseRequested)
            cargo?.Target?.Kill();
        cargo = null;
        base.OnDeath();
    }

    protected override bool AutomaticallyRetireOffscreen => !IsLinked && !PendingDestruction;

    protected override void UpdateController()
    {
        age++;
        if (PendingDestruction)
        {
            PendingDestruction = false;
            Break();
            return;
        }
        ShowHangerFrame();
    }

    private void ShowHangerFrame()
    {
        // Selector zero of $3F:E006 alternates the two four-pose groups.
        ReadOnlySpan<byte> frames = [0, 4, 1, 5, 2, 6, 3, 7];
        SetCurrentAnimationByName("Original", frames[age / 2 % frames.Length]);
        Animating = false;
    }

    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        base.OnTakeDamagePost(attacker, damage);
        if (Health > 0)
            return;
        // $05:C671 tests the link only after lethal damage. A live link
        // restores the spawn HP, even if earlier hits had reduced it.
        if (IsLinked && LinkedActor?.Target is { Alive: true, MarkedToRemove: false })
            Health = Data.Profile.Health;
        else
        {
            PendingDestruction = true;
            ContactDamage = 0;
        }
    }

    protected override bool OnBreak() => !PendingDestruction && base.OnBreak();

    protected override void OnBroke()
    {
        // $05:C69A requests the release before the explosion. The Ride Armor
        // owner can observe this in BrokeEvent. Acquisition is a separate step.
        ReleaseRequested = true;
        cargo?.Target?.RequestRelease();
        base.OnBroke();
    }

    protected override void DropItems()
    {
        // The death branch spawns debris and an explosion, with no random drop.
    }

    protected override void DoPhysics()
    {
        // No movement service in the hanging state.
    }

    protected override Box GetHitbox() => new(-24, -6, 48, 18); // $06:CC8C
    protected override Box GetCollisionBox() => GetHitbox();
}
