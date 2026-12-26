using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Graphics;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void VisitX3WaterPaletteMarker(int left, int top)
    {
        engine.Camera.SetOrigin((left + 128, top + 128), false);
        engine.Player.Origin = (left + 128, top + 128);
        engine.AdvanceX3WaterGate();
    }

    private static Color[] X3WaterBank(Palette bank)
    {
        var colors = new Color[bank.Capacity];
        bank.CopyColors(colors);
        return colors;
    }

    private void CheckX3WaterWords(int first, int rest)
    {
        foreach (var palette in new[] { engine.ForegroundPalette, engine.BackgroundPalette })
        foreach (int index in new[] { 9, 10, 11, 14 })
        {
            var c = palette.GetColor(index);
            int word = (c.R >> 3) | (c.G >> 3) << 5 | (c.B >> 3) << 10;
            Assert.Equal(index == 9 ? first : rest, word);
        }
    }

    [Fact]
    public void X3WaterPaletteIsWrittenOnEachAdmissionAndSurvivesReleaseUntilRowZeroIsReplaced()
    {
        PrepareEventSpawning();
        Target();
        using var graphics = new StageGraphics(engine);
        var root = PalettePackage("X3", 11);
        LoadStageGraphics(root, root.DefaultResources);
        VisitX3WaterPaletteMarker(1376, 1792);
        Assert.Equal(0, engine.Player.X3WaterMarker);
        CheckX3WaterWords(0x28C2, 0x1840);

        // $3C:F663 is in range, while the first pool at Y=$0830 is still off screen.
        VisitX3WaterPaletteMarker(1408, 1792);
        Assert.Equal(1, engine.Player.X3WaterMarker);
        CheckX3WaterWords(0x38C2, 0x2840);
        VisitX3WaterPaletteMarker(3072, 1792);
        Assert.Equal(0, engine.Player.X3WaterMarker);
        CheckX3WaterWords(0x38C2, 0x2840);

        // $3C:F814 selects palette 1 going right, palette 0 going left.
        // Only the latter writes row 0 ($06:A470 vs $06:A468).
        engine.Palette = 1;
        CheckX3WaterWords(0x38C2, 0x2840);
        engine.Palette = 0;
        CheckX3WaterWords(0x28C2, 0x1840);
        VisitX3WaterPaletteMarker(4096, 256); // $3C:F832, the second marker.
        Assert.Equal(2, engine.Player.X3WaterMarker);
        CheckX3WaterWords(0x38C2, 0x2840);
        engine.Palette = 0;
        VisitX3WaterPaletteMarker(4096, 256);
        Assert.Equal(2, engine.Player.X3WaterMarker);
        CheckX3WaterWords(0x28C2, 0x1840);
    }

    [Fact]
    public void X3WaterPalettePreservesUnrelatedBitsAndDoesNotReplaySetupAfterPaletteRestore()
    {
        PrepareEventSpawning();
        var player = Target();
        using var graphics = new StageGraphics(engine);
        var root = PalettePackage("X3", 11);
        var checkpoint = new XSharp.Engine.IO.JsonLevelLoader(root).ResourcesFor(2);
        Assert.Equal(1, checkpoint.Palette);
        LoadStageGraphics(root, checkpoint);
        var front = engine.ForegroundPalette;
        var back = engine.BackgroundPalette;
        var incoming = X3WaterBank(front);
        incoming[9] = new Color(9, 8, 0x85, 97);
        incoming[10] = new Color(27, 12, 0x22, 135);
        incoming[11] = new Color(37, 15, 0xA3, 213);
        incoming[14] = new Color(44, 24, 0xE4, 18);
        incoming[0xA1] = Color.White;
        front.SetColors(0, incoming);
        back.SetColors(0, incoming);
        VisitX3WaterPaletteMarker(4096, 256);
        Assert.Equal(2, player.X3WaterMarker);
        var expected = (Color[])incoming.Clone();
        expected[9].B = 0xA5;
        expected[10].B = 0x42;
        expected[11].B = 0xC3;
        expected[14].B = 0xC4;
        Assert.Equal(expected, X3WaterBank(front));
        Assert.Equal(expected, X3WaterBank(back));

        // A later writer wins even if the marker is still active. Restore the
        // listener and palette in the same order as BaseEngine.Deserialize.
        front.SetColors(14, [incoming[14]]);
        back.SetColors(14, [incoming[14]]);
        expected[14] = incoming[14];
        var saved = LevelPaletteSnapshot.Read(LevelPaletteSnapshot.Capture(engine)!.Serialize());
        front.SetColors(14, [Color.Black]);
        back.SetColors(14, [Color.Black]);
        ((IEntitySnapshotListener)player).OnSnapshotRestored();
        saved.Apply(engine);
        engine.AdvanceX3WaterGate();
        Assert.Equal(expected, X3WaterBank(front));
        Assert.Equal(expected, X3WaterBank(back));
        player.X3WaterMarker = null;
        ((IEntitySnapshotListener)player).OnSnapshotRestored();
        Assert.Equal(2, player.X3WaterMarker);
        Assert.Equal(expected, X3WaterBank(front));
        Assert.Equal(expected, X3WaterBank(back));
    }

    [Theory]
    [InlineData(4, 2432, 512, 1)]
    [InlineData(14, 1408, 1792, 0)]
    [InlineData(14, 4096, 256, 0)]
    public void X3WaterPaletteIsExclusiveToTheFloodedDopplerRoute(int stage, int left, int top, int marker)
    {
        PrepareEventSpawning();
        Target();
        using var graphics = new StageGraphics(engine);
        var root = stage == 4 ? PalettePackage("X3", 4)
            : PalettePackage("X3", 11).ForStageVariant(StageVariant.VileAlive, null);
        LoadStageGraphics(root, root.DefaultResources);
        Assert.Equal(stage, (int)engine.CurrentStage);
        // Target() bypasses Player.OnSpawn. Initialize the same dry state.
        engine.Player.X3WaterMarker = 0;
        var front = X3WaterBank(engine.ForegroundPalette);
        var back = X3WaterBank(engine.BackgroundPalette);
        VisitX3WaterPaletteMarker(left, top);
        Assert.Equal(marker, engine.Player.X3WaterMarker);
        Assert.Equal(front, X3WaterBank(engine.ForegroundPalette));
        Assert.Equal(back, X3WaterBank(engine.BackgroundPalette));
    }
}

public sealed class X3WaterPaletteSourceTests
{
    private sealed class X3SourceFactAttribute : FactAttribute
    {
        public X3SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Requires the local X3 USA reference image.";
        }
    }

    [X3SourceFact]
    public void X3WaterPaletteSetupAndBothGraphicsCompletionsLeadToAFullUploadRequest()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal(0x0B, rom.Number(0x39B70C));
        Assert.Equal(0xBA4D20, rom.Number(0x39B70F, 3));
        Assert.Equal(0x1000, rom.Number(0x39BA50, 2));
        Assert.Equal(0x03120C, rom.Number(0x39BA52, 3));
        Assert.Equal(0x2000, rom.Number(0x39BA5F, 2));
        int[] words = [0x0314, 0x0316, 0x031C];
        for (int i = 0; i < words.Length; i++)
        {
            Assert.Equal(words[i] << 8 | 0x1C, rom.Number(0x39BA55 + 3 * i, 3));
            Assert.Equal(words[i] << 8 | 0x0C, rom.Number(0x39BA61 + 3 * i, 3));
        }

        const int directory = 0x06A085;
        int list = directory + rom.Number(directory + 2 * 11, 2);
        Assert.Equal(0x06A0D5, list);
        for (int selector = 1; selector <= 2; selector++)
        {
            int descriptor = directory + rom.Number(list + 2 * selector, 2);
            Assert.Equal(selector == 1 ? 0x06A15C : 0x06A167, descriptor);
            int request = rom.Number(descriptor + 7, 2);
            Assert.Equal(0x000C, request);
            int palette = 0x060000 | rom.Number(0x068180 + request, 2);
            Assert.Equal(0x0683A8, palette);
            Assert.Equal(0, rom.Number(palette));
        }
        Assert.Equal(0xA08CBC, rom.Number(0x00B65E, 3)); // LDY $A08C,X
        Assert.Equal(0x01805B, rom.Number(0x00B663, 3));
        Assert.Equal(0x2EF0, rom.Number(0x018081, 2)); // Empty list branches to $80B1.
        Assert.Equal(0x01A9, rom.Number(0x0180B1, 2));
        Assert.Equal(0xA185, rom.Number(0x0180B3, 2));
        Assert.Equal(0xA1A5, rom.Number(0x088079, 2));
        Assert.Equal(0x0300, rom.Number(0x088086, 2));
        Assert.Equal(0x0200, rom.Number(0x08808C, 2));
    }
}
