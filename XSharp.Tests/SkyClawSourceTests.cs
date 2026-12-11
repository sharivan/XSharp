using XSharp.Tools.Enemies;
using XSharp.Gameplay.X1;
using Xunit;

namespace XSharp.Tests;

public sealed class SkyClawSourceTests
{
    private sealed class SourceFactAttribute:FactAttribute
    {
        public SourceFactAttribute(){if(!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")))Skip="Provide supported X1 ROM.";}
    }
    [SourceFact]
    public void BodyBlastFragmentsGeometryAndDamageUseThePinnedNativeProgramsAndTables()
    {
        var rom=RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        Assert.Equal("449A00631208FBCC8D58209E66D0D488674B7FB1",rom.Sha1);
        foreach(var pair in new[]{(0x80,6,XSharp.Enemies.X1.SkyClaw.Data.Art),(0x25,1,XSharp.Enemies.X1.SkyClawBlast.Data.Art)})
            foreach(var segment in NativeAnimationExtractor.Extract(rom,pair.Item1,pair.Item2).Segments)
                for(int i=0;i<segment.Bytes.Length;i++)
                {
                    Assert.Equal(segment.Bytes[i],X1SkyClawData.Read(segment.Address+i,true));
                    Assert.Equal(segment.Bytes[i],pair.Item3.OriginalAnimation.Read(segment.Address+i,true));
                }
        foreach(var p in new[]{(0x86D2E8,17),(0x86E109,12),(0x86E1D5,32),(0x86EFD7,30)})
            for(int i=0;i<p.Item2;i++)Assert.Equal(rom.Read(p.Item1+i,1)[0],X1SkyClawData.Read(p.Item1+i,true));
        Assert.Equal(new byte[]{0x8D,0xE2,0x0B},rom.Read(0x80E590,3));
    }
}
