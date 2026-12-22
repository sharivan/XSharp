using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X3;

/// <summary>Event $29 outside the ice stages, using the shared De Voux controller.</summary>
public sealed class IwanDeVoux : DeVoux
{
    public static EnemyDefinition Data { get; } = CreateDefinition(typeof(IwanDeVoux));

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
