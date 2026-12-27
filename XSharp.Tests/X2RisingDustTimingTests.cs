using System.Buffers.Binary;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2RisingDustTimingTests
{
    internal static byte[] State(ushort previousX = 368, ushort x = 367, bool enabled = true, bool requested = true,
        int weather = 0x1878)
    {
        var memory = X2SpriteHudTests.State(previousX, x, enabled: enabled, requested: requested);
        memory[0x9CE] = 0xFF;
        memory[weather] = 1;
        memory[weather + 1] = 2;
        memory[weather + 10] = 0x19;
        return memory;
    }

    // The initial allocation has preset $14. Once consumed, only the
    // current script entry and countdown identify the animation phase.
    internal static void Particle(byte[] memory, int address, ushort x, ushort startY, int age, byte fraction = 128)
    {
        if (age < -1 || age > 24)
            return;
        var slot = memory.AsSpan(address, 32);
        slot[0] = 1;
        slot[2] = slot[10] = 0x10;
        BinaryPrimitives.WriteUInt16LittleEndian(slot[5..], x);
        slot[7] = fraction;
        BinaryPrimitives.WriteUInt16LittleEndian(slot[8..], (ushort) (startY - System.Math.Max(0, age)));
        slot[17] = 0x34;
        BinaryPrimitives.WriteUInt16LittleEndian(slot[28..], 0x0100);
        if (age == -1)
        {
            slot[11] = 0x14;
            return;
        }

        var script = X2WaterVaporData.Get(0);
        int index = 0;
        while (age >= script.Entries[index].Duration)
            age -= script.Entries[index++].Duration;
        var entry = script.Entries[index];
        slot[1] = 1;
        slot[15] = entry.Flags;
        slot[19] = (byte) (entry.Duration - age);
        BinaryPrimitives.WriteUInt16LittleEndian(slot[20..], (ushort) (script.Address + index * 3));
        slot[22] = 0x17;
        slot[23] = (byte) (entry.Frame | 128);
    }

    // Three particles already running and two later allocations, counted
    // in admitted visits. A blocked display does not age any particle.
    internal static void Populate(byte[] memory, int elapsed)
    {
        Particle(memory, 0x1898, 429, 945, elapsed + 11, 64);
        Particle(memory, 0x18B8, 653, 888, elapsed + 3);
        Particle(memory, 0x18D8, 427, 949, elapsed + 3);
        Particle(memory, 0x18F8, 433, 956, elapsed - 5);
        Particle(memory, 0x1918, 436, 937, elapsed - 13);
    }

    [Fact]
    public void FourMovingEffectsAndOneInitializationReachTheBlockedDisplay()
    {
        var memory = State();
        Populate(memory, 12);
        memory[0xE9] = memory[0xEC] = 1;
        memory[0xEB] = 3;
        var original = memory.ToArray();
        var clock = new SnesNtscCpuClock(3300535068L, 896, 190, oddField: true);
        var pass = X2SpriteCommandClock.PrepareAfterWeather(clock, memory);
        Assert.Equal(original, memory);
        Assert.NotNull(pass.SmallObjects);
        var pool = pass.SmallObjects.Value;
        Assert.Equal(5, pool.Effects.Count);
        Assert.Equal(new ushort[] { 0x1898, 0x18B8, 0x18D8, 0x18F8 },
            pool.Effects.Where(e => e.Submitted).Select(e => e.Address));
        Assert.Equal(new long[] { 3300535604L, 3300539076L, 3300542534L, 3300545974L, 3300548800L },
            pool.Effects.Select(e => e.HandlerEntry));
        Assert.Equal(new long?[] { 3300537658L, 3300541116L, 3300544548L, 3300547382L, null },
            pool.Effects.Select(e => e.DrawEntry));
        Assert.Equal(3300550798L, pool.Effects[^1].HandlerReturn);
        Assert.Equal(3300557554L, pool.PostSmallEntry);
        Assert.Equal(3300561972L, pass.PostMainEntry);
        Assert.Equal(3300573706L, pass.ListsEntry);
        Assert.Equal(56750, pass.Work.IntrinsicMasterCycles);
        Assert.Equal(34, pass.Work.HdmaLines);
        Assert.Equal(2320, pass.Work.HdmaMasterCycles);
        Assert.Equal(3300582028L, pass.Work.NmiEntry);
        Assert.True(pass.Work.ReplacedIdle);
        Assert.Equal(5378, pass.Work.NmiDuration);
        Assert.Equal(3300601424L, clock.MasterCycles);
    }

    // First handler, last draw or return, post-small and command callbacks.
    // Only the counts from earlier tasks are supplied to preparation.
    [Theory]
    [InlineData(0, 3296148866L, 1294, 118, 386, 384, 1, 4, 2, true, true, 3, 3296149338L, 3296156416L, 3296164532L, 3296205832L)]
    [InlineData(1, 3296573034L, 1262, 167, 384, 383, 1, 4, 2, true, true, 3, 3296573506L, 3296580602L, 3296588644L, 3296631196L)]
    [InlineData(2, 3296867166L, 770, 121, 383, 381, 1, 4, 2, true, true, 3, 3296867704L, 3296876028L, 3296884118L, 3296925366L)]
    [InlineData(3, 3297225600L, 476, 122, 381, 380, 1, 4, 2, true, true, 3, 3297226112L, 3297233260L, 3297241350L, 3297282610L)]
    [InlineData(4, 3297584522L, 666, 123, 380, 378, 1, 4, 2, true, true, 3, 3297585058L, 3297596180L, 3297603134L, 3297644378L)]
    [InlineData(5, 3297940104L, 248, 122, 378, 377, 1, 4, 2, true, true, 4, 3297940616L, 3297950508L, 3297958398L, 3298001856L)]
    [InlineData(6, 3298332736L, 48, 148, 377, 375, 1, 4, 2, true, true, 4, 3298333208L, 3298343102L, 3298351040L, 3298394460L)]
    [InlineData(7, 3298651908L, 48, 120, 375, 374, 1, 4, 2, true, true, 4, 3298652380L, 3298664210L, 3298672024L, 3298715508L)]
    [InlineData(8, 3299013288L, 1332, 122, 374, 372, 1, 4, 2, true, true, 4, 3299013760L, 3299023688L, 3299031538L, 3299075006L)]
    [InlineData(9, 3299378432L, 928, 128, 372, 371, 1, 4, 2, true, true, 4, 3299378976L, 3299388836L, 3299396726L, 3299440172L)]
    [InlineData(10, 3299748130L, 982, 137, 371, 369, 2, 4, 2, true, true, 4, 3299748674L, 3299759780L, 3299767670L, 3299813304L)]
    [InlineData(11, 3300110476L, 508, 141, 369, 368, 2, 4, 2, true, true, 4, 3300110988L, 3300120908L, 3300128728L, 3300174360L)]
    [InlineData(12, 3300535068L, 896, 190, 368, 367, 1, 3, 1, true, true, 4, 3300535604L, 3300550798L, 3300557554L, 3300601424L)]
    [InlineData(13, 3301082322L, 1190, 67, 367, 365, 2, 3, 1, true, false, 3, 3301082794L, 3301093030L, 3301100674L, 3301139872L)]
    [InlineData(14, 3301411238L, 22, 47, 365, 365, 2, 3, 1, false, false, 3, 3301411944L, 3301420762L, 3301428024L, 3301465218L)]
    public void EarlierInputsDetermineTheRemainingSubmissions(int elapsed, long start, int horizontal, int line,
        ushort previousX, ushort x, byte second, byte fourth, byte fifth, bool enabled, bool requested,
        int additions, long first, long last, long postSmall, long command)
    {
        var memory = State(previousX, x, enabled, requested);
        Populate(memory, elapsed);
        memory[0xE9] = second;
        memory[0xEB] = fourth;
        memory[0xEC] = fifth;
        var clock = new SnesNtscCpuClock(start, horizontal, line);
        var pass = X2SpriteCommandClock.PrepareAfterWeather(clock, memory, X2SpriteHudTests.Bank());
        Assert.NotNull(pass.SmallObjects);
        var pool = pass.SmallObjects.Value;
        Assert.Equal(first, pool.Effects[0].HandlerEntry);
        var final = pool.Effects[^1];
        Assert.Equal(last, final.DrawEntry ?? final.HandlerReturn);
        Assert.Equal(additions, pool.Effects.Count(e => e.Submitted));
        Assert.Equal(postSmall, pool.PostSmallEntry);
        Assert.Equal(command, clock.MasterCycles);
    }

    [Theory]
    [InlineData(400, 900, -1, 0, false, false, 1822)] // Preset
    [InlineData(400, 900, 0, 0, true, true, 2138)] // Ordinary move
    [InlineData(400, 900, 5, 0, true, true, 2712)] // Frame change
    [InlineData(400, 900, 23, 0, true, true, 2712)] // Marker just loaded
    [InlineData(400, 900, 24, 0, false, false, 408)] // Previous marker
    [InlineData(655, 900, 0, 0, true, false, 1590)] // X = camera + 288
    [InlineData(400, 1025, 0, 0, true, false, 1754)] // Y = camera + 240 after motion
    [InlineData(400, 1024, 0, 31, true, true, 2138)]
    [InlineData(400, 900, 0, 32, true, false, 1966)]
    public void TheLastSlotChargesTheSelectedHandlerAndOnlyAnAcceptedRecord(ushort x, ushort y, int age,
        byte count, bool drew, bool submitted, int intrinsic)
    {
        var memory = State(enabled: false, weather: 0x1CD8);
        memory[0xE9] = count;
        Particle(memory, 0x1CF8, x, y, age);
        var clock = new SnesNtscCpuClock(20 * 1364, 0, 20);
        var pass = X2SpriteCommandClock.PrepareAfterWeather(clock, memory);
        Assert.NotNull(pass.SmallObjects);
        var effect = Assert.Single(pass.SmallObjects.Value.Effects);
        Assert.Equal(drew, effect.DrawEntry.HasValue);
        Assert.Equal(submitted, effect.Submitted);
        byte after = (byte) (count + (submitted ? 1 : 0));
        var control = new SnesNtscCpuClock(20 * 1364, 0, 20);
        var postSmall = X2SpriteCommandClock.PrepareAfterSmallObjects(control, memory, [0, after, 0, 0, 0, 0]);
        // Weather RTS and advance, one slot, final SEP and RTS, active trampoline.
        Assert.Equal(42 + 106 + 194 - 6 + 64 + 278 + intrinsic,
            pass.Work.IntrinsicMasterCycles - postSmall.Work.IntrinsicMasterCycles);
    }

    [Fact]
    public void ANewMarkerMovesOnceAndRetiresOnTheNextVisit()
    {
        var memory = State();
        Particle(memory, 0x1898, 400, 900, 23, 0x45);
        var animation = new NativeAnimation();
        X2RisingDust.Import(memory.AsSpan(0x1898, 32), animation);
        var move = X2RisingDust.Visit(animation, false, 400, (877 << 8) | 0x45, 367, 784, true);
        Assert.True(move.LoadFrame);
        Assert.True(move.Visible);
        Assert.Equal(X2RisingDustPath.Full, move.Path);
        Assert.Equal((876 << 8) | 0x45, move.YRaw);
        Assert.True(animation.Marker);
        var release = X2RisingDust.Visit(animation, false, 400, move.YRaw, 367, 784, false);
        Assert.Equal(X2RisingDustPath.Retire, release.Path);
        Assert.False(release.Visible);
        Assert.Equal(move.YRaw, release.YRaw);
        Assert.Equal(2, animation.Remaining);
    }

    [Fact]
    public void TheWeatherCursorDeterminesWhichSlotsRemain()
    {
        var memory = State(enabled: false, weather: 0x1CF8);
        memory[0x1818] = 1;
        memory[0x1822] = 0x31; // This slot was already visited.
        memory[0x18B9] = 0xFF;
        memory[0x18C2] = 0x19; // Inactive with a stale ID.
        var clock = new SnesNtscCpuClock(20 * 1364, 0, 20);
        var pass = X2SpriteCommandClock.PrepareAfterWeather(clock, memory);
        Assert.NotNull(pass.SmallObjects);
        Assert.Empty(pass.SmallObjects.Value.Effects);
        Assert.Equal(20 * 1364 + 42 + 100 + 64, pass.SmallObjects.Value.PostSmallEntry);
    }

    [Theory]
    [InlineData(0x1878, 0)] // No owner
    [InlineData(0x1878, 2)]
    [InlineData(0x1879, 1)]
    [InlineData(0x18C2, 0x19)] // Another owner
    [InlineData(0x18BA, 0)]
    [InlineData(0x18C2, 0x31)]
    [InlineData(0x18CA, 2)]
    [InlineData(0x18CC, 0x9C)]
    [InlineData(0x18D5, 2)]
    [InlineData(0x1D18, 1)]
    [InlineData(0x1F29, 1)]
    public void UnknownWorkIsRejectedBeforeTheFirstReturn(int address, byte value)
    {
        var memory = State();
        Populate(memory, 0);
        memory[address] = value;
        var clock = new SnesNtscCpuClock(20 * 1364, 0, 20);
        Assert.Throws<NotSupportedException>(() => X2SpriteCommandClock.PrepareAfterWeather(clock, memory));
        Assert.Equal(20 * 1364, clock.MasterCycles);
    }

    [Fact]
    public void APreviousSlotCannotCommitBeforeLaterValidation()
    {
        var memory = State(384, 383);
        Populate(memory, 0);
        var clock = new SnesNtscCpuClock(20 * 1364, 0, 20);
        memory[0x18B8 + 19] = 7;
        Assert.Throws<InvalidDataException>(() => X2SpriteCommandClock.PrepareAfterWeather(clock, memory));
        memory[0x18B8 + 19] = 3;
        Assert.Throws<NotSupportedException>(() =>
            X2SpriteCommandClock.PrepareAfterWeather(clock, memory, X2SpriteHudTests.Bank(populated: true)));
        memory[0xE8] = 32;
        memory[0xED] = 31; // Player occupies the final record before these three draws.
        Assert.Throws<ArgumentException>(() =>
            X2SpriteCommandClock.PrepareAfterWeather(clock, memory, X2SpriteHudTests.Bank()));
        Assert.Equal(20 * 1364, clock.MasterCycles);
        Assert.Equal(0, memory[0xE9]);
    }
}
