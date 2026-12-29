using XSharp.Enemies.Common;
using XSharp.Engine.Content;

namespace XSharp.Enemies.X3;

public static class X3EnemyRoster
{
    public static IReadOnlyList<EnemyDefinition> Definitions
    {
        get;
    } = Array.AsReadOnly(new[]
    {
        Blady.Data,
        EarthCommander.Data,
        NotorBanger.Data,
        Escanail.Data,
        Caterkiller.Data,
        DrimoleW.Data,
        Helit.Data,
        WallCancer.Data,
        CarryArm.Data,
        // Event 10 redirects to a fixed screen/palette controller ($07:B440),
        // not the guessed RayTrapper actor. Do not spawn a Hotareeca copy for it.
        Crablaster.Data,
        MetaCapsule.Data,
        HeadGunner.Data,
        GansekiMine.Data,
        MineTortoise.Data,
        WildTank.Data,
        Victoroid.Data,
        Tombort.Data,
        Atareeter.Data,
        SnowRider.Data,
        WindTurbine.Data,
        WalkBlaster.Data,
        IwanDeVoux.Data,
        DrillWaying.Data,
        HammaHamma.Data,
        WallShock.Data,
        GansekiCarrier.Data,
        Trapper.Data,
        MudPourer.Data,
        Hotareeca.Data,
        Hangerter.Data,
    });
    public static IReadOnlyList<EnemyDefinition> Variants
    {
        get;
    } = Array.AsReadOnly(new[]
    {
        HeadGunnerCustomer.Data, VictoroidCustomer.Data, IceDeVoux.Data, SnowRiderPilot.Data
    });
    internal static void Register(EnemyContentRegistry registry)
    {
        ContentEnemyRegistration.Register(registry, OriginalGame.X3, Definitions.Where(d => d.Art.EventId is not (0x18 or 0x1E or 0x29)));
        registry.Register(OriginalGame.X3, 0x18, (engine, subtype, origin) => ContentEnemyRegistration.Create(engine,
            (subtype & 0x80) != 0 ? HeadGunnerCustomer.Data : HeadGunner.Data, subtype, origin));
        registry.Register(OriginalGame.X3, 0x1E, (engine, subtype, origin) => ContentEnemyRegistration.Create(engine,
            subtype == 1 ? VictoroidCustomer.Data : Victoroid.Data, subtype, origin));
        registry.Register(OriginalGame.X3, 0x20, (engine, subtype, origin) =>
        {
            if (subtype > 1) return null;
            var section = engine.Entities.Create<FallingCeiling>(new { Origin = origin, Scripted = subtype == 1 }).Target;
            section.Place(respawnable: false);
            return section;
        }, typeof(FallingCeiling));
        registry.Register(OriginalGame.X3, 0x21, (engine, subtype, origin) =>
        {
            if (subtype != 0) return null;
            var panel = engine.Entities.Create<MineImpactWall>(new { Origin = origin }).Target;
            panel.Place(respawnable: false);
            return panel;
        }, typeof(MineImpactWall));
        // $07:DEAF dispatches by byte offset. The on-foot placement skips the vehicle and its ejection.
        registry.RegisterSubtype(OriginalGame.X3, 0x23, 2, (engine, subtype, origin) =>
            ContentEnemyRegistration.Create(engine, SnowRiderPilot.Data, subtype, origin));
        registry.Register(OriginalGame.X3, 0x25, (engine, subtype, origin) =>
        {
            if (subtype > byte.MaxValue) return null;
            var bridge = engine.Entities.Create<BeetleBridge>(new { Origin = origin, SectionCount = (byte)subtype }).Target;
            bridge.Place(respawnable: false);
            return bridge;
        }, typeof(BeetleBridge));
        registry.Register(OriginalGame.X3, 0x27, (engine, _, origin) =>
        {
            var head = engine.Entities.Create<WormSeeker>(new { Origin = origin }).Target;
            head.Place();
            return head;
        }, typeof(WormSeeker));
        registry.Register(OriginalGame.X3, 0x29, (engine, subtype, origin) => ContentEnemyRegistration.Create(engine,
            engine.CurrentLevel is 1 or 2 ? IceDeVoux.Data : IwanDeVoux.Data, subtype, origin));
        registry.Register(OriginalGame.X3, 0x2A, (engine, _, origin) =>
        {
            var unit = engine.Entities.Create<CrawfishControlUnit>(new { Origin = origin }).Target;
            unit.Place();
            return unit;
        }, typeof(CrawfishControlUnit));
        registry.Register(OriginalGame.X3, 0x2C, (engine, _, origin) =>
        {
            var projector = engine.Entities.Create<Genjibo>(new { Origin = origin }).Target;
            projector.Place();
            return projector;
        }, typeof(Genjibo));
        registry.Register(OriginalGame.X3, 0x30, (engine, _, origin) =>
        {
            var boss = engine.Entities.Create<HellCrusher>(new { Origin = origin }).Target;
            boss.Place();
            return boss;
        }, typeof(HellCrusher));
        registry.Register(OriginalGame.X3, 0x33, (engine, subtype, origin) =>
        {
            var rock = engine.Entities.Create<RollingRock>(new
            {
                Origin = origin,
                Release = subtype switch
                {
                    0 => RockRelease.Left,
                    1 => RockRelease.Right,
                    2 => RockRelease.Drop,
                    _ => RockRelease.Inactive
                }
            }).Target;
            rock.Place();
            return rock;
        }, typeof(RollingRock));
        registry.Register(OriginalGame.X3, 0x34, (engine, subtype, origin) =>
        {
            var rock = engine.Entities.Create<HangingRock>(new
            {
                Origin = origin,
                Backdrop = subtype == 1 ? RockBackdrop.Cavern : RockBackdrop.Empty
            }).Target;
            rock.Place();
            return rock;
        }, typeof(HangingRock));
        registry.Register(OriginalGame.X3, 0x36, (engine, subtype, origin) =>
        {
            if (subtype >= 8) return null;
            var strip = engine.Entities.Create<DopplerSpikeStrip>(new { Origin = origin, Subtype = (byte)subtype }).Target;
            strip.Place(respawnable: false);
            return strip;
        }, typeof(DopplerSpikeStrip));
        registry.Register(OriginalGame.X3, 0x38, (engine, subtype, origin) =>
        {
            if (subtype != 0) return null;
            var wall = engine.Entities.Create<DopplerWall>(new { Origin = origin }).Target;
            wall.Place();
            return wall;
        }, typeof(DopplerWall));
        registry.Register(OriginalGame.X3, 0x3B, (engine, subtype, origin) =>
        {
            if (subtype != 0) return null;
            var gate = engine.Entities.Create<CrawfishVileGate>(new { Origin = origin }).Target;
            gate.Place(respawnable: false);
            return gate;
        }, typeof(CrawfishVileGate));
        registry.Register(OriginalGame.X3, 0x3C, (engine, subtype, origin) =>
        {
            if (subtype != 0) return null;
            var receiver = engine.Entities.Create<CrawfishFieldTarget>(new { Origin = origin }).Target;
            receiver.Place(respawnable: false);
            return receiver;
        }, typeof(CrawfishFieldTarget));
        registry.Register(OriginalGame.X3, 0x41, (engine, subtype, origin) =>
        {
            if (subtype != 0) return null;
            var reset = engine.Entities.Create<DopplerWallReset>(new { Origin = origin }).Target;
            reset.Place();
            return reset;
        }, typeof(DopplerWallReset));
        registry.Register(OriginalGame.X3, 0x4B, (engine, subtype, origin) =>
        {
            var crate = engine.Entities.Create<HornetCrate>(new { Origin = origin, Subtype = (byte)subtype }).Target;
            crate.Place();
            return crate;
        }, typeof(HornetCrate));
        registry.Register(OriginalGame.X3, 0x51, (engine, subtype, origin) =>
        {
            if (subtype != 0 || engine.CurrentStage != 10) return null;
            var body = engine.Entities.Create<Rex>(new { Origin = origin }).Target;
            body.Place(respawnable: false);
            return body;
        }, typeof(Rex));
        registry.Register(OriginalGame.X3, 0x5B, (engine, subtype, origin) =>
        {
            if (subtype != 0 || engine.CurrentStage != 11) return null;
            var body = engine.Entities.Create<Mosquitus>(new { Origin = origin }).Target;
            body.Place(respawnable: false);
            return body;
        }, typeof(Mosquitus));
        registry.Register(OriginalGame.X3, 0x62, (engine, subtype, origin) =>
        {
            if (engine.CurrentStage != 0 || subtype != 0) return null;
            var actor = engine.Entities.Create<Mac>(new { Origin = origin, SpawnOnCameraColumn = true }).Target;
            actor.Place(respawnable: false);
            return actor;
        }, typeof(Mac));
        registry.Register(OriginalGame.X3, 0x65, (engine, subtype, origin) =>
        {
            if (subtype != 0 || engine.CurrentStage != 12) return null;
            var machine = engine.Entities.Create<WeaponDispenser>(new { Origin = origin }).Target;
            machine.Place(respawnable: false);
            return machine;
        }, typeof(WeaponDispenser));
    }
}
