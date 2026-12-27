using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X2;

public sealed class X2ObjectsModule : IGameContentModule
{
    public string Id => "XSharp.Objects.X2";
    public void Register(EnemyContentRegistry registry)
    {
        // $03:9790 shares ID $2F with the pilot. Only the exact armor-only
        // parameter belongs to this module. New map objects use their own origin.
        registry.RegisterSubtype(OriginalGame.X2, 0x2F, 1, (engine, _, origin) =>
            PlaceRabbit(engine, origin, offsetFromApproach: true));
        registry.RegisterEntityFactory("vehicle_rabbit_ride_armor", (engine, origin) =>
            PlaceRabbit(engine, origin, offsetFromApproach: false));
        registry.RegisterEntityFactory("vehicle_ride_chaser", RideChaserRequest.PlaceMarker);
        registry.Register(OriginalGame.X2, 0x62, (engine, subtype, origin) =>
        {
            LiftPlatform platform = engine.Entities.Create<LiftPlatform>(new
            {
                Origin = origin,
                Subtype = subtype
            });
            platform.Place();
            return platform;
        });
    }

    private static RabbitRideArmor PlaceRabbit(BaseEngine engine, Vector origin, bool offsetFromApproach)
    {
        RabbitRideArmor armor = engine.Entities.Create<RabbitRideArmor>(new
        {
            Origin = origin,
            OffsetFromApproach = offsetFromApproach
        });
        armor.Place();
        return armor;
    }
}
