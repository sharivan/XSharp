using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using XSharp.Gameplay.X2;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X2PlayerAnimationClockTests
{
    [Fact]
    public void AllCapturedAnimationAndGraphicsCommandsReproduceEveryIntermediateNativeState()
    {
        string directory = Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2");
        string text = File.ReadAllText(Path.Combine(directory, "player-animation-graphics-events-gap.csv")).Replace("\r\n", "\n");
        using var metadata = JsonDocument.Parse(File.ReadAllText(Path.Combine(directory, "x2-player-animation-source.json")));
        var meta = metadata.RootElement;
        Assert.Equal(meta.GetProperty("fixture_sha256").GetString(), Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text))));
        var clock = new X2PlayerAnimationClock();
        clock.ImportInitialState((ushort) meta.GetProperty("initial_script").GetInt32(), (byte) meta.GetProperty("initial_remaining").GetInt32(),
            (byte) meta.GetProperty("initial_frame_flags").GetInt32());
        var graphics = new X2SpriteGraphicsControl();
        graphics.Reset((byte) meta.GetProperty("initial_cached_frame").GetInt32());
        int count = 0;
        foreach (string line in text.Split('\n', StringSplitOptions.RemoveEmptyEntries).Skip(1))
        {
            string[] row = line.Split(',');
            switch (row[2])
            {
                case "set":
                    clock.Set(byte.Parse(row[3]));
                    break;
                case "advance":
                    clock.Advance();
                    break;
                case "restore-countdown":
                    clock.RestorePreviousCountdown();
                    Assert.Equal(byte.Parse(row[3]), clock.State.Remaining);
                    break;
                case "graphics":
                    var update = graphics.Step(clock.State.FrameFlags, row[8] != "0", byte.Parse(row[9]), ushort.Parse(row[10]), ushort.Parse(row[11]), X2PlayerGraphicsData.Bank05);
                    clock.ApplyGraphicsUpdate(update.FrameFlags);
                    string requests = string.Join(';', update.Transfers.Select(transfer => $"{transfer.VramIncrement}:{transfer.DestinationWord}:{transfer.SourceAddress}:{transfer.ByteCount}"));
                    Assert.True(row[12] == requests, $"Graphics sequence {row[0]}, native frame {row[1]}: expected {row[12]}, got {requests}.");
                    break;
                default:
                    throw new InvalidDataException("Unknown animation fixture command.");
            }
            int[] expected = row[4..8].Select(int.Parse).ToArray();
            var state = clock.State;
            int[] actual = [state.Remaining, state.Flags, state.FrameFlags, state.ScriptAddress];
            Assert.True(expected.SequenceEqual(actual), $"Animation sequence {row[0]}, native frame {row[1]}, {row[2]}: expected {string.Join(',', expected)}, got {string.Join(',', actual)}.");
            count++;
        }
        Assert.Equal(meta.GetProperty("events").GetInt32(), count);
        Assert.Equal(0, meta.GetProperty("event_counts").GetProperty("countdown").GetInt32());
    }

    [Fact]
    public void InvalidSelectionDoesNotAlterTheClockOrRetainedCountdown()
    {
        var clock = new X2PlayerAnimationClock();
        clock.ImportInitialState(0xA51D, 3, 25);
        clock.Set(3);
        var expected = clock.State;
        Assert.Throws<ArgumentOutOfRangeException>(() => clock.Set(133));
        Assert.Equal(expected, clock.State);
        clock.RestorePreviousCountdown();
        Assert.Equal(3, clock.State.Remaining);
    }

    [Fact]
    public void PendingCountdownRestorationSurvivesASnapshotBetweenSequenceSelectionAndRestore()
    {
        var clock = new X2PlayerAnimationClock();
        clock.ImportInitialState(0xA51D, 3, 25);
        clock.Set(3);
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(clock);
        stream.Position = 0;
        var restored = (X2PlayerAnimationClock) serializer.ReadObject();
        restored.RestorePreviousCountdown();
        restored.Advance();
        Assert.Equal(new X2PlayerAnimationState(2, 130, 162, 0xA5CE), restored.State);
    }

    [Fact]
    public void ShootingSequenceSwapRestoresItsOwnPreviousCountdownBeforeAdvancing()
    {
        var clock = new X2PlayerAnimationClock();
        clock.ImportInitialState(0xA51D, 3, 25);
        clock.Set(3);
        Assert.Equal(4, clock.State.Remaining);
        clock.RestorePreviousCountdown();
        Assert.Equal(3, clock.State.Remaining);
        clock.Advance();
        Assert.Equal(new X2PlayerAnimationState(2, 130, 162, 0xA5CE), clock.State);
    }

    [Fact]
    public void RepeatedImageEntriesRetainTheNativePendingFlagWithoutUploadingAgain()
    {
        var clock = new X2PlayerAnimationClock();
        clock.Set(79);
        byte frame = (byte) (clock.State.FrameFlags & 127);
        clock.ApplyGraphicsUpdate(frame);
        byte remaining = clock.State.Remaining;
        clock.Advance();
        Assert.Equal(remaining - 1, clock.State.Remaining);
        Assert.Equal(frame, clock.State.FrameFlags);
        for (int update = 1; update < remaining; update++)
            clock.Advance();
        Assert.Equal(frame | 128, clock.State.FrameFlags);
        var graphics = new X2SpriteGraphicsControl();
        graphics.Reset(frame);
        var result = graphics.Step(clock.State.FrameFlags, false, 0, 0, 0, []);
        Assert.Empty(result.Transfers);
        clock.ApplyGraphicsUpdate(result.FrameFlags);
        Assert.Equal(frame | 128, clock.State.FrameFlags);
    }

    [Fact]
    public void AliasStartsAtItsOwnEntryAndLoopsBackIntoTheSharedWalkScript()
    {
        var script = X2PlayerAnimationData.Get(10);
        Assert.Equal(1, script.InitialEntry);
        var clock = new X2PlayerAnimationClock();
        clock.Set(10);
        Assert.Equal(0xA580, clock.State.ScriptAddress);
        int duration = script.Entries.Skip(script.InitialEntry).Sum(entry => entry.Duration);
        for (int update = 0; update < duration; update++)
            clock.Advance();
        Assert.Equal(0xA57D, clock.State.ScriptAddress);
    }

    [Fact]
    public void ImportedCountdownRetainsNativeByteUnderflowAndEntry()
    {
        var clock = new X2PlayerAnimationClock();
        clock.ImportInitialState(0xA4D1, 0, 0);
        clock.Advance();
        Assert.Equal(255, clock.State.Remaining);
        Assert.Equal(0xA4D1, clock.State.ScriptAddress);
    }

    [Fact]
    public void GraphicsCannotChangeTheImageOrRecreateAPendingRequest()
    {
        var clock = new X2PlayerAnimationClock();
        clock.Set(73);
        clock.ApplyGraphicsUpdate(0);
        var expected = clock.State;
        Assert.Throws<ArgumentException>(() => clock.ApplyGraphicsUpdate(1));
        Assert.Throws<ArgumentException>(() => clock.ApplyGraphicsUpdate(128));
        Assert.Equal(expected, clock.State);
    }

    [Fact]
    public void RestoredAliasAndPendingGraphicsReproduceSubsequentAnimation()
    {
        var clock = new X2PlayerAnimationClock();
        clock.Set(10);
        for (int step = 0; step < 7; step++)
            clock.Advance();
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(clock);
        stream.Position = 0;
        var restored = (X2PlayerAnimationClock) serializer.ReadObject();
        for (int step = 0; step < 100; step++)
        {
            Assert.Equal(clock.State, restored.State);
            clock.Advance();
            restored.Advance();
            if (step % 7 == 0)
            {
                clock.ApplyGraphicsUpdate((byte) (clock.State.FrameFlags & 127));
                restored.ApplyGraphicsUpdate((byte) (restored.State.FrameFlags & 127));
            }
        }
    }

    [SourceRomFact]
    public void AllGeneratedPlayerScriptsRetainOriginalEntriesAliasesAndLoopTargets()
    {
        byte[] rom = ReadRom();
        int Offset(int address) => ((address & 0x7F0000) >> 1) | (address & 0x7FFF);
        ushort Word(int address) => (ushort) (rom[Offset(address)] | (rom[Offset(address + 1)] << 8));
        for (int id = 0; id < 133; id++)
        {
            var script = X2PlayerAnimationData.Get((byte) id);
            int expected = 0x2FA222 + Word(0x2FA222 + id * 2);
            Assert.Equal(expected, 0x2F0000 | script.Address + script.InitialEntry * 3);
            for (int entry = 0; entry < script.Entries.Length; entry++)
            {
                int address = 0x2F0000 | script.Address + entry * 3;
                var actual = script.Entries[entry];
                Assert.Equal(rom[Offset(address)], actual.Duration);
                Assert.Equal(rom[Offset(address + 1)], actual.Flags);
                Assert.Equal(rom[Offset(address + 2)], actual.Frame);
            }
            int marker = 0x2F0000 | script.Address + (script.Entries.Length - 1) * 3;
            Assert.True((rom[Offset(marker + 1)] & 128) != 0);
            int target = marker + 3 + unchecked((short) Word(marker + 3));
            Assert.Equal(target, 0x2F0000 | script.Address + script.Loop * 3);
        }
        Assert.Throws<ArgumentOutOfRangeException>(() => X2PlayerAnimationData.Get(133));
    }

    internal static byte[] ReadRom()
    {
        byte[] rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        if (rom.Length % 0x8000 == 512)
            rom = rom[512..];
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", Convert.ToHexString(SHA1.HashData(rom)));
        return rom;
    }
    private sealed class SourceRomFactAttribute : FactAttribute
    {
        public SourceRomFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the documented X2 USA ROM to check original player animation.";
        }
    }
}
