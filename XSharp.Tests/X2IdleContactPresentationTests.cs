using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false, 0)]
    [InlineData(false, 3)]
    [InlineData(false, 4)]
    [InlineData(true, 0)]
    [InlineData(true, 2)]
    [InlineData(true, 4)]
    public void X2IdleContactPreservesTheOutgoingWalkOrSlideAndItsOwnShotClock(bool slide, int fireAt)
    {
        using var sheet = X2LadderSheet();
        engine.PlayerBuster = BusterProfile.X2;
        var shots = ObserveWeaponRequestsWithoutAllocatingEntities();
        using var clip = X2LadderClip(slide ? "stag-platform-contact.json" : "stag-right-floor-probe.json");
        foreach (var cell in clip.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData)cell[2].GetInt32());

        var trace = clip.RootElement.GetProperty(slide ? "wall_floor_touch_trace" : "blocked_landing_trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        player.SetAirSpeed(player.Physics.DashSpeed);
        player.AscendingJump(slide ? 8 : 11);
        // Keep the same terrain and motion. Vary only the firing edge.
        for (int i = 1; i <= 4; i++)
        {
            var row = trace[i];
            player.Tick(Input(row) | (i == fireAt ? Keys.SHOT : Keys.NONE), true);
            Assert.Equal(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()), player.Origin.X);
            Assert.Equal(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()), player.Origin.Y);
            Assert.Equal(FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()), player.Velocity.X);
            Assert.Equal(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()), player.Velocity.Y);
            if (i == 3)
                Assert.Equal(slide, player.WallSliding);
        }
        Assert.True(player.Standing);
        bool firing = fireAt != 0;
        Assert.Equal(firing, player.Shooting);
        byte image = (byte)(slide ? firing ? 0x2C : 0x27 : firing ? 0x0D : 3);
        byte ticks = (byte)(slide ? 5 : firing ? 3 : 2);
        string sequence = slide ? firing ? "ShootWallSliding" : "WallSliding" : firing ? "ShootWalking" : "Walking";
        var request = new Player.X1RequestPose(image, sequence, 0);
        Assert.Equal(request, player.MovementRequestPresentation);
        Assert.Equal(ticks, player.X2MovementRequestTicks);
        Assert.Null(player.X2StandingBusterPresentation);
        if (slide)
            Assert.Null(player.X2GroundRequestPresentation);
        else
            Assert.Equal(new Player.X1AirPose(image, ticks, sequence, 0), player.X2GroundRequestPresentation);
        CheckX2StandingCell(player, sheet, sequence, 0);
        var restored = RestoreX2Clock(player);
        Assert.Equal(request, restored.MovementRequestPresentation);
        Assert.Equal(ticks, restored.X2MovementRequestTicks);

        player.Tick(Keys.NONE, true);
        Assert.True(player.Standing);
        Assert.Null(player.MovementRequestPresentation);
        if (!firing)
        {
            Assert.Empty(shots);
            Assert.Equal(1, player.CurrentAnimation.CurrentFrame);
            player.Tick(Keys.JUMP, true);
            Assert.True(player.X2GroundRequestPresentation is { Image: 0, Ticks: 79 });
            return;
        }

        Assert.Single(shots);
        Assert.True(player.X2StandingBusterPresentation is { Image: 49, Ticks: 4 });
        // $9BEA consumed one tick before the slide saw the floor.
        // $97F7 saw the wall before the first walking tick.
        int remaining = Consts.SHOT_DURATION - (4 - fireAt) - (slide ? 1 : 0);
        for (int i = 1; i < remaining; i++)
            player.Tick(Keys.NONE, true);
        Assert.True(player.Shooting);
        player.Tick(Keys.NONE, true);
        Assert.False(player.Shooting);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void X2IdleContactJumpReadsTheNewlyBoundFiringCell(bool blocked, bool idleTick)
    {
        using var sheet = X2LadderSheet();
        engine.PlayerBuster = BusterProfile.X2;
        var shots = ObserveWeaponRequestsWithoutAllocatingEntities();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2);
        player.Walk(Direction.RIGHT);
        player.Tick(Keys.RIGHT | Keys.SHOT, true);
        if (blocked)
            player.ResolvedWallContact = Direction.RIGHT;
        player.Tick(blocked ? Keys.RIGHT : Keys.NONE, true);
        Assert.True(player.Standing);
        Assert.True(player.X2GroundRequestPresentation is { Sequence: "ShootWalking" });
        if (idleTick)
        {
            player.Tick(Keys.NONE, true);
            Assert.True(player.X2StandingBusterPresentation is { Image: 49, Ticks: 4 });
        }
        var origin = player.Origin;
        player.Tick(Keys.JUMP, true);
        Assert.True(player.NormalJumping);
        Assert.Equal(origin, player.Origin);
        var idle = new Player.X1AirPose(49, (byte)(idleTick ? 4 : 5), "Shooting", 0);
        Assert.Equal(idle, player.X2GroundRequestPresentation);
        Assert.Equal(idle, RestoreX2Clock(player).X2GroundRequestPresentation);
        CheckX2StandingCell(player, sheet, "Shooting", 0);
        player.Tick(Keys.JUMP, true);
        Assert.True(player.AirPresentation is { Image: 32, Ticks: 3 });
        Assert.Single(shots);
    }

    [Theory]
    [InlineData(false, 5, 40, 5)]
    [InlineData(true, 11, 41, 11)]
    public void X2IdleContactUsesTheOriginalWallSideWhenTheLastSlideTickExpiresTheShot(
        bool left, int age, byte image, int index)
    {
        using var sheet = X2LadderSheet();
        engine.PlayerBuster = BusterProfile.X2;
        ObserveWeaponRequestsWithoutAllocatingEntities();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2, Keys.NONE);
        for (int i = 0; i < Consts.SHOT_DURATION; i++)
            player.Tick(i == 0 ? Keys.SHOT : Keys.NONE, true);
        Assert.True(player.Shooting);
        var wall = left ? Direction.LEFT : Direction.RIGHT;
        player.Direction = wall;
        player.Slide(wall);
        player.ConfirmFloorContact();
        player.ResolvedWallContact = wall;
        typeof(Player).GetField("wallSlideFrameCounter", BindingFlags.NonPublic | BindingFlags.Instance)!
            .SetValue(player, age);
        player.Tick(left ? Keys.LEFT : Keys.RIGHT, true);
        Assert.True(player.Standing);
        Assert.False(player.Shooting);
        Assert.Equal(wall.Oposite(), player.Direction);
        var slide = new Player.X1RequestPose(image, "WallSliding", index);
        Assert.Equal(slide, player.MovementRequestPresentation);
        Assert.Equal((byte)6, player.X2MovementRequestTicks);
        Assert.Equal(wall, player.WallAtlasDirection(slide));
        CheckX2StandingCell(player, sheet, slide.Sequence, slide.Index);
        player.Tick(Keys.NONE, true);
        Assert.Null(player.MovementRequestPresentation);
        Assert.Equal(1, player.CurrentAnimation.CurrentFrame);
    }
}
