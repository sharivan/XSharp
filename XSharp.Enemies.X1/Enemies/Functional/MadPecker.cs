using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>X1 USA object 1E, directly adapted from $82:A808..A988.
/// Native proximity, animation release and RNG decisions; allocation/damage/culling use engine services.</summary>
public sealed class MadPecker : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(MadPecker), new(EnemyMotion.Stationary, EnemyAttack.Spawn, Health: 6, Damage: 2, Speed: 0, ChildType: typeof(Creeper)), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public override bool OwnsWeaponCollisionPass => SpawnOnCameraColumn && Engine.UpdatePlayerPhysicsBeforeActors;
    public override bool UsesInclusiveWeaponContact => true;
    public override byte? X1WeaponResponseRow => 3;
    private MadPeckerControl control = new();
    private EntityReference<Creeper> heldChild;
    private int age;
    public override int ControllerAge => age;
    public MadPeckerNativeState NativeState => new(control.Mode, control.Substate, control.Timer,
        control.Animation.Remaining, control.Animation.Flags, control.Animation.Frame, heldChild?.Target is { HeldByParent: true });
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        age = 0;
        heldChild = null;
        control = new();
        // Initialization faces the player and shifts 14 integer pixels away from that side.
        bool right = (ushort) (Engine.Player?.Origin.X.Floor() ?? Origin.X.Floor()) >= (ushort) Origin.X.Floor();
        Direction = right ? Direction.RIGHT : Direction.LEFT;
        Origin += new Vector(right ? -14 : 14, 0);
        Velocity = Vector.NULL_VECTOR;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        control.Reset();
        SyncAnimation();
    }
    protected override void UpdateController()
    {
        age++;
        if (control.Mode == 8)
        {
            Break();
            return;
        }
        ushort x = (ushort) Origin.X.Floor(), playerX = (ushort) (Engine.Player?.Origin.X.Floor() ?? x);
        bool right = playerX >= x;
        ushort distance = right ? (ushort) (playerX - x) : (ushort) (x - playerX);
        bool near = right == (Direction == Direction.RIGHT) && distance < 64;
        int children = Engine.Entities.OfType<Creeper>().Count(child => (child.Alive || child.Spawning) && !child.MarkedToRemove);
        var step = control.Step(near, children, Engine.Entities.Count < Consts.MAX_ENTITIES - 8, Engine.RNG.NextValue);
        if (step.CreateChild)
        {
            // The native child initializes in state 2 and remains motionless until the animation's release flag.
            Creeper child = Engine.Entities.Create<Creeper>();
            // Mutable parent-owned state must not be reapplied by Entity.PostSpawn's init-parameter reset.
            child.Origin = Origin + (0, -9);
            child.LaunchSpeed = step.LaunchSpeed;
            child.HeldByParent = true;
            child.NativeSpawnFacingRight = Direction == Direction.RIGHT;
            child.Spawn();
            heldChild = Engine.Entities.GetReferenceTo(child);
        }
        if (step.ReleaseChild)
            ReleaseChild(true);
        SyncAnimation();
        if (step.CheckCamera && KillOnOffscreen &&
            ((ushort) (Origin.X.Floor() - Engine.Camera.Left.Floor() + 64) >= 384 ||
             (ushort) (Origin.Y.Floor() - Engine.Camera.Top.Floor() + 64) >= 352))
            Kill();
        if (!MarkedToRemove && OwnsWeaponCollisionPass)
            CheckOriginalWeapons();
    }

    // $82:A7E2 calls $84:9B43 once after the actor state. The single
    // descriptor accepts the first eligible slot, including an exact edge.
    protected override bool ResolveOriginalWeapons(Weapon[] shots, bool stopAfterContact) =>
        Health > 0 && HitFirstX1WeaponPart(shots, 0);

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X1, NativeWeaponIndex: < 30 } attack
            ? X1EnemyDamageData.Standard[attack.NativeWeaponIndex]
            : base.GetWeaponDamage(attacker, damage);

    protected override bool OnBreak()
    {
        if (Health <= 0 && OwnsWeaponCollisionPass && control.Mode != 8)
        {
            control.BeginDestruction();
            ContactDamage = 0;
            return false;
        }
        return base.OnBreak();
    }

    private void SyncAnimation()
    {
        SetCurrentAnimationByName("Original", control.Animation.Frame);
        Animating = false;
    }
    private void ReleaseChild(bool reposition)
    {
        Creeper child = heldChild;
        if (child is not null && !child.MarkedToRemove)
            child.ReleaseFromParent(reposition ? Origin + (Direction.GetHorizontalSignal() * 18, -9) : child.Origin);
        heldChild = null;
    }
    protected override void OnBroke()
    {
        ReleaseChild(false); // $A93F..A949 releases the child even if its parent dies before spitting it out.
        base.OnBroke();
    }
    protected override void OnDeath()
    {
        ReleaseChild(false);
        base.OnDeath();
    }
    protected override void DoPhysics()
    {
    }
    protected override void OnPostSpawn()
    {
        Vector initializedOrigin = Origin;
        Direction initializedDirection = Direction;
        base.OnPostSpawn();
        Origin = initializedOrigin; // Preserve the native 14-pixel initialization shift after init parameters are restored.
        Direction = initializedDirection;
    }
}

public readonly record struct MadPeckerNativeState(byte Mode, byte Substate, byte Timer,
    byte AnimationRemaining, byte AnimationFlags, byte Frame, bool HoldingChild);
