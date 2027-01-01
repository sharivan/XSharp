using System.Buffers.Binary;

using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2GateHatchTests
{
    private const int Slot = 0x1518;

    private static void Put(Span<byte> data, int offset, int value) =>
        BinaryPrimitives.WriteUInt16LittleEndian(data[offset..], (ushort) value);

    private static (byte[] Memory, byte[] Image) Before(int item)
    {
        var memory = new byte[0x20000];
        var image = new byte[0x180000];
        int door = Slot + item * 48;
        Put(memory, door, 0x08FF);
        Put(memory, door + 5, 0x1C88);
        Put(memory, door + 8, 0x0307);
        Put(memory, door + 10, 0x8006);
        Put(memory, door + 14, 0x0081);
        memory[door + 19] = 1;
        Put(memory, door + 20, 0xC94B);
        memory[door + 23] = 0x1B;
        Put(memory, door + 26, 0x02F7);
        Put(memory, door + 28, 0xFA40);
        memory[0x1F28] = memory[0xA46] = memory[0xD18] = 1;
        memory[0xD22] = 14;
        memory[0xA42] = 8;
        memory[0xA7D] = 0x12;
        Put(memory, 0x1E5D, 0x1C00);
        Put(memory, 0x1E60, 0x2FF);
        Put(memory, 0x9C5, 0x8000);
        memory[0x9C7] = 0x18;
        memory[0xE85C] = 1;
        memory[0xE87C] = 2;
        int cursor = 0x2F * 0x8000 + 0x494E;
        image[cursor] = 2;
        image[cursor + 1] = 0x80;
        image[cursor + 2] = 13;
        for (int col = 0; col < 3; col++)
        {
            Put(image, 6 * 0x8000 + 0x6375 + 2 * col, col + 1);
            for (int i = 0; i < 8; i++)
                image[0x18 * 0x8000 + 8 * (col + 1) + i] = (byte)(col * 16 + i);
        }
        return (memory, image);
    }

    [Theory]
    [InlineData(0, 0, 0x1C00, 0x2FF, 42122, 96)]
    [InlineData(1, 0, 0x1C00, 0x2FF, 42364, 96)]
    [InlineData(3, 1, 0x1C00, 0x2FF, 42916, 96)]
    [InlineData(15, 0, 0x1C00, 0x2FF, 45752, 96)]
    [InlineData(0, 0, 0x1C99, 0x2FF, 27498, 32)]
    [InlineData(0, 0, 0x1D00, 0x2FF, 20186, 0)]
    [InlineData(0, 0, 0x1B50, 0x2FF, 20462, 0)]
    [InlineData(0, 0, 0x1C00, 0x308, 31730, 48)]
    [InlineData(0, 0, 0x1C00, 0x200, 21614, 0)]
    [InlineData(0, 0, 0x1C00, 0x208, 31868, 48)]
    [InlineData(0, 0, 0x1C00, 0x320, 21338, 0)]
    public void ClosingRestoresBothMapRowsEvenWhenTheTransferIsClipped(
        int item, int earlier, int x, int y, int clocks, int bytes)
    {
        var (ram, image) = Before(item);
        if (item > 0)
            ram[Slot] = (byte) earlier;
        Put(ram, 0x1E5D, x);
        Put(ram, 0x1E60, y);
        Put(ram, 0xA6, 24);
        ram.AsSpan(0xF000, 128).Fill(0xBC);
        var clock = new SnesNtscCpuClock();
        var pass = X2LockedFallStageTasks.AdvanceGateHatch(clock, ram, image, item);
        var control = new SnesNtscCpuClock();
        control.AdvanceCpuWork(clocks);
        Assert.Equal(control.MasterCycles, clock.MasterCycles);
        Assert.True(pass.Script < pass.Maps && pass.Maps < pass.Action && pass.Action < clock.MasterCycles);
        Assert.Equal(24 + bytes, ram[0xA6]);
        Assert.Equal(0xBC, ram[0xF017]);
        Assert.Equal(0xBC, ram[0xF018 + bytes]);
        for (int i = 0; i < 3; i++)
        {
            Assert.Equal(i + 1, ram[0x2BEE + i * 2]);
            Assert.Equal(i + 1, ram[0x2C0E + i * 2]);
        }
        if (bytes == 96)
        {
            Assert.Equal(new byte[] { 128, 0xCE, 0x53, 4, 0, 1, 2, 3, 128, 0xEE, 0x53, 4, 4, 5, 6, 7 },
                ram[0xF018..0xF028]);
            Assert.Equal(new byte[] { 128, 0x32, 0x50, 4, 36, 37, 38, 39 }, ram[0xF070..0xF078]);
        }
        int door = Slot + item * 48;
        Assert.Equal(0x80, ram[door + 15]);
        Assert.Equal(new byte[] { 2, 0x4E, 0xC9 }, ram[(door + 19)..(door + 22)]);
        Assert.Equal(0x8D, ram[door + 23]);
        Assert.Equal(0x88, ram[0xA7B]);
        Assert.Equal(0x92, ram[0xA7D]);
        Assert.Equal(0, ram[0xA46]);
        // With zero HP, the second call leaves the saved request in place.
        X2LockedFallStageTasks.ReleaseGateDoor(clock, ram.AsSpan(0, X2SceneMemory.BytesPerFrame), item);
        Assert.Equal(0x88, ram[0xA7B]);
        Assert.Equal(0x92, ram[0xA7D]);
    }

    [Fact]
    public void TerrainMayCrossTheBankWhileTheTileLookupStaysInTheFirstBank()
    {
        var (ram, image) = Before(0);
        ram[0xE85C] = 112;
        Put(ram, 0x09EE, 2);
        X2LockedFallStageTasks.AdvanceGateHatch(new SnesNtscCpuClock(), ram, image, 0);
        Assert.Equal(1, ram[0x109EE]);
        Assert.Equal(2, ram[0x09EE]);
        Assert.Equal(new byte[] { 16, 17, 18, 19 }, ram[0xF004..0xF008]);
    }

    [Theory]
    [InlineData(2, 0xC94B, 964, 0x1B)]
    [InlineData(1, 0xC948, 1538, 0x8E)]
    public void AnEarlierVisitDoesNotCloseTheMapsOrReleaseThePlayer(int ticks, int pointer, int clocks, int frame)
    {
        var (ram, image) = Before(0);
        ram[Slot + 19] = (byte) ticks;
        Put(ram, Slot + 20, pointer);
        image[0x2F * 0x8000 + 0x494B] = 1;
        image[0x2F * 0x8000 + 0x494D] = 14;
        var clock = new SnesNtscCpuClock();
        var pass = X2LockedFallStageTasks.AdvanceGateHatch(clock, ram, image, 0);
        Assert.Null(pass.Maps);
        Assert.Null(pass.Action);
        var expected = new SnesNtscCpuClock();
        expected.AdvanceCpuWork(clocks);
        Assert.Equal(expected.MasterCycles, clock.MasterCycles);
        Assert.Equal(1, ram[Slot + 14]);
        Assert.Equal(1, ram[Slot + 19]);
        Assert.Equal(frame, ram[Slot + 23]);
        Assert.Equal(1, ram[0x1F28]);
        Assert.Equal(1, ram[0xA46]);
        Assert.Equal(0, ram[0xA7B]);
        Assert.Equal(0, ram[0xA6]);
        Assert.Equal(0, ram[0x2BEE]);
    }

    [Fact]
    public void ASecondLiveHatchCannotBeTreatedAsAVacancy()
    {
        var (ram, image) = Before(1);
        ram[Slot] = 0xFF;
        var clock = new SnesNtscCpuClock();
        Assert.Throws<NotSupportedException>(() => X2LockedFallStageTasks.AdvanceGateHatch(clock, ram, image, 1));
        Assert.Equal(0, clock.MasterCycles);
    }
}
