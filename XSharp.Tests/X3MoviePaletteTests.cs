using System.Text.Json;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private PaletteAnimation CatfishPalette(int selector, int x = 384)
    {
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(PaletteAnimation).AssemblyQualifiedName!] =
            new(typeof(PaletteAnimation)) { Called = true };
        var actor = engine.Entities.Create<PaletteAnimation>(new
        {
            Origin = new Vector(x, 2688),
            Program = $"animations/palette-{selector:X2}.json",
            RequireLivingPlayer = false
        }).Target;
        int[] durations = selector == 0x35 ? [4, 4, 4] : [4, 4, 4, 63];
        int count = selector == 0x35 ? 3 : 16;
        actor.Prepare(new PaletteAnimationData
        {
            FirstColor = selector == 0x35 ? 44 : 112,
            Frames = durations.Select((d, i) => new PaletteAnimationFrame
            {
                Duration = d, Colors = Enumerable.Repeat((ushort)(i + 1), count).ToArray()
            }).ToArray()
        });
        actor.Place();
        return actor;
    }

    [Theory]
    [InlineData(true, 0x35, 128, 200, true)]
    [InlineData(null, 0x35, 128, 200, true)]
    [InlineData(true, 0x35, 128, 199, true)]
    [InlineData(false, 0x35, 128, 200, false)]
    [InlineData(true, 0x36, 128, 200, false)]
    [InlineData(true, 0x35, 129, 200, false)]
    [InlineData(true, null, 128, 200, false)]
    public void X3CameraPaletteDefersOnlyTheMatchingNativePlacement(
        bool? native, int? selector, int eventX, int playerX, bool defer)
    {
        PrepareEventSpawning();
        foreach (var type in new[] { typeof(PaletteAnimation), typeof(X3CameraBoundsController) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
                new(type) { Called = true };
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X3";
        if (native.HasValue) fixture["level.json"]["nativeControllers"] = native.Value;
        if (selector.HasValue)
            fixture["events/native.json"] = JsonSerializer.SerializeToNode(new[]
            {
                new { type = 1, id = 0x33, subtype = selector.Value, x = eventX, y = 100 }
            })!;
        const string program = "animations/palette-35.json";
        fixture[program] = JsonSerializer.SerializeToNode(new PaletteAnimationData
        {
            FirstColor = 44, Frames = [new() { Duration = 4, Colors = [1] }, new() { Duration = 4, Colors = [2] }]
        })!;
        fixture["entities/entities.json"].AsArray().Add(JsonSerializer.SerializeToNode(new
        {
            ClassName = "env_palette_animation",
            Properties = new
            {
                origin = new { x = 128, y = 100 }, Program = program, SpawnOnNear = true, SpawnOnCameraColumn = true,
                ActivationBounds = new { origin = new { x = 200, y = 80 }, mins = new { x = 0, y = 0 }, maxs = new { x = 32, y = 64 } }
            }
        }));
        using var archive = LevelPackageTests.Archive(fixture);
        var package = LevelPackage.Read(archive);
        Set("customLevel", new JsonLevelLoader(package));
        foreach (var action in LevelEntityLoader.Prepare(package)) action(engine);
        var player = Target();
        player.Origin = (playerX, 100);
        var palette = new AnimationPalette();
        engine.ForegroundPalette = engine.BackgroundPalette = palette;
        var actor = Assert.Single(engine.Entities.OfType<PaletteAnimation>());
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        Assert.True(actor.Spawning);
        FinishSpawn(actor);
        // $00:9C51 runs effects before the $00:9C54 column scan. On its first
        // dispatch $02:FE77 sets state 2 and returns, even outside the rectangle.
        if (defer)
        {
            TickPalette(actor);
            Assert.Equal(0, actor.Remaining);
            Assert.Equal(0, palette.GetColor(44).R);
            player.Origin = (200, 100);
        }
        TickPalette(actor);
        Assert.Equal((0, 4), (actor.AnimationFrame, actor.Remaining));
        Assert.Equal(8, palette.GetColor(44).R);
        for (int i = 0; i < 4; i++) TickPalette(actor);
        Assert.Equal((1, 4), (actor.AnimationFrame, actor.Remaining));
        Assert.Equal(16, palette.GetColor(44).R);
    }

    [Fact]
    public void X3MoviePaletteDefersFirstGateAndIgnoresStaleRecordBytes()
    {
        PrepareTerrainGroup(false, 0);
        var pending = CatfishPalette(0x35);
        var other = CatfishPalette(0x36);
        byte[] ram = new byte[8192];
        Convert.FromHexString("8101000000D000003100330402FA810000220050BDCE5F80B000000000000000").CopyTo(ram, 0x1818);
        Convert.FromHexString("8100000000800100800A333507FA005800000003668400000300000000000000").CopyTo(ram, 0x1838);
        if (Environment.GetEnvironmentVariable("XSHARP_TEST_X3_MOVIES") is { Length: > 0 } folder)
            ram = Bk2MovieFile.Read(Path.Combine(folder, "Frost Shield.bk2")).BizHawk!.LowRam.ToArray();

        engine.RestoreX3SmallEffects(ram);
        Assert.False(other.Alive);
        Assert.True(pending.Alive);
        Assert.Equal(-1, pending.Remaining);
        TickPalette(pending);
        Assert.Equal(0, pending.Remaining);
        TickPalette(pending);
        Assert.Equal((0, 4), (pending.AnimationFrame, pending.Remaining));
        Assert.Empty(engine.Entities.OfType<SnesObjectPoolController>());
    }

    [Fact]
    public void X3MoviePaletteKeepsItsProgramWhileTheMenuBorrowsTheRecord()
    {
        PrepareTerrainGroup(true, 0);
        var actor = CatfishPalette(0x36);
        engine.ForegroundPalette = engine.BackgroundPalette = new AnimationPalette();
        actor.Spawn();
        FinishSpawn(actor);
        var initial = actor.Origin;
        actor.RestoreClock(1, 3, false);
        actor.HoldX3PauseRecord(2, (208.5, 49.25));
        TickPalette(actor);
        Assert.Equal((1, 3), (actor.AnimationFrame, actor.Remaining));
        Assert.Equal("animations/palette-36.json", actor.Program);
        Assert.Equal((byte?)2, actor.X3PauseSelector);
        Assert.Equal(new Vector(208.5, 49.25), actor.Origin);
        actor.HoldX3PauseRecord(3, (209.5, 50.25));
        actor.ReleaseX3PauseRecord();
        Assert.Null(actor.X3PauseSelector);
        Assert.Equal(initial, actor.Origin);
        TickPalette(actor);
        Assert.Equal((1, 2), (actor.AnimationFrame, actor.Remaining));
    }

    [Theory]
    [InlineData(0x14, 0x9B)]
    [InlineData(0x13, 64)]
    [InlineData(0x0F, 0)]
    [InlineData(0x18, 0)]
    public void X3MoviePaletteRejectsInvalidInstructionOrRange(int field, byte value)
    {
        PrepareTerrainGroup(true, 0);
        var actor = CatfishPalette(0x36);
        var ram = new byte[8192];
        Convert.FromHexString("8104000000800100800A333602FA00E000000019A08400001000000000000000").CopyTo(ram, 0x1818);
        ram[0x1818 + field] = value;
        engine.RestoreX3SmallEffects(ram);
        Assert.False(actor.Alive || actor.Spawning);
        Assert.True(SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool.IsVacant(0));
    }

    [Theory]
    [InlineData("Catfish Stage (climbing to body armor)", 1, 2, 0, 4)]
    [InlineData("Catfish Stage (heart tank)", 3, 25, 2, 1)]
    [InlineData("Catfish Stage (neons to heart tank)", 3, 5, 2, 2)]
    [InlineData("Tornado Fang", 3, 10, 2, 4)]
    public void X3MoviePaletteResumesBothClocksBeforeInput(string movie, int first, int ticks, int second, int delay)
    {
        PrepareTerrainGroup(true, 0);
        var palette = new AnimationPalette();
        engine.ForegroundPalette = engine.BackgroundPalette = palette;
        var other = CatfishPalette(0x35, 385);
        var a = CatfishPalette(0x36);
        var b = CatfishPalette(0x35);
        byte[] ram = new byte[8192];
        Convert.FromHexString("8104000000800100800A333602FA00E000000019A08400001000000000000000").CopyTo(ram, 0x1818);
        Convert.FromHexString("8104000000800100800A333507FA0058000000016C8400000300000000000000").CopyTo(ram, 0x1838);
        ram[0x182B] = (byte)ticks;
        if (first == 1) ram[0x182C] = 0x9A;
        ram[0x184B] = (byte)delay;
        if (second == 0) ram[0x184C] = 0x66;
        if (Environment.GetEnvironmentVariable("XSHARP_TEST_X3_MOVIES") is { Length: > 0 } folder)
        {
            var start = Bk2MovieFile.Read(Path.Combine(folder, movie + ".bk2")).BizHawk!;
            Assert.True(start.PlayerInitialized);
            Assert.Equal(5, start.Stage);
            ram = start.LowRam.ToArray();
        }

        engine.RestoreX3SmallEffects(ram);
        Assert.False(other.Alive);
        Assert.True(a.Alive && b.Alive);
        Assert.Equal((first, ticks), (a.AnimationFrame, a.Remaining));
        Assert.Equal((second, delay), (b.AnimationFrame, b.Remaining));
        Assert.Equal(0x1818, a.CameraEventSlotAddress);
        Assert.Equal(0x1838, b.CameraEventSlotAddress);
        Assert.Equal((first + 1) * 8, palette.GetColor(113).R);
        Assert.Equal((second + 1) * 8, palette.GetColor(44).R);
        var player = Target();
        player.Origin = (500, 2000);
        for (int i = 0; i < delay; i++) TickPalette(b);
        Assert.Equal(((second + 1) % 3, 4), (b.AnimationFrame, b.Remaining));
        engine.RestoreX3SmallEffects(ram);
        Assert.Equal((second, delay), (b.AnimationFrame, b.Remaining));
        Assert.Equal(0x1838, b.CameraEventSlotAddress);
        b.Kill();
        Assert.True(SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool.IsVacant(1));
    }
}
