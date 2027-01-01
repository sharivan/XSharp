using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3MessageClockTests
{
    private const int Bank = 0x39 * 0x8000;

    private static (byte[] State, byte[] Image) Program(params byte[] script)
    {
        var ram = new byte[8192];
        Convert.FromHexString("010124E60000FF01").CopyTo(ram, 0x60);
        ram[0x1F47] = 1;
        ram[0x1F48] = 2;
        Convert.FromHexString("010026020900000100270B090000").CopyTo(ram, 0x8D1);
        Convert.FromHexString("50FF00007FFF11FF00500000807F00110000").CopyTo(ram, 0x952);
        var image = new byte[Bank + 0x8000];
        image[Bank + 0x41BD] = 0x90;
        script.CopyTo(image, Bank + 0x1000);
        return (ram, image);
    }

    private static (X3MessageClock.Progress Task, int Cycles) Visit(byte[] ram, byte[] image,
        X3MessageClock.Progress task, ushort pad = 0)
    {
        var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(225 * 1364);
        var scan = new X3DialogueWindow.Scan(X3DialogueWindow.Prepare(ram)!, clock);
        var reader = new X3MessageClock(scan, ram, image, pad, task);
        return (reader.Advance(), reader.Cpu);
    }

    [Fact]
    public void CharacterWaitEndsBeforeSamplingStartForTheNextBatch()
    {
        var (ram, image) = Program(0x88, 4, 1, 2, 3, 4, 5, 6, 7, 8, 9, 0x82);
        var task = X3MessageClock.Install(ram, image);
        var font = Visit(ram, image, task);
        Assert.Equal((2326, 8, 9), (font.Cycles, ram[0xA4], ram[0x504]));
        task = Visit(ram, image, font.Task).Task;
        Assert.Equal((X3MessageClock.Phase.Character, 4, 6, 2), (task.Phase, task.Wait, ram[0xA5], ram[0x9D3]));
        Assert.Throws<InvalidOperationException>(() => Visit(ram, image, task, 0x1000));
        task.Wait = 1;
        ram[0xA5] = 0;
        task = Visit(ram, image, task, 0x1000).Task;
        Assert.Equal((1, 48, 4), (task.Wait, ram[0xA5], ram[0x9D3]));
        var last = Visit(ram, image, task);
        Assert.Equal(X3MessageClock.Phase.Finished, last.Task.Phase);
    }

    [Fact]
    public void CommandOperandCrossingThePageAddsOneIdleCycle()
    {
        var (ram, image) = Program(0x88, 4, 0x8A, 0x82);
        var initial = Visit(ram, image, X3MessageClock.Install(ram, image)).Task;
        var aligned = Visit(ram, image, initial);
        initial.Address = 0x90FF;
        image.AsSpan(Bank + 0x1000, 4).CopyTo(image.AsSpan(Bank + 0x10FF));
        var split = Visit(ram, image, initial);
        Assert.Equal(aligned.Cycles + 12, split.Cycles);
        Assert.Equal(3, split.Task.Index);
    }

    [Fact]
    public void OneScrollRowNeedsFourStepsAndAnExtraYield()
    {
        var (ram, image) = Program(0x86, 1, 0x82);
        var task = Visit(ram, image, X3MessageClock.Install(ram, image)).Task;
        for (int i = 1; i <= 4; i++)
        {
            task = Visit(ram, image, task).Task;
            Assert.Equal(2 * i, task.Scroll);
            Assert.Equal(i == 4 ? 68 : 0, ram[0xA5]);
        }
        Assert.Equal(64, ram[0x603]);
        task = Visit(ram, image, task).Task;
        Assert.Equal((X3MessageClock.Phase.Run, 0), (task.Phase, task.Rows));
        Assert.Equal(X3MessageClock.Phase.Finished, Visit(ram, image, task).Task.Phase);
    }

    [Fact]
    public void InvalidScriptsAndBlockedQueuesCannotAdvanceTheMessage()
    {
        var (ram, image) = Program(0x83);
        Assert.Throws<NotSupportedException>(() => X3MessageClock.Install(ram, []));
        var task = X3MessageClock.Install(ram, image);
        ram[0xA4] = 248;
        Assert.Throws<NotSupportedException>(() => Visit(ram, image, task));
        ram[0xA4] = 0;
        task = Visit(ram, image, task).Task;
        Assert.Throws<NotSupportedException>(() => Visit(ram, image, task));
        ram[0x1F38] = 64;
        Assert.Throws<NotSupportedException>(() => X3MessageClock.Install(ram, image));
        ram[0x1F38] = 0;
        ram[0x60] = 2;
        Assert.Throws<NotSupportedException>(() => X3MessageClock.Install(ram, image));
    }
}
