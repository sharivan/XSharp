using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Direct X2 USA $02:B952..BCBC adaptation: walking, obstacle reaction,
/// retreating jumps and animation-controlled fire. Frame-selected flame contact ignites gas pipes.</summary>
public sealed class Morgun : OriginalAnimatedEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Morgun), new(EnemyMotion.Patrol, EnemyAttack.Aimed, Health: 1, Damage: 1, Speed: 0.5), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    private byte mode, substate, timer, shotIndex, aim;
    private bool willFire;
    private short vx, vy;
    private ushort jumpY;
    public FixedSingle DeathPlaneY { get; set; } = 0x4F0;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    protected override void InitializeOriginalControl()
    {
        mode = substate = timer = 0;
        vx = vy = 0;
        Direction = (Subtype & 64) != 0 ? Direction.RIGHT : Direction.LEFT;
        SetOriginalAnimation(8);
    }
    protected override void ThinkOriginalControl()
    {
        if (Origin.Y >= DeathPlaneY)
        {
            OnExplode();
            Kill();
            return;
        }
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
    private void Walk()
    {
        AdvanceOriginalAnimation();
        int sign = Direction.GetHorizontalSignal() * (substate == 6 ? -1 : 1);
        vx = (short) (vx + sign * 0x10);
        vy = (short) (vy - 8);
        MoveOriginal(vx, vy);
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
                Walk();
                if (Landed)
                {
                    mode = 4;
                    substate = 0;
                }
                else if (BlockedLeft || BlockedRight)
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
                MoveOriginal(vx, vy);
                if (BlockedLeft || BlockedRight)
                {
                    Direction = Direction.Oposite();
                    if (!Landed)
                    {
                        vx = (short) -vx;
                        break;
                    }
                }
                else if (!Landed)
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
    private byte AimCode()
    {
        Vector delta = (Engine.Player?.Origin ?? Origin) - Origin;
        int angle = (int) System.Math.Round(System.Math.Atan2((double) delta.X, -(double) delta.Y) * 16 / System.Math.PI) & 31;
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
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 8)
        {
            shotIndex += 2;
            return;
        }
        var data = Definition.Art.OriginalAnimation;
        int angle = (aim + (Direction == Direction.RIGHT ? -shotIndex : shotIndex)) & 31;
        int x = (short) data.Read(0x06C891 + shotIndex, false), y = (short) data.Read(0x06C895 + shotIndex, false);
        Vector muzzle = Origin + (Direction == Direction.RIGHT ? x : -x, y);
        MorgunFlame shot = Engine.Entities.Create<MorgunFlame>();
        shot.Origin = muzzle;
        shot.Facing = Direction.Oposite();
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
        if (width == 0 || height == 0)
            return false;
        int x = (sbyte) data.Read(pointer, true), y = (sbyte) data.Read(pointer + 1, true);
        if (Direction == Direction.RIGHT)
            x = -x;
        return (Origin + new Box(x - width, y - height, width * 2, height * 2)).IsOverlaping(target);
    }
}

/// <summary>X2 enemy-projectile 0E, $15:FA1F..FA83. Uses Morgun script 5's
/// flame-only frames 28..31, rather than a full-body firing pose.</summary>
internal sealed class MorgunFlame : OriginalAnimatedEnemy
{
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
        Invincible = true;
        HitResponse = HitResponse.IGNORE;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        SetOriginalAnimation(5);
    }
    protected override void ThinkOriginalControl()
    {
        if (--remaining == 0)
        {
            Kill();
            return;
        }
        AdvanceOriginalAnimation();
        MoveOriginal(NativeX, NativeY);
        Visible = remaining >= 30 || (Engine.FrameCounter & 1) != 0;
    }
    protected override Box GetHitbox()
    {
        return new(-4, -5, 8, 8); // $06:DF25 = 00,FF,04,04,00.
    }
}
