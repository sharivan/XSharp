using XSharp.Engine.Content;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X1;

/// <summary>Common enemies and hostile devices missing from the legacy X1 implementation.</summary>
public static class X1EnemyRoster
{
    public static IReadOnlyList<EnemyDefinition> Definitions { get; } = Array.AsReadOnly(new[]
    {
        Planty.Data,
        Crusher.Data,
        RoadAttacker.Data,
        DodgeBlaster.Data,
        Gulpfer.Data,
        MadPecker.Data,
        Amenhopper.Data,
        BallDeVoux.Data,
        MoleBorer.Data,
        ArmorSoldier.Data,
        CragMan.Data,
        MetalWing.Data,
        Hotarion.Data,
        Compressor.Data,
        LadderYadder.Data,
        RayField.Data,
        RayTrap.Data,
        Missile.Data,
        FlamePillar.Data,
        SkyClaw.Data,
        RollingGabyoall.Data,
        DeathRogumerCannon.Data,
        LiftCannon.Data,
    });
    internal static void Register(EnemyContentRegistry registry)
    {
        ContentEnemyRegistration.Register(registry, OriginalGame.X1, Definitions);
        registry.Register(OriginalGame.X1, 0x68, (engine, subtype, origin) => ContentEnemyRegistration.Create(engine, MadPecker.Data, subtype, origin));
    }
}
