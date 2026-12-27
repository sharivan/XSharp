using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // X1 Rev 1. Two downhill ledges and one flat control in the full
    // Penguin recording. Translate by whole tiles into the test layout.
    [Theory]
    [InlineData(452784, 323573, 1648, 1152, 456)]
    [InlineData(469112, 348047, 1712, 1248, 456)]
    [InlineData(427976, 290805, 1552, 1024, 376)]
    public void X1WalkingOffALedgeRetainsLiveSpeedOnlyForTheFallRequest(
        int x, int y, int offsetX, int offsetY, int walkSpeed)
    {
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        player.Walk(Direction.RIGHT);
        player.SetAirSpeed(FixedSingle.FromSubpixels(walkSpeed));
        player.Velocity = (FixedSingle.FromSubpixels(walkSpeed), 0);
        Vector Position(int dx, int dy) => new(FixedSingle.FromSubpixels(x + dx) - offsetX,
            FixedSingle.FromSubpixels(y + dy) - offsetY);
        player.Origin = Position(0, 0);
        player.ClearFloorContact();
        player.PushKeys(Keys.RIGHT);
        player.PushKeys(Keys.RIGHT);

        // $08/00 changes the controller only. The live +$1A still holds
        // the preceding ground speed until the next dispatch reads +$5C.
        player.Tick(Keys.RIGHT);
        Assert.True(player.Falling);
        Assert.Equal(Position(0, 0), player.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(walkSpeed), 0), player.Velocity);

        player.Tick(Keys.RIGHT);
        Assert.Equal(Position(376, 64), player.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(376), FixedSingle.FromSubpixels(64)), player.Velocity);
        player.Tick(Keys.RIGHT);
        Assert.Equal(Position(752, 192), player.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(376), FixedSingle.FromSubpixels(128)), player.Velocity);
    }
}
