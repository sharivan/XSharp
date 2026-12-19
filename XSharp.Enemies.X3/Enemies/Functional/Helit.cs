using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 USA $07:A90A..AC33. Height crossings or a horizontal approach lead
/// to two missile releases, animation-driven reloading and an accelerating exit.</summary>
public sealed class Helit : OriginalAnimatedEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Helit),
        new(EnemyMotion.Fly, EnemyAttack.Horizontal, Health: 5, Damage: 2, Burst: 2), nativeAnimation: true)
    {
        PlacementParameters = (variant, origin) => new { Origin = origin, HorizontalApproach = (variant & 0x80) != 0 }
    };
    public override EnemyDefinition Definition => Data;
    public bool HorizontalApproach { get; set; }

    private enum Phase { Approach, Reload, Escape }
    private Phase phase;
    private int countdown, reloadDelay, shots;
    private short vx, vy;
    private byte accelerationY;
    private int accelerationX;
    private bool braking;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<HelitMissile>();
    }

    protected override void InitializeOriginalControl()
    {
        X3LegacyAnimation.Attach(this, GetConfigurationValue<object?>, SetConfigurationValue<object>);
        phase = Phase.Approach;
        countdown = 64;
        shots = reloadDelay = accelerationX = accelerationY = 0;
        braking = false;
        vx = 0;
        vy = -0x130;
        CheckCollisionWithWorld = true;
        CheckCollisionWithSolidSprites = false;
        FaceTarget();
        StoreVelocity();
        SetOriginalAnimation(6);
    }

    protected override Box GetHitbox() => new(0, 0, -16, -16, 32, 32); // $06:BD47
    protected override Box GetCollisionBox() => new(0, 0, -16, 18, 32, 8); // $06:BD51

    private void FaceTarget()
    {
        if (Engine.Player is { } player)
            Direction = player.Origin.X.Floor() < Origin.X.Floor() ? Direction.LEFT : Direction.RIGHT;
    }

    private void StoreVelocity()
    {
        Velocity = (FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
    }

    protected override void ThinkOriginalControl()
    {
        if (OriginalAnimation == null)
        {
            // Older Helit bodies derived directly from ContentEnemy, with no script cursor.
            OriginalAnimation = new();
            InitializeOriginalControl();
        }
        switch (phase)
        {
            case Phase.Approach:
                if (HorizontalApproach)
                    ApproachHorizontally();
                else
                    SeekHeight();
                break;
            case Phase.Reload:
                Reload();
                break;
            case Phase.Escape:
                Escape();
                break;
        }
        StoreVelocity();
        AdvanceOriginalAnimation();
    }

    private void MoveApproach()
    {
        MoveOriginal(vx, vy);
        if (vy < 0 && Landed)
            vy = (short)-vy;
    }

    private void SeekHeight()
    {
        MoveApproach();
        FaceTarget();
        var player = Engine.Player;
        if (countdown > 0)
            countdown--;
        else
        {
            countdown = 64;
            vy = player != null && Origin.Y.Floor() + 12 >= player.Origin.Y.Floor() ? (short)0x130 : (short)-0x130;
        }

        // $07:AB2F accepts both -1 and 0. A second consecutive match after
        // reloading counts even when the player never left this two-row band.
        if (player != null && Origin.Y.Floor() + 12 - player.Origin.Y.Floor() is -1 or 0)
            ReleaseMissile();
    }

    private void ApproachHorizontally()
    {
        if (shots != 0)
        {
            if (countdown > 0)
                countdown--;
            else
                ReleaseMissile();
            return;
        }

        MoveApproach();
        var player = Engine.Player;
        if (countdown != 0)
        {
            FaceTarget();
            if (--countdown == 0)
            {
                vy = 0;
                vx = player != null && Origin.X.Floor() < player.Origin.X.Floor() ? (short)0x160 : (short)-0x160;
            }
            return;
        }

        // $02:DA99 with Y=$60 tests [-96,96) after moving, with facing locked.
        if (player != null && player.Origin.X.Floor() - Origin.X.Floor() is >= -96 and < 96)
        {
            countdown = 32;
            ReleaseMissile();
        }
    }

    private void ReleaseMissile()
    {
        shots++;
        phase = Phase.Reload;
        reloadDelay = 2;
        Fire(Origin);
    }

    protected override void Fire(Vector target)
    {
        PlayNativeSound(0x13, "Helit missile shot");
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 8)
            return;
        HelitMissile shot = Engine.Entities.Create<HelitMissile>();
        // $07:ABEC copies the integer coordinates, facing and separate turn-height byte.
        shot.Origin = (Origin.X.Floor(), Origin.Y.Floor() + 10);
        shot.DropBeforeTurn = HorizontalApproach;
        shot.HeightVariant = (byte)(HorizontalApproach && shots == 2 ? 1 : 0);
        shot.Facing = Direction;
        shot.Spawn();
    }

    private void Reload()
    {
        if (reloadDelay > 0)
        {
            if (--reloadDelay == 0)
                SetOriginalAnimation(0);
            return;
        }
        if ((OriginalAnimation.Flags & 0x80) == 0)
            return;
        SetOriginalAnimation(6);
        if (shots < 2)
        {
            phase = Phase.Approach;
            return;
        }
        phase = Phase.Escape;
        CheckCollisionWithWorld = false;
        countdown = 40;
        vx = vy = 0;
        if (HorizontalApproach)
        {
            FaceTarget();
            accelerationX = 48;
        }
        else
            accelerationY = 16;
    }

    private void Escape()
    {
        if (countdown > 0)
        {
            countdown--;
            return;
        }

        int sign = HorizontalApproach ? Direction.GetHorizontalSignal() : 0;
        vx += (short)(sign * (braking ? -accelerationX : accelerationX));
        vy += accelerationY;
        // $02:D736/$02:D753 integrate before $07:AB65 caps stored speeds.
        MoveOriginal(vx, vy);
        if (HorizontalApproach && !braking && --accelerationX == 0)
        {
            accelerationX = 8;
            braking = true;
        }
        accelerationY++;
        vy = (short)System.Math.Min((int)vy, 0x200);
        vx = (short)(sign * System.Math.Clamp(sign * vx, 0, 0x200));
    }
}

/// <summary>X3 USA $04:EEF5..F02D. The missile falls before turning in the high-bit
/// variant; normal missiles select lateral motion without a preceding movement tick.
/// Weapon damage tables, native slot limits and explosion helpers remain engine adapters.</summary>
internal sealed class HelitMissile : OriginalAnimatedEnemy
{
    public HelitMissile()
    {
    }
    public override EnemyDefinition Definition => Helit.Data;
    public Direction Facing
    {
        get; set;
    }
    public bool DropBeforeTurn { get; set; }
    // The original copies parent byte $35 separately from its event subtype.
    public byte HeightVariant
    {
        get; set;
    }
    private bool lateral;
    private byte lifetime;
    private short vx;
    [Precache]
    internal static void Precache()
    {
    }
    protected override void InitializeOriginalControl()
    {
        Health = ContactDamage = 3;
        Direction = Facing;
        CheckCollisionWithWorld = true;
        CheckCollisionWithSolidSprites = false;
        lateral = false;
        lifetime = 120;
        vx = 0;
        Velocity = (0, 1);
        SetOriginalAnimation(2);
    }
    protected override void ThinkOriginalControl()
    {
        if (lateral)
        {
            if (--lifetime == 0)
            {
                Kill();
                return;
            }
            MoveOriginal(vx, 0);
            CheckTerrainContact();
        }
        else
        {
            if (DropBeforeTurn)
            {
                MoveOriginal(0, -0x100);
                CheckTerrainContact();
                if (MarkedToRemove)
                    return;
                // $04:EF9E..EFEF: unsigned native Y comparison, after this tick's descent.
                if (Engine.Player is not { } player || (ushort)(Origin.Y.Floor() + (HeightVariant == 0 ? 0 : 24)) < (ushort)player.Origin.Y.Floor())
                {
                    AdvanceOriginalAnimation();
                    return;
                }
            }
            vx = (short) (Direction.GetHorizontalSignal() * (HeightVariant == 0 ? 0x260 : 0x240));
            lateral = true;
            Velocity = (FixedSingle.FromSubpixels(vx), 0);
        }
        AdvanceOriginalAnimation();
    }
    private void CheckTerrainContact()
    {
        if (Landed || BlockedUp || BlockedLeft || BlockedRight)
            Kill();
    }
    protected override Box GetHitbox()
    {
        return new(-6, -6, 12, 12); // $06:D1EF: center (0,0), half-extents (6,6).
    }

    protected override Box GetCollisionBox()
    {
        return GetHitbox();
    }

    protected override void OnContactDamage(Player player)
    {
        base.OnContactDamage(player);
        Kill();
    }
}
