using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 USA event 18. Both gunners share the stationary alternating shot sequence.</summary>
public sealed class HeadGunner : HeadGunnerBase
{
    public static EnemyDefinition Data { get; } = CreateDefinition(typeof(HeadGunner),
        new(EnemyMotion.Stationary, EnemyAttack.Horizontal, Health: 12, Damage: 4));
    public override EnemyDefinition Definition => Data;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<HeadGunnerShot>();
    }
}

public enum HeadGunnerFacing { Player, Right, Left }

/// <summary>X3 USA $07:C43F..C727. The volley variant replaces the long reload with a mortar cycle.</summary>
public abstract class HeadGunnerBase : ContentEnemy
{
    protected static EnemyDefinition CreateDefinition(Type actor, EnemyProfile profile) =>
        new(actor, profile, nativeAnimation: true)
        {
            PlacementParameters = (placement, origin) => new
            {
                Origin = origin,
                InitialFacing = (placement & 0x7F) switch
                {
                    0 => HeadGunnerFacing.Player,
                    1 => HeadGunnerFacing.Right,
                    _ => HeadGunnerFacing.Left
                }
            }
        };

    public HeadGunnerFacing InitialFacing { get; set; }
    public bool IsCustom => this is HeadGunnerCustomer;
    public override bool UsesGenericController => false;
    public override int ControllerAge => age;
    public int AttackTicks { get; private set; }
    public int RemainingRounds { get; private set; }
    public int ActionCode => mortarCycle ? 2 : 0;
    public int AnimationSelector { get; private set; }
    public int AnimationTicks { get; private set; }
    public int AnimationFrame { get; private set; }

    private int age, pose;
    private bool lowerMuzzle, released, mortarCycle;

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Direction = InitialFacing switch
        {
            HeadGunnerFacing.Left => Direction.LEFT,
            HeadGunnerFacing.Right => Direction.RIGHT,
            _ => Engine.Player is { } player && player.Origin.X.Floor() >= Origin.X.Floor()
                ? Direction.RIGHT : Direction.LEFT
        };
        Origin += (0, -8);
        Velocity = Vector.NULL_VECTOR;
        age = 0;
        mortarCycle = released = false;
        lowerMuzzle = true;
        AttackTicks = 48;
        RemainingRounds = 3;
        StartSequence(1);
        ShowPose();
    }

    protected override void OnPostSpawn()
    {
        // Entity reapplies map properties here. Keep the eight-pixel adjustment
        // made during spawn without changing the stored position for respawns.
        Vector origin = Origin;
        base.OnPostSpawn();
        Origin = origin;
    }

    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }

    protected override void UpdateController()
    {
        age++;
        // $07:C717 tests the sign of body X minus player X. Equality advances the left-facing gun.
        // A target behind the gun freezes the countdown, but the current animation still runs.
        if (Engine.Player is { } player &&
            (Origin.X.Floor() < player.Origin.X.Floor()) == (Direction == Direction.RIGHT) && --AttackTicks == 0)
        {
            if (mortarCycle)
                AdvanceMortarCycle(player.Origin);
            else
                BeginHorizontalAttack();
        }
        else if (AnimationSelector < 2 || pose == (AnimationSelector == 6 ? 1 : 4))
        {
            StartSequence(IsCustom ? 1 : 0);
        }
        else if (pose == 3 && !released)
        {
            released = true;
            FireHorizontal();
        }

        // $04:B94A advances after action dispatch, including the update that set a new selector.
        if (--AnimationTicks == 0)
        {
            pose++;
            AnimationTicks = AnimationSelector == 6 ? 8 : 4;
        }
        ShowPose();
    }

    private void BeginHorizontalAttack()
    {
        lowerMuzzle = !lowerMuzzle;
        released = false;
        if (lowerMuzzle)
        {
            AttackTicks = IsCustom ? 144 : 96;
            mortarCycle = IsCustom;
            StartSequence(IsCustom ? 5 : 4);
        }
        else
        {
            AttackTicks = IsCustom ? 64 : 48;
            StartSequence(IsCustom ? 3 : 2);
        }
    }

    private void AdvanceMortarCycle(Vector target)
    {
        if (RemainingRounds == 0)
        {
            mortarCycle = released = false;
            RemainingRounds = 3;
            AttackTicks = 64;
            return;
        }
        RemainingRounds--;
        AttackTicks = 48;
        StartSequence(6);
        FireRound(target, 2 - RemainingRounds);
    }

    private void StartSequence(int selector)
    {
        AnimationSelector = selector;
        AnimationTicks = selector < 2 ? 255 : 4;
        pose = 0;
    }

    private void ShowPose()
    {
        // $3F:95B6. Each windup starts on its idle image and uses four consecutive images.
        AnimationFrame = AnimationSelector switch
        {
            6 => pose == 0 ? 1 : 18,
            < 2 => AnimationSelector,
            _ when pose == 0 => AnimationSelector & 1,
            _ => 1 + (AnimationSelector - 2) * 4 + pose
        };
        SetCurrentAnimationByName("Original", AnimationFrame);
        Animating = false;
    }

    protected override void Fire(Vector target)
    {
        if (IsCustom)
            FireRound(target, 0);
        else
            FireHorizontal();
    }

    protected virtual void FireRound(Vector target, int shotIndex) { }

    private void FireHorizontal()
    {
        int side = Direction.GetHorizontalSignal();
        Vector muzzle = new(Origin.X.Floor() + side * (lowerMuzzle ? 15 : 12),
            Origin.Y.Floor() - (lowerMuzzle ? 4 : 8));
        Vector velocity = new(FixedSingle.FromSubpixels(side * (IsCustom ? 0x370 : 0x270)), 0);
        if (SpawnRound(muzzle, velocity, false))
            PlayNativeSound(0x13, "Head Gunner shot");
    }

    protected bool SpawnRound(Vector muzzle, Vector velocity, bool ballistic)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 8)
            return false;
        HeadGunnerShot shot = Engine.Entities.Create<HeadGunnerShot>();
        shot.Configure(IsCustom, ballistic, Direction);
        shot.Origin = muzzle;
        shot.LaunchVelocity = velocity;
        shot.Spawn();
        return true;
    }
}
