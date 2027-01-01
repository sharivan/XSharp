using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

public readonly record struct DiskBoyOriginalState(byte State, byte Step, byte Timer, byte ShieldCondition,
    bool ShieldVisible, bool DiskOutstanding);

/// <summary>ROM-derived stationary body, separate recoverable shield and aimed disk.</summary>
public sealed class DiskBoy08 : ContentEnemy, IX2CrystalHunterCaptive
{
    public static EnemyDefinition Data
    {
        get;
    } = new(typeof(DiskBoy08),
        new(EnemyMotion.Stationary, EnemyAttack.None, EnemyDefense.Normal, Health: 16, Damage: 2, Speed: 0,
            Range: 128, Period: 60, Active: 1, JumpSpeed: 0, ShotSpeed: 4), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    protected override byte? OriginalObjectQueue => ObjectSubmissionIndex.HasValue ? (byte)2 : base.OriginalObjectQueue;
    protected override int? ObjectSubmissionIndex => X2ActorDispatcher.CameraEnemyAddress(this);
    public override bool CanBeCrystallized => true; // $05:8C34 row1, response01; the shield owns a separate row.
    public override bool UsesGenericController => false;
    [NotSerializable] private DiskBoyControl? control;
    [NotSerializable] private bool checkingWeapons;
    private DiskBoyControl? Control => control ??= Engine.Entities.OfType<DiskBoyControl>()
        .FirstOrDefault(c => !c.MarkedToRemove && c.Body?.Target == this);
    internal DiskBoyControl NativeControl => Control!;
    private DiskBoyControl? EnsureControl()
    {
        if (Control?.Motion != null)
            return Control;
        control = Engine.Entities.Create<DiskBoyControl>().Target;
        if (!control.Initialize(this))
        {
            control.Kill();
            Kill();
            return null;
        }
        control.Spawn();
        return control;
    }
    public DiskBoyOriginalState OriginalState => Control?.Motion is { } m
        ? new(m.State, m.Step, m.Timer, m.ShieldCondition, m.ShieldVisible, m.DiskOutstanding) : default;
    public override int ControllerAge => (int) FrameCounter;
    public override int ControllerPriority => 100 + (Control?.Slot.Address is > 0 ? (Control.Slot.Address - 0xD18) / 64 : 0);
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<DiskBoyControl>();
        Engine.PrecacheEntityAssets<DiskBoyShield>();
        Engine.PrecacheEntityAssets<DiskBoyProjectile>();
        Engine.PrecacheEntityAssets<DiskBoyFragment>();
        Engine.PrecacheEntityAssets<X2ActorDispatcher>();
        Engine.PrecacheEntityAssets<X2EnemyExplosion>();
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
        control = null;
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        if (EnsureControl() != null)
            Sync();
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        if (Control?.Motion != null)
            Sync();
    }
    protected override bool AutomaticallyRetireOffscreen => false;

    protected override void UpdateController()
    {
        if (FrameCounter == 0 || EnsureControl() is not { Motion: { } m } owner)
        {
            // $05:8C78 finishes initialization without a submission.
            Visible = false;
            return;
        }
        if (owner.Retiring)
        {
            RetireForProximity();
            return;
        }
        // $05:8C79 checks the previous position before advancing the hop.
        // $05:8CB8 switches to routine 04, freeing both slots next update.
        if (KillOnOffscreen && X2ActorCulling.IsOutsideCamera(PixelOrigin.X.Floor(), PixelOrigin.Y.Floor(), Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor()))
        {
            owner.Retiring = true;
            Visible = CheckTouchingEntities = false;
            return;
        }
        // 1F1E is a successful weapon-allocation pulse, not the held fire key.
        byte fired = Engine.Entities.OfType<Weapon>().Any(w => w.Shooter == Engine.Player &&
            !w.MarkedToRemove && (w.Spawning || w.Alive && w.SpawnFrame == Engine.FrameCounter)) ? (byte) 1 : (byte) 0;
        // $05:8CE6 reads the movement response at player +2F.
        byte airborne = Engine.Player is { AirborneForEnemyReaction: true } ? (byte) 8 : (byte) 0;
        byte cue = m.Advance(Engine.Player?.PixelOrigin.X.Floor() ?? Origin.X.Floor() + 256, fired, airborne,
            Engine.RNG.NextValue, p => Engine.World.ForegroundLayout.GetMapFrom(p + Consts.WORLD_OFFSET)?.CollisionData ?? 0, ThrowDisk);
        Sync();
        Visible = InsideDrawWindow();
        if (cue == 9)
            OnLanded();
        checkingWeapons = true;
        try
        {
            foreach (var shot in Engine.Entities.OfType<Weapon>())
                if (shot.Alive && !shot.MarkedToRemove && shot.Shooter == Engine.Player && shot.CanHit(this))
                {
                    shot.Hit(this);
                    break;
                }
        }
        finally { checkingWeapons = false; }
    }
    // Both $05:8C9C and the captive's $05:8E61 end at $00:D859.
    private bool InsideDrawWindow() => X2ActorCulling.IsInsideDrawWindow(
        Origin.X.Floor(), Origin.Y.Floor(), Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());

    void IX2CrystalHunterCaptive.RefreshCrystalPose()
    {
        ClearHitFlash();
        if (Control?.Motion is not { } motion)
            return;
        motion.HoldCrystalPose();
        // The weapon may already have moved the captive. Keep its XY.
        SetCurrentAnimationByName("Original", motion.Animation.Frame);
        Animating = false;
        Visible = InsideDrawWindow();
    }

    private void Sync()
    {
        var m = Control!.Motion;
        Origin = m.Origin;
        Velocity = m.Velocity;
        Direction = m.Facing;
        SetCurrentAnimationByName("Original", m.Animation.Frame);
        Animating = false;
    }
    private bool ThrowDisk()
    {
        PlayNativeSound(0x3B, "Disk Boy disk throw");
        return X2EnemyFactories.EnsureDispatcher(Engine).SpawnDiskBoyProjectile(this);
    }
    protected override void Fire(Vector target)
    {
        if (ThrowDisk() && Control?.Motion is { } m)
            m.DiskOutstanding = true;
    }
    protected override void OnLanded()
    {
        base.OnLanded();
        PlayNativeSound(9, "Disk Boy landing");
    }
    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        return (attacker is not Weapon weapon || Engine.Player == null || weapon.Shooter != Engine.Player || checkingWeapons) && base.OnTakeDamage(attacker, ref damage);
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        return NativeDamage(attacker, 0x06F40A) is byte value && value < 128 ? (FixedSingle) value : base.GetWeaponDamage(attacker, damage);
    }

    internal static byte? NativeDamage(Sprite attacker, int row)
    {
        return attacker is INativeWeaponAttack { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X2 } native && native.NativeWeaponIndex < 38
                ? (byte) Data.Art.OriginalAnimation.Read(row + native.NativeWeaponIndex, true) : null;
    }

    protected override void OnExplode()
    {
        var dispatcher = X2EnemyFactories.EnsureDispatcher(Engine);
        dispatcher.SpawnExplosion(Origin);
        dispatcher.SpawnDiskBoyFragments(Origin, Direction);
    }
    protected override void OnDeath()
    {
        Control?.RemoveShield();
        Engine.Entities.OfType<X2ActorDispatcher>().FirstOrDefault()?.ReleaseEnemySlot(this);
        base.OnDeath();
    }
    protected override Box GetHitbox()
    {
        return new(-10, -14, 18, 32);
    }

    public override FixedSingle GetGravity()
    {
        return 0;
    }

    protected override void DoPhysics()
    {
    }
}
