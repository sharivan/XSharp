using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Enemies.X1;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class AmenhopperSourceTests
{
    private sealed class SourceRomFactAttribute : FactAttribute
    {
        public SourceRomFactAttribute()
        {if(!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")))Skip="Set XSHARP_TEST_ROM_X1 to the pinned local original ROM.";}
    }
    [SourceRomFact]
    public void ReviewedSourceSpansAndEveryAnimationByteMatchThePinnedX1Rom()
    {
        var rom=RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        using var doc=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Fixtures/Enemies/amenhopper-source.json")));
        Assert.Equal(doc.RootElement.GetProperty("romSha1").GetString(),rom.Sha1);
        Assert.Equal(0xCB6A,rom.Number(0x82AB2E,2));
        Assert.Equal(0xC129,rom.Number(0x828DEC,2));
        Assert.Equal(new byte[]{24,48,80,128},rom.Read(0x86C13D,4));
        foreach(var span in doc.RootElement.GetProperty("spans").EnumerateArray()
            .Concat(doc.RootElement.GetProperty("stageRoute").GetProperty("spans").EnumerateArray()))
        {
            byte[] bytes=rom.Read(Convert.ToInt32(span.GetProperty("address").GetString(),16),span.GetProperty("length").GetInt32());
            Assert.Equal(span.GetProperty("sha256").GetString(),Convert.ToHexString(SHA256.HashData(bytes)));
        }
        var animation=Amenhopper.Data.Art.OriginalAnimation;
        Assert.Equal(rom.Sha1,animation.RomSha1);
        foreach(var span in animation.Segments)Assert.Equal(rom.Read(span.Address,span.Bytes.Length),span.Bytes);
        Assert.True(new Amenhopper().UsesGenericController);
        Assert.False(Amenhopper.Data.HasNativeAnimation);
    }
}
