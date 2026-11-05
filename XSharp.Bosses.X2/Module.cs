using XSharp.Engine;
using XSharp.Engine.Content;

namespace XSharp.Bosses.X2;

public sealed class X2BossesModule : IGameContentModule
{
    public string Id => "XSharp.Bosses.X2";
    public void Register(EnemyContentRegistry registry)
    {
        // Translated content will be registered here as each extracted enemy is validated.
    }
}
