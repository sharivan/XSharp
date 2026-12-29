using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses.Bosspider;
using XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin;

namespace XSharp.Bosses.X1;

public sealed class X1BossesModule : IGameContentModule
{
    public string Id => "XSharp.Bosses.X1";
    public void Register(EnemyContentRegistry registry)
    {
        registry.RegisterX1EffectImporter<HighwayImpactDebris>(0x24, HighwayImpactDebris.Import,
            (origin, variant, flags) => HighwayImpactDebris.Emit(origin, 0x24, variant, flags));
        registry.RegisterX1EffectImporter<HighwayImpactDebris>(0x25, HighwayImpactDebris.Import,
            (origin, variant, flags) => HighwayImpactDebris.Emit(origin, 0x25, variant, flags));
        registry.Register(OriginalGame.X1, 0x09, Rt55J.Request, typeof(Rt55J));
        registry.RegisterLegacyType("XSharp", typeof(Bosspider));
        registry.RegisterLegacyType("XSharp", typeof(BosspiderState));
        registry.RegisterLegacyType("XSharp", typeof(Petitpider));
        registry.RegisterLegacyType("XSharp", typeof(PetitpiderState));
        registry.Register(OriginalGame.X1, 0x22, (engine, variant, origin) =>
        {
            BeeBlader ship = engine.Entities.Create<BeeBlader>(new { Origin = origin });
            (ship.DeckCenterX, ship.DeckSurfaceY) = BeeBlader.DeckPlacement(origin, variant == 1);
            ship.Place(respawnable: false);
            return ship;
        }, typeof(BeeBlader));
        registry.RegisterSubtype(OriginalGame.X1, 0x48, 0, (engine, _, origin) =>
        {
            EagleBoarding deck = engine.Entities.Create<EagleBoarding>(new { Origin = origin, SpawnOnCameraColumn = true });
            deck?.Place(respawnable: false);
            return deck;
        });
        registry.RegisterEntityFactory("logic_storm_eagle_room", (engine, origin) =>
        {
            EagleRoom room = engine.Entities.Create<EagleRoom>(new { Origin = origin });
            room?.Spawn();
            return room;
        });
        registry.Register(OriginalGame.X1, 0x02, (engine, variant, origin) =>
        {
            if (engine.CurrentGame != OriginalGame.X1 || engine.CurrentStage != 10)
                return engine.AddChillPenguin(origin)?.Target;

            PenguinRematch body = engine.Entities.Create<PenguinRematch>(new { Origin = origin, SpawnOnCameraColumn = true });
            body?.Place(respawnable: false);
            return body;
        }, typeof(ChillPenguin));
        registry.Register(OriginalGame.X1, 0x07, (engine, variant, origin) =>
        {
            if (engine.CurrentGame != OriginalGame.X1 || engine.CurrentStage != 11)
                return engine.CreateBoss<Octopus>(origin)?.Target;

            Octopus body = engine.Entities.Create<Octopus>(new { Origin = origin, Fortress = true, SpawnOnCameraColumn = true });
            body?.Place(respawnable: false);
            return body;
        }, typeof(Octopus));
        registry.Register(OriginalGame.X1, 0x0A, (engine, variant, origin) =>
        {
            if (engine.CurrentGame != OriginalGame.X1 || engine.CurrentStage != 11)
                return engine.CreateBoss<Chameleon>(origin)?.Target;

            Chameleon body = engine.Entities.Create<Chameleon>(new { Origin = origin, Fortress = true, SpawnOnCameraColumn = true });
            body?.Place(respawnable: false);
            return body;
        }, typeof(Chameleon));
        registry.Register(OriginalGame.X1, 0x0C, (engine, variant, origin) =>
        {
            if (engine.CurrentGame != OriginalGame.X1 || engine.CurrentStage != 11)
                return engine.CreateBoss<Mammoth>(origin)?.Target;

            Mammoth body = engine.Entities.Create<Mammoth>(new { Origin = origin, Fortress = true, SpawnOnCameraColumn = true });
            body?.Place(respawnable: false);
            return body;
        }, typeof(Mammoth));
        registry.Register(OriginalGame.X1, 0x14, (engine, variant, origin) =>
        {
            if (engine.CurrentGame != OriginalGame.X1 || engine.CurrentStage != 11)
                return engine.CreateBoss<Armadillo>(origin)?.Target;

            Armadillo body = engine.Entities.Create<Armadillo>(new { Origin = origin, Fortress = true, SpawnOnCameraColumn = true });
            body?.Place(respawnable: false);
            return body;
        }, typeof(Armadillo));
        registry.Register(OriginalGame.X1, 0x31, (engine, variant, origin) =>
        {
            if (engine.CurrentGame != OriginalGame.X1 || engine.CurrentStage != 11)
                return engine.CreateBoss<Mandrill>(origin)?.Target;

            Mandrill body = engine.Entities.Create<Mandrill>(new { Origin = origin, Fortress = true, SpawnOnCameraColumn = true });
            body?.Place(respawnable: false);
            return body;
        }, typeof(Mandrill));
        registry.Register(OriginalGame.X1, 0x05, (engine, variant, origin) =>
        {
            if (variant != 0) return null;
            if (engine.CurrentGame != OriginalGame.X1 || engine.CurrentStage != 9)
                return engine.CreateBoss<Kuwanger>(origin)?.Target;

            // Spawn with the room column so the clear gate sees the occupant
            // even while the door is still closing. Bosspider keeps its placement.
            Kuwanger body = engine.Entities.Create<Kuwanger>(new { Origin = origin, Fortress = true, SpawnOnCameraColumn = true });
            body?.Place(respawnable: false);
            return body;
        }, typeof(Kuwanger));
        registry.Register(OriginalGame.X1, 0x5D, (engine, variant, origin) =>
            engine.CreateBoss<RangdaRoom>(origin)?.Target, typeof(RangdaRoom));
        registry.Register(OriginalGame.X1, 0x62, (engine, variant, origin) =>
            engine.CreateBoss<DRexRoom>(origin)?.Target, typeof(DRexRoom));
        registry.Register(OriginalGame.X1, 0x63, (engine, subtype, origin) => (Sprite) engine.AddBosspider(subtype, origin));
    }
}
