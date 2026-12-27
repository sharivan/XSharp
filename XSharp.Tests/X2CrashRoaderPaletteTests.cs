using System.Security.Cryptography;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.IO;
using XSharp.Graphics;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void X2CrashRoaderPaletteIncludesTheOutdoorProgramInsteadOfTheScriptedArrivalColors()
    {
        using var stream = GetType().Assembly.GetManifestResourceStream("Objects/X2/CrashRoaderPalette.bin");
        Assert.NotNull(stream);
        Assert.Equal(32, stream.Length);
        Assert.Equal("CB7CEEC449EE26BADAC19857EA3FC636FACE7D7C64D17200DFA2ED3B8A4A423B",
            Convert.ToHexString(SHA256.HashData(stream)));
        Assert.Equal(new[] { 24, 32, 24, 255 }, CrashRoader.Data.Art.Palette[1]);
    }

    [Theory]
    [InlineData(7, 1, 5, true)]
    [InlineData(7, 2, 5, true)]
    [InlineData(7, 3, 5, true)]
    [InlineData(7, 4, 5, true)]
    [InlineData(7, 8, 7, false)]
    [InlineData(7, 9, 5, true)]
    [InlineData(9, 3, 4, true)]
    [InlineData(9, 4, 4, true)]
    [InlineData(9, 5, 5, true)]
    [InlineData(9, 6, 5, true)]
    [InlineData(9, 7, 5, true)]
    [InlineData(7, 6, null, false)]
    [InlineData(4, 1, null, false)]
    public void X2CrashRoaderPaletteUsesTheResidentObjectSetForBodyAndFragments(
        ushort stage, int selector, int? bank, bool alternate)
    {
        using var graphics = new StageGraphics(engine);
        PrepareEventSpawning();
        Prepare(typeof(CrashRoader));
        var package = PalettePackage("X2", stage);
        Set("customLevel", new JsonLevelLoader(package));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, stage);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentResourceState))!.SetValue(engine,
            package.DefaultResources with { ObjectTile = selector });
        var player = Target();
        const string colors = "X2 Crash Roader Outdoor";
        engine.RegisterAssetAssembly(GetType().Assembly);
        CrashRoader.PrecacheDrivePalette();
        var palette = engine.GetPaletteByName(colors);
        Assert.NotNull(palette);
        Assert.Equal(0, palette.GetColor(0).A);
        Assert.Equal(new Color(232, 72, 24, 255), palette.GetColor(1));
        var actor = (CrashRoader)Spawn(typeof(CrashRoader));
        var expected = alternate ? colors : CrashRoader.Data.Key;
        Assert.Equal((byte?)bank, actor.OriginalObjectPalette);
        Assert.Equal(expected, actor.PaletteName);
        engine.PrecachePalette("flashingPalette", new Color[16]);
        player.Hurt(actor, 1);
        Assert.Equal("flashingPalette", actor.PaletteName);
        actor.PreThink();
        Assert.Equal(expected, actor.PaletteName);
        Assert.True(CrashRoaderFragment.TrySpawn(actor.Origin, actor.Direction, 5));
        var fragment = Assert.Single(engine.Entities.OfType<CrashRoaderFragment>());
        fragment.NotifySpawn();
        fragment.PostSpawn();
        Assert.Equal((byte?)bank, fragment.OriginalObjectPalette);
        Assert.Equal(expected, fragment.PaletteName);
    }
}
