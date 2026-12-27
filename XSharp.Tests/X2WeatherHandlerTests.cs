using System.Buffers.Binary;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2WeatherHandlerTests
{
    private const int Owner = 0x1878;

    internal static byte[] State(X2WeatherControls controls, byte logic = 104, ushort seed = 2501,
        ushort playerX = 495, byte mode = 4, ushort previousX = 368, bool enabled = true, bool requested = true)
    {
        var memory = X2RisingDustTimingTests.State(previousX, (ushort) (playerX - 128), enabled, requested);
        memory[0x9CC] = logic;
        memory[0x9DA] = mode;
        BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(0x9D6), seed);
        BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(0x9DD), playerX);
        BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(0x9E0), 943);
        memory[Owner + 2] = controls.Action;
        memory[Owner + 3] = memory[Owner + 11] = controls.Phase;
        memory[Owner + 15] = controls.Toggle;
        memory[Owner + 16] = 3;
        BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(Owner + 20), controls.RowTimer);
        memory[Owner + 30] = controls.Transition;
        memory[Owner + 31] = controls.Hold;
        return memory;
    }

    private static X2WeatherControls Outgoing => new(new(40, 1), 2, 6, 11, 0, 0, 4);

    [Fact]
    public void AQualifiedFadeTickDeterminesTheWeatherReturnAndBlockedDisplay()
    {
        var memory = State(Outgoing);
        X2RisingDustTimingTests.Populate(memory, 12);
        memory[0xE9] = memory[0xEC] = 1;
        memory[0xEB] = 3;
        var original = memory.ToArray();
        var clock = new SnesNtscCpuClock(3300449490L, 1250, 127, oddField: true);
        var pass = X2SpriteCommandClock.PrepareFromWeather(clock, memory, Outgoing.Queue);
        Assert.Equal(original, memory);
        Assert.NotNull(pass.SmallObjects);
        var pool = pass.SmallObjects.Value;
        Assert.NotNull(pool.Weather);
        var weather = pool.Weather.Value;
        Assert.Equal(78970, weather.IntrinsicMasterCycles);
        Assert.Equal(3300535068L, weather.HandlerReturn);
        Assert.Equal(7650, weather.NextSeed);
        Assert.Equal(new X2WeatherControls(new(39, 1), 2, 6, 12, 0, 1, 3), weather.Next);
        Assert.Equal(3300535604L, pool.Effects[0].HandlerEntry);
        Assert.Equal(3300537658L, pool.Effects[0].DrawEntry);
        Assert.Equal(3300557554L, pool.PostSmallEntry);
        Assert.Equal(3300573706L, pass.ListsEntry);
        Assert.Equal(135720, pass.Work.IntrinsicMasterCycles);
        Assert.Equal(96, pass.Work.HdmaLines);
        Assert.Equal(6408, pass.Work.HdmaMasterCycles);
        Assert.Equal(3300582028L, pass.Work.NmiEntry);
        Assert.True(pass.Work.ReplacedIdle);
        Assert.Equal(3300601424L, clock.MasterCycles);
    }

    private readonly record struct Visit(long Start, int Horizontal, int Line, byte Mode, ushort PlayerX,
        ushort Seed, ushort NextSeed, byte Second, byte Fourth, byte Fifth, bool Published, bool Requested,
        long WeatherReturn, long Command);

    [Fact]
    public void TheOutgoingStatePersistsUntilALaterVisitLoadsTheSuccessor()
    {
        // Inputs from prior actors, entry phases and independent callback checks.
        // The controller independently advances the weather controls from the
        // preceding region history. Compare with each timed handler result.
        ReadOnlySpan<Visit> visits =
        [
            new(3296075338L, 58, 65, 4, 512, 12303, 37023, 1, 4, 2, true, true, 3296148866L, 3296205832L),
            new(3296499910L, 430, 114, 4, 511, 45392, 4963, 1, 4, 2, true, true, 3296573034L, 3296631196L),
            new(3296794182L, 78, 68, 4, 509, 15005, 44876, 1, 4, 2, true, true, 3296867166L, 3296925366L),
            new(3297152662L, 1194, 68, 4, 508, 3417, 10369, 1, 4, 2, true, true, 3297225600L, 3297282610L),
            new(3297507034L, 926, 66, 4, 506, 36632, 44485, 1, 4, 2, true, true, 3297584522L, 3297644378L),
            new(3297862914L, 806, 65, 4, 505, 2510, 7659, 1, 4, 2, true, true, 3297940104L, 3298001856L),
            new(3298255578L, 638, 91, 4, 503, 22852, 2895, 1, 4, 2, true, true, 3298332736L, 3298394460L),
            new(3298574808L, 696, 63, 4, 502, 8560, 25812, 1, 4, 2, true, true, 3298651908L, 3298715508L),
            new(3298931664L, 184, 63, 4, 500, 11778, 35468, 1, 4, 2, true, true, 3299013288L, 3299075006L),
            new(3299297234L, 206, 69, 4, 499, 40747, 56584, 1, 4, 2, true, true, 3299378432L, 3299440172L),
            new(3299666850L, 178, 78, 4, 497, 38815, 50789, 2, 4, 2, true, true, 3299748130L, 3299813304L),
            new(3300029326L, 1198, 81, 4, 496, 21432, 64435, 2, 4, 2, true, true, 3300110476L, 3300174360L),
            new(3300449490L, 1250, 127, 4, 495, 2501, 7650, 1, 3, 1, true, true, 3300535068L, 3300601424L),
            new(3301079320L, 916, 65, 4, 493, 22843, 2886, 2, 3, 1, true, true, 3301082322L, 3301139872L),
            new(3301407932L, 808, 44, 0, 493, 8551, 25803, 2, 3, 1, false, false, 3301411238L, 3301465218L)
        ];
        var history = X2WeatherTransitionTests.BeforeOutgoingWindow();
        var controls = history.TimingControls.Value;
        var bank = X2SpriteHudTests.Bank();
        ushort previousX = 386;
        for (int i = 0; i < visits.Length; i++)
        {
            var v = visits[i];
            var memory = State(controls, (byte) (92 + i), v.Seed, v.PlayerX, v.Mode, previousX,
                v.Published, v.Requested);
            X2RisingDustTimingTests.Populate(memory, i);
            memory[0xE9] = v.Second;
            memory[0xEB] = v.Fourth;
            memory[0xEC] = v.Fifth;
            var clock = new SnesNtscCpuClock(v.Start, v.Horizontal, v.Line);
            var queue = history.QueueForVisit(memory, Owner);
            var pass = X2SpriteCommandClock.PrepareFromWeather(clock, memory, queue, bank);
            Assert.NotNull(pass.SmallObjects);
            var result = pass.SmallObjects.Value.Weather;
            Assert.NotNull(result);
            Assert.Equal(v.WeatherReturn, result.Value.HandlerReturn);
            Assert.Equal(v.NextSeed, result.Value.NextSeed);
            Assert.Equal(v.Command, clock.MasterCycles);
            controls = result.Value.Next;
            history.Advance(3, 0, memory[0x9CC]);
            Assert.Equal(controls, history.TimingControls);
            previousX = (ushort) (v.PlayerX - 128);
        }
        Assert.Equal(new X2WeatherControls(new(547, 0, 0), 0, 4, 12, 19, 0, 3), controls);
    }

    [Theory]
    [InlineData(1104, 96)]
    [InlineData(1110, 88)]
    [InlineData(1112, 96)]
    [InlineData(1118, 88)]
    [InlineData(1120, 0)]
    public void PendingTransferAtTheOpeningJslSurvivesTheRequestClear(int horizontal, int delay)
    {
        var controls = Outgoing with { Transition = 12 };
        var memory = State(controls);
        memory[0x916] = memory[0x936] = 0x95;
        memory[0x919] = memory[0x939] = 0;
        var clock = new SnesNtscCpuClock(20 * 1364 + horizontal, horizontal, 20);
        var pass = X2SpriteCommandClock.PrepareFromWeather(clock, memory, controls.Queue);
        Assert.Equal(delay, pass.Work.HdmaMasterCycles);
        Assert.NotNull(pass.SmallObjects);
        var result = pass.SmallObjects.Value.Weather;
        Assert.NotNull(result);
        Assert.Equal(2722, result.Value.IntrinsicMasterCycles);
        Assert.Equal(new X2WeatherControls(new(39, 0), 0, 0, 12, 0, 0, 4), result.Value.Next);
    }

    [Fact]
    public void TheHandlerCanTakeTheBlockedInterruptBeforeReturning()
    {
        var controls = Outgoing with { Transition = 12 };
        var clock = new SnesNtscCpuClock(224 * 1364 + 1200, 1200, 224);
        var pass = X2SpriteCommandClock.PrepareFromWeather(clock, State(controls), controls.Queue);
        Assert.Equal(307022L, pass.Work.NmiEntry);
        Assert.Equal(5444, pass.Work.NmiDuration);
        Assert.Equal(0, pass.Work.HdmaLines);
        Assert.NotNull(pass.SmallObjects);
        var weather = pass.SmallObjects.Value.Weather;
        Assert.NotNull(weather);
        Assert.Equal(315128L, weather.Value.HandlerReturn);
        Assert.Equal(2722, weather.Value.IntrinsicMasterCycles);
    }

    [Fact]
    public void AZeroPhaseUsesTheHeadWithoutReadingTheBusyGate()
    {
        var controls = new X2WeatherControls(new(2, HeadCode: 0), 0, 0, 12, 0, 1, 3);
        var clock = new SnesNtscCpuClock(20 * 1364, 0, 20);
        var pass = X2SpriteCommandClock.PrepareFromWeather(clock, State(controls), controls.Queue);
        Assert.NotNull(pass.SmallObjects);
        var weather = pass.SmallObjects.Value.Weather;
        Assert.NotNull(weather);
        Assert.Equal(3226, weather.Value.IntrinsicMasterCycles);
        Assert.Equal(new X2WeatherControls(new(1, HeadCode: 0), 0, 4, 12, 19, 0, 3), weather.Value.Next);
    }

    [Fact]
    public void LiveTransitionPageAndRowTimerEachChangeInstructionWork()
    {
        static int Work(X2WeatherControls controls, byte counter = 103)
        {
            var clock = new SnesNtscCpuClock(20 * 1364, 0, 20);
            var pass = X2SpriteCommandClock.PrepareFromWeather(clock, State(controls, counter), controls.Queue);
            Assert.NotNull(pass.SmallObjects);
            var weather = pass.SmallObjects.Value.Weather;
            Assert.NotNull(weather);
            return weather.Value.IntrinsicMasterCycles;
        }

        int regular = Work(Outgoing);
        Assert.Equal(regular + 2 * 18, Work(Outgoing with { Toggle = 1 }));
        Assert.Equal(regular + 116, Work(Outgoing with { RowTimer = 1 }));
        Assert.Equal(regular - 33 * 114, Work(Outgoing with { Transition = 10 }));
        Assert.Equal(regular + 392 + 33 * 114, Work(Outgoing, 104));
        Assert.Equal(regular, Work(Outgoing with { Queue = new(2, 1, 8) })); // Head is never read.
    }

    [Fact]
    public void ReadingTheUpperQueueChecksItsWindowAndHead()
    {
        var upper = new byte[34];
        upper[16] = 15;
        upper[15] = 8;
        upper[18] = 1;
        BinaryPrimitives.WriteUInt16LittleEndian(upper.AsSpan(32), 549);
        Assert.Equal(new X2WeatherQueueInput(549, 1, 8), X2WeatherQueueInput.FromUpperMemory(upper));
        Assert.Throws<ArgumentException>(() => X2WeatherQueueInput.FromUpperMemory(upper.AsSpan(0, 33)));
        upper[16] = 16;
        Assert.Throws<NotSupportedException>(() => X2WeatherQueueInput.FromUpperMemory(upper));
    }

    [Fact]
    public void MissingUpperStateAndUnsupportedTransitionsLeaveTheEntryUntouched()
    {
        var clock = new SnesNtscCpuClock(20 * 1364, 0, 20);
        void Reject(X2WeatherControls controls, X2WeatherQueueInput queue)
        {
            Assert.Throws<NotSupportedException>(() =>
                X2SpriteCommandClock.PrepareFromWeather(clock, State(controls), queue));
            Assert.Equal(20 * 1364, clock.MasterCycles);
        }
        Reject(Outgoing, default);
        Reject(Outgoing, new(1, 1));
        Reject(Outgoing, new(40));
        Reject(Outgoing, new(40, 0, 0));
        Reject(Outgoing, new(40, 2));
        var load = Outgoing with { Action = 0, Phase = 0, Transition = 12 };
        Reject(load, new(40, 0));
        Reject(load, new(40, 0, 2));
        Reject(Outgoing with { Phase = 2 }, Outgoing.Queue);
        Reject(Outgoing with { Phase = 4 }, Outgoing.Queue);
        Reject(Outgoing with { Hold = 1 }, Outgoing.Queue);
        Reject(Outgoing with { Transition = 13 }, Outgoing.Queue);
        Reject(Outgoing with { Toggle = 2 }, Outgoing.Queue);
        Reject(Outgoing with { RowTimer = 0 }, Outgoing.Queue);
    }

    [Theory]
    [InlineData(0x9DA, 0x58)]
    [InlineData(0x9DE, 0x18)]
    [InlineData(0x9E1, 4)]
    [InlineData(0x1FAD, 1)]
    [InlineData(Owner + 3, 4)]
    [InlineData(Owner + 16, 6)]
    [InlineData(0x1898, 1)]
    [InlineData(0x1D18, 1)]
    [InlineData(0x9CE, 0)]
    public void BothWeatherAndLaterInputsAreCheckedBeforeCharging(int address, byte value)
    {
        var memory = State(Outgoing);
        memory[address] = value;
        var clock = new SnesNtscCpuClock(20 * 1364, 0, 20);
        Assert.Throws<NotSupportedException>(() =>
            X2SpriteCommandClock.PrepareFromWeather(clock, memory, Outgoing.Queue));
        Assert.Equal(20 * 1364, clock.MasterCycles);
    }
}
