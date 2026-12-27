using System.Buffers.Binary;
using System.Security.Cryptography;
using XSharp.Engine;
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
    private (HeartTank Item, SnesObjectPoolController Slots) PlaceX2Heart(int fraction, int retained, bool full = false)
    {
        PrepareEventSpawning();
        Floor();
        engine.UseOriginalObjectSlots = engine.UpdatePlayerPhysicsBeforeActors = true;
        engine.PlayerProfile = PlayerProfile.X2;
        var level = new Moq.Mock<XSharp.Engine.IO.IRomLevelRuntime>();
        level.SetupGet(r => r.Type).Returns((byte)OriginalGame.X2);
        Set("mmx", level.Object);
        engine.HealthCapacity = 20;
        var player = Target();
        player.Health = 16;
        player.Origin = (192, 176);
        PrepareFacingSprite<HeartTank>("X Weapons", "HeartTank", 44);
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16);
        var ram = new byte[8192];
        var row = ram.AsSpan(0x1518, 48);
        row[7] = (byte)fraction;
        row[0x2B] = retained != 0 ? (byte)4 : (byte)0;
        BinaryPrimitives.WriteInt16LittleEndian(row[28..], (short)-retained);
        slots.Pool.RestoreVacantRecords(ram);
        if (full)
            for (int i = 0; i < slots.Capacity; i++)
                Assert.True(slots.Pool.TryAllocate(1000 + i, out _));

        // Basic Movements event $0B translated vertically by -640 to put
        // the local test floor at 192. No emulator state drives the motion.
        var heart = engine.AddHeartTank((16, 175));
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        return (heart, slots);
    }

    [Theory]
    [InlineData(0, 0, 13, 8, 550, "30D4DAD3F7DE325F464909310BEC1A5894238E03EE3C7C5EB37628815FFB25FA")]
    [InlineData(8, 550, 13, 50, 440, "B92713AE2713F50E4AF8CA11E5F53EA2C07210422F902F17DDF6F011A78B87A1")]
    [InlineData(50, 440, 12, 164, 385, "E6C98CF2A6473C0D15A057D434BEE373F7DF18B883EBDFE2664C5BAD58E77619")]
    public void X2PlacedHeartTankPreservesFloorHistoryAcrossAllThreeBasicMovementsArrivals(
        int fraction, int retained, int visits, int settled, int speed, string expected)
    {
        var (heart, slots) = PlaceX2Heart(fraction, retained);
        Assert.Equal(0x1518, heart.CameraEventSlotAddress);
        Assert.Equal(new Vector(16, FixedSingle.FromSubpixels(175 * 256 + fraction)), heart.Origin);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(retained)), heart.Velocity);
        using var data = new MemoryStream();
        using var writer = new BinaryWriter(data);
        // 143..155, 1160..1172, 1477..1488. Signed 8.8 speed is positive
        // up in the reference. The final byte is the draw request in +$0E.
        for (int i = 0; i < visits; i++)
        {
            TickRecoveryActor(heart);
            Assert.False(heart.Collected);
            Assert.Equal(new Box(heart.Origin, (-6, -8), (6, 8)), heart.Hitbox);
            writer.Write((heart.Origin.Y.RawValue >> 8) + 640 * 256);
            writer.Write((short)-(heart.Velocity.Y.RawValue >> 8));
            writer.Write(heart.Visible);
        }
        Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(data.ToArray())));

        engine.Camera.Left = 80;
        TickRecoveryActor(heart);
        Assert.False(heart.MarkedToRemove);
        engine.Camera.Left = 81;
        TickRecoveryActor(heart);
        Assert.True(heart.KilledOnOffscreen);
        Assert.True(slots.Pool.IsVacant(0));
        var row = slots.Pool.VacantRecord(0);
        Assert.Equal((byte)settled, row[7]);
        Assert.Equal(4, row[0x2B] & 4);
        Assert.Equal((short)-speed, BinaryPrimitives.ReadInt16LittleEndian(row[28..]));
    }

    [Fact]
    public void X2PlacedHeartTankDoesNotBypassAFullItemBank()
    {
        var (heart, slots) = PlaceX2Heart(0, 0, full: true);
        Assert.False(heart.Alive);
        Assert.False(heart.Spawning);
        Assert.Equal(0, slots.Pool.FreeCount);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2PlacedHeartTankRestartsOnlyTheUniqueOpeningOwner(bool duplicate)
    {
        var (heart, slots) = PlaceX2Heart(0, 0);
        for (int i = 0; i < 20; i++)
            TickRecoveryActor(heart);
        var settled = heart.Origin;
        var ram = SpongeOpening();
        var row = ram.AsSpan(0x1518, 48);
        row.Clear();
        row[0] = 1;
        row[5] = 16;
        row[8] = 175;
        row[10] = 0x0B;
        row[11] = 0x80;
        if (duplicate)
            row.CopyTo(ram.AsSpan(0x1548, 48));
        engine.RestoreX2Scenery(ram);
        Assert.Equal(duplicate ? settled : new Vector(16, 175), heart.Origin);
        Assert.Equal(15, slots.Pool.FreeCount);
        if (duplicate)
            return;
        Assert.False(heart.Visible);
        engine.AdvanceX2OpeningEffects(-1);
        Assert.True(heart.Visible);
        engine.AdvanceX2OpeningEffects(-2);
        Assert.False(heart.Visible);
        TickRecoveryActor(heart);
        Assert.Equal(new Vector(16, FixedSingle.FromSubpixels(175 * 256 + 55)), heart.Origin);
        Assert.Equal(Vector.NULL_VECTOR, heart.Velocity);
    }
}
