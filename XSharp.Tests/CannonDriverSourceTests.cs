using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Enemies.X2;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class CannonDriverSourceTests
{
    private sealed class SourceRomFactAttribute : FactAttribute
    {
        public SourceRomFactAttribute(string variable)
        {if(!File.Exists(Environment.GetEnvironmentVariable(variable)))Skip=$"Set {variable} to the pinned local original ROM.";}
    }
    [SourceRomFact("XSHARP_TEST_ROM_X2")]
    public void SourceSpansAndEmbeddedAnimationMetadataMatchThePinnedRom()
    {
        var rom=RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        using var document=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Fixtures/Enemies/cannon-driver-source.json")));
        Assert.Equal(document.RootElement.GetProperty("romSha1").GetString(),rom.Sha1);
        foreach(var span in document.RootElement.GetProperty("spans").EnumerateArray())
        {
            byte[] bytes=rom.Read(Convert.ToInt32(span.GetProperty("address").GetString(),16),span.GetProperty("length").GetInt32());
            Assert.Equal(span.GetProperty("sha256").GetString(),Convert.ToHexString(SHA256.HashData(bytes)));
        }
        foreach(var animations in new[]{CannonDriver.Data.Art.OriginalAnimation,CannonDriverAmbient.Data.Art.OriginalAnimation})
        {
            Assert.Equal(rom.Sha1,animations.RomSha1);
            foreach(var span in animations.Segments)Assert.Equal(rom.Read(span.Address,span.Bytes.Length),span.Bytes);
        }
    }
}
