using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X2;

/// <summary>Functional SkyFarmer controller. Functional defaults; native timing and weapon tables remain under review.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class SkyFarmer : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(SkyFarmer), new(EnemyMotion.Wave, EnemyAttack.Spawn, EnemyDefense.Normal, Health: 6, Damage: 2, Speed: 1, Range: 192, Period: 100, Active: 40, JumpSpeed: 4, ShotSpeed: 2, ChildType: typeof(WeatherSeed)));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    public bool Rainy
    {
        get; set;
    }
    protected override void Fire(XSharp.Math.Fixed.Geometry.Vector target)
    {
        if (SpawnChild(typeof(WeatherSeed), Origin + (0, 12)) is WeatherSeed seed)
            seed.Rainy = Rainy;
    }

}
