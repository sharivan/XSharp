using Moq;
using Moq.Protected;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.Engine.Sound;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (Player, Sprite) SpawnStagRise(int x, int y, int clock = 1, bool geometry = false)
    {
        PrepareEventSpawning();
        var loader = new JsonLevelLoader(PalettePackage("X2", 4));
        if (geometry)
        {
            Mock.Get(engine).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>()).Returns<int>(id => new Mock<Scene>(id).Object);
            loader.ApplyGeometry(engine);
        }
        Set("customLevel", loader);
        PrepareFacingSprite<X2LavaRise>("X2 Stag Vent", "Original", 19);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)4);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long)clock);
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((864, 2416), false);
        engine.Content.RegisterModule(new X2EnemiesModule());
        var player = Target();
        player.Origin = (x, y);
        // Stage $04, zero-based event 21.
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, 0x2E, engine, 0, (800, 2416), out var actor));
        Assert.NotNull(actor);
        if (!actor.Spawning) actor.Spawn();
        actor.NotifySpawn();
        actor.PostSpawn();
        return (player, actor);
    }

    private static void TickStagRise(Entity entity, int count = 1)
    {
        for (int i = 0; i < count; i++)
        {
            entity.PreThink();
            entity.DoFrame();
            entity.PostThink();
        }
    }

    [Fact]
    public void X2StagLavaBodyCoversTheOpaqueShaftButStaysBehindXAndTheRockFaces()
    {
        using var graphics = new StageGraphics(engine);
        var (_, actor) = SpawnStagRise(800, 2288, geometry: true);
        var root = PalettePackage("X2", 4);
        LoadStageGraphics(root, root.DefaultResources);
        TickStagRise(actor, 34);
        var scroll = Assert.IsAssignableFrom<IBackgroundScrollSource>(actor);
        Assert.Same(scroll, BackgroundLayout.FindScroll());
        Assert.True(scroll.BackgroundVisible);

        // Near stage items 31 and 33, BG1's lower layer is an opaque brown field.
        // Translate the BG2 page by the live surface position and sample below its crest.
        actor.Origin = (896, 2312);
        Vector shaft = new Vector(860, 2353) + Consts.WORLD_OFFSET;
        Vector bg = shaft + scroll.BackgroundCameraPosition - engine.Camera.LeftTop.RoundToFloor();
        var low = engine.World.ForegroundLayout.GetMapFrom(shaft);
        var high = engine.World.BackgroundLayout.GetMapFrom(bg);
        var cliff = engine.World.ForegroundLayout.GetMapFrom(shaft + (40, 0));
        Assert.False(low[0, 1].UpLayer);
        Assert.True(cliff[0, 0].UpLayer);
        Assert.True(high[1, 1].UpLayer);
        Assert.NotEqual(0, StageMapPixels(engine.ForegroundTilemap, [low.ID])[28] & 15);
        for (int page = 0; page < 3; page++)
        {
            engine.UpdateX2VolcanoTiles(page, rising: true);
            Assert.All(StageMapPixels(engine.BackgroundTilemap, [high.ID]), pixel => Assert.InRange(pixel, (byte)65, (byte)71));
        }
        Assert.True(scroll.UpperBackgroundOverTerrain);
        Assert.False(scroll.UpperBackgroundOverActors);
    }

    [Fact]
    public void X2StagRiseHidesBg2ForTheCountdownThenPublishesTheMovingAnchor()
    {
        var (player, actor) = SpawnStagRise(656, 2500);
        var source = Assert.IsAssignableFrom<IBackgroundScrollSource>(actor);
        TickStagRise(actor);
        Assert.Equal(new Vector(896, 2704), actor.Origin);
        Assert.True(source.ControlsBackground);
        Assert.False(source.BackgroundVisible);
        Assert.False(source.UpperBackgroundOverTerrain);
        TickStagRise(actor, 32);
        Assert.False(source.BackgroundVisible);
        TickStagRise(actor);
        Assert.True(source.BackgroundVisible);
        var start = new Vector(engine.Camera.Left.Floor() + 1024, engine.Camera.Top.Floor() - 1424);
        Assert.Equal(start, source.BackgroundCameraPosition);
        player.Origin = (799, 2500);
        TickStagRise(actor, 5);
        Assert.Equal(start, source.BackgroundCameraPosition);
        player.Origin = (800, 2500);
        TickStagRise(actor);
        Assert.Equal(new Vector(896, 2704), actor.Origin);
        TickStagRise(actor);
        Assert.Equal(2704 - FixedSingle.FromSubpixels(1), actor.Origin.Y);
        Assert.Equal(start + (0, 1), source.BackgroundCameraPosition);
        // The separation override is applied after integration and after the cap.
        TickStagRise(actor);
        Assert.Equal(2704 - FixedSingle.FromSubpixels(386), actor.Origin.Y);
    }

    [Theory]
    [InlineData(2511, 386)]
    [InlineData(2512, 3)]
    public void X2StagRiseChecksTheUnsignedGapAfterTheFirstStep(int y, int total)
    {
        var (_, actor) = SpawnStagRise(800, y);
        TickStagRise(actor, 37);
        Assert.Equal(2704 - FixedSingle.FromSubpixels(total), actor.Origin.Y);
    }

    [Fact]
    public void X2StagRiseSoundsOnTheGlobalClockAndHoldsAtTheTop()
    {
        var (_, actor) = SpawnStagRise(800, 1200, 64);
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        TickStagRise(actor, 36);
        Assert.Equal(0x71, Assert.Single(cues).Command);
        Assert.Equal("Song-16", cues[0].Context);
        Assert.True(Assert.IsAssignableFrom<ICameraShakeSource>(actor).CameraShakeActive);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, 65L);
        TickStagRise(actor, 720);
        Assert.Equal(1632, actor.Origin.Y.Floor());
        Assert.Single(cues);
        var held = actor.Origin;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, 96L);
        TickStagRise(actor);
        Assert.Equal(2, cues.Count);
        Assert.Equal(held, actor.Origin);
    }

    [Theory]
    [InlineData(655, 0)]
    [InlineData(1168, 35)]
    public void X2StagRiseHasDifferentExitVisitsButHidesForTwentyOneDecrements(int exit, int prelude)
    {
        var (player, actor) = SpawnStagRise(800, 2400);
        var source = Assert.IsAssignableFrom<IBackgroundScrollSource>(actor);
        TickStagRise(actor, prelude);
        player.Origin = (exit, 2400);
        if (prelude > 0)
        {
            TickStagRise(actor);
            Assert.True(source.BackgroundVisible);
        }
        TickStagRise(actor);
        Assert.False(source.BackgroundVisible);
        TickStagRise(actor, 20);
        Assert.False(source.BackgroundVisible);
        Assert.False(actor.MarkedToRemove);
        TickStagRise(actor);
        Assert.False(source.ControlsBackground);
        Assert.True(source.BackgroundVisible);
        Assert.True(actor.MarkedToRemove);
    }

    [Fact]
    public void X2StagRiseRejectsOtherGamesPlacementsAndChildOnlySelectors()
    {
        engine.Content.RegisterModule(new X2EnemiesModule());
        Assert.False(engine.Content.TryCreate(OriginalGame.X1, 0x2E, engine, 0, (800, 2416), out _));
        Assert.False(engine.Content.TryCreate(OriginalGame.X2, 0x2E, engine, 1, (800, 2416), out _));
        Assert.False(engine.Content.TryCreate(OriginalGame.X2, 0x31, engine, 0, (800, 2416), out _));
        engine.Content.TryCreate(OriginalGame.X2, 0x2E, engine, 0, (800, 2416), out var wrongStage);
        Assert.Null(wrongStage);
    }

    [Fact]
    public void X2StagRiseAllocatesOneTransferChildAndOneMoverWithASeparateLifecycle()
    {
        var (player, actor) = SpawnStagRise(800, 1200, geometry: true);
        var layout = engine.World.BackgroundLayout;
        var neighbor = layout.GetMapFrom((1904, 1280));
        void CheckRow(int y, params int[] ids)
        {
            for (int i = 0; i < ids.Length; i++)
                Assert.Same(engine.ResolveLevelMap("BackgroundTilemap", ids[i], true),
                    layout.GetMapFrom((1920 + i * 16, y)));
            Assert.Same(neighbor, layout.GetMapFrom((1904, 1280)));
        }
        TickStagRise(actor);
        var receiver = Assert.Single(engine.Entities.OfType<Sprite>().Where(e => e != player && e != actor));
        receiver.NotifySpawn();
        receiver.PostSpawn();
        TickStagRise(receiver);
        Assert.False(receiver.Visible);
        var clock = Assert.IsType<X2LavaTiles>(receiver);
        Assert.Equal((0, 7), (clock.Page, clock.Remaining));
        TickStagRise(receiver, 7);
        Assert.Equal((1, 8), (clock.Page, clock.Remaining));
        TickStagRise(actor, 760);
        var vent = Assert.Single(engine.Entities.OfType<Sprite>().Where(e => e != player && e != actor && e != receiver));
        vent.NotifySpawn();
        vent.PostSpawn();
        TickStagRise(vent);
        Assert.Equal(new Vector(920, 1648), vent.Origin);
        TickStagRise(vent, 20);
        Assert.Equal(1648, vent.Origin.Y.Floor());
        TickStagRise(vent, 8);
        Assert.Equal(1640, vent.Origin.Y.Floor());
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        TickStagRise(vent);
        Assert.Equal(0x72, Assert.Single(cues).Command);
        Assert.Equal("Song-16", cues[0].Context);
        Assert.Equal(1640, vent.Origin.Y.Floor());
        CheckRow(1280, 16, 17, 18);
        TickStagRise(receiver);
        Assert.Equal((0, 1), (clock.Page, clock.Remaining));
        TickStagRise(receiver);
        Assert.Equal((1, 2), (clock.Page, clock.Remaining));
        TickStagRise(vent, 33);
        Assert.Equal(1376, vent.Origin.Y.Floor());
        CheckRow(1024, 13, 14, 15);
        CheckRow(1040, 7, 8, 9);
        CheckRow(1056, 10, 11, 12);
        TickStagRise(vent, 180);
        Assert.Equal(1376, vent.Origin.Y.Floor());
        TickStagRise(receiver);
        Assert.Equal((0, 7), (clock.Page, clock.Remaining));
        TickStagRise(vent, 66);
        Assert.Equal(1640, vent.Origin.Y.Floor());
        TickStagRise(vent);
        Assert.Equal(1640, vent.Origin.Y.Floor());
        CheckRow(1024, 0, 0, 0);
        CheckRow(1280, 21, 19, 20);
        TickStagRise(vent, 468);
        Assert.Equal(1640, vent.Origin.Y.Floor());
        Assert.Equal(2, cues.Count);
        player.Origin = (1168, 1200);
        TickStagRise(actor);
        foreach (var part in new[] { receiver, vent })
        {
            TickStagRise(part);
            Assert.False(part.MarkedToRemove);
            TickStagRise(part);
            Assert.True(part.MarkedToRemove);
        }
    }

    [Theory]
    [InlineData(2702, false, 32, 2702)]
    [InlineData(2703, false, 24, 2702)]
    [InlineData(2703, true, 32, 2702)]
    [InlineData(2959, true, 32, 2958)]
    [InlineData(2960, true, 0, 2959)]
    public void X2StagRiseAdjustsIntegerYBeforeTheDamageGate(int y, bool immune, int health, int finalY)
    {
        var (player, actor) = SpawnStagRise(800, y);
        var channel = new Mock<SoundChannel>((object)0f);
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(Mock.Of<ISoundStream>());
        Set("soundChannels", Enumerable.Repeat(channel.Object, 8).ToList());
        Set("precachedSounds", new List<PrecachedSound> { new("X Hurt", "fixture") });
        Set("precachedSoundsByName", new Dictionary<string, int> { ["X Hurt"] = 0 });
        player.Origin += (0, FixedSingle.FromSubpixels(197));
        player.Invincible = immune;
        TickStagRise(actor, 36);
        Assert.Equal(finalY + FixedSingle.FromSubpixels(197), player.Origin.Y);
        Assert.Equal(health, player.Health.Floor());
        Assert.Equal(y == finalY ? Direction.NONE : Direction.DOWN,
            Assert.IsAssignableFrom<IPlayerSolidContactSource>(actor).GetPlayerSolidContact(player).BlockingSides);
    }

    [Theory]
    [InlineData(7, false)]
    [InlineData(8, true)]
    [InlineData(8, false)]
    public void X2StagRiseReservesTheSmallEffectBeforeItsThreeDraws(int tick, bool full)
    {
        var (_, actor) = SpawnStagRise(800, 1200, tick);
        engine.UseOriginalObjectSlots = true;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < (full ? 40 : 2); i++)
            Assert.True(pool.TryAllocate(2000 + i, out _));
        TickStagRise(actor, 35);
        engine.RNG.UpdateSeed(0x1A76);
        var expected = new RNG(0x1A76);
        TickStagRise(actor);
        var effects = engine.Entities.OfType<Sprite>().Where(e => e.UpdateAfterCamera && e != actor && e != engine.Player);
        if (full || tick != 8) Assert.Empty(effects);
        else
        {
            var effect = Assert.Single(effects);
            expected.NextValue();
            var facing = (expected.NextValue() & 64) != 0 ? Direction.RIGHT : Direction.LEFT;
            Assert.Equal(new Vector(832 + (expected.NextValue() & 127), 2711), effect.Origin);
            effect.NotifySpawn();
            effect.PostSpawn();
            Assert.Equal(facing, effect.Direction);
            Assert.Equal(202, effect.ControllerPriority);
        }
        Assert.Equal(expected.Value, engine.RNG.Value);
    }

    [Fact]
    public void X2StagRiseEmitterSkipsOddTicksAndUsesThreeDrawsAtProjectileSetup()
    {
        var (player, actor) = SpawnStagRise(800, 1200);
        TickStagRise(actor, 760);
        var child = engine.Entities.OfType<Sprite>().Where(e => e != actor && e != player).ToArray();
        Assert.Equal(2, child.Length);
        foreach (var part in child)
        {
            part.NotifySpawn();
            part.PostSpawn();
            TickStagRise(part);
        }
        var vent = Assert.Single(child.Where(e => e.Origin.X == 920));
        TickStagRise(vent, 30);
        Assert.Equal(1632, vent.Origin.Y.Floor());
        Assert.Empty(engine.Entities.OfType<INativeProjectileContact>());
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, 2L);
        engine.RNG.UpdateSeed(0x1A76);
        var expected = new RNG(0x1A76);
        TickStagRise(vent);
        var projectile = Assert.Single(engine.Entities.OfType<INativeProjectileContact>());
        Assert.Equal(15, projectile.NativeProjectileId);
        var shot = Assert.IsAssignableFrom<Sprite>(projectile);
        Assert.Equal(new Vector(920, 1624), shot.Origin);
        Assert.Equal(expected.Value, engine.RNG.Value);
        shot.NotifySpawn();
        shot.PostSpawn();
        TickStagRise(shot);
        int[] speeds = [-512, -256, 128, 256, -640, -384, 256, 256];
        var vx = FixedSingle.FromSubpixels(speeds[expected.NextValue() >> 1 & 7]);
        expected.NextValue();
        expected.NextValue();
        Assert.Equal(expected.Value, engine.RNG.Value);
        Assert.Equal(new Vector(vx, -1), shot.Velocity);
        TickStagRise(shot);
        Assert.Equal(new Vector(920 + vx, 1623.25), shot.Origin);
        Assert.False(shot.Visible);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, 32L);
        TickStagRise(shot);
        var chip = Assert.Single(engine.Entities.OfType<X2EnemyDebris>());
        int selector = 0x60 + (expected.NextValue() & 3);
        Assert.Equal(selector, chip.FragmentSubtype);
        Assert.Equal(expected.Value, engine.RNG.Value);
        chip.NotifySpawn();
        chip.PostSpawn();
        int[] horizontal = [-512, -256, 128, 384, -640, -384, 256, 512];
        int[] upward = [768, 1024, 1408, 640, 896, 1152, 1280, 512];
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(horizontal[expected.NextValue() >> 1 & 7]),
            FixedSingle.FromSubpixels(-upward[expected.NextValue() >> 1 & 7])), chip.Velocity);
        Assert.Equal(expected.Value, engine.RNG.Value);
        Assert.Equal(selector switch { 0x60 or 0x61 => 6, 0x62 => 7, _ => 8 }, chip.OriginalState.AnimationFrame);
    }
}
