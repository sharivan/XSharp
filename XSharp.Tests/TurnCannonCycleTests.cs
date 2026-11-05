using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine.Entities.Enemies.TurnCannon;
using Xunit;

namespace XSharp.Tests;

public class TurnCannonCycleTests
{
    private static string Fixture(string name) => Path.Combine(AppContext.BaseDirectory, "Fixtures", "TurnCannon", name);

    private static IEnumerable<int[]> Rows(int subtype) => File.ReadLines(Fixture($"turn-cannon-original-{subtype:x2}.csv"))
        .Skip(1).Select(line => line.Split(',').Select(value => int.Parse(value, CultureInfo.InvariantCulture)).ToArray());

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(128)]
    [InlineData(129)]
    public void EveryCycleTickMatchesTheOriginalEmulatorTrace(int subtype)
    {
        int phaseFrame = -1;
        TurnCannonState? previous = null;
        var shots = new List<int>();
        foreach (var row in Rows(subtype))
        {
            var actual = TurnCannonCycle.Sample(row[0]);
            int pointer = row[6];
            if ((subtype & 1) != 0) pointer -= 0x5E;
            var expectedState = row[2] == 4 ? TurnCannonState.TURNING_TO_SHOT_DIAGONALLY
                : pointer < 0xDD18 ? TurnCannonState.SHOOTING_DIAGONALLY
                : pointer < 0xDD27 ? TurnCannonState.TURNING_TO_SHOT_HORIZONTALLY : TurnCannonState.SHOOTING_HORIZONTALLY;
            phaseFrame = previous == expectedState ? phaseFrame + 1 : 0;
            previous = expectedState;
            Assert.Equal(expectedState, actual.State);
            Assert.Equal(phaseFrame, actual.PhaseFrame);
            Assert.Equal((row[7] & 0x7F) - ((subtype & 1) != 0 ? 9 : 0), actual.Image);
            Assert.Equal(row[9] != 0, (subtype & 0x80) != 0 && actual.PauseBase);
            Assert.Equal(row[2] == 6 && row[4] == 1, actual.ShootDiagonal);
            Assert.Equal(row[2] == 6 && row[4] == 2, actual.ShootHorizontal);
            if (actual.ShootDiagonal || actual.ShootHorizontal) shots.Add(row[0]);
        }
        Assert.Equal(new[] { 81, 190, 308, 417 }, shots);
    }

    [Theory]
    [InlineData(0, TurnCannonState.TURNING_TO_SHOT_DIAGONALLY, false)]
    [InlineData(48, TurnCannonState.TURNING_TO_SHOT_DIAGONALLY, false)]
    [InlineData(49, TurnCannonState.SHOOTING_DIAGONALLY, false)]
    [InlineData(50, TurnCannonState.SHOOTING_DIAGONALLY, true)]
    [InlineData(117, TurnCannonState.SHOOTING_DIAGONALLY, true)]
    [InlineData(118, TurnCannonState.TURNING_TO_SHOT_HORIZONTALLY, false)]
    [InlineData(157, TurnCannonState.TURNING_TO_SHOT_HORIZONTALLY, false)]
    [InlineData(158, TurnCannonState.SHOOTING_HORIZONTALLY, true)]
    [InlineData(226, TurnCannonState.SHOOTING_HORIZONTALLY, true)]
    [InlineData(227, TurnCannonState.TURNING_TO_SHOT_DIAGONALLY, false)]
    public void PhaseAndParentPauseEdgesMatchOriginalUpdates(long tick, TurnCannonState state, bool paused)
    {
        var frame = TurnCannonCycle.Sample(tick);
        Assert.Equal(state, frame.State);
        Assert.Equal(paused, frame.PauseBase);
    }

    [Fact]
    public void RepeatedSamplingAndVeryOldEntitiesKeepTheSameCycle()
    {
        for (int tick = 0; tick < TurnCannonCycle.Period; tick++)
        {
            var expected = TurnCannonCycle.Sample(tick);
            Assert.Equal(expected, TurnCannonCycle.Sample(tick));
            Assert.Equal(expected, TurnCannonCycle.Sample(227_000_000_000L + tick));
        }
        Assert.Throws<ArgumentOutOfRangeException>(() => TurnCannonCycle.Sample(-1));
        Assert.Equal(TurnCannonCycle.Sample(long.MaxValue % 227), TurnCannonCycle.Sample(long.MaxValue));
    }

    [Fact]
    public void ReferenceFilesRetainTheirCapturedProvenance()
    {
        using var metadata = JsonDocument.Parse(File.ReadAllText(Fixture("capture.json")));
        Assert.Equal("449A00631208FBCC8D58209E66D0D488674B7FB1", metadata.RootElement.GetProperty("rom_sha1").GetString());
        Assert.Equal("Snes9x", metadata.RootElement.GetProperty("core").GetString());
        foreach (var file in metadata.RootElement.GetProperty("files_sha256").EnumerateObject())
        {
            // Normalize the captured CSV line endings so Git autocrlf does not invalidate the provenance check.
            string contents = File.ReadAllText(Fixture(file.Name)).Replace("\r\n", "\n").Replace("\n", "\r\n");
            Assert.Equal(file.Value.GetString(), Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(contents))));
        }
    }

    [SourceRomFact]
    public void OriginalAnimationCommandsAndTimerGateReproduceTheCapturedFrames()
    {
        byte[] rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        Assert.Equal("449A00631208FBCC8D58209E66D0D488674B7FB1", Convert.ToHexString(SHA1.HashData(rom)));
        Assert.Equal(Convert.FromHexString("A930853960C639D028E639A50F8902"), rom[0x399C3..0x399D2]);
        foreach (int subtype in new[] { 0, 1, 0x80, 0x81 })
        {
            var original = new OriginalAnimationStepper(rom, subtype);
            foreach (var row in Rows(subtype))
            {
                original.Tick();
                Assert.Equal(row[2], original.State);
                Assert.Equal(row[4], original.Flags);
                Assert.Equal(row[5], original.Timer);
                Assert.Equal(row[6], original.Pointer & 0xFFFF);
                Assert.Equal(row[7], original.Image | 0x80);
                Assert.Equal(row[8], original.Countdown);
                Assert.Equal(row[9] != 0, original.Paused);
            }
        }
    }

    // A deliberately different oracle: interpret original ROM animation commands and flag branches.
    // Production uses a sampled timeline; this reference advances the original countdown and script pointer.
    private sealed class OriginalAnimationStepper(byte[] rom, int subtype)
    {
        public int State { get; private set; }
        public int Flags { get; private set; }
        public int Timer { get; private set; }
        public int Pointer { get; private set; }
        public int Image { get; private set; }
        public int Countdown { get; private set; }
        public bool Paused { get; private set; }
        private static int Offset(int address) => ((address >> 16) & 0x7F) * 0x8000 + (address & 0x7FFF);
        private int Word(int address) => System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(rom.AsSpan(Offset(address)));
        private void Load(int animation)
        {
            int table = 0xAFA000 + 0x8D * 3;
            int start = Word(table) | (rom[Offset(table) + 2] << 16);
            Pointer = start + Word(start + animation * 2);
            ReadCommand();
        }
        private void ReadCommand()
        {
            int offset = Offset(Pointer);
            Timer = rom[offset];
            Flags = rom[offset + 1];
            Image = rom[offset + 2];
        }
        private void Initialize()
        {
            Load((subtype & 1) == 0 ? 0 : 8);
            Countdown = 48;
            State = 4;
        }
        private void AdvanceAnimation()
        {
            if (--Timer != 0) return;
            Pointer += 3;
            if ((Flags & 0x80) != 0) Pointer += (short)Word(Pointer);
            ReadCommand();
        }
        public void Tick()
        {
            if (State == 0)
                Initialize();
            else if (State == 4)
            {
                if (--Countdown == 0)
                {
                    Countdown = 1;
                    if ((Flags & 2) != 0)
                    {
                        Load((subtype & 1) == 0 ? 1 : 9);
                        State = 6;
                        return;
                    }
                }
                AdvanceAnimation();
            }
            else
            {
                AdvanceAnimation();
                Paused = false;
                if ((Flags & 0x80) != 0) Initialize();
                else Paused = (subtype & 0x80) != 0 && Flags != 0;
            }
        }
    }

    private sealed class SourceRomFactAttribute : FactAttribute
    {
        public SourceRomFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")))
                Skip = "Set XSHARP_TEST_ROM_X1 to a headerless Mega Man X USA ROM for source checks.";
        }
    }
}
