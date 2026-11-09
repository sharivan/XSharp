using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X2;

/// <summary>Sky Farmer's falling capsule; the host can choose the rainy-weather outcome.
/// It uses real terrain landing and creates the rooted/flying actor only after impact.</summary>
public sealed class WeatherSeed : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(WeatherSeed), new(EnemyMotion.Patrol, Health: 3, Damage: 1, Speed: 0));
    public override EnemyDefinition Definition => Data;
    public bool Rainy { get; set; }
    private bool hatched;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
    protected override void OnSpawn() { base.OnSpawn(); hatched = false; }
    protected override void OnThink()
    {
        base.OnThink();
        if (!hatched && Landed)
        {
            hatched = true;
            var child = Rainy ? Rightod.Data : Sabottein.Data;
            SpawnChild(child.ActorType, Origin + (0, Definition.Hitbox.Bottom - child.Hitbox.Bottom));
            Kill();
        }
    }
}
