using NAudio.Wave;
using System.Buffers.Binary;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Audio.Tests;

public sealed class ChannelVolumeProviderTests
{
    [Fact]
    public void AttenuationReadsTheCurrentFormatOncePerBuffer()
    {
        var samples = new byte[4096];
        var input = new Moq.Mock<IWaveProvider>();
        input.SetupGet(p => p.WaveFormat).Returns(new WaveFormat(44100, 16, 2));
        input.Setup(p => p.Read(samples, 0, samples.Length)).Returns(samples.Length);
        var provider = new ChannelVolumeProvider(input.Object) { Volume = 0.5f };
        Assert.Equal(samples.Length, provider.Read(samples, 0, samples.Length));
        input.VerifyGet(p => p.WaveFormat, Moq.Times.Once);
    }

    [Theory]
    [InlineData(8)]
    [InlineData(16)]
    [InlineData(24)]
    [InlineData(32)]
    public void IntegerAttenuationKeepsSourceBytesAndCallbackBoundaries(int bits)
    {
        int size = bits / 8;
        byte[] pcm = bits switch
        {
            8 => [0, 255],
            16 => [0, 128, 255, 127],
            24 => [0, 0, 128, 255, 255, 127],
            _ => [0, 0, 0, 128, 255, 255, 255, 127]
        };
        byte[] original = (byte[]) pcm.Clone();
        using var source = new RawSourceWaveStream(new MemoryStream(pcm), new WaveFormat(44100, bits, 1));
        var provider = new ChannelVolumeProvider(source) { Volume = 0.5f };
        byte[] buffer = Enumerable.Repeat((byte) 0x55, pcm.Length + 6).ToArray();
        Assert.Equal(size, provider.Read(buffer, 3, size));
        Assert.Equal(size, provider.Read(buffer, 3 + size, size));
        Assert.Equal(0, provider.Read(buffer, 3, size));
        Assert.Equal(original, pcm);
        Assert.All(buffer[..3], b => Assert.Equal(0x55, b));
        Assert.All(buffer[(3 + pcm.Length)..], b => Assert.Equal(0x55, b));
        if (bits == 8)
            Assert.Equal(new byte[] { 64, 192 }, buffer[3..5]);
        if (bits == 16)
            Assert.Equal(-16384, BinaryPrimitives.ReadInt16LittleEndian(buffer.AsSpan(3)));
        if (bits == 24)
            Assert.Equal(new byte[] { 0, 0, 192 }, buffer[3..6]);
        if (bits == 32)
            Assert.Equal(-1073741824, BinaryPrimitives.ReadInt32LittleEndian(buffer.AsSpan(3)));
    }

    [Theory]
    [InlineData(32)]
    [InlineData(64)]
    public void FloatAttenuationKeepsSampleCountAndCannotChangeTheDecodedSource(int bits)
    {
        byte[] pcm = bits == 32 ? BitConverter.GetBytes(0.75f) : BitConverter.GetBytes(0.75);
        byte[] original = (byte[]) pcm.Clone();
        var format = WaveFormat.CreateCustomFormat(WaveFormatEncoding.IeeeFloat, 44100, 1, 44100 * pcm.Length, pcm.Length, bits);
        using var source = new RawSourceWaveStream(new MemoryStream(pcm), format);
        var provider = new ChannelVolumeProvider(source) { Volume = 0.5f };
        byte[] output = new byte[pcm.Length];
        Assert.Equal(output.Length, provider.Read(output, 0, output.Length));
        Assert.Equal(0.375, bits == 32 ? BitConverter.ToSingle(output) : BitConverter.ToDouble(output));
        Assert.Equal(original, pcm);
    }

    [Fact]
    public void ZeroGainConsumesTheMusicTimelineAndRestoresAtTheNextSample()
    {
        byte[] pcm = [0x34, 0x12, 0x78, 0x56, 0xBC, 0x1A];
        using var source = new RawSourceWaveStream(new MemoryStream(pcm), new WaveFormat(32040, 16, 1));
        var provider = new ChannelVolumeProvider(source) { Volume = 0 };
        byte[] output = Enumerable.Repeat((byte)0x55, 6).ToArray();
        Assert.Equal(4, provider.Read(output, 1, 4));
        Assert.Equal(4, source.Position);
        Assert.Equal(new byte[] { 0x55, 0, 0, 0, 0, 0x55 }, output);
        provider.Volume = 1;
        Assert.Equal(2, provider.Read(output, 0, 2));
        Assert.Equal(new byte[] { 0xBC, 0x1A }, output[..2]);
        Assert.Equal(6, source.Position);
        Assert.Equal(new byte[] { 0x34, 0x12, 0x78, 0x56, 0xBC, 0x1A }, pcm);
    }

    [Fact]
    public void MutedUnsignedPcmUsesItsCorrectSilenceLevel()
    {
        using var source = new RawSourceWaveStream(new MemoryStream(new byte[] { 0, 255 }), new WaveFormat(44100, 8, 1));
        var provider = new ChannelVolumeProvider(source) { Volume = 0 };
        byte[] output = new byte[2];
        Assert.Equal(2, provider.Read(output, 0, 2));
        Assert.Equal(new byte[] { 128, 128 }, output);
    }
}
