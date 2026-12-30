using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

public sealed class X2BossesModule : IGameContentModule
{
    public string Id => "XSharp.Bosses.X2";
    private static T PlaceRematch<T>(BaseEngine engine, Vector origin) where T : X2Maverick, new()
    {
        var candidate = engine.Entities.Create<T>(new { Origin = origin, SpawnOnCameraColumn = true })?.Target;
        candidate?.Place(respawnable: false);
        return candidate;
    }

    public void Register(EnemyContentRegistry registry)
    {
        // A sandbox can load the boss module without a matching asset
        // package. Dialogue and actors must see the same final-room banks.
        registry.RegisterObjectAssets(typeof(X2BossesModule).Assembly);
        registry.Register(OriginalGame.X2, 0x67, X2NeoSigma.PlaceRoom, typeof(X2NeoSigma));
        registry.Register(OriginalGame.X2, 0x68, X2FinalZero.PlaceRoom, typeof(X2FinalZero));
        registry.Register(OriginalGame.X2, 0x36, X2HunterEncounter.PlaceRoom, typeof(X2HunterEncounter));
        registry.RegisterEntityFactory("logic_x2_hunter_room", X2HunterEncounter.FromWater);
        // The horizontal hatch only posts its closing cue. CF-0 is
        // a separate camera event, also after a checkpoint-two retry.
        registry.Register(OriginalGame.X2, 0x0E, (engine, variant, origin) =>
        {
            if (engine.CurrentStage != 0 || variant != 0) return null;
            Mechaniloid boss = engine.Entities.Create<Mechaniloid>(new { Origin = origin, SpawnOnCameraColumn = true });
            boss?.Place(respawnable: false);
            return boss;
        }, typeof(Mechaniloid));
        registry.Register(OriginalGame.X2, 0x5A, (engine, variant, origin) =>
            engine.CurrentStage == 9 && variant == 0 ? engine.CreateBoss<Violen>(origin)?.Target : null,
            typeof(Violen));
        registry.Register(OriginalGame.X2, 0x61, (engine, variant, origin) =>
            engine.CurrentStage == 10 && variant == 0 ? engine.CreateBoss<SergesTank>(origin)?.Target : null,
            typeof(SergesTank));
        registry.Register(OriginalGame.X2, 0x59, (engine, variant, origin) =>
            engine.CurrentStage == 11 && variant == 0 ? engine.CreateBoss<AgileFlyer>(origin)?.Target : null,
            typeof(AgileFlyer));
        registry.Register(OriginalGame.X2, 0x35, (engine, variant, origin) =>
        {
            // Only the primary body is placed. The other roles are born from its requests.
            if (variant != 0) return null;
            OverdriveOstrich body = engine.Entities.Create<OverdriveOstrich>(new { Origin = origin, SpawnOnCameraColumn = true, Rematch = engine.CurrentStage == 12 });
            body?.Place(respawnable: false);
            return body;
        }, typeof(OverdriveOstrich));
        registry.Register(OriginalGame.X2, 0x23, (engine, variant, origin) =>
        {
            if (variant != 0) return null;
            if (engine.CurrentStage == 12) return PlaceRematch<WireSponge>(engine, origin);
            return engine.CreateBoss<WireSponge>(origin)?.Target;
        }, typeof(WireSponge));
        registry.Register(OriginalGame.X2, 0x38, (engine, variant, origin) =>
        {
            if (variant != 0) return null;
            if (engine.CurrentStage == 12) return PlaceRematch<FlameStag>(engine, origin);
            return engine.CreateBoss<FlameStag>(origin)?.Target;
        }, typeof(FlameStag));
        registry.Register(OriginalGame.X2, 0x3B, (engine, variant, origin) =>
        {
            if (variant != 0) return null;
            if (engine.CurrentStage == 12) return PlaceRematch<MorphMoth>(engine, origin);
            return engine.CreateBoss<MorphMoth>(origin)?.Target;
        }, typeof(MorphMoth));
        // The two Gator placements share their origin. The body starts
        // the floor controller both at the door and after the pad.
        registry.Register(OriginalGame.X2, 0x45, (engine, variant, origin) =>
        {
            if (variant != 0 || engine.CurrentStage is not (8 or 12)) return null;
            return engine.Entities.Create<WheelGatorArena>(new { Origin = origin })?.Target;
        }, typeof(WheelGatorArena));
        registry.Register(OriginalGame.X2, 0x3C, (engine, variant, origin) =>
        {
            if (variant != 0) return null;
            if (engine.CurrentStage == 12) return PlaceRematch<WheelGator>(engine, origin);
            if (engine.CurrentStage != 8) return null;
            return engine.CreateBoss<WheelGator>(origin)?.Target;
        }, typeof(WheelGator));
        registry.Register(OriginalGame.X2, 0x34, (engine, variant, origin) =>
        {
            if (variant != 0) return null;
            if (engine.CurrentStage == 12) return PlaceRematch<MagnaCentipede>(engine, origin);
            if (engine.CurrentStage != 5 || engine.X2FinalStage) return null;
            return engine.CreateBoss<MagnaCentipede>(origin)?.Target;
        }, typeof(MagnaCentipede));
        registry.Register(OriginalGame.X2, 0x1D, (engine, variant, origin) =>
        {
            if (variant != 0) return null;
            if (engine.CurrentStage == 12) return PlaceRematch<CrystalSnail>(engine, origin);
            return engine.CreateBoss<CrystalSnail>(origin)?.Target;
        }, typeof(CrystalSnail));
        registry.Register(OriginalGame.X2, 0x1E, (engine, variant, origin) =>
        {
            if (variant != 0) return null;
            if (engine.CurrentStage != 12)
                return engine.CreateBoss<BubbleCrab>(origin)?.Target;

            // $29:FD64 is admitted by the destination checkpoint.
            BubbleCrab body = engine.Entities.Create<BubbleCrab>(new
            {
                Origin = origin, SpawnOnCameraColumn = true, Rematch = true
            });
            body?.Place(respawnable: false);
            return body;
        }, typeof(BubbleCrab));
        registry.Register(OriginalGame.X2, 0x3E, (engine, variant, origin) =>
        {
            if (variant != 0) return null;
            OverdriveRocket rocket = engine.Entities.Create<OverdriveRocket>(new { Origin = origin, SpawnOnCameraColumn = true });
            rocket?.Place(respawnable: false);
            return rocket;
        }, typeof(OverdriveRocket));
    }
}
