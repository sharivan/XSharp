using XSharp.MegaEDX;
using Xunit;

namespace XSharp.Tests;

public sealed class Mmx1BasicBusterResearchTests
{
    [Fact]
    public void OrdinaryBusterSymbolsExposeOnlyTheirVerifiedRevisionAndRetainedSpanSizes()
    {
        var symbols = Mmx1BasicBusterResearch.GetSymbols(Mmx1SlopeResearch.UsaSha1.ToLowerInvariant());
        Assert.Equal(8, symbols.Count);
        Assert.Equal(1325, symbols.Sum(s => s.Bytes));
        Assert.Equal(0x81A21Eu, symbols.Single(s => s.Name == "Buster.NormalAndSemi").Address);
        Assert.Equal(0x838C3Eu, symbols.Single(s => s.Name == "Buster.FullCharge").Address);
        Assert.Equal(0x86BE9Cu, symbols.Single(s => s.Name == "Buster.FullHitboxes").Address);
        Assert.Throws<ArgumentException>(() => Mmx1BasicBusterResearch.GetSymbols(Mmx1SlopeResearch.UsaRev1Sha1));
        Assert.Throws<ArgumentException>(() => Mmx1BasicBusterResearch.GetSymbols("Japan"));
    }
}
