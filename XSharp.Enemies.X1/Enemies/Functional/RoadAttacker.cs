using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>Functional RoadAttacker controller. Functional health and contact damage defaults; native review pending.
/// See docs/enemies/common-enemy-roster.md for native-data coverage and remaining fine parity.</summary>
public sealed class RoadAttacker : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(RoadAttacker), new(EnemyMotion.Charge, EnemyAttack.Horizontal, EnemyDefense.Normal, Health: 8, Damage: 3, Speed: 3, Range: 240, Period: 100, Active: 72, JumpSpeed: 4, ShotSpeed: 4));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<RoadAttackerShot>();
    }
    protected override void Fire(Vector target)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 8)
            return;
        RoadAttackerShot shot = Engine.Entities.Create<RoadAttackerShot>();
        shot.Origin = Origin + (Direction.GetHorizontalSignal() * 24, -12);
        shot.Facing = Direction;
        shot.Spawn();
    }
}

/// <summary>X1 enemy-projectile 0A, $82:8BF3..8C4B. Assembly 21 uses the shared
/// stage graphics, not a pose from the Road Attacker assembly. Body AI remains a functional adapter.</summary>
internal sealed class RoadAttackerShot : OriginalAnimatedEnemy
{
    public RoadAttackerShot()
    {
    }
    public static EnemyDefinition Data
    {
        get;
    } = new(typeof(RoadAttackerShot),
        new(EnemyMotion.Fly, Health: 1, Damage: 1, Speed: 4), nativeAnimation: true);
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
        SetOriginalAnimation(0);
    }
    protected override void ThinkOriginalControl()
    {
        MoveOriginal((short) (Direction.GetHorizontalSignal() * 0x400), 0);
    }

    protected override void OnContactDamage(XSharp.Engine.Entities.Player player)
    {
        base.OnContactDamage(player);
        Kill();
    }
}
