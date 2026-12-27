using System.Security.Cryptography;
using XSharp.MegaEDX;
using Xunit;

namespace XSharp.Tests;

public sealed class StageGraphicsTransferTests
{
    [Fact]
    public void FinalLiteralAtTheEighthBitDoesNotFetchAnotherControlByte()
    {
        byte[] source = [0, 1, 2, 3, 4, 5, 6, 7, 8];
        var target = new byte[8];
        Assert.Equal(9, CompressionCore.GFXRLE(source, 0, target, 0, 0, 8, 1));
        Assert.Equal(source[1..], target);
    }

    [Fact]
    public void EmptyTransferConsumesNoBytes()
    {
        Assert.Equal(0, CompressionCore.GFXRLE([], 0, [], 0, 0, 0, 2));
    }

    [Fact]
    public void LastBackReferenceCannotWritePastTheRequestedPrefix()
    {
        // One literal followed by a run of six copies at distance one.
        byte[] source = [0x40, 0x29, 6 << 2, 1];
        byte[] target = [9, 0, 0, 0, 0, 9, 9, 9];
        Assert.Equal(4, CompressionCore.GFXRLE(source, 0, target, 1, 0, 4, 2));
        Assert.Equal(new byte[] { 9, 0x29, 0x29, 0x29, 0x29, 9, 9, 9 }, target);
    }

    [Theory]
    [InlineData(4, 0)]
    [InlineData(4, 1)]
    [InlineData(0, 1)]
    public void InvalidRunsCannotReadPreviousBufferContents(byte count, byte distance)
    {
        byte[] destination = [1, 2, 3, 4, 5];
        Assert.Throws<InvalidDataException>(() => CompressionCore.GFXRLE(
            [0x80, (byte)(count << 2), distance], 0, destination, 1, 0, 4, 1));
        Assert.Equal(new byte[] { 1, 2, 3, 4, 5 }, destination);
    }

    [Fact]
    public void X1PartialGroupHonorsTheLimitAndSourceAndDestinationOffsets()
    {
        byte[] source = [0, 0, 0x40, 1, 2];
        byte[] target = [9, 9, 9, 9, 9];
        Assert.Equal(3, CompressionCore.GFXRLE(source, 1, target, 1, 1, 3, 0));
        Assert.Equal(new byte[] { 9, 1, 2, 1, 9 }, target);
    }

    private sealed class StageRomAttribute : FactAttribute
    {
        public StageRomAttribute(int game)
        {
            if (!File.Exists(Environment.GetEnvironmentVariable($"XSHARP_TEST_ROM_X{game}")))
                Skip = $"Set XSHARP_TEST_ROM_X{game} to test the initial stage graphics.";
        }
    }

    private sealed class Loader : MMXCore
    {
        internal byte[] Buffer => vram;
        internal byte[] Font => fontCache;
        internal ushort Destination => tileCmpDest;
        internal ushort TransferLength => tileCmpSize;
        internal ushort Consumed => tileCmpRealSize;
    }

    [StageRom(1)]
    public void X1FontStopsAtGlyph240() => CheckFont(1, 240);

    [StageRom(2)]
    public void X2FontStopsAtGlyph160() => CheckFont(2, 160);

    [StageRom(3)]
    public void X3FontStopsAtGlyph160() => CheckFont(3, 160);

    private static void CheckFont(int game, int glyphs)
    {
        using var loader = new Loader();
        Assert.True(loader.LoadNewRom(Environment.GetEnvironmentVariable($"XSHARP_TEST_ROM_X{game}")!));
        Assert.Equal(game, loader.CheckROM());
        Array.Fill(loader.Font, (byte)0xB5);
        loader.LoadFont();
        int offset = game == 1 ? 0x400 : 0x800;
        Assert.Equal(game == 1
            ? "e8691b2ac85fd10e878d9811590c9ca8b1bb8123b200988ff1e4d42c5d2e5033"
            : "d16c423b1e6c241d073de9843c85eeca8518226dfd50476962363102f68c38ce",
            Convert.ToHexStringLower(SHA256.HashData(loader.Font.AsSpan(offset, glyphs * 64))));
        Assert.True(loader.Font.AsSpan(offset + glyphs * 64, (256 - glyphs) * 64)
            .IndexOfAnyExcept((byte)0) < 0);
    }

    [StageRom(1)]
    public void AllX1InitialTransfers() => Check(1, 13, "1e3987cb3a1fca31f3cab8cc40c76c3dfe434cf01652ed25576f893b57501567");

    [StageRom(2)]
    public void AllX2InitialTransfers() => Check(2, 13, "6d01e71bae035259bbc851ee251ec428e8dd14bc23bf39b003762590066400d6");

    [StageRom(3)]
    public void AllX3InitialTransfers() => Check(3, 15, "acb6ebe223b1ec18d679739cabdc61ec525957b28fb2b8cdfd9851dab4b32ec9");

    // Independently decoded stage selector 4 + 2*level. Each entry contributes
    // four little-endian words followed by just the verified resource output.
    private static void Check(int game, int levels, string digest)
    {
        using var loader = new Loader();
        Assert.True(loader.LoadNewRom(Environment.GetEnvironmentVariable($"XSHARP_TEST_ROM_X{game}")!));
        Assert.Equal(game, loader.CheckROM());
        using var data = new MemoryStream();
        using var writer = new BinaryWriter(data);
        for (ushort stage = 0; stage < levels; stage++)
        {
            loader.SetLevel(stage, 0);
            Array.Fill(loader.Buffer, (byte)0xB5);
            loader.LoadGFXs();
            ushort produced = (game, stage) switch
            {
                (2, 3) => 25376,
                (3, 0) => 32160,
                _ => loader.TransferLength
            };
            // X3's last selector points at resource $0F (font). Its VRAM
            // word is $0100, below the base of the stage cache.
            Assert.Equal(game == 3 && stage == 14 ? 0xE200 : 0x200, loader.Destination);
            Assert.True(loader.Buffer.AsSpan(0, loader.Destination).IndexOfAnyExcept((byte)0xB5) < 0);
            Assert.True(loader.Buffer.AsSpan(loader.Destination + produced).IndexOfAnyExcept((byte)0xB5) < 0,
                $"X{game}/{stage:D2} overwrote bytes after the {produced}-byte resource.");
            writer.Write(loader.Destination);
            writer.Write(loader.TransferLength);
            writer.Write(produced);
            writer.Write(loader.Consumed);
            writer.Write(loader.Buffer, loader.Destination, produced);
        }
        Assert.Equal(digest, Convert.ToHexStringLower(SHA256.HashData(data.ToArray())));
    }
}
