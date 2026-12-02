using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.Common;

public readonly record struct EnemySenses(Vector Origin, Vector Target, bool HasTarget, Vector Velocity,
    bool Grounded, bool Left, bool Right, bool Ceiling);
public readonly record struct EnemyDecision(Vector Velocity, bool Fire, bool Attacking, bool Reflect, int Facing);

/// <summary>Deterministic, renderer-independent common movement primitives. World collision and
/// gravity remain owned by the engine; this controller never integrates position a second time.</summary>
[XSharp.Serialization.Serializable]
public sealed class EnemyBrain
{
    public int Age
    {
        get; private set;
    }
    public int Facing { get; private set; } = -1;
    public Vector Anchor
    {
        get; private set;
    }
    private int lastHop = -1000;
    private int crawlSide;
    private bool diving;
    private int cornerFrames;
    private int attackAge = -1000;

    public void Reset(Vector origin, int facing)
    {
        Age = 0;
        Facing = facing < 0 ? -1 : 1;
        Anchor = origin;
        lastHop = -1000;
        crawlSide = 0;
        cornerFrames = 0;
        diving = false;
        attackAge = -1000;
    }

    /// <summary>Keep lifecycle age without evaluating any generic AI decisions.</summary>
    public void AdvanceIdle()
    {
        Age++;
    }

    public EnemyDecision Step(EnemyProfile p, EnemySenses s)
    {
        Age++;
        Vector delta = s.Target - s.Origin;
        bool near = s.HasTarget && delta.X.Abs <= p.Range && delta.Y.Abs <= p.Range;
        int targetFacing = delta.X < 0 ? -1 : 1;
        bool hitWall = Facing < 0 ? s.Left : s.Right;
        FixedSingle speed = p.Speed;
        Vector velocity = (0, UsesGravity(p.Motion) ? s.Velocity.Y : 0);
        bool attacking = false;
        int phase = Age % p.Period;
        switch (p.Motion)
        {
            case EnemyMotion.Patrol:
                if (hitWall || (s.Origin.X - Anchor.X).Abs > p.Range / 2)
                    Facing = -Facing;
                velocity = (speed * Facing, velocity.Y);
                break;
            case EnemyMotion.Charge:
                if (near && phase == 1)
                    Facing = targetFacing;
                attacking = near && phase < p.Active;
                if (hitWall)
                    Facing = -Facing;
                velocity = (attacking ? speed * Facing : 0, velocity.Y);
                break;
            case EnemyMotion.Hop:
                if (near && s.Grounded && Age - lastHop >= p.Period)
                {
                    Facing = targetFacing;
                    lastHop = Age;
                    velocity = (speed * Facing, -p.JumpSpeed);
                }
                else
                    velocity = (s.Grounded ? 0 : speed * Facing, velocity.Y);
                attacking = !s.Grounded;
                break;
            case EnemyMotion.Fly:
            case EnemyMotion.Wave:
                if (hitWall || (s.Origin.X - Anchor.X).Abs > p.Range)
                    Facing = -Facing;
                // A bounded triangular wave avoids accumulating sine-table rounding drift.
                velocity = (speed * Facing, p.Motion == EnemyMotion.Wave ? (phase < p.Period / 2 ? 0.5 : -0.5) : 0);
                break;
            case EnemyMotion.Swim:
                if (near)
                {
                    Facing = targetFacing;
                    velocity = delta == Vector.NULL_VECTOR ? Vector.NULL_VECTOR : delta.Versor() * speed;
                    if (hitWall)
                        velocity = (0, -speed);
                }
                break;
            case EnemyMotion.Dive:
                if (!diving && near && Age > 20 && Age - attackAge >= p.Period)
                {
                    diving = true;
                    attackAge = Age;
                }
                if (diving)
                {
                    attacking = true;
                    Facing = targetFacing;
                    if (delta != Vector.NULL_VECTOR)
                        velocity = delta.Versor() * speed;
                    if (Age - attackAge >= p.Active && attackAge >= 0 || s.Grounded)
                    {
                        diving = false;
                        attackAge = Age;
                    }
                }
                if (!diving && s.Origin != Anchor)
                {
                    var home = Anchor - s.Origin;
                    velocity = home.Length <= speed ? home : home.Versor() * speed;
                    if (Age - attackAge < p.Period - p.Active)
                        near = false;
                }
                break;
            case EnemyMotion.Crawl:
                if (cornerFrames > 0)
                    cornerFrames--;
                if (crawlSide == 0 && hitWall)
                    crawlSide = 1;
                else if (crawlSide == 1 && s.Ceiling)
                    crawlSide = 2;
                else if (crawlSide == 1 && !hitWall)
                {
                    // Bridge the body width over an outside corner, then probe down
                    // again. Continuing upward after losing wall support climbs air.
                    crawlSide = 0;
                    cornerFrames = System.Math.Max(1, (int) (24 / System.Math.Max(p.Speed, 0.125)));
                }
                else if (crawlSide == 0 && !s.Grounded && cornerFrames == 0 && Age > 1)
                    crawlSide = 3;
                else if (crawlSide == 2 && ((Facing < 0 ? s.Right : s.Left) || !s.Ceiling))
                    crawlSide = 3;
                else if (crawlSide == 3 && s.Grounded)
                    crawlSide = 0;
                velocity = crawlSide switch
                {
                    0 => (speed * Facing, 0),
                    1 => (0, -speed),
                    2 => (-speed * Facing, 0),
                    _ => (0, speed)
                };
                break;
            case EnemyMotion.Slide:
                attacking = near && phase < p.Active;
                var desiredX = Anchor.X + (attacking ? Facing * p.Range / 2 : 0);
                var dx = desiredX - s.Origin.X;
                velocity = (dx.Abs <= speed ? dx : dx > 0 ? speed : -speed, 0);
                break;
            case EnemyMotion.Extend:
            case EnemyMotion.Drop:
                attacking = near && phase < p.Active;
                var destination = Anchor + (0, attacking ? p.Range / 2 : 0);
                var dy = destination.Y - s.Origin.Y;
                velocity = (0, dy.Abs <= speed ? dy : dy > 0 ? speed : -speed);
                break;
            case EnemyMotion.Orbit:
                int quarter = phase * 4 / p.Period;
                velocity = quarter switch
                {
                    0 => (speed, 0),
                    1 => (0, speed),
                    2 => (-speed, 0),
                    _ => (0, -speed)
                };
                break;
            case EnemyMotion.Leech:
                if (near)
                {
                    Facing = targetFacing;
                    velocity = delta == Vector.NULL_VECTOR ? Vector.NULL_VECTOR : delta.Versor() * speed;
                }
                break;
            case EnemyMotion.Lift:
                velocity = (0, phase < p.Period / 2 ? -speed : speed);
                break;
        }
        if (p.Motion is EnemyMotion.Stationary or EnemyMotion.Lift && near)
            Facing = targetFacing;
        bool fire = near && p.Attack != EnemyAttack.None && Age >= 24 &&
            phase >= 24 && phase < 24 + p.Burst * 8 && (phase - 24) % 8 == 0;
        attacking |= fire || (near && phase is >= 18 and < 40 && p.Attack != EnemyAttack.None);
        bool reflect = p.Defense is EnemyDefense.Armored or EnemyDefense.FrontalShield ||
            p.Defense == EnemyDefense.ClosedUntilNear && !near ||
            p.Defense == EnemyDefense.ShieldWhenIdle && !attacking;
        return new(velocity, fire, attacking, reflect, Facing);
    }

    public static bool UsesGravity(EnemyMotion motion)
    {
        return motion is EnemyMotion.Patrol or EnemyMotion.Charge or EnemyMotion.Hop;
    }
}
