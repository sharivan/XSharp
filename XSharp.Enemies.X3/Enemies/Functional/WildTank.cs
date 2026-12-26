using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 $07:D011. A buried ambush or exposed tank followed by a patrol, volley and charge.</summary>
public sealed class WildTank : ContentEnemy, IX3WeaponTarget
{
    public static EnemyDefinition Data { get; } = new(typeof(WildTank),
        new(EnemyMotion.Patrol, EnemyAttack.Lob, Health: 18, Damage: 4, Speed: 0.5, Range: 64, Burst: 3),
        nativeAnimation: true)
    {
        PlacementParameters = (placement, origin) => new { Origin = origin, StartsBuried = placement == 0 }
    };
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public bool StartsBuried { get; set; }
    public override int ControllerAge => age;
    public int RoundsRemaining { get; private set; }

    private enum Phase { Buried, Emerge, Wait, Patrol, Aim, Raise, Fire, Reload, Lower, Charge }
    private Phase phase;
    private int age, ticks;
    private bool retiring, burning, pendingDeath;
    internal bool Exiting => pendingDeath || retiring;
    bool IX3WeaponTarget.Submitted => Visible;
    bool IX3WeaponTarget.ActiveForTargeting => Visible && !Exiting && phase != Phase.Buried;
    protected override bool AutomaticallyRetireOffscreen => false;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => Engine.DispatchPlayerBeforeActors;
    private List<EntityReference<WildTankShell>> shells = [];

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<WildTankShell>();
        Engine.CallPrecacheAction<X3MovementTrail>();
        Engine.CallPrecacheAction<WildTankFragment>();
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
        age = ticks = 0;
        retiring = burning = pendingDeath = false;
        (shells ??= []).Clear();
        RoundsRemaining = 3;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Velocity = Vector.NULL_VECTOR;
        FacePlayer();
        phase = StartsBuried ? Phase.Buried : Phase.Wait;
        Invincible = StartsBuried;
        ContactDamage = StartsBuried ? 0 : Data.Profile.Damage;
        Pose(2);
    }

    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics()
    {
        // $02:D7F3 and $02:D812 are invoked explicitly by individual actions.
    }

    protected override void UpdateController()
    {
        if (age == 0 && AttachLegacyAnimation())
            InitializeBody();

        age++;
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
        if (SpawnOnCameraColumn && age == 1)
        {
            Visible = false;
            return;
        }

        // $07:D0A0 keeps dispatching an invisible owner until the final
        // shell has actually released its record, including the exit tick.
        shells.RemoveAll(reference => reference.Target is not { Alive: true, MarkedToRemove: false });
        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        if (!Visible && KillOnOffscreen && shells.Count == 0)
        {
            retiring = true;
            CheckTouchingEntities = false;
            return;
        }

        AdvanceAction();
        if (Visible && phase != Phase.Buried)
        {
            // $06:C101 uses a smaller radius for player contact than for weapons.
            var center = Origin + (2 * Direction.GetHorizontalSignal(), 0);
            X3EnemyContact.CheckPlayer(this, new Box(center, (-14, -17), (14, 17)));
        }

        // $07:D0BD reads +39 after the action and before the weapon pass.
        // The byte stays set until a different shell overwrites it.
        if (burning)
        {
            if (Health <= 3)
            {
                QueueDefeat();
                Health = 0;
                return;
            }
            Health -= 3;
        }
        if (Visible && OwnsWeaponCollisionPass && phase != Phase.Buried)
            CheckFirstX3Weapon();
    }

    internal void ReceiveShell(bool activated) => burning = activated;

    protected override Box GetHitbox() => new((-2, 0), (-16, -17), (16, 17));

    public override BombReaction ParasiticBombReaction => BombReaction.Anchor;

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        if (phase == Phase.Buried) return 0;
        if (damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X3, NativeWeaponIndex: var column } &&
            column < X3EnemyDamageData.Receiver04.Length)
        {
            byte value = X3EnemyDamageData.Receiver04[column];
            return value == 0x84 ? 0 : value;
        }
        return base.GetWeaponDamage(attacker, damage);
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage) =>
        !Exiting && phase != Phase.Buried && base.OnTakeDamage(attacker, ref damage);

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        base.OnDamaged(attacker, damage);
        if (damage > 0 && Health <= 0) QueueDefeat();
    }

    private void QueueDefeat()
    {
        pendingDeath = true;
        ContactDamage = 0;
    }

    protected override bool OnBreak() => !pendingDeath && base.OnBreak();

    protected override void OnBroke()
    {
        WildTankFragment.EmitBody(this);
        base.OnBroke();
    }

    protected override void DropItems() => X3WeaponDrops.Roll(Engine, Origin, 0);

    private static int DustPhase => (Engine.Player?.X3LogicCounter ?? unchecked((byte)Engine.FrameCounter)) & 15;

    private void EmitDust(int x) => X3MovementTrail.Emit(this, x, 12, riseSpeed: 80);

    private void AdvanceAction()
    {
        ticks++;
        switch (phase)
        {
            case Phase.Buried:
                if (Engine.Player is not { Alive: true } player)
                    return;
                int distance = player.Origin.X.Floor() - Origin.X.Floor();
                if (distance is < -16 or >= 16)
                    return;
                Invincible = false;
                ContactDamage = Data.Profile.Damage;
                Velocity = (0, FixedSingle.FromSubpixels(-32));
                Enter(Phase.Emerge, 2);
                break;

            case Phase.Emerge:
                Origin += Velocity;
                // $07:D3E8 and $06:C117 use alternating groups of offsets.
                if (DustPhase == 0)
                {
                    EmitDust(0);
                    EmitDust(8);
                    EmitDust(-8);
                }
                else if (DustPhase == 8)
                {
                    EmitDust(12);
                    EmitDust(5);
                    EmitDust(-5);
                    EmitDust(-12);
                }
                // The out-of-table selector $19 already has the end bit set.
                // Keep the last valid pose on its single transition update.
                Pose(RaisingFrame(ticks % 14));
                if (ticks == 81)
                {
                    Velocity = Vector.NULL_VECTOR;
                    Enter(Phase.Wait, 2);
                }
                break;

            case Phase.Wait:
                if (ticks != 60)
                    return;
                FacePlayer();
                Velocity = (FixedSingle.FromSubpixels(Direction.GetHorizontalSignal() * 128), 0);
                Enter(Phase.Patrol, 0);
                break;

            case Phase.Patrol:
                Origin += Velocity;
                Pose(ticks / 4 % 3);
                if (PathBlocked())
                {
                    Turn();
                    Velocity = (-Velocity.X, 0);
                    return;
                }
                if (shells.Count >= 2 || Engine.Player is not { Alive: true } target ||
                    System.Math.Abs(target.Origin.X.Floor() - Origin.X.Floor()) >= 64)
                    return;
                RoundsRemaining = 3;
                FacePlayer();
                phase = Phase.Aim;
                break;

            case Phase.Aim:
                Enter(Phase.Raise, 2);
                break;

            case Phase.Raise:
                Pose(RaisingFrame(ticks));
                if (ticks == 9)
                    StartFiring();
                break;

            case Phase.Fire:
                Pose(FiringFrame(ticks));
                if (ticks == 24)
                    Fire(Origin);
                if (ticks == 62)
                {
                    RoundsRemaining--;
                    Enter(Phase.Reload, 5);
                }
                break;

            case Phase.Reload:
                if (ticks == 48)
                {
                    if (RoundsRemaining != 0)
                        StartFiring();
                    else
                        Enter(Phase.Lower, 5);
                }
                break;

            case Phase.Lower:
                Pose(7 - RaisingFrame(ticks));
                if (ticks == 9)
                {
                    Velocity = (2 * Direction.GetHorizontalSignal(), 0);
                    Enter(Phase.Charge, 0);
                }
                break;

            case Phase.Charge:
                // $07:D28B skips the probe and integration while +34 is nonzero.
                // At expiry INC keeps the probe active on every following update.
                if (ticks >= 70)
                {
                    if (PathBlocked())
                    {
                        Turn();
                        Enter(Phase.Wait, 2);
                        return;
                    }
                    Origin += Velocity;
                }
                if (DustPhase == 0) EmitDust(-16 * Direction.GetHorizontalSignal());
                Pose(ticks / 2 % 3);
                break;
        }
    }

    private void StartFiring()
    {
        FacePlayer();
        Enter(Phase.Fire, 5);
    }

    private void FacePlayer()
    {
        if (Engine.Player is { } player)
            Direction = player.Origin.X.Floor() < Origin.X.Floor() ? Direction.LEFT : Direction.RIGHT;
    }

    private void Turn() => Direction = Direction == Direction.LEFT ? Direction.RIGHT : Direction.LEFT;

    private bool PathBlocked()
    {
        // $07:D379..D3C6 samples the leading tread, independently of the contact box.
        int x = Origin.X.Floor() + (Velocity.X < 0 ? -20 : 20);
        int y = Origin.Y.Floor();
        int Tile(int dy) => (int) (Engine.World.ForegroundLayout.GetMapFrom(
            new Vector(x, y + dy) + Consts.WORLD_OFFSET)?.CollisionData ?? 0) & 0x7F;
        return Tile(5) != 0 || Tile(19) <= 2;
    }

    protected override void Fire(Vector target)
    {
        var muzzle = new Vector(Origin.X.Floor() + (Direction == Direction.RIGHT ? -4 : 3), Origin.Y.Floor() - 33);
        if (!X3ProjectileSlots.TryCreate(muzzle, out WildTankShell shell)) return;
        shell.Tank = Engine.Entities.GetReferenceTo(this);
        shell.Facing = Direction;
        // $06:D28F is indexed by the rounds left before recoil completes.
        int vx = RoundsRemaining switch { 3 => 672, 2 => 592, _ => 512 };
        shell.LaunchVelocity = (FixedSingle.FromSubpixels(Direction == Direction.RIGHT ? vx : ~vx), -5);
        shell.Spawn();
        shells.Add(Engine.Entities.GetReferenceTo(shell));
    }

    private void Enter(Phase next, int frame)
    {
        phase = next;
        ticks = 0;
        Pose(frame);
    }

    private void Pose(int frame)
    {
        SetCurrentAnimationByName("Original", frame);
        Animating = false;
    }

    private static int RaisingFrame(int elapsed) => elapsed switch
    {
        < 2 => 2, < 5 => 3, < 9 => 4, _ => 5
    };

    // Assembly $29 selector 04 at $3F:9519. Only the one-tick frame at +24
    // raises the fire flag. Later repetitions of the same pose are recoil.
    private static int FiringFrame(int elapsed) => elapsed switch
    {
        < 4 => 5, < 7 => 6, < 10 => 7, < 20 => 8, < 24 => 11,
        25 or 30 or 31 or >= 38 and < 41 or >= 50 and < 54 => 9,
        27 or 34 or 35 or >= 44 and < 47 or >= 58 and < 62 => 10,
        _ => 5
    };
}

// $02:D9C0 takes selectors directly, without randomizing the orientation.
public sealed class WildTankFragment : X3ShatterPiece
{
    [Precache]
    internal static void Precache() { }

    internal static void EmitBody(WildTank tank) => EmitPieces<WildTankFragment>(tank, [19, 20, 21, 22]);
    internal static void EmitShell(WildTankShell shell) => EmitPieces<WildTankFragment>(shell, [17, 18]);
}
