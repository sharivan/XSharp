using XSharp.Engine;
using XSharp.Engine.Content;

namespace XSharp.Enemies.X2;

public sealed class X2EnemiesModule : IGameContentModule
{
    /// <summary>Register Aclanda's event 5B factory. The demo enables it; other hosts choose their content explicitly.</summary>
    public bool EnableAclanda
    {
        get; init;
    }
    public string Id => "XSharp.Enemies.X2";
    public void Register(EnemyContentRegistry registry)
    {
        registry.RegisterObjectAssets(typeof(X2EnemiesModule).Assembly);
        X2EnemyRoster.Register(registry);
        registry.RegisterSilentX2Explosion(static (engine, origin) =>
            X2ActorDispatcher.SpawnExplosionEffect(engine, origin, soundHandled: true), typeof(X2EnemyExplosion));
        registry.Register(OriginalGame.X2, 0x33, RaiderKiller.Create, typeof(RaiderKiller));
        registry.Register(OriginalGame.X2, 0x3D, TargetingScanner.Create, typeof(TargetingScanner));
        registry.RegisterSubtype(OriginalGame.X2, 0x1C, 0, GreenhousePlatform.Create);
        registry.RegisterSubtype(OriginalGame.X2, 0x20, 0, X2WeatherOrb.Create);
        registry.RegisterSubtype(OriginalGame.X2, 0x2E, 0, X2LavaRise.Create);
        registry.RegisterSubtype(OriginalGame.X2, 0x46, 0, X2SandMachine.Create);
        registry.RegisterSubtype(OriginalGame.X2, 0x58, 1, Tubamail.PlaceDescending);
        registry.Register(OriginalGame.X2, 0x40, IceBlock.Create, typeof(IceBlock));
        registry.Register(OriginalGame.X2, 0x42, WheelGatorBarrier.Create, typeof(WheelGatorBarrier));
        registry.Register(OriginalGame.X2, 0x4F, CrystalBridge.Create, typeof(CrystalBridge));
        registry.Register(OriginalGame.X2, 0x50, X2BattonBone.Create, typeof(X2BattonBone));
        registry.Register(OriginalGame.X2, 0x51, CrystalBlock.Create, typeof(CrystalBlock));
        registry.Register(OriginalGame.X2, 0x48, OstrichSegmentedSlope.Create, typeof(OstrichSegmentedSlope));
        registry.Register(OriginalGame.X2, 0x52, OstrichRamp.Create, typeof(OstrichRamp));
        registry.Register(OriginalGame.X2, 0x53, MagnaQuartz.Create, typeof(MagnaQuartz));
        registry.Register(OriginalGame.X2, 0x54, BleckerFloor.Create, typeof(BleckerFloor));
        registry.Register(OriginalGame.X2, 0x55, BleckerSpotlight.Create, typeof(BleckerSpotlight));
        registry.RegisterCameraEnemyAdmission(OriginalGame.X2, X2ActorDispatcher.AdmitCameraEnemy,
            X2ActorDispatcher.AdmitCameraMarker);
        registry.RegisterEntityFactory("logic_x2_assembly_marker", X2AssemblyMarker.PlaceNative);
        registry.RegisterEntityFactory("logic_x2_volcano_transfer", X2VolcanoTransfer.PlaceNative);
        registry.RegisterEntityFactory("logic_x2_centipede_columns", CentipedeBlockSource.PlaceNative);
        registry.RegisterEntityFactory("logic_x2_rightod_observer", X2RightodObserver.PlaceNative);
        registry.RegisterEntityFactory("logic_x2_rightod_lightning", X2RightodLightning.PlaceNative);
        registry.RegisterLegacyType("XSharp", typeof(XSharp.Engine.Entities.Enemies.Scriver));
        registry.RegisterLegacyType("XSharp", typeof(XSharp.Engine.Entities.Enemies.ScriverState));
        registry.Register(OriginalGame.X2, 0x09, (engine, subtype, origin) => (XSharp.Engine.Entities.Sprite) engine.AddScriver(subtype, origin));
        if (EnableAclanda)
            registry.Register(OriginalGame.X2, 0x5B, (engine, subtype, origin) =>
                (subtype & 15) == 0 ? (XSharp.Engine.Entities.Sprite) engine.AddAclanda(subtype, origin) : null);
    }
}
