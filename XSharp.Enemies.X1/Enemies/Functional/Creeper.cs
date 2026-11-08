using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X1;

/// <summary>The caterpillar expelled by Mad Pecker (original object 1F).
/// It falls after launch and crawls once grounded, separately from Planty's Iworm.</summary>
public sealed class Creeper : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Creeper), new(EnemyMotion.Patrol, Health: 1, Damage: 1, Speed: 0.75));
    public override EnemyDefinition Definition => Data;
    private bool airborneLaunch;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
    protected override void OnSpawn() { base.OnSpawn(); airborneLaunch = LaunchVelocity != XSharp.Math.Fixed.Geometry.Vector.NULL_VECTOR; }
    protected override void OnThink()
    {
        base.OnThink();
        if (Landed) airborneLaunch = false;
        if (airborneLaunch) Velocity = (LaunchVelocity.X, Velocity.Y);
    }
}
