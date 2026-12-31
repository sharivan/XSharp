using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Event 3F, $03:C796. Patrol, turn, watch and horizontal fire.</summary>
public sealed class Tiranos : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Tiranos),
        new(EnemyMotion.Patrol, EnemyAttack.Horizontal, Health: 10, Damage: 2,
            Speed: 1.5, Gravity: 0.125, Range: 64, ShotSpeed: 3, Burst: 3), nativeAnimation: true)
    {
        PlacementParameters = (placement, origin) => new
        {
            Origin = origin,
            StartFacingRight = (placement & 0x40) != 0
        }
    };

    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    // $03:C7CD selects row one. $06:F411 takes one HP and captures a survivor.
    public override bool CanBeCrystallized => true;
    public bool StartFacingRight { get; set; }
    private TiranosMotion motion = null!;
    private readonly List<EntityReference<TiranosProjectile>> shots = [];
    public override int ControllerAge => motion?.Age ?? 0;
    private enum Defeat { None, Pending, Finished }
    [XSharp.Serialization.NamedSnapshotOnly]
    private Defeat defeat;
    [XSharp.Serialization.NamedSnapshotOnly]
    private bool previouslySubmitted;

    private bool UsesNativeWindow => Engine.CurrentGame == OriginalGame.X2 &&
        Engine.Camera is { } camera && camera.Width == 256 && camera.Height == 224;

    protected override bool AutomaticallyRetireOffscreen => !UsesNativeWindow;

    // $03:C87D scans the weapon pool with damage class one.
    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        damage > 0 && DiskBoy08.NativeDamage(attacker, 0x06F40A) is byte amount && amount < 0x80
            ? (FixedSingle)amount : base.GetWeaponDamage(attacker, damage);

    // $06:D4F9 separates damage bounds from terrain and artwork bounds.
    protected override Box GetHitbox() => new(Vector.NULL_VECTOR, (-12, -12), (12, 12));
    protected override Box GetCollisionBox() => new(Vector.NULL_VECTOR, (-13, -16), (13, 16));

    public override bool OwnsWeaponCollisionPass =>
        Engine.CurrentGame == OriginalGame.X2 && Engine.DispatchPlayerBeforeActors;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<TiranosProjectile>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        shots.Clear();
        defeat = Defeat.None;
        previouslySubmitted = false;
        if (UsesNativeWindow)
            Visible = false;
        motion = new(Origin, StartFacingRight ? Direction.RIGHT : Direction.LEFT);
        Sync();
    }

    protected override void UpdateController()
    {
        if (defeat == Defeat.Pending)
        {
            defeat = Defeat.Finished;
            Break();
            return;
        }

        Vector? target = Engine.Player?.PixelOrigin;
        bool launch = motion.Advance(target, Material, ActiveShots());
        Sync();
        if (launch)
            Fire(target ?? Origin);

        // $03:C82F / C873 test the moved body against the last published
        // scroll. Even an outgoing step changes the slot's saved fractions.
        bool nativeWindow = UsesNativeWindow;
        var camera = nativeWindow ? Engine.Camera.EventScroll : Vector.NULL_VECTOR;
        int x = Origin.X.Floor(), y = Origin.Y.Floor();
        int left = camera.X.Floor(), top = camera.Y.Floor();
        if (nativeWindow && KillOnOffscreen && X2ActorCulling.IsOutsideCamera(x, y, left, top))
        {
            Visible = false;
            RetireForProximity();
            return;
        }

        // $08:D7A8 checks the previous submission before $00:D859
        // establishes whether this visit will submit the body.
        if (OwnsWeaponCollisionPass && (!nativeWindow || previouslySubmitted))
            CheckOriginalWeapons(stopAfterContact: true);
        if (nativeWindow)
            Visible = previouslySubmitted = defeat == Defeat.None && X2ActorCulling.IsInsideDrawWindow(x, y, left, top);
    }

    protected override bool OnBreak()
    {
        // $03:C84B / $03:C88F dispatch state four on the following visit.
        if (Engine.CurrentGame != OriginalGame.X2 || motion is null || Health > 0 || defeat == Defeat.Finished)
            return base.OnBreak();
        defeat = Defeat.Pending;
        ContactDamage = 0;
        Visible = false;
        return false;
    }

    protected override void OnExplode()
    {
        if (defeat == Defeat.Finished)
            X2EnemyFactories.EnsureDispatcher(Engine).SpawnExplosion(Origin);
        else
            base.OnExplode();
    }

    protected override void DropItems()
    {
        // $03:CAC3 calls $08:E0F0 before the single row-three draw.
        if (defeat == Defeat.Finished)
            X2RowThreeDrop.Spawn(Engine, Origin);
        else
            base.DropItems();
    }

    private CollisionData Material(int x, int y) =>
        Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)?.CollisionData
            ?? CollisionData.NONE;

    private void Sync()
    {
        Origin = motion.Origin;
        Velocity = motion.Velocity;
        Direction = motion.Facing;
        SetCurrentAnimationByName("Original", motion.Frame);
        Animating = false;
    }

    private int ActiveShots()
    {
        shots.RemoveAll(reference => reference.Target is not { MarkedToRemove: false } shot ||
            !(shot.Alive || shot.Spawning));
        return shots.Count;
    }

    protected override void Fire(Vector target)
    {
        if (ActiveShots() >= 3 || Engine.Entities.Count >= Consts.MAX_ENTITIES - 8)
            return;
        // $03:CA14 consumes the request on allocation failure. Only a
        // reserved shot counts against the owner and queues the launch cue.
        IX2ProjectileSlotSource? shotsPool = Engine.CurrentGame == OriginalGame.X2 && Engine.UseOriginalObjectSlots
            ? X2EnemyFactories.EnsureDispatcher(Engine) : null;
        if (shotsPool is { HasFreeProjectileSlot: false })
            return;
        var shot = Engine.Entities.Create<TiranosProjectile>().Target;
        XSharp.Engine.Parity.SnesObjectSlot slot = default;
        if (shotsPool != null && !shotsPool.ReserveProjectile(shot, out slot))
            throw new InvalidOperationException("Tiranos projectile slot changed during allocation.");
        shot.Initialize(this, slot);
        shot.Spawn();
        shots.Add(Engine.Entities.GetReferenceTo(shot));
        PlayNativeSound(0x13, "Tiranos projectile launch");
        // The round has already copied the pre-correction height.
        motion.OnRoundAllocated(Material);
        Origin = motion.Origin;
    }

    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics()
    {
        // The controller resolves native movement and support probes.
    }
}
