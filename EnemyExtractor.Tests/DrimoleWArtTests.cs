namespace EnemyExtractor.Tests;

public sealed class DrimoleWArtTests
{
    [X3ArtFact]
    public void ExistingAtlasMatchesAllPartsOriginsAndPaletteInTunnelRhino()
    {
        // $06:E2C5 selects assembly 15 and graphics 03.
        AtlasFixture.AssertX3("DrimoleW", 0x06E2C5, 7, 1, 0x1E, 24);
    }
}
