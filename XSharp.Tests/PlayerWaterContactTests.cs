using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void PlayerWaterFollowerReservesItsOwnSlotWithoutSubstitutingAnUnrelatedImage()
    {
        var player = WaterPlayer();
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)1);
        engine.UseOriginalObjectSlots = true;
        var actor = X1WaterFollower.Start(player).Target;
        Assert.Same(actor, X1WaterFollower.Start(player).Target);
        actor.NotifySpawn();
        Assert.Equal(0, actor.NativeSlot);
        Assert.Equal(1, engine.FindFreeX1SmallEffectSlot(31));
        Assert.Null(actor.CurrentAnimation);
        Assert.False(actor.Visible);
    }

    [Fact]
    public void PlayerWaterLaunchScrollBypassesTheTableForBothClocks()
    {
        var player = WaterPlayer();
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)1);
        var playerClock = typeof(Entity).GetProperty(nameof(Entity.FrameCounter))!;
        var engineClock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        for (long tick = 0; tick <= 632; tick++)
        {
            playerClock.SetValue(player, tick);
            engineClock.SetValue(engine, tick + 79);
            Assert.Equal((byte)0, engine.X1WaterTideOffset);
            Assert.Equal(416, engine.CurrentWaterSurface);
        }
    }

    [Fact]
    public void PlayerWaterLaunchImportKeepsTheLiveByteWithoutLatchingTheCameraPointer()
    {
        var player = WaterPlayer();
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)1);
        var ram = new byte[8192];
        ram[0xBA9] = 2;
        ram[0x1F2D] = 15;
        ram[0x1F2E] = 1;
        var movie = DemoMovieTests.SavedMovie(1, "|..|............|", ram, cx4Game: OriginalGame.X1);
        player.ApplyBizHawkPlayer(Assert.IsType<BizHawkStart>(movie.BizHawk), player.Origin);
        Assert.Equal(15, player.WaterReference);
        Assert.Equal((byte)15, engine.X1WaterTideOffset);
        Assert.Equal(431, engine.CurrentWaterSurface);
    }

    [Theory]
    [InlineData(0x0000, 416, 0, false)]
    [InlineData(0x0001, 417, 1, true)]
    [InlineData(0x0100, 672, 0, false)]
    [InlineData(0x0101, 673, 1, true)]
    public void PlayerWaterTideOffsetsTheImageAndBubbleProbeWhileKeepingTheMarkerFixed(
        int adjustment, int surface, byte low, bool removed)
    {
        var player = WaterPlayer();
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)1);
        var clock = typeof(Entity).GetProperty(nameof(Entity.FrameCounter))!;
        clock.SetValue(player, 47L);
        engine.World.ForegroundLayout.AddMap((128, 416), CollisionData.WATER_SURFACE);
        var splash = engine.Entities.Create<X3WaterSplash>().Target;
        splash.Origin = (136, 416);
        splash.Spawn();
        splash.NotifySpawn();
        Assert.Equal(416, engine.CurrentWaterSurface);
        Assert.Equal(416, splash.CurrentAnimation.DrawOrigin.Y.Floor());

        clock.SetValue(player, 48L);
        player.WaterReference = adjustment;
        splash.AdvanceSplash();
        Assert.Equal(surface, engine.CurrentWaterSurface);
        Assert.Equal(low, engine.X1WaterTideOffset);
        Assert.Equal(416 + low, splash.CurrentAnimation.DrawOrigin.Y.Floor());
        Assert.Equal(new Vector(136, 416), splash.Origin);

        var bubble = engine.Entities.Create<X3WaterSplash>().Target;
        bubble.Origin = (136, 421);
        bubble.Selector = 2;
        bubble.Spawn();
        bubble.NotifySpawn();
        // Motion reaches 419. $81:F1A1 masks to a byte before the
        // three-pixel probe. A zero samples the marker, one samples Y 415.
        Assert.Equal(removed, bubble.MarkedToRemove);
    }

    [Fact]
    public void PlayerWaterFollowerTracksActionChangesAndAdvancesHiddenHistory()
    {
        var follower = new X1WaterFollower();
        Assert.Equal(-1, follower.AdvancePose(PlayerState.WALK, false, true, out bool emit));
        Assert.False(emit);
        Assert.Equal(12, follower.AdvancePose(PlayerState.WALK, true, true, out emit));
        Assert.True(emit);
        Assert.Equal(12, follower.AdvancePose(PlayerState.DASH, true, true, out emit));
        Assert.False(emit);
        int[] moving = [12, 13, 14, 15, 14, 13];
        for (int i = 1; i <= 48; i++)
        {
            bool boundary = i % 4 == 0;
            Assert.Equal(moving[i / 4 % 6], follower.AdvancePose(PlayerState.DASH, true, boundary, out emit));
            Assert.Equal(boundary, emit);
        }
        int[] transition = [21, 22, 16, 17, 17];
        int[] idle = [18, 19, 20, 19];
        for (int i = 0; i < 66; i++)
        {
            int expected = i < 18 ? transition[i / 4] : idle[(i - 18) / 6 % 4];
            Assert.Equal(expected, follower.AdvancePose(PlayerState.STAND, true, true, out emit));
            Assert.False(emit);
        }
        Assert.Equal(-1, follower.AdvancePose(PlayerState.FALL, true, true, out emit));
        Assert.False(emit);
    }

    [Fact]
    public void PlayerWaterFollowerConsumesExactlyOneRandomDrawOnlyAfterItsChildGetsASlot()
    {
        var player = WaterPlayer();
        engine.UseOriginalObjectSlots = true;
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        for (int i = 0; i < 31; i++) Assert.True(slots.TryAllocate(3000 + i, out _));
        var random = new RNG(player.Random.Value);
        Assert.False(player.EmitSurfaceBubble((136, 128)));
        Assert.Equal(random.Value, player.Random.Value);
        slots.Release(3000, Vector.NULL_VECTOR);
        Assert.True(player.EmitSurfaceBubble((136, 128)));
        var bubble = Assert.Single(engine.Entities.OfType<X3WaterSplash>());
        Assert.Equal(0x83, bubble.Selector);
        Assert.Equal(new Vector(128 + (random.NextValue() & 15), 128), bubble.Origin);
        Assert.Equal(random.Value, player.Random.Value);
    }

    [Theory]
    [InlineData(CollisionData.WATER, true, false)]
    [InlineData(CollisionData.WATER_SURFACE, true, true)]
    [InlineData(CollisionData.TOP_LADDER, false, false)]
    public void PlayerWaterSurfaceContactRequiresBothWaterAndItsSurfaceFlag(
        CollisionData tile, bool underwater, bool surface)
    {
        var player = WaterPlayer();
        engine.World.ForegroundLayout.AddMap((128, 96), tile);
        player.Origin = (136, 105);
        Assert.Equal(underwater, player.WorldCollider.Underwater);
        Assert.Equal(surface, player.WorldCollider.TouchingWaterSurface);
    }

    [Theory]
    [InlineData(CollisionData.WATER, false)]
    [InlineData(CollisionData.WATER_SURFACE, true)]
    public void PlayerWaterTopLadderCannotSupplyTheSurfaceBitToAnotherTile(CollisionData water, bool surface)
    {
        var player = WaterPlayer();
        engine.World.ForegroundLayout.AddMap((128, 96), CollisionData.TOP_LADDER);
        engine.World.ForegroundLayout.AddMap((128, 112), water);
        player.Origin = (136, 111);
        Assert.True(player.WorldCollider.Underwater);
        Assert.Equal(surface, player.WorldCollider.TouchingWaterSurface);
    }

    [Theory]
    [InlineData(2, 3, 4, 5, 4, 0)]
    [InlineData(3, 0, 1, 2, 1, 0)]
    [InlineData(0x83, 0, 1, 2, 1, 0)]
    public void PlayerWaterBubbleSelectorsStartAtTheirOwnAnimationRecord(
        int selector, int first, int second, int third, int fourth, int fifth)
    {
        _ = WaterPlayer();
        for (int y = 128; y <= 224; y += 16)
            engine.World.ForegroundLayout.AddMap((128, y), CollisionData.WATER);
        var bubble = engine.Entities.Create<X3WaterSplash>().Target;
        bubble.Selector = selector;
        bubble.Origin = (136, 224);
        bubble.Spawn();
        bubble.NotifySpawn();
        int[] poses = [first, second, third, fourth, fifth];
        for (int age = 1; age <= 24; age++)
        {
            if (age > 1) bubble.AdvanceSplash();
            Assert.True(bubble.Visible);
            Assert.Equal(poses[(age - 1) / 5], bubble.CurrentAnimation.CurrentFrame);
        }
        Assert.Equal(224 - (selector switch { 2 => 48, 3 => 30, _ => 18 }), bubble.Origin.Y.Floor());
    }

    [Fact]
    public void PlayerWaterMarkerSamplesTheOpeningPositionBeforeFallingIntoTheCell()
    {
        var player = WaterPlayer();
        engine.World.ForegroundLayout.AddMap((128, 112), CollisionData.WATER_SURFACE);
        var sounds = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += sounds.Add;
        player.Origin = (136, 103);
        player.Fall();
        player.Velocity = (0, 2);
        player.Tick(Keys.NONE);
        Assert.Equal(105, player.Origin.Y.Floor());
        Assert.Empty(engine.Entities.OfType<X3WaterSplash>());
        Assert.Empty(sounds);
        player.Tick(Keys.NONE);
        var splash = Assert.Single(engine.Entities.OfType<X3WaterSplash>());
        Assert.Equal(new Vector(136, 112), splash.Origin);
        Assert.Equal(0, splash.Selector);
        Assert.Equal(0x2E, Assert.Single(sounds).Command);
    }

    [Fact]
    public void PlayerWaterFailedBreathWaitsAnotherSixtyQualifiedUpdates()
    {
        var player = WaterPlayer();
        engine.World.ForegroundLayout.AddMap((128, 96), CollisionData.WATER);
        engine.World.ForegroundLayout.AddMap((128, 112), CollisionData.WATER);
        engine.UseOriginalObjectSlots = true;
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        for (int i = 0; i < 31; i++) Assert.True(slots.TryAllocate(3000 + i, out _));
        for (int i = 0; i < 60; i++) player.Tick(Keys.NONE);
        Assert.Empty(engine.Entities.OfType<X3WaterSplash>());
        slots.Release(3000, Vector.NULL_VECTOR);
        for (int i = 0; i < 59; i++) player.Tick(Keys.NONE);
        Assert.Empty(engine.Entities.OfType<X3WaterSplash>());
        player.Tick(Keys.NONE);
        Assert.Equal(3, Assert.Single(engine.Entities.OfType<X3WaterSplash>()).Selector);
    }

    [Fact]
    public void PlayerWaterFailedMarkerLatchesWithoutCueOrDelayedSpray()
    {
        var player = WaterPlayer();
        engine.World.ForegroundLayout.AddMap((128, 112), CollisionData.WATER_SURFACE);
        var sounds = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += sounds.Add;
        engine.UseOriginalObjectSlots = true;
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        for (int i = 0; i < 31; i++) Assert.True(slots.TryAllocate(3000 + i, out _));
        player.Tick(Keys.NONE);
        slots.Release(3000, Vector.NULL_VECTOR);
        for (int i = 0; i < 32; i++) player.Tick(Keys.NONE);
        Assert.Empty(engine.Entities.OfType<X3WaterSplash>());
        Assert.Empty(sounds);
    }
}
