using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // Cars before Vile, frames 425 and 436, translated by (7168, 256).
    [Theory]
    [InlineData(47162, 44557, 1088, 44941, 12, 172)]
    [InlineData(43026, 44986, 384, 44922, 10, 170)]
    public void IntroLandingShotUsesTheFallingGunBeforeFloorPushout(
        int x, int y, int speed, int landedY, byte pose, int shotY)
    {
        for (int left = 128; left <= 208; left += 16)
            engine.World.ForegroundLayout.AddMap((left, 192), CollisionData.SOLID);
        Probe player = engine.Entities.Create<Probe>();
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        player.Origin = (FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
        player.Fall();
        player.Velocity = (FixedSingle.FromSubpixels(-376), FixedSingle.FromSubpixels(speed));
        player.PushKeys(Keys.LEFT);
        player.PushKeys(Keys.LEFT);
        player.Tick(Keys.LEFT, animate: true);
        Assert.Equal(FixedSingle.FromSubpixels(landedY), player.Origin.Y);
        Assert.Equal(shotY, X1ArmBusterControl.GunOrigin(player.X1GunAnchor, pose, false).Y.Floor());
    }
}
