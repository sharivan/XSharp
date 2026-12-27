using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private SnesObjectPoolController PrepareX3EnemyAmmo(out Player player, byte contact = 4)
    {
        var objects = PrepareX3EnemyHealthDrop(out player, contact);
        foreach (var type in new[] { typeof(SmallAmmoRecover), typeof(BigAmmoRecover) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        return objects;
    }

    [Fact]
    public void X3CrablasterAmmoDropHitsTheCeilingAndFreesItsSlotAfterPickup()
    {
        // X3 USA, Catfish. Translate (1008,1712) so the ceiling ends at 144.
        var pool = PrepareX3EnemyAmmo(out var player).Pool;
        engine.World.ForegroundLayout.AddMap((128, 128), CollisionData.SOLID);
        engine.World.ForegroundLayout.AddMap((144, 128), CollisionData.SOLID);
        byte[] ram = new byte[8192];
        var slot = ram.AsSpan(0x1518, 48);
        slot[7] = 0x70;
        BinaryPrimitives.WriteInt16LittleEndian(slot[28..], -275);
        slot[0x2B] = 4;
        pool.RestoreVacantRecords(ram);

        var item = Assert.IsType<BigAmmoRecover>(engine.DropX3AmmoRecover((144.5, 158.25), large: true));
        Assert.True(item.X3LaunchedAmmo);
        Assert.False(item.X3LaunchedHealth);
        Assert.Equal(0x1518, item.CameraEventSlotAddress);
        Assert.Equal(new Vector(144, 158.4375), item.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(275), item.Velocity.Y);
        Assert.False(item.Visible);
        engine.spawnedEntities.Remove(item);
        FinishSpawn(item);

        // Each entry is one observed dispatch, from initialization to collection.
        int[] y = [40560,40560,39858,39211,38619,38594,38594,38649,38759,38924,39144];
        int[] speed = [275,-757,-702,-647,-592,-537,0,55,110,165,220];
        for (int i = 0; i < y.Length; i++)
        {
            if (i == y.Length - 1) player.Origin = (134, 166);
            TickRecoveryActor(item);
            Assert.Equal(new Vector(144, FixedSingle.FromSubpixels(y[i])), item.Origin);
            Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(speed[i])), item.Velocity);
            Assert.Equal(item.Origin, item.Hitbox.Center);
            Assert.Equal(i is not (1 or 6), item.Visible);
            Assert.Equal(i is 5 or 6, (item.X3RecoveryContact & 8) != 0);
            Assert.Equal(i == y.Length - 1, item.Collected);
            Assert.True(pool.TryGetOwnedSlot(item.Index, out _));
        }
        Assert.False(engine.Freezing);
        Assert.False(item.MarkedToRemove);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        TickRecoveryActor(item);
        Assert.True(item.MarkedToRemove);
        Assert.Equal(16, pool.FreeCount);
        var vacant = pool.VacantRecord(0);
        Assert.Equal(0xE8, vacant[7]);
        Assert.Equal(-220, BinaryPrimitives.ReadInt16LittleEndian(vacant[28..]));
        Assert.Equal(8, vacant[0x27]);
        Assert.Equal(0, vacant[0x2B] & 12);
    }

    [Theory]
    [InlineData(false, 2)]
    [InlineData(true, 8)]
    public void X3EnemyAmmoDropHonorsRetainedContactAndImmediatePickup(bool large, int credit)
    {
        var pool = PrepareX3EnemyAmmo(out var player, contact: 8).Pool;
        var item = engine.DropX3AmmoRecover((144, 176), large);
        engine.spawnedEntities.Remove(item);
        FinishSpawn(item);
        for (int visit = 0; visit < 3; visit++) TickRecoveryActor(item);
        Assert.Equal(new Vector(144, 176.765625), item.Origin);
        Assert.Equal(Vector.NULL_VECTOR, item.Velocity);
        Assert.False(item.Visible);
        player.Origin = item.Origin;
        TickRecoveryActor(item);
        Assert.True(item.Collected);
        Assert.True(item.Visible);
        Assert.False(item.Animating);
        Assert.Equal(credit, pool.ReadRetainedByte(item.Index, 0x27));
        Assert.Equal(FixedSingle.FromSubpixels(55), item.Velocity.Y);
    }

    [Fact]
    public void X3EnemyAmmoUsesTheLastStageSlotWithoutDivertingGenericDrops()
    {
        var pool = PrepareX3EnemyAmmo(out _).Pool;
        var plain = engine.DropSmallAmmoRecover((144, 176), Consts.ITEM_DURATION_FRAMES);
        Assert.Equal(0, plain.CameraEventSlotAddress);
        Assert.False(plain.X3LaunchedAmmo);
        for (int i = 0; i < 15; i++) Assert.True(pool.TryAllocate(2000 + i, out _));
        var last = engine.DropX3AmmoRecover((144, 176), large: false);
        Assert.Equal(0x17E8, last.CameraEventSlotAddress);
        Assert.Null(engine.DropX3AmmoRecover((144, 176), large: true));
        Assert.Empty(engine.Entities.OfType<BigAmmoRecover>());
    }

    [Fact]
    public void X3EnemyAmmoExpiresAfterSupportedUpdatesBeforeTestingContact()
    {
        var pool = PrepareX3EnemyAmmo(out var player).Pool;
        var item = engine.DropX3AmmoRecover((144, 176), large: false);
        engine.spawnedEntities.Remove(item);
        FinishSpawn(item);
        for (int visit = 0; visit < 34; visit++) TickRecoveryActor(item);
        var position = new Vector(144, 187.6640625);
        Assert.Equal(position, item.Origin);
        for (int remaining = 240; remaining >= 2; remaining--)
        {
            TickRecoveryActor(item);
            Assert.Equal(remaining >= 60 || (remaining & 1) == 0, item.Visible);
            Assert.Equal(position, item.Origin);
            Assert.True(item.Animating);
        }
        player.Origin = position;
        TickRecoveryActor(item);
        Assert.False(item.Collected);
        Assert.False(item.Visible);
        Assert.False(item.Animating);
        Assert.Equal(15, pool.FreeCount);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        TickRecoveryActor(item);
        Assert.Equal(16, pool.FreeCount);
    }
}
