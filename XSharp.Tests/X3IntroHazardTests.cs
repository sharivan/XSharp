using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Enemies.X3;
using Xunit;

namespace XSharp.Tests;

public sealed class X3IntroHazardTests
{
    [Theory]
    [InlineData(0x20)]
    [InlineData(0x21)]
    public void IntroTerrainEventsHaveDedicatedEnemySlots(ushort selector)
    {
        var registry = new EnemyContentRegistry();
        registry.RegisterModule(new X3EnemiesModule());
        var type = registry.GetDefaultActorType(OriginalGame.X3, selector);
        Assert.NotNull(type);
        Assert.True(typeof(Enemy).IsAssignableFrom(type));
    }

    [Theory]
    [InlineData(nameof(FallingCeiling), 16, 64, 16)]
    [InlineData(nameof(MineImpactWall), 24, 62, 56)]
    public void X3IntroHazardsHaveOneWholePoseAndFourFragments(string name, int count, int width, int height)
    {
        using var bank = typeof(FallingCeiling).Assembly.GetManifestResourceStream($"Objects/X3/{name}.bin");
        Assert.NotNull(bank);
        using var reader = new BinaryReader(bank);
        var colors = NativeObjectArt.ReadColors(reader);
        var tiles = reader.ReadBytes(32 * count);
        if (name == nameof(MineImpactWall))
            Assert.All(tiles[(15 * 32)..(16 * 32)], b => Assert.Equal(0, b));
        var frames = NativeObjectArt.ReadGroup(reader, "Original", 5, tiles, colors, 64, 64).Frames;
        Assert.Equal((width, height), (frames[0].Width, frames[0].Height));
        Assert.All(frames, frame => Assert.Contains(frame.Pixels, color => color != 0));
        Assert.Equal(bank.Length, bank.Position);
    }
}

public partial class CommonEnemyIntegrationTests
{
    private T PlaceIntroHazard<T>(ushort id, Vector origin, ushort subtype = 0) where T : IntroTerrainHazard
    {
        PrepareFacingSprite<T>(typeof(T).Name, "Original", 5);
        var palettes = Get<Dictionary<string, int>>("precachedPalettesByName");
        palettes[typeof(T).Name] = palettes["SmokePalette"] = 0;
        PrepareFacingSprite<CeilingSmoke>("Smoke", "Smoke", 24);
        foreach (var t in new[] { typeof(X3MovieShake), typeof(IntroTerrainFragment), typeof(ScriptedCeilingFragment) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[t.AssemblyQualifiedName!] = new(t) { Called = true };

        var registry = new EnemyContentRegistry();
        registry.RegisterModule(new X3EnemiesModule());
        Assert.True(registry.TryCreate(OriginalGame.X3, id, engine, subtype, origin, out var actor));
        var hazard = Assert.IsType<T>(actor);
        Assert.False(hazard.Respawnable);
        hazard.Spawn();
        hazard.NotifySpawn();
        hazard.PostSpawn();
        return hazard;
    }

    private static void VisitIntroHazard(Sprite sprite, int count = 1)
    {
        while (count-- > 0)
        {
            sprite.PreThink();
            sprite.DoFrame();
            sprite.PostThink();
        }
    }

    [Fact]
    public void X3IntroCeilingWaitsAt72ShakesPatchesAndFallsUntilTheCenterSampleHits()
    {
        EncounterTerrain(PalettePackage("X3", 0), new Box(4656, 1504, 144, 272));
        engine.Camera.SetOrigin((4720, 1616), false);
        var player = Target();
        player.Origin = (4648.75, 1642);
        var body = PlaceIntroHazard<FallingCeiling>(0x20, (4720, 1542));
        VisitIntroHazard(body, 2);
        Assert.Empty(engine.Entities.OfType<CeilingSmoke>());
        player.Origin += (1, 0);
        VisitIntroHazard(body);
        Assert.False(body.Visible);
        CompleteSpawns();
        var clouds = engine.Entities.OfType<CeilingSmoke>().ToArray();
        Assert.Equal([4752, 4688], clouds.Select(c => c.Origin.X.Floor()));
        foreach (var cloud in clouds)
        {
            Assert.Equal((FixedSingle)1554.125, cloud.Origin.Y);
            Assert.Equal((byte?)2, cloud.ReleasedQueue);
            Assert.Equal((byte?)2, cloud.OriginalObjectPalette);
        }

        for (int i = 1; i < 16; i++)
        {
            VisitIntroHazard(body);
            Assert.True(body.Visible);
            Assert.Equal(1542 ^ (i % 2 * 7), body.Origin.Y.Floor());
        }
        VisitIntroHazard(body);
        Assert.False(body.Visible);
        Assert.Equal(new Vector(4720, 1542), body.Origin);
        for (int i = 0; i < 6; i++)
            Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", i == 0 ? 0x35C : i == 5 ? 0x35D : 0),
                engine.World.ForegroundLayout.GetMapFrom(new Vector(4680 + 16 * i, 1542) + Consts.WORLD_OFFSET));

        int emitted = 2;
        for (int step = 1; step <= 37; step++)
        {
            VisitIntroHazard(body);
            if (step is 5 or 6 or 13 or 14 or 21) emitted += 2;
            Assert.Equal(emitted, engine.Entities.OfType<CeilingSmoke>().Count());
            Assert.Equal(FixedSingle.FromSubpixels(64 * step), body.Velocity.Y);
            Assert.Equal(1542 + FixedSingle.FromSubpixels(32 * step * (step + 1)), body.Origin.Y);
        }
        VisitIntroHazard(body);
        Assert.Equal((FixedSingle)1717.75, body.Origin.Y);
        Assert.Single(engine.Entities.OfType<X3MovieShake>());
        Assert.False(body.MarkedToRemove);
        VisitIntroHazard(body);
        Assert.True(body.MarkedToRemove);
        CompleteSpawns();
        var parts = engine.Entities.OfType<IntroTerrainFragment>().ToArray();
        Assert.Equal([1, 2, 3, 4], parts.Select(p => p.CurrentAnimation.CurrentFrame));
        Assert.All(parts, p => Assert.Equal((byte?)6, p.ReleasedQueue));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3IntroCeilingDelayUsesTheGameplayCounterAndRandomizesOnlyAllocatedSmoke(bool full)
    {
        Floor();
        var player = Target();
        player.AlignX3LogicClock(1);
        var section = PlaceIntroHazard<FallingCeiling>(0x20, (160, 96), 1);
        Assert.False(section.CheckTouchingEntities);
        EnableX3ProjectileSlots();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        if (full)
            for (int i = 0; i < 40; i++) Assert.True(pool.TryAllocate(2000 + i, out _));
        engine.RNG.UpdateSeed(0x0D37);
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        VisitIntroHazard(section);
        for (int i = 0; i < 60; i++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long)i);
            VisitIntroHazard(section);
            Assert.False(section.Visible);
            Assert.Equal(full ? 0 : 2 * System.Math.Min(29, (i + 1) / 2), draws);
        }
        Assert.Equal((byte?)4, section.ReleasedQueue);
        if (!full)
        {
            CompleteSpawns();
            var cloud = engine.Entities.OfType<CeilingSmoke>().First();
            Assert.Equal(new Vector(158, 100), cloud.Origin);
            Assert.Equal(Vector.NULL_VECTOR, cloud.Velocity);
            for (int i = 1; i <= 24; i++)
            {
                typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, 59L + i);
                VisitIntroHazard(cloud);
                Assert.Equal(i == 24, cloud.MarkedToRemove);
            }
        }
        VisitIntroHazard(section, 29);
        Assert.True(section.Visible);
        VisitIntroHazard(section);
        Assert.Equal(new Vector(160, 96), section.Origin);
        Assert.False(section.Visible);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3IntroPanelLatchesOneMinePulseAndPatchesAllCellsEvenWhenTheEffectPoolIsFull(bool full)
    {
        EncounterTerrain(PalettePackage("X3", 0), new Box(5680, 624, 144, 160));
        engine.Camera.SetOrigin((5744, 720), false);
        var wall = PlaceIntroHazard<MineImpactWall>(0x21, (5760, 720));
        VisitIntroHazard(wall, 2);
        Assert.False(wall.Visible);
        var mine = PlaceGansekiMine(1);
        EnableX3ProjectileSlots();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        if (full)
            for (int i = 0; i < 40; i++) Assert.True(pool.TryAllocate(9000 + i, out _));
        engine.World.ForegroundLayout.AddMap((5632, 704), CollisionData.SOLID);
        mine.Origin = (5613, 708);
        StepGansekiMine(mine);
        Assert.True(mine.Velocity.X < 0);
        VisitIntroHazard(wall);
        Assert.Equal((byte?)8, wall.ReleasedQueue);
        Assert.False(wall.Visible);
        StepGansekiMine(mine);
        for (int i = 0; i < 32; i++)
        {
            VisitIntroHazard(wall);
            Assert.True(wall.Visible);
            Assert.False(wall.MarkedToRemove);
        }
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        VisitIntroHazard(wall);
        Assert.True(wall.MarkedToRemove);
        Assert.Equal(4, draws);
        Assert.Equal(full ? 0 : 4, engine.Entities.OfType<IntroTerrainFragment>().Count());
        int[] cells = [
            0x35E, 0x35F, 0x50, 0, 0x4F, 0x2C, 0x360, 0, 0, 0, 0, 0x364,
            0x361, 0, 0, 0, 0, 0x365, 0x2B, 0x3A, 0, 0x93, 0x362, 0x363];
        for (int i = 0; i < cells.Length; i++)
            Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", cells[i]),
                engine.World.ForegroundLayout.GetMapFrom(new Vector(5720 + 16 * (i % 6), 696 + 16 * (i / 6)) + Consts.WORLD_OFFSET));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3IntroPanelCanMissAnExpiredOrResetPulse(bool newPanel)
    {
        Floor();
        var panel = PlaceIntroHazard<MineImpactWall>(0x21, (140, 100));
        VisitIntroHazard(panel);
        var mine = PlaceGansekiMine(1);
        engine.World.ForegroundLayout.AddMap((128, 96), CollisionData.SOLID);
        mine.Origin = (109, 100);
        StepGansekiMine(mine);
        Assert.True(mine.Velocity.X < 0);
        if (newPanel)
            VisitIntroHazard(PlaceIntroHazard<MineImpactWall>(0x21, (140, 212)));
        else
            StepGansekiMine(mine);
        VisitIntroHazard(panel, 34);
        Assert.Equal((byte?)12, panel.ReleasedQueue);
        Assert.False(panel.Visible || panel.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<IntroTerrainFragment>());
    }
}
