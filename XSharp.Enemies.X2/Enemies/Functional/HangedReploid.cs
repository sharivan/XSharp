using XSharp.Engine.Graphics;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Enemies.Common;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using XSharp.Engine;
using XSharp.Engine.Entities.Weapons;

namespace XSharp.Enemies.X2;

/// <summary>Native uninfected hanging, release and three-hop cycle. Parasite reactions remain under review.</summary>
public sealed class HangedReploid : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(HangedReploid), new(EnemyMotion.Stationary, EnemyAttack.None,
        EnemyDefense.Normal, Health: 1, Damage: 2, Speed: 0, Range: 64, Period: 150, Active: 80, JumpSpeed: 0, ShotSpeed: 2), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    [Precache] internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<HangedReploidControl>();
    }
    private bool released;
    [NotSerializable] private HangedReploidControl? control;
    private HangedReploidControl? Control => control ??= Engine.Entities.OfType<HangedReploidControl>()
        .FirstOrDefault(actor => !actor.MarkedToRemove && actor.Body.Target == this);
    public bool Released => released;
    public override int ControllerAge => Control?.Motion.Age ?? 0;
    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SetAnimationNames("Original"); InitialAnimationName = "Original";
    }
    protected override void OnSpawn()
    {
        released = false; control = null; base.OnSpawn();
        Direction = Direction.LEFT;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Velocity = Vector.NULL_VECTOR; Animating = false;
        SetCurrentAnimationByName("Original", EnsureControl().Motion.Animation.Frame);
    }
    private HangedReploidControl EnsureControl()
    {
        if (Control is { } current) return current;
        control = Engine.Entities.Create<HangedReploidControl>().Target;
        control.Initialize(this, released); control.Spawn();
        return control;
    }
    protected override void UpdateController()
    {
        var motion = EnsureControl().Motion;
        byte previousHealth = motion.Health;
        byte cue = motion.Advance(Engine.Player?.PixelOrigin.X.Floor() ?? motion.Origin.X.Floor() + 128,
            point => Engine.World.ForegroundLayout.GetMapFrom(point + Consts.WORLD_OFFSET)?.CollisionData ?? CollisionData.NONE);
        Origin = motion.Origin; Velocity = motion.Velocity; Direction = motion.Facing;
        released = motion.Released;
        if (motion.Health != previousHealth) Health = motion.Health;
        SetCurrentAnimationByName("Original", motion.Animation.Frame); Animating = false;
        if (cue != 0) PlayNativeSound(cue, cue == 8 ? "Hanged Reploid jump" : "Hanged Reploid landing");
    }
    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        bool accepted = base.OnTakeDamage(attacker, ref damage);
        if (accepted && !released && damage > 0 && attacker is Weapon)
        {
            // Weapon-zone reactions still require separate support/head/body receivers.
            EnsureControl().Motion.Release(); released = true; damage = 0; return false;
        }
        return accepted;
    }
    public override FixedSingle GetGravity() => released ? FixedSingle.FromSubpixels(64) : 0;
    protected override Box GetHitbox() => released ? new(-5,-16,10,32) : new(-5,-8,10,24);
    protected override void DoPhysics() { }
}
