using System.Buffers.Binary;

using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X2AirborneSearchTests
{
    private sealed class HeartSlot
    {
        public byte[] Data { get; } = new byte[48];
        private readonly byte[] bank = new byte[0x8000];

        public HeartSlot(byte ground = 4)
        {
            Data[0] = 1;
            BinaryPrimitives.WriteUInt16LittleEndian(Data.AsSpan(5), 1008);
            Data[7] = 220;
            BinaryPrimitives.WriteUInt16LittleEndian(Data.AsSpan(8), 597);
            Data[10] = 0x0B;
            Data[11] = 1;
            BinaryPrimitives.WriteUInt16LittleEndian(Data.AsSpan(12), 0xFA4D);
            BinaryPrimitives.WriteInt16LittleEndian(Data.AsSpan(28), -110);
            Data[30] = 55;
            Data[43] = ground;
            Data[46] = 2;
            // Synthetic group $38. The first frame lasts eleven calls.
            new byte[] { 0x31, 0xE4, 0x2F }.CopyTo(bank, 0x2000 + 3 * 0x38);
            new byte[] { 2, 0, 11, 0, 0 }.CopyTo(bank, 0x6431);
        }

        public X2PlacedHeartWork Visit(int x = 869, int y = 668, byte health = 26, byte cap = 26,
            byte owned = 0, bool blocked = false, ushort cameraX = 738, ushort cameraY = 571)
        {
            var player = X2AirborneBusterWorkTests.Load(Initial()).Player;
            player = player with
            {
                Flags11 = 0x62, Descriptor20 = 0xA153,
                Motion = player.Motion with { XRaw = x << 8, YRaw = y << 8 }
            };
            return X2PlacedHeartWork.Visit(Data, bank, cameraX, cameraY, player,
                new(health, cap, owned, blocked), Tile, (112, 40));
        }

        public void Settle()
        {
            foreach (int cost in new[] { 3024, 1328, 3466, 12460 }) Assert.Equal(cost, Visit().HandlerMasterCycles);
            Assert.Equal((4, 4, 74, 599), ((int)Data[2], (int)Data[43], (int)Data[7],
                (int)BinaryPrimitives.ReadUInt16LittleEndian(Data.AsSpan(8))));
        }
    }

    // Five variants from p01-neons-life. Only a floor bit already
    // present on entry gives support on call four.
    [Theory]
    [InlineData(220, 4, -110, 153418, -55)]
    [InlineData(0, 4, -110, 153454, -55)]
    [InlineData(220, 0, -110, 153420, -275)]
    [InlineData(220, 4, 0, 153418, -55)]
    [InlineData(0, 0, 0, 153530, -330)]
    public void ReusedFloorAndFractionSelectTheHeartDescent(byte fraction, byte ground, short speed,
        int finalY, short finalVelocity)
    {
        var item = new HeartSlot(ground);
        item.Data[7] = fraction;
        BinaryPrimitives.WriteInt16LittleEndian(item.Data.AsSpan(28), speed);
        int[] descent = (ground, fraction) switch
        {
            (4, _) => [12460],
            (0, 0) => [19380, 19380, 19304, 19304, 12332, 12384],
            _ => [19380, 19380, 19304, 12332, 12384]
        };
        int[] calls = [3024, 1328, 3466, .. descent];
        for (int i = 0; i < 12; i++)
        {
            var result = item.Visit();
            Assert.Equal(i < calls.Length ? calls[i] : 11008, result.HandlerMasterCycles);
            Assert.Equal(i + 1 < calls.Length, item.Data[2] != 4);
        }
        Assert.Equal(finalY, (BinaryPrimitives.ReadUInt16LittleEndian(item.Data.AsSpan(8)) << 8) + item.Data[7]);
        Assert.Equal(finalVelocity, BinaryPrimitives.ReadInt16LittleEndian(item.Data.AsSpan(28)));
    }

    // Independent X2 USA calls at $00:F603, the same bound as the held dash.
    [Theory]
    [InlineData(995, 591, 11008, false)]
    [InlineData(996, 591, 13426, true)]
    [InlineData(1020, 591, 13480, true)]
    [InlineData(1021, 591, 11062, false)]
    [InlineData(996, 577, 11750, false)]
    [InlineData(996, 578, 13426, true)]
    [InlineData(996, 622, 13480, true)]
    [InlineData(996, 623, 11804, false)]
    [InlineData(996, 591, 8582, false, 128)]
    [InlineData(996, 591, 8630, false, 26, true)]
    public void HeartGrantKeepsTheSpriteAndPausesTheRemainingActors(int x, int y, int cost, bool hit,
        byte health = 26, bool blocked = false)
    {
        var item = new HeartSlot();
        item.Settle();
        var result = item.Visit(x, y, health, owned: 0xB6, blocked: blocked);
        Assert.Equal(cost, result.HandlerMasterCycles);
        Assert.NotNull(result.Sprite);
        Assert.Equal(hit, result.PausesActors);
        Assert.Equal(hit ? (byte?)0x19 : null, result.SoundRequest);
        Assert.Equal(hit ? (byte?)6 : null, result.Acquisition);
        Assert.Equal(hit ? 0xB7 : 0xB6, result.Owned);
        Assert.False(result.ReleasePlacement);
        Assert.Equal(hit ? 10 : 9, item.Data[19]);
        if (hit)
        {
            Assert.Equal(new byte[] { 129, 2, 6, 2 }, item.Data[..4]);
            Assert.Equal(new byte[] { 4, 80 }, item.Data[38..40]);
        }
    }

    [Fact]
    public void FullCapacityRecordsTheMaskAndSchedulesRemovalWithoutFreezing()
    {
        var item = new HeartSlot();
        item.Settle();
        var work = item.Visit(996, 591, cap: 32);
        Assert.Equal(11902, work.HandlerMasterCycles);
        Assert.Equal(1, work.Owned);
        Assert.Equal((byte)6, work.Acquisition);
        Assert.False(work.PausesActors);
        Assert.Null(work.SoundRequest);
        Assert.NotNull(work.Sprite);
        Assert.Equal(new byte[] { 1, 4, 6, 0 }, item.Data[..4]);
        var retired = item.Visit(cap: 32, owned: 1);
        Assert.Equal(446, retired.HandlerMasterCycles);
        Assert.Equal((byte)0, retired.Acquisition);
        Assert.False(retired.ReleasePlacement);
        Assert.Null(retired.Sprite);
        Assert.Equal(0, item.Data[0]);

        item = new HeartSlot();
        var duplicate = item.Visit(owned: 1);
        Assert.Equal(492, duplicate.HandlerMasterCycles);
        Assert.False(duplicate.ReleasePlacement);
        Assert.Null(duplicate.Acquisition);
        Assert.Equal(0, item.Data[0]);
    }

    [Theory]
    [InlineData(688, 571, 1008, true)]
    [InlineData(689, 571, 1328, false)]
    [InlineData(1072, 571, 1328, false)]
    [InlineData(1073, 571, 1008, true)]
    [InlineData(738, 309, 1156, true)]
    [InlineData(738, 310, 1328, false)]
    [InlineData(738, 661, 1328, false)]
    [InlineData(738, 662, 1156, true)]
    public void HiddenHeartReleasesItsPlacementOnlyBeyondTheWiderBounds(ushort x, ushort y, int cost, bool released)
    {
        var item = new HeartSlot();
        var initial = item.Visit(cameraX: x, cameraY: y);
        Assert.Null(initial.Sprite);
        Assert.Equal(x == 738 ? 2640 : 2476, initial.HandlerMasterCycles);
        var next = item.Visit(cameraX: x, cameraY: y);
        Assert.Equal(cost, next.HandlerMasterCycles);
        Assert.Equal(released, next.ReleasePlacement);
        Assert.Equal(released ? 0 : 1, item.Data[0]);
    }

    [Fact]
    public void HeartLosesSupportBeforeAnotherPickupAndKeepsThePreviousCeilingFlag()
    {
        var item = new HeartSlot();
        item.Settle();
        BinaryPrimitives.WriteUInt16LittleEndian(item.Data.AsSpan(8), 583);
        var missed = item.Visit(996, 591);
        Assert.Equal(14242, missed.HandlerMasterCycles);
        Assert.Equal(2, item.Data[2]);
        Assert.Equal(0, item.Data[43]);
        Assert.Null(missed.Sprite);
        Assert.False(missed.PausesActors);
        var resumed = item.Visit(996, 591);
        Assert.Equal(21834, resumed.HandlerMasterCycles);
        Assert.True(resumed.PausesActors);

        item = new HeartSlot(8);
        item.Visit();
        item.Visit();
        var ceiling = item.Visit();
        Assert.Equal(1268, ceiling.HandlerMasterCycles);
        Assert.Null(ceiling.Sprite);
        Assert.Equal(220, item.Data[7]);
        Assert.Equal(2, item.Data[2]);
    }
}
