using XSharp.Engine.Content;

namespace XSharp.Objects.X1;

/// <summary>Optional X1 infrastructure and vehicles, independently of enemy/boss modules.</summary>
public sealed class X1ObjectsModule : IGameContentModule
{
    public string Id => "XSharp.Objects.X1";
    public void Register(EnemyContentRegistry registry)
    {
        registry.RegisterX1VehicleImporter<RideArmor>(RideArmor.TryImport, RideArmor.SupportsMountedStart);
        registry.RegisterSubtype(OriginalGame.X1, 0x2F, 1, (engine, subtype, origin) =>
        {
            RideArmor armor = engine.Entities.Create<RideArmor>(new
            {
                Origin = origin,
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
