using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

/// <summary>Direct X2 USA $02:B952..BCBC adaptation: walking, obstacle reaction,
/// retreating jumps and animation-controlled fire. Frame-selected flame contact ignites gas pipes.</summary>
public sealed class Morgun : OriginalAnimatedEnemy, IX2LegacyPlacement
{
    void ISerializableListener.OnDeserialized(Serializer serializer) =>
        IX2LegacyPlacement.Restore(this, serializer, GetConfigurationValue<object?>, SetConfigurationValue<object>);

    public static EnemyDefinition Data { get; } = new(typeof(Morgun), new(EnemyMotion.Patrol, EnemyAttack.Aimed, Health: 1, Damage: 1, Speed: 0.5), nativeAnimation: true)
    {
        PlacementParameters = (source, origin) => new
        {
            Origin = origin,
            StartsRight = (source & 0x40) != 0
        }
    };

    public override EnemyDefinition Definition => Data;
    [field: NamedSnapshotOnly]
    public bool StartsRight { get; set; }
    private byte mode, substate, timer, shotIndex, aim;
    private bool willFire;
    private short vx, vy;
    private ushort jumpY;
    [NamedSnapshotOnly] private byte body;
    public FixedSingle DeathPlaneY { get; set; } = 0x4F0;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    protected override void OnBroke()
    {
        // $00:DB5C leaves the placement consumed on defeat. A live actor
        // retiring through $00:DB4B can still re-enter its camera column.
        if (SpawnOnCameraColumn)
            Respawnable = false;
        base.OnBroke();
    }

    protected override void InitializeOriginalControl()
    {
        mode = substate = timer = 0;
        vx = vy = 0;
        body = 0;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Direction = StartsRight ? Direction.RIGHT : Direction.LEFT;
    }
    protected override void ThinkOriginalControl()
    {
        // $02:B952..B976 returns after initialization. The first mode
        // dispatch ($B98B) and action draw ($BC0F) run on the next visit.
        if (ControllerAge == 1 && mode == 0)
            return;
        if (Origin.Y >= DeathPlaneY)
        {
            OnExplode();
            Kill();
            return;
        }
        // $B984 sets, but never clears, the facing bit of the saved
        // placement. $BC62 latches the body before the script advances.
        if (StartsRight)
            Direction = Direction.RIGHT;
        body = (byte)(Definition.Art.OriginalAnimation.Read(0x06C7F7 + (OriginalAnimation.Flags & 15), true) & 15);
        CheckTouchingEntities = ControllerAge > 2;
        switch (mode)
        {
            case 0:
                RetreatVelocity();
                vx = (short) -vx;
                ChooseAction();
                break;
            case 2:
                WalkControl();
                break;
            case 4:
                JumpControl();
                break;
            case 6:
                FireControl();
                break;
        }
    }
    private void ChooseAction()
    {
        willFire = (Engine.RNG.NextValue() & 15) < 4;
        mode = 2;
        substate = 0;
        SetOriginalAnimation(8);
    }
    private void RetreatVelocity()
    {
        vx = Direction == Direction.RIGHT ? (short) -0x80 : (short) 0x80;
        vy = -0x200;
    }
    private int BodyByte(int index) => Definition.Art.OriginalAnimation.Read(0x06C805 + 10 * body + index, true);

    protected override Box GetHitbox()
    {
        if (ControllerAge < 2) return base.GetHitbox();
        int x = (sbyte)BodyByte(0), y = (sbyte)BodyByte(1), width = BodyByte(2), height = BodyByte(3);
        return new Box(x - width, y - height, 2 * width, 2 * height);
    }

    protected override Box GetCollisionBox()
    {
        if (ControllerAge < 2) return base.GetCollisionBox();
        int x = (sbyte)BodyByte(5), y = (sbyte)BodyByte(6), width = BodyByte(7), height = BodyByte(8);
        return new Box(x - width, y - height, 2 * width, 2 * height);
    }

    private CollisionData Sample(int x, int y) => (CollisionData)CollisionAt((x, y));

    // Only the approach and the airborne step enter $08:CD5E. The
    // descriptor's second half is independent of its damage bounds.
    private byte MoveBody(bool sweep)
    {
        Velocity = (FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
        var next = Origin + Velocity;
        if (!sweep)
        {
            Origin = next;
            return 0;
        }
        var terrain = new X2TerrainSweep(-Direction.GetHorizontalSignal() * (sbyte)BodyByte(5),
            (sbyte)BodyByte(6), BodyByte(7), BodyByte(8), BodyByte(9));
        Origin = terrain.Resolve(Origin, next, -vy, Sample, out byte contacts);
        return contacts;
    }

    private byte Walk()
    {
        AdvanceOriginalAnimation();
        int sign = Direction.GetHorizontalSignal() * (substate == 6 ? -1 : 1);
        vx = (short) (vx + sign * 0x10);
        // $00:D957 and $00:D974 both add $1E to native Y speed.
        vy = (short) (vy + 8);
        return MoveBody(substate == 2);
    }
    private void WalkControl()
    {
        switch (substate)
        {
            case 0:
                Walk();
                if (CollisionAt(Origin + (Direction.GetHorizontalSignal() * 32, 24)) == 0x3B)
                {
                    SetOriginalAnimation(willFire ? 10 : 9);
                    substate = 2;
                }
                break;
            case 2:
                byte contacts = Walk();
                if ((contacts & 4) != 0)
                {
                    mode = 4;
                    substate = 0;
                }
                else if ((contacts & 3) != 0)
                {
                    SetOriginalAnimation(willFire ? 1 : 0);
                    substate = 4;
                }
                break;
            case 4:
                AdvanceOriginalAnimation();
                if ((OriginalAnimation.Flags & 64) != 0)
                    break;
                if (willFire)
                {
                    SetOriginalAnimation(2);
                    timer = 30;
                    mode = 6;
                    substate = 0;
                }
                else
                {
                    substate = 6;
                    RetreatVelocity();
                }
                break;
            case 6:
                Walk();
                if ((OriginalAnimation.Flags & 128) != 0)
                {
                    Direction = Direction.Oposite();
                    ChooseAction();
                }
                break;
        }
    }
    private void JumpControl()
    {
        switch (substate)
        {
            case 0:
                vx = Direction == Direction.RIGHT ? (short) -0x200 : (short) 0x200;
                vy = 0x380;
                jumpY = (ushort) Origin.Y.Floor();
                timer = 30;
                substate = 2;
                SetOriginalAnimation(6);
                break;
            case 2:
                AdvanceOriginalAnimation();
                if (--timer == 0)
                {
                    SetOriginalAnimation(11);
                    substate = 4;
                }
                break;
            case 4:
                AdvanceOriginalAnimation();
                vy = (short) (vy - 0x40);
                byte contacts = MoveBody(true);
                if ((contacts & 3) != 0)
                {
                    Direction = Direction.Oposite();
                    if ((contacts & 4) == 0)
                    {
                        vx = (short) -vx;
                        break;
                    }
                }
                else if ((contacts & 4) == 0)
                {
                    if (vy < 0 && (ushort) Origin.Y.Floor() >= jumpY)
                    {
                        mode = substate = 0;
                    }
                    break;
                }
                SetOriginalAnimation(7);
                substate = 6;
                break;
            case 6:
                AdvanceOriginalAnimation();
                if ((OriginalAnimation.Flags & 128) != 0)
                    substate = 0;
                break;
        }
    }
    private void FireControl()
    {
        switch (substate)
        {
            case 0:
                if (--timer == 0)
                {
                    SetOriginalAnimation(3);
                    aim = AimCode();
                    shotIndex = 0;
                    substate = 2;
                }
                AdvanceOriginalAnimation();
                break;
            case 2:
                AdvanceOriginalAnimation();
                if ((OriginalAnimation.Flags & 128) != 0)
                {
                    SetOriginalAnimation(4);
                    substate = 4;
                }
                else if ((OriginalAnimation.Flags & 1) != 0)
                    FireOne();
                break;
            case 4:
                AdvanceOriginalAnimation();
                if ((OriginalAnimation.Flags & 128) != 0)
                {
                    SetOriginalAnimation(2);
                    timer = 15;
                    substate = 6;
                }
                break;
            case 6:
                if (--timer == 0)
                {
                    RetreatVelocity();
                    Direction = Direction.Oposite();
                    ChooseAction();
                }
                else
                    AdvanceOriginalAnimation();
                break;
        }
    }
    // Fold the five reachable steps per octant as in X2 $06:B04F.
    private static byte AimOctant(int index)
    {
        int angle = index & 7;
        if ((index & 8) != 0)
            angle = 8 - angle;
        if ((index & 16) != 0)
            angle = 16 - angle;
        if ((index & 32) != 0)
            angle = -angle;
        return (byte) (angle & 31);
    }
    private byte AimCode()
    {
        // $02:BB29 / $02:BB39 call $08:DD6A with whole pixel coordinates.
        Vector target = Engine.Player?.Origin ?? Origin;
        int angle = NativeAim32.Select(unchecked((ushort) Origin.X.Floor()), unchecked((ushort) Origin.Y.Floor()),
            unchecked((ushort) target.X.Floor()), unchecked((ushort) target.Y.Floor()), AimOctant);
        if (Direction == Direction.RIGHT)
        {
            if (angle == 0)
                return 30;
            if (angle == 16)
                return 22;
            if ((angle & 16) == 0)
                angle = ((angle ^ 15) + 1) | 16;
        }
        else if ((angle & 16) != 0)
            angle = ((angle & 15) ^ 15) + 1;
        return (byte) Definition.Art.OriginalAnimation.Read(0x06C899 + angle, true);
    }
    private void FireOne()
    {
        PlayNativeSound(0x39, "Morgun flame shot"); // $02BB83, before projectile allocation.
        IX2ProjectileSlotSource? pool = Engine.CurrentGame == OriginalGame.X2 && Engine.UseOriginalObjectSlots
            ? X2EnemyFactories.EnsureDispatcher(Engine) : null;
        if (pool is { HasFreeProjectileSlot: false } || !Engine.Entities.TryCreate<MorgunFlame>(out var reference))
        {
            shotIndex += 2;
            return;
        }
        var data = Definition.Art.OriginalAnimation;
        int angle = (aim + (Direction == Direction.RIGHT ? -shotIndex : shotIndex)) & 31;
        int x = (short) data.Read(0x06C891 + shotIndex, false), y = (short) data.Read(0x06C895 + shotIndex, false);
        // $02:BBAD flips the facing bit before signing the muzzle offset.
        Direction facing = Direction.Oposite();
        Vector muzzle = Origin + (facing == Direction.RIGHT ? x : -x, y);
        var shot = reference.Target;
        shot.Reserve(pool, muzzle);
        shot.Facing = facing;
        shot.NativeX = (short) data.Read(0x06F324 + angle * 4, false);
        shot.NativeY = (short) data.Read(0x06F326 + angle * 4, false);
        shot.Spawn();
        shotIndex += 2;
    }
    public bool HasFlameContact(Box target)
    {
        if (!Alive || MarkedToRemove)
            return false;
        var data = Definition.Art.OriginalAnimation;
        int selector = data.Read(0x06C7F7 + (OriginalAnimation.Flags & 15), true) >> 4;
        int pointer = 0x06C84B + selector * 5;
        int width = data.Read(pointer + 2, true), height = data.Read(pointer + 3, true);
        int x = (sbyte) data.Read(pointer, true), y = (sbyte) data.Read(pointer + 1, true);
        if (Direction == Direction.RIGHT)
            x = -x;
        // $08:D865 compares integer centers against the sum of radii.
        // Equality counts, even for the horizontal segment at $06:C891.
        int cx = Origin.X.Floor() + x;
        int cy = Origin.Y.Floor() + y;
        return cx + width >= target.Left.Floor() && cx - width <= target.Right.Floor() &&
            cy + height >= target.Top.Floor() && cy - height <= target.Bottom.Floor();
    }
}

/// <summary>X2 enemy-projectile 0E, $15:FA1F..FA83. Uses Morgun script 5's
/// flame-only frames 28..31.</summary>
internal sealed class MorgunFlame : OriginalAnimatedEnemy, INativeProjectileContact
{
    [NamedSnapshotOnly] private SnesObjectSlot slot;
    [NamedSnapshotOnly] private bool submitted;
    public OriginalGame ProjectileGame => OriginalGame.X2;
    public byte NativeProjectileId => 0x0E;
    public override int ControllerPriority => slot.Address == 0 ? 0 : -100 + (slot.Address - 0x1318) / 64;
    public override bool OwnsPlayerCollisionPass => slot.Address != 0;
    public override bool OwnsWeaponCollisionPass => true;

    internal void Reserve(IX2ProjectileSlotSource? pool, Vector origin)
    {
        if (pool != null && !pool.ReserveProjectile(this, out slot))
            throw new InvalidOperationException("Morgun projectile slot changed during reservation.");
        Origin = slot.Address == 0 ? origin : slot.ApplyFractions(origin.RoundToFloor());
    }

    public MorgunFlame()
    {
    }
    public override EnemyDefinition Definition => Morgun.Data;
    public Direction Facing
    {
        get; set;
    }
    public short NativeX
    {
        get; set;
    }
    public short NativeY
    {
        get; set;
    }
    private byte remaining;
    [Precache]
    internal static void Precache()
    {
    }
    protected override void InitializeOriginalControl()
    {
        Direction = Facing;
        Health = ContactDamage = 3;
        remaining = 90;
        submitted = false;
        if (slot.Address != 0)
            KillOnOffscreen = CheckTouchingEntities = Visible = false;
        Invincible = true;
        HitResponse = HitResponse.IGNORE;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        SetOriginalAnimation(5);
    }
    protected override void ThinkOriginalControl()
    {
        bool native = slot.Address != 0;
        if (native && ControllerAge == 1) return; // $15:FA1F only sets up the record.
        int left = native ? Engine.Camera.Left.Floor() : 0;
        int top = native ? Engine.Camera.Top.Floor() : 0;
        if (native && X2ActorCulling.IsOutsideCamera(Origin.X.Floor(), Origin.Y.Floor(), left, top))
        {
            Kill();
            return;
        }
        if (--remaining == 0)
        {
            Kill();
            return;
        }
        AdvanceOriginalAnimation();
        MoveOriginal(NativeX, NativeY);
        if (!native)
        {
            Visible = remaining >= 30 || (Engine.FrameCounter & 1) != 0;
            return;
        }
        // $15:FA6C uses the previous eligibility before the draw check.
        if (submitted && Engine.Player is { Alive: true } player &&
            Hitbox.RoundOriginToFloor().IsOverlaping(player.Hitbox.RoundOriginToFloor()))
            Hurt(player, ContactDamage);
        bool request = remaining >= 30 || (ILogicClockSource.GetTick(this) & 1) != 0;
        if (request)
            submitted = X2ActorCulling.IsInsideDrawWindow(Origin.X.Floor(), Origin.Y.Floor(), left, top);
        Visible = request && submitted;
    }
    protected override Box GetHitbox()
    {
        return new(-5, -4, 8, 8); // $06:DF25, center (-1,0) before facing.
    }
}
