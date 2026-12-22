using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 USA $07:D82C..DBED. Reverses after hovering and reacts to a rise
/// in the number of player shots during the traverse.</summary>
public sealed class Tombort : ContentEnemy, IPlayerSolidContactSource
{
    public static EnemyDefinition Data { get; } = new(typeof(Tombort),
        new(EnemyMotion.Fly, EnemyAttack.Spread, Health: 18, Damage: 6, Speed: 2, Burst: 3), nativeAnimation: true)
    {
        // $06:C165. Unknown placements use the normal distance.
        PlacementParameters = (placement, origin) => new
        {
            Origin = origin,
            FlightTicks = placement switch { 1 => 48, 2 => 32, _ => 64 }
        }
    };
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public override int ControllerAge => age;
    public int FlightTicks { get; set; } = 64;

    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => Engine.DispatchPlayerBeforeActors;
    protected override bool AutomaticallyRetireOffscreen => false;

    private enum Phase { Hover, Fly, Open, Close, Fall, Defeat, Retire }
    private Direction contact;
    private byte dropRow;
    private bool shedParts;
    internal bool Linked => !shedParts && phase != Phase.Retire;
    public PlayerSolidContact GetPlayerSolidContact(Player player) =>
        player == Engine.Player ? new(contact) : default;

    private Phase phase;
    private int age, remaining, animationAge, playerShots;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<TombortShot>();
        Engine.CallPrecacheAction<TombortWing>();
        Engine.CallPrecacheAction<TombortDebris>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Direction = Engine.Player is { } player && player.Origin.X.Floor() >= Origin.X.Floor()
            ? Direction.RIGHT : Direction.LEFT;
        Velocity = (2 * Direction.GetHorizontalSignal(), 0);
        age = playerShots = 0;
        contact = Direction.NONE;
        dropRow = 5;
        shedParts = releasing = false;
        Hover();
        ShowPose();
        // $07:D889 requires both effect 1E records. Never run a partial body.
        if (!TombortWing.Attach(this, true) || !TombortWing.Attach(this, false))
            Retire();
    }

    private void Hover()
    {
        phase = Phase.Hover;
        remaining = 96;
        animationAge = 0;
    }

    protected override void UpdateController()
    {
        age++;
        contact = Direction.NONE;
        if (phase == Phase.Retire)
        {
            RetireForProximity();
            return;
        }
        if (phase == Phase.Defeat)
        {
            releasing = true;
            Break();
            return;
        }
        if (SpawnOnCameraColumn && age == 1)
        {
            Visible = false;
            return;
        }

        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        if (!Visible && KillOnOffscreen)
        {
            Retire();
            return;
        }

        // $07:D8F9 resolves X at the old position. Only riders receive the
        // difference of the two integer position words via $04:C07F.
        Vector start = Origin.RoundToFloor();
        var rider = ResolvePlatform();
        AdvanceAction();
        if (rider != null) rider.Origin += Origin.RoundToFloor() - start;
        if (Visible && OwnsWeaponCollisionPass)
            CheckOriginalWeapons();
        if (phase == Phase.Defeat || MarkedToRemove) return;
        animationAge++;
        ShowPose();
    }

    private void Retire()
    {
        phase = Phase.Retire;
        Visible = CheckTouchingEntities = false;
    }

    private Player ResolvePlatform()
    {
        if (!Visible || Engine.Player is not { Alive: true, Dying: false, IsCaptured: false, NoClip: false,
            CheckCollisionWithSolidSprites: true, MountedVehicle: null, PlayerSpawning: false, MarkedToRemove: false } player)
            return null;

        var box = player.Hitbox;
        var playerBox = new X3CapsuleCollisionControl.Rectangle(
            (short) (box.Center.X.Floor() - player.Origin.X.Floor()), (short) (box.Center.Y.Floor() - player.Origin.Y.Floor()),
            (byte) (box.Width.Floor() / 2), (byte) (box.Height.Floor() / 2));
        // $06:C15B has identical player and weapon rectangles. Bit 80
        // in +2C suppresses the crush request. No wall-jump probe follows.
        var overlap = X3CapsuleCollisionControl.Intersect(unchecked((ushort) Origin.X.Floor()), unchecked((ushort) Origin.Y.Floor()),
            new((short) (-2 * Direction.GetHorizontalSignal()), 1, 22, 8),
            unchecked((ushort) player.Origin.X.Floor()), unchecked((ushort) player.Origin.Y.Floor()), playerBox);
        var step = X3CapsuleCollisionControl.Resolve(overlap, suppressCrush: true);
        contact = step.PlayerFlags switch
        {
            1 => Direction.RIGHT, 2 => Direction.LEFT, 4 => Direction.DOWN, 8 => Direction.UP, _ => Direction.NONE
        };
        if (step.DeltaX != 0 || step.DeltaY != 0)
            player.Origin += (step.DeltaX, step.DeltaY);
        return step.Rider ? player : null;
    }

    private void AdvanceAction()
    {
        switch (phase)
        {
            case Phase.Hover:
                if (--remaining == 0)
                {
                    Direction = Direction == Direction.LEFT ? Direction.RIGHT : Direction.LEFT;
                    Velocity = (2 * Direction.GetHorizontalSignal(), (Engine.RNG.NextValue() & 1) == 0 ? 2 : 0);
                    remaining = FlightTicks;
                    phase = Phase.Fly;
                }
                break;
            case Phase.Fly:
                // $07:D9CB compares the active player-shot count before moving.
                int previous = playerShots;
                playerShots = Engine.Player is { } player
                    ? Engine.Entities.OfType<Weapon>().Count(w => (w.Alive || w.Spawning) && !w.MarkedToRemove &&
                        w.Shooter == player && w.BlocksWeaponSwitch)
                    : 0;
                if (playerShots > previous)
                {
                    phase = Phase.Open;
                    animationAge = 0;
                    break;
                }
                Origin += Velocity;
                if (--remaining == 0)
                    Hover();
                else if (remaining == FlightTicks / 2 && Velocity.Y > 0)
                    // $07:D9EF complements the native word rather than negating it.
                    Velocity = (Velocity.X, FixedSingle.FromSubpixels(-511));
                break;
            case Phase.Open:
                if (animationAge == 18)
                {
                    Fire(Origin);
                    phase = Phase.Close;
                    animationAge = 0;
                }
                break;
            case Phase.Close:
                if (animationAge == 24)
                    phase = Phase.Fly;
                break;
            case Phase.Fall:
                Velocity += (0, FixedSingle.FromSubpixels(0x40));
                var center = Hitbox.Center;
                var floor = X3ProjectileTerrain.Probe(Engine.World.ForegroundLayout, center, center + Velocity,
                    new Box(-22, -8, 44, 16), 0, risingOnEqualY: false, floorLookahead: 0);
                Origin += floor.Position - center;
                if (floor.Flags != 0)
                    phase = Phase.Defeat;
                break;
        }
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        if (damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X3, NativeWeaponIndex: var column }
            && column < X3EnemyDamageData.Receiver09.Length)
            return X3EnemyDamageData.Receiver09[column];
        return base.GetWeaponDamage(attacker, damage);
    }

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        base.OnDamaged(attacker, damage);
        if (damage <= 0) return;
        dropRow = X3WeaponDrops.SelectRow(attacker, 5);
        if (Health <= 0)
        {
            phase = Phase.Defeat;
            CheckTouchingEntities = false;
        }
        else if (attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X3, NativeWeaponIndex: 0x0A or 0x13 })
        {
            // $07:D939 clears both velocity words and detaches the wings.
            phase = Phase.Fall;
            Velocity = Vector.NULL_VECTOR;
            ShedParts();
            ShowPose();
        }
    }

    private void ShedParts()
    {
        shedParts = true;
        for (int i = 0; i < 4; i++) TombortDebris.Emit(this);
    }

    protected override bool OnBreak() => (phase != Phase.Defeat || releasing) && base.OnBreak();
    private bool releasing;

    protected override void OnExplode()
    {
        if (!releasing)
        {
            base.OnExplode();
            return;
        }
        // $02:D96D draws orientation before looking up each of the four
        // missing selectors (FF at $06:A71B). No shatter slots are used.
        for (int i = 0; i < 4; i++) Engine.RNG.NextValue();
        if (!shedParts) ShedParts();
        Engine.EmitX3SmallExplosion(Origin, GetType().FullName);
    }

    protected override void DropItems()
    {
        if (releasing) X3WeaponDrops.Roll(Engine, Origin, dropRow);
        else base.DropItems();
    }

    // Assembly $47 selectors 1, 9, 4 and 15. The final pose flag is read
    // before advancing the animation, including the tick a script is selected.
    private void ShowPose()
    {
        int frame = phase switch
        {
            Phase.Hover => (animationAge % 69) switch
            {
                < 8 => 16, < 14 => 17, < 49 => 16, < 55 => 17, < 63 => 16, _ => 17
            },
            Phase.Open => animationAge switch { < 6 => 19, < 12 => 5, < 18 => 6, _ => 7 },
            Phase.Close => animationAge switch { < 6 => 7, < 12 => 6, < 18 => 5, < 24 => 19, _ => 4 },
            _ => 4
        };
        SetCurrentAnimationByName("Original", frame);
        Animating = false;
    }

    protected override void DoPhysics()
    {
        // The controller consumes stored velocity only during flight.
    }

    protected override Box GetHitbox() => new(-20, -7, 44, 16);

    protected override void Fire(Vector target)
    {
        // $07:DA1A requests angles in descending slot order. $05:CA55
        // doubles the 8.8 vectors selected at $06:E18E.
        int sign = Direction.GetHorizontalSignal();
        Launch(818, 614);
        Launch(614, 818);
        Launch(248, 992);

        void Launch(int x, int y)
        {
            var muzzle = new Vector(Origin.X.Floor() - 12 * sign, Origin.Y.Floor() + 12);
            if (!X3ProjectileSlots.TryCreate(muzzle, out TombortShot shot)) return;
            shot.LaunchVelocity = (FixedSingle.FromSubpixels(sign * x), FixedSingle.FromSubpixels(y));
            shot.Spawn();
        }
    }
}

/// <summary>X3 projectile 0F, ordinary shot branch $05:CA55 and $05:CAE7.</summary>
public sealed class TombortShot : ContentEnemy, INativeProjectileContact
{
    public override EnemyDefinition Definition => Tombort.Data;
    public override bool UsesGenericController => false;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x0F;
    public override int ControllerPriority => SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    public override bool OwnsPlayerCollisionPass => true;
    protected override bool AutomaticallyRetireOffscreen => CameraEventSlotAddress == 0;
    private bool retiring, impact;
    public override int ControllerAge => (int) FrameCounter;

    [Precache]
    internal static void Precache()
    {
        // The parent owns the sheet.
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        retiring = impact = false;
        Health = ContactDamage = 2;
        HitResponse = HitResponse.IGNORE;
        Direction = Velocity.X < 0 ? Direction.LEFT : Direction.RIGHT;
        SetCurrentAnimationByName("Original", 15);
        Animating = false;
    }

    protected override Box GetHitbox() => new(-5, -4, 8, 8);

    protected override void UpdateController()
    {
        // $05:CADA only requests an explosion when mode 4 has a zero submode.
        if (retiring && impact) Engine.EmitX3SmallExplosion(Origin, GetType().FullName);
        if (!X3ProjectileSlots.BeginPass(this, CameraEventSlotAddress, retiring)) return;
        // $05:CAE7 submits the previous position before integrating.
        if (CameraEventSlotAddress != 0 && !X3ProjectileSlots.InDrawWindow(Origin))
        {
            X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
            return;
        }
        var center = Hitbox.Center;
        var terrain = X3ProjectileTerrain.Probe(Engine.World.ForegroundLayout, center, center + Velocity,
            new Box(-4, -4, 8, 8), 0);
        Origin += terrain.Position - center;
        if (terrain.Flags != 0)
        {
            if (CameraEventSlotAddress == 0)
                Engine.EmitX3SmallExplosion(Origin, GetType().FullName);
            else
                impact = true;
            X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
            return;
        }
        X3EnemyContact.CheckPlayer(this, Hitbox);
    }

    protected override void DoPhysics()
    {
    }

    protected override void DropItems()
    {
    }
}
