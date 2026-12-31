using System.Buffers.Binary;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2Mode1VideoMemoryTests
{
    private static X2Mode1VideoMemory Empty(byte[] image) =>
        new(image, new byte[65536], new byte[512], new byte[512]);

    [Fact]
    public void OpeningPagesAreCopiedAndOnlyFullPagesAreAccepted()
    {
        byte[] vram = new byte[65536], cgram = new byte[512], shadow = new byte[512];
        vram[^1] = 4;
        cgram[0] = 5;
        shadow[0] = 6;
        var video = new X2Mode1VideoMemory(default, vram, cgram, shadow);
        vram[^1] = cgram[0] = shadow[0] = 0;
        Assert.Equal(4, video.Vram[^1]);
        Assert.Equal(5, video.Cgram[0]);
        video.Upload([], true, false, 0, default);
        Assert.Equal(6, video.Cgram[0]);
        Assert.Throws<ArgumentException>(() => new X2Mode1VideoMemory(default, vram.AsSpan(1), cgram, shadow));
        Assert.Throws<ArgumentException>(() => new X2Mode1VideoMemory(default, vram, cgram.AsSpan(1), shadow));
        Assert.Throws<ArgumentException>(() => new X2Mode1VideoMemory(default, vram, cgram, shadow.AsSpan(1)));
    }

    [Fact]
    public void QueueOrderIncludesTheCurrentDecoderAndWordAddressedDestinations()
    {
        byte[] image = new byte[0x10000];
        image.AsSpan(0x8001, 16).Fill(1);
        var video = Empty(image);
        byte[] decoded = new byte[24];
        decoded.AsSpan(8).Fill(2);
        video.Upload([new(128, 0x7FF4, 0x018001, 16), new(128, 0x7FF8, 0x7FC008, 16)],
            false, false, 0xC000, decoded);
        Assert.Equal(0, video.Vram[^25]);
        Assert.True(video.Vram[^24..^16].IndexOfAnyExcept((byte)1) < 0);
        Assert.True(video.Vram[^16..].IndexOfAnyExcept((byte)2) < 0);
    }

    [Fact]
    public void InvalidMemoryRangesAreNotMirroredIntoOtherResources()
    {
        var video = Empty(new byte[0x38000]);
        void Send(int source, ushort word = 0x6000, byte increment = 128) =>
            video.Upload([new(increment, word, source, 16)], false, false, 0x4000, new byte[32]);
        Assert.Throws<InvalidDataException>(() => Send(0x7F3FFF));
        Assert.Throws<InvalidDataException>(() => Send(0x7F4011));
        Assert.Throws<InvalidDataException>(() => video.Upload([new(128, 0x6000, 0x7FFFF8, 16)],
            false, false, 0xFFF0, new byte[32]));
        Assert.Throws<InvalidDataException>(() => Send(0x010000));
        Assert.Throws<InvalidDataException>(() => Send(0x01FFF1));
        Assert.Throws<InvalidDataException>(() => Send(0x078000));
        Assert.Throws<NotSupportedException>(() => Send(0x018000, 0x7FF9));
        Assert.Throws<NotSupportedException>(() => Send(0x018000, increment: 0x81));
        Assert.Throws<InvalidDataException>(() => video.StageColors(0x8000, 511, 1));
        Assert.Throws<InvalidDataException>(() => video.StageColors(0xFFFF, 0, 1));
        Assert.Throws<InvalidDataException>(() => video.StageProgram(0xFFFF, 0));
        Assert.Throws<InvalidDataException>(() => video.StageProgram(0, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => video.StageBuster(8));
        Assert.Throws<ArgumentOutOfRangeException>(() => video.StageWeapon(1));
        Assert.Throws<ArgumentOutOfRangeException>(() => video.StageWeapon(22));
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void NormalNmiGrantsTheFullShadowBeforeThePlayerWindow(bool full, bool player)
    {
        byte[] shadow = new byte[512];
        Array.Fill(shadow, (byte)7);
        var video = new X2Mode1VideoMemory(default, new byte[65536], new byte[512], shadow);
        video.Upload([], full, player, 0, default);
        byte[] expected = new byte[512];
        if (full) Array.Fill(expected, (byte)7);
        else if (player) Array.Fill(expected, (byte)7, 0x120, 96);
        Assert.True(video.Cgram.SequenceEqual(expected));
    }

    [Theory]
    [InlineData(0, false, 10)]
    [InlineData(2, false, 20)]
    [InlineData(4, false, 30)]
    [InlineData(6, false, 20)]
    [InlineData(0, true, 20)]
    [InlineData(4, true, 20)]
    public void TheLastArmWriterWinsAtTheGrantedNmi(byte applied, bool restore, int expected)
    {
        var image = new byte[0x38000];
        void Word(int offset, ushort value) =>
            BinaryPrimitives.WriteUInt16LittleEndian(image.AsSpan(0x30000 + offset), value);
        Word(0x2F88, 0x136);
        Word(0x2F8C, 0x138);
        void Program(int selector, int slot, byte value)
        {
            Word(0x17A + selector, (ushort)(0x9000 + slot * 8));
            image[0x31000 + slot * 8] = 1;
            Word(0x1001 + slot * 8, (ushort)(0x8200 + slot * 2));
            image[0x31003 + slot * 8] = (byte)(selector == 0x100 ? 0x90 : 0x80);
            image[0x28200 + slot * 2] = value;
        }
        Program(0x136, 0, 10);
        Program(0x100, 1, 20);
        Program(0x138, 2, 30);
        var video = Empty(image);
        var queue = new X2GraphicsTransferQueue { Video = video };
        queue.RequestPalette();
        queue.ApplyArmDisplay(new(applied, false), restore);
        Assert.False(queue.PalettePending);
        Assert.Equal(restore ? 2 : 1, queue.PlayerPaletteRequests);
        Assert.Equal(0, video.Cgram[0x120]);
        Assert.Throws<ArgumentOutOfRangeException>(() => queue.ServiceNormalNmi(new(), [0], default));
        Assert.Equal(0, video.Cgram[0x120]);
        var elapsed = queue.ServiceNormalNmi(new(), default, default);
        var timingOnly = new X2GraphicsTransferQueue();
        timingOnly.ApplyArmDisplay(new(applied, false), restore);
        Assert.Equal(timingOnly.ServiceNormalNmi(new(), default, default), elapsed);
        Assert.Equal(expected, video.Cgram[0x120]);
        Assert.Equal(0, queue.PlayerPaletteRequests);
    }

    [Fact]
    public void ObjectProgramBiasWrapsBeforeEachRowIndexIsAdded()
    {
        byte[] image = new byte[0x38000];
        image[0x3017B] = 0x90;
        new byte[] { 2, 0, 0x80, 0x80, 1, 4, 0x80, 0x82, 0 }.CopyTo(image, 0x31000);
        new byte[] { 1, 2, 3, 4, 5, 6 }.CopyTo(image, 0x28000);
        var video = Empty(image);
        video.StageProgram(0, 0xC0);
        video.Upload([], false, true, 0, default);
        Assert.Equal(0, video.Cgram[0x180]);
        video.Upload([], true, true, 0, default);
        Assert.True(video.Cgram.Slice(0x180, 6).SequenceEqual(image.AsSpan(0x28000, 6)));
    }

    [Theory]
    [InlineData(0, 7, 0)]
    [InlineData(7, 8, 1)]
    [InlineData(8, 15, 0)]
    [InlineData(8, 0, -1)]
    [InlineData(0xFFFF, 0, 1)]
    [InlineData(0, 0xFFFF, -1)]
    [InlineData(0, 0x8000, 1)]
    [InlineData(0x8000, 0, 1)]
    public void DiagonalMovementStreamsColumnsThenRowsIntoTheSelectedLayer(ushort prior, ushort current, int direction)
    {
        byte[] image = new byte[35 * 8];
        for (int i = 0; i < image.Length; i++) image[i] = (byte)i;
        foreach (bool background in new[] { false, true })
        {
            var video = Empty(image);
            int index = 0;
            byte[] expected = new byte[65536];
            ushort Map(bool layer, ushort x, ushort y)
            {
                Assert.Equal(background, layer);
                Assert.NotEqual(0, direction);
                int dx = index < 16 ? direction > 0 ? 256 : 0 : 16 * (index - 16);
                int dy = index < 16 ? 16 * index : direction > 0 ? 232 : 0;
                Assert.Equal((current + dx) & 0xFFF0, x);
                Assert.Equal((current + dy) & 0xFFF0, y);
                int word = (layer ? 0x5800 : 0x5000) + (x / 256 % 2) * 1024 + y / 16 % 16 * 64 + x / 16 % 16 * 2;
                index++;
                image.AsSpan(index * 8, 4).CopyTo(expected.AsSpan(word * 2));
                image.AsSpan(index * 8 + 4, 4).CopyTo(expected.AsSpan((word + 32) * 2));
                return (ushort)index;
            }
            video.Stream(prior, prior, current, current, background, 0x008000, Map);
            Assert.Equal(direction == 0 ? 0 : 34, index);
            Assert.True(video.Vram.SequenceEqual(expected));
        }
    }
}
