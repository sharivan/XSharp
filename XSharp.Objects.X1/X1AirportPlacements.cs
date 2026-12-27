using XSharp.Engine.Content;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X1;

public sealed partial class X1ObjectsModule
{
    private static void RegisterAirportControllers(EnemyContentRegistry registry)
    {
        registry.RegisterEntityFactory("logic_airport_platform", (engine, origin) =>
        {
            var platform = engine.Entities.Create<X1FallingPlatform>(new { Origin = origin, SpawnOnCameraColumn = true }).Target;
            platform.Place();
            return platform;
        });
        registry.RegisterEntityFactory("logic_airport_gate", (engine, origin) =>
        {
            var gate = engine.Entities.Create<X1AirportGate>(new { Origin = origin, SpawnOnCameraColumn = true }).Target;
            gate.Place();
            return gate;
        });
        foreach (ushort placement in new ushort[] { 0, 1, 0x80 })
            registry.RegisterSubtype(OriginalGame.X1, 0x41, placement, (engine, subtype, origin) =>
            {
                var pane = engine.Entities.Create<X1AirportGlass>(new { Origin = origin, SpawnOnCameraColumn = true, Subtype = subtype }).Target;
                pane.Place();
                return pane;
            });
    }
}

internal static class AirportMargins
{
    internal static bool Contains(XSharp.Engine.BaseEngine engine, Vector position)
    {
        var camera = engine.Camera;
        int x = position.X.Floor() - camera.Left.Floor(), y = position.Y.Floor() - camera.Top.Floor();
        return x >= -64 && x < camera.Width + 64 && y >= -64 && y < camera.Height + 64;
    }
}
