using XSharp.Engine;
using XSharp.Engine.Content;

namespace XSharp.Enemies.X3;

public sealed class X3EnemiesModule : IGameContentModule
{
    public string Id => "XSharp.Enemies.X3";
    public void Register(EnemyContentRegistry registry)
    {
        X3EnemyRoster.Register(registry);
    }
}
