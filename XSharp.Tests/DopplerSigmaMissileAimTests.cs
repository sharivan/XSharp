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
        var first = FirstVolley(stage, true);
        var player = stage.Game.Player;
        first.Origin += (x - 1912, 2724 - 2622);
        stage.Tick(Steer(240));
        Assert.Equal((464157, 691735), Raw(player.RequestedPhysicsOrigin));
        Assert.Equal((464413, 691735), Raw(player.Origin));
        Assert.Equal((x * 256 + 456, 696942), Raw(first.Origin));
        Assert.Equal((vx, vy), Raw(first.Velocity));
        Assert.Equal(16, player.Health.Floor());
    }

    private static Keys Steer(int t) => Keys.LEFT | Keys.SHOT | (t >= 232 ? Keys.JUMP : Keys.NONE);

    private static DopplerSigmaShot FirstVolley(PackagedStage stage, bool protect)
    {
        var game = stage.Game;
        CapturedFight(stage, 16, 0);
        game.RNG.UpdateSeed(0);
        var player = game.Player;
        player.AlignX3LogicClock(59);
        player.Invincible = protect;
        for (int t = 1; t <= 239; t++)
        {
            stage.Tick(Steer(t));
            if (t == 70)
            {
                var first = Assert.Single(game.Entities.OfType<DopplerSigmaShot>(), s => s.Alive && s.Kind == 6);
                Assert.Equal(game.UseOriginalObjectSlots ? 0x1358 : 0, first.CameraEventSlotAddress);
                Assert.Equal((492032, 657152), Raw(first.Origin));
                Assert.Equal((-512, 0), Raw(first.Velocity));
            }
            Assert.Equal(protect || t < 201 ? 16 : 8, player.Health.Floor());
            if (protect) continue;
            switch (t)
            {
                case 201:
                    Assert.True(player.Standing);
                    Assert.Equal((464605, 700335), Raw(player.Origin));
                    Assert.Equal((0, 0), Raw(player.Velocity));
                    break;
                case 202:
                    Assert.True(player.TakingDamage);
                    Assert.Equal((464605, 700335), Raw(player.Origin));
                    Assert.Equal((138, -512), Raw(player.Velocity));
                    break;
                case 203:
                    Assert.Equal((464743, 699887), Raw(player.Origin));
                    Assert.Equal((138, -448), Raw(player.Velocity));
                    break;
                case 232:
                    Assert.True(player.Standing);
                    Assert.Equal((468607, 700399), Raw(player.Origin));
                    Assert.Equal((138, 64), Raw(player.Velocity));
                    break;
            }
        }
        var shots = game.Entities.OfType<DopplerSigmaShot>().Where(s => s.Alive && s.Kind == 8)
            .OrderBy(s => s.CameraEventSlotAddress).ThenByDescending(s => s.Origin.X.RawValue).ToArray();
        Assert.Equal(4, shots.Length);
        var leader = shots[0];
        Assert.Equal(!game.UseOriginalObjectSlots ? 0 : protect ? 0x13D8 : 0x1358, leader.CameraEventSlotAddress);
        Assert.Equal((489700, 671287), Raw(leader.Origin));
        return leader;
    }

    [FinalRoom]
    [InlineData(true)]
    [InlineData(false)]
    public void MissileRecoilFollowsTheHitAndTheBurstReusesAnyReleasedSlot(bool slots)
    {
        using var stage = new PackagedStage(slots, keepFrames: true, nativeCameraBounds: true);
        var leader = FirstVolley(stage, false);
        stage.Tick(Steer(240));
        Assert.Equal((467207, 700399), Raw(stage.Game.Player.Origin));
        Assert.Equal((-376, 0), Raw(stage.Game.Player.Velocity));
        Assert.Equal((489928, 670830), Raw(leader.Origin));
        Assert.Equal((124, -496), Raw(leader.Velocity));
    }

    [FinalRoom]
    [InlineData(27, 138)]
    [InlineData(28, -138)]
    [InlineData(56, -138)]
    [InlineData(57, -138)]
    [InlineData(228, -138)]
    public void MissileRecoilUsesThePreCorrectionPixelEvenForFractionalTies(int fraction, int vx)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        var leader = FirstVolley(stage, true);
        var game = stage.Game;
        var player = game.Player;
        // The periodic missile also crosses the player on t240. Move only its X out of range.
        var periodic = Assert.Single(game.Entities.OfType<DopplerSigmaShot>(),
            s => s.Alive && s.CameraEventSlotAddress == 0x1398);
        periodic.Origin = (1995, periodic.Origin.Y);
        leader.Origin = (1812 + fraction / 256.0, 2702 + 55 / 256.0);
        player.Invincible = false;
        stage.Tick(Steer(240));
        Assert.Equal((464100 + fraction, 691310), Raw(leader.Origin));
        Assert.Equal((464157, 691735), Raw(player.RequestedPhysicsOrigin));
        Assert.Equal((464413, 691735), Raw(player.Origin));
        Assert.Equal(2, player.Health.Floor());
        Assert.False(player.TakingDamage);
        Assert.Equal((-376, -851), Raw(player.Velocity));
        stage.Tick(Steer(241));
        Assert.False(leader.Alive);
        Assert.True(player.TakingDamage);
        Assert.Equal((464413, 691735), Raw(player.Origin));
        Assert.Equal((vx, -512), Raw(player.Velocity));
    }
}
