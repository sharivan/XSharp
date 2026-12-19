using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void RegisterBleckerRoom()
    {
        Prepare(typeof(Blecker));
        var type = typeof(BleckerSpotlight);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new PrecacheAction(type) { Called = true };
        engine.Content.RegisterModule(new X2EnemiesModule());
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((128, 128), false);
    }

    private T SpawnBleckerPlacement<T>(ushort id, ushort placement, Vector origin) where T : Sprite
    {
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, id, engine, placement, origin, out var actor));
        var sprite = Assert.IsType<T>(actor);
        if (!sprite.Spawning)
            sprite.Spawn();
        sprite.NotifySpawn();
        sprite.PostSpawn();
        return sprite;
    }

    [Fact]
    public void BleckerSpotlightAndSuspendedBlockReceiveTheStageFiveAlarmThroughTheRegistry()
    {
        RegisterBleckerRoom();
        // Stage 05, $29:E5E9 and $29:E5F1. No manual alarm is injected.
        engine.Camera.SetOrigin((832, 352), false);
        var player = Target();
        player.Origin = (710, 376);
        var block = SpawnBleckerPlacement<Blecker>(0x37, 0, (784, 287));
        var light = SpawnBleckerPlacement<BleckerSpotlight>(0x55, 0, (825, 376));
        TickBlecker(light);
        TickBlecker(block);
        Assert.Equal(new Vector(826, 376), light.Origin);
        Assert.Equal(BleckerPhase.Suspended, block.Phase);
        player.Origin = (827, 376);
        TickBlecker(light);
        Assert.True(BleckerSpotlight.AlarmRaised(engine));
        TickBlecker(block);
        Assert.Equal(BleckerPhase.Releasing, block.Phase);
        TickBlecker(block);
        Assert.Equal(BleckerPhase.Falling, block.Phase);
        Assert.Equal(new Vector(0, -2), block.Velocity);
        Assert.False(block.AlarmActive);
        Assert.Equal(new Vector(827, 376), light.Origin);
    }

    [Theory]
    [InlineData(0, 1, 0, 85)]
    [InlineData(1, 1, 0, 74)]
    [InlineData(2, 1.5, 0, 39)]
    [InlineData(3, 1, 0, 67)]
    [InlineData(4, 1.5, 0, 40)]
    [InlineData(5, 1, 0, 58)]
    [InlineData(6, 1.5, 0, 45)]
    [InlineData(7, 0, -1.5, 32)]
    [InlineData(8, 0, -2, 29)]
    [InlineData(9, 2, 0, 39)]
    public void BleckerSpotlightReversesAfterHalfThenFullSweep(int route, double dx, double dy, int period)
    {
        RegisterBleckerRoom();
        var light = SpawnBleckerPlacement<BleckerSpotlight>(0x55, (ushort) route, (100, 112));
        int half = period / 2;
        TickBlecker(light, half - 1);
        Assert.Equal(new Vector(dx, dy), light.Velocity);
        TickBlecker(light);
        Assert.Equal(new Vector(100 + half * dx, 112 + half * dy), light.Origin);
        Assert.Equal(new Vector(-dx, -dy), light.Velocity);
        TickBlecker(light, period - 1);
        Assert.Equal(new Vector(-dx, -dy), light.Velocity);
        TickBlecker(light);
        Assert.Equal(new Vector(dx, dy), light.Velocity);
        Assert.Equal(new Vector(100 + (half - period) * dx, 112 + (half - period) * dy), light.Origin);
    }

    [Fact]
    public void BleckerSpotlightTestsThePlayerTileAndIncludesBothContactEdges()
    {
        var light = new Vector(80, 80);
        Assert.True(BleckerSpotlight.Touches(light, new Box(96, 96, 10, 10)));
        Assert.True(BleckerSpotlight.Touches(light, new Box(54, 54, 10, 10)));
        Assert.False(BleckerSpotlight.Touches(light, new Box(97, 96, 10, 10)));
        Assert.False(BleckerSpotlight.Touches(light, new Box(54, 53, 10, 10)));

        RegisterBleckerRoom();
        Floor();
        var player = Target();
        player.Origin = (111, 100);
        engine.World.ForegroundLayout.AddMap((96, 96), CollisionData.UNKNOW0F);
        var actor = SpawnBleckerPlacement<BleckerSpotlight>(0x55, 0, (117, 100));
        TickBlecker(actor);
        Assert.False(BleckerSpotlight.AlarmRaised(engine));
        player.Origin = (112, 100);
        TickBlecker(actor);
        Assert.True(BleckerSpotlight.AlarmRaised(engine));
        actor.Kill();
        Assert.False(BleckerSpotlight.AlarmRaised(engine));
    }

    [Fact]
    public void BleckerSpotlightFreezesSweepsUntilRecoveryAndClearsTheSharedAlarm()
    {
        RegisterBleckerRoom();
        var player = Target();
        var light = SpawnBleckerPlacement<BleckerSpotlight>(0x55, 0, (149, 100));
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        TickBlecker(light);
        Assert.True(BleckerSpotlight.AlarmRaised(engine));
        player.Origin = (20, 20);
        for (int i = 1; i <= 129; i++)
        {
            requests.Clear();
            TickBlecker(light);
            Assert.Equal(i < 129, BleckerSpotlight.AlarmRaised(engine));
            Assert.Equal(new Vector(150, 100), light.Origin);
            if (i is 18 or 50 or 82 or 114)
            {
                var request = Assert.Single(requests);
                Assert.Equal(0x7A, request.Command);
                Assert.Equal("Overlay-5B", request.Context);
            }
            else
                Assert.Empty(requests);
        }
        TickBlecker(light);
        Assert.Equal(new Vector(151, 100), light.Origin);
    }

    [Fact]
    public void BleckerSpotlightRaisesTheAlarmForLateReceiversAndFirstRecoveryClearsIt()
    {
        RegisterBleckerRoom();
        var player = Target();
        var first = SpawnBleckerPlacement<BleckerSpotlight>(0x55, 0, (149, 100));
        TickBlecker(first, 31);
        var second = SpawnBleckerPlacement<BleckerSpotlight>(0x55, 0, (149, 100));
        TickBlecker(second);
        var late = SpawnBleckerPlacement<Blecker>(0x37, 0, (90, 70));
        TickBlecker(late);
        Assert.Equal(BleckerPhase.Releasing, late.Phase);
        player.Origin = (20, 20);
        TickBlecker(first, 98);
        TickBlecker(second, 98);
        Assert.True(BleckerSpotlight.AlarmRaised(engine));
        TickBlecker(first);
        Assert.False(BleckerSpotlight.AlarmRaised(engine));
        TickBlecker(second);
        Assert.False(BleckerSpotlight.AlarmRaised(engine));
        Assert.Equal(new Vector(150, 100), second.Origin);
    }

    [Fact]
    public void BleckerSpotlightAutomaticPlacementBypassesOverlapAndRetiresAtTheExit()
    {
        RegisterBleckerRoom();
        var player = Target();
        var automatic = SpawnBleckerPlacement<BleckerSpotlight>(0x55, 0x80, (100, 100));
        player.Origin = (800, 100);
        TickBlecker(automatic);
        Assert.True(BleckerSpotlight.AlarmRaised(engine));
        Assert.Equal(Vector.NULL_VECTOR, automatic.Velocity);
        player.Origin = (0x1BBF, 100);
        TickBlecker(automatic);
        Assert.False(automatic.MarkedToRemove);
        player.Origin = (0x1BC0, 100);
        TickBlecker(automatic);
        Assert.True(automatic.MarkedToRemove);
        Assert.False(BleckerSpotlight.AlarmRaised(engine));
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, 0x55, engine, 10, (100, 100), out var invalid));
        Assert.Null(invalid);
    }
}
