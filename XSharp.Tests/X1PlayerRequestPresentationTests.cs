using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void X1RequestPresentationRetainsTheOutgoingWalkForOneControllerUpdate(bool shoot, bool drop)
    {
        ObserveWeaponRequestsWithoutAllocatingEntities();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        player.Walk(Direction.RIGHT);
        player.Tick(Keys.RIGHT | (shoot ? Keys.SHOT : Keys.NONE), true);
        player.Tick(Keys.RIGHT, true);
        Assert.Null(player.X1RequestPresentation);
        var index = player.X1WalkingPresentationIndex;
        if (drop)
            player.Origin = (72, 180);
        player.Tick(Keys.NONE, true);
        Assert.Equal(drop, player.Falling);
        Assert.Equal(!drop, player.Standing);
        var expected = new Player.X1RequestPose(shoot ? (byte)0x0D : (byte)4,
            shoot ? "ShootWalking" : "Walking", shoot ? 0 : 1);
        Assert.Equal(expected.Index, index);
        Assert.Equal(expected, player.X1RequestPresentation);
        Assert.Null(player.X1WalkingPresentationIndex);
        Assert.Null(player.X1AirPresentation);
        player.Tick(Keys.NONE, true);
        Assert.Null(player.X1RequestPresentation);
    }

    [Fact]
    public void X1RequestPresentationDoesNotAgeAShotOnWalkingRelease()
    {
        // Cars before Vile 448..450. +$50 is 15 on both the shot and
        // the idle request. It reaches 14 on the preparation request.
        var shots = ObserveWeaponRequestsWithoutAllocatingEntities();
        engine.PlayerBuster = BusterProfile.X1Strict with { UseRegisteredFactories = true, SourceGame = null };
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        player.Walk(Direction.RIGHT);
        player.Tick(Keys.RIGHT | Keys.SHOT, true);
        player.Tick(Keys.NONE, true);
        Assert.True(player.Standing);
        Assert.Equal(new Player.X1RequestPose(0x0D, "ShootWalking", 0), player.X1RequestPresentation);
        player.WalkingResumeUpdates = 0;
        player.Tick(Keys.RIGHT, true);
        Assert.True(player.PreWalking);
        Assert.Equal(new Player.X1RequestPose(0x31, "Shooting", 0), player.X1RequestPresentation);
        Assert.Single(shots);
    }

    [Fact]
    public void X1RequestPresentationKeepsIdleThenPreparationUntilEachScriptInitializes()
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        player.WalkingResumeUpdates = 0;
        player.Tick(Keys.RIGHT, true);
        Assert.True(player.PreWalking);
        Assert.Equal(new Player.X1RequestPose(0, "Stand", 0), player.X1RequestPresentation);
        for (int tick = 0; tick < 4; tick++)
        {
            player.Tick(Keys.RIGHT, true);
            Assert.Null(player.X1RequestPresentation);
        }
        player.Tick(Keys.RIGHT, true);
        Assert.True(player.WalkingOnly);
        Assert.Equal(new Player.X1RequestPose(0x51, "PreWalking", 0), player.X1RequestPresentation);
        player.Tick(Keys.RIGHT, true);
        Assert.Null(player.X1RequestPresentation);
        Assert.Equal(0, player.X1WalkingPresentationIndex);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X1RequestPresentationAppliesToPreparedJumpsOnlyInTheStrictProfile(bool strict)
    {
        var player = StandingPlayer(strict ? PlayerPhysicsProfile.MegaManXStrict : PlayerPhysicsProfile.MegaManX2);
        player.Tick(Keys.JUMP, true);
        if (strict)
            Assert.Equal(new Player.X1RequestPose(0, "Stand", 0), player.X1RequestPresentation);
        else
            Assert.Null(player.X1RequestPresentation);
        player.Tick(Keys.JUMP, true);
        Assert.Null(player.X1RequestPresentation);
    }

    [Fact]
    public void StrictX1IdleJumpKeepsTheIncomingFacingAndWalkResumeCounter()
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        player.Direction = Direction.LEFT;
        player.PushKeys(Keys.NONE);
        player.WalkingResumeUpdates = 2;
        var origin = player.Origin;

        player.Tick(Keys.RIGHT | Keys.JUMP, true);

        Assert.True(player.NormalJumping);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(new Vector(0, -player.Physics.JumpSpeed), player.Velocity);
        Assert.Equal(Direction.LEFT, player.Direction);
        Assert.Equal(2, player.WalkingResumeUpdates);
        Assert.Equal(new Player.X1RequestPose(0, "Stand", 0), player.X1RequestPresentation);
    }

    [Fact]
    public void StrictX1IdleJumpBlockedByACeilingStillProcessesTheTurnAndWalkRequest()
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        player.Direction = Direction.LEFT;
        player.PushKeys(Keys.NONE);
        player.WalkingResumeUpdates = 2;
        // A solid sprite fits directly above the standing hitbox without overlapping the floor.
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[typeof(CapsuleSolid).AssemblyQualifiedName!] = new(typeof(CapsuleSolid)) { Called = true };
        var ceiling = engine.Entities.Create<CapsuleSolid>(new
        {
            Origin = new Vector(player.Origin.X, player.Hitbox.Top - 16),
            Bounds = new Box(-16, 0, 32, 16)
        }).Target;
        ceiling.Spawn();
        ceiling.NotifySpawn();
        ceiling.PostSpawn();
        Assert.True(player.Landed && player.BlockedUp);

        player.Tick(Keys.RIGHT | Keys.JUMP, true);

        Assert.False(player.Jumping);
        Assert.Equal(Direction.RIGHT, player.Direction);
        Assert.Equal(1, player.WalkingResumeUpdates);
        Assert.True(player.WalkingOnly);
    }

    [Fact]
    public void StrictX1IdleJumpWithLockedInputCannotJumpOrTurn()
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        player.Direction = Direction.LEFT;
        player.PushKeys(Keys.NONE);
        player.InputLocked = true;
        var origin = player.Origin;

        player.Tick(Keys.RIGHT | Keys.JUMP, true);

        Assert.True(player.Standing);
        Assert.Equal(Direction.LEFT, player.Direction);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
    }
}
