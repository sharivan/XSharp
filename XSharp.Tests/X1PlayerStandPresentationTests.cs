using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    public sealed class ConversationPoseOwner : Entity, IPlayerPoseEffect
    {
        internal void Prepare() => Alive = true;
        protected override Box GetHitbox() => Box.EMPTY_BOX;
        public PlayerPoseOverlay? GetPlayerPose(Player player) => new PlayerPoseOverlay("Conversation", 0);
    }

    private static byte[] StandSlot(bool held)
    {
        var slot = new byte[0x80];
        slot[1] = 2;
        slot[2] = held ? (byte)0x1E : (byte)0;
        slot[3] = held ? (byte)4 : (byte)2;
        slot[0x13] = held ? (byte)70 : (byte)10;
        slot[0x14] = held ? (byte)0x78 : (byte)0xF5;
        slot[0x15] = 0xA3;
        slot[0x50] = held ? (byte)3 : (byte)255;
        return slot;
    }

    [Fact]
    public void X1StandPresentationRestoresNeutralCellInsideTiredScript()
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        engine.HealthCapacity = 16;
        player.Health = 2;
        player.RestoreX1StandPresentation(StandSlot(false));
        var start = player.Origin;
        for (byte remaining = 10; remaining > 0; remaining--)
        {
            var expected = new Player.X1StandPose(0, remaining, "Stand", 0, 0xA3F5);
            Assert.Equal(expected, player.X1StandPresentation);
            Assert.Equal(expected, player.X1StandPresentation);
            player.Tick(Keys.NONE, true);
        }
        Assert.Equal(new Player.X1StandPose(0x1F, 10, "Tired", 0, 0xA3F8), player.X1StandPresentation);
        Assert.Equal(start, player.Origin);
    }

    [Fact]
    public void X1StandPresentationRestoresEncounterBlinkAndSuspendedFiringTimer()
    {
        var (player, owner) = PrepareMovingSupport("x1-strict");
        engine.HealthCapacity = 16;
        player.Health = 2;
        player.RestoreX1StandPresentation(StandSlot(true));
        player.BeginEncounterHold(owner);
        Assert.Equal(new Player.X1StandPose(0, 70, "Stand", 0, 0xA378), player.X1StandPresentation);
        for (int i = 0; i < 70; i++)
            player.Tick(Keys.NONE);
        Assert.Equal(new Player.X1StandPose(1, 4, "Stand", 80, 0xA37B), player.X1StandPresentation);
        player.EndEncounterHold(owner);
        Assert.Null(player.X1StandPresentation);
        for (int i = 0; i < 4; i++)
            player.Tick(Keys.NONE);
        Assert.Equal(new Player.X1StandPose(0x1E, 1, "Tired", 20, 0xA3EF), player.X1StandPresentation);
        Assert.False(player.Shooting);
    }

    [Fact]
    public void X1StandPresentationRestartsTiredScriptAfterFiring()
    {
        var shots = ObserveWeaponRequestsWithoutAllocatingEntities();
        engine.PlayerBuster = BusterProfile.X1Strict with { UseRegisteredFactories = true, SourceGame = null };
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        engine.HealthCapacity = 16;
        player.Health = 2;
        player.Tick(Keys.SHOT, true);
        Assert.Equal(new Player.X1StandPose(0x31, 2, "Shooting", 0, 0xA3E7), player.X1StandPresentation);
        player.Tick(Keys.NONE, true);
        player.Tick(Keys.NONE, true);
        Assert.Equal(new Player.X1StandPose(0x32, 2, "Shooting", 4, 0xA3EA), player.X1StandPresentation);
        for (int i = 2; i < Consts.SHOT_DURATION; i++)
            player.Tick(Keys.NONE, true);
        Assert.Single(shots);
        Assert.Equal(new Player.X1StandPose(0x1E, 1, "Tired", 20, 0xA3EF), player.X1StandPresentation);
    }

    [Fact]
    public void X1StandPresentationYieldsToCaptureAndConversationController()
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        player.Tick(Keys.NONE, true);
        Assert.NotNull(player.X1StandPresentation);
        var owner = engine.Entities.Create<ConversationPoseOwner>().Target;
        owner.Prepare();
        Assert.True(player.TryCapture(owner));
        Assert.Null(player.X1StandPresentation);
        Assert.True(player.ReleaseCapture(owner));
        player.BeginEncounterHold(owner);
        player.Tick(Keys.NONE, true);
        Assert.True(player.EncounterHeld);
        Assert.Null(player.X1StandPresentation);
    }

    [Fact]
    public void X1StandPresentationRejectsMismatchedImage()
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        var slot = StandSlot(false);
        slot[0x17] = 1;
        player.RestoreX1StandPresentation(slot);
        Assert.Null(player.X1StandPresentation);
    }

    [Fact]
    public void X1StandPresentationLeavesOtherProfilesAlone()
    {
        var other = StandingPlayer(PlayerPhysicsProfile.MegaManX2);
        other.RestoreX1StandPresentation(StandSlot(false));
        other.Tick(Keys.NONE, true);
        Assert.Null(other.X1StandPresentation);
    }
}
