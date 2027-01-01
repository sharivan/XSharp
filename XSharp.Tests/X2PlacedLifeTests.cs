using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private SnesObjectPoolController PrepareLifePlacement(OriginalGame game = OriginalGame.X2,
        bool originalSlots = true, PlayerProfile? profile = null)
    {
        PrepareEventSpawning();
        Floor();
        engine.UseOriginalObjectSlots = originalSlots;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        engine.PlayerProfile = profile ?? PlayerProfile.X2;
        PrepareMovieInventory(game);
        var player = Target();
        player.Health = 16;
        player.Origin = (192, 176);
        PrepareFacingSprite<LifeUp>("X Weapons", "LifeUp", 8);
        return SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16);
    }

    private LifeUp PlaceLife()
    {
        var item = engine.AddLifeUp((128, 176));
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        return item;
    }

    [Fact]
    public void X2PlacedLifeReservesOnceInColumnOrderEvenWhenTheNextStripRevisitsTheMarker()
    {
        var slots = PrepareLifePlacement();
        var last = engine.AddLifeUp((272, 16));
        var earlier = engine.AddLifeUp((240, 16));
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        engine.Camera.SetOrigin(128, 177, false);
        Assert.Equal(49, engine.Camera.Top.Floor());
        scanner.OnCameraUpdated(); // Both are one pixel above the initial population.
        Assert.False(last.Spawning || earlier.Spawning);
        engine.Camera.SetOrigin(128, 176, false);
        scanner.OnCameraUpdated();
        Assert.Equal(0x1518, earlier.CameraEventSlotAddress);
        Assert.Equal(0x1548, last.CameraEventSlotAddress);
        Assert.Equal((byte)0, earlier.ReleasedQueue);
        Assert.Equal((byte)0, last.ReleasedQueue);
        LadderGapPhysicsTests.CheckX2EffectOrder([earlier, last, engine.Player]);
        engine.Camera.SetOrigin(129, 175, false);
        scanner.OnCameraUpdated();
        Assert.Equal(14, slots.Pool.FreeCount);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2PlacedLifeReservesTheFirstVacancyAndInheritsMotionUntilLaunch(bool ceiling)
    {
        var slots = PrepareLifePlacement();
        var ram = new byte[8192];
        var row = ram.AsSpan(0x1548, 48);
        row[4] = 19;
        row[7] = 11;
        row[0x2B] = ceiling ? (byte)8 : (byte)0;
        BinaryPrimitives.WriteInt16LittleEndian(row[26..], -56);
        BinaryPrimitives.WriteInt16LittleEndian(row[28..], -390);
        slots.Pool.RestoreVacantRecords(ram);
        Assert.True(slots.Pool.TryAllocate(1000, out _));

        var item = PlaceLife();
        Assert.True(item.Spawning);
        Assert.False(item.Alive);
        Assert.Equal(0x1548, item.CameraEventSlotAddress);
        Assert.True(slots.Pool.TryGetOwnedSlot(item.Index, out var slot));
        Assert.Equal(0x1548, slot.Address);
        Assert.Null(MovieSceneActors.Describe(OriginalGame.X1, item));
        Assert.Null(MovieSceneActors.Describe(OriginalGame.X3, item));
        var position = new Vector(FixedSingle.FromSubpixels(128 * 256 + 19), FixedSingle.FromSubpixels(176 * 256 + 11));
        var speed = new Vector(FixedSingle.FromSubpixels(-56), FixedSingle.FromSubpixels(390));
        Assert.Equal(position, item.Origin);
        Assert.Equal(speed, item.Velocity);
        engine.CompleteGameplaySpawns();

        TickRecoveryActor(item); // $01:D91D
        Assert.Equal(position, item.Origin);
        Assert.Equal(speed, item.Velocity);
        Assert.True(item.Visible);
        TickRecoveryActor(item); // $01:D964
        Assert.Equal(position, item.Origin);
        Assert.Equal(Vector.NULL_VECTOR, item.Velocity);
        Assert.False(item.Visible);
        TickRecoveryActor(item); // $01:D982
        Assert.Equal(position + (0, FixedSingle.FromSubpixels(ceiling ? 0 : 55)), item.Origin);
        Assert.Equal(Vector.NULL_VECTOR, item.Velocity);
        Assert.Equal(!ceiling, item.Visible);
        Assert.Equal(0, item.CurrentAnimation.CurrentFrame);
    }

    [Fact]
    public void X2PlacedLifeDoesNotBypassAFullStageBank()
    {
        var slots = PrepareLifePlacement();
        for (int i = 0; i < slots.Capacity; i++)
            Assert.True(slots.Pool.TryAllocate(1000 + i, out _));
        var item = PlaceLife();
        Assert.False(item.Spawning);
        Assert.False(item.Alive);
        Assert.Equal(0, item.CameraEventSlotAddress);
        Assert.Equal(0, slots.Pool.FreeCount);
    }

    [Theory]
    [InlineData(OriginalGame.X1, true, false)]
    [InlineData(OriginalGame.X3, true, false)]
    [InlineData(OriginalGame.X2, false, false)]
    [InlineData(OriginalGame.X2, true, true)]
    public void X2PlacedLifeKeepsOtherGamesAndNonNativeModesOutOfTheItemBank(
        OriginalGame game, bool originalSlots, bool alternatePlayer)
    {
        var slots = PrepareLifePlacement(game, originalSlots, alternatePlayer ? PlayerProfile.X1 : PlayerProfile.X2);
        int free = slots.Pool.FreeCount;
        var item = PlaceLife();
        Assert.True(item.Spawning);
        Assert.Equal(0, item.CameraEventSlotAddress);
        Assert.Null(MovieSceneActors.Describe(OriginalGame.X2, item));
        Assert.Equal(free, slots.Pool.FreeCount);
    }

    [Fact]
    public void X2PlacedLifeLeavesDynamicDropsOnTheirOwnPath()
    {
        var slots = PrepareLifePlacement();
        var drop = engine.DropLifeUp((128, 176), Consts.ITEM_DURATION_FRAMES);
        Assert.False(drop.SpawnOnNear);
        Assert.Equal(0, drop.CameraEventSlotAddress);
        Assert.Null(drop.ReleasedQueue);
        Assert.Null(MovieSceneActors.Describe(OriginalGame.X2, drop));
        Assert.Equal(slots.Capacity, slots.Pool.FreeCount);
    }

    [Fact]
    public void X2PlacedLifeUsesTheOffsetIntegerContactOnlyWithNonzeroHealthBits()
    {
        PrepareLifePlacement();
        var life = PlaceLife();
        engine.CompleteGameplaySpawns();
        for (int i = 0; i < 3; i++)
            TickRecoveryActor(life);
        // $06:E34D shifts the pickup center right by one and up by two.
        Assert.Equal(new Box(life.Origin, (-5, -11), (7, 7)), life.Hitbox);
        engine.Player.Origin = (142, 176);
        TickRecoveryActor(life);
        Assert.False(life.Collected);
        Assert.Equal(1, life.CurrentAnimation.CurrentFrame);
        engine.Player.Origin = (141.875, 176);
        engine.Player.Health = 128;
        TickRecoveryActor(life);
        Assert.False(life.Collected);
        Assert.Equal(2, life.CurrentAnimation.CurrentFrame);
        engine.Player.Health = 16;
        TickRecoveryActor(life);
        Assert.True(life.Collected);
        Assert.Equal(2, life.CurrentAnimation.CurrentFrame);
    }

    [Fact]
    public void X2PlacedLifeRechecksPreviousSupportBeforeAnotherFallOrPickup()
    {
        var slots = PrepareLifePlacement();
        var ram = new byte[8192];
        ram[0x1518 + 0x2B] = 4;
        slots.Pool.RestoreVacantRecords(ram);
        var life = PlaceLife();
        engine.CompleteGameplaySpawns();
        for (int i = 0; i < 4; i++)
            TickRecoveryActor(life);
        Assert.Equal(0xF0, slots.Pool.ReadRetainedByte(life.Index, 0x26));
        Assert.Equal(0, slots.Pool.ReadRetainedByte(life.Index, 0x27));
        Assert.Equal(1, life.CurrentAnimation.CurrentFrame);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(55)), life.Velocity);
        var before = life.Origin;
        engine.Player.Origin = (128, 176);
        TickRecoveryActor(life);
        Assert.False(life.Visible || life.Collected);
        Assert.Equal(Vector.NULL_VECTOR, life.Velocity);
        Assert.Equal(before, life.Origin);
        Assert.Equal(1, life.CurrentAnimation.CurrentFrame);
        TickRecoveryActor(life);
        Assert.True(life.Collected);
        Assert.Equal(before + (0, FixedSingle.FromSubpixels(55)), life.Origin);
    }

    [Fact]
    public void X2PlacedLifeUsesTheShiftedTerrainBoxEvenWithASmallerAnimation()
    {
        var slots = PrepareLifePlacement();
        var life = PlaceLife();
        engine.CompleteGameplaySpawns();
        for (int i = 0; i < 11; i++) TickRecoveryActor(life);
        Assert.False(life.X2HealthFloorContact);
        Assert.Equal(FixedSingle.FromSubpixels(176 * 256 + 37 * 55), life.Origin.Y);
        // $06:E352 probes at Y - 2 + 9. The first contact against the
        // solid row at 192 places the bottom one pixel above it.
        TickRecoveryActor(life);
        Assert.True(life.X2HealthFloorContact);
        Assert.Equal(FixedSingle.FromSubpixels(184 * 256 + 226), life.Origin.Y);
        Assert.Equal(FixedSingle.FromSubpixels(9 * 55), life.Velocity.Y);
        TickRecoveryActor(life);
        Assert.Equal(0xF0, slots.Pool.ReadRetainedByte(life.Index, 0x26));
        Assert.Equal(FixedSingle.FromSubpixels(184 * 256 + 8), life.Origin.Y);
        Assert.Equal(FixedSingle.FromSubpixels(10 * 55), life.Velocity.Y);
    }

    [Fact]
    public void X2PlacedLifeNeverAgesAndRearmsOnlyAfterLinkedRetirement()
    {
        var slots = PrepareLifePlacement();
        var life = PlaceLife();
        engine.CompleteGameplaySpawns();
        for (int i = 0; i < 267; i++)
        {
            TickRecoveryActor(life);
            Assert.False(life.Blinking || life.MarkedToRemove);
            Assert.Equal(System.Math.Max(0, i - 2) % 8, life.CurrentAnimation.CurrentFrame);
        }
        Assert.True(life.X2HealthFloorContact);
        Assert.Equal(0xF0, slots.Pool.ReadRetainedByte(life.Index, 0x26));
        var position = life.Origin;
        var speed = life.Velocity;
        foreach (var left in new[] { 160, 161, 192, 193 })
        {
            engine.Camera.Left = left;
            TickRecoveryActor(life);
            Assert.Equal(left == 160, life.Visible);
            Assert.Equal(left == 193, life.KilledOnOffscreen);
        }
        Assert.Equal(0, life.CameraEventSlotAddress);
        Assert.Equal(16, slots.Pool.FreeCount);
        Assert.Equal(position.Y.RawValue >> 8 & 255, slots.Pool.VacantRecord(0)[7]);
        Assert.Equal(4, slots.Pool.VacantRecord(0)[0x2B] & 4);
        FinishRemoval(life);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        scanner.OnCameraUpdated();
        engine.Camera.Left = 159;
        scanner.OnCameraUpdated();
        Assert.True(life.Spawning);
        Assert.Equal(0x1518, life.CameraEventSlotAddress);
        Assert.Equal(new Vector(128, FixedSingle.FromSubpixels(176 * 256 + (position.Y.RawValue >> 8 & 255))), life.Origin);
        Assert.Equal(speed, life.Velocity);
    }

    [Theory]
    [InlineData(3, 4)]
    [InlineData(9, 9)]
    [InlineData(12, 9)]
    public void X2PlacedLifeChecksContactAfterTheApexAndReleasesOneVisitLater(int before, int after)
    {
        var slots = PrepareLifePlacement();
        var item = PlaceLife();
        engine.GameManager.Context.Lives = before;
        engine.Player.Origin = (128, 176);
        engine.CompleteGameplaySpawns();
        for (int i = 0; i < 3; i++)
        {
            TickRecoveryActor(item);
            Assert.False(item.Collected);
            Assert.Equal(before, engine.Player.Lives);
        }
        TickRecoveryActor(item);
        Assert.True(item.Collected);
        Assert.Equal(after, engine.Player.Lives);
        Assert.False(item.MarkedToRemove);
        Assert.Equal(15, slots.Pool.FreeCount);
        Assert.Equal(0, item.CurrentAnimation.CurrentFrame);

        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        TickRecoveryActor(item);
        Assert.True(item.MarkedToRemove);
        Assert.Equal(16, slots.Pool.FreeCount);
        FinishRemoval(item);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).RestartScan();
        Assert.False(item.Spawning);
        Assert.Equal(after, engine.Player.Lives);
    }
}
