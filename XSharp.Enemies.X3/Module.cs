using XSharp.Engine.Content;

namespace XSharp.Enemies.X3;

public sealed class X3EnemiesModule : IGameContentModule
{
    public string Id => "XSharp.Enemies.X3";
    public void Register(EnemyContentRegistry registry)
    {
        X3EnemyRoster.Register(registry);
        registry.RegisterLevelController(OriginalGame.X3, 0, "opening-flight",
            engine => (X3IntroScene)engine.Entities.Create<X3IntroScene>());
    }
}
