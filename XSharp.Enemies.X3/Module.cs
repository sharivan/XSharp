using XSharp.Engine.Content;

namespace XSharp.Enemies.X3;

public sealed class X3EnemiesModule : IGameContentModule
{
    public string Id => "XSharp.Enemies.X3";
    public void Register(EnemyContentRegistry registry)
    {
        registry.RegisterObjectAssets(typeof(X3EnemiesModule).Assembly);
        X3EnemyRoster.Register(registry);
        registry.RegisterEntityFactory("logic_x3_rescue", (engine, origin) =>
        {
            var controller = engine.Entities.Create<X3RescueScene>(new { Origin = origin }).Target;
            controller.Place(respawnable: false);
            return controller;
        });
        registry.RegisterLevelController(OriginalGame.X3, 0, "opening-flight",
            engine => (X3IntroScene)engine.Entities.Create<X3IntroScene>());
    }
}
