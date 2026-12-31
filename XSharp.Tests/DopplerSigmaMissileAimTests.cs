using XSharp.Bosses.X3;
using XSharp.Engine;
using Xunit;

namespace XSharp.Tests;

public sealed partial class DopplerSigmaLayerTests
{
    [FinalRoom]
    [InlineData(1813, 2583, 0, 512, 3)]
    [InlineData(1813, 2686, 0, 512, 0)]
    [InlineData(1813, 2694, 0, 512, 0)]
    [InlineData(1813, 2695, 124, 496, 0)]
    [InlineData(1825, 2702, -512, 0, 0)]
    [InlineData(1826, 2702, -512, 0, 3)]
    [InlineData(1827, 2702, -512, 0, 3)]
    public void MissileAimAndContactReadThePlayerBeforeWallCorrection(int x, int y, int vx, int vy, int hp)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        var game = stage.Game;
        CapturedFight(stage, 3);
        PreviousSlot(game, 4, 0, 0);
        for (int t = 1; t <= 133; t++) stage.Tick(WallRoute(t, 20));
        var player = game.Player;
        Assert.Equal((464533, 692586), Raw(player.Origin));
        var shot = Assert.Single(game.Entities.OfType<DopplerSigmaShot>(), s => s.Alive && s.Kind == 6);
        Assert.Equal((464128, 661248), Raw(shot.Origin));
        // The first case preserves the original shot. Vary only the
        // launch point of this update for the two threshold probes.
        shot.Origin = (x, y);
        stage.Tick(WallRoute(134, 20));
        Assert.Equal((464157, 691735), Raw(player.RequestedPhysicsOrigin));
        Assert.Equal((464413, 691735), Raw(player.Origin));
        Assert.Equal(((x == 1813 ? 1812 : x - 2) * 256, y * 256), Raw(shot.Origin));
        Assert.Equal((vx, vy), Raw(shot.Velocity));
        Assert.Equal(hp, player.Health.Floor());
    }

    [FinalRoom]
    [InlineData(1799, 307, -409)]
    [InlineData(1800, 456, -914)]
    [InlineData(1801, 456, -914)]
    public void MissileAimForASteeringTurnUsesTheSamePosition(int x, int vx, int vy)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        var game = stage.Game;
        CapturedFight(stage, 16, 0);
        game.RNG.UpdateSeed(0);
        var player = game.Player;
        player.AlignX3LogicClock(59);
        player.Invincible = true;
        for (int t = 1; t <= 239; t++) stage.Tick(Keys.LEFT | Keys.SHOT | (t >= 232 ? Keys.JUMP : Keys.NONE));
        var shots = game.Entities.OfType<DopplerSigmaShot>().Where(s => s.Alive && s.Kind == 8)
            .OrderBy(s => s.CameraEventSlotAddress).ToArray();
        Assert.Equal(4, shots.Length);
        var first = shots[0];
        Assert.Equal(0x13D8, first.CameraEventSlotAddress);
        Assert.Equal((489700, 671287), Raw(first.Origin));
        first.Origin += (x - 1912, 2724 - 2622);
        stage.Tick(Keys.LEFT | Keys.SHOT | Keys.JUMP);
        Assert.Equal((464157, 691735), Raw(player.RequestedPhysicsOrigin));
        Assert.Equal((464413, 691735), Raw(player.Origin));
        Assert.Equal((x * 256 + 456, 696942), Raw(first.Origin));
        Assert.Equal((vx, vy), Raw(first.Velocity));
        Assert.Equal(16, player.Health.Floor());
    }
}
