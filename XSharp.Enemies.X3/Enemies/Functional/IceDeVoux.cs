using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X3;

/// <summary>Event 29 in X3 stages 1 and 2.</summary>
public sealed class IceDeVoux : DeVoux
{
    public static EnemyDefinition Data { get; } = CreateDefinition(typeof(IceDeVoux));
    public override EnemyDefinition Definition => Data;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<DeVouxShell>();
        Engine.CallPrecacheAction<DeVouxShard>();
        Engine.CallPrecacheAction<DeVouxFragment>();
        Engine.CallPrecacheAction<DeVouxEffect>();
    }
}
