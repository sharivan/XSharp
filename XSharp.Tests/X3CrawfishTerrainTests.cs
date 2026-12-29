using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Enemies.X3;
using Xunit;

namespace XSharp.Tests;

public sealed class X3CrawfishTerrainTests
{
    [Theory]
    [InlineData(0x3B)]
    [InlineData(0x3C)]
    public void TheCrawfishGateAndFieldTargetOccupySeparateEnemyRecords(ushort id)
    {
        var registry = new EnemyContentRegistry();
        registry.RegisterModule(new X3EnemiesModule());
        var type = registry.GetDefaultActorType(OriginalGame.X3, id);
        Assert.NotNull(type);
        Assert.True(typeof(Enemy).IsAssignableFrom(type));
    }
}

public partial class CommonEnemyIntegrationTests
{
    private T PlaceCrawfishEvent<T>(ushort id, Vector origin) where T : CrawfishTerrain
    {
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(T).AssemblyQualifiedName!] =
            new(typeof(T)) { Called = true };
        var registry = new EnemyContentRegistry();
        registry.RegisterModule(new X3EnemiesModule());
        Assert.True(registry.TryCreate(OriginalGame.X3, id, engine, 0, origin, out var actor));
        var body = Assert.IsType<T>(actor);
        Assert.False(body.Respawnable);
        body.Spawn();
        body.NotifySpawn();
        body.PostSpawn();
        return body;
    }

    private static void VisitCrawfishEvent(CrawfishTerrain body)
    {
        body.PreThink();
        body.DoFrame();
        body.PostThink();
        Assert.False(body.Visible);
    }

    [Theory]
    [InlineData(StageVariant.Original, 0x97)]
    [InlineData(StageVariant.VileAccessible, 0x96)]
    public void X3CrawfishGateUsesTheRouteOnItsFirstVisitAndReleasesOnTheSecond(StageVariant variant, int map)
    {
        EncounterTerrain(PalettePackage("X3", 6), new Box(3120, 1680, 144, 112));
        void Select(StageVariant value) =>
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelDefinition))!.SetValue(engine,
                LevelDefinition.FromFile("crawfish.xlevel", value));
        void CheckCells(int expected)
        {
            for (int i = 0; i < 4; i++)
                Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", expected),
                    engine.World.ForegroundLayout.GetMapFrom(new Vector(3176 + 16 * i, 1736) + Consts.WORLD_OFFSET));
        }

        Select(variant);
        CheckCells(0x96);
        var gate = PlaceCrawfishEvent<CrawfishVileGate>(0x3B, (2944, 1648));
        VisitCrawfishEvent(gate);
        Assert.False(gate.MarkedToRemove);
        CheckCells(map);
        Select(variant == StageVariant.Original ? StageVariant.VileAccessible : StageVariant.Original);
        VisitCrawfishEvent(gate);
        Assert.True(gate.MarkedToRemove);
        CheckCells(map);
    }

    [Fact]
    public void X3CrawfishFieldTargetRequiresAVisibleReceiverAndTheActiveField()
    {
        Floor();
        var body = PlaceCrawfishEvent<CrawfishFieldTarget>(0x3C, (100, 96));
        VisitCrawfishEvent(body);
        body.Origin = (352, 96);
        new GansekiMineAttack(OriginalGame.X3, 0x12) { Alive = true }.Hurt(body, 1);
        Assert.Equal((FixedSingle)5, body.Health);
        body.Origin = (100, 96);
        for (byte column = 0; column < 38; column++)
        {
            if (column == 0x12) continue;
            var hit = new GansekiMineAttack(OriginalGame.X3, column) { Alive = true };
            hit.Hurt(body, 3);
            Assert.Equal(column is not (8 or 12 or 17 or 21 or 30), hit.Reflected);
            Assert.Equal((FixedSingle)5, body.Health);
        }
        new GansekiMineAttack(OriginalGame.X2, 0x12) { Alive = true }.Hurt(body, 1);
        Assert.Equal((FixedSingle)5, body.Health);
        for (int i = 0; i < 2; i++)
            new GansekiMineAttack(OriginalGame.X3, 0x12) { Alive = true }.Hurt(body, 8);
        Assert.Equal((FixedSingle)4, body.Health);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3CrawfishFieldTargetKeepsItsBlastScheduleOffCameraAndClearsSixCells(bool full)
    {
        EncounterTerrain(PalettePackage("X3", 6), new Box(784, 864, 144, 176));
        engine.Camera.SetOrigin((856, 948), false);
        PrepareFacingSprite<X3SmallExplosionEffect>("Explosion", "Explosion", 22);
        var body = PlaceCrawfishEvent<CrawfishFieldTarget>(0x3C, (856, 948));
        VisitCrawfishEvent(body);
        new GansekiMineAttack(OriginalGame.X3, 0x12) { Alive = true }.Hurt(body, 1);
        Assert.Equal((FixedSingle)4, body.Health);
        engine.Camera.SetOrigin((128, 128), false);
        if (full)
        {
            EnableX3ProjectileSlots();
            var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
            for (int i = 0; i < 40; i++) Assert.True(pool.TryAllocate(6000 + i, out _));
        }
        int cues = 0;
        engine.NativeSoundRequested += cue =>
        {
            Assert.Equal(OriginalGame.X3, cue.Game);
            Assert.Equal(0x23, cue.Command);
            cues++;
        };

        for (int i = 1; i <= 180; i++)
        {
            VisitCrawfishEvent(body);
            Assert.False(body.MarkedToRemove);
            int expected = System.Math.Min(11, (i + 12) / 16) * 6;
            Assert.Equal(expected, cues);
            Assert.Equal(full ? 0 : expected, engine.Entities.OfType<X3SmallExplosionEffect>().Count());
        }
        if (!full)
            Assert.Equal([new Vector(840, 956), new(856, 956), new(872, 956), new(840, 933), new(856, 933), new(872, 933)],
                engine.Entities.OfType<X3SmallExplosionEffect>().Take(6).Select(effect => effect.Origin));

        for (int i = 0; i < 6; i++)
            Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", 0), engine.World.ForegroundLayout.GetMapFrom(
                new Vector(840 + 16 * (i % 3), 940 + 16 * (i / 3)) + Consts.WORLD_OFFSET));
        VisitCrawfishEvent(body);
        Assert.True(body.MarkedToRemove);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3CrawfishReceiverWaitsForTheLiveTriadFieldInTheWeaponPass(bool slotted)
    {
        Floor();
        Target();
        var body = PlaceCrawfishEvent<CrawfishFieldTarget>(0x3C, (100, 96));
        VisitCrawfishEvent(body);
        var field = TriadAt(body, 0x12);
        field.Alive = true;
        if (slotted)
        {
            EnableX3ProjectileSlots();
            Assert.True(engine.X3WeaponPool().Pool.TryAllocateAt(field.Index, 0, out _));
        }
        field.Damage = 0;
        VisitCrawfishEvent(body);
        Assert.Equal((FixedSingle)5, body.Health);
        field.Damage = 7;
        field.Origin += (48, 0);
        VisitCrawfishEvent(body);
        Assert.Equal((FixedSingle)5, body.Health);
        field.Origin -= (48, 0);
        VisitCrawfishEvent(body);
        Assert.Equal((FixedSingle)4, body.Health);
        VisitCrawfishEvent(body);
        Assert.Equal((FixedSingle)4, body.Health);
    }
}
