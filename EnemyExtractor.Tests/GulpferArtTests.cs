using System.Text.Json;
using XSharp.Tools.Enemies;
using Xunit;

namespace EnemyExtractor.Tests;

public sealed class GulpferArtTests
{
    private sealed class SourceFactAttribute:FactAttribute
    {
        public SourceFactAttribute(){if(!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")))Skip="Provide pinned X1 ROM.";}
    }
    [SourceFact]
    public void TwelveBubbleFramesAndBothProgramsRegenerateWithTheirOwnGraphicsAndPalette()
    {
        string output=Path.Combine(Path.GetTempPath(),"xsharp-gulpfer-bubbles-"+Guid.NewGuid().ToString("N"));
        try
        {
            var rom=RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);X1GulpferArtExporter.Export(rom,output);
            string fixture=Path.Combine(AppContext.BaseDirectory,"Fixtures/Gulpfer");
            foreach(string name in new[]{"GulpferBubble.png","GulpferBubble.json"})
                if(name.EndsWith(".png"))Assert.Equal(File.ReadAllBytes(Path.Combine(fixture,name)),File.ReadAllBytes(Path.Combine(output,name)));
                else Assert.Equal(File.ReadAllText(Path.Combine(fixture,name)).Replace("\r\n","\n"),File.ReadAllText(Path.Combine(output,name)).Replace("\r\n","\n"));
            using var json=JsonDocument.Parse(File.ReadAllText(Path.Combine(output,"GulpferBubble.json")));var data=json.RootElement;
            Assert.Equal(12,data.GetProperty("Frames").GetArrayLength());Assert.Equal(43,data.GetProperty("SpriteAssembly").GetInt32());
            Assert.Equal(41,data.GetProperty("Graphics").GetInt32());Assert.Equal(130,data.GetProperty("PaletteIndex").GetInt32());
            Assert.Equal(2,data.GetProperty("Animations").GetProperty("Entries").GetArrayLength());
            Assert.Equal(16,data.GetProperty("Palette").GetArrayLength());
        }
        finally{if(Directory.Exists(output))Directory.Delete(output,true);}
    }
    [Fact]
    public void UnsupportedRomDoesNotPublishBubbleAssets()
    {
        string output=Path.Combine(Path.GetTempPath(),"xsharp-no-gulpfer-"+Guid.NewGuid().ToString("N"));
        Assert.Throws<InvalidDataException>(()=>X1GulpferArtExporter.Export(new RomImage(new byte[0x80000],RomImage.Profiles[0]),output));
        Assert.False(Directory.Exists(output));
    }
}
