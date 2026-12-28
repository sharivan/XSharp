using XSharp.Engine.Content;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

public sealed class X2BossesModule : IGameContentModule
{
    public string Id => "XSharp.Bosses.X2";
    public void Register(EnemyContentRegistry registry)
    {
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
            // Stage 12 needs teleporter admission rather than a second-door event.
            if (variant != 0 || engine.CurrentStage == 12) return null;
            return engine.CreateBoss<WireSponge>(origin)?.Target;
        }, typeof(WireSponge));
        registry.Register(OriginalGame.X2, 0x38, (engine, variant, origin) =>
        {
            // Stage 12 needs teleporter admission rather than a second-door event.
            if (variant != 0 || engine.CurrentStage == 12) return null;
            return engine.CreateBoss<FlameStag>(origin)?.Target;
        }, typeof(FlameStag));
        registry.Register(OriginalGame.X2, 0x3B, (engine, variant, origin) =>
        {
            // Stage 12 needs teleporter admission rather than a second-door event.
            if (variant != 0 || engine.CurrentStage == 12) return null;
            return engine.CreateBoss<MorphMoth>(origin)?.Target;
        }, typeof(MorphMoth));
        // The paired placements share an origin but only $3C owns the door.
        // Stage 12 requires its own teleport admission.
        registry.Register(OriginalGame.X2, 0x45, (engine, variant, origin) =>
        {
            if (variant != 0 || engine.CurrentStage != 8) return null;
            return engine.Entities.Create<WheelGatorArena>(new { Origin = origin })?.Target;
        }, typeof(WheelGatorArena));
        registry.Register(OriginalGame.X2, 0x3C, (engine, variant, origin) =>
        {
            if (variant != 0 || engine.CurrentStage != 8) return null;
            return engine.CreateBoss<WheelGator>(origin)?.Target;
        }, typeof(WheelGator));
        registry.Register(OriginalGame.X2, 0x34, (engine, variant, origin) =>
        {
            // Only stage 05 admits the body through the second door. The fortress uses a pad.
            if (variant != 0 || engine.CurrentStage != 5) return null;
            return engine.CreateBoss<MagnaCentipede>(origin)?.Target;
        }, typeof(MagnaCentipede));
        registry.Register(OriginalGame.X2, 0x1D, (engine, variant, origin) =>
        {
            // The fortress transfer selects a different entry page from the regular door.
            if (variant != 0 || engine.CurrentStage == 12) return null;
            return engine.CreateBoss<CrystalSnail>(origin)?.Target;
        }, typeof(CrystalSnail));
        registry.Register(OriginalGame.X2, 0x1E, (engine, variant, origin) =>
        {
            if (variant != 0) return null;
            if (engine.CurrentStage != 12)
                return engine.CreateBoss<BubbleCrab>(origin)?.Target;

            // $29:FD64 is the sole primary Crab placement in the fortress.
            // Leave the room owner alone until a transfer exposes this event.
            if (origin != new Vector(384, 1175)) return null;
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
