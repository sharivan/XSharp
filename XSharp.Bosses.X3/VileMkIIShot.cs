using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>Armor projectiles $2E and pilot projectiles $2B.</summary>
public sealed class VileMkIIShot : Enemy, INativeProjectileContact, IPlayerSolidContactSource
{
    private EntityReference<VileMkII> owner;
    private NativeSpriteAnimation animation = new();
    private VileAttack attack;
    private int index, timer, phase, angle, presses;
    private Keys last;
    private PlayerSolidContact wall;
    public PlayerSolidContact GetPlayerSolidContact(Player player) =>
        Alive && !MarkedToRemove && player == Engine.Player ? wall : default;
    private Vector trailOrigin;
    private bool Armored => attack is VileAttack.Bomb or VileAttack.Pulse;
    public override OriginalGame SoundGame => OriginalGame.X3;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => Armored ? (byte)0x2E : (byte)0x2B;
    public byte? ShieldResponse => null;
    public bool ExcludeFromShieldScan => false;
    public override bool OwnsWeaponCollisionPass => true;
    public override int ControllerPriority => CameraEventSlotAddress == 0
        ? -1 : SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);

    [Precache]
    internal static void Precache() { }

    internal static void Fire(VileMkII boss, VileAttack attack, int index, Vector? origin = null)
    {
        if (!X3BossProjectiles.TryCreate(origin ?? boss.Origin, out VileMkIIShot shot)) return;
        shot.owner = Engine.Entities.GetReferenceTo(boss);
        shot.attack = attack;
        shot.index = index;
        shot.SpriteSheetName = (shot.Armored ? VileMkII.Armor : VileMkII.Pilot) + ".Shot";
        shot.Spawn();
        // Entity.Spawn resets Direction. Keep the launch facing through
        // deferred activation even if the pilot turns before OnSpawn.
        shot.Direction = boss.Direction;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        // $04:CB31 is the player contact pass, not a weapon scan.
        HitResponse = HitResponse.IGNORE;
        int sign = Direction == Direction.RIGHT ? 1 : -1;
        switch (attack)
        {
            case VileAttack.Punch:
                // $39:AE7A: an invisible, ten-update punch at +/-60.
                Visible = false;
                ContactDamage = 4;
                timer = 10;
                InitializeHealth(4);
                return;
            case VileAttack.Bomb:
                ContactDamage = 16;
                Velocity = (sign * (1 + 2 * index), -6);
                Select(0);
                break;
            case VileAttack.Pulse:
                ContactDamage = 10 - 2 * index;
                Velocity = (4 * sign, 0);
                // $05:B717 submits only the two orbiting effects for small pulses.
                Visible = index < 2;
                Select(6 + index);
                VilePulseOrb.Attach(this, index, false);
                VilePulseOrb.Attach(this, index, true);
                break;
            case VileAttack.Fireball:
                ContactDamage = 4;
                PlaceWithoutCollision(Origin + (-4 * sign, 16));
                Velocity = (0, 3);
                Select(0);
                break;
            case VileAttack.Bullet:
                ContactDamage = 2;
                PlaceWithoutCollision(Origin + (-8 * sign, -8));
                Velocity = X3BossProjectiles.DirectionVector(Aim());
                Select(9);
                break;
            case VileAttack.Snare:
                ContactDamage = 0;
                if (index < 0)
                {
                    // $39:B28D adds a fixed offset before aiming. Mirroring
                    // it can put the seed outside the camera on the left.
                    PlaceWithoutCollision(Origin + (14, 2));
                    Velocity = X3BossProjectiles.DirectionVector(Aim()) / 2;
                    Select(5);
                }
                else
                {
                    Velocity = X3BossProjectiles.DirectionVector(index);
                    phase = 2;
                    Select(6);
                }
                break;
        }
        InitializeHealth(attack == VileAttack.Snare ? 4 : ContactDamage);
        ShowPose();
    }

    private int Aim() => NativeAim32.SelectX1((ushort)Origin.X.Floor(), (ushort)Origin.Y.Floor(),
        (ushort)Engine.Player.Origin.X.Floor(), (ushort)Engine.Player.Origin.Y.Floor());
    private void Select(int selector) =>
        animation.Set(Armored ? 0x3FC1F2 : 0x3FBF9A, selector, VileMkII.Read);
    private void ShowPose()
    {
        SetCurrentAnimationByName("Original", (Armored ? 43 : 16) + animation.Frame);
        Animating = false;
    }
    protected override void DoPhysics() { }
    protected override void DropItems() { }

    protected override void OnDeath()
    {
        if (attack == VileAttack.Snare && phase == 3 && owner?.Target is { } boss && !boss.Control.Holding)
            Engine.Player?.ReleaseCaptureIntoFall(boss);
        base.OnDeath();
    }

    protected override Box GetHitbox() => attack switch
    {
        VileAttack.Bomb when phase == 2 => new(-6, -40, 12, 80),
        VileAttack.Bomb => new(-6, -42, 12, 18),
        VileAttack.Pulse => index switch
        {
            0 => new(-20, -36, 40, 72), 1 => new(-16, -32, 32, 64),
            2 => new(-16, -28, 32, 56), _ => new(-12, -24, 24, 48)
        },
        VileAttack.Fireball when phase == 2 => new(-12, -26, 24, 52),
        VileAttack.Fireball when phase == 3 => new(-10, -41, 20, 66),
        VileAttack.Punch => new((Direction == Direction.RIGHT ? 60 : -60) - 20, -8, 40, 24),
        VileAttack.Snare => new(-6, -8, 12, 16),
        _ => new(-6, -6, 12, 12)
    };
    protected override Box GetCollisionBox() => GetHitbox();

    private bool InAttackRange()
    {
        // $39:AF5C submits the flame but never branches on +$0E.
        // $39:B20C only checks it for the free snare fragments.
        if (attack == VileAttack.Fireball || attack == VileAttack.Snare && phase != 2)
            return true;
        var camera = Engine.WorldCameraLeftTop;
        if (attack == VileAttack.Pulse && index >= 2)
            return unchecked((ushort)(Origin.X.Floor() - camera.X.Floor() + 64)) < 384 &&
                unchecked((ushort)(Origin.Y.Floor() - camera.Y.Floor() + 64)) < 352;
        return X3ProjectileWindow.Contains(Origin, camera);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (owner?.Target is not { Alive: true, MarkedToRemove: false } boss || !boss.Control.Fighting ||
            !InAttackRange())
        {
            Kill();
            return;
        }
        var player = Engine.Player;
        if (attack == VileAttack.Punch)
        {
            var target = player.MountedVehicle ?? player;
            if (X3BusterControl.Intersects(Hitbox, target.Hitbox))
                Hurt(target, ContactDamage);
            if (--timer == 0) Kill();
            return;
        }
        var point = Origin - boss.Room;
        bool end = (animation.Flags & 128) != 0;
        switch (attack)
        {
            case VileAttack.Bomb:
                if (phase == 0)
                {
                    Velocity += new Vector(0, FixedSingle.FromSubpixels(64));
                    PlaceWithoutCollision(Origin + Velocity);
                    if (Origin.X <= boss.Room.X + 22 || Origin.X >= boss.Room.X + boss.Control.RoomWidth - 22) { Kill(); return; }
                    if (Origin.Y >= boss.Room.Y + 160)
                    {
                        PlaceWithoutCollision(new Vector(Origin.X, boss.Room.Y + 160));
                        Velocity = Vector.NULL_VECTOR;
                        phase = 1;
                        Select(1);
                    }
                }
                else if (phase == 1 && end) phase = 2;
                if (phase == 2)
                {
                    // $05:B65E..B68E tests the live owner distance each
                    // visit. A ram breaks each pillar as it reaches it.
                    if (System.Math.Abs(boss.Origin.X.Floor() - Origin.X.Floor()) < 40)
                    {
                        Engine.EmitX3SmallExplosion(PixelOrigin, GetType().FullName);
                        Kill();
                        return;
                    }
                    // The solid branch never calls $04:B94A. Retain pose
                    // $15 rather than following selector 1's backward jump.
                    wall = X3BossPlatform.Resolve(Origin, Origin, 6, 40);
                    return;
                }
                break;
            case VileAttack.Pulse:
            case VileAttack.Bullet:
                PlaceWithoutCollision(Origin + Velocity);
                break;
            case VileAttack.Fireball:
                if (phase == 0 && point.Y >= 186)
                {
                    PlaceWithoutCollision(new Vector(Origin.X, boss.Room.Y + 168));
                    Velocity = Vector.NULL_VECTOR;
                    phase = 1;
                    Select(1);
                }
                else if (phase == 1 && end)
                {
                    int sign = player.Origin.X > Origin.X ? 1 : -1;
                    Direction = sign == 1 ? Direction.RIGHT : Direction.LEFT;
                    // $39:AFAD selects $0200 in the fortress and $0400 in Doppler II.
                    Velocity = ((boss.Control.Fortress ? 2 : 4) * sign, 0);
                    trailOrigin = Origin;
                    phase = 2;
                    Select(2);
                }
                else if (phase == 2 && (point.X <= 28 || point.X >= boss.Control.RoomWidth - 28))
                {
                    Velocity = (0, -4);
                    phase = 3;
                    Select(3);
                }
                PlaceWithoutCollision(Origin + Velocity);
                // $39:B07B ends the wall climb on ceiling contact.
                if (phase == 3 && (Origin.Y <= boss.Room.Y ||
                    Engine.World.ForegroundLayout.GetMapFrom(Origin + (0, -41) + Consts.WORLD_OFFSET)
                        ?.CollisionData.IsSolid() == true))
                {
                    Kill();
                    return;
                }
                if (phase == 2 && System.Math.Abs((Origin.X - trailOrigin.X).Floor()) >= 32)
                {
                    VileFlameTrail.Leave(trailOrigin, Direction);
                    trailOrigin = Origin;
                }
                break;
            case VileAttack.Snare:
                if (phase == 0)
                {
                    PlaceWithoutCollision(Origin + Velocity);
                    if (end) { angle = (Aim() - 4) & 31; phase = 1; }
                }
                else if (phase == 1)
                {
                    if (timer == 5) { Kill(); return; }
                    Fire(boss, VileAttack.Snare, (angle + 2 * timer++) & 31, Origin);
                }
                else if (phase == 2)
                {
                    PlaceWithoutCollision(Origin + Velocity);
                    // $39:B227 checks the target, not the pilot's animation.
                    // A distant pellet may arrive after his landing.
                    if (boss.Control.Phase is not (VilePhase.Grab or VilePhase.Release) &&
                        X3BusterControl.Intersects(Hitbox, player.Hitbox) && player.TryCapture(boss))
                    {
                        phase = 3;
                        timer = 30;
                        last = player.PhysicalKeys;
                        Velocity = Vector.NULL_VECTOR;
                        Select(7);
                    }
                }
                else
                {
                    if (player.CaptureOwner != boss || boss.Control.Holding) { Kill(); return; }
                    PlaceWithoutCollision(player.Origin);
                    if ((player.PhysicalKeys & ~last) != 0) presses++;
                    last = player.PhysicalKeys;
                    if (--timer == 0)
                    {
                        if (presses >= 8) { player.ReleaseCaptureIntoFall(boss); Kill(); return; }
                        timer = 30;
                        presses = 0;
                    }
                }
                break;
        }
        animation.Advance(0x3F0000, VileMkII.Read);
        ShowPose();
        if (attack == VileAttack.Snare && phase != 2 || attack == VileAttack.Bomb && phase != 1) return;
        if (ContactDamage == 0) return;
        var victim = player.MountedVehicle ?? player;
        if (X3BusterControl.Intersects(Hitbox, victim.Hitbox)) Hurt(victim, ContactDamage);
    }
}

/// <summary>$05:B76D links two small effects to each pulse. $01:FD2F
/// integrates their previous velocities before testing both endpoints.</summary>
public sealed class VilePulseOrb : Sprite
{
    private EntityReference<VileMkIIShot> pulse;
    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;
    protected override byte? OriginalObjectQueue => (byte)(vy < 0 ? 2 : 8);
    private int vx, vy, dx, dy, limit;
    private NativeSpriteAnimation animation = new();

    [Precache]
    internal static void Precache() { }

    internal static void Attach(VileMkIIShot parent, int variant, bool odd)
    {
        var pool = Engine.UseOriginalObjectSlots
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40) : null;
        if (pool is { Pool.HasFree: false } || !Engine.Entities.TryCreate<VilePulseOrb>(out var reference)) return;
        var orb = reference.Target;
        orb.pulse = Engine.Entities.GetReferenceTo(parent);
        orb.Origin = parent.Origin + (odd ? -8 : 8, 0);
        orb.limit = (6 - variant) * 256;
        orb.vy = odd ? orb.limit : -orb.limit;
        orb.dx = odd ? 32 : -32;
        orb.dy = -orb.limit / 8;
        orb.Spawn();
        orb.Direction = parent.Direction;
        if (pool != null)
        {
            if (!pool.TryReserveUntilDeath(orb, out var slot)) { orb.Kill(); return; }
            orb.Origin = slot.ApplyFractions(orb.Origin);
        }
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = VileMkII.Armor + ".Shot";
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        animation.Set(0x3FC1F2, 8, VileMkII.Read);
        ShowPose();
    }

    private void ShowPose()
    {
        SetCurrentAnimationByName("Original", 43 + animation.Frame);
        Animating = false;
    }

    protected override void DoPhysics() { }
    protected override void OnThink()
    {
        base.OnThink();
        if (pulse?.Target is not { Alive: true, MarkedToRemove: false }) { Kill(); return; }
        int drift = Direction == Direction.RIGHT ? 4 : -4;
        PlaceWithoutCollision(Origin + new Vector(drift + FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(vy)));
        if (vx == (dx > 0 ? 256 : -256)) dx = -dx;
        else vx += dx;
        if (vy == (dy > 0 ? limit : -limit)) dy = -dy;
        else vy += dy;
        animation.Advance(0x3F0000, VileMkII.Read);
        ShowPose();
    }
}

/// <summary>$39:B035 allocates a short-lived effect, outside the projectile slots.</summary>
public sealed class VileFlameTrail : Sprite
{
    private NativeSpriteAnimation animation = new();

    [Precache]
    internal static void Precache() { }

    internal static void Leave(Vector origin, Direction direction)
    {
        if (!Engine.Entities.TryCreate<VileFlameTrail>(out var reference)) return;
        var trail = reference.Target;
        trail.Origin = origin;
        trail.Direction = direction;
        trail.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = VileMkII.Pilot + ".Shot";
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        animation.Set(0x3FBF9A, 4, VileMkII.Read);
        SetCurrentAnimationByName("Original", 16 + animation.Frame);
        Animating = false;
    }

    protected override void DoPhysics() { }
    protected override void OnThink()
    {
        base.OnThink();
        if ((animation.Flags & 128) != 0) { Kill(); return; }
        animation.Advance(0x3F0000, VileMkII.Read);
        SetCurrentAnimationByName("Original", 16 + animation.Frame);
        Animating = false;
    }
}
