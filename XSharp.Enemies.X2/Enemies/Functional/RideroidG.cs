using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Functional RideroidG controller. Functional defaults; native timing and weapon tables remain under review.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class RideroidG : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(RideroidG), new(EnemyMotion.Patrol, EnemyAttack.Horizontal, EnemyDefense.Normal, Health: 24, Damage: 4, Speed: 0.75, Range: 160, Period: 120, Active: 48, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<RideroidBullet>();
    }
    protected override void Fire(Vector target)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 8)
            return;
        RideroidBullet shot = Engine.Entities.Create<RideroidBullet>();
        shot.Origin = Origin + (Direction.GetHorizontalSignal() * 19, -6);
        shot.Facing = Direction;
        shot.Spawn();
    }
}

/// <summary>X2 enemy-projectile 21, $03:9E33..9E80. Shared assembly 08/script 4
/// uses the global graphics page and OBJ palette 2, independently of the ride armor.</summary>
internal sealed class RideroidBullet : OriginalAnimatedEnemy
{
    public RideroidBullet()
    {
    }
    public static EnemyDefinition Data
    {
        get;
    } = new(typeof(RideroidBullet),
        new(EnemyMotion.Fly, Health: 1, Damage: 1, Speed: 3), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    public Direction Facing
    {
        get; set;
    }
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    protected override void InitializeOriginalControl()
    {
        Direction = Facing;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Invincible = true;
        HitResponse = XSharp.Engine.Entities.Enemies.HitResponse.IGNORE;
        SetOriginalAnimation(4);
    }
    protected override void ThinkOriginalControl()
    {
        MoveOriginal((short) (Direction.GetHorizontalSignal() * 0x300), 0);
        AdvanceOriginalAnimation();
    }
    protected override void OnContactDamage(XSharp.Engine.Entities.Player player)
    {
        base.OnContactDamage(player);
        Kill();
    }
}
