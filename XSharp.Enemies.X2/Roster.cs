using XSharp.Enemies.Common;
using XSharp.Engine.Content;

namespace XSharp.Enemies.X2;

public static class X2EnemyRoster
{
    public static IReadOnlyList<EnemyDefinition> Definitions
    {
        get;
    } = Array.AsReadOnly(new[]
    {
        Slidame.Data,
        MechaArm.Data,
        ChopRegister.Data,
        Scrambler.Data,
        PararoidR5.Data,
        CannonDriver.Data,
        PararoidV1.Data,
        HangedReploid.Data,
        PararoidS38.Data,
        GarakutaRobot.Data,
        CroakerHopper.Data,
        Fishern.Data,
        SoleSolar.Data,
        BarWaying.Data,
        Morgun.Data,
        SkyFarmer.Data, WeatherSeed.Data,
        Beetron.Data,
        Rightod.Data,
        Sabottein.Data,
        SeaCanthller.Data,
        BariteLaser.Data,
        RideroidG.Data,
        GasPipe.Data,
        JellySeeker.Data,
        Blecker.Data,
        Installer.Data,
        BarrierAttacker.Data,
        Tiranos.Data,
        Refleczer.Data,
        RoadRider.Data,
        DiskBoy08.Data,
        TubamailS.Data,
        CrashRoader.Data,
    });
    internal static void Register(EnemyContentRegistry registry)
    {
        foreach (var definition in Definitions)
        {
            if (!definition.Art.Game.Equals("X2", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Enemy registered against another original game.");
            OriginalObjectFactory create = (engine, subtype, origin) =>
            {
                // $29:8000 redispatches the existing sword placement on
                // the return visit. The level still contains event $08.
                if (definition.Art.EventId == 0x08 && subtype == 0 && engine.X2FinalStage)
                {
                    // $29:CF64 creates these four type 3 actors from a
                    // projectile. None is an ordinary map 05 placement.
                    engine.PrecacheEntityAssets<XSharp.Engine.Entities.Enemies.Scriver>();
                    engine.PrecacheEntityAssets<Tiranos>();
                    engine.PrecacheEntityAssets<Fishern>();
                    engine.PrecacheEntityAssets<Tubamail>();
                    engine.Content.TryCreate(OriginalGame.X2, 0x68, engine, subtype, origin, out var encounter);
                    return encounter;
                }
                if (definition.Art.EventId == 0x2F && subtype == 1) return null;
                // Prepare the optional dispatcher during level load, even in
                // rooms without Aclanda, Scriver or Slidame.
                if (definition.Art.EventId == 0x04 || X2ActorDispatcher.SharesCameraScan(engine))
                    XSharp.Engine.X2EnemyFactories.EnsureDispatcher(engine);
                var enemy = ContentEnemyRegistration.Create(engine, definition, subtype, origin);
                if (enemy is CannonDriver { Deployment: CannonDriverDeployment.Introductory } driver &&
                    engine.CurrentGame == OriginalGame.X2 && engine.CurrentLevel == 0)
                {
                    XSharp.Engine.X2EnemyFactories.EnsureDispatcher(engine).EnableIntroBike();
                    driver.FollowIntroBike = true;
                }
                return enemy;
            };
            // The optional vehicle resolves its fragment provider from the pilot's type.
            registry.Register(OriginalGame.X2, (ushort) definition.Art.EventId, create,
                definition.ActorType == typeof(RideroidG) ? definition.ActorType : null);
            if (definition.ActorType == typeof(GasPipe))
            {
                // The fortress vents use the same graphics and direction bits as $30.
                registry.Register(OriginalGame.X2, 0x6A, (engine, subtype, origin) =>
                {
                    var pipe = (GasPipe) create(engine, subtype, origin);
                    pipe.ContinuousFire = true;
                    return pipe;
                }, typeof(GasPipe));
            }
            if (definition.ActorType == typeof(RideroidG))
                registry.RegisterEntityFactory("enemy_rideroid_g", (engine, origin) => create(engine, 0, origin));
        }
    }
}
