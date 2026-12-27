using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // The captured left edge and a synthetic mirror of the same pixel cells.
    private static Vector X2CornerPoint(bool right, int x, int y) =>
        new(FixedSingle.FromSubpixels(right ? (448 << 8) - 1 - x : x), FixedSingle.FromSubpixels(y));

    private Probe X2FallingAtStep(bool right, int x, int y, int vx, int vy, Keys held)
    {
        engine.PlayerProfile = PlayerProfile.X2;
        var layout = engine.World.ForegroundLayout;
        layout.AddMap((right ? 240 : 192, 256), CollisionData.SOLID);
        for (int column = 192; column <= 240; column += 16)
            layout.AddMap((column, 272), CollisionData.SOLID);

        Probe player = engine.Entities.Create<Probe>();
        player.Prepare(PlayerPhysicsProfile.MegaManX2);
        player.Origin = X2CornerPoint(right, x, y);
        player.Fall();
        player.Direction = right ? Direction.RIGHT : Direction.LEFT;
        player.ClearFloorContact();
        player.Velocity = ArmorAirDashTests.Velocity(right ? -vx : vx, vy);
        player.SetAirSpeed(vx == -885 ? player.Physics.DashSpeed : player.Physics.WalkingSpeed);
        player.PushKeys(held);
        player.PushKeys(held);
        return player;
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void X2FallCornerKeepsTheSlideRequestThroughFloorContact(bool right, bool fast)
    {
        // Gator Capsule 2722..2726 and 2944..2948. Translate the $3B
        // steps by (1168,704) and (1136,688) respectively.
        var input = right ? Keys.RIGHT : Keys.LEFT;
        var side = right ? Direction.RIGHT : Direction.LEFT;
        int vx = (right ? 1 : -1) * (fast ? 885 : 376);
        var player = fast
            ? X2FallingAtStep(right, 55483, 63008, -885, -448, input)
            : X2FallingAtStep(right, 54952, 64317, 0, -832, Keys.NONE);

        // The fast case reaches the lower side probe at the new Y only.
        player.Tick(input);
        Assert.Equal(X2CornerPoint(right, fast ? 54854 : 54832, fast ? 63520 : 65213), player.Origin);
        Assert.Equal(ArmorAirDashTests.Velocity(vx, fast ? -512 : -896), player.Velocity);
        Assert.True(player.Falling);
        Assert.False(player.Landed);
        Assert.Equal(side, player.ResolvedWallContact);

        // $08:9946 requests the slide before the falling move. The slow
        // case crosses the floor, the fast case uses the slide's reach.
        player.Tick(input);
        var landing = X2CornerPoint(right, fast ? 54993 : 54968, fast ? 65376 : 65405);
        Assert.Equal(landing, player.Origin);
        Assert.Equal(ArmorAirDashTests.Velocity(vx, fast ? -576 : -960), player.Velocity);
        Assert.Equal(FixedSingle.FromSubpixels(System.Math.Abs(vx)), player.AirSpeed);
        Assert.True(player.Landed);
        Assert.True(player.WallSliding);
        Assert.Equal(side, player.WallSlideDirection);

        // $08:9BB9 and $9BC4 set the preset before $9C23 requests idle.
        player.Tick(input);
        Assert.True(player.Standing);
        Assert.Equal(landing, player.Origin);
        Assert.Equal(ArmorAirDashTests.Velocity(right ? 256 : -256, -512), player.Velocity);
        Assert.Equal(player.Physics.WalkingSpeed, player.AirSpeed);
        player.Tick(input);
        Assert.True(player.Standing);
        Assert.Equal(landing, player.Origin);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2FallCornerAcquiringBothContactsAtOnceStillUsesOrdinaryLanding(bool right)
    {
        // Gator Capsule 1788..1790. No previous side bit at $08:993C.
        var input = right ? Keys.RIGHT : Keys.LEFT;
        var player = X2FallingAtStep(right, 55665, 65306, -885, -384, input | Keys.DASH);
        player.Tick(input | Keys.DASH);
        var landing = X2CornerPoint(right, 55036, 65498);
        Assert.Equal(landing, player.Origin);
        Assert.True(player.Falling);
        Assert.True(player.Landed);
        Assert.Equal(right ? Direction.RIGHT : Direction.LEFT, player.ResolvedWallContact);
        Assert.Equal(ArmorAirDashTests.Velocity(right ? 885 : -885, -448), player.Velocity);
        player.Tick(input);
        Assert.True(player.Standing);
        Assert.Equal(landing, player.Origin);
        Assert.Equal(ArmorAirDashTests.Velocity(right ? 376 : -376, 0), player.Velocity);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2FallCornerOnePixelAboveTheSideProbeLandsOnTop(bool right)
    {
        // Start one pixel higher than the fast fall. The lower side
        // sample stops at 255, while the leading foot still reaches 256.
        var input = right ? Keys.RIGHT : Keys.LEFT;
        var player = X2FallingAtStep(right, 55483, 63008 - 256, -885, -448, input);
        player.Tick(input);
        Assert.Equal(X2CornerPoint(right, 55483 - 885, (239 << 8) + 32), player.Origin);
        Assert.True(player.Landed);
        Assert.Equal(Direction.NONE, player.ResolvedWallContact);
        Assert.False(player.WallSliding);
    }
}
