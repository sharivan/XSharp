using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // X2 USA, Sea Canthller, stage 03. Native frame log SHA-256
    // 273EAA00A2BC46BDFFCFF3A460F54CCD359117700DC35DDA4156448C0FA21565.
    // The two tests start at separate native states and apply held Left only.
    private Probe WalkOffX2Slope(int x, int y)
    {
        // Foreground near (416, 784), translated by 18 columns and 41 rows.
        var layout = engine.World.ForegroundLayout;
        for (int column = 96; column <= 144; column += 16)
        {
            layout.AddMap((column, 96), CollisionData.WATER);
            layout.AddMap((column, 112), CollisionData.WATER);
            layout.AddMap((column, 128), column switch
            {
                128 => CollisionData.SLOPE_16_8,
                144 => CollisionData.SLOPE_8_0,
                _ => CollisionData.WATER
            });
            layout.AddMap((column, 144), column switch
            {
                128 => CollisionData.UP_SLOPE_BASE,
                144 => CollisionData.SOLID,
                _ => CollisionData.WATER
            });
        }

        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManX2);
        player.Walk(Direction.LEFT);
        player.SetAirSpeed(FixedSingle.FromSubpixels(456));
        player.Velocity = (FixedSingle.FromSubpixels(-456), 0);
        player.Origin = (FixedSingle.FromSubpixels(x) - 288, FixedSingle.FromSubpixels(y) - 656);
        player.ConfirmFloorContact();
        player.PushKeys(Keys.LEFT);
        player.PushKeys(Keys.LEFT);
        return player;
    }

    private static void CheckX2SlopeStep(Probe player, int x, int y, int vx, int vy, PlayerState state)
    {
        player.Tick(Keys.LEFT);
        Assert.Equal(FixedSingle.FromSubpixels(x) - 288, player.Origin.X);
        Assert.Equal(FixedSingle.FromSubpixels(y) - 656, player.Origin.Y);
        Assert.Equal(FixedSingle.FromSubpixels(vx), player.Velocity.X);
        Assert.Equal(FixedSingle.FromSubpixels(vy), player.Velocity.Y);
        Assert.Equal(state, player.State);
    }

    [Fact]
    public void X2SlopeBaseRetainsTheUpperMaterialWhileTheTrailingFootIsSupported()
    {
        // 67..73. At 68 center reads $39 then $01. On 69..71 only
        // the right probe (+6) reaches that base. At 72 it reads $0D.
        var player = WalkOffX2Slope(107002, 200357);
        CheckX2SlopeStep(player, 106546, 200613, -456, 0, PlayerState.WALK);
        CheckX2SlopeStep(player, 106090, 200613, -456, 0, PlayerState.WALK);
        CheckX2SlopeStep(player, 105634, 200613, -456, 0, PlayerState.WALK);
        CheckX2SlopeStep(player, 105178, 200613, -456, 0, PlayerState.WALK);
        CheckX2SlopeStep(player, 104722, 200613, -456, 0, PlayerState.WALK);
        CheckX2SlopeStep(player, 104722, 200613, -456, 0, PlayerState.FALL);
    }

    [Fact]
    public void X2SlopeBaseFallLoadsAirSpeedBeforeWaterGravityTakesOver()
    {
        // 72..76. Action $08/00 itself does not move. On dispatch,
        // the movement record supplies $40 before the water pass stores $21.
        var player = WalkOffX2Slope(104722, 200613);
        CheckX2SlopeStep(player, 104722, 200613, -456, 0, PlayerState.FALL);
        CheckX2SlopeStep(player, 104346, 200677, -376, 64, PlayerState.FALL);
        CheckX2SlopeStep(player, 103970, 200774, -376, 97, PlayerState.FALL);
        CheckX2SlopeStep(player, 103594, 200904, -376, 130, PlayerState.FALL);
    }

    [Theory]
    [InlineData(CollisionData.SLOPE_8_16, 456)]
    [InlineData(CollisionData.SLOPE_12_16, 408)]
    [InlineData(CollisionData.NONE, 376)]
    public void X2SlopeBaseSideProbeUsesTheActualUpperCell(CollisionData upper, int speed)
    {
        // Rightward travel, center over empty space. The left foot is
        // still on the last two pixels of the preceding base.
        var layout = engine.World.ForegroundLayout;
        if (upper != CollisionData.NONE)
            layout.AddMap((112, 128), upper);
        layout.AddMap((112, 144), CollisionData.DOWN_SLOPE_BASE);
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManX2);
        player.Walk(Direction.RIGHT);
        player.Origin = (132, 127);
        player.ConfirmFloorContact();
        player.PushKeys(Keys.RIGHT);
        player.PushKeys(Keys.RIGHT);
        player.Tick(Keys.RIGHT);
        Assert.Equal(PlayerState.WALK, player.State);
        Assert.Equal(FixedSingle.FromSubpixels(speed), player.Velocity.X);
        Assert.Equal(132 + FixedSingle.FromSubpixels(speed), player.Origin.X);
    }
}
