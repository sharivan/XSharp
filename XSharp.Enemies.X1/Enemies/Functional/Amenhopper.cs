using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X1;

/// <summary>Live actor held idle while the source-derived AmenhopperMotion model,
/// terrain and effect adapters are validated. See docs/enemies/native/amenhopper-validation.md.</summary>
public sealed class Amenhopper : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Amenhopper), new(EnemyMotion.Hop, EnemyAttack.None, EnemyDefense.Normal, Health: 2, Damage: 2, Speed: 2, Range: 176, Period: 52, Active: 32, JumpSpeed: 4.5, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<AmenhopperSplash>();
        Engine.PrecacheEntityAssets<XSharp.Engine.Entities.SnesObjectPoolController>();
    }
}
