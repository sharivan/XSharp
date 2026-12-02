using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 USA $07:879F..8AA2: three-shot cannon sequence, near/far launch
/// variants and the subtype's optional jump/recovery sequence.</summary>
public sealed class NotorBanger : OriginalAnimatedEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(NotorBanger), new(EnemyMotion.Hop, EnemyAttack.Lob, Health: 9, Damage: 2), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    private byte mode, jumpPhase, timer, shots, distanceKind;
    private bool fired;
    private short vx, vy;
    protected override void InitializeOriginalControl()
    {
        mode = jumpPhase = distanceKind = shots = 0;
        timer = 30;
        fired = false;
        vx = vy = 0;
        FaceToPlayer();
        SetOriginalAnimation(0);
    }
    protected override void ThinkOriginalControl()
    {
        switch (mode)
        {
            case 0:
                FaceToPlayer();
                if (--timer == 0)
                {
                    distanceKind = Engine.Player is { } player && (player.Origin.X - Origin.X).Abs < 64 ? (byte) 1 : (byte) 0;
                    mode = 2;
                    SetOriginalAnimation(distanceKind + 1);
                }
                HoldGround();
                break;
            case 2:
                if ((OriginalAnimation.Flags & 128) != 0)
                {
                    mode = 4;
                    shots = 3;
                    fired = false;
                    SetOriginalAnimation(distanceKind + 8);
                }
                HoldGround();
                break;
            case 4:
                if ((OriginalAnimation.Flags & 128) != 0)
                {
                    if (shots == 0)
                    {
                        mode = 6;
                        fired = false;
                        SetOriginalAnimation(distanceKind + 3);
                    }
                    else if (fired)
                    {
                        fired = false;
                        shots--;
                    }
                }
                else if ((OriginalAnimation.Flags & 64) != 0 && !fired)
                {
                    fired = true;
                    FireNativeShot();
                }
                HoldGround();
                break;
            case 6:
                if ((OriginalAnimation.Flags & 128) != 0)
                {
                    if ((Subtype & 1) != 0)
                    {
                        mode = 8;
                        jumpPhase = 0;
                    }
                    else
                        ResetIdle(90);
                }
                HoldGround();
                break;
            case 8:
                Jump();
                break;
        }
        AdvanceOriginalAnimation();
    }
    private void HoldGround()
    {
        // The original checks the floor in every grounded shooting state and enters descent when it disappears.
        MoveOriginal(0, -0x40);
        if (!Landed)
        {
            vx = 0;
            vy = 0;
            mode = 8;
            jumpPhase = 4;
            SetOriginalAnimation(6);
        }
    }
    private void Jump()
    {
        switch (jumpPhase)
        {
            case 0:
                FaceToPlayer();
                vx = (short) (Direction.GetHorizontalSignal() * 0x200);
                vy = 0x400;
                jumpPhase = 2;
                SetOriginalAnimation(5);
                return;
            case 2:
                if ((OriginalAnimation.Flags & 128) != 0)
                {
                    jumpPhase = 4;
                    SetOriginalAnimation(6);
                    return;
                }
                break;
            case 6:
                if ((OriginalAnimation.Flags & 128) != 0)
                    ResetIdle(30);
                return;
        }
        vy -= 0x40;
        MoveOriginal(vx, vy);
        if (Landed)
        {
            vx = vy = 0;
            jumpPhase = 6;
            SetOriginalAnimation(7);
        }
        else
        {
            if (BlockedUp)
                vy = 0;
            if (BlockedLeft || BlockedRight)
                vx = 0;
        }
    }
    private void ResetIdle(byte delay)
    {
        mode = 0;
        timer = delay;
        SetOriginalAnimation(0);
    }
    private void FireNativeShot()
    {
        PlayNativeSound(0x58, "Notor Banger shot", deduplicate: false); // $0788A1.
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 8)
            return;
        var data = Definition.Art.OriginalAnimation;
        int index = ((Direction == Direction.RIGHT ? 2 : 0) + distanceKind) * 4;
        NotorBangerShot shot = Engine.Entities.Create<NotorBangerShot>();
        shot.Origin = Origin + ((short) data.Read(0x06BCE7 + index, false), (short) data.Read(0x06BCE9 + index, false));
        shot.LaunchX = (short) data.Read(0x06D13D + index, false);
        shot.LaunchY = (short) data.Read(0x06D13F + index, false);
        shot.Facing = Direction;
        shot.Spawn();
    }
    protected override Box GetHitbox()
    {
        return Shape(Definition, 0x06BCDD);
    }

    internal static Box Shape(EnemyDefinition definition, int pointer)
    {
        var data = definition.Art.OriginalAnimation;
        int x = (sbyte) data.Read(pointer, true), y = (sbyte) data.Read(pointer + 1, true);
        int width = data.Read(pointer + 2, true), height = data.Read(pointer + 3, true);
        return new Box(x - width, y - height, width * 2, height * 2);
    }
}

/// <summary>Native enemy-projectile 02 ($04:EA85..EB25), using the four original launch vectors.</summary>
internal sealed class NotorBangerShot : OriginalAnimatedEnemy
{
    public NotorBangerShot()
    {
    }
    public override EnemyDefinition Definition => NotorBanger.Data;
    public short LaunchX
    {
        get; set;
    }
    public short LaunchY
    {
        get; set;
    }
    public Direction Facing
    {
        get; set;
    }
    private short vy;
    [Precache]
    internal static void Precache()
    {
    }
    protected override void InitializeOriginalControl()
    {
        Health = 1;
        ContactDamage = 2;
        vy = LaunchY;
        Direction = Facing;
        CheckCollisionWithWorld = true;
        CheckCollisionWithSolidSprites = false;
        SetOriginalAnimation(11);
    }
    protected override void ThinkOriginalControl()
    {
        vy -= 0x40;
        MoveOriginal(LaunchX, vy);
        if (Landed || BlockedUp || BlockedLeft || BlockedRight)
        {
            OnExplode();
            Kill();
        }
    }
    protected override Box GetHitbox()
    {
        return NotorBanger.Shape(Definition, 0x06D133);
    }

    protected override Box GetCollisionBox()
    {
        return GetHitbox();
    }

    protected override void OnContactDamage(Player player)
    {
        base.OnContactDamage(player);
        OnExplode();
        Kill();
    }
}
