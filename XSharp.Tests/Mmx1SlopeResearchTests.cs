using XSharp.MegaEDX;
using Xunit;

namespace XSharp.Tests;

public sealed class Mmx1SlopeResearchTests
{
    [Fact]
    public void BothReviewedUsaRevisionsExposeTheSameSlopeSymbolsWithoutADevice()
    {
        var symbols=Mmx1SlopeResearch.GetSymbols(Mmx1SlopeResearch.UsaSha1);
        Assert.Same(symbols,Mmx1SlopeResearch.GetSymbols(Mmx1SlopeResearch.UsaRev1Sha1.ToLowerInvariant()));
        Assert.Equal(11,symbols.Count);
        Assert.Equal(0x8490B3u,symbols.Single(s=>s.Name=="Collision.TileSampler").Address);
        Assert.Equal(0x849242u,symbols.Single(s=>s.Name=="Collision.FloorProbes").Address);
        Assert.Equal(0x84935Du,symbols.Single(s=>s.Name=="Collision.SideHandlers").Address);
        Assert.Equal(0x84977Au,symbols.Single(s=>s.Name=="Collision.NoSlopeSideContact").Address);
        Assert.Equal(0x84961Cu,symbols.Single(s=>s.Name=="Collision.FloorHandlers").Address);
        Assert.All(symbols,s=>Assert.True(s.Bytes>0));
        Assert.Throws<ArgumentException>(()=>Mmx1SlopeResearch.GetSymbols("Japan"));
        Assert.Throws<ArgumentException>(()=>Mmx1SlopeResearch.GetSymbols(Mmx2RuntimeResearch.RomSha256));
    }
}
