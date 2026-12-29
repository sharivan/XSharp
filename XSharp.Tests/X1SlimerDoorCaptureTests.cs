using System.Reflection;
using System.Text;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Minibosses.ThunderSlimer;
using XSharp.Enemies.X1;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private static void AdvanceSeal(ThunderSlimer body, Player player)
    {
        var before = body.Control.Phase;
        body.Control.Advance(new(3104, true, true, false, player.IsCaptured, 1), () => 1, _ => 0);
        if (before == SlimerPhase.SealRoom && body.Control.Active)
            player.EndEncounterHold(body);
    }

    private SlimerProjectile PrepareSeal(Probe player)
    {
        var shot = LaunchSlime(player);
        var body = shot.Shooter;
        body.Control.Initialize(body.Origin);
        for (int i = 0; i < 40 && body.Control.Phase != SlimerPhase.SealRoom; i++)
            AdvanceSeal(body, player);
        Assert.Equal(SlimerPhase.SealRoom, body.Control.Phase);
        for (int i = 0; i < 9; i++) AdvanceSeal(body, player);
        Assert.Equal(7, body.Control.Timer);
        return shot;
    }

    [Fact]
    public void X1HeldSlimeMayReachXDuringTheSealButCannotFireThroughTheRoomLock()
    {
        var player = PrepareHeldPlayer();
        var facing = new List<Direction>();
        var requests = ObserveX1LemonRequests(x => facing.Add(x.Direction));
        var shot = PrepareSeal(player);
        var body = shot.Shooter;
        player.BeginEncounterHold(body);
        Assert.True(player.IsEncounterHeldBy(body));
        Assert.True(player.CanBeCapturedBy(shot));
        Assert.False(player.IsCaptured);
        var timer = typeof(SlimerProjectile).GetField("timer", BindingFlags.Instance | BindingFlags.NonPublic)!;
        int Remaining() => (int)timer.GetValue(shot)!;

        // $80:D24D advances the bubble before the body updates the seal.
        // The release applies to player input on the following visit.
        for (int i = 0; i <= 14; i++)
        {
            Assert.True(player.InputLocked && player.IsEncounterHeldBy(body));
            player.Tick(i == 7 ? Keys.SHOT : Keys.NONE, true);
            VisitSlime(shot);
            Assert.Same(shot, player.CaptureOwner);
            if (i == 7) Assert.Equal(114, Remaining());
            Assert.Empty(requests);
            Assert.False(player.Shooting);
            AdvanceSeal(body, player);
        }
        Assert.True(body.Control.Active && !player.InputLocked && player.IsCaptured);
        player.Tick(Keys.JUMP | Keys.SHOT, true);
        Assert.Single(requests);
        Assert.True(player.Jumping && player.Shooting);
        Assert.Equal(Direction.RIGHT, Assert.Single(facing));
        VisitSlime(shot);
        player.Tick(Keys.NONE, true);
        Assert.True(player.Falling);
        VisitSlime(shot);
        for (int i = 2; i < 9; i++)
        {
            player.Tick(Keys.NONE, true);
            VisitSlime(shot);
        }
        player.Tick(Keys.LEFT | Keys.SHOT, true);
        Assert.Equal(new[] { Direction.RIGHT, Direction.LEFT }, facing);
        Assert.Equal(2, requests.Count);
        Assert.Same(shot, player.CaptureOwner);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void X1HeldSlimeCannotBorrowAnExternalLockOrAnotherEncounter(int kind)
    {
        var player = PrepareHeldPlayer();
        var shot = PrepareSeal(player);
        var body = shot.Shooter;
        var other = engine.Entities.Create<ThunderSlimer>().Target;
        other.Alive = true;
        if (kind == 0) player.InputLocked = true;
        if (kind == 1) Assert.True(player.TryLockSceneInput(other));
        var owner = kind == 2 ? other : body;
        player.BeginEncounterHold(owner);
        Assert.True(player.IsEncounterHeldBy(owner));
        Assert.False(player.CanBeCapturedBy(shot));
        VisitSlime(shot);
        Assert.False(player.IsCaptured);
        Assert.True(player.IsEncounterHeldBy(owner));
        player.EndEncounterHold(owner);
        Assert.Equal(kind != 2, player.InputLocked);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X1HeldSlimeKeepsTheExistingInputLockMemberOnRestore(bool locked)
    {
        var player = PrepareHeldPlayer();
        player.InputLocked = locked;
        using var stream = new MemoryStream();
        using var serializer = new EngineBinarySerializer(stream);
        serializer.WriteSnapshotHeader();
        serializer.WriteObject(player, ignoreItems: true);
        Assert.Contains("XSharp.Engine.Entities.Player, XSharp/<InputLocked>k__BackingField",
            Encoding.UTF8.GetString(stream.ToArray()));
        stream.Position = 0;
        Assert.True(serializer.ReadSnapshotHeader());
        var restored = Assert.IsType<Probe>(serializer.ReadObject(ignoreItems: true));
        serializer.Resolve();
        Assert.Equal(locked, restored.InputLocked);
        Assert.False(restored.EncounterHeld);
    }
}
