using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 USA $07:E65D. Walking steps and attack transitions follow the assembly's poses.</summary>
public sealed class WalkBlaster : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(WalkBlaster),
        new(EnemyMotion.Patrol, EnemyAttack.Horizontal, Health: 15, Damage: 3), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public override int ControllerAge => (int) FrameCounter;

    // Assembly $59, table $3F:9D5E. Steps are applied once on entry to a flagged pose.
    private enum Motion { Stand, Forward, HighRecoil, Crouch, LowRecoil, Rise, Aim, Reverse, Hold, LowHold }
    private readonly record struct Pose(int Frame, int Ticks = 4, int Step = 0);
    private static readonly Pose[][] Sequences =
    [
        [new(0), new(1), new(2), new(3), new(4), new(5), new(6)],
        [new(17), new(7,4,1), new(8,4,2), new(9,4,2), new(10,4,1), new(11), new(12),
            new(11), new(13,4,1), new(14,4,2), new(15,4,2), new(16,4,1), new(17), new(18)],
        [new(0), new(19,3), new(20,2), new(19,3), new(0)],
        [new(0), new(19,3), new(21,3), new(22,3), new(23,3), new(24,3), new(25,3),
            new(26,2), new(25,2), new(26,2), new(25,16)],
        [new(25), new(27,3), new(28,2), new(27,3), new(25)],
        [new(25), new(26,8), new(25,2), new(24,2), new(23,2), new(22,2), new(21,2),
            new(20,3), new(19), new(0,16)],
        [new(6), new(5), new(4), new(3), new(2), new(1), new(0)],
        [new(18), new(17), new(16), new(15,4,1), new(14,4,2), new(13,4,2), new(11,4,1),
            new(12), new(11), new(10), new(9,4,1), new(8,4,2), new(7,4,2), new(17,4,1)],
        [new(0,16)],
        [new(25,16)]
    ];

    private Motion motion;
    private int pose, remaining, walkTicks, volleys, previousShots, hold;
    private bool reverse, falling, pendingDeath, retiring;
    private byte dropRow;
    protected override bool AutomaticallyRetireOffscreen => false;
    public override bool OwnsWeaponCollisionPass => Engine.DispatchPlayerBeforeActors;
    private Pose[] Sequence => Sequences[(int) motion];

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<X3MovementTrail>();
        Engine.CallPrecacheAction<WalkBlasterFragment>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        reverse = falling = pendingDeath = retiring = false;
        dropRow = 2;
        previousShots = hold = 0;
        volleys = 3;
        walkTicks = 6;
        Begin(Motion.Forward);
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Origin -= (0, 10);
        Velocity = Vector.NULL_VECTOR;
        FacePlayer();
    }

    private void FacePlayer()
    {
        if (Engine.Player is { } player)
            Direction = player.Origin.X.Floor() < Origin.X.Floor() ? Direction.LEFT : Direction.RIGHT;
    }

    private void Begin(Motion next)
    {
        motion = next;
        pose = 0;
        ShowPose();
    }

    private void ShowPose()
    {
        var current = Sequence[pose];
        remaining = current.Ticks;
        SetCurrentAnimationByName("Original", current.Frame);
        Animating = false;
    }

    protected override void DoPhysics() { }
    public override FixedSingle GetGravity() => 0;

    // $07:E77D and $07:E835 select $06:C2B9 before the crouch starts.
    // $07:E867 restores $06:C2AF only after the last rising pose.
    protected override Box GetHitbox() =>
        motion is Motion.Crouch or Motion.LowRecoil or Motion.LowHold or Motion.Rise
            ? new(-12, 11, 56, 14)
            : new(-25, -14, 42, 38);

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        X3EnemyDamage.TryReceiver02(attacker, damage, out var value) ? value : base.GetWeaponDamage(attacker, damage);

    protected override void UpdateController()
    {
        if (retiring)
        {
            RetireForProximity();
            return;
        }
        if (pendingDeath)
        {
            pendingDeath = false;
            Break();
            return;
        }

        // $07:E66F initializes without advancing the gait. $07:E6CC checks
        // submission before animation and exits through 04/02 without debris.
        if (SpawnOnCameraColumn && FrameCounter == 0) return;
        if (X3EnemyVisibility.BeginRetirement(this, Engine.Camera, 32, out bool submitted))
        {
            retiring = true;
            return;
        }

        bool changed = --remaining == 0;
        if (changed)
        {
            pose = (pose + 1) % Sequence.Length;
            ShowPose();
        }
        if (falling)
        {
            Velocity += (0, FixedSingle.FromSubpixels(64));
            Origin += Velocity;
            if ((Probe(0, 26) & 127) != 0)
                pendingDeath = true;
        }
        else if (motion is Motion.Forward or Motion.Reverse)
            Walk(changed);
        else if (hold > 0)
            hold--;
        else if (pose == Sequence.Length - 1)
            Attack();

        if (submitted && OwnsWeaponCollisionPass) CheckOriginalWeapons();
    }

    // $0A0D is the player shot counter. Mirror the engine's switch-blocking weapon policy.
    private static int PlayerShots()
    {
        if (Engine.Player is not { } owner) return 0;
        int count = 0;
        foreach (var entity in Engine.Entities)
            if (entity is Weapon shot && (shot.Alive || shot.Spawning) && !shot.MarkedToRemove &&
                shot.Shooter == owner && shot.BlocksWeaponSwitch)
                count++;
        return count;
    }

    private byte Probe(int dx, int dy) =>
        (byte) (Engine.World.ForegroundLayout.GetMapFrom(Origin + (dx, dy) + Consts.WORLD_OFFSET)?.CollisionData ?? 0);

    private void Walk(bool changed)
    {
        int shots = PlayerShots();
        bool incoming = shots > previousShots;
        previousShots = shots;
        if (incoming && System.Math.Abs(Engine.Player.Origin.X.Floor() - Origin.X.Floor()) < 112)
        {
            Begin(Motion.Crouch);
            return;
        }

        bool last = pose == Sequence.Length - 1;
        if (last && --walkTicks < 0)
        {
            volleys--;
            Begin(Motion.Aim);
            return;
        }

        int step = Sequence[pose].Step;
        int sign = Direction.GetHorizontalSignal() * (reverse ? -1 : 1);
        if (last || step != 0)
        {
            if (changed && step != 0)
                Origin += (sign * step, 0);
            return;
        }

        // $07:E8CA probes 48 pixels left, but only 40 right.
        int ahead = sign < 0 ? -48 : 40;
        if (volleys == 0 || (Probe(ahead, 8) & 3) != 0 || (Probe(ahead, 26) & 7) == 0)
        {
            reverse = !reverse;
            volleys = 3;
            Begin(reverse ? Motion.Reverse : Motion.Forward);
        }
        else if ((Probe(0, 26) & 127) == 0)
        {
            falling = true;
            Begin(Motion.Hold);
        }
        else
        {
            Direction before = Direction;
            FacePlayer();
            if (before != Direction) walkTicks = 6;
        }
    }

    private void Attack()
    {
        switch (motion)
        {
            case Motion.Aim:
                Begin(Motion.HighRecoil);
                break;
            case Motion.HighRecoil:
                Fire(Origin);
                Begin(Motion.Hold);
                break;
            case Motion.Hold:
                Begin(Motion.Crouch);
                break;
            case Motion.Crouch:
                // $07:E845 requests both stationary dust puffs independently.
                int behind = -Direction.GetHorizontalSignal();
                X3MovementTrail.Emit(this, 23 * behind, 22, stationary: true);
                X3MovementTrail.Emit(this, 39 * behind, 22, stationary: true);
                Begin(Motion.LowRecoil);
                break;
            case Motion.LowRecoil:
                Fire(Origin);
                hold = 16;
                Begin(Motion.LowHold);
                break;
            case Motion.LowHold:
                Begin(PlayerShots() != 0 ? Motion.LowRecoil : Motion.Rise);
                break;
            case Motion.Rise:
                Begin(Motion.Stand);
                break;
            case Motion.Stand:
                walkTicks = 6;
                Begin(reverse ? Motion.Reverse : Motion.Forward);
                break;
        }
    }

    protected override void Fire(Vector target)
    {
        int sign = Direction.GetHorizontalSignal();
        Vector muzzle = motion == Motion.HighRecoil ? (32 * sign, -3) : (4 * sign, 16);
        Emit(Origin.RoundToFloor() + muzzle, (3 * sign, 0), 0, SnesObjectPoolController.X3EnemyProjectiles(Engine));
    }

    protected override Box GetProjectileHitbox(EnemyFrame frame) => new(-9, -4, 18, 8);
    protected override EnemyShot CreateShot(object settings) => Engine.Entities.Create<WalkBlasterShot>(settings);

    protected override void OnProjectileCreated(EnemyShot projectile)
    {
        projectile.ContactDamage = 1;
        PlayNativeSound(0x29, "Walk Blaster projectile launch");
    }

    // Preserve the event binding in older snapshots of generic EnemyShot.
    // New shots own their movement and contact windows in WalkBlasterShot.
    private static void AdvanceShot(Entity source)
    {
        var shot = (EnemyShot) source;
        int age = (int) shot.FrameCounter;
        shot.SetCurrentAnimationByName("Shot", (age / 2 & 1) * 6);
        shot.Animating = false;
        if (age == 64)
        {
            shot.ContactDamage = 0;
            shot.CheckTouchingEntities = false;
        }
        if (age >= 96)
        {
            // PostThinkEvent precedes physics. The final move occurs before removal.
            shot.Origin += shot.Velocity;
            shot.Kill();
        }
    }

    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        base.OnTakeDamagePost(attacker, damage);
        if (damage > 0 && Health <= 0)
        {
            dropRow = X3WeaponDrops.SelectRow(attacker, 2);
            pendingDeath = true;
            ContactDamage = 0;
        }
    }

    protected override bool OnBreak() => !pendingDeath && base.OnBreak();

    protected override void OnBroke()
    {
        WalkBlasterFragment.Emit(this);
        base.OnBroke();
    }

    protected override void DropItems() => X3WeaponDrops.Roll(Engine, Origin, dropRow);
}

public sealed class WalkBlasterFragment : X3ShatterPiece
{
    [Precache]
    internal static void Precache() { }

    // $07:E79A and $06:A73F select scripts 7 through 10 in assembly 59.
    internal static void Emit(WalkBlaster body) =>
        EmitPieces<WalkBlasterFragment>(body, [31, 32, 33, 34], randomOrientation: true);
}
