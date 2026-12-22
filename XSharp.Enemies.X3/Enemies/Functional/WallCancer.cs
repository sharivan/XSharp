using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Shared playback for Wall Cancer and its projectiles. Assembly 24 selectors
/// 0..8 at $3F:921D use simple loops. Only the crawl loops drive displacement.</summary>
public abstract class WallCancerSprite : ContentEnemy
{
    private static readonly int[][] Poses =
    [
        [0], [1, 2, 3, 0], [3, 2, 1, 0],
        [0, 4, 5, 6, 7], [0, 4, 5, 6, 7],
        [8, 9, 8, 10], [9, 11, 10, 12],
        [8, 9, 8, 10, 8, 9, 8, 10, 12, 10, 11, 9, 12, 10, 11, 9,
         13, 14, 13, 15, 13, 14, 13, 15, 17, 15, 16, 14, 17, 15, 16, 14],
        [17, 15, 16, 14]
    ];

    public override EnemyDefinition Definition => WallCancer.Data;
    public override bool UsesGenericController => false;
    private int age;
    public override int ControllerAge => age;
    public int AnimationSelector { get; private set; }
    public int AnimationTicks { get; private set; }
    protected int PoseIndex { get; private set; }
    protected bool LastPose => PoseIndex == Poses[AnimationSelector].Length - 1;

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        age = 0;
        Velocity = Vector.NULL_VECTOR;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
    }

    protected override void DoPhysics() { }
    protected void MoveShot() => base.DoPhysics();
    protected override bool ClearHorizontalVelocityOnBlockedMotion => false;
    protected override Vector IntegratePhysicsVelocity(bool landed, bool blockedUp) => Velocity;
    public override FixedSingle GetGravity() => 0;

    protected void PlayPose(int selector)
    {
        AnimationSelector = selector;
        PoseIndex = 0;
        ApplyPose();
    }

    protected void AdvancePose()
    {
        age++;
        if (--AnimationTicks != 0) return;
        PoseIndex = LastPose ? 0 : PoseIndex + 1;
        ApplyPose();
    }

    private void ApplyPose()
    {
        AnimationTicks = AnimationSelector switch
        {
            0 => 16,
            1 or 2 => PoseIndex switch { 0 => 8, 2 => 10, _ => 9 },
            3 => 4,
            _ => 2
        };
        SetCurrentAnimationByName("Original", Poses[AnimationSelector][PoseIndex]);
        Animating = false;
    }

    protected bool HasTerrain(int x, int y) =>
        ((byte)(Engine.World.ForegroundLayout.GetMapFrom(Origin + (x, y) + Consts.WORLD_OFFSET)?.CollisionData ?? 0) & 0x7F) != 0;
}

/// <summary>X3 event 0E, $07:ACC1..B02F. Tests the player's held charge at the
/// end of a step. An ordinary cycle alternates two different paired attacks.</summary>
public sealed class WallCancer : WallCancerSprite
{
    public static EnemyDefinition Data { get; } = new(typeof(WallCancer),
        new(EnemyMotion.Crawl, EnemyAttack.Lob, Health: 12, Damage: 2), nativeAnimation: true)
    {
        PlacementParameters = (variant, origin) => new { Origin = origin, WallOnLeft = variant != 0 }
    };

    public bool WallOnLeft { get; set; }
    public bool Descending { get; private set; }
    public int AttackStage { get; private set; }
    public int AttackTicks { get; private set; }
    private enum Phase { Crawl, Horizontal, Vertical, Charged }
    private Phase phase;
    public int ActionCode => (int)phase * 2;
    private int stepsToAttack, stepsToTurn;
    private bool moved, nextHorizontal;
    private enum Exit { None, Offscreen, Defeated, Effects }
    private Exit exit;
    internal bool Exiting => exit != Exit.None;
    protected override bool AutomaticallyRetireOffscreen => false;
    public override bool OwnsWeaponCollisionPass => Engine.DispatchPlayerBeforeActors;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<WallCancerShot>();
        Engine.CallPrecacheAction<WallCancerFragment>();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Direction = WallOnLeft ? Direction.RIGHT : Direction.LEFT;
        exit = Exit.None;
        phase = Phase.Crawl;
        AttackStage = AttackTicks = 0;
        moved = nextHorizontal = false;
        Descending = true;
        stepsToAttack = 4;
        stepsToTurn = 6;
        PlayPose(2);
    }

    protected override void UpdateController()
    {
        // $07:AD6F gives defeat its own dispatch before releasing the body.
        switch (exit)
        {
            case Exit.Offscreen:
                RetireForProximity();
                return;
            case Exit.Defeated:
                Visible = CheckTouchingEntities = false;
                EmitDefeat();
                exit = Exit.Effects;
                return;
            case Exit.Effects:
                Break();
                return;
        }
        if (SpawnOnCameraColumn && FrameCounter == 0) return;
        if (X3EnemyVisibility.BeginRetirement(this, Engine.Camera, 32, out bool submitted))
        {
            exit = Exit.Offscreen;
            return;
        }
        AdvancePose();
        AdvanceAttack();
        if (submitted && OwnsWeaponCollisionPass) CheckOriginalWeapons();
    }

    private void AdvanceAttack()
    {
        // $07:AD95 and $07:AE4F read $0A2F (+57), not the held button or phase.
        bool charging = Engine.Player is { } player &&
            (player.NativeWeaponChargeCounter is byte counter ? counter != 0 : player.PressingShot);
        if (phase == Phase.Crawl)
        {
            Crawl(charging);
            return;
        }

        // $07:AE47..AEAD. An early release skips to the final recovery.
        // The two orbs can still take the ordinary shot path on this update.
        if (phase == Phase.Charged && AttackStage < 2 && !charging)
        {
            AttackStage = 3;
            AttackTicks = 48;
            PlayPose(0);
            return;
        }
        if (--AttackTicks != 0) return;
        if (AttackStage == 0)
        {
            if (phase == Phase.Horizontal)
                SpawnPair(WallCancerShot.Pattern.Horizontal);
            else
                Fire(Origin);
            AttackStage = 1;
            AttackTicks = 48;
            PlayPose(3);
        }
        else if (AttackStage == 1 && phase == Phase.Charged)
        {
            AttackStage = 2;
            AttackTicks = 90;
            PlayPose(4);
        }
        else if (AttackStage == (phase == Phase.Charged ? 2 : 1))
        {
            AttackStage++;
            AttackTicks = 48;
            PlayPose(0);
        }
        else
        {
            AttackStage = 0;
            phase = Phase.Crawl;
            nextHorizontal = !nextHorizontal;
            PlayPose(Descending ? 2 : 1);
        }
    }

    private void Crawl(bool charging)
    {
        // $07:AEAE. Apply each nonzero displacement only on its first tick.
        if (!LastPose && !moved)
        {
            int amount = PoseIndex == 2 ? 4 : 2;
            Origin += (0, Descending ? amount : -amount);
            moved = true;
        }
        if (AnimationTicks != 1) return;
        moved = false;
        if (!LastPose) return;

        int ahead = Descending ? 24 : -24;
        if (HasTerrain(0, ahead) || !HasTerrain(WallOnLeft ? -10 : 10, ahead) || --stepsToTurn == 0)
        {
            Descending = !Descending;
            stepsToTurn = 6;
            PlayPose(Descending ? 2 : 1);
        }

        if (charging)
        {
            phase = Phase.Charged;
            AttackTicks = 48;
        }
        else
        {
            if (--stepsToAttack != 0) return;
            stepsToAttack = 4;
            phase = nextHorizontal ? Phase.Horizontal : Phase.Vertical;
            AttackTicks = 1;
        }
        PlayPose(0);
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        if (damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X3, NativeWeaponIndex: var column } &&
            column < X3EnemyDamageData.Receiver05.Length)
        {
            byte response = X3EnemyDamageData.Receiver05[column];
            return response == 0x84 ? 0 : response;
        }
        return base.GetWeaponDamage(attacker, damage);
    }

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        base.OnDamaged(attacker, damage);
        if (Health <= 0 && damage > 0)
        {
            exit = Exit.Defeated;
            ContactDamage = 0;
        }
    }

    protected override bool OnBreak() => exit != Exit.Defeated && base.OnBreak();

    private void EmitDefeat()
    {
        // $07:AFE1 rolls before the explosion, explicitly requests 23 again,
        // then $07:AFBA draws the four orientations.
        X3WeaponDrops.Roll(Engine, Origin, 10);
        base.OnExplode();
        PlayNativeSound(0x23, "Wall Cancer defeat");
        WallCancerFragment.Emit(this);
    }

    protected override void OnExplode()
    {
        if (exit == Exit.None) EmitDefeat();
    }

    protected override void DropItems() { }

    // $06:BD5B, local center (-7, 0) and 16px radii.
    protected override Box GetHitbox() => new(-23, -16, 32, 32);

    protected override void Fire(Vector target)
    {
        SpawnPair(phase == Phase.Charged ? WallCancerShot.Pattern.Charged : WallCancerShot.Pattern.Vertical);
        PlayNativeSound(0x47, "Wall Cancer volley");
    }

    private void SpawnPair(WallCancerShot.Pattern pattern)
    {
        for (int i = 0; i < 2; i++)
        {
            var muzzle = pattern == WallCancerShot.Pattern.Vertical
                ? Origin : Origin + (Direction.GetHorizontalSignal() * 23, i == 0 ? -8 : 9);
            if (!X3ProjectileSlots.TryCreate(muzzle, out WallCancerShot shot)) return;
            shot.Owner = Engine.Entities.GetReferenceTo(this);
            shot.Facing = Direction;
            shot.Attack = pattern;
            shot.Second = i != 0;
            shot.Spawn();
        }
    }
}

public sealed class WallCancerFragment : X3ShatterPiece
{
    [Precache]
    internal static void Precache() { }

    // $06:A6D7 selects 09, 0D, 10 and 0C in assembly 24.
    internal static void Emit(WallCancer body) =>
        EmitPieces<WallCancerFragment>(body, [18, 22, 25, 21], randomOrientation: true);
}

/// <summary>X3 projectile 06, $13:D2AC..D587. The parent only controls waiting
/// orbs. A released shot survives the body and uses its own collision budget.</summary>
public sealed class WallCancerShot : WallCancerSprite, INativeProjectileContact
{
    public enum Pattern { Horizontal, Charged, Vertical }
    public Pattern Attack { get; set; }
    public Direction Facing { get; set; }
    public bool Second { get; set; }
    public EntityReference<WallCancer> Owner { get; set; }
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 6;
    public override int ControllerPriority => SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    private bool retiring;
    protected override bool AutomaticallyRetireOffscreen => CameraEventSlotAddress == 0;

    private enum State { Waiting, Armed, Flying, Fading }
    private State state;
    private int timer, bounces;
    private bool powered;
    public bool Released => state != State.Waiting;
    public int FadeTicks => state == State.Fading ? timer : 0;

    [Precache]
    internal static void Precache() { }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Direction = Facing;
        Health = 1;
        ContactDamage = 4;
        HitResponse = HitResponse.IGNORE;
        CheckCollisionWithWorld = Attack != Pattern.Vertical;
        retiring = false;
        state = State.Waiting;
        bounces = 4;
        powered = false;
        timer = Attack == Pattern.Charged ? 48 : 0;
        PlayPose(5);
    }

    protected override void UpdateController()
    {
        if (!X3ProjectileSlots.BeginPass(this, CameraEventSlotAddress, retiring)) return;
        // $13:D33E checks the draw window before motion except during fade.
        if (CameraEventSlotAddress != 0 && state != State.Fading && !X3ProjectileSlots.InDrawWindow(Origin))
        {
            X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
            return;
        }
        switch (state)
        {
            case State.Waiting:
                if (Owner?.Target is not { Alive: true, MarkedToRemove: false, Exiting: false } owner)
                {
                    X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
                    return;
                }
                WaitForRelease(owner.AttackStage);
                break;
            case State.Armed:
                LaunchHorizontal(false);
                break;
            case State.Flying:
                if (Attack == Pattern.Vertical) FollowWall();
                else Bounce();
                break;
            case State.Fading:
                if (timer == 0)
                {
                    X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
                    return;
                }
                Visible = timer % (timer >= 32 ? 2 : timer >= 16 ? 4 : 8) == 0 &&
                    X3ProjectileSlots.InDrawWindow(Origin);
                timer--;
                break;
        }
        if (!MarkedToRemove) AdvancePose();
    }

    private void WaitForRelease(int stage)
    {
        if (Attack == Pattern.Charged)
        {
            if (stage == 3)
            {
                if (timer != 0) state = State.Armed;
                else LaunchHorizontal(true);
            }
            else if (timer != 0)
            {
                if (--timer == 0) PlayPose(7);
            }
            else if (LastPose) PlayPose(8);
            return;
        }
        if (stage != 2) return;
        if (Attack == Pattern.Vertical)
        {
            state = State.Flying;
            Velocity = (0, Second ? -3 : 3);
            PlayPose(6);
        }
        else state = State.Armed;
    }

    private void LaunchHorizontal(bool charged)
    {
        powered = charged;
        state = State.Flying;
        ContactDamage = charged ? 8 : 4;
        Velocity = (Facing.GetHorizontalSignal() * (charged ? 5 : 3), 0);
        PlayPose(charged ? 8 : 6);
    }

    private void FollowWall()
    {
        Origin += Velocity;
        int ahead = Second ? -9 : 9;
        if (HasTerrain(0, ahead) || !HasTerrain(-11 * Facing.GetHorizontalSignal(), ahead))
        {
            state = State.Fading;
            timer = 48;
        }
    }

    private void Bounce()
    {
        Vector before = Velocity;
        MoveShot();
        bool vertical = before.Y < 0 && BlockedUp || before.Y > 0 && Landed;
        bool horizontal = before.X < 0 ? BlockedLeft : BlockedRight;
        if (!vertical && !horizontal) return;
        if (bounces == 4 && (powered || !vertical))
        {
            // $06:D1C7 selects a direction in $06:E18E. The arithmetic
            // half-step rounds a negative odd X down before addition.
            int x = before.X > 0 ? -457 : 457, y = Second ? 228 : -228;
            int whole = powered ? 2 : 1;
            Velocity = (FixedSingle.FromSubpixels(whole * x + (x >> 1)),
                FixedSingle.FromSubpixels(whole * y + (y >> 1)));
        }
        else
            Velocity = vertical ? new Vector(before.X, -before.Y) : new Vector(-before.X, before.Y);
        if (--bounces == 0) X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
    }

    protected override Box GetHitbox() => new(-7, -7, 14, 14);
    protected override Box GetCollisionBox() => GetHitbox();
    protected override void DropItems() { }
}
