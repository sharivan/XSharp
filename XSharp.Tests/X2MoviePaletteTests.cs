using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void PrepareX2PaletteStage(bool bounded)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = bounded;
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X2";
        using var archive = LevelPackageTests.Archive(fixture);
        Set("customLevel", new JsonLevelLoader(LevelPackage.Read(archive)));
        engine.Camera.SetOrigin(128, 128, false);
    }

    [Fact]
    public void X2CameraAdmissionChecksDuplicatesOneUpdateBeforeStartingItsPalette()
    {
        PrepareX2PaletteStage(false);
        var actor = X2TestPalette(0x20, 128, 896, 120, 12, 4, 6);
        actor.Spawn();
        actor.NotifySpawn();
        actor.PostSpawn();
        TickPalette(actor);
        Assert.Equal(0, actor.Remaining);
        TickPalette(actor);
        Assert.Equal(12, actor.Remaining);
        TickPalette(actor);
        Assert.Equal(11, actor.Remaining);
        engine.RestoreX2Palettes(new byte[8192], opening: true);
        Assert.False(actor.Alive || actor.Spawning);
        Assert.True(actor.Respawnable);
    }

    private PaletteAnimation X2TestPalette(int selector, int x, int y, int first, int duration, int count, int frames)
    {
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(PaletteAnimation).AssemblyQualifiedName!] =
            new(typeof(PaletteAnimation)) { Called = true };
        var actor = engine.Entities.Create<PaletteAnimation>(new
        {
            Origin = new Vector(x, y), Program = $"animations/palette-{selector:X2}.json",
            RequireLivingPlayer = false, SpawnOnNear = true, Respawnable = true
        }).Target;
        actor.Prepare(new PaletteAnimationData
        {
            FirstColor = first,
            Frames = Enumerable.Range(0, frames).Select(i => new PaletteAnimationFrame
            {
                Duration = duration, Colors = Enumerable.Repeat((ushort)(i + 1), count).ToArray()
            }).ToArray()
        });
        actor.Place();
        return actor;
    }

    [Theory]
    [InlineData("reaching the capsule", 5, 6)]
    [InlineData("capsule", 0, 6)]
    [InlineData("slope jumps", 1, 3)]
    public void X2MoviePaletteRestoresMothBeforeInputAndAdvancesAtTheDeadline(string clip, int frame, int remaining)
    {
        PrepareX2PaletteStage(true);
        var palette = new AnimationPalette();
        engine.ForegroundPalette = engine.BackgroundPalette = palette;
        var actor = X2TestPalette(0x20, 128, 896, 120, 12, 4, 6);
        var other = X2TestPalette(0x20, 2304, 384, 120, 12, 4, 6);
        var ram = new byte[8192];
        Convert.FromHexString("81040000008000008003332007FA00F000000006378100000400000000000000").CopyTo(ram, 0x1818);
        ram[0x182B] = (byte)remaining;
        ram[0x182C] = (byte)(0x28 + 3 * frame);
        ram[0x3F0] = 17;
        ram[0x181C] = 96;
        ram[0x181F] = 192;
        if (Environment.GetEnvironmentVariable("XSHARP_TEST_X2_MOVIES") is { Length: > 0 } folder)
            ram = Bk2MovieFile.Read(Path.Combine(folder, $"Moth Stage ({clip}).bk2")).BizHawk!.LowRam.ToArray();

        other.Spawn();
        other.NotifySpawn();
        other.PostSpawn();
        Assert.True(other.Alive);

        engine.RestoreX2Palettes(ram);
        Assert.True(actor.Alive);
        Assert.Equal(new Vector(XSharp.Math.Fixed.FixedSingle.FromPixelsAndSubPixels(128, ram[0x181C]),
            XSharp.Math.Fixed.FixedSingle.FromPixelsAndSubPixels(896, ram[0x181F])), actor.Origin);
        Assert.Equal(new Vector(128, 896), actor.ProximitySpawnOrigin);
        Assert.False(other.Alive);
        Assert.Equal(0x1818, actor.CameraEventSlotAddress);
        Assert.Equal((frame, remaining), (actor.AnimationFrame, actor.Remaining));
        int red = (ram[0x3F0] & 31) << 3;
        Assert.Equal(red, palette.GetColor(120).R);
        palette.RestoreLevelColors(new XSharp.Graphics.Color[256], 128);
        for (int i = 1; i < remaining; i++) TickPalette(actor);
        Assert.Equal(red, palette.GetColor(120).R);
        TickPalette(actor);
        Assert.Equal(((frame + 1) % 6, 12), (actor.AnimationFrame, actor.Remaining));
        Assert.Equal((actor.AnimationFrame + 1) * 8, palette.GetColor(120).R);
        engine.RestoreX2Palettes(ram);
        Assert.Equal((frame, remaining), (actor.AnimationFrame, actor.Remaining));
        actor.Kill();
        Assert.True(SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool.IsVacant(0));
    }

    [Fact]
    public void X2MoviePaletteWaitsAtTheSpatialGateAndIgnoresOldClockBytes()
    {
        PrepareX2PaletteStage(false);
        var a = X2TestPalette(9, 128, 384, 42, 79, 2, 6);
        var b = X2TestPalette(11, 448, 800, 71, 79, 4, 6);
        var ram = new byte[8192];
        Convert.FromHexString("81020000008000008001330902FA000000000000000000000000000000000000").CopyTo(ram, 0x1818);
        Convert.FromHexString("8100000000C001002003330B61FA0000000000FF010200000000000000000000").CopyTo(ram, 0x1978);
        engine.RestoreX2Palettes(ram);
        Assert.Equal(0, a.Remaining);
        Assert.Equal(-1, b.Remaining);
        TickPalette(a); TickPalette(b);
        Assert.Equal(79, a.Remaining);
        Assert.Equal(0, b.Remaining);
        TickPalette(b);
        Assert.Equal(79, b.Remaining);
        Assert.Empty(engine.Entities.OfType<SnesObjectPoolController>());
    }

    [Theory]
    [InlineData(11, 75)]
    [InlineData(15, 0)]
    [InlineData(19, 0)]
    [InlineData(19, 13)]
    [InlineData(20, 0x29)]
    [InlineData(20, 0x3A)]
    [InlineData(24, 5)]
    public void X2MoviePaletteRejectsInvalidRangesAndInstructions(int field, byte value)
    {
        PrepareX2PaletteStage(true);
        var actor = X2TestPalette(0x20, 128, 896, 120, 12, 4, 6);
        var ram = new byte[8192];
        Convert.FromHexString("81040000008000008003332007FA00F000000006378100000400000000000000").CopyTo(ram, 0x1818);
        ram[0x1818 + field] = value;
        engine.RestoreX2Palettes(ram);
        Assert.False(actor.Alive || actor.Spawning);
        Assert.True(SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool.IsVacant(0));
    }
}
