using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies.Bosses;

namespace XSharp.Bosses.X3;

public sealed class X3BossesModule : IGameContentModule
{
    public string Id => "XSharp.Bosses.X3";
    public void Register(EnemyContentRegistry registry)
    {
        registry.RegisterEntityFactory("logic_x3_maoh_stage", (engine, origin) =>
        {
            if (engine.CurrentGame != OriginalGame.X3 || engine.CurrentStage != 0)
                throw new InvalidOperationException("Maoh's room requires the X3 opening stage.");
            var marker = engine.Entities.Create<MaohStage>(new { Origin = origin, SpawnOnCameraColumn = true }).Target;
            marker.Place(respawnable: false);
            return marker;
        });
        registry.RegisterEntityFactory("logic_x3_hatch", (engine, origin) =>
        {
            if (engine.CurrentGame != OriginalGame.X3 || engine.CurrentStage != 13)
                throw new InvalidOperationException("The upward hatch requires the X3 final stage.");
            var panel = engine.Entities.Create<DopplerHatch>(new { Origin = origin, SpawnOnCameraColumn = true }).Target;
            panel.Place(respawnable: false);
            return panel;
        });
        registry.RegisterEntityFactory("logic_x3_corridor", (engine, origin) =>
        {
            if (engine.CurrentGame != OriginalGame.X3 || engine.CurrentStage != 13)
                throw new InvalidOperationException("The escape corridor requires the X3 final stage.");
            var marker = engine.Entities.Create<DopplerCorridor>(new { Origin = origin, SpawnOnCameraColumn = true }).Target;
            marker.Place(respawnable: false);
            return marker;
        });
        // The final room admits one body while the hatch is moving.
        // $05:97F1 changes its selector in place after the first defeat.
        registry.Register(OriginalGame.X3, 0x5E, (engine, variant, origin) =>
        {
            if (variant != 0 || engine.CurrentStage != 13) return null;
            var actor = engine.Entities.Create<DopplerSigma>(new { Origin = origin, SpawnOnCameraColumn = true }).Target;
            actor.Place(respawnable: false);
            return actor;
        }, typeof(DopplerSigma));
        registry.Register(OriginalGame.X3, 0x46, (engine, variant, origin) =>
        {
            if (variant != 0 || engine.CurrentStage is < 1 or > 8) return null;
            BitOfficer actor = engine.Entities.Create<BitOfficer>(new { Origin = origin, SpawnOnCameraColumn = true });
            actor?.Place(respawnable: false);
            return actor;
        }, typeof(BitOfficer));
        registry.Register(OriginalGame.X3, 0x47, (engine, variant, origin) =>
        {
            if (variant != 0 || engine.CurrentStage is < 1 or > 8) return null;
            ByteOfficer actor = engine.Entities.Create<ByteOfficer>(new { Origin = origin, SpawnOnCameraColumn = true });
            actor?.Place(respawnable: false);
            return actor;
        }, typeof(ByteOfficer));
        registry.Register(OriginalGame.X3, VoltKurageilControl.Event, (engine, variant, origin) =>
        {
            if (variant != 0 || engine.CurrentStage != 11) return null;
            return engine.CreateBoss<VoltKurageil>(origin)?.Target;
        }, typeof(VoltKurageil));
        registry.Register(OriginalGame.X3, 0x48, (engine, variant, origin) =>
        {
            if (variant > 1 || engine.CurrentStage != 12) return null;
            if (variant == 0) return engine.CreateBoss<DoctorDoppler>(origin)?.Target;
            DoctorDopplerStaging actor = engine.Entities.Create<DoctorDopplerStaging>(new { Origin = origin, SpawnOnCameraColumn = true });
            actor?.Place(respawnable: false);
            return actor;
        }, typeof(DoctorDoppler));
        registry.Register(OriginalGame.X3, 0x49, (engine, variant, origin) =>
        {
            if (variant != 0 || engine.CurrentStage != 9) return null;
            return engine.CreateBoss<VileMkII>(origin)?.Target;
        }, typeof(VileMkII));
        registry.Register(OriginalGame.X3, 0x63, (engine, variant, origin) =>
        {
            if (variant != 0 || engine.CurrentStage != 14) return null;
            return engine.CreateBoss<VileMkII>(origin)?.Target;
        }, typeof(VileMkII));
        registry.Register(OriginalGame.X3, 0x45, (engine, variant, origin) =>
        {
            if (variant != 0 || engine.CurrentStage != 10) return null;
            return engine.CreateBoss<Godkarmachine>(origin)?.Target;
        }, typeof(Godkarmachine));
        registry.Register(OriginalGame.X3, MaohControl.EventId, (engine, variant, origin) =>
        {
            if (variant != 0 || engine.CurrentStage != 0) return null;
            var body = engine.CreateBoss<Maoh>(origin)?.Target;
            if (engine.UseOriginalObjectSlots) body?.Place(respawnable: false);
            return body;
        }, typeof(Maoh));
        registry.Register(OriginalGame.X3, PressDisposerControl.Event, (engine, variant, origin) =>
        {
            if (variant != 0 || engine.CurrentStage != 10) return null;
            return engine.CreateBoss<PressDisposer>(origin)?.Target;
        }, typeof(PressDisposer));
        RegisterMaverick<BlizzardBuffalo>(registry, 0x52);
        RegisterMaverick<BlastHornet>(registry, 0x53);
        RegisterMaverick<GravityBeetle>(registry, 0x59);
        RegisterMaverick<ToxicSeahorse>(registry, ToxicSeahorseControl.EventId);
        RegisterMaverick<VoltCatfish>(registry, VoltCatfishControl.EventId);
        RegisterMaverick<CrushCrawfish>(registry, CrushCrawfishControl.EventId);
        RegisterMaverick<TunnelRhino>(registry, 0x55);
        RegisterMaverick<NeonTiger>(registry, 0x56);
    }

    private static void RegisterMaverick<T>(EnemyContentRegistry registry, ushort id) where T : Boss, new()
    {
        registry.Register(OriginalGame.X3, id, (engine, variant, origin) =>
        {
            if (variant != 0) return null;
            return engine.CurrentStage == 12
                ? engine.CreateDopplerCandidate<T>(id, origin)
                : engine.CreateBoss<T>(origin)?.Target;
        }, typeof(T));
    }
}
