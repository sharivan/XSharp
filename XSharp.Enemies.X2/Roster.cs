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
        ContentEnemyRegistration.Register(registry, OriginalGame.X2, Definitions.Where(d => d.Art.EventId is not 0x04 and not 0x2F));
        registry.Register(OriginalGame.X2, 0x04, (engine, subtype, origin) =>
        {
            XSharp.Engine.X2EnemyFactories.EnsureDispatcher(engine);
            return ContentEnemyRegistration.Create(engine, Slidame.Data, subtype, origin);
        });
        registry.Register(OriginalGame.X2, 0x2F, (engine, subtype, origin) => subtype != 1
            ? ContentEnemyRegistration.Create(engine, RideroidG.Data, subtype, origin) : null);
    }
}
