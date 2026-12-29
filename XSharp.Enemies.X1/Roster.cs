using XSharp.Enemies.Common;
using XSharp.Engine.Content;

namespace XSharp.Enemies.X1;

/// <summary>Common enemies and hostile devices missing from the legacy X1 implementation.</summary>
public static class X1EnemyRoster
{
    public static IReadOnlyList<EnemyDefinition> Definitions
    {
        get;
    } = Array.AsReadOnly(new[]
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
        SeaAttacker.Data, Flamer.Data, SlideCannon.Data, ScrapRobo.Data, Creeper.Data,
    });
    public static IReadOnlyList<EnemyDefinition> Variants
    {
        get;
    } = Array.AsReadOnly(new[]
    {
        BattonBone.Data, BattonM501.Data, ArmorSoldierPilot.Data, Iworm.Data,
        GroundSineFaller.Data, Scrap.Data, SlideCannonBase.Data
    });
    internal static void Register(EnemyContentRegistry registry)
    {
        ContentEnemyRegistration.Register(registry, OriginalGame.X1, Definitions.Where(d => d.Art.EventId is not (0x2F or 0x49)));
        registry.Register(OriginalGame.X1, 0x2F, (engine, subtype, origin) => subtype == 0 || (subtype & 0x80) != 0
            ? ContentEnemyRegistration.Create(engine, ArmorSoldier.Data, subtype, origin) : null);
        registry.Register(OriginalGame.X1, 0x2D, (engine, subtype, origin) => ContentEnemyRegistration.Create(engine,
            subtype == 0 ? BattonM501.Data : BattonBone.Data, subtype, origin));
        registry.Register(OriginalGame.X1, 0x68, (engine, subtype, origin) =>
        {
            FortressEmitter source = engine.Entities.Create<FortressEmitter>(new
            {
                Origin = origin, FacesRight = (subtype & 0x40) != 0
            });
            source.Place();
            return source;
        }, typeof(FortressEmitter));
    }
}
