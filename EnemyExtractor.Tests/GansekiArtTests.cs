namespace EnemyExtractor.Tests;

public sealed class GansekiArtTests
{
    [X3ArtFact]
    public void CarrierMatchesAllFramesIncludingExhaustAndFragments()
    {
        AtlasFixture.AssertX3("GansekiCarrier", 0x06E392, 0, 4, 0x16E, 27);
        AtlasFixture.AssertX3("GansekiCarrier", 0x06E392, 7, 0, 0x16E, 27);
    }

    [X3ArtFact]
    public void MineMatchesAllFramesIncludingSmokeAndFragments()
    {
        AtlasFixture.AssertX3("GansekiMine", 0x06E310, 0, 4, 0x92, 14);
        AtlasFixture.AssertX3("GansekiMine", 0x06E310, 10, 7, 0x92, 14);
    }
}
