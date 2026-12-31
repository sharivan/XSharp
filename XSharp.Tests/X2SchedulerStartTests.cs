using System.Buffers.Binary;
using System.IO.Compression;
using XSharp.Engine.Demos;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2SchedulerStartTests
{
    private sealed class MothMovieAttribute : TheoryAttribute
    {
        public MothMovieAttribute(bool source = false)
        {
            if (source && !BootstrapGraphicsSource.Available)
                Skip = "Set XSHARP_TEST_ROM_X2 to dispatch the saved X2 player.";
            if (!Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES")))
                Skip = "Set XSHARP_TEST_MOVIES to test the three suspended X2 Moth loads.";
        }
    }

    [MothMovie]
    [InlineData("slope jumps", 3502136336L, 26, 120, 15966, 0, 0x84D5)]
    [InlineData("reaching the capsule", 2513304612L, 20, 114, 15960, 0x4000, 0x7177)]
    [InlineData("capsule", 2892112572L, 4, 120, 15952, 0, 0xB884)]
    public void SuspendedLoadAdmitsTheFirstPlayerFromTheEmbeddedState(string variant, long origin, int remaining,
        int vector, int player, ushort held, ushort seed)
    {
        var (start, inputs) = Read(variant);
        Assert.Equal(origin, start.InitialMasterCycles);
        Assert.Equal(remaining, start.InitialX2LoadClocks);
        Assert.Null(start.InitialX2Port);
        var game = X2NormalGameplayClock.ResumePlayer(start, X2NormalPlayerAdmission.Pad(inputs[0]),
            [64, 128, 32, 8, 4, 1], out var entry);
        Assert.Equal(origin + vector, entry.NmiEntry);
        Assert.Equal(origin + player, game.Clock.MasterCycles);
        Assert.Equal(remaining > 4, entry.InterruptedLoad);
        Assert.Equal(X2NormalGameplayPhase.Player, game.Phase);
        Assert.Equal(held, game.Held);
        Assert.Equal(0, game.Pressed);
        Assert.Equal(seed, game.Seed);
        Assert.Equal(start.LowRam.Span[0x9CC], game.LogicCounter);
        Assert.Equal(start.PlayerX256, game.Player.Motion.XRaw);
        Assert.Equal(start.PlayerY256, game.Player.Motion.YRaw);
        Assert.Equal(start.LowRam.Span[0xA0B], game.Player.Arm.Weapon33);
        Assert.Equal(start.LowRam.Span[0xA2F], game.Player.Shot.Charge57);
        Assert.Equal(start.LowRam.Span[0xA30], game.Player.Shot.ChargeMode58);
        Assert.Equal(start.LowRam.Span[0xA41], game.Player.Arm.Direction69);
        Assert.True(game.Loader.DisplaySignalPending);
        Assert.Throws<InvalidOperationException>(() => game.BeginDisplay(0));
    }

    [MothMovie(true)]
    [InlineData("slope jumps", 28520, 1, 0, 10)]
    [InlineData("reaching the capsule", 34434, 80, 6, 1)]
    [InlineData("capsule", 28636, 4, 0, 0)]
    public void FirstDispatchKeepsAStandingSelectorOrAnExistingCharge(string variant,
        int afterPlayer, byte counter, byte phase, byte trigger)
    {
        var (start, inputs) = Read(variant);
        var game = X2NormalGameplayClock.ResumePlayer(start, X2NormalPlayerAdmission.Pad(inputs[0]),
            [64, 128, 32, 8, 4, 1], out _);
        var ram = start.LowRam.Span;
        ulong small = 0;
        for (int i = 0; i < 40; i++)
            if (ram[0x1818 + 32 * i] != 0) small |= 1UL << i;
        for (int i = 0; i < 9; i++)
            Assert.Equal(0, ram[0x10D8 + 64 * i]);
        var image = BootstrapGraphicsSource.ReadImage();
        var particle = X2ChargeParticleTask.FromInitialState(ram);
        game.DispatchSelectedWeapon(small, X2LatePlayerWorkPlannerTests.StageForeground(1),
            (ram[0x1FD0] & 2) != 0, image.AsSpan(0x30000, 32768), 0, particle);
        Assert.Equal(start.InitialMasterCycles + afterPlayer, game.Clock.MasterCycles);
        Assert.Equal(counter, game.Player.Shot.Charge57);
        Assert.Equal(phase, game.Player.Shot.ChargeMode58);
        Assert.Equal(trigger, game.Player.Arm.TriggerA5);
        Assert.Equal(ram[0xA0B], game.Player.Arm.Weapon33);
        Assert.Equal(ram[0xA41], game.Player.Arm.Direction69);
    }

    internal static (BizHawkStart Start, DemoMovie Inputs) Read(string variant, bool includeVideo = false)
    {
        string path = Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES")!,
            $"Moth Stage ({variant}).bk2");
        var inputs = Bk2MovieFile.Read(path);
        using var movie = ZipFile.OpenRead(path);
        var start = BizHawkStart.TryRead("BSNESv115+", "637079014421563283CDED6AEAA0604597B2E33C",
            movie.GetEntry("Core.bin.zst")!, includeX2Video: includeVideo);
        Assert.NotNull(start);
        return (start, inputs);
    }

    private const int Page = 4096, Status = 0x10C, Dirty = Status + 0xC568, Data = Dirty + 0xC568;
    private const int Device = Data + Page, Cpu = Device + Page, Thread = Cpu + Page;
    private const long Host = 0x36F00000000, Master = 3502136336;

    private static byte[] Load(int address, int debt)
    {
        var state = new byte[Data + 7 * Page + 149];
        foreach (int i in new[] { 0x22D, 0x5AD, 0x5AE, 0xA674, 0xA680, 0xA68C, 0xA698 })
        {
            state[Status + i] = i <= 0x5AE ? (byte)2 : (byte)5;
            state[Dirty + i] = 1;
        }
        void Write(int at, long value) => BinaryPrimitives.WriteInt64LittleEndian(state.AsSpan(at), value);
        Write(Data + 0x100, X2PortState.ReceiverRate);
        Write(Data + 0x108, -(Master - debt) * X2PortState.ReceiverRate % X2PortState.CpuRate);
        Write(Device + 0x970, 20_000_000);
        Write(Device + 0x978, -(Master + 4 - debt) * 20_000_000 % X2PortState.CpuRate);
        Write(Cpu + 0x438, X2PortState.CpuRate);
        Write(Cpu + 0x418, address);
        Write(Cpu + 0x3F8, address == 0x0609CE ? 0x8103 : address + 1);
        Write(Cpu + 0x3FC, 0x00FF0100);
        Write(Cpu + 0x404, 0x02FF);
        new byte[] { 6, 0, 1, 1, 0, 1, 1, 0, 0, 0 }.CopyTo(state, Cpu + 0x408);
        Write(Thread + 0xF28, Host + 0x11EB17);
        Write(Thread + (address == 0x8100 ? 0xEC8 : 0xED8), Host + (address == 0x8100 ? 0x10EBB8 : 0x10E977));
        Write(Thread + (address == 0x8100 ? 0xEF8 : 0xF08),
            Host + (address == 0x8100 ? 0x35681 : address == 0x8101 ? 0x313B4 : 0x313F6));
        return state;
    }

    [Theory]
    [InlineData(0x8100, 2, 26)]
    [InlineData(0x8100, 4, 24)]
    [InlineData(0x8101, 4, 20)]
    [InlineData(0x0609CE, 4, 4)]
    public void SavedFetchRequiresTheCallerRegistersAndBothClocks(int address, int debt, int expected)
    {
        var state = Load(address, debt);
        Assert.Equal(expected, BsnesCx4Waterbox.PendingX2Load(state, Master, 0));
        Assert.Null(BsnesCx4Waterbox.PendingX2Load(state, Master, 1));
        Assert.Null(BsnesCx4Waterbox.PendingX2Load(state, -1, 0));
        Assert.Null(BsnesCx4Waterbox.PendingX3Load(state, Master, 0));
        foreach (int i in new[] { Dirty + 0x22D, Status + 0x5AD, Status + 0x5AE, Dirty + 0xA674, Status + 0xA68C,
            Data + 0x100, Data + 0x108, Device + 0x970, Device + 0x978, Cpu + 0x438, Cpu + 0x418, Cpu + 0x41A,
            Cpu + 0x3F8, Cpu + 0x3FA, Cpu + 0x3FC, Cpu + 0x3FE, Cpu + 0x400, Cpu + 0x404, Cpu + 0x406,
            Cpu + 0x408, Cpu + 0x40A, Cpu + 0x411, Thread + 0xF28, Thread + (address == 0x8100 ? 0xEC8 : 0xED8),
            Thread + (address == 0x8100 ? 0xEF8 : 0xF08) })
        {
            state[i] ^= 1;
            Assert.Null(BsnesCx4Waterbox.PendingX2Load(state, Master, 0));
            state[i] ^= 1;
        }
        foreach (int length in new[] { 0, Data - 1, Data + 149, state.Length - Page, state.Length - 1 })
            Assert.Null(BsnesCx4Waterbox.PendingX2Load(state.AsSpan(0, length), Master, 0));
    }

    [Theory]
    [InlineData(0x8100, 0)]
    [InlineData(0x8100, 6)]
    [InlineData(0x8101, 2)]
    [InlineData(0x8102, 4)]
    [InlineData(0x0609CE, 2)]
    public void UnverifiedReadsLeaveTheWaitUnset(int address, int debt) =>
        Assert.Null(BsnesCx4Waterbox.PendingX2Load(Load(address, debt), Master, 0));

    [Theory]
    [InlineData(26, 120, true)]
    [InlineData(24, 118, true)]
    [InlineData(20, 114, true)]
    [InlineData(4, 120, false)]
    public void ResumeCompletesTheTakenBranchOnTheCorrectSideOfTheInterrupt(int remaining, int vector, bool load)
    {
        var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(Master);
        var loader = new X2ObjectGraphicsLoader();
        var first = X2NormalPlayerAdmission.Resume(clock, loader, remaining, 0, 0, 0, [64, 128, 32, 8, 4, 1]);
        Assert.Equal(Master + vector, first.NmiEntry);
        Assert.Equal(load, first.InterruptedLoad);
        Assert.True(loader.DisplaySignalPending);
        Assert.Throws<NotSupportedException>(() =>
            X2NormalPlayerAdmission.Resume(clock, loader, remaining, 0, 0, 0, [64, 128, 32, 8, 4, 1]));
    }
}
