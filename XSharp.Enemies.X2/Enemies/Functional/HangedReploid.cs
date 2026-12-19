using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

/// <summary>Native hanging, damage zones, surviving head and release/three-hop cycle.</summary>
public sealed class HangedReploid : ContentEnemy
{
    public static EnemyDefinition Data
    {
        get;
    } = new(typeof(HangedReploid), new(EnemyMotion.Stationary, EnemyAttack.None,
        EnemyDefense.Normal, Health: 1, Damage: 2, Speed: 0, Range: 64, Period: 150, Active: 80, JumpSpeed: 0, ShotSpeed: 2), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    public override bool ReflectCrystalHunter => true; // $01:BDF5 selects row2, response80.
    public override bool UsesGenericController => false;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<HangedReploidControl>();
        Engine.PrecacheEntityAssets<HangedReploidProjectile>();
        Engine.PrecacheEntityAssets<X2ActorDispatcher>();
        Engine.PrecacheEntityAssets<X2EnemyExplosion>();
        Engine.PrecacheEntityAssets<X2EnemyDebris>();
    }

    [NotSerializable] private HangedReploidControl? control;
    private HangedReploidControl? Control => control ??= Engine.Entities.OfType<HangedReploidControl>()
        .FirstOrDefault(actor => !actor.MarkedToRemove && actor.Body.Target == this);
    public bool Released
    {
        get; private set;
    }
    public bool HeadOnly => Control?.Motion.HeadOnly == true;
    public bool BodyOnly => Control?.Motion.BodyOnly == true;
    public override int ControllerAge => Control?.Motion.Age ?? 0;
    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }
    protected override void OnSpawn()
    {
        Released = false;
        control = null;
        base.OnSpawn();
        Direction = Direction.LEFT;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        X2EnemyFactories.EnsureDispatcher(Engine);
        Velocity = Vector.NULL_VECTOR;
        Animating = false;
        SetCurrentAnimationByName("Original", EnsureControl().Motion.Animation.Frame);
    }
    private HangedReploidControl EnsureControl()
    {
        if (Control is { } current)
            return current;
        control = Engine.Entities.Create<HangedReploidControl>().Target;
        control.Initialize(this, Released);
        control.Spawn();
        return control;
    }
    protected override void UpdateController()
    {
        var motion = EnsureControl().Motion;
        byte previousHealth = motion.Health;
        byte cue = motion.Advance(Engine.Player?.PixelOrigin.X.Floor() ?? motion.Origin.X.Floor() + 128,
            point => Engine.World.ForegroundLayout.GetMapFrom(point + Consts.WORLD_OFFSET)?.CollisionData ?? CollisionData.NONE);
        Origin = motion.Origin;
        Velocity = motion.Velocity;
        Direction = motion.Facing;
        Released = motion.Released;
        // Native zero HP is a one-update dismemberment marker, not final death.
        if (motion.Health != previousHealth && motion.Health > 0)
            Health = motion.Health;
        SetCurrentAnimationByName("Original", motion.Animation.Frame);
        Animating = false;
        if (cue != 0)
            PlayNativeSound(cue, cue == 8 ? "Hanged Reploid jump" : "Hanged Reploid landing");
        var dispatcher = X2EnemyFactories.EnsureDispatcher(Engine);
        if (motion.Events.HasFlag(HangedReploidEvents.Explosion))
            dispatcher.SpawnExplosion(motion.ExplosionOrigin);
        if (motion.Events.HasFlag(HangedReploidEvents.Fragments))
            dispatcher.QueueHangedReploidFragments(Origin, Direction);
        if (motion.Events.HasFlag(HangedReploidEvents.Shot))
            dispatcher.SpawnHangedReploidProjectile(Origin, Direction);
        if (motion.Events.HasFlag(HangedReploidEvents.Destroy))
        {
            // The branch already requested its native explosion. Do not run the
            // generic Break path and produce a second explosion/drop transaction.
            Health = 0;
            Break();
        }
    }
    protected override void OnExplode()
    {
        if (Control?.Motion.Events.HasFlag(HangedReploidEvents.Destroy) != true)
            X2EnemyFactories.EnsureDispatcher(Engine).SpawnExplosion(Origin);
    }
    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        var motion = EnsureControl().Motion;
        var zone = SelectHitZone(attacker.Hitbox, Origin, motion.State, motion.Step);
        if (!Released && attacker is Weapon && zone == HangedReploidHitZone.None)
            return false;
        bool accepted = base.OnTakeDamage(attacker, ref damage);
        if (accepted && !Released && damage > 0 && attacker is Weapon)
        {
            motion.QueueHit(zone);
            damage = 0;
            return false;
        }
        return accepted;
    }
    public override FixedSingle GetGravity()
    {
        return Released ? FixedSingle.FromSubpixels(64) : 0;
    }

    internal static readonly Box SupportBox = new(-6, -49, 12, 30);
    internal static readonly Box HeadBox = new(-5, -18, 10, 10);
    internal static readonly Box BodyBox = new(-5, -8, 10, 24);
    internal static HangedReploidHitZone SelectHitZone(Box weapon, Vector origin, byte state, byte step)
    {
        bool Touch(Box box) => weapon.RoundOriginToFloor().IsOverlaping((origin + box).RoundOriginToFloor());
        if (state == 0 || state == 2 && step == 0)
            return Touch(SupportBox) ? HangedReploidHitZone.Support : Touch(HeadBox) ? HangedReploidHitZone.Head
                : Touch(BodyBox) ? HangedReploidHitZone.Body : HangedReploidHitZone.None;
        if (state == 8)
            return step < 10 && Touch(SupportBox) ? HangedReploidHitZone.Support
                : Touch(HeadBox) ? HangedReploidHitZone.Head : HangedReploidHitZone.None;
        return state == 6 && Touch(BodyBox) ? HangedReploidHitZone.Body : HangedReploidHitZone.None;
    }
    protected override void OnContactDamage(Player player)
    {
        Box contact = HeadOnly ? HeadBox : Released ? new(-5, -16, 10, 32) : BodyOnly ? BodyBox : new(-5, -16, 10, 32);
        if ((Origin + contact).RoundOriginToFloor().IsOverlaping(player.Hitbox.RoundOriginToFloor()))
            base.OnContactDamage(player);
    }
    protected override Box GetHitbox()
    {
        return Released ? new(-5, -16, 10, 32) : BodyOnly ? BodyBox
        : HeadOnly && Control!.Motion.Step >= 10 ? HeadBox : new(-6, -49, 12, 65);
    }

    protected override void DoPhysics()
    {
    }
}
