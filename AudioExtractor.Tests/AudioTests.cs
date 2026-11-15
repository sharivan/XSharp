using System.Text;
using XSharp.Tools.Audio;
using Xunit;
namespace AudioExtractor.Tests;

public class AudioTests
{
    static byte[] Routine() => Convert.FromHexString("DA5A08E210A000E231AEA30B9D720B989D730BE8E88A291E8DA30B287AFA6B");
    [Fact]
    public void QueueSignatureMustBeCompleteUniqueAndConsistent()
    {
        var code = Routine();
        Assert.Equal(0, AudioRom.FindQueueRoutine(code));
        Assert.Throws<InvalidDataException>(() => AudioRom.FindQueueRoutine(code[..^1]));
        Assert.Throws<InvalidDataException>(() => AudioRom.FindQueueRoutine(code.Concat(code).ToArray()));
        code[25] = 0;
        Assert.Throws<InvalidDataException>(() => AudioRom.FindQueueRoutine(code));
    }
    [Fact]
    public void HarnessCallsOriginalUploadAndMusicRoutinesWithoutChangingSourceBytes()
    {
        byte[] image = new byte[32768];
        Convert.FromHexString("A200A98080").CopyTo(image, 0x20);
        image[0x80] = 0xA0;
        Convert.FromHexString("8402C23029FF0085000A6500AA").CopyTo(image, 0x200);
        Convert.FromHexString("E230A8B9").CopyTo(image, 0x300);
        Convert.FromHexString("DA5A08C220E210A90201").CopyTo(image, 0x400);
        var source = (byte[])image.Clone();
        var rom = new AudioRom("x1", "test", image, 0, 0, 0, 0);
        var patched = rom.HarnessImage(30);
        Assert.Equal(source, image);
        Assert.Equal(Convert.FromHexString("E230A900A000200082"), patched[0x80..0x89]);
        Assert.True(patched.AsSpan(0x80, 50).IndexOf(Convert.FromHexString("A91E20008320008480FB")) >= 0);
        Assert.Throws<ArgumentOutOfRangeException>(() => rom.HarnessImage(49));
        Assert.Throws<InvalidDataException>(() => rom.HarnessImage(null, new byte[] { 255 }));
    }
    [Fact] public void UnknownRomsAreRejectedBeforeAnyPatching() => Assert.Throws<InvalidDataException>(() => AudioRom.Read(new byte[32768]));
    [Fact]
    public void AudibleBoundsUseStereoFramesAndHandleNegativeFullScale()
    {
        Assert.Equal((1, 2), WaveFile.AudibleRange(new short[] { 0, 0, 0, 20, short.MinValue, 0, 0, 0 }));
        Assert.Equal((2, 0), WaveFile.AudibleRange(new short[] { 0, 0, 4, -4 }));
        Assert.Throws<ArgumentException>(() => WaveFile.AudibleRange(new short[] { 0 }));
    }
    [Fact]
    public void WaveHeaderMatchesItsPcmPayloadAndKeepsSignedLittleEndianSamples()
    {
        string file = Path.GetTempFileName();
        try
        {
            WaveFile.Write(file, 32040, new short[] { short.MinValue, 32767, 1, -1 });
            byte[] b = File.ReadAllBytes(file);
            Assert.Equal(52, b.Length);
            Assert.Equal("RIFF", Encoding.ASCII.GetString(b, 0, 4));
            Assert.Equal(44, BitConverter.ToInt32(b, 4));
            Assert.Equal(32040, BitConverter.ToInt32(b, 24));
            Assert.Equal(8, BitConverter.ToInt32(b, 40));
            Assert.Equal(new byte[] { 0, 128, 255, 127, 1, 0, 255, 255 }, b[44..]);
        }
        finally { File.Delete(file); }
    }
    [Fact]
    public void WaveRejectsPartialStereoFramesAndInvalidRates()
    {
        Assert.Throws<ArgumentException>(() => WaveFile.Write("unused.wav", 32040, new short[] { 1 }));
        Assert.Throws<ArgumentException>(() => WaveFile.Write("unused.wav", 0, Array.Empty<short>()));
    }
}
