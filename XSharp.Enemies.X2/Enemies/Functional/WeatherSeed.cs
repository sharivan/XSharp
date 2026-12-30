using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Sky Farmer's carried capsule and its released floor-impact branch ($02:C024).</summary>
public sealed class WeatherSeed : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(WeatherSeed),
        new(EnemyMotion.Patrol, Health: 3, Damage: 1, Speed: 0), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    private int age;
    public override int ControllerAge => age;

    /// <summary>Weather sampled by the carrier at allocation.</summary>
    public bool Rainy { get; set; }
    /// <summary>The carrier owns position until it releases the capsule.</summary>
    public bool Carried { get; set; }

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<Rightod>();
        Engine.PrecacheEntityAssets<Sabottein>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        age = 0;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Velocity = Vector.NULL_VECTOR;
        SetCapsuleFrame();
    }

    private void SetCapsuleFrame()
    {
        // $2F:B78D selectors 8 and 9. Neither substate steps the animation.
        SetCurrentAnimationByName("Original", Rainy ? 20 : 21);
        Animating = false;
    }

    protected override void UpdateController()
    {
        age++;
        if (age == 1)
            SetCapsuleFrame();
        if (Carried)
        {
            Velocity = Vector.NULL_VECTOR;
            return;
        }

        // $02:BFAB clears the release step. $02:C093 never advances it, so each
        // update reloads -$400 before $00:D98D subtracts $40 (positive up).
        Velocity = (0, FixedSingle.FromSubpixels(0x440));
        Origin += Velocity;
        if (!ResolveFloor())
            return;

        PlayNativeSound(0x2C, "Weather capsule impact");
        // $1F5D spans both hatchling types. Include pending allocations from
        // earlier seed updates, even before the engine dispatches their spawn.
        int count = Engine.Entities.OfType<ContentEnemy>().Count(child =>
            (child is Rightod or Sabottein) && !child.MarkedToRemove && (child.Alive || child.Spawning));
        X2ActorDispatcher.SpawnWeatherChild(SpawnChild, Rainy ? typeof(Rightod) : typeof(Sabottein),
            Origin.RoundToFloor(), count);
        Kill();
    }

    private bool ResolveFloor()
    {
        // $06:C9E6 has a one-pixel terrain radius and a nine-pixel foot.
        // The nonzero $2F disables the ordinary four-pixel floor lookahead.
        int x = Origin.X.Floor(), y = Origin.Y.Floor(), foot = y + 9;
        if (!Probe(x, out int surface) && !Probe(x - 1, out surface) && !Probe(x + 1, out surface))
            return false;
        Origin += (0, surface - 10 - y);
        return true;

        bool Probe(int px, out int top)
        {
            var tile = Engine.World.ForegroundLayout.GetMapFrom(new Vector(px, foot) + Consts.WORLD_OFFSET);
            var material = tile?.CollisionData ?? CollisionData.NONE;
            top = foot & ~15;
            if (px == x && SnesSlopeSurface.TryGetHeight(material, x & 15, out int height))
            {
                top += height;
                return foot >= top;
            }
            return ((int) material & 63) is 19 or >= 51;
        }
    }

    protected override Box GetHitbox() => new(-7, -7, 14, 14);
    public override FixedSingle GetGravity() => 0;

    protected override void DoPhysics()
    {
        // The original motion helper already integrated velocity before floor contact.
    }
}
