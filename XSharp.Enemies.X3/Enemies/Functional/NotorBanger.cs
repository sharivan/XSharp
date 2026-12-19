using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X3;

/// <summary>X3 USA $07:879F..8AA2: three-shot cannon sequence, near/far launch
/// variants and optional jump/recovery sequence.</summary>
public sealed class NotorBanger : OriginalAnimatedEnemy, IX3LegacyPlacement
{
    void ISerializableListener.OnDeserialized(Serializer serializer) =>
        IX3LegacyPlacement.Restore(this, GetConfigurationValue<object?>, SetConfigurationValue<object>);

    public static EnemyDefinition Data { get; } = new(typeof(NotorBanger),
        new(EnemyMotion.Hop, EnemyAttack.Lob, Health: 9, Damage: 2), nativeAnimation: true)
    {
        // $07:88CB tests bit zero when the recoil script finishes.
        PlacementParameters = (source, origin) => new { Origin = origin, JumpsAfterVolley = (source & 1) != 0 }
    };

    public bool JumpsAfterVolley
    {
        get => GetConfigurationValue(nameof(JumpsAfterVolley), false);
        set => SetConfigurationValue(nameof(JumpsAfterVolley), value);
    }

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
        FaceAndMeasurePlayer();
        SetOriginalAnimation(0);
    }
    // $02:E13F faces right for a tie. Both targeting helpers use integer position words.
    private short? FaceAndMeasurePlayer()
    {
        if (Engine.Player is not { } player)
            return null;
        short dx = unchecked((short) (player.Origin.X.Floor() - Origin.X.Floor()));
        Direction = dx < 0 ? Direction.LEFT : Direction.RIGHT;
        return dx;
    }

    protected override void ThinkOriginalControl()
    {
        switch (mode)
        {
            case 0:
                short? dx = FaceAndMeasurePlayer();
                if (--timer == 0)
                {
                    // $07:8861 calls $02:DA99 with radius 64. Only the left edge is inclusive.
                    distanceKind = dx is >= -64 and < 64 ? (byte) 1 : (byte) 0;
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
                    break; // $07:88A8 returns through the launch helper, bypassing $07:89D4.
                }
                HoldGround();
                break;
            case 6:
                if ((OriginalAnimation.Flags & 128) != 0)
                {
                    if (JumpsAfterVolley)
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
        // $07:89D4 switches to descent when the floor disappears.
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
                FaceAndMeasurePlayer();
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
    private bool retiring;
    [Precache]
    internal static void Precache()
    {
    }
    protected override void InitializeOriginalControl()
    {
        Health = 1;
        ContactDamage = 2;
        vy = LaunchY;
        retiring = false;
        KillOnOffscreen = false;
        Direction = Facing;
        CheckCollisionWithWorld = true;
        CheckCollisionWithSolidSprites = false;
        SetOriginalAnimation(11);
    }
    protected override void ThinkOriginalControl()
    {
        // $04:EAE6 tests the projectile origin before gravity. An out-of-range
        // projectile takes the silent $04:EB17 -> $02:D933 path on the next tick.
        if (retiring)
        {
            Kill();
            return;
        }
        int x = Origin.X.Floor() - Engine.Camera.Left.Floor();
        int y = Origin.Y.Floor() - Engine.Camera.Top.Floor();
        if (x is < -64 or >= 320 || y is < -64 or >= 288)
        {
            retiring = true;
            return;
        }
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
