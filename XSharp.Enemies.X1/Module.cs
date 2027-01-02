using XSharp.Engine;
using XSharp.Engine.Content;

namespace XSharp.Enemies.X1;

public sealed class X1EnemiesModule : IGameContentModule
{
    public string Id => "XSharp.Enemies.X1";
    public void Register(EnemyContentRegistry registry)
    {
        X1EnemyRoster.Register(registry);
        registry.RegisterX1ExplosionSheet<ArmorSoldierExplosion>();
        registry.RegisterAirportPassenger<Flamer>(Flamer.TryMount);
        registry.RegisterEntityFactory("npc_fortress_pursuit", (engine, origin) =>
        {
            var scene = engine.Entities.Create<FortressPursuit>(new { Origin = origin, SpawnOnCameraColumn = true }).Target;
            scene.Place(respawnable: false);
            return scene;
        });
        registry.Register(OriginalGame.X1, 0x4C, FactoryLava.Create, typeof(FactoryLava));
        registry.Register(OriginalGame.X1, 0x66, FortressAmbush.Create, typeof(FortressAmbush));
        registry.Register(OriginalGame.X1, 0x33, FortressZero.Create, typeof(FortressZero));
        registry.RegisterX1ActorImporter<RoadAttackerCarrier>(RoadAttackerCarrier.TryImportCarrier,
            RoadAttackerCarrier.SupportsEncounterHold);
        registry.RegisterX1ActorImporter<RoadAttacker>(RoadAttacker.TryImportPair);
        registry.RegisterX1ActorImporter<SkyClawBlast>(SkyClawBlast.TryImport);
        registry.RegisterX1EffectImporter<RoadAttackerDebris>(0x0F, RoadAttackerDebris.Import);
        registry.RegisterX1EffectImporter<HighwayCollapseEffect>(0x22, HighwayCollapseEffect.ImportImpact,
            (origin, variant, flags) => HighwayCollapseEffect.Emit(origin, false, variant, (flags & 0x40) != 0));
        registry.RegisterEntityFactory("npc_zero_x1", (engine, origin) =>
        {
            var npc = engine.Entities.Create<XSharp.NPCs.X1.Zero>(new { Origin = origin }).Target;
            npc.Place(respawnable: false);
            return npc;
        });
        registry.RegisterEntityFactory("func_collapsing_road", (engine, origin) =>
        {
            HighwayCollapse road = engine.Entities.Create<HighwayCollapse>(new { Origin = origin });
            road.Place(respawnable: false);
            return road;
        });
        registry.RegisterEntityFactory("prop_highway_car", (engine, origin) =>
        {
            HighwayCar car = engine.Entities.Create<HighwayCar>(new { Origin = origin });
            car.Place();
            return car;
        });
        registry.RegisterEntityFactory("logic_road_attacker_carrier", (engine, origin) =>
        {
            RoadAttackerCarrier carrier = engine.Entities.Create<RoadAttackerCarrier>(new { Origin = origin });
            carrier.Place(respawnable: false);
            return carrier;
        });
        registry.RegisterEntityFactory("logic_factory_chute", (engine, origin) =>
        {
            var owner = engine.Entities.Create<FactoryChute>(new { Origin = origin, SpawnOnCameraColumn = true }).Target;
            owner.Place(respawnable: false);
            return owner;
        });
        registry.RegisterEntityFactory("logic_slide_cannon_spawner", (engine, origin) =>
        {
            SlideCannonSpawner owner = engine.Entities.Create<SlideCannonSpawner>(new { Origin = origin });
            owner.Place(respawnable: false);
            return owner;
        });
        registry.RegisterEntityFactory("logic_sine_faller_spawner", (engine, origin) =>
        {
            SineFallerSpawner emitter = engine.Entities.Create<SineFallerSpawner>(new { Origin = origin });
            emitter.Place();
            return emitter;
        });
        registry.RegisterEntityFactory("logic_sea_attacker_spawner", (engine, origin) =>
        {
            SeaAttackerSpawner emitter=engine.Entities.Create<SeaAttackerSpawner>(new { Origin=origin });
            emitter.Place();return emitter;
        });
        registry.RegisterLegacyType("XSharp", typeof(XSharp.Engine.Entities.Enemies.SineFaller));
        registry.RegisterLegacyType("XSharp", typeof(XSharp.Engine.Entities.Enemies.SineFallerMotion));
        registry.RegisterLegacyType("XSharp", typeof(XSharp.Engine.Entities.Enemies.SineFallerState));
        // $87:C6FE sends negative placements through828398, preserving the
        // occupied source event. Use the existing engine Respawnable policy.
        registry.Register(OriginalGame.X1,0x49,(engine,source,origin)=>
        {
            var enemy=XSharp.Enemies.Common.ContentEnemyRegistration.Create(engine,SkyClaw.Data,source,origin);
            enemy.Respawnable=(source&128)==0;return enemy;
        });
        // $81:D356 tests zero/nonzero; every nonzero native subtype selects group13.
        registry.Register(OriginalGame.X1, 0x10, (engine, subtype, origin) => subtype == 0 ? (XSharp.Engine.Entities.Sprite) engine.AddSineFaller(origin) : subtype <= byte.MaxValue ? XSharp.Enemies.Common.ContentEnemyRegistration.Create(engine, GroundSineFaller.Data, subtype, origin) : null);
    }
}
