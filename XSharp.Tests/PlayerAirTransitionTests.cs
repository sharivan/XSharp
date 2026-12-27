using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe PrepareAirWall(bool x3, bool left)
    {
        for (int y = 128; y < 448; y += 16)
            engine.World.ForegroundLayout.AddMap((left ? 96 : 224, y), CollisionData.SOLID);
        Probe player = engine.Entities.Create<Probe>(new { Origin = new Vector(left ? 119 : 217, 300) });
        player.Prepare(x3 ? PlayerPhysicsProfile.MegaManX3 : PlayerPhysicsProfile.MegaManX2);
        return player;
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void WallSlideWaitsForTheFirstNonRisingUpdateAtTheApex(bool x3, bool left)
    {
        var player = PrepareAirWall(x3, left);
        player.AscendingJump(16);
        var input = (left ? Keys.LEFT : Keys.RIGHT) | Keys.JUMP;
        player.PushKeys(input);
        player.PushKeys(input);
        player.Velocity = (left ? -player.Physics.WalkingSpeed : player.Physics.WalkingSpeed, FixedSingle.FromSubpixels(-83));
        player.Tick(input);
        Assert.True(player.GoingUp);
        Assert.Equal(FixedSingle.FromSubpixels(-19), player.Velocity.Y);
        player.Tick(input);
        Assert.True(player.GoingUp);
        Assert.Equal(FixedSingle.FromSubpixels(45), player.Velocity.Y);
        player.Tick(input);
        Assert.True(player.WallSliding);
        Assert.Equal(FixedSingle.FromSubpixels(64), player.Velocity.Y);
        Assert.Equal(new Player.X1RequestPose(25, "GoingUp", 0), player.MovementRequestPresentation);
        player.Tick(input);
        Assert.True(player.WallSlidePresentation is { Image: 39, Index: 0 });
    }

    [Theory]
    [InlineData(false, false, false)]
    [InlineData(false, false, true)]
    [InlineData(false, true, false)]
    [InlineData(false, true, true)]
    [InlineData(true, false, false)]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    [InlineData(true, true, true)]
    public void WallKickHoldsTheImpulseCellAndResumesTheRiseRow(bool x3, bool left, bool shot)
    {
        ObserveWeaponRequestsWithoutAllocatingEntities();
        var player = PrepareAirWall(x3, left);
        player.Fall();
        var toward = left ? Keys.LEFT : Keys.RIGHT;
        player.PushKeys(toward);
        player.PushKeys(toward);
        player.Velocity = (left ? -player.Physics.WalkingSpeed : player.Physics.WalkingSpeed, 1);
        for (int i = 0; i < 4; i++)
            player.Tick(toward);
        Assert.True(player.WallSliding);
        var held = toward | (shot ? Keys.SHOT : Keys.NONE);
        player.Tick(held);
        player.Tick(held | Keys.JUMP);
        Assert.Equal(1, player.WallJumpAge);
        Assert.True(player.WallSlidePresentation.HasValue);
        int[] expectedTicks = [3, 2, 1, 255, 255, 254, 253, 252, 251, 250, 249, 248];
        for (int age = 2; age <= 13; age++)
        {
            player.Tick(Keys.JUMP);
            Assert.Equal(age, player.WallJumpAge);
            var pose = Assert.IsType<Player.X1AirPose>(player.AirPresentation);
            Assert.Equal((shot ? 47 : 42) + (age >= 5 ? 1 : 0), pose.Image);
            Assert.Equal(expectedTicks[age - 2], pose.Ticks);
            Assert.Equal(shot ? "ShootWallJumping" : "WallJumping", pose.Sequence);
            Assert.Equal(age >= 5 ? 3 : 0, pose.Index);
        }
        player.Tick(Keys.JUMP);
        Assert.True(player.GoingUp);
        Assert.True(player.AirPresentation is { Ticks: 4, Index: 0 });
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void X3AirSteeringConsumesTheCurrentDirectionOnReleaseAndReversal(bool rise, bool left)
    {
        Probe player = engine.Entities.Create<Probe>(new { Origin = new Vector(128, 256) });
        player.Prepare(PlayerPhysicsProfile.MegaManX3);
        var hold = rise ? Keys.JUMP : Keys.NONE;
        if (rise)
            player.AscendingJump(5);
        else
            player.Fall();
        var speed = rise ? player.Physics.WalkingSpeed : player.Physics.DashSpeed;
        var toward = left ? Keys.LEFT : Keys.RIGHT;
        player.Direction = left ? Direction.LEFT : Direction.RIGHT;
        player.SetAirSpeed(speed);
        player.Velocity = (left ? -speed : speed, FixedSingle.FromSubpixels(rise ? -1043 : 768));
        player.PushKeys(hold | toward);
        player.PushKeys(hold | toward);
        var before = player.Origin;
        player.Tick(hold);
        Assert.Equal(before.X, player.Origin.X);
        Assert.Equal(FixedSingle.ZERO, player.Velocity.X);
        Assert.Equal(FixedSingle.FromSubpixels(rise ? -979 : 832), player.Velocity.Y);
        player.Tick(hold | (left ? Keys.RIGHT : Keys.LEFT));
        Assert.Equal(before.X + (left ? speed : -speed), player.Origin.X);
        Assert.Equal(left ? Direction.RIGHT : Direction.LEFT, player.Direction);
    }

    [Theory]
    [InlineData(OriginalGame.X2, false, false)]
    [InlineData(OriginalGame.X2, false, true)]
    [InlineData(OriginalGame.X3, false, false)]
    [InlineData(OriginalGame.X3, false, true)]
    [InlineData(OriginalGame.X3, true, false)]
    [InlineData(OriginalGame.X3, true, true)]
    public void AirDashRecoveryResumesAtTheLastFallingCell(OriginalGame game, bool up, bool steer)
    {
        PrepareX2Boots(game == OriginalGame.X3 ? "x3" : "x2");
        engine.EquipArmor(ArmorParts.Legs, new(game));
        var player = CapturePlayer();
        player.ApplyConsolePhysics(game == OriginalGame.X3 ? PlayerPhysicsProfile.MegaManX3 : PlayerPhysicsProfile.MegaManX2);
        player.Origin = (128, 320);
        player.ClearFloorContact();
        player.Fall();
        player.Direction = Direction.RIGHT;
        player.Tick(Keys.DASH | (up ? Keys.UP : Keys.NONE));
        Assert.True(player.AirDashing);
        Assert.Equal(up, player.ArmorAirDashState.Upward);
        player.Tick(Keys.NONE);
        Assert.True(player.RecoveringAirDash);
        for (int frame = 0; frame < 8 && player.RecoveringAirDash; frame++)
            player.Tick(steer ? Keys.RIGHT : Keys.NONE);
        Assert.False(player.RecoveringAirDash);
        player.Tick(steer ? Keys.RIGHT : Keys.NONE);
        Assert.True(player.AirPresentation is { Image: 27, Ticks: 3 });
        player.Tick(steer ? Keys.RIGHT : Keys.NONE);
        Assert.True(player.AirPresentation is { Image: 27, Ticks: 2 });
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void WallContactAndReleaseKeepTheOutgoingImageForOneUpdate(bool x3, bool left)
    {
        var player = PrepareAirWall(x3, left);
        player.Fall();
        var toward = left ? Keys.LEFT : Keys.RIGHT;
        player.PushKeys(toward);
        player.PushKeys(toward);
        player.Velocity = (left ? -player.Physics.WalkingSpeed : player.Physics.WalkingSpeed, 1);
        player.Tick(toward);
        player.Tick(toward);
        Assert.True(player.WallSliding);
        Assert.Equal(new Player.X1RequestPose(25, "GoingUp", 0), player.MovementRequestPresentation);
        for (int age = 1; age <= 10; age++)
        {
            player.Tick(toward);
            Assert.Null(player.MovementRequestPresentation);
            var cell = Assert.IsType<Player.X1RequestPose>(player.WallSlidePresentation);
            Assert.Equal(age < 6 ? 39 : 40, cell.Image);
            Assert.Equal(age < 6 ? 0 : 5, cell.Index);
            Assert.Equal(left ? Direction.LEFT : Direction.RIGHT, player.WallAtlasDirection(cell));
        }
        player.Tick(Keys.NONE);
        Assert.True(player.Falling);
        var outgoing = Assert.IsType<Player.X1RequestPose>(player.MovementRequestPresentation);
        Assert.Equal(new Player.X1RequestPose(40, "WallSliding", 5), outgoing);
        Assert.Equal(left ? Direction.LEFT : Direction.RIGHT, player.WallAtlasDirection(outgoing));
        player.Tick(Keys.NONE);
        Assert.Null(player.MovementRequestPresentation);
        Assert.True(player.AirPresentation is { Image: 25, Ticks: 3 });
    }
}
