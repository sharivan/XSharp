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

    [Theory]
    [InlineData(false, 0x5000)]
    [InlineData(true, 0x5800)]
    public void ADescendingRowCanSpanThreePagesAndWrapInVram(bool background, int layer)
    {
        byte[] ram = new byte[0x20000], image = new byte[0x8000];
        const int x = 0xF0, y = 0x18;
        int table = background ? 0xA600 : 0x2800;
        Put(ram, 0x1FE8, 0xA600);
        Put(ram, background ? 0x9C8 : 0x9C5, 0x8000);
        for (int page = 0; page < 3; page++)
        {
            ram[(background ? 0xEC20 : 0xE820) + page] = (byte) page;
            Put(ram, table + page * 512 + (page == 0 ? 30 : 0), page + 1);
            image[8 * (page + 1)] = (byte) (page + 1);
            image[8 * (page + 1) + 4] = (byte) (page + 4);
        }
        var tiles = new X2CameraTileQueue();
        tiles.AppendLayer(x, y - 1, x, y, background);
        X2LockedFallStageTasks.WriteHatchRow(ram, image, x, y, background, tiles.Sizes);
        Assert.Equal(168, ram[0xA6]);
        Assert.Equal(tiles.Sizes.ToArray(), X2CameraTileQueue.FromDescriptors(ram.AsSpan(0xF000, 168)).Sizes.ToArray());
        Check(0xF000, layer + 30, 4, 1);
        Check(0xF010, layer + 0x400, 64, 2);
        Check(0xF098, layer, 4, 3);

        void Check(int top, int destination, int bytes, int value)
        {
            int bottom = top + bytes + 4;
            Assert.Equal(128, ram[top]);
            Assert.Equal(128, ram[bottom]);
            Assert.Equal(destination, BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(top + 1)));
            Assert.Equal(destination + 32, BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(bottom + 1)));
            Assert.Equal(value, ram[top + 4]);
            Assert.Equal(value + 3, ram[bottom + 4]);
        }
    }

    [Fact]
    public void TheGateReservesTheSleepingMechaniloidOnlyOnceAndSkipsBusyHeaders()
    {
        byte[] directory = new byte[10];
        directory[0] = 1;
        var pool = new X2TriggerPlacementBuffer(0, 3) { HatchLinks = directory };
        Assert.True(pool.Owns(0xFA02));
        Assert.False(pool.Owns(0xFA07));
        byte[] row = [3, 0x60, 3, 14, 0, 0x80, 0x1C];
        pool.Allocate(row, 0, 0xFA07, 0, []);
        Assert.Equal(new X2PendingEnemy(2, 14, 0, 0x1C80, 0x360, 0xFA07), Assert.Single(pool.PendingEnemies));
        Assert.True(pool.Owns(0xFA07));
        Assert.Equal(0, directory[5]);
        var ordinary = new X2TriggerPlacementBuffer(0, 0, true);
        Assert.Throws<NotSupportedException>(() => ordinary.Allocate(row, 0, 0xFA07, 0, []));
    }

    [Theory]
    [InlineData(0x1F29, 0)] // Normal small pool.
    [InlineData(0x1F2A, 0)] // Normal trigger pool.
    [InlineData(0x1F42, 1)] // Background adjustment.
    [InlineData(0xEC, 1)]   // An actor after the hatch.
    [InlineData(0x7C0, 0x19)] // Interior of a slot.
    [InlineData(0x40, 1)]   // Slot one owns work.
    [InlineData(0x80, 1)]
    [InlineData(0xAE8, 1)]  // Active armor.
    [InlineData(0x1D18, 0x81)] // Trigger still running.
    public void UnsupportedHatchDisplaysDoNotConsumeTime(int address, byte value)
    {
        var (ram, image) = Before(0);
        ram[0x1F29] = ram[0x1F2A] = ram[0xEB] = 1;
        Put(ram, 0x1E58, 0x0201);
        Put(ram, 0x1E98, 0x0201);
        Put(ram, 0x7C0, Slot);
        ram[0x1F23] = 4;
        ram[0x9FF] = ram[0x1FD1] = 16;
        ram[address] = value;
        var clock = new SnesNtscCpuClock();
        Assert.Throws<NotSupportedException>(() => X2LockedFallStageTasks.FinishGateWait(clock, ram, image));
        Assert.Equal(0, clock.MasterCycles);
    }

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

    [Theory]
    [InlineData(0, 0, 2, 0, 0x1C00, 0x2FF, 23682, true)]
    [InlineData(15, 14, 2, 0, 0x1C00, 0x2FF, 23682, true)]
    [InlineData(3, 2, 2, 0, 0x1C00, 0x2FF, 23886, true)]
    [InlineData(0, 0, 1, 0, 0x1C00, 0x2FF, 24256, true)]
    [InlineData(0, 0, 2, 31, 0x1CA8, 0x317, 23682, true)]
    [InlineData(0, 0, 2, 32, 0x1C00, 0x2FF, 23510, false)]
    [InlineData(0, 0, 2, 0, 0x1CA9, 0x2FF, 23134, false)]
    [InlineData(0, 0, 2, 0, 0x1B68, 0x2FF, 23134, false)]
    [InlineData(0, 0, 2, 0, 0x1C00, 0x318, 23298, false)]
    [InlineData(0, 0, 2, 0, 0x1C00, 0x217, 23298, false)]
    public void WaitingHatchReachesCameraWithoutReleasingTheOwner(
        int item, int enemy, byte ticks, byte count, ushort cameraX, ushort cameraY, int clocks, bool submitted)
    {
        var (ram, image) = Waiting(item, enemy);
        int door = Slot + item * 48;
        if (item == 3)
            ram[Slot] = ram[Slot + 5 * 48] = ram[0xD18 + 3 * 64] = 1;
        if (ticks == 1)
        {
            Put(ram, door + 20, 0xC948);
            image[0x2F * 0x8000 + 0x494B] = 4;
        }
        ram[door + 19] = ticks;
        ram[0xEB] = count;
        Put(ram, 0x1E5D, cameraX);
        Put(ram, 0x1E60, cameraY);
        var clock = new SnesNtscCpuClock();
        var expected = new SnesNtscCpuClock();
        expected.AdvanceCpuWork(clocks);
        var pass = X2LockedFallStageTasks.AdvanceGateHatch(clock, ram, image, item);
        Assert.Null(pass.Action);
        X2LockedFallStageTasks.WaitForHatch(clock, ram, image, item);
        Assert.Equal(expected.MasterCycles, clock.MasterCycles);
        Assert.Equal(submitted ? count + 1 : count, ram[0xEB]);
        if (submitted)
            Assert.Equal(door, BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(0x7C0 + count * 2)));
        Assert.Equal(count == 32 || submitted ? 0x81 : 0, ram[door + 14]);
        Assert.Equal(ticks == 1 ? 4 : 1, ram[door + 19]);
        Assert.Equal(1, ram[0x1F28]);
        Assert.Equal(1, ram[0xA46]);
        Assert.Equal(0, ram[0xA7B]);
        Assert.Equal(0x1006, BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(0xA01)));
        Assert.Equal(0, ram[0xA03]);
        Assert.Equal(0, ram[0x1F2E]);
    }

    [Theory]
    [InlineData(0x02FE, 0x30, 0xF0, 0x329, false)]
    [InlineData(0x02FF, 0x70, 0x30, 0x32A, true)]
    [InlineData(0x0300, 0x41, 0x01, 0x32A, false)]
    public void TheMovingHatchWaitsForCameraEqualityAndCarriesTheFraction(
        ushort camera, byte fraction, byte newFraction, ushort height, bool closed)
    {
        var (ram, image) = Waiting(0, 1);
        Put(ram, Slot, 0x06FF);
        ram[Slot + 15] = 128;
        ram[Slot + 22] = 0x1B;
        ram[0x9DF] = fraction;
        ram[0x9D3] = ram[0x9D4] = 30;
        Put(ram, 0x1E60, camera);
        Put(ram, 0x1E78, 0x2FF);
        Put(ram, Slot + 8, 0x2F7);
        const int bank = 0x2F * 0x8000, directory = bank + 0x2000 + 3 * 0x1B;
        Put(image, directory, 0x9100);
        image[directory + 2] = 0x2F;
        Put(image, bank + 0x1106, 0x36);
        image[bank + 0x1136] = 5;
        image[bank + 0x1137] = 1;
        image[bank + 0x1138] = 7;

        var clock = new SnesNtscCpuClock();
        var pass = X2LockedFallStageTasks.DescendWithHatch(clock, ram, image, 0);
        Assert.Equal(newFraction, ram[0x9DF]);
        Assert.Equal(height, WordAt(0x9E0));
        Assert.Equal(0x329, WordAt(0x9FC));
        Assert.Equal(0, ram[0xEB]);
        Assert.Equal(closed ? 8 : 6, ram[Slot + 1]);
        Assert.Equal(closed ? 0x307 : 0x2F7, WordAt(Slot + 8));
        Assert.Equal(closed ? 0x9136 : 0xC94B, WordAt(Slot + 20));
        Assert.Equal(closed ? 0x87 : 0x1B, ram[Slot + 23]);
        Assert.Equal(closed ? 5 : 2, ram[Slot + 19]);
        Assert.Equal(closed ? 0 : 30, ram[0x9D3]);
        Assert.Equal(30, ram[0x9D4]);
        Assert.Equal(closed ? 0x37 : 0, WordAt(0x9C0));
        Assert.True(pass.Enemies < pass.AfterEnemies && pass.AfterEnemies < pass.Contact);
        Assert.True(pass.Contact < pass.AfterContact && pass.AfterContact < clock.MasterCycles);

        ushort WordAt(int address) => BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(address));
    }

    [Theory]
    [InlineData(Slot + 1, 8)]
    [InlineData(Slot + 15, 0)]
    [InlineData(0x9F5, 0)]
    [InlineData(0x9D3, 1)]
    [InlineData(0x9D3, 32)]
    public void TheMovingHatchRejectsIncompatibleOwnersBeforeAdvancing(int offset, byte value)
    {
        var (ram, image) = Waiting(0, 1);
        Put(ram, Slot, 0x06FF);
        ram[Slot + 15] = 128;
        Put(ram, 0x1E78, 0x2FF);
        ram[offset] = value;
        var snapshot = (byte[]) ram.Clone();
        var clock = new SnesNtscCpuClock();
        var before = clock.MasterCycles;
        Assert.Throws<NotSupportedException>(() => X2LockedFallStageTasks.DescendWithHatch(clock, ram, image, 0));
        Assert.Equal(snapshot, ram);
        Assert.Equal(before, clock.MasterCycles);
    }

    [Theory]
    [InlineData(0xC8FD, 0)]
    [InlineData(0xC8FE, 6)]
    [InlineData(0xC8FF, 12)]
    [InlineData(0xC900, 0)]
    public void HeldScriptChargesEachIndexedByteAcrossThePage(int cursor, int extra)
    {
        var (ram, image) = Waiting(0, 0);
        Put(ram, Slot, 0x04FF);
        ram[Slot + 19] = 1;
        Put(ram, Slot + 20, cursor - 3);
        int cell = 0x2F * 0x8000 + cursor - 0x8000;
        image[cell] = 4;
        image[cell + 2] = 9;
        var clock = new SnesNtscCpuClock();
        var expected = new SnesNtscCpuClock();
        expected.AdvanceCpuWork(24256 + extra);
        X2LockedFallStageTasks.OpenGateHatch(clock, ram, image, 0);
        Assert.Equal(expected.MasterCycles, clock.MasterCycles);
        Assert.Equal(4, ram[Slot + 1]);
        Assert.Equal(0x89, ram[Slot + 23]);
        Assert.Equal(1, ram[0xEB]);
        Assert.Equal(0, ram[0xA6]);
    }

    [Fact]
    public void TheOpeningMarkerChangesSixMapsBeforeMovingThePlayer()
    {
        var (ram, image) = Waiting(0, 0);
        Put(ram, Slot, 0x04FF);
        ram[Slot + 19] = 1;
        Put(ram, Slot + 8, 0x2F7);
        Put(ram, 0x1E60, 0x220);
        Put(ram, 0x1E78, 0);
        Put(ram, 0x1E7E, 0x220);
        ram[0x9DF] = 103;
        Put(ram, 0x9E0, 0x2DD);
        Put(ram, 0x9FC, 0x2DD);
        Put(ram, 0x9F4, 0xFA40);
        for (int i = 0; i < 6; i++)
        {
            Put(image, 6 * 0x8000 + 0x6365 + i * 2, 10 + i);
            image[0x18 * 0x8000 + (10 + i) * 8] = (byte)(20 + i);
        }
        var clock = new SnesNtscCpuClock();
        var expected = new SnesNtscCpuClock();
        expected.AdvanceCpuWork(64498);
        X2LockedFallStageTasks.OpenGateHatch(clock, ram, image, 0);
        Assert.Equal(expected.MasterCycles, clock.MasterCycles);
        ushort Word(int i) => BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(i));
        Assert.Equal(0x06FF, Word(Slot));
        Assert.Equal(0xE36F, Word(Slot + 0x27));
        Assert.Equal(0x220, Word(0x1E60));
        Assert.Equal(0x2FF, Word(0x1E78));
        Assert.Equal(0x510, Word(0x1E7E));
        Assert.Equal(103, ram[0x9DF]);
        Assert.Equal(0x2DD, Word(0x9E0));
        Assert.Equal(0xFF40, Word(0x9F4));
        Assert.Equal(0, ram[0xEB]);
        Assert.Equal(96, Word(0xA6));
        for (int i = 0; i < 6; i++)
        {
            int cell = (i < 3 ? 0x2BEE : 0x2C0E) + 2 * (i % 3);
            Assert.Equal(10 + i, Word(cell));
            Assert.Equal(20 + i, ram[0xF004 + 16 * i]);
        }
    }

    private static (byte[] Ram, byte[] Image) Approach(int slot)
    {
        var (ram, image) = Waiting(slot, 0);
        int door = Slot + slot * 48;
        Put(ram, door, 0x0201);
        Put(ram, door + 8, 0x2F7);
        Put(ram, door + 32, 0xE361);
        Put(ram, 0x1E60, 0x220);
        ram.AsSpan(0x1F25, 6).Clear();
        ram[0xA46] = 0;
        Put(ram, 0x9DA, 0x0208);
        Put(ram, 0x9E0, 0x2DD);
        Put(ram, 0x9FC, 0x2D7);
        Put(ram, 0x9F4, 0xFA40);
        const int table = 6 * 0x8000;
        Put(image, table + 0x2153, 0xFF00);
        Put(image, table + 0x2155, 0x0E06);
        Put(image, table + 0x6363, 0x0D0C);
        Put(image, table + 0x027A, 0x859D);
        image[table + 0x059D] = 16;
        Put(image, table + 0x059E, 0x8000);
        image[table + 0x05A0] = 0x90;
        image.AsSpan(5 * 0x8000, 32).Fill(0xF3);
        image[table + 0x2F56] = 3;
        return (ram, image);
    }

    [Theory]
    [InlineData(0, 0x2DC, null)]
    [InlineData(0, 0x2DD, 3036)]
    [InlineData(18, 0x2DD, 3090)]
    [InlineData(-18, 0x2DD, 3036)]
    [InlineData(19, 0x2DD, null)]
    [InlineData(-19, 0x2DD, null)]
    [InlineData(1, 0x313, 3144)]
    [InlineData(1, 0x314, null)]
    public void TheHatchAcceptsTheLastPixelOfBothSignedDescriptors(int dx, int y, int? clocks)
    {
        var (ram, image) = Approach(0);
        Put(ram, 0x9DD, 0x1C88 + dx);
        Put(ram, 0x9E0, y);
        Assert.Equal(clocks, X2LockedFallStageTasks.HatchContactWork(ram.AsSpan(0x9D8), ram.AsSpan(Slot), image));
    }

    [Theory]
    [InlineData(0, 1, 92956)]
    [InlineData(1, 0, 93042)]
    [InlineData(15, 2, 92870)]
    public void FirstContactErasesLivePoolsAndPreservesChargeByType(int slot, int saved, int ticks)
    {
        var (ram, image) = Approach(slot);
        int door = Slot + slot * 48;
        ram[0x9D3] = 30;
        ram[0x9D4] = 30;
        ram[0x1F32] = ram[0x1F45] = ram[0x1F64] = 1;
        ram[0xD18] = ram[0xD3F] = ram[0x10D8] = ram[0x1318] = 0xFF;
        ram[0xD18 + 14] = 0x81;
        ram[0xB68] = ram[0xB88] = 0xFF;
        for (int i = 0; i < saved; i++)
            ram[0xB52 + 32 * i] = 1;
        var clock = new SnesNtscCpuClock();
        var expected = new SnesNtscCpuClock();
        expected.AdvanceCpuWork(ticks);
        X2LockedFallStageTasks.EnterGateHatch(clock, ram, image, slot);
        Assert.Equal(expected.MasterCycles, clock.MasterCycles);
        ushort Word(int i) => BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(i));
        Assert.Equal(0x0208, Word(0x9DA));
        Assert.Equal(8, ram[0xA42]);
        Assert.Equal(2, ram[0xA7E]);
        Assert.Equal(0x98, ram[0xA7B]);
        Assert.Equal(1, ram[0xA46]);
        Assert.Equal(0x04FF, Word(door));
        Assert.Equal(0xFA40, Word(door + 28));
        Assert.Equal(door, Word(0x7C0));
        Assert.Equal(1, ram[0xEB]);
        Assert.Equal(96, Word(0xA6));
        Assert.Equal(1, ram[0xA1]);
        Assert.Equal(0, ram[0xA2]);
        Assert.True(ram.AsSpan(0x420, 32).IndexOfAnyExcept((byte)0xF3) < 0);
        Assert.True(ram.AsSpan(0x1F25, 6).IndexOfAnyExcept((byte)1) < 0);
        Assert.Equal(3, ram[0xA3F]);
        foreach (int a in new[] { 0x1F32, 0x1F45, 0x1F64, 0xD18, 0xD26, 0xD3F, 0x10D8, 0x1318, 0xB88 })
            Assert.Equal(0, ram[a]);
        Assert.Equal(saved == 2 ? 255 : 0, ram[0xB68]);
        Assert.Equal(0x1F6, Word(0x9C0));
        Assert.Equal(0x1F1, Word(0x9A2));
        Assert.Equal(0x36, Word(0x9A4));
        Assert.Equal(4, ram[0x9D3]);
        Assert.Equal(30, ram[0x9D4]);
    }

    [Theory]
    [InlineData(0, 0, 4076)]
    [InlineData(1, 0, 6490)]
    [InlineData(0x0201, 0, 7932)]
    [InlineData(0x0201, 1, 7986)]
    [InlineData(0x0201, -19, 7190)]
    [InlineData(0x0201, 19, 7244)]
    public void AnEmptyItemPlacementAndMissHaveDistinctSweepCosts(int header, int dx, int work)
    {
        var (ram, image) = Approach(0);
        ram[0xD18] = 0;
        Put(ram, Slot, header);
        Put(ram, 0x9DD, 0x1C88 + dx);
        Put(ram, 0x9FA, 0x1C88 + dx);
        Put(ram, 0x9E0, 0x2D7);
        Put(ram, 0x9FC, 0x2D1);
        ram[0x18238] = 0x71;
        ram[0x18338] = 4;
        const int bank = 0x2F * 0x8000;
        Put(image, bank + 0x2051, 0xC900);
        image[bank + 0x2053] = 0x2F;
        Put(image, bank + 0x4904, 0x4E);
        var clock = new SnesNtscCpuClock();
        var expected = new SnesNtscCpuClock();
        expected.AdvanceCpuWork(work);
        var visit = X2LockedFallStageTasks.ApproachGateHatch(clock, ram, image, 0);
        Assert.Equal(expected.MasterCycles, visit.Enemies);
        Assert.Equal(0, ram[0x1F28]);
        Assert.Equal(0, ram[0xA7B]);
        if (header != 0)
            Assert.Equal(2, ram[Slot + 1]);
        if (header == 1)
        {
            Assert.Equal(0x71, ram[Slot + 0x18]);
            Assert.Equal(0x24, ram[Slot + 0x11]);
            Assert.Equal(0x8D, ram[Slot + 23]);
            Assert.Equal(0xC94E, BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(Slot + 20)));
        }
    }

    [Fact]
    public void TheSampleBeforeContactDoesNotConsumeTheDoor()
    {
        var (ram, image) = Approach(0);
        Put(ram, 0x9E0, 0x2DC);
        var original = (byte[])ram.Clone();
        var clock = new SnesNtscCpuClock();
        Assert.Throws<NotSupportedException>(() => X2LockedFallStageTasks.EnterGateHatch(clock, ram, image, 0));
        Assert.Equal(0, clock.MasterCycles);
        Assert.True(ram.AsSpan().SequenceEqual(original));
    }

    private static (byte[] Ram, byte[] Image) Waiting(int item, int enemy)
    {
        var (ram, image) = Before(item);
        ram.AsSpan(0x1F25, 6).Fill(1);
        int door = Slot + item * 48;
        ram[door + 18] = 4;
        ram[door + 19] = 2;
        ram[0xD18] = 0;
        ram[0xD18 + enemy * 64] = 1;
        ram[0xD22 + enemy * 64] = 14;
        ram[0x9D9] = 2;
        ram[0x9DA] = 0x18;
        ram[0x9E9] = 0x62;
        ram[0xA07] = 8;
        Put(ram, 0x9DD, 0x1C88);
        Put(ram, 0x9E0, 0x329);
        Put(ram, 0x9F4, 0xFF40);
        Put(ram, 0x9F8, 0xA153);
        Put(ram, 0x9FA, 0x1C88);
        Put(ram, 0x9FC, 0x329);
        Put(ram, 0x9C2, 0xE000);
        ram[0x9C4] = 0x16;
        return (ram, image);
    }

    [Theory]
    [InlineData(0x1548, 0xFF)]
    [InlineData(0xD18, 0x80)]
    [InlineData(0x1F35, 1)]
    [InlineData(0x1F2B, 1)]
    [InlineData(0x1F27, 0)]
    [InlineData(0xA7B, 0x88)]
    [InlineData(0x152A, 0)]
    public void UnsupportedHeldDispatchesCannotAdvanceTheCamera(int address, byte value)
    {
        var (ram, image) = Waiting(0, 0);
        var clock = new SnesNtscCpuClock();
        X2LockedFallStageTasks.AdvanceGateHatch(clock, ram, image, 0);
        long before = clock.MasterCycles;
        ram[address] = value;
        Assert.Throws<NotSupportedException>(() => X2LockedFallStageTasks.WaitForHatch(clock, ram, image, 0));
        Assert.Equal(before, clock.MasterCycles);
    }
}
