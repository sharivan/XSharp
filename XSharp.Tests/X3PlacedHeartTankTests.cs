using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (HeartTank Heart, Player Player, SnesObjectPoolController Slots) PlaceX3Heart(
        bool fullPool = false, bool nativeProfile = true, int capacity = 20)
    {
        PrepareEventSpawning();
        Floor();
        engine.UseOriginalObjectSlots = engine.UpdatePlayerPhysicsBeforeActors = true;
        engine.PlayerProfile = nativeProfile ? PlayerProfile.X3 : PlayerProfile.Custom;
        var level = new Moq.Mock<XSharp.Engine.IO.IRomLevelRuntime>();
        level.SetupGet(r => r.Type).Returns((byte)OriginalGame.X3);
        Set("mmx", level.Object);
        engine.HealthCapacity = capacity;
        var player = Target();
        player.Health = 20;
        player.Origin = (20, 160);
        PrepareFacingSprite<HeartTank>("X Weapons", "HeartTank", 44);
        var slots = SnesObjectPoolController.X3StageObjects(engine);
        var ram = new byte[8192];
        ram[0x1518 + 7] = 0xE8;
        ram[0x1518 + 28] = 0x24;
        ram[0x1518 + 29] = 0xFF;
        slots.Pool.RestoreVacantRecords(ram);
        if (fullPool)
            for (int i = 0; i < slots.Capacity; i++)
                Assert.True(slots.Pool.TryAllocate(2000 + i, out _));

        // Catfish stage event 60, translated by (-1600, -1280).
        HeartTank heart = engine.AddHeartTank((152, 184));
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        return (heart, player, slots);
    }

    [Theory]
    [InlineData(CollisionData.SOLID)]
    [InlineData(CollisionData.LETHAL_SPIKE)]
    [InlineData(CollisionData.NON_LETHAL_SPIKE)]
    [InlineData(CollisionData.LAVA)]
    public void X3HeartTankReusesTheItemSlotAndRetainsTheContactPoseUntilTheNextVisit(CollisionData floor)
    {
        var (heart, player, slots) = PlaceX3Heart();
        // Catfish 49 reads $3F at the center probe, directly below the
        // pickup. The two outer probes also fall in the same translated cell.
        engine.World.ForegroundLayout.AddMap((144, 192), floor);
        Assert.True(heart.Alive);
        Assert.Equal(0x1518, heart.CameraEventSlotAddress);
        Assert.False(slots.Pool.IsVacant(0));
        var fading = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!;
        if (fading.GetValue(engine) == null)
            fading.SetValue(engine, Activator.CreateInstance(fading.PropertyType));
        if (engine.RNG == null)
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG());

        for (int frame = 46; frame <= 113; frame++)
        {
            if (frame == 113)
                player.Origin = new Vector(FixedSingle.FromSubpixels(37559), FixedSingle.FromSubpixels(40815));
            TickRecoveryActor(heart);
            int y = frame switch
            {
                46 or 47 => 184 * 256 + 0xE8,
                48 => 185 * 256 + 0x1F,
                49 => 183 * 256 + 0x56,
                _ => 183 * 256 + 0xC4
            };
            int speed = frame switch { 46 => 220, 47 or 48 => 0, 49 => 55, _ => 110 };
            Assert.Equal(FixedSingle.FromSubpixels(y), heart.Origin.Y);
            Assert.Equal(FixedSingle.FromSubpixels(speed), heart.Velocity.Y);
            Assert.Equal((byte?)0, heart.ReleasedQueue);
            Assert.Equal(new Box(heart.Origin, (-6, -8), (6, 8)), heart.Hitbox);
            Assert.Equal(new Vector(0, 8), heart.CurrentAnimation.Offset);
            Assert.Equal(frame != 47, heart.Visible);
            Assert.False(heart.Collected);
        }

        int pose = heart.CurrentAnimation.CurrentFrame;
        player.Origin = new Vector(FixedSingle.FromSubpixels(37559), FixedSingle.FromSubpixels(42095));
        TickRecoveryActor(heart);
        Assert.True(heart.Collected && heart.Visible && engine.Freezing);
        Assert.Equal(pose, heart.CurrentAnimation.CurrentFrame);
        var screen = typeof(BaseEngine).GetMethod("HandleScreenEffects", BindingFlags.Instance | BindingFlags.NonPublic)!;
        for (int frame = 115; frame <= 203; frame++)
        {
            engine.BeginEntityUpdateFrame();
            screen.Invoke(engine, null);
            if (!engine.Freezing) TickRecoveryActor(heart);
            Assert.False(heart.MarkedToRemove || heart.Visible);
            Assert.False(slots.Pool.IsVacant(0));
            Assert.Equal(pose, heart.CurrentAnimation.CurrentFrame);
            Assert.Equal(frame < 198 ? 20 : frame < 202 ? 21 : 22, (int)player.Health);
            Assert.Equal((int)player.Health, engine.HealthCapacity);
            Assert.Equal(frame < 203, engine.Freezing);
            Assert.Equal(frame == 203, engine.IsPlayerUpdateHeld(player));
        }
        TickRecoveryActor(heart);
        Assert.True(heart.MarkedToRemove);
        Assert.True(slots.Pool.IsVacant(0));
    }

    [Fact]
    public void X3HeartTankDoesNotBypassAFullItemPool()
    {
        var (heart, _, _) = PlaceX3Heart(fullPool: true);
        Assert.False(heart.Alive || heart.Spawning);
    }

    [Fact]
    public void X3HeartTankPlacementLeavesCustomPlayersOnTheSharedPath()
    {
        var (heart, _, slots) = PlaceX3Heart(nativeProfile: false);
        Assert.Equal(0, heart.CameraEventSlotAddress);
        Assert.Null(heart.ReleasedQueue);
        Assert.Equal(new Vector(152, 184), heart.Origin);
        Assert.True(slots.Pool.IsVacant(0));
    }

    [Fact]
    public void X3HeartTankAtCapacityRetiresOnTheFollowingVisitWithoutAHold()
    {
        var (heart, player, slots) = PlaceX3Heart(capacity: 32);
        for (int tick = 0; tick < 5; tick++) TickRecoveryActor(heart);
        player.Origin = heart.Origin;
        TickRecoveryActor(heart);
        Assert.True(heart.Collected);
        Assert.False(heart.MarkedToRemove || engine.Freezing);
        Assert.False(slots.Pool.IsVacant(0));
        TickRecoveryActor(heart);
        Assert.True(heart.MarkedToRemove);
        Assert.True(slots.Pool.IsVacant(0));
        Assert.Equal(20, (int)player.Health);
        Assert.Equal(32, engine.HealthCapacity);
    }
}
