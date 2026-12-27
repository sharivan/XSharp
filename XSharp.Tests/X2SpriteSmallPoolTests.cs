using System.Buffers.Binary;
using System.Text.Json;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2SpriteSmallPoolTests
{
    private const int Palette = 0x1858;

    // Selector five uses the half-open region [0,384) x [0,8191).
    internal static byte[] Bounds(ushort left = 0, ushort right = 384, ushort top = 0, ushort bottom = 8191)
    {
        var bank = new byte[0x8000];
        int offset = 0x6E5B + 8 * 5;
        foreach (ushort edge in new[] { left, right, top, bottom })
        {
            BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(offset), edge);
            offset += 2;
        }
        return bank;
    }

    private static void Populate(byte[] memory, int elapsed)
    {
        // An older slot retires before another allocation reuses it.
        X2RisingDustTimingTests.Particle(memory, 0x1818, 655, 883, elapsed - 5, 192);
        X2RisingDustTimingTests.Particle(memory, 0x1838, 429, 959, elapsed + 19, 0);
        X2RisingDustTimingTests.Particle(memory, 0x1838, 648, 883, elapsed - 13, 0);
        memory[Palette] = 0x81;
        memory[Palette + 1] = 4;
        memory[Palette + 10] = 0x33;
        memory[Palette + 11] = 5;
        memory[Palette + 19] = 6;
        BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(Palette + 20), 0x8145);
        X2RisingDustTimingTests.Populate(memory, elapsed);
    }

    private static X2WeatherControls Outgoing => new(new(40, 1), 2, 6, 11, 0, 0, 4);

    internal static byte[] DelayedState()
    {
        var memory = X2WeatherHandlerTests.State(Outgoing);
        Populate(memory, 12);
        memory[0xE9] = memory[0xEC] = 1;
        memory[0xEB] = 3;
        return memory;
    }

    [Fact]
    public void TheOrdinaryPassAlreadySpendsTheNextDisplayBeforeCommandZero()
    {
        var memory = DelayedState();
        var original = memory.ToArray();
        var clock = new SnesNtscCpuClock(3300442892L, 108, 123, oddField: true);
        var pass = X2SpriteCommandClock.PrepareAfterCamera(clock, memory, Outgoing.Queue, Bounds());
        Assert.Equal(original, memory);
        Assert.NotNull(pass.SmallObjects);
        var pool = pass.SmallObjects.Value;
        Assert.Equal(3300442946L, pool.PoolEntry);
        Assert.Equal(7, pool.Effects.Count);
        Assert.Equal(3300443402L, pool.Effects[0].HandlerEntry);
        Assert.Equal(3300444802L, pool.Effects[0].DrawEntry);
        Assert.False(pool.Effects[0].Submitted); // Offscreen by one pixel.
        Assert.Equal(3300445632L, pool.Effects[1].HandlerEntry);
        Assert.Null(pool.Effects[1].DrawEntry);
        Assert.Equal(3300447598L, pool.Effects[1].HandlerReturn);
        Assert.Equal(new X2PaletteGateTiming(Palette, 3300448142L, 3300448922L),
            Assert.Single(pool.PaletteVisits));
        Assert.Equal(3300449490L, pool.WeatherEntry);
        Assert.Equal(4, pool.Effects.Count(v => v.Submitted));
        Assert.Equal(3300557554L, pool.PostSmallEntry);
        Assert.Equal(3300573706L, pass.ListsEntry);
        Assert.Equal(141758, pass.Work.IntrinsicMasterCycles);
        Assert.Equal(101, pass.Work.HdmaLines);
        Assert.Equal(6768, pass.Work.HdmaMasterCycles);
        Assert.Equal(3300582028L, pass.Work.NmiEntry);
        Assert.Equal(5378, pass.Work.NmiDuration);
        Assert.True(pass.Work.ReplacedIdle);
        Assert.False(pass.Work.AwaitingSample);
        Assert.Equal(3300601424L, clock.MasterCycles);
    }

    private readonly record struct Observation(int NextDisplay, long Start, int H, int V, byte Mode, ushort X,
        ushort Seed, byte Second, byte Fourth, byte Fifth, bool Published, bool Requested, long Small,
        long PaletteEntry, long PaletteReturn, long Weather, long Command);

    [Fact]
    public void ABlockedPreparationNmiPredictsTheRecordedHoldInTheCompleteIntervals()
    {
        // Input counts are from the earlier projectile and enemy pools.
        // Labels for the following display are checked only after prediction.
        ReadOnlySpan<Observation> samples =
        [
            new(1994, 3296070438L, 614, 61, 4, 512, 12303, 0, 4, 2, true, true,
                3296070492L, 3296074014L, 3296074794L, 3296075338L, 3296205832L),
            new(1995, 3296495040L, 1016, 110, 4, 511, 45392, 0, 4, 2, true, true,
                3296495094L, 3296498594L, 3296499438L, 3296499910L, 3296631196L),
            new(1996, 3296788698L, 50, 64, 4, 509, 15005, 0, 4, 2, true, true,
                3296788752L, 3296792866L, 3296793646L, 3296794182L, 3296925366L),
            new(1997, 3297147752L, 376, 65, 4, 508, 3417, 0, 4, 2, true, true,
                3297147806L, 3297151346L, 3297152126L, 3297152662L, 3297282610L),
            new(1998, 3297499276L, 1352, 60, 4, 506, 36632, 0, 4, 2, true, true,
                3297499330L, 3297505716L, 3297506522L, 3297507034L, 3297644378L),
            new(1999, 3297857284L, 632, 61, 4, 505, 2510, 0, 4, 2, true, true,
                3297857338L, 3297861598L, 3297862402L, 3297862914L, 3298001856L),
            new(2000, 3298250732L, 1248, 87, 4, 503, 22852, 0, 4, 2, true, true,
                3298250786L, 3298254254L, 3298255066L, 3298255578L, 3298394460L),
            new(2001, 3298569968L, 1312, 59, 4, 502, 8560, 0, 4, 2, true, true,
                3298570022L, 3298573490L, 3298574296L, 3298574808L, 3298715508L),
            new(2002, 3298926792L, 768, 59, 4, 500, 11778, 0, 4, 2, true, true,
                3298926846L, 3298930348L, 3298931128L, 3298931664L, 3299075006L),
            new(2003, 3299292360L, 788, 65, 4, 499, 40747, 0, 4, 2, true, true,
                3299292414L, 3299295910L, 3299296690L, 3299297234L, 3299440172L),
            new(2004, 3299661366L, 150, 74, 4, 497, 38815, 1, 4, 2, true, true,
                3299661420L, 3299665526L, 3299666306L, 3299666850L, 3299813304L),
            new(2005, 3300024428L, 392, 78, 4, 496, 21432, 1, 4, 2, true, true,
                3300024482L, 3300028010L, 3300028790L, 3300029326L, 3300174360L),
            new(2006, 3300442892L, 108, 123, 4, 495, 2501, 1, 3, 1, true, true,
                3300442946L, 3300448142L, 3300448922L, 3300449490L, 3300601424L),
            new(2008, 3301072418L, 834, 60, 4, 493, 22843, 1, 3, 1, true, true,
                3301072472L, 3301078004L, 3301078808L, 3301079320L, 3301139872L),
            new(2009, 3301401378L, 1074, 39, 0, 493, 8551, 1, 3, 1, false, false,
                3301401432L, 3301406680L, 3301407420L, 3301407932L, 3301465218L)
        ];
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            "Fixtures", "X2", "basic-weather-source.json")));
        var holds = fixture.RootElement.GetProperty("holds").EnumerateArray().Select(v => v.GetInt32()).ToHashSet();

        var history = X2WeatherTransitionTests.BeforeOutgoingWindow();
        byte[] bounds = Bounds(), bank = X2SpriteHudTests.Bank();
        ushort previousX = 386;
        int blocked = 0;
        for (int i = 0; i < samples.Length; i++)
        {
            var v = samples[i];
            var controls = history.TimingControls.Value;
            var memory = X2WeatherHandlerTests.State(controls, (byte) (92 + i), v.Seed, v.X,
                v.Mode, previousX, v.Published, v.Requested);
            Populate(memory, i);
            memory[0xE9] = v.Second;
            memory[0xEB] = v.Fourth;
            memory[0xEC] = v.Fifth;
            var clock = new SnesNtscCpuClock(v.Start, v.H, v.V);
            var queue = history.QueueForVisit(memory, 0x1878);
            var pass = X2SpriteCommandClock.PrepareAfterCamera(clock, memory, queue, bounds, bank);
            bool spent = pass.Work.NmiEntry.HasValue;
            Assert.Equal(holds.Contains(v.NextDisplay), spent);
            if (spent) blocked++;
            Assert.NotNull(pass.SmallObjects);
            var pool = pass.SmallObjects.Value;
            Assert.Equal(v.Small, pool.PoolEntry);
            Assert.Equal(new X2PaletteGateTiming(Palette, v.PaletteEntry, v.PaletteReturn),
                Assert.Single(pool.PaletteVisits));
            Assert.Equal(v.Weather, pool.WeatherEntry);
            Assert.Equal(v.Command, clock.MasterCycles);
            Assert.NotNull(pool.Weather);
            history.Advance(3, 0, memory[0x9CC]);
            Assert.Equal(pool.Weather.Value.Next, history.TimingControls);
            previousX = (ushort) (v.X - 128);
        }
        Assert.Equal(1, blocked);
    }

    [Theory]
    [InlineData(7, 0, 3300580402L, null)]
    [InlineData(8, 0, 3300589844L, 3300582020L)]
    [InlineData(11, -20, 3300569326L, null)]
    public void ChangingOnlyTransitionWorkOrCpuPhaseMovesTheEdge(byte attenuation, int shift,
        long command, long? interrupt)
    {
        var memory = DelayedState();
        memory[0x1878 + 30] = attenuation;
        var clock = new SnesNtscCpuClock(3300442892L + shift * 1364, 108, 123 + shift, oddField: true);
        var pass = X2SpriteCommandClock.PrepareAfterCamera(clock, memory, Outgoing.Queue, Bounds());
        Assert.Equal(interrupt, pass.Work.NmiEntry);
        Assert.Equal(command, clock.MasterCycles);
    }

    [Theory]
    [InlineData(496, 600, 0, 1000, 420)] // Below left
    [InlineData(400, 495, 0, 1000, 482)] // Equal to right
    [InlineData(495, 600, 944, 1000, 584)] // Below top
    [InlineData(495, 600, 900, 943, 646)] // Equal to bottom
    public void ARejectedPaletteVisitIncludesOnlyTheTraversedBounds(ushort left, ushort right, ushort top,
        ushort bottom, int gate)
    {
        var memory = DelayedState();
        var origin = new SnesNtscCpuClock(20 * 1364, 0, 20);
        var pass = X2SpriteCommandClock.PrepareAfterCamera(origin, memory, Outgoing.Queue,
            Bounds(left, right, top, bottom));
        memory[Palette] = 0;
        var idle = new SnesNtscCpuClock(20 * 1364, 0, 20);
        var empty = X2SpriteCommandClock.PrepareAfterCamera(idle, memory, Outgoing.Queue);
        Assert.Equal(174 + 104 + 76 + 70 + 46 + gate + 66,
            pass.Work.IntrinsicMasterCycles - empty.Work.IntrinsicMasterCycles);
        Assert.NotNull(empty.SmallObjects);
        Assert.Empty(empty.SmallObjects.Value.PaletteVisits);
    }

    [Theory]
    [InlineData(1104, 96)]
    [InlineData(1110, 88)]
    [InlineData(1116, 88)]
    [InlineData(1118, 0)]
    public void TheCameraRtsCanLeaveATransferForTheFirstPoolGate(int horizontal, int delay)
    {
        var controls = Outgoing with { Transition = 12 };
        var memory = X2WeatherHandlerTests.State(controls);
        memory[0x916] = memory[0x936] = 0x95;
        memory[0x919] = memory[0x939] = 0;
        var clock = new SnesNtscCpuClock(20 * 1364 + horizontal, horizontal, 20);
        var pass = X2SpriteCommandClock.PrepareAfterCamera(clock, memory, controls.Queue);
        Assert.Equal(delay, pass.Work.HdmaMasterCycles);
    }

    [Fact]
    public void AnOwnerInTheFirstSlotRequiresNoEarlierMetadata()
    {
        var controls = Outgoing with { Transition = 12 };
        var memory = X2WeatherHandlerTests.State(controls, enabled: false);
        memory.AsSpan(0x1878, 32).CopyTo(memory.AsSpan(0x1818));
        memory[0x1878] = 0; // Stale high byte and ID do not activate another owner.
        var clock = new SnesNtscCpuClock(20 * 1364, 0, 20);
        var pass = X2SpriteCommandClock.PrepareAfterCamera(clock, memory, controls.Queue);
        Assert.NotNull(pass.SmallObjects);
        var pool = pass.SmallObjects.Value;
        Assert.Empty(pool.Effects);
        Assert.Empty(pool.PaletteVisits);
        Assert.Equal(20 * 1364 + 54L, pool.PoolEntry);
        Assert.Equal(20 * 1364 + 54L + 92 + 82 + 180 + 62, pool.WeatherEntry);
    }

    [Fact]
    public void ANewEarlierSubmissionCanFillTheQueueBeforeWeather()
    {
        var memory = DelayedState();
        BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(0x1818 + 5), 654);
        memory[0xE9] = 31;
        var clock = new SnesNtscCpuClock(20 * 1364, 0, 20);
        var pass = X2SpriteCommandClock.PrepareAfterCamera(clock, memory, Outgoing.Queue, Bounds());
        Assert.NotNull(pass.SmallObjects);
        var submitted = Assert.Single(pass.SmallObjects.Value.Effects, e => e.Submitted);
        Assert.Equal(0x1818, submitted.Address);
    }

    [Fact]
    public void UnknownPaletteAndQueueWorkNeverPartiallyChargeTheScan()
    {
        var memory = DelayedState();
        var clock = new SnesNtscCpuClock(20 * 1364, 0, 20);
        void Reject(byte[]? bank)
        {
            Assert.Throws<NotSupportedException>(() =>
                X2SpriteCommandClock.PrepareAfterCamera(clock, memory, Outgoing.Queue, bank));
            Assert.Equal(20 * 1364, clock.MasterCycles);
        }

        Reject(null);
        Reject(Bounds(495, 600, 943, 1000)); // Inside at both lower edges
        memory[Palette + 1] = 2;
        Reject(Bounds());
        memory[Palette + 1] = 4;
        memory[0x1818 + 10] = 0x31;
        Reject(Bounds());
        memory[0x1818 + 10] = 0x10;
        memory[0x1F29] = 1;
        Reject(Bounds());
        memory[0x1F29] = 0;
        memory[0xE8] = 32;
        memory[0xED] = 26;
        Assert.Throws<ArgumentException>(() =>
            X2SpriteCommandClock.PrepareAfterCamera(clock, memory, Outgoing.Queue, Bounds()));
        Assert.Equal(20 * 1364, clock.MasterCycles);
    }
}
