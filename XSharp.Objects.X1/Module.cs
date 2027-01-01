using XSharp.Engine.Content;

namespace XSharp.Objects.X1;

/// <summary>Optional X1 infrastructure and vehicles, independently of enemy/boss modules.</summary>
public sealed partial class X1ObjectsModule : IGameContentModule
{
    public string Id => "XSharp.Objects.X1";
    static partial void RegisterOceanControllers(EnemyContentRegistry registry);
    static partial void RegisterCaveControllers(EnemyContentRegistry registry);

    public void Register(EnemyContentRegistry registry)
    {
        registry.RegisterObjectAssets(typeof(X1ObjectsModule).Assembly);
        RegisterOceanControllers(registry);
        registry.RegisterEntityFactory("logic_fortress_corridor", (engine, origin) =>
        {
            var corridor = engine.Entities.Create<X1FortressCorridor>(new { Origin = origin, SpawnOnCameraColumn = true }).Target;
            corridor.Place();
            return corridor;
        });
        registry.Register(OriginalGame.X1, 0x64, X1VileCapsule.Create, typeof(X1VileCapsule));
        registry.RegisterSubtype(OriginalGame.X1, 0x21, 0x80, X1Anglerge.Create);
        registry.RegisterSubtype(OriginalGame.X1, 0x21, 0x82, X1Anglerge.Create);
        registry.RegisterX1VehicleImporter<RideArmor>(RideArmor.TryImport, RideArmor.SupportsMountedStart);
        registry.RegisterSubtype(OriginalGame.X1, 0x2F, 1, (engine, subtype, origin) =>
        {
            RideArmor armor = engine.Entities.Create<RideArmor>(new
            {
                Origin = origin,
                SpawnOnCameraColumn = true,
                NativeEventPlacement = true
            });
            armor.Place();
            return armor;
        });
        registry.Register(OriginalGame.X1, 0x2B, (engine, subtype, origin) =>
        {
            MineCart cart = engine.Entities.Create<MineCart>(new
            {
                Origin = origin,
                Subtype = subtype
            });
            cart.Place();
            return cart;
        });
        RegisterAirportControllers(registry);
        RegisterCaveControllers(registry);
        registry.RegisterX1ActorImporter<BoomerKuwangerElevator>(BoomerKuwangerElevator.TryImport);
        registry.Register(OriginalGame.X1, 0x3D, (engine, subtype, origin) =>
        {
            BoomerKuwangerElevator lift = engine.Entities.Create<BoomerKuwangerElevator>(new
            {
                Origin = origin,
                Subtype = subtype
            });
            lift.Place();
            return lift;
        });
    }
}
