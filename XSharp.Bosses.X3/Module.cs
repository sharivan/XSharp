using XSharp.Engine;
using XSharp.Engine.Content;

namespace XSharp.Bosses.X3;

public sealed class X3BossesModule : IGameContentModule
{
    public string Id => "XSharp.Bosses.X3";
    public void Register(EnemyContentRegistry registry)
    {
        // Translated content will be registered here as each extracted enemy is validated.
    }
}
