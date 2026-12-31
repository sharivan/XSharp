using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2StagArrivalCameraTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void StagFirstCheckpointKeepsTheUpperEdgeDuringTheBeam(bool limited)
    {
        using var stage = new PackagedStage(limited, nativeCameraBounds: true);
        stage.LoadX2(4, 0);
        var game = stage.Game;
        // X2 USA, level 04 checkpoint 0. The upper edge is Y=2512
        // during READY and while X descends to Y=2640. The camera then
        // follows at Y-128 through contact at Y=2751.
        for (int tick = 0; tick <= 304; tick++)
        {
            stage.Tick();
            if (tick < 141) continue;
            Assert.Equal(0, game.Camera.Left.Floor());
            int y = System.Math.Min(2751, 2512 + System.Math.Max(0, tick - 273) * 8);
            if (tick >= 274) Assert.Equal(y, game.Player.Origin.Y.Floor());
            Assert.Equal(System.Math.Max(2512, y - 128), game.Camera.Top.Floor());
        }
    }
}
