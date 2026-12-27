using System.Text.Json;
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
    [Theory]
    [InlineData(0, 0, 80)]
    [InlineData(39, 0, 41)]
    [InlineData(81, 1, 3)]
    [InlineData(86, 2, 6)]
    [InlineData(95, 1, 1)]
    [InlineData(142, 0, 2)]
    public void X2GroundRequestHoldsTheCurrentIdleCellBeforeJumpLaunch(int frame, int image, int ticks)
    {
        using var sheet = X2LadderSheet();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2);
        player.CurrentAnimation.Start(frame);
        var origin = player.Origin;
        player.Tick(Keys.JUMP, animate: true);
        Assert.True(player.NormalJumping);
        Assert.Equal(origin, player.Origin);
        var expected = new Player.X1AirPose((byte)image, (byte)ticks, "Stand", frame);
        Assert.Equal(expected, player.X2GroundRequestPresentation);
        CheckX2StandingCell(player, sheet, "Stand", frame);

        using var stream = new MemoryStream();
        using var snapshot = new EngineBinarySerializer(stream);
        snapshot.WriteSnapshotHeader();
        snapshot.WriteObject(player, ignoreItems: true);
        stream.Position = 0;
        Assert.True(snapshot.ReadSnapshotHeader());
        var restored = Assert.IsType<Probe>(snapshot.ReadObject(ignoreItems: true));
        snapshot.Resolve();
        Assert.Equal(expected, restored.X2GroundRequestPresentation);

        player.Tick(Keys.JUMP, animate: true);
        Assert.Null(player.X2GroundRequestPresentation);
        Assert.True(player.AirPresentation is { Image: 23, Ticks: 3 });
        CheckX2StandingCell(player, sheet, "Jumping", 0);
    }

    [Fact]
    public void X2GroundRequestImmediatelyAfterLandingUsesTheNewlyInitializedStandRow()
    {
        using var sheet = X2LadderSheet();
        var player = BeginLanding(PlayerPhysicsProfile.MegaManX2);
        for (int i = 0; i < 3; i++)
            player.Tick(Keys.NONE, animate: true);
        Assert.True(player.X2LandingPresentation is { Image: 29, Ticks: 3 });
        player.Tick(Keys.JUMP, animate: true);
        Assert.True(player.X2GroundRequestPresentation is { Image: 0, Ticks: 80 });
        CheckX2StandingCell(player, sheet, "Stand", 0);
    }

    [Fact]
    public void X2GroundRequestRetainsTheOngoingShotCellUntilJumpEntry()
    {
        using var sheet = X2LadderSheet();
        engine.PlayerBuster = BusterProfile.X2;
        var shots = ObserveWeaponRequestsWithoutAllocatingEntities();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2);
        player.Tick(Keys.SHOT, animate: true);
        for (int i = 0; i < 6; i++)
            player.Tick(Keys.NONE, animate: true);
        Assert.True(player.X2StandingBusterPresentation is { Image: 50, Ticks: 2 });
        player.Tick(Keys.JUMP, animate: true);
        Assert.True(player.X2GroundRequestPresentation is { Image: 50, Ticks: 2 });
        CheckX2StandingCell(player, sheet, "Shooting", 4);
        player.Tick(Keys.JUMP, animate: true);
        Assert.Null(player.X2GroundRequestPresentation);
        Assert.True(player.AirPresentation is { Image: 32, Ticks: 3 });
        Assert.Single(shots);
    }

    [Fact]
    public void X2GroundRequestWalkingStopDefersIdleAndDownKeepsTheCurrentTimer()
    {
        using var sheet = X2LadderSheet();
        using var clip = X2LadderClip("gap-walking-stop.json");
        var source = clip.RootElement.GetProperty("cases")[1];
        foreach (var cell in source.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData)cell[2].GetInt32());

        // Start five walking updates before the first sample. This visits
        // the third walk cell with exactly one tick left on release.
        var first = source.GetProperty("trace")[0];
        Vector start = (FixedSingle.FromSubpixels(first.GetProperty("x").GetInt32() - 5 * first.GetProperty("vx").GetInt32()),
            FixedSingle.FromSubpixels(first.GetProperty("y").GetInt32()));
        engine.Camera.SetOrigin((384, start.Y + 64), false);
        Probe player = engine.Entities.Create<Probe>(new { Origin = start });
        player.Prepare(PlayerPhysicsProfile.MegaManX2);
        player.Walk(Direction.RIGHT);
        player.Origin = start;
        player.ConfirmFloorContact();
        player.PushKeys(Keys.RIGHT);
        player.PushKeys(Keys.RIGHT);
        for (int i = 0; i < 6; i++)
            player.Tick(Keys.RIGHT, animate: true);
        var origin = player.Origin;
        Assert.Equal(FixedSingle.FromSubpixels(source.GetProperty("trace")[1].GetProperty("x").GetInt32()), origin.X);
        player.Tick(Keys.NONE, animate: true);
        Assert.True(player.Standing);
        Assert.True(player.X2GroundRequestPresentation is { Image: 5, Ticks: 1 });
        Assert.Equal(0, player.CurrentAnimation.CurrentFrame);
        CheckX2StandingCell(player, sheet, "Walking", 3);
        for (int i = 1; i <= 5; i++)
        {
            player.Tick(Keys.NONE, animate: true);
            Assert.Null(player.X2GroundRequestPresentation);
            Assert.Equal(i, player.CurrentAnimation.CurrentFrame);
        }
        player.Tick(Keys.DOWN, animate: true);
        Assert.True(player.TopLadderDescending);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(5, player.CurrentAnimation.CurrentFrame);
        Assert.True(player.X2GroundRequestPresentation is { Image: 0, Ticks: 75 });
        CheckX2StandingCell(player, sheet, "Stand", 5);
        player.Tick(Keys.DOWN, animate: true);
        Assert.Null(player.X2GroundRequestPresentation);
        CheckX2StandingCell(player, sheet, "TopLadderDescending", 0);
    }

    [Fact]
    public void X2GroundRequestEnteringLadderDescentRetainsTheShotClock()
    {
        using var sheet = X2LadderSheet();
        using var clip = X2LadderClip("gap-shooting-ladder-descent.json");
        foreach (var cell in clip.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData)cell[2].GetInt32());
        var first = clip.RootElement.GetProperty("trace")[0];
        engine.PlayerBuster = BusterProfile.X2;
        var shots = ObserveWeaponRequestsWithoutAllocatingEntities();
        var player = FallingPlayer(first, PlayerPhysicsProfile.MegaManX2);
        player.SetStandState();
        player.ConfirmFloorContact();
        player.Tick(Keys.SHOT, animate: true);
        for (int i = 0; i < 3; i++)
            player.Tick(Keys.NONE, animate: true);
        Assert.True(player.X2StandingBusterPresentation is { Image: 49, Ticks: 1 });
        player.Tick(Keys.DOWN, animate: true);
        Assert.True(player.TopLadderDescending);
        Assert.Equal(3, player.CurrentAnimation.CurrentFrame);
        Assert.True(player.X2GroundRequestPresentation is { Image: 49, Ticks: 1 });
        CheckX2StandingCell(player, sheet, "Shooting", 3);
        player.Tick(Keys.DOWN, animate: true);
        Assert.False(player.Shooting);
        Assert.Null(player.X2GroundRequestPresentation);
        Assert.Single(shots);
    }
}
