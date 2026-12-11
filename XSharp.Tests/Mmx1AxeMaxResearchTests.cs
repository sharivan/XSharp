using XSharp.MegaEDX;
using Xunit;
namespace XSharp.Tests;

public sealed class Mmx1AxeMaxResearchTests
{
    [Theory]
    [InlineData(Mmx1SlopeResearch.UsaSha1,0x81D023u,0x81B187u)]
    [InlineData(Mmx1SlopeResearch.UsaRev1Sha1,0x81D033u,0x81B191u)]
    public void AxeMaxResearchUsesTheActualBodyAndLogAddressesForEachRevision(string sha1,uint body,uint log)
    {
        var symbols=Mmx1AxeMaxResearch.GetSymbols(sha1.ToLowerInvariant());
        Assert.Equal(7,symbols.Count);
        Assert.Equal(body,symbols.Single(s=>s.Name=="AxeMax.Body").Address);
        Assert.Equal(log,symbols.Single(s=>s.Name=="AxeMax.Log").Address);
        Assert.Equal(0xAFB08Du,symbols.Single(s=>s.Name=="AxeMax.Animations").Address);
        Assert.Equal(0x86EFD7u,symbols.Single(s=>s.Name=="AxeMax.DamageRow3").Address);
        Assert.Throws<ArgumentException>(()=>Mmx1AxeMaxResearch.GetSymbols("Japan"));
    }
}
