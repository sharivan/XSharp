using XSharp.Engine.Content;

namespace XSharp.Bosses.X3;

public sealed class X3BossesModule : IGameContentModule
{
    public string Id => "XSharp.Bosses.X3";
    public void Register(EnemyContentRegistry registry)
    {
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
        registry.Register(OriginalGame.X3, PressDisposerControl.Event, (engine, variant, origin) =>
        {
            if (variant != 0 || engine.CurrentStage != 10) return null;
            return engine.CreateBoss<PressDisposer>(origin)?.Target;
        }, typeof(PressDisposer));
        registry.Register(OriginalGame.X3, 0x52, (engine, variant, origin) =>
        {
            // Only the stage encounter owns the exit door. The fortress event
            // shares its map with other bosses and needs teleporter admission.
            if (variant != 0 || engine.CurrentStage == 12) return null;
            return engine.CreateBoss<BlizzardBuffalo>(origin)?.Target;
        }, typeof(BlizzardBuffalo));
        registry.Register(OriginalGame.X3, 0x53, (engine, variant, origin) =>
        {
            if (variant != 0 || engine.CurrentStage == 12) return null;
            return engine.CreateBoss<BlastHornet>(origin)?.Target;
        }, typeof(BlastHornet));
        registry.Register(OriginalGame.X3, 0x59, (engine, variant, origin) =>
        {
            if (variant != 0 || engine.CurrentStage == 12) return null;
            return engine.CreateBoss<GravityBeetle>(origin)?.Target;
        }, typeof(GravityBeetle));
        registry.Register(OriginalGame.X3, ToxicSeahorseControl.EventId, (engine, variant, origin) =>
        {
            if (variant != 0 || engine.CurrentStage == 12) return null;
            return engine.CreateBoss<ToxicSeahorse>(origin)?.Target;
        }, typeof(ToxicSeahorse));
        registry.Register(OriginalGame.X3, VoltCatfishControl.EventId, (engine, variant, origin) =>
        {
            if (variant != 0 || engine.CurrentStage == 12) return null;
            return engine.CreateBoss<VoltCatfish>(origin)?.Target;
        }, typeof(VoltCatfish));
        registry.Register(OriginalGame.X3, CrushCrawfishControl.EventId, (engine, variant, origin) =>
        {
            if (variant != 0 || engine.CurrentStage == 12) return null;
            return engine.CreateBoss<CrushCrawfish>(origin)?.Target;
        }, typeof(CrushCrawfish));
        registry.Register(OriginalGame.X3, 0x55, (engine, variant, origin) =>
        {
            if (variant != 0 || engine.CurrentStage == 12) return null;
            return engine.CreateBoss<TunnelRhino>(origin)?.Target;
        }, typeof(TunnelRhino));
        registry.Register(OriginalGame.X3, 0x56, (engine, variant, origin) =>
        {
            if (variant != 0 || engine.CurrentStage == 12) return null;
            return engine.CreateBoss<NeonTiger>(origin)?.Target;
        }, typeof(NeonTiger));
    }
}
