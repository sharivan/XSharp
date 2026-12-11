using XSharp.MegaEDX;
using Xunit;

namespace XSharp.Tests;

public sealed class Mmx1ItemDropResearchTests
{
    [Theory]
    [InlineData(Mmx1SlopeResearch.UsaSha1, 0x84A37Fu)]
    [InlineData(Mmx1SlopeResearch.UsaRev1Sha1, 0x84A384u)]
    public void EachUsaRevisionExposesItsActualDropHelperAndCommonWeightAddresses(string sha1, uint selector)
    {
        var symbols = Mmx1ItemDropResearch.GetSymbols(sha1.ToLowerInvariant());
        Assert.Equal(8, symbols.Count);
        Assert.Equal(selector, symbols.Single(s => s.Name == "Drops.Selector").Address);
        Assert.Equal(0x849086u, symbols.Single(s => s.Name == "Drops.RngAdvance").Address);
        Assert.Equal(0x87D607u, symbols.Single(s => s.Name == "RayBit.Entry").Address);
        Assert.Equal(0x86BBA7u, symbols.Single(s => s.Name == "Drops.Weights.Standard").Address);
        Assert.Equal(symbols.Count, symbols.Select(s => s.Name).Distinct().Count());
        Assert.Throws<ArgumentException>(() => Mmx1ItemDropResearch.GetSymbols("Japan"));
    }
}
