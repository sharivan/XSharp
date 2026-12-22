using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

public sealed class Victoroid : VictoroidBase
{
    public static EnemyDefinition Data { get; } = new(typeof(Victoroid),
        new(EnemyMotion.Stationary, EnemyAttack.Horizontal, Health: 30, Damage: 8), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<VictoroidBullet>();
    }
}

/// <summary>X3 event 1E, $07:D41D..D82B. Both variants use the same three alternating arm attacks.
/// The Customer returns through an additional grenade sequence.</summary>
public abstract class VictoroidBase : ContentEnemy
{
    // $07:D6A2 and $07:D6C6
    public override bool IgnoresTriadThunderField => action == Action.Jump &&
        (jumpPhase is 1 or 2 || jumpPhase == 3 && !Landed);

    private enum Action { Wait, Ready, FireArm, Special, Jump }
    private Action action;
    private int age, arm, step, pose, poseAge;
    private bool volleyStarted;
    private int jumpPhase;
    private enum Exit { None, Offscreen, Defeating, Dropped }
    private Exit exit;
    private byte dropRow;
    internal bool Exiting => exit != Exit.None;
    protected override bool AutomaticallyRetireOffscreen => false;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => Engine.DispatchPlayerBeforeActors;

    public override bool UsesGenericController => false;
    public override int ControllerAge => age;
    public int Script { get; private set; }
    protected virtual bool IsCustomer => false;
    protected int Timer, ShotsRemaining;
    private int IdleScript => IsCustomer ? 15 : 0;

    // $3F:9336, assembly 28. Only the one-tick recoil event fires a bullet.
    // Customer selectors 15..23 reuse the normal timings at a different frame offset.
    private readonly record struct Pose(int Frame, int Duration, bool Shoot = false);
    private static readonly Pose[][] BodyScripts =
    [
        [new(0, 60)],
        [new(0, 4), new(1, 3), new(0, 2), new(7, 3), new(8, 4)],
        [new(8, 60)],
        [new(8, 2), new(9, 1, true), new(9, 3), new(10, 3), new(8, 2)],
        [new(8, 4), new(7, 3), new(0, 2), new(1, 3), new(0, 4)],
        [new(0, 4), new(1, 3), new(2, 2), new(3, 2), new(6, 3), new(3, 4)],
        [new(3, 60)],
        [new(3, 2), new(4, 1, true), new(4, 3), new(5, 3), new(3, 2)],
        [new(3, 4), new(6, 3), new(3, 2), new(2, 2), new(1, 3), new(0, 4)],
        [new(0, 4), new(1, 3), new(2, 2), new(3, 3), new(11, 4)],
        [new(12, 6), new(13, 6), new(14, 6), new(15, 6)],
        [new(15, 60)],
        [new(15, 6), new(14, 6), new(13, 6), new(12, 6)],
        [new(12, 60)],
        [new(2, 2), new(3, 4), new(11, 3), new(3, 2), new(2, 2), new(1, 2), new(0, 2)]
    ];
    private static readonly Pose[] GrenadeScript = [new(0, 2), new(1, 1, true), new(1, 1), new(0, 2)];
    private Pose[] Poses => Script == 0x18 ? GrenadeScript : BodyScripts[Script - IdleScript];
    protected int ScriptFlags => Poses[pose].Shoot ? 1 : pose == Poses.Length - 1 ? 0x80 : 0;

    protected override void OnCreate()
    {
        base.OnCreate();
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        AttachLegacyAnimation();
        InitializeBody();
    }

    private bool AttachLegacyAnimation() =>
        X3LegacyAnimation.Attach(this, GetConfigurationValue<object?>, SetConfigurationValue<object>);

    protected void InitializeBody()
    {
        age = arm = step = jumpPhase = 0;
        exit = Exit.None;
        dropRow = 4;
        Velocity = Vector.NULL_VECTOR;
        FaceTarget();
        WaitAfterAttack();
        ShowPose();
    }

    protected void SetScript(int selector)
    {
        Script = selector;
        pose = poseAge = 0;
    }

    private void ShowPose()
    {
        SetCurrentAnimationByName("Original", Poses[pose].Frame + (IsCustomer ? 16 : 0));
        Animating = false;
    }

    private void FaceTarget()
    {
        if (Engine.Player is { } player)
            Direction = player.Origin.X.Floor() < Origin.X.Floor() ? Direction.LEFT : Direction.RIGHT;
    }

    protected override void UpdateController()
    {
        if (age == 0 && AttachLegacyAnimation())
            InitializeBody();

        age++;
        switch (exit)
        {
            case Exit.Offscreen:
                RetireForProximity();
                return;
            case Exit.Defeating:
                UpdateDefeat();
                return;
            case Exit.Dropped:
                Break();
                return;
        }
        if (SpawnOnCameraColumn && age == 1)
        {
            Visible = false;
            return;
        }

        // $07:D4A9 submits the pose before the action and keeps the record
        // for another 32 pixels outside the draw window.
        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        if (!Visible && KillOnOffscreen && !X3ProjectileSlots.InDrawWindow(Origin, 64))
        {
            exit = Exit.Offscreen;
            CheckTouchingEntities = false;
            return;
        }
        FaceTarget();
        switch (action)
        {
            case Action.Wait:
                if (--Timer == 0)
                {
                    if (IsCustomer && volleyStarted)
                    {
                        action = Action.Special;
                        ShotsRemaining = 4;
                        Timer = 16;
                        SetScript(0x18);
                    }
                    else
                    {
                        action = Action.Ready;
                        ShotsRemaining = 3;
                        Timer = 1;
                    }
                }
                else if (!IsCustomer && PlayerHasChargedShot())
                {
                    action = Action.Jump;
                    jumpPhase = 0;
                    SetScript(9);
                }
                break;
            case Action.Jump:
                Jump();
                break;
            case Action.Ready:
                if (--Timer == 0)
                {
                    if (ShotsRemaining == 0)
                    {
                        action = Action.Wait;
                        Timer = 48;
                    }
                    else
                    {
                        action = Action.FireArm;
                        volleyStarted = true;
                        step = 0;
                        SetScript(IdleScript + 4 * arm + 1);
                    }
                }
                break;
            case Action.FireArm:
                if (ScriptFlags == 1)
                    ShootHorizontal(arm);
                else if (ScriptFlags != 0)
                {
                    if (++step < 4)
                        SetScript(IdleScript + 4 * arm + 1 + step);
                    else
                    {
                        ShotsRemaining--;
                        arm ^= 1;
                        Timer = IsCustomer ? 16 : 64;
                        action = Action.Ready;
                        SetScript(IdleScript);
                    }
                }
                break;
            case Action.Special:
                UpdateSpecialAttack();
                break;
        }

        if (Visible)
        {
            if (OwnsWeaponCollisionPass && !IgnoreShots)
                CheckFirstX3Weapon();
            if (Exiting || MarkedToRemove) return;
            // $06:C129 contains the player box, followed by the taller weapon receiver.
            X3EnemyContact.CheckPlayer(this, new Box(-19, -34, 38, 50) + Origin);
        }

        if (++poseAge == Poses[pose].Duration)
        {
            poseAge = 0;
            pose = (pose + 1) % Poses.Length;
        }
        ShowPose();
    }

    // $07:D70A tests $0A55. Match the ownership predicate in RefreshChargedBusterOwnership.
    private bool PlayerHasChargedShot() => Engine.Player is { } player &&
        Engine.Entities.OfType<BusterWeapon>().Any(shot => shot.Shooter == player &&
            !shot.MarkedToRemove && (shot.Alive || shot.Spawning) && shot.BusterKind != PlayerWeaponKind.Lemon);

    // $07:D668 integrates the previous velocity before advancing the jump phase.
    private void Jump()
    {
        if (jumpPhase is >= 1 and <= 3)
        {
            Velocity += new Vector(0, FixedSingle.FromSubpixels(0x40));
            if (jumpPhase == 3)
                base.DoPhysics();
            else
                Origin += Velocity;
        }

        switch (jumpPhase)
        {
            case 0:
                Velocity = (0, FixedSingle.FromSubpixels(-0x640));
                SetScript(10);
                jumpPhase++;
                break;
            case 1 when ScriptFlags == 0x80:
                SetScript(11);
                jumpPhase++;
                break;
            case 2 when Velocity.Y > 0:
                SetScript(12);
                jumpPhase++;
                break;
            case 3 when Landed && ScriptFlags == 0x80:
                SetScript(13);
                jumpPhase++;
                break;
            case 4:
                Velocity = Vector.NULL_VECTOR;
                SetScript(14);
                jumpPhase++;
                break;
            case 5 when ScriptFlags == 0x80:
                SetScript(0);
                ShotsRemaining = 3;
                action = Action.Ready;
                break;
        }
    }

    protected override Vector IntegratePhysicsVelocity(bool landed, bool blockedUp) => Velocity;

    protected virtual void UpdateSpecialAttack() => WaitAfterAttack();

    protected void WaitAfterAttack()
    {
        volleyStarted = false;
        action = Action.Wait;
        Timer = 48;
        ShotsRemaining = 0;
        SetScript(IdleScript);
    }

    protected override void Fire(Vector target) => ShootHorizontal(arm);

    protected void ShootHorizontal(int armIndex)
    {
        // $06:C143..C15A. The special muzzle has an asymmetric pivot.
        int sign = Direction.GetHorizontalSignal();
        Vector offset = armIndex switch
        {
            0 => (49 * sign, -18),
            1 => (40 * sign, -2),
            _ => (sign < 0 ? -5 : 4, -17)
        };
        if (!X3ProjectileSlots.TryCreate(Origin.RoundToFloor() + offset, out VictoroidBullet bullet)) return;
        bullet.Configure(Definition, Direction, IsCustomer);
        bullet.Spawn();
        PlayNativeSound(0x2E, "Victoroid horizontal shot");
    }

    protected override Box GetHitbox() => new(-19, -39, 38, 60); // $06:C12E

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        X3EnemyDamage.TryReceiver02(attacker, damage, out var value) ? value : base.GetWeaponDamage(attacker, damage);

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        base.OnDamaged(attacker, damage);
        if (damage <= 0 || Health > 0) return;
        dropRow = X3WeaponDrops.SelectRow(attacker, 4);
        exit = Exit.Defeating;
        Timer = 64;
        ContactDamage = 0;
        CheckTouchingEntities = false;
    }

    protected override bool OnBreak() => exit != Exit.Defeating && base.OnBreak();

    // $07:D504 runs the burst helper even on the final drop update.
    private void UpdateDefeat()
    {
        EmitX3DestructionBurst(-16, 0x23, 15);
        if (Timer == 0)
        {
            Visible = false;
            exit = Exit.Dropped;
            X3WeaponDrops.Roll(Engine, Origin, dropRow);
            return;
        }
        int mask = Timer >= 32 ? 1 : Timer >= 16 ? 3 : 7;
        Visible = (Timer & mask) == 0 && X3ProjectileSlots.InDrawWindow(Origin);
        Timer--;
    }

    protected override void OnExplode()
    {
        if (!Exiting) base.OnExplode();
    }

    protected override void DropItems()
    {
        if (!Exiting) base.DropItems();
    }

    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }
}

/// <summary>X3 projectile 0E horizontal path, $04:FB81..FBE3, $04:FC91 and $04:FD2F.</summary>
public sealed class VictoroidBullet : Enemy, INativeProjectileContact
{
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x0E;
    public override int ControllerPriority => SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    protected override bool AutomaticallyRetireOffscreen => CameraEventSlotAddress == 0;
    private bool retiring;
    public override bool OwnsPlayerCollisionPass => true;
    private bool customer;
    private Direction facing;
    private int lifetime, age;

    [Precache]
    internal static void Precache() { }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
    }

    internal void Configure(EnemyDefinition owner, Direction direction, bool customerShot)
    {
        SpriteSheetName = owner.Key;
        PaletteName = owner.Key;
        facing = direction;
        customer = customerShot;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Health = ContactDamage = 4;
        HitResponse = HitResponse.IGNORE;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Direction = facing;
        Velocity = (facing.GetHorizontalSignal() * (customer ? 4 : 3), 0);
        lifetime = customer ? 80 : 96;
        age = 0;
        SetCurrentAnimationByName("Original", 27);
        Animating = false;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Direction = facing;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (!X3ProjectileSlots.BeginPass(this, CameraEventSlotAddress, retiring)) return;
        Origin += Velocity;
        // $04:FC91 checks contact before decrementing the lifetime, including
        // the last movement. The later blink decision only affects drawing.
        if (X3ProjectileSlots.InDrawWindow(Origin))
            X3EnemyContact.CheckPlayer(this, Hitbox);
        age++;
        SetCurrentAnimationByName("Original", 27 + (age / 2 & 1));
        Animating = false;
        // $04:FC91 moves before $04:FD2F decrements. CMP $10 reads
        // the attributes (bit $20 set at $00:B26C), not an immediate 16.
        int remaining = lifetime - age;
        if (remaining == 0)
            X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
        else
        {
            int period = remaining >= 48 ? 1 : remaining >= 32 ? 2 : 8;
            Visible = remaining % period == 0 && X3ProjectileSlots.InDrawWindow(Origin);
        }
    }

    protected override Box GetHitbox() => new(-7, -3, 14, 6); // $06:D29F
    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }
    protected override void DropItems() { }
}
