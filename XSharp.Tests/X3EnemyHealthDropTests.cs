using System.Buffers.Binary;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private SnesObjectPoolController PrepareX3EnemyHealthDrop(out Player player, byte contact = 4)
    {
        PrepareEventSpawning();
        PrepareBusterSheet();
        Floor();
        PrepareMovieInventory(OriginalGame.X3);
        engine.PlayerProfile = PlayerProfile.X3;
        foreach (var type in new[] { typeof(SmallHealthRecover), typeof(BigHealthRecover) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        player = Target();
        engine.HealthCapacity = 22;
        player.Health = 19;
        player.Origin = (20, 160);
        engine.UseOriginalObjectSlots = true;
        var objects = SnesObjectPoolController.X3StageObjects(engine);
        var memory = new byte[8192];
        var slot = memory.AsSpan(0x1518, 48);
        slot[7] = 0xC4;
        BinaryPrimitives.WriteInt16LittleEndian(slot[28..], -110);
        slot[0x2B] = contact;
        objects.Pool.RestoreVacantRecords(memory);
        return objects;
    }

    [Fact]
    public void X3CrablasterHealthDropReplaysTheLaunchLandingAndFirstPickup()
    {
        // Frost Shield, X3 USA. Offset (1808, 992) places the floor at 192.
        // Crablaster row seven requests small health at 291. Only the
        // vacant slot, owner position and final two player samples are inputs.
        var pool = PrepareX3EnemyHealthDrop(out var player).Pool;
        var item = engine.DropSmallHealthRecover((144.90234375, 176.08984375), Consts.ITEM_DURATION_FRAMES);
        Assert.Equal(0x1518, item.CameraEventSlotAddress);
        Assert.False(item.X3PlacedHealth);
        Assert.Equal(new Vector(144, 176.765625), item.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(110), item.Velocity.Y);
        Assert.False(item.Visible);
        engine.spawnedEntities.Remove(item);
        FinishSpawn(item);

        int frame = 291;
        void Check(int until, int subpixelY, int speed)
        {
            while (frame < until)
            {
                TickRecoveryActor(item);
                frame++;
            }
            Assert.Equal(new Vector(144, FixedSingle.FromSubpixels(subpixelY)), item.Origin);
            Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(speed)), item.Velocity);
            Assert.Equal(item.Origin, item.Hitbox.Center);
            Assert.Equal(until != 293, item.Visible);
            Assert.Equal(until >= 326 ? SmallHealthRecoverState.IDLE : SmallHealthRecoverState.DROPPING, item.State);
            Assert.False(item.MarkedToRemove);
        }

        Check(292, 45252, 110);
        Check(293, 45252, -757);
        Check(294, 44550, -702);
        Check(306, 40416, -42);
        Check(307, 40429, 0);
        Check(308, 40484, 55);
        Check(323, 47909, 880);
        Check(324, 48076, 935);
        Check(325, 48042, 990);
        Check(326, 48042, 990);
        Check(347, 48042, 990);
        player.Origin = (131.515625, 175.390625);
        Check(348, 48042, 990);
        Assert.False(item.Collected);
        Assert.False(engine.Freezing);
        player.Origin = (134.97265625, 175.390625);
        Check(349, 48042, 990);
        Assert.True(item.Collected);
        Assert.True(engine.Freezing);
        Assert.Equal(19, player.Health.Floor());
        Assert.True(pool.TryGetOwnedSlot(item.Index, out _));

        // The first suspended tick clears the draw request. The release
        // pass at 358 selects mode four, then 359 returns the record.
        Set("aliveEntities", new EntitySet<Entity> { item });
        var fading = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!;
        if (fading.GetValue(engine) == null)
            fading.SetValue(engine, Activator.CreateInstance(fading.PropertyType));
        var screen = typeof(BaseEngine).GetMethod("HandleScreenEffects", BindingFlags.Instance | BindingFlags.NonPublic)!;
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        for (int visit = 350; visit <= 359; visit++)
        {
            clock.SetValue(engine, (long)visit);
            engine.BeginEntityUpdateFrame();
            screen.Invoke(engine, null);
            if (!engine.Freezing) TickRecoveryActor(item);
            Assert.Equal(visit < 358, engine.Freezing);
            Assert.Equal(visit < 353 ? 19 : visit < 357 ? 20 : 21, player.Health.Floor());
            Assert.False(item.Visible);
            Assert.Equal(visit == 359, item.MarkedToRemove);
            Assert.Equal(visit < 359 ? 15 : 16, pool.FreeCount);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3EnemyHealthDropSkipsTheFirstRiseOnRetainedCeilingContact(bool large)
    {
        var pool = PrepareX3EnemyHealthDrop(out _, contact: 8).Pool;
        Item item = large ? engine.DropBigHealthRecover((144, 176), Consts.ITEM_DURATION_FRAMES) :
            engine.DropSmallHealthRecover((144, 176), Consts.ITEM_DURATION_FRAMES);
        engine.spawnedEntities.Remove(item);
        FinishSpawn(item);
        for (int visit = 0; visit < 3; visit++) TickRecoveryActor(item);
        Assert.Equal(new Vector(144, 176.765625), item.Origin);
        Assert.Equal(Vector.NULL_VECTOR, item.Velocity);
        Assert.False(item.Visible);
        TickRecoveryActor(item);
        Assert.Equal(new Vector(144, 176.98046875), item.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(55), item.Velocity.Y);
        Assert.True(item.Visible);
        item.Kill();
        Assert.Equal(16, pool.FreeCount);
        var released = pool.VacantRecord(0);
        Assert.Equal(0xFB, released[7]);
        Assert.Equal(-55, BinaryPrimitives.ReadInt16LittleEndian(released[28..]));
        Assert.Equal(0, released[0x2B] & 12);
    }

    [Fact]
    public void X3EnemyHealthDropRespectsTheSharedStageObjectLimit()
    {
        var pool = PrepareX3EnemyHealthDrop(out _).Pool;
        for (int index = 0; index < 15; index++) Assert.True(pool.TryAllocate(2000 + index, out _));
        var last = engine.DropBigHealthRecover((144, 176), Consts.ITEM_DURATION_FRAMES);
        Assert.Equal(0x17E8, last.CameraEventSlotAddress);
        Assert.False(pool.HasFree);
        engine.DropSmallHealthRecover((144, 176), Consts.ITEM_DURATION_FRAMES);
        Assert.Empty(engine.Entities.OfType<SmallHealthRecover>());
        Assert.Same(last, Assert.Single(engine.Entities.OfType<BigHealthRecover>()));
    }

    [Fact]
    public void X3EnemyHealthDropCountsOnlySupportedVisitsAndExpiresBeforeContact()
    {
        var pool = PrepareX3EnemyHealthDrop(out var player).Pool;
        var item = engine.DropSmallHealthRecover((144, 176), Consts.ITEM_DURATION_FRAMES);
        engine.spawnedEntities.Remove(item);
        FinishSpawn(item);
        for (int visit = 0; visit < 34; visit++) TickRecoveryActor(item);
        var position = new Vector(144, 187.6640625);
        Assert.Equal(position, item.Origin);
        for (int remaining = 240; remaining >= 2; remaining--)
        {
            TickRecoveryActor(item);
            Assert.False(item.MarkedToRemove);
            Assert.Equal(remaining >= 60 || (remaining & 1) == 0, item.Visible);
            Assert.Equal(position, item.Origin);
        }
        // $01:D7FA reaches zero before the overlap test at $01:D80D.
        player.Origin = position;
        TickRecoveryActor(item);
        Assert.False(item.Collected);
        Assert.False(item.Visible);
        Assert.False(item.MarkedToRemove);
        Assert.Equal(15, pool.FreeCount);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        TickRecoveryActor(item);
        Assert.True(item.MarkedToRemove);
        Assert.Equal(16, pool.FreeCount);
        var released = pool.VacantRecord(0);
        Assert.Equal(0xAA, released[7]);
        Assert.Equal(-990, BinaryPrimitives.ReadInt16LittleEndian(released[28..]));
        Assert.Equal(4, released[0x2B] & 12);
    }

    [Theory]
    [InlineData(159, false, typeof(SmallHealthRecover))]
    [InlineData(198, false, typeof(BigHealthRecover))]
    [InlineData(1, true, typeof(SmallHealthRecover))]
    public void RecoverySourcesWithTheirOwnAllocatorLeaveTheX3PoolFree(ushort seed, bool chain, Type type)
    {
        // Synthetic mixed-content control. Both sources already own their
        // own reservation, even when the stage is from a different game.
        var x3 = PrepareX3EnemyHealthDrop(out _).Pool;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        engine.RNG.UpdateSeed(seed);
        if (chain)
            engine.DropStrikeChainItem((144, 176));
        else
            engine.DropOriginalX1Item((144, 176), 1);
        var item = Assert.Single(engine.Entities.OfType<Item>());
        Assert.IsType(type, item);
        Assert.Equal(0, item.CameraEventSlotAddress);
        Assert.Equal(16, x3.FreeCount);
        var source = SnesObjectPoolController.GetOrCreate(engine, chain ? 0x1518 : 0x1628, 48, 16).Pool;
        Assert.True(source.TryGetOwnedSlot(item.Index, out _));
    }
}
