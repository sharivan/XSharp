using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

public readonly record struct GarakutaRobotOriginalState(byte Mode, byte Step, byte Layer,
    byte Remaining, byte SpawnIndex, bool Hidden);

/// <summary>ROM-derived pursuit, layered damage, split pieces and body reconstruction.</summary>
public sealed class GarakutaRobot : ContentEnemy
{
    public static EnemyDefinition Data
    {
        get;
    } = new(typeof(GarakutaRobot), new(EnemyMotion.Stationary, EnemyAttack.None,
        EnemyDefense.Normal, Health: 6, Damage: 1, Speed: 0.5, Range: 160, Period: 64, Active: 75, JumpSpeed: 0, ShotSpeed: 2), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    protected override byte? OriginalObjectQueue => ObjectSubmissionIndex.HasValue ? (byte)4 : base.OriginalObjectQueue;
    protected override int? ObjectSubmissionIndex => X2ActorDispatcher.CameraEnemyAddress(this);
    public override bool ReflectCrystalHunter => true; // Class 3, column 7.
    public override bool UsesGenericController => false;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<GarakutaRobotControl>();
        Engine.PrecacheEntityAssets<GarakutaPiece>();
        Engine.PrecacheEntityAssets<X2ActorDispatcher>();
        Engine.PrecacheEntityAssets<X2EnemyExplosion>();
        Engine.PrecacheEntityAssets<X2EnemyDebris>();
    }
    [NotSerializable] private GarakutaRobotControl? control;
    private GarakutaRobotControl? Control => control ??= Engine.Entities.OfType<GarakutaRobotControl>()
        .FirstOrDefault(actor => !actor.MarkedToRemove && actor.Body.Target == this);
    private GarakutaRobotControl EnsureControl()
    {
        if (Control is { } current)
            return current;
        control = Engine.Entities.Create<GarakutaRobotControl>().Target;
        control.Initialize(this);
        control.Spawn();
        return control;
    }
    public override int ControllerAge => Control?.Motion.Age ?? 0;
    public GarakutaRobotOriginalState OriginalState => Control is { } current
        ? new(current.Motion.Mode, current.Motion.Step, current.Motion.Layer, current.Motion.Remaining,
            current.Motion.SpawnIndex, current.Motion.Hidden) : default;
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
        X2EnemyFactories.EnsureDispatcher(Engine);
        var motion = EnsureControl().Motion;
        Direction = motion.Facing;
        SetCurrentAnimationByName("Original", motion.Animation.Frame);
        Animating = false;
    }
    protected override bool AutomaticallyRetireOffscreen => false;

    protected override void UpdateController()
    {
        var current = EnsureControl();
        var motion = current.Motion;
        if (motion.Mode == 4)
        {
            RetireForProximity();
            return;
        }
        // $07:A42D checks live bodies before motion. $07:A57F releases
        // the body and its linked pieces on the next dispatcher visit.
        if (motion.Mode == 2 && KillOnOffscreen && X2ActorCulling.IsOutsideCamera(Origin.X.Floor(), Origin.Y.Floor(),
                Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor()))
        {
            motion.RetireForCamera();
            Visible = CheckTouchingEntities = false;
            return;
        }
        bool initializing = motion.Mode == 0;
        byte before = motion.Health;
        var dispatcher = X2EnemyFactories.EnsureDispatcher(Engine);
        motion.Advance(Engine.Player?.PixelOrigin.X.Floor() ?? Origin.X.Floor(), dispatcher.CurrentLogicCounter,
            point => Engine.World.ForegroundLayout.GetMapFrom(point + Consts.WORLD_OFFSET)?.CollisionData ?? CollisionData.NONE,
            subtype => dispatcher.SpawnGarakutaPiece(this, current, subtype), current.BothArrived, current.RemovePieces);
        Origin = motion.Origin;
        Velocity = motion.Velocity;
        Direction = motion.Facing;
        if (motion.Health != before)
            Health = motion.Health;
        Invincible = motion.Hidden;
        // $07:A42C returns before drawing. Active visits check the
        // flicker phase before the narrow camera test at $07:A476.
        Visible = !initializing && (!motion.Hidden || (dispatcher.CurrentLogicCounter & 1) == 0) &&
            X2ActorCulling.IsInsideDrawWindow(Origin.X.Floor(), Origin.Y.Floor(),
                Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
        SetCurrentAnimationByName("Original", motion.Animation.Frame);
        Animating = false;
    }
    private const byte ReflectResponse = 0x80;

    // $00:DA22 selects class 3 ($06:F4C8). Breaking a layer changes the
    // collider at $20 but leaves the weapon response selector at $28 alone.
    private static ReadOnlySpan<byte> WeaponResponses => X2CommonDamage.ClassThree;

    private byte? WeaponResponse(Sprite attacker)
    {
        if (attacker is not INativeWeaponAttack { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X2 } attack ||
            attack.NativeWeaponIndex >= WeaponResponses.Length)
            return null;

        // $07:A511 clears $28 after both pieces allocate. Class 0 reflects
        // every column until the step-6 rebuild restores class 3.
        return Alive && Control?.Motion.Hidden == true ? ReflectResponse : WeaponResponses[attack.NativeWeaponIndex];
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (damage > 0 && WeaponResponse(attacker) == ReflectResponse)
        {
            if (attacker is Weapon weapon)
            {
                weapon.ReflectionSoundGame = SoundGame;
                weapon.Reflect();
            }
            damage = 0;
            return false;
        }
        return base.OnTakeDamage(attacker, ref damage);
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        if (damage > 0 && WeaponResponse(attacker) is byte response)
            return response == ReflectResponse ? 0 : response;
        return base.GetWeaponDamage(attacker, damage);
    }

    protected override bool OnBreak()
    {
        var current = EnsureControl();
        if (current.Motion.BreakLayer())
            return base.OnBreak();
        Health = current.Motion.Health;
        OnExplode();
        X2EnemyFactories.EnsureDispatcher(Engine).QueueGarakutaFragments(Origin, Direction, current.Motion.Layer);
        SetCurrentAnimationByName("Original", current.Motion.Animation.Frame);
        Animating = false;
        return false;
    }
    protected override void OnExplode()
    {
        X2EnemyFactories.EnsureDispatcher(Engine).SpawnExplosion(Origin);
    }

    protected override void OnDeath()
    {
        Control?.RemovePieces();
        base.OnDeath();
    }
    protected override Box GetHitbox()
    {
        // $06:C487/C491 are local to the left-facing body. Entity.Hitbox
        // mirrors each rectangle when the controller turns to the right.
        return Control?.Motion.Layer == 2 ? new(-11, -19, 24, 28) : new(-8, -34, 22, 44);
    }

    public override FixedSingle GetGravity()
    {
        return FixedSingle.FromSubpixels(64);
    }

    protected override void DoPhysics()
    {
    }
}
