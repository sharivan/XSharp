using System.Text;
using XSharp.Tools.Audio;
using Xunit;

namespace AudioExtractor.Tests;

public class SnesAudioStateTests
{
    static byte[] Snapshot(params byte[][] sounds)
    {
        using var stream = new MemoryStream();
        stream.Write("#!s9xsnp:0012\nCPU:000004:"u8);
        stream.Write(new byte[] { 1, 2, 3, 4 });
        foreach (var sound in sounds)
        {
            stream.Write(Encoding.ASCII.GetBytes($"SND:{sound.Length:D6}:"));
            stream.Write(sound);
        }
        stream.Write("TIM:000004:"u8);
        stream.Write(new byte[] { 5, 6, 7, 8 });
        return stream.ToArray();
    }

    [Fact]
    public void ResourceOverlaysPreserveCpuTimersDspStateAndOriginalBaseline()
    {
        var sound = Enumerable.Repeat((byte) 0xA5, 65536 + 512).ToArray();
        byte[] baseline = Snapshot(sound), original = (byte[]) baseline.Clone();
        var common = new AudioBankBlock(0x4700, 0, [0xA5, 0xA5]);
        var overlay = new AudioBankBlock(0x4701, 0, [1, 2]);
        byte[] result = SnesAudioState.WithResources(baseline, [common], [overlay], 0x1C00);
        int ram = SnesAudioState.FindSoundBlock(baseline);
        Assert.Equal(original, baseline);
        Assert.Equal((byte) 1, result[ram + 0x4701]);
        Assert.Equal((byte) 2, result[ram + 0x4702]);
        result[ram + 0x4701] = 0xA5;
        result[ram + 0x4702] = 0xA5;
        Assert.Equal(baseline, result); // Every other serialized byte is unchanged.
    }

    [Fact]
    public void NoOpOverlayAndRepeatedUploadOrderAreDeterministic()
    {
        byte[] baseline = Snapshot(new byte[65536 + 512]);
        var common = new AudioBankBlock(0x4700, 0, [0, 0]);
        Assert.Equal(baseline, SnesAudioState.WithResources(baseline, [common], [common], 0x1C00));
        var first = new AudioBankBlock(0x4700, 0, [1, 2]);
        var second = new AudioBankBlock(0x4701, 0, [3]);
        var result = SnesAudioState.WithResources(baseline, [common], [first, second], 0x1C00);
        int ram = SnesAudioState.FindSoundBlock(result);
        Assert.Equal(new byte[] { 1, 3 }, result[(ram + 0x4700)..(ram + 0x4702)]);
    }

    [Fact]
    public void UnknownLayoutsActiveResourcesAndDynamicRamWritesAreRejected()
    {
        byte[] baseline = Snapshot(new byte[65536 + 512]);
        Assert.Throws<InvalidDataException>(() => SnesAudioState.WithResources(baseline,
            [new(0x4700, 0, [1])], [], 0x1C00));
        Assert.Throws<InvalidDataException>(() => SnesAudioState.WithResources(baseline,
            [], [new(0xF2, 0, [1])], 0x1C00));
        Assert.Throws<InvalidDataException>(() => SnesAudioState.WithResources(baseline,
            [], [new(65535, 0, [1, 2])], 0x1C00));
        Assert.Throws<InvalidDataException>(() => SnesAudioState.FindSoundBlock(new byte[256]));
        Assert.Throws<InvalidDataException>(() => SnesAudioState.FindSoundBlock(Snapshot(new byte[65536])));
    }

    [Fact]
    public void TaggedParserRejectsDuplicatesAndTruncationRatherThanScanningRamForMagic()
    {
        byte[] sound = new byte[65536 + 512];
        "SND:999999:"u8.CopyTo(sound.AsSpan(100));
        Assert.True(SnesAudioState.FindSoundBlock(Snapshot(sound)) > 0);
        Assert.Throws<InvalidDataException>(() => SnesAudioState.FindSoundBlock(Snapshot(sound, sound)));
        byte[] state = Snapshot(sound);
        Assert.Throws<InvalidDataException>(() => SnesAudioState.FindSoundBlock(state[..^1]));
    }
}
