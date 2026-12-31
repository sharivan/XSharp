using System.Security.Cryptography;
using XSharp.Engine;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2CrabCheckpointScanoutTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CheckpointDrawsMatchThePreparedArrivalFromBlackThroughFirstBreath(bool limited)
    {
        // B220. Native RGB24 readback, 256 x 224. Reference video starts on
        // display 62, one display after the corresponding WRAM observation.
        // Each digest covers the concatenated binary frame hashes in [start, end).
        (int End, string Digest)[] segments =
        [
            (107, "dedd027c25e1480cd4f3663d703a02a491f0f0eaca157f22b2de85ed60eba09b"),
            (108, "b483bc3106cba5bdf3a73e6f9c7c8a282264ae8cacde055ea66dfe065fb678b7"),
            (272, "4191b3b8457c6018d708b638f44f99356c15b170c8bdecf41726ad25e6d2218f"),
            (274, "1f51b9b5366200c559043d347d03ae8a2f61b19d5892e5089d3c2c041b493284"),
            (295, "245ced86d4e079165713f21ad72c7d9ebe7187ae666d18501436d4e40a77765e"),
            (296, "c14346a2e74a2c06ea15e9b5e164f34c2c58d28d3c968b817497fe0c6303a608"),
            (323, "9ca001b6bd756bb391b1d7f05d5618b00457f33a5662b0468fb1d748117e1a70"),
            (337, "a1ccf51e494d4722d484d016573dadfe60b881baed97d50dbc9ec88766b9df4c"),
            (359, "557b0e842f1cd51386c3844d6244221329433750e82812b98cc431bb6d0d0f76"),
        ];
        using var stage = new PackagedStage(limited, keepFrames: true, nativeCameraBounds: true);
        var game = stage.Game;
        var raster = X2StageRaster.Attach(game);
        stage.LoadX2(3, 1);
        game.StageSize = (Width, Height);
        game.DrawScale = 1;
        game.HealthCapacity = 18;
        game.RNG.UpdateSeed(45320);
        using var pass = new SnesPassCapture(game, Width, Height, logicalTarget: true);
        raster.Connect(pass);

        using var digest = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        int visit = 0;
        foreach (var (end, expected) in segments)
        {
            for (; visit < end; visit++)
            {
                raster.Start();
                stage.TickAndRender(Keys.NONE);
                digest.AppendData(SHA256.HashData(raster.Scanout()));
            }
            Assert.Equal(expected, Convert.ToHexStringLower(digest.GetHashAndReset()));
        }
    }

    private const int Width = 256, Height = 224;
}
