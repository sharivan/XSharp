using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X1;

/// <summary>Functional Iworm; original assembly resources, approximate control and timing.</summary>
public class Iworm : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Iworm), new(EnemyMotion.Patrol, EnemyAttack.None, Health: 1, Damage: 1, Speed: 0.5, Period: 100, Active: 48));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
