using XSharp.Engine.Content;

namespace XSharp.Objects.X1;

public sealed partial class X1ObjectsModule
{
    static partial void RegisterOceanControllers(EnemyContentRegistry registry)
    {
        RegisterUtuboros(registry);
        registry.RegisterEntityFactory("logic_sinking_ship", (engine, origin) =>
        {
            var controller = engine.Entities.Create<X1SinkingShipController>(
                new { Origin = origin, SpawnOnCameraColumn = true }).Target;
            controller.Place(respawnable: false);
            return controller;
        });
        registry.RegisterEntityFactory("logic_whirlpool", (engine, origin) =>
        {
            var controller = engine.Entities.Create<X1WhirlpoolController>(new { Origin = origin }).Target;
            controller.Place(respawnable: false);
            return controller;
        });
    }
}
