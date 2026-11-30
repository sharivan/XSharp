using System.Text;
using XSharp.Tools.Audio;
using Xunit;
namespace AudioExtractor.Tests;

public class AudioTests
{
    static byte[] Routine()
    {
        return Convert.FromHexString("DA5A08E210A000E231AEA30B9D720B989D730BE8E88A291E8DA30B287AFA6B");
    }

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
        var source = (byte[]) image.Clone();
        var rom = new AudioRom("x1", "test", image, 0, 0, 0, 0);
        var patched = rom.HarnessImage(30);
        Assert.Equal(source, image);
        Assert.Equal(Convert.FromHexString("E230A900A000200082"), patched[0x80..0x89]);
        Assert.True(patched.AsSpan(0x80, 50).IndexOf(Convert.FromHexString("A91E20008320008480FB")) >= 0);
        Assert.Throws<ArgumentOutOfRangeException>(() => rom.HarnessImage(49));
        Assert.Throws<InvalidDataException>(() => rom.HarnessImage(null, new byte[] { 255 }));
    }
    [Fact]
    public void UnknownRomsAreRejectedBeforeAnyPatching()
    {
        Assert.Throws<InvalidDataException>(() => AudioRom.Read(new byte[32768]));
    }

    static AudioRom CatalogFixture(byte directoryBank)
    {
        byte[] image = new byte[0x50000];
        Convert.FromHexString("8402C23029FF0085000A6500AABF008009").CopyTo(image, 0x200);
        image[0x210] = directoryBank;
        Convert.FromHexString("E230A8B90082A8B90083").CopyTo(image, 0x300);
        // All songs select the same valid preset in DB=$86.
        image[0x30300] = 0x10;
        image[0x30301] = 255;
        void Bank(int id, int at, int target, byte[] payload)
        {
            BitConverter.GetBytes((ushort) (at & 0x7FFF)).CopyTo(image, 0x48000 + id * 3);
            image[0x48002 + id * 3] = 0;
            BitConverter.GetBytes((ushort) payload.Length).CopyTo(image, at);
            BitConverter.GetBytes((ushort) target).CopyTo(image, at + 2);
            payload.CopyTo(image, at + 4);
        }
        Bank(0, 0x49000, 0x2C0, new byte[] { 0x6F });
        // Limit=3, entry 0=null, entry 1=$1D00, entry 2=null.
        Bank(1, 0x49100, 0x1C00, new byte[] { 3, 0x38, 0, 0, 0x1D, 0, 0, 0 });
        Bank(2, 0x49200, 0x4700, new byte[] { 1 });
        return new("x1", "fixture", image, 0, 0, 0, 0);
    }
    [Fact]
    public void BankPointersAcceptBothLoRomBankAliasesAndRejectTruncatedTransfers()
    {
        var low = CatalogFixture(0x09);
        var high = CatalogFixture(0x89);
        Assert.Equal(low.ReadBank(1).Single().Data, high.ReadBank(1).Single().Data);
        Assert.Equal(0x1C00, low.ReadBank(1).Single().Target);
        low.Image[0x49100] = 255;
        low.Image[0x49101] = 255;
        Assert.Throws<InvalidDataException>(() => low.ReadBank(1));
    }
    [Fact]
    public void CatalogUsesOriginalDataBankAndOmitsNullEffectPointersAndDuplicateContexts()
    {
        var catalog = CatalogFixture(0x09).Catalog();
        Assert.Equal(33, catalog.Songs.Length);
        Assert.All(catalog.Songs, song => Assert.Equal(0x10, song.Sequence));
        Assert.Equal(3, catalog.EffectCommandLimit);
        Assert.Equal(new int[] { 1 }, Assert.Single(catalog.EffectContexts).Ids);
        Assert.Equal(Enumerable.Range(16, 33).Select(id => $"Song-{id:X2}"), Assert.Single(catalog.EffectContexts).Aliases);
    }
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
