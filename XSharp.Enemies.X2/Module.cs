using XSharp.Engine;
using XSharp.Engine.Content;

namespace XSharp.Enemies.X2;

public sealed class X2EnemiesModule : IGameContentModule
{
    public string Id => "XSharp.Enemies.X2";
    public void Register(EnemyContentRegistry registry)
    {
        // Translated content will be registered here as each extracted enemy is validated.
    }
}
