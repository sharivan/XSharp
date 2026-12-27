using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2ContinuationStageTests
{
    [Fact]
    public void ReadCopiesOnlyThePostEntryRecordAndPreservesFlagsAndWeaponOrder()
    {
        Assert.Throws<ArgumentException>(() => X2StageProgress.Read(new byte[44]));
        Assert.Throws<ArgumentException>(() => X2StageProgress.Read(new byte[46]));
        var input = new byte[45];
        input[0] = 7;        // $1FAD previous stage
        input[1] = 2;
        input[5] = 0x80;
        input[6] = 3;        // $1FB3 lives
        input[9] = 0x81;     // $1FB6..9 raw tank bytes
        input[11] = 0x91;
        input[12] = 0x80;
        ushort[] weapons = [0xC234, 0x8030, 0, 0x4001, 0x0100, 0x8000, 0x4000, 0x80, 0xFFFF, 0xDC00, 0x41FF];
        for (int i = 0; i < weapons.Length; i++)
            BinaryPrimitives.WriteUInt16LittleEndian(input.AsSpan(13 + 2 * i), weapons[i]);
        input[35] = 0x4F;    // $1FD0 equipment
        input[36] = 22;
        input[37] = 0x40;
        input[38] = 0x80;
        input[40] = 36;      // $1FD5 cursor
        input[41] = 3;
        input[42] = 0x85;
        input[43] = 1;
        input[44] = 0xA2;

        var progress = X2StageProgress.Read(input);
        var copy = input.ToArray();
        Array.Clear(input);
        Assert.Equal(copy, progress.Bytes.ToArray());
        Assert.Equal(3, progress.Lives);
        Assert.Equal(22, progress.MaxHealth);
        Assert.Equal(0x4F, progress.Armor);
        Assert.Equal(new byte[] { 0x81, 0, 0x91, 0x80 }, progress.SubTanks.ToArray());
        for (int i = 0; i < weapons.Length; i++)
            Assert.Equal(weapons[i], progress.Weapon(i));
        Assert.Throws<ArgumentOutOfRangeException>(() => progress.Weapon(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => progress.Weapon(11));
        Assert.Equal(new X2StageSelectRoute(0x40, 36, 0x49, 2, 0x80, new(3, 0x85, 1), 7), progress.Route);
        Assert.Equal(7, progress.Selector.Stage);
        Assert.Equal(36, progress.Selector.SavedCursor);
        Assert.Equal(progress.Route.Hunters, progress.Selector.Hunters);
    }

    private static X2ContinuationGridControl Confirm()
    {
        var grid = new X2ContinuationGridControl(new byte[16]);
        for (int list = 0; list < 3; list++)
            grid.ResumeAfterList();
        for (int pass = 0; pass < 31; pass++)
            grid.Advance(Keys.NONE);
        grid.Advance(Keys.START);
        Assert.Equal(X2ContinuationGridBoundary.Confirmation, grid.Boundary);
        return grid;
    }

    [Fact]
    public void AConfirmationRequestAndRejectedFeedbackCannotStartTheTransition()
    {
        var grid = Confirm();
        var bytes = new byte[45];
        Assert.Throws<InvalidOperationException>(() => new X2ContinuationStageTransition(grid, bytes));
        grid.ResolveConfirmation(accepted: false);
        Assert.Throws<InvalidOperationException>(() => new X2ContinuationStageTransition(grid, bytes));
        Assert.Equal(60, grid.Countdown);
        Assert.Equal(10, grid.Phase);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(0x80)]
    public void SetupRunsOnGridReturnThenItsOwnOneCountYieldPrecedesTheGate(int gate)
    {
        var grid = Confirm();
        grid.ResolveConfirmation(accepted: true);
        var bytes = new byte[45];
        bytes[37] = (byte) gate;
        bytes[6] = 5;
        var transition = new X2ContinuationStageTransition(grid, bytes);
        Array.Clear(bytes);
        Assert.Throws<InvalidOperationException>(() => transition.ApplySetup(new byte[8192]));
        for (int pass = 1; pass <= 93; pass++)
        {
            transition.Advance();
            Assert.Null(transition.Handoff);
            Assert.Equal(0, transition.SetupDelay);
        }
        Assert.Equal(X2ContinuationGridBoundary.Clear, grid.Boundary);
        Assert.Throws<InvalidOperationException>(transition.Advance);
        grid.CompleteClear();
        Assert.Equal(X2ContinuationGridBoundary.InactiveYield, grid.Boundary);
        transition.Advance();
        Assert.Equal(X2ContinuationGridBoundary.Returned, grid.Boundary);
        Assert.Null(transition.Handoff);
        Assert.Equal(1, transition.SetupDelay);

        Assert.Throws<ArgumentException>(() => transition.ApplySetup(new byte[8191]));
        var ram = new byte[8192];
        Array.Fill(ram, (byte) 0xA8);
        transition.ApplySetup(ram);
        Assert.Equal(0xAF, ram[0xA3]);
        Assert.Equal(new byte[] { 2, 0, 1, 0xA8 }, ram[0xD0..0xD4]);
        Assert.Equal(0xA8, ram[0xB4]);
        Assert.Equal(new byte[12], ram[0xB5..0xC1]);
        Assert.Equal(0x17, ram[0xC1]);
        Assert.Equal(0, ram[0xC2]);
        Assert.Equal(0xA8, ram[0xC4]);
        Assert.Equal(new byte[] { 0, 0, 0xE0, 0xE0, 0xE0, 0x0A }, ram[0xC9..0xCF]);
        Assert.Equal(0, ram[0xE4]);
        Assert.Equal(0, ram[0xE6]);
        for (int address = 0x8D1; address <= 0x8FB; address += 7)
        {
            Assert.Equal(0, ram[address]);
            Assert.Equal(0xA8, ram[address + 1]);
        }
        Assert.Equal(0xA8, ram[0x9D7]);
        Assert.Equal(new byte[0x159E], ram[0x9D8..0x1F76]);
        Assert.Equal(0xA8, ram[0x1F76]);
        Assert.Equal(0, ram[0x1FA8]);
        Assert.Equal(0, ram[0x1FA9]);
        Assert.All(ram[0x1FAD..0x1FDA], value => Assert.Equal(0xA8, value));

        transition.Advance();
        Assert.Equal(0, transition.SetupDelay);
        var progress = Assert.IsType<X2StageProgress>(transition.Handoff);
        Assert.Equal(gate, progress.Route.Gate);
        Assert.Equal(5, progress.Lives);
        if (gate == 0)
        {
            Assert.Equal(2, progress.Selector.Mode);
            Assert.Null(progress.Selector.PendingWork);
        }
        else
        {
            Assert.Equal(0, progress.Selector.Mode);
            Assert.Equal(1, progress.Selector.Submode);
            Assert.Equal(new X2StageWork(X2StageService.DisplayList, 0x2E),
                Assert.IsType<X2StageWork>(progress.Selector.PendingWork));
        }
        Assert.Throws<InvalidOperationException>(transition.Advance);
        Assert.Throws<InvalidOperationException>(() => transition.ApplySetup(ram));
    }
}
