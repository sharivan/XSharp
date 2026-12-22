using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Snow Slider on foot, including the launch after vehicle destruction ($07:DEF9..DF24).</summary>
public sealed class SnowRiderPilot : ContentEnemy
{
    // $07:DF19 and $07:E064
    public override bool IgnoresTriadThunderField => phase is Phase.Rising or Phase.Falling;

    public static EnemyDefinition Data { get; } = new(typeof(SnowRiderPilot),
        new(EnemyMotion.Stationary, EnemyAttack.Horizontal, Health: 9, Damage: 3, Speed: 0, ShotSpeed: 3),
        nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public override int ControllerAge => age;

    /// <summary>Set by the vehicle before spawning the pilot. An ordinary foot placement starts standing.</summary>
    public bool Ejected { get; set; }

    private enum Phase { Rising, Falling, Landing, Tracking, Shooting }
    // $3F:91EA..9203. State $0E reads the final pose's end flag as soon as it becomes visible.
    private static readonly (int Frame, int Duration, bool Fire)[] ShotPoses =
    [
        (10, 3, false), (11, 4, false), (12, 8, false), (13, 1, true),
        (13, 4, false), (12, 16, false), (11, 4, false), (10, 3, false)
    ];

    private Phase phase;
    private int age, pose, timer;
    private short speedY;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<SnowRiderFragment>();
    }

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

    private void InitializeBody()
    {
        age = pose = 0;
        FaceTarget();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        phase = Ejected ? Phase.Rising : Phase.Landing;
        timer = Ejected ? 0 : 6;
        speedY = Ejected ? (short) -0x560 : (short) 0;
        Velocity = (0, FixedSingle.FromSubpixels(speedY));
        HitResponse = Ejected ? HitResponse.IGNORE : HitResponse.ACCEPT;
        SetCurrentAnimationByName("Original", Ejected ? 8 : 10);
        Animating = false;
    }

    protected override void UpdateController()
    {
        if (age == 0 && AttachLegacyAnimation())
            InitializeBody();

        age++;
        switch (phase)
        {
            case Phase.Rising:
                Accelerate();
                PlaceWithoutCollision(Origin + Velocity);
                if (speedY > 0)
                {
                    phase = Phase.Falling;
                    HitResponse = HitResponse.ACCEPT;
                    CheckCollisionWithWorld = true;
                }
                break;
            case Phase.Falling:
                Accelerate();
                base.DoPhysics();
                if (Landed)
                {
                    speedY = 0;
                    Velocity = Vector.NULL_VECTOR;
                    phase = Phase.Landing;
                    // $07:DF6B advances the new script on the transition update.
                    timer = 1;
                }
                break;
            case Phase.Landing:
                // Script 09 holds poses 8 and 9 for two and four ticks. Script 0A already has the end flag.
                if (timer >= 6)
                    BeginTracking();
                else
                    CurrentAnimation.CurrentFrame = ++timer < 6 ? 9 : 10;
                break;
            case Phase.Tracking:
                FaceTarget();
                if (--timer < 0)
                {
                    phase = Phase.Shooting;
                    pose = 0;
                    timer = ShotPoses[0].Duration - 1;
                }
                break;
            case Phase.Shooting:
                // $07:E09B reads the previous flags before advancing. Aim remains locked.
                if (pose == ShotPoses.Length - 1)
                {
                    BeginTracking();
                    break;
                }
                if (ShotPoses[pose].Fire)
                    Fire(Origin);
                if (--timer == 0)
                {
                    var next = ShotPoses[++pose];
                    timer = next.Duration;
                    CurrentAnimation.CurrentFrame = next.Frame;
                }
                break;
        }
    }

    private void BeginTracking()
    {
        phase = Phase.Tracking;
        timer = 0x3C;
        CurrentAnimation.CurrentFrame = 10;
    }

    private void FaceTarget()
    {
        if (Engine.Player is { } player)
            Direction = player.Origin.X.Floor() < Origin.X.Floor() ? Direction.LEFT : Direction.RIGHT;
    }

    private void Accelerate()
    {
        speedY += 0x40;
        Velocity = (0, FixedSingle.FromSubpixels(speedY));
    }

    // Only the descent uses a terrain sweep. $02:D7C2 already applied acceleration.
    protected override void DoPhysics() { }
    protected override Vector IntegratePhysicsVelocity(bool landed, bool blockedUp) => Velocity;
    public override FixedSingle GetGravity() => 0;

    // The two $06:C1AA records are mirrored by the engine on right-facing updates.
    protected override Box GetHitbox() => new(-14, -16, 32, 32);
    protected override Box GetCollisionBox() => new(-20, -17, 44, 34);

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        return X3EnemyDamage.TryReceiver02(attacker, damage, out var value) ? value : base.GetWeaponDamage(attacker, damage);
    }

    protected override void OnBroke()
    {
        SnowRiderFragment.Emit(this);
        base.OnBroke();
    }

    protected override void Fire(Vector target)
    {
        int sign = Direction.GetHorizontalSignal();
        Emit(new Vector(Origin.X.Floor() + 22 * sign, Origin.Y.Floor() - 4), (3 * sign, 0), 0,
            SnesObjectPoolController.X3EnemyProjectiles(Engine));
    }

    // $08:BCC9 points to $06:D109. Frame 14 is narrower than its damage box.
    protected override Box GetProjectileHitbox(EnemyFrame frame) => new(-6, -4, 12, 8);

    protected override EnemyShot CreateShot(object settings) => Engine.Entities.Create<SnowRiderPilotBullet>(settings);

    protected override void OnProjectileCreated(EnemyShot projectile) => projectile.ContactDamage = 2;

    // Older snapshots can still bind this event to an ordinary EnemyShot.
    private static void CheckBulletLifetime(Entity bullet)
    {
        // $08:BDDF pre-decrements $42 before moving. Expire before displacement 66.
        if (bullet.FrameCounter >= 65)
            bullet.Kill();
    }
}

/// <summary>Projectile 01, pilot branch. $08:BDDF advances X before player contact.</summary>
public sealed class SnowRiderPilotBullet : EnemyShot
{
    // $02:D636 gates contact, but the flight timer continues outside the camera.
    protected override bool AutomaticallyRetireOffscreen => false;

    protected override bool OnPreThink()
    {
        if (!base.OnPreThink()) return false;
        if (Engine.Paused || MarkedToRemove) return false;

        if (FrameCounter >= 65)
        {
            // The 66th dispatch sets +01 to 04. $08:BD09 frees the record next time.
            if (FrameCounter == 65 && CameraEventSlotAddress != 0)
                Visible = CheckTouchingEntities = false;
            else
                Kill();
            return false;
        }

        bool inRange = SnowRiderPellet.InProjectileRange(Engine.Camera, Origin);
        if (CheckTouchingEntities != inRange) CheckTouchingEntities = inRange;
        PlaceWithoutCollision(Origin + Velocity);
        return true;
    }

    protected override void DoPhysics() { }

    protected override void OnStartTouch(Entity entity)
    {
        base.OnStartTouch(entity);
        if (entity is Player player) OnContactDamage(player);
    }

    // $04:CD6A reports damage to the player. $08:BDEE ignores the result
    // and advances animation even when the hit was accepted.
    protected override void OnContactDamage(Player player) => Hurt(player, ContactDamage);
}
