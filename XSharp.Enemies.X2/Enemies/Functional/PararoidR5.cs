using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

/// <summary>ROM-derived fall/jump, player attachment, forced actions and escape.
/// Native collision edge cases and weapon/drop services remain under review.</summary>
public sealed class PararoidR5 : ContentEnemy
{
    public static EnemyDefinition Data
    {
        get;
    } = new(typeof(PararoidR5), new(EnemyMotion.Stationary, EnemyAttack.None,
        EnemyDefense.Normal, Health: 5, Damage: 2, Speed: 1.25, Gravity: 0.1875, Range: 120, Period: 90, Active: 32, JumpSpeed: 4, ShotSpeed: 3), nativeAnimation: true);
    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        X2CommonDamage.Resolve(X2CommonDamage.ClassOne, attacker, damage) ?? base.GetWeaponDamage(attacker, damage);

    public override EnemyDefinition Definition => Data;
    public override bool CanBeCrystallized => true; // $01:B4A9 selects row1, response01.
    public override bool UsesGenericController => false;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<PararoidR5Control>();
    }
    [NotSerializable] private PararoidR5Control? control;
    private PararoidR5Control? Control => control ??= Engine.Entities.OfType<PararoidR5Control>()
        .FirstOrDefault(actor => !actor.MarkedToRemove && actor.Body.Target == this);
    private PararoidR5Control EnsureControl()
    {
        if (Control is { } current)
            return current;
        control = Engine.Entities.Create<PararoidR5Control>().Target;
        control.Initialize(this);
        control.Spawn();
        return control;
    }
    public bool Attached => Control?.Motion.Attached == true;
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
        control = null;
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        var motion = EnsureControl().Motion;
        Origin = motion.Origin;
        Direction = motion.Facing;
        SetCurrentAnimationByName("Original", motion.Animation.Frame);
        Animating = false;
    }
    protected override void UpdateController()
    {
        var state = EnsureControl();
        var motion = state.Motion;
        var player = Engine.Player;
        bool eligible = player is
        {
            Alive: true, Dying: false, InputLocked: false, Teleporting: false, VictoryPosing: false,
            TakingDamage: false, OnLadderOnly: false, PreLadderClimbing: false, TopLadderClimbing: false, TopLadderDescending: false
        };
        // The optional native player simulation supplies an exact original pose. The
        // custom player's stand-pose head anchor remains a documented visual adapter.
        byte pose = 0;
        if (player != null)
            foreach (var entity in Engine.Entities)
                if (entity.Alive && !entity.MarkedToRemove && entity is IOriginalPlayerPoseSource poses &&
                    poses.TryGetPlayerPose(OriginalGame.X2, player, out byte originalPose))
                {
                    pose = originalPose;
                    break;
                }
        var target = new PararoidR5Target(player?.PixelOrigin ?? Origin + (256, 256), player?.Direction ?? Direction.LEFT,
            pose, eligible, eligible && Hitbox.IsOverlaping(player.Hitbox), state.Physical & ~state.PreviousPhysical,
            (state.Physical & Keys.MOVEMENT_KEYS) == 0 && (state.PreviousPhysical & Keys.MOVEMENT_KEYS) != 0);
        motion.Advance(target, Engine.RNG.NextValue, point =>
            Engine.World.ForegroundLayout.GetMapFrom(point + Consts.WORLD_OFFSET)?.CollisionData ?? CollisionData.NONE);
        Origin = motion.Origin;
        Velocity = motion.Velocity;
        Direction = motion.Facing;
        SetCurrentAnimationByName("Original", motion.Animation.Frame);
        Animating = false;
    }
    protected override void OnContactDamage(Player player)
    {
        if (Control?.Motion.ContactSuppressed != true)
            base.OnContactDamage(player);
    }
    protected override Box GetHitbox()
    {
        return Attached ? new(-6, -10, 12, 20)
        : new(4 * Direction.GetHorizontalSignal() - 9, -5, 18, 10);
    }

    public override FixedSingle GetGravity()
    {
        return FixedSingle.FromSubpixels(48);
    }

    protected override void DoPhysics()
    {
    }
}
