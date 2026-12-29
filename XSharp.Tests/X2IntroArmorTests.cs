using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Objects.X2;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void IntroBikeUsesEquippedPartsOnlyForTheMountedImages()
    {
        using var graphics = new StageGraphics(engine);
        var (player, driver) = PrepareIntroRide(0);
        var scene = Assert.IsType<X2IntroControl>(driver.Ride);
        var session = new DemoGameManager("intro", new LevelDefinition("test", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, session);
        var poses = (IPlayerPoseEffect)driver;
        var seen = new HashSet<int>();
        engine.RNG.UpdateSeed(0x634B);
        for (int visit = 0; visit < 164; visit++)
        {
            AdvanceIntroClock();
            engine.ReadyHUD.PreThink();
            engine.ReadyHUD.DoFrame();
            engine.ReadyHUD.PostThink();
            AdvanceIntroActors();
        }

        for (int visit = 0; visit < 580; visit++)
        {
            AdvanceIntroClock();
            engine.RNG.NextValue();
            player.Tick(Keys.NONE);
            engine.Camera.PostThink();
            AdvanceIntroActors();
            int image = scene.Pose;
            if (image is not (104 or 105 or 106 or 23) || !seen.Add(image)) continue;

            if (image == 23)
            {
                Assert.Equal(new PlayerPoseOverlay(X2IntroBike.RiderSheet, 3), poses.GetPlayerPose(player));
                break;
            }
            if (typeof(RideChaserPilot).Assembly.GetManifestResourceInfo("Objects/X2/RideChaserPilot.bin") == null)
            {
                Assert.Equal(X2IntroBike.RiderSheet, poses.GetPlayerPose(player)?.Sheet);
                continue;
            }

            for (int bits = 1; bits < 16; bits++)
            {
                engine.EquipArmor(ArmorLoadout.FromParts((ArmorParts)bits, OriginalGame.X2));
                var expected = RideChaserPilot.Select(engine, image);
                Assert.NotNull(expected);
                Assert.Equal(expected, poses.GetPlayerPose(player));
            }
        }
        Assert.Equal(new[] { 23, 104, 105, 106 }, seen.Order().ToArray());
    }
}
