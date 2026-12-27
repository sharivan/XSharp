using Moq;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using Xunit;
using Body = XSharp.Bosses.X2.BubbleCrabControl;
using Move = XSharp.Bosses.X2.BubbleCrabControl.Action;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(true, false, false)]
    [InlineData(false, true, false)]
    [InlineData(false, false, true)]
    public void X2BubbleCrabJumpsAfterGuardWhenAllOverlapsWereRejected(bool god, bool invincible, bool noClip)
    {
        var player = PrepareGigaPlayer();
        engine.PlayerGodMode = god;
        if (invincible) player.MakeInvincible(60);
        player.NoClip = noClip;
        var (body, host, room) = PrepareCrabGuard(player);
        var claws = new Body.Receiver(body.X, body.Y, false, true, false, 32, 8, 3);
        Assert.True(BubbleCrabContact.Overlaps(claws, player.Hitbox));

        for (int i = 0; i < 29; i++) body.Advance(room, host);
        Assert.Equal(Move.Guard, body.Current);
        Assert.Equal(1, body.Timer);
        body.Advance(room, host);
        Assert.Equal(16, player.Health.Floor());
        Assert.Equal(Move.GuardJump, body.Current);
        body.Advance(room, host);
        Assert.True(body.Expanded);
        Assert.True(body.Flight);
        Assert.Equal(8, body.Animation);
    }

    [Theory]
    [InlineData(4, Move.Guard)]
    [InlineData(-23, Move.Guard)]
    [InlineData(23, Move.Guard)]
    [InlineData(-24, Move.Decide)]
    [InlineData(24, Move.Decide)]
    public void X2BubbleCrabRechecksDistanceOnTheLastGuardJumpLandingTick(int dx, Move expected)
    {
        var player = PrepareGigaPlayer();
        engine.PlayerGodMode = true;
        var (body, host, room) = PrepareCrabGuard(player);
        for (int i = 0; i < 30; i++) body.Advance(room, host);
        Assert.Equal(Move.GuardJump, body.Current);

        // Stay close through landing. The last landing marker returns to
        // Decide before the same update's proximity check at $07:C2B7.
        for (int i = 0; i < 120 && !(body.Substate == 8 && body.Marker); i++)
            body.Advance(room, host);
        Assert.Equal(Move.GuardJump, body.Current);
        Assert.Equal(8, body.Substate);
        Assert.True(body.Marker);
        Assert.Equal(0, body.Horizontal);

        player.Origin = (325 + dx, 256);
        body.Advance(room with { PlayerX = (ushort)(325 + dx) }, host);
        Assert.Equal(expected, body.Current);
        Assert.Equal(0, body.Substate);
        Assert.Equal(16, player.Health.Floor());
    }

    [Theory]
    [InlineData(21, Move.Guard)]
    [InlineData(24, Move.Decide)]
    public void X2BubbleCrabOneAcceptedHitSurvivesRecoilAndChecksProximityAgain(int distance, Move expected)
    {
        var player = PrepareGigaPlayer();
        var (body, host, room) = PrepareCrabGuard(player);
        Assert.Equal(14, player.Health.Floor()); // The X2 body piece reduces 3 to 2.
        Assert.True(player.TakingDamage);
        Assert.False(host.TouchPlayer(new(body.X, body.Y, false, true, false, 32, 8, 3)));

        for (int i = 0; i < 29; i++) body.Advance(room, host);
        Assert.Equal(1, body.Timer);
        player.Origin = (325 - distance, 256);
        body.Advance(room with { PlayerX = (ushort)(325 - distance) }, host);
        Assert.Equal(expected, body.Current);
        Assert.Equal(0, body.Substate);
        Assert.Equal(14, player.Health.Floor());
    }

    private static (Body Body, Body.IHost Host, Body.Input Room) PrepareCrabGuard(Player player)
    {
        var crab = new BubbleCrab { Alive = true };
        var body = crab.Control;
        var room = new Body.Input(256, 0, 304, 208, 1);
        var host = new Mock<Body.IHost>();
        host.Setup(h => h.Resolve(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(),
            It.IsAny<short>(), It.IsAny<bool>())).Returns(new Body.Terrain(325 << 8, 256 << 8, 4));
        host.Setup(h => h.TouchPlayer(It.IsAny<Body.Receiver>()))
            .Returns((Body.Receiver r) => ((Body.IHost)crab).TouchPlayer(r));
        for (int i = 0; i < 400 && body.State != Body.Phase.Battle; i++) body.Advance(room, host.Object);
        Assert.Equal(Body.Phase.Battle, body.State);

        // At 21 horizontal pixels X can trigger guard while still above the claws.
        player.Origin = (304, 160);
        body.Advance(room, host.Object);
        Assert.Equal(Move.Guard, body.Current);
        Assert.Equal(16, player.Health.Floor());
        player.Origin = (304, 256);
        body.Advance(room, host.Object);
        Assert.True(body.Expanded);
        Assert.Equal(30, body.Timer);
        return (body, host.Object, room);
    }

    [Fact]
    public void X2BubbleCrabMountedContactUsesTheVehicleReceiverEvenWhenTheRiderIsInvincible()
    {
        var (player, vehicle) = EjectPlayer(PlayerPhysicsProfile.MegaManX2, 0);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        vehicle.Origin = player.Origin;
        vehicle.Health = 8;
        Assert.True(player.MountVehicle(vehicle));
        Assert.True(player.Invincible);
        Body.IHost host = new BubbleCrab { Alive = true };
        var claws = new Body.Receiver(277 << 8, 256 << 8, false, true, false, 32, 8, 3);
        Assert.True(host.TouchPlayer(claws));
        Assert.Equal(5, vehicle.Health.Floor());
        vehicle.MakeInvincible(60);
        Assert.False(host.TouchPlayer(claws));
        Assert.Equal(5, vehicle.Health.Floor());
        Assert.Equal(16, player.Health.Floor());
    }
}
