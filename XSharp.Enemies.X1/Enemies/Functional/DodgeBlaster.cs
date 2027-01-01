using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Timing;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X1;

/// <summary>Direct adaptation of X1 USA $82:99D8..9B7C. Native wall attachment,
/// approach gate, vertical tracking/dodge and shot preparation; projectile/combat are engine services.</summary>
public sealed class DodgeBlaster : OriginalAnimatedEnemy, IX1LegacyPlacement, IX1KuwangerGraphicsController
{
    void IX1KuwangerGraphicsController.Measure(ref X1KuwangerGraphicsWork work, int screenX, int screenY) =>
        work.DodgeBlaster();

    public static EnemyDefinition Data { get; } = new(typeof(DodgeBlaster), new(EnemyMotion.Stationary, EnemyAttack.Horizontal, Health: 3, Damage: 2, Speed: 0, ShotSpeed: 2), nativeAnimation: true)
    {
        PlacementParameters = (source, origin) => new { Origin = origin, StartFacingRight = (source & 0x40) != 0 }
    };

    public bool StartFacingRight
    {
        get => GetConfigurationValue(nameof(StartFacingRight), false);
        set => SetConfigurationValue(nameof(StartFacingRight), value);
    }

    private void RestorePlacement() =>
        IX1LegacyPlacement.Restore(this, GetConfigurationValue<object?>, SetConfigurationValue<object>);

    void ISerializableListener.OnDeserialized(Serializer serializer) => RestorePlacement();

    public override EnemyDefinition Definition => Data;
    private byte mode, dodgeTimer, shotTimer;
    private bool dodging, playerBelow;
    private short velocityY;
    private byte below, side, airborne;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    protected override void InitializeOriginalControl()
    {
        RestorePlacement();
        mode = 2;
        dodging = false;
        velocityY = 0x80;
        below = side = 0;
        airborne = 0xFF; // $82:99F0 skips the grounded four-pixel floor probe.
        // The green platforms move past the wall mount independently.
        CanBePushedHorizontally = CanBePushedVertically = CanBeCarriedWhenLanded = false;
        Direction = StartFacingRight ? Direction.RIGHT : Direction.LEFT;
        SetOriginalAnimation(0);
        short probe = Direction == Direction.RIGHT ? (short) -0x800 : (short) 0x800;
        var start = Origin;
        for (int attempt = 0; attempt < 8; attempt++)
        {
            if ((MoveOnWall(start, probe, 0) & 3) != 0)
            {
                Velocity = Vector.NULL_VECTOR;
                return;
            }
        }
        Kill(); // No attachment wall was found in the original eight 8-pixel probes.
    }
    protected override void ThinkOriginalControl()
    {
        var player = Engine.Player;
        if (player is null)
            return;
        if (mode == 2)
        {
            // $9A37 intentionally compares the low byte and its signed CMP result.
            int px = player.Origin.X.Floor() & 255, x = Origin.X.Floor() & 255;
            int delta = (byte) (px - x);
            if (px < x || (sbyte) (delta - 128) < 0)
                mode = 4;
            return;
        }
        if (mode == 6)
        {
            Track(player.Origin.Y.Floor());
            AdvanceOriginalAnimation();
            if (--shotTimer != 0)
                return;
            if (Engine.Entities.Count < Consts.MAX_ENTITIES - 8)
            {
                DodgeBlasterShot shot = Engine.Entities.Create<DodgeBlasterShot>();
                shot.Origin = Origin + (Direction.GetHorizontalSignal() * 12, 0);
                shot.Facing = Direction;
                shot.Spawn();
            }
            mode = 4;
            SetOriginalAnimation(0);
            return;
        }
        if (dodging)
        {
            if (ProbeAhead() < 0x34)
            {
                playerBelow = !playerBelow;
                velocityY = (short) -velocityY;
            }
            MoveOnWall(Origin, 0, velocityY);
            AdvanceOriginalAnimation();
            if (--dodgeTimer == 0)
            {
                dodging = false;
                SetOriginalAnimation(0);
            }
            return;
        }
        // $82:9A5A and $82:9A97 compare the integer Y words, excluding each
        // object's subpixel byte. Shot alignment samples the body after tracking.
        int playerY = player.Origin.Y.Floor();
        int bodyY = Origin.Y.Floor();
        if (player.FiringPoseRequestedThisFrame && System.Math.Abs(playerY - bodyY) < 32)
        {
            playerBelow = bodyY < playerY;
            dodging = true;
            dodgeTimer = 16;
            velocityY = playerBelow ? (short) 0x200 : (short) -0x200;
            SetOriginalAnimation(playerBelow ? 3 : 2);
            return;
        }
        Track(playerY);
        if (System.Math.Abs(Origin.Y.Floor() - playerY) < 4)
        {
            mode = 6;
            shotTimer = 48;
            SetOriginalAnimation(1);
        }
    }
    // $82:9A10 tests the new position against $86:C940 after each
    // eight-pixel step. The combat box can already overlap the wall
    // at the marker and must not block the initial correction.
    private byte MoveOnWall(Vector previous, short horizontal, short upward)
    {
        Velocity = (FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(-upward));
        var terrain = X1EnemyTerrain.Resolve(Origin + Velocity,
            unchecked((ushort)previous.X.Floor()), unchecked((ushort)previous.Y.Floor()),
            velocityY, 0, airborne, Direction == Direction.RIGHT, new(1, 0, 12, 14, 3),
            point => CollisionAt(new Vector(point.X, point.Y)), below, side);
        Origin = terrain.Origin;
        below = terrain.Below;
        side = terrain.Side;
        airborne = terrain.Airborne;
        return terrain.Contact;
    }

    private byte ProbeAhead()
    {
        return CollisionAt(Origin +
        (Direction == Direction.RIGHT ? -16 : 16, velocityY < 0 ? 16 : -16));
    }

    private void Track(int playerY)
    {
        velocityY = playerY >= Origin.Y.Floor() ? (short) -0x80 : (short) 0x80;
        if (ProbeAhead() >= 0x34)
            MoveOnWall(Origin, 0, velocityY);
    }
}

/// <summary>Original enemy-projectile 02, $82:9B7B: script 4, 2 pixels/tick, sixty-tick lifetime.</summary>
internal sealed class DodgeBlasterShot : OriginalAnimatedEnemy
{
    public DodgeBlasterShot()
    {
    }
    public override EnemyDefinition Definition => DodgeBlaster.Data;
    public Direction Facing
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
        remaining = 60;
        Health = 2;
        ContactDamage = 2;
        Invincible = true;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        SetOriginalAnimation(4);
    }
    protected override void ThinkOriginalControl()
    {
        AdvanceOriginalAnimation();
        MoveOriginal(Direction == Direction.RIGHT ? (short) 0x200 : (short) -0x200, 0);
        if (--remaining == 0)
            Kill();
    }
    protected override Box GetHitbox()
    {
        var data = Definition.Art.OriginalAnimation;
        int x = (sbyte) data.Read(0x86C937, true), y = (sbyte) data.Read(0x86C938, true);
        int width = data.Read(0x86C939, true), height = data.Read(0x86C93A, true);
        if (Direction == Direction.RIGHT)
            x = -x;
        return new Box(x - width, y - height, width * 2, height * 2);
    }
    protected override void OnContactDamage(Player player)
    {
        base.OnContactDamage(player);
        Kill();
    }
}
