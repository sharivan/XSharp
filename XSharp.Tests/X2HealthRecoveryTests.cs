using System.Reflection;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private SessionContext PrepareX2Health(out Player player)
    {
        PrepareEventSpawning();
        PrepareBusterSheet();
        Floor();
        var manager = PrepareMovieInventory(OriginalGame.X2);
        foreach (var type in new[] { typeof(SmallHealthRecover), typeof(BigHealthRecover) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        player = Target();
        player.Origin = (20, 160);
        engine.HealthCapacity = player.Health = 18;
        engine.UseOriginalObjectSlots = true;
        Assert.True(manager.TryCollect(PersistentItemKind.SubTank, "reserve"));
        manager.Context.SubTankEnergy["reserve"] = 1;
        return manager.Context;
    }

    private static byte[] SupportedX2HealthSlot()
    {
        var ram = new byte[8192];
        var slot = ram.AsSpan(0x1518, 48);
        slot[0] = 1;
        slot[1] = 2;
        slot[2] = 4;
        slot[3] = 1;
        slot[5] = 128;
        slot[7] = 51;
        slot[8] = 185;
        slot[10] = 2;
        slot[11] = 0x80;
        slot[0x0E] = 0x81;
        slot[0x13] = 1;
        slot[0x14] = 0x65;
        slot[0x15] = 0xBB;
        slot[0x16] = 0x12;
        slot[0x17] = 0x84;
        slot[0x1C] = 0xC9;
        slot[0x1D] = 0xFF;
        slot[0x26] = 240;
        slot[0x2B] = 4;
        return ram;
    }

    [Fact]
    public void X2PlacedHealthUsesTheCenteredIntegerEdgeAndKeepsBothUnitsDuringFourLaterVisits()
    {
        var inventory = PrepareX2Health(out var player);
        var item = engine.AddBigHealthRecover((128, 184));
        X2HealthImport.Restore(engine, SupportedX2HealthSlot(), SpawnImportedActor);
        Assert.True(item.Alive);
        Assert.Equal(0x1518, item.CameraEventSlotAddress);
        Assert.Equal(new Vector(128, FixedSingle.FromSubpixels(185 * 256 + 51)), item.Origin);
        Assert.Equal(item.Origin, item.Hitbox.Center);
        Assert.Equal(6, item.CurrentAnimation.CurrentFrame);

        // $06:E278 and the player both have half-width six. Distance thirteen
        // misses, while integer equality at twelve still hits ($08:D902).
        player.Origin = (141.125, 175);
        TickRecoveryActor(item);
        Assert.False(item.Collected);
        Assert.Equal(7, item.CurrentAnimation.CurrentFrame);
        Assert.Equal(1, inventory.GetSubTankEnergy("reserve"));
        player.Origin = (140.75, 175);
        TickRecoveryActor(item);
        Assert.True(item.Collected);
        Assert.Equal(3, inventory.GetSubTankEnergy("reserve"));
        Assert.True(item.Visible);
        Assert.Equal(7, item.CurrentAnimation.CurrentFrame);
        for (int tick = 1; tick <= 4; tick++)
        {
            TickRecoveryActor(item);
            Assert.Equal(tick == 4, item.MarkedToRemove);
            Assert.False(item.Visible);
            Assert.Equal(7, item.CurrentAnimation.CurrentFrame);
            Assert.Equal(3, inventory.GetSubTankEnergy("reserve"));
        }
        Assert.Equal(18, player.Health.Floor());
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16).Pool;
        Assert.Equal(16, pool.FreeCount);
        Assert.Equal(51, pool.VacantRecord(0)[7]);
    }

    [Fact]
    public void X2BigHealthKeepsItsSlotButDropsItsDrawRequestDuringRecovery()
    {
        var inventory = PrepareX2Health(out var player);
        engine.PlayerProfile = PlayerProfile.X2;
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX2);
        player.Health = 10;
        var item = engine.AddBigHealthRecover((128, 184));
        X2HealthImport.Restore(engine, SupportedX2HealthSlot(), SpawnImportedActor);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16).Pool;
        player.Origin = (140.75, 175);
        TickRecoveryActor(item);
        Assert.True(item.Collected);
        Assert.True(item.Visible);
        Assert.True(engine.AcquiringX2Health);

        Set("aliveEntities", new EntitySet<Entity> { item });
        var fading = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!;
        if (fading.GetValue(engine) == null)
            fading.SetValue(engine, Activator.CreateInstance(fading.PropertyType));
        var screen = typeof(BaseEngine).GetMethod("HandleScreenEffects", BindingFlags.Instance | BindingFlags.NonPublic)!;
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        for (int visit = 1; visit <= 34; visit++)
        {
            clock.SetValue(engine, (long)visit);
            engine.BeginEntityUpdateFrame();
            screen.Invoke(engine, null);
            if (!engine.Freezing) TickRecoveryActor(item);
            Assert.Equal(visit <= 32, engine.Freezing);
            Assert.Equal(10 + visit / 4, player.Health.Floor());
            Assert.False(item.Visible);
            Assert.Equal(visit == 34, item.MarkedToRemove);
            Assert.Equal(visit < 34 ? 15 : 16, pool.FreeCount);
            Assert.Equal(1, inventory.GetSubTankEnergy("reserve"));
        }
    }

    [Fact]
    public void X2HealthImportLeavesAmbiguousPlacementsAndTheirSlotAlone()
    {
        PrepareX2Health(out _);
        var first = engine.AddBigHealthRecover((128, 184));
        var second = engine.AddBigHealthRecover((128, 185));
        X2HealthImport.Restore(engine, SupportedX2HealthSlot(), SpawnImportedActor);
        Assert.False(first.Alive || second.Alive);
        Assert.False(first.Spawning || second.Spawning);
        Assert.Equal(16, SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16).Pool.FreeCount);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(2, 6)]
    [InlineData(10, 1)]
    [InlineData(11, 0)]
    [InlineData(0x28, 1)]
    [InlineData(0x2B, 0)]
    public void X2HealthImportRejectsInactiveMovingAttachedOrUnrelatedRecords(int offset, byte value)
    {
        PrepareX2Health(out _);
        var item = engine.AddBigHealthRecover((128, 184));
        var ram = SupportedX2HealthSlot();
        ram[0x1518 + offset] = value;
        X2HealthImport.Restore(engine, ram, SpawnImportedActor);
        Assert.False(item.Alive || item.Spawning);
        Assert.Equal(0, item.CameraEventSlotAddress);
    }

    [Theory]
    [InlineData(126, 0)]
    [InlineData(127, 1)]
    [InlineData(213, 1)]
    [InlineData(214, 2)]
    [InlineData(253, 2)]
    public void X2RowFourConsumesOneDrawAndSpawnsTheSelectedHealthClass(ushort seed, byte expected)
    {
        PrepareX2Health(out _);
        engine.RNG.UpdateSeed(seed);
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        Assert.Equal(expected, X2RowFourDrop.Spawn(engine, (137.5, 142.5)));
        Assert.Equal(1, draws);
        var items = engine.Entities.OfType<Item>();
        if (expected == 0)
            Assert.Empty(items);
        else
        {
            var item = Assert.Single(items);
            Assert.Equal(expected == 1 ? typeof(SmallHealthRecover) : typeof(BigHealthRecover), item.GetType());
            Assert.Equal(new Vector(137, 142), item.Origin);
            Assert.True(item.Spawning);
            Assert.Equal(0x1518, item.CameraEventSlotAddress);
        }
    }

    [Fact]
    public void X2RowFourFullItemBankSkipsTheDropWithoutRerolling()
    {
        PrepareX2Health(out _);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16).Pool;
        for (int i = 0; i < 16; i++)
            Assert.True(pool.TryAllocate(1000 + i, out _));
        engine.RNG.UpdateSeed(127);
        Assert.Equal(1, X2RowFourDrop.Spawn(engine, (137, 142)));
        Assert.Equal(0x0180, engine.RNG.Value);
        Assert.Empty(engine.Entities.OfType<Item>());
        Assert.Equal(0, pool.FreeCount);
    }

    [Fact]
    public void X2SmallHealthInheritsSubpixelsAndChecksPlayerAfterTheRiseStep()
    {
        var inventory = PrepareX2Health(out var player);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16).Pool;
        var ram = new byte[8192];
        ram[0x1518 + 7] = 51;
        ram[0x1518 + 28] = 0xC9;
        ram[0x1518 + 29] = 0xFF;
        pool.RestoreVacantRecords(ram);
        engine.RNG.UpdateSeed(127);
        X2RowFourDrop.Spawn(engine, (144.5, 179.5));
        var item = Assert.Single(engine.Entities.OfType<SmallHealthRecover>());
        engine.spawnedEntities.Remove(item);
        FinishSpawn(item);
        int y = 179 * 256 + 51;
        for (int visit = 0; visit < 2; visit++)
        {
            TickRecoveryActor(item);
            Assert.Equal(new Vector(144, FixedSingle.FromSubpixels(y)), item.Origin);
            Assert.Equal(FixedSingle.FromSubpixels(visit == 0 ? 55 : -0x2F5), item.Velocity.Y);
            Assert.False(item.Collected);
            Assert.Equal(visit == 0, item.Visible);
            Assert.Equal(0, item.CurrentAnimation.CurrentFrame);
        }

        var state = typeof(Player).GetField("state", System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.NonPublic)!;
        for (int step = 1; step <= 8; step++)
        {
            int speed = -0x2F5 + 0x37 * step;
            y += speed;
            // Steps six and seven already overlap horizontally. The dash
            // rectangle misses vertically until the player leaves the dash.
            state.SetValue(player, step == 8 ? PlayerState.JUMP : PlayerState.DASH);
            player.Origin = (step >= 6 ? 134 : 133, 175);
            TickRecoveryActor(item);
            Assert.Equal(FixedSingle.FromSubpixels(y), item.Origin.Y);
            Assert.Equal(FixedSingle.FromSubpixels(speed), item.Velocity.Y);
            Assert.Equal(step == 8, item.Collected);
            Assert.True(item.Visible);
            Assert.Equal(0, item.CurrentAnimation.CurrentFrame);
            Assert.Equal(step == 8 ? 2 : 1, inventory.GetSubTankEnergy("reserve"));
        }
        Assert.Equal(18, player.Health.Floor());
        Assert.False(item.MarkedToRemove);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        TickRecoveryActor(item);
        Assert.True(item.MarkedToRemove);
        Assert.Equal(16, pool.FreeCount);
    }
}
