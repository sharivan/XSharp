using System.Buffers.Binary;
using System.Runtime.InteropServices;
using XSharp.Gameplay.X2;
using XSharp.Graphics.Snes;
using Xunit;

namespace XSharp.Tests;

public sealed class X2SpriteProjectionTests
{
    private const int Data = 13 * 0x8000 + 0x200;

    [Fact]
    public void ARejectedLastPartLeavesOnlyItsXAndClearsNoHighTableGroup()
    {
        var image = X2Cx4SpriteWorkTests.Image(3);
        ReadOnlySpan<byte> parts = [0x20, 253, 241, 249, 0xC4, 1, 0, 1, 0, 23, 240, 255];
        parts.CopyTo(image.AsSpan(Data + 1));
        var storage = new byte[546];
        storage.AsSpan().Fill(0xA5);
        var oam = storage.AsSpan(1, 544);
        X2Cx4SpriteRecord[] records = [new(0, 0x80, 0x2B, 0) { X = 65535, TilePage = 8 }];
        Assert.Equal(2, X2SpriteProjection.Project(oam, image, 0, 0, 16, records));
        Assert.Equal(2, X2Cx4SpriteWork.Measure(image, 0, 16, records).Accepted);
        Assert.Equal([252, 241, 1, 0x2B, 0, 0, 9, 0xEF, 22, 240, 0xA5, 0xA5], oam.Slice(64, 12).ToArray());
        Assert.Equal(3, oam[516]);
        Assert.Equal(0xA5, oam[517]);
        Assert.Equal(240, oam[509]);
        Assert.Equal(0xA5, oam[63]);
        Assert.Equal(0xA5, oam[515]);
        Assert.Equal(0xA5, storage[0]);
        Assert.Equal(0xA5, storage[^1]);
    }

    [Fact]
    public void LargeMirrorsUseTheComponentSizeAndWrapTheTileWithinThePage()
    {
        var image = X2Cx4SpriteWorkTests.Image(1);
        ReadOnlySpan<byte> part = [0x2A, 4, 254, 254];
        part.CopyTo(image.AsSpan(Data + 1));
        var oam = new byte[544];
        Assert.Equal(1, X2SpriteProjection.Project(oam, image, 24, 64, 0,
            [new(0, 0, 0xC6, 74) { X = 27, TilePage = 4 }]));
        Assert.Equal([239, 252, 2, 0xCE], oam[..4]);
        Assert.Equal(3, oam[512]);
    }

    [Fact]
    public void FillingTheLastGroupStopsBeforeReadingTheNextActor()
    {
        var image = X2Cx4SpriteWorkTests.Image(5);
        for (int i = 0; i < 5; i++) image[Data + 1 + 4 * i] = 32;
        var oam = new byte[544];
        X2Cx4SpriteRecord[] records = [new(0, 0, 0, 223) { X = 256 }, default];
        Assert.Equal(4, X2SpriteProjection.Project(oam, image, 0, 0, 124, records));
        Assert.Equal(4, X2Cx4SpriteWork.Measure(image, 0, 124, records).Accepted);
        Assert.Equal(0xFF, oam[^1]);
        Assert.Equal(223, oam[509]);
        Assert.Equal(0, oam[493]);
    }

    [Fact]
    public void TimingOnlyRecordsAndUnsupportedLayoutsAreNeverGuessed()
    {
        var oam = new byte[544];
        foreach (int n in new[] { -4, 1, 126, 128 })
            Assert.Throws<ArgumentOutOfRangeException>(() => X2SpriteProjection.Project(oam, [], 0, 0, n, []));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            X2SpriteProjection.Project(oam, [], 0, 0, 0, new X2Cx4SpriteRecord[65]));
        Assert.Throws<ArgumentException>(() => X2SpriteProjection.Project(oam, [], 0, 0, 0, [default]));
        Assert.Throws<ArgumentException>(() => X2SpriteProjection.Project(new byte[543], [], 0, 0, 0, []));
        Assert.Throws<InvalidDataException>(() => X2SpriteProjection.Project(oam, [], 0, 0, 0, [new(0,0,0,0) { X = 0 }]));
        Assert.Throws<ArgumentException>(() => X2SpriteProjection.HealthMeter(new byte[512], 1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => X2SpriteProjection.HealthMeter(oam, 1, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => X2SpriteProjection.HealthMeter(oam, 1, 33));
    }

    [Theory]
    [InlineData(0, 16, "50864082308230822084")]
    [InlineData(8, 16, "50864080308230822084")]
    [InlineData(0x87, 16, "50864280328230822084")]
    [InlineData(16, 16, "50864080308030822084")]
    [InlineData(0xFF, 32, "5086408030802080108010820084")]
    public void OnlyTheFirstMeterIsWritten(int life, int capacity, string expected)
    {
        var oam = new byte[544];
        X2SpriteProjection.HealthMeter(oam, (byte)life, (byte)capacity);
        byte[] parts = Convert.FromHexString(expected);
        for (int i = 0; i < 16; i++)
        {
            Assert.Equal(8, oam[4 * i]);
            Assert.Equal(0x34, oam[4 * i + 3]);
            Assert.Equal(i * 2 < parts.Length ? parts[i * 2] : 224, oam[4 * i + 1]);
            Assert.Equal(i * 2 < parts.Length ? parts[i * 2 + 1] : 0x80, oam[4 * i + 2]);
        }
        Assert.Equal([0xAA, 0xAA, 0xAA, 0xAA, 0], oam[512..517]);
        Assert.Equal(0, oam[64]);
    }

    [Fact]
    public void SelectedWeaponUsesNineSharedSlotsForEveryPackedEnergyValue()
    {
        var buffer = new byte[544];
        using var hash = System.Security.Cryptography.IncrementalHash.CreateHash(
            System.Security.Cryptography.HashAlgorithmName.SHA256);
        for (int energy = 0; energy < 256; energy++)
        {
            X2SpriteProjection.HealthMeter(buffer, 26, 26, (byte)energy);
            Assert.Equal(0x84, buffer[26]);
            Assert.Equal(0x28, buffer[30]);
            Assert.Equal(0, buffer[64]);
            hash.AppendData(buffer.AsSpan(28, 36));
        }
        Assert.Equal("D0AD93FADF0337B1B5CB878A27DB76486D54E15A8AF82FDA06D6FAEFF7DA17F1",
            Convert.ToHexString(hash.GetHashAndReset()));
        X2SpriteProjection.HealthMeter(buffer, 26, 26);
        Assert.Equal(8, buffer[28]);
        Assert.Equal(224, buffer[29]);
    }

    private const uint Red = 0xFFFF0000, Green = 0xFF00FF00, Blue = 0xFF0000FF;
    private readonly byte[] video = new byte[65536], colors = new byte[512], table = new byte[544];
    private readonly uint[] pixels = new uint[256 * 224];

    public X2SpriteProjectionTests()
    {
        X2SpriteProjection.Project(table, [], 0, 0, 0, []);
        BinaryPrimitives.WriteUInt16LittleEndian(colors.AsSpan(2), 31);
        BinaryPrimitives.WriteUInt16LittleEndian(colors.AsSpan(129 * 2), 31 << 5);
        BinaryPrimitives.WriteUInt16LittleEndian(colors.AsSpan(145 * 2), 31 << 10);
        video[0xC000] = 0x80;
        video[0xC020] = 0xC0;
        table[1] = table[5] = 0;
        table[3] = 0x10;
        table[6] = 1;
        table[7] = 0x32;
    }

    [Theory]
    [InlineData(0x10)]
    [InlineData(0x30)]
    public void FirstOpaqueTexelWinsBeforePriorityIsComparedToBackgrounds(int priority)
    {
        table[3] = (byte)priority;
        uint[] palette = SnesTileRenderer.Palette(colors);
        var storage = new byte[5];
        var owner = storage.AsSpan(1, 3);
        var result = new uint[3];
        var prior = new uint[3];
        SnesTileRenderer.Objects(result, 3, 1, video, palette, table, 0xC000, 0x2000, owner);
        SnesTileRenderer.Objects(prior, 3, 1, video, palette, table, 0xC000, 0x2000);
        Assert.Equal(prior, result);
        Assert.Equal([Green, Blue, 0u], result);
        Assert.Equal([0, 0, 1, 255, 0], storage);
        Assert.Throws<ArgumentException>(() => SnesTileRenderer.Objects(result, 3, 1, video, palette, table,
            0xC000, 0x2000, storage));
        Assert.Throws<ArgumentException>(() => SnesTileRenderer.Objects(result, 3, 1, video, palette, table,
            0xC000, 0x2000, video.AsSpan(0, 3)));
        Assert.Throws<ArgumentException>(() => SnesTileRenderer.Objects(result, 3, 1, video, palette, table,
            0xC000, 0x2000, table.AsSpan(0, 3)));
        Assert.Throws<ArgumentException>(() => SnesTileRenderer.Objects(result, 3, 1, video, palette, table,
            0xC000, 0x2000, MemoryMarshal.AsBytes(result.AsSpan())[..3]));
    }

    [Theory]
    [InlineData(0x10, 0xA000, false, Red)]
    [InlineData(0x20, 0xA000, false, Green)]
    [InlineData(0x20, 0xA000, true, Red)]
    [InlineData(0x30, 0xB000, true, Green)]
    [InlineData(0x20, 0xB000, true, Red)]
    [InlineData(0x10, 0x1000, false, Green)]
    [InlineData(0x00, 0x1000, false, Red)]
    [InlineData(0x30, 0x1000, true, Red)]
    public void OnlyTheWinningObjCompetesWithEachBackground(int priority, int map, bool high, uint expected)
    {
        table[3] = (byte)priority;
        video[map] = 1;
        if (high) video[map + 1] = 32;
        video[map == 0x1000 ? 0x12 : 0x2022] = 0x80;
        new X2Mode1Display().Draw(pixels, video, colors, table, 0, 0, 0, 0, 15);
        Assert.Equal(expected, pixels[0]);
        Assert.Equal(Blue, pixels[1]);
    }

    [Theory]
    [InlineData(3, 17, 17, 17)]
    [InlineData(4, 12, 6, 0)]
    [InlineData(7, 12, 6, 0)]
    public void OnlyUpperObjBanksSubtractBeforeBrightnessEvenWhenBg3IsDisabled(int bank, int red, int green, int blue)
    {
        table[3] = (byte)(0x30 | bank << 1);
        BinaryPrimitives.WriteUInt16LittleEndian(colors.AsSpan(2 * (129 + bank * 16)), 0x7FFF);
        video[0x1000] = 1;
        video[0x1001] = 32;
        video[0x12] = 0x80;
        var display = new X2Mode1Display();
        void Draw(bool third, byte b) => display.Draw(pixels, video, colors, table, 0, 0, 0, 0, 8,
            showBg3: third, objectSubtraction: (8, 20, b));
        Draw(true, 31);
        Assert.Equal(SnesTileRenderer.Color(17), pixels[0]);
        Draw(false, 31);
        Assert.Equal(SnesTileRenderer.Color((ushort)(red | green << 5 | blue << 10)), pixels[0]);
        Assert.Throws<ArgumentOutOfRangeException>(() => Draw(false, 32));
    }

    [Fact]
    public void TheFirst32ObjectsAreEvaluatedButTheLastOfThemFetchesFirst()
    {
        var display = new X2Mode1Display();
        void Draw() => display.Draw(pixels, video, colors, table, 0, 0, 0, 0, 15);
        // 32 eligible objects. Slot 0 draws at X=0. All remaining slots
        // except slot 1 have transparent patterns but still consume time.
        for (int i = 0; i < 32; i++)
        {
            table[4 * i + 1] = 0;
            if (i >= 2) table[4 * i + 2] = 8;
        }
        table[512] = 0x0A; // 34 columns
        Draw();
        Assert.Equal(Green, pixels[0]);
        Assert.Equal(Green, pixels[8]);
        table[512] = 0x2A; // 35 columns. Only the left column of slot 0 fits.
        Draw();
        Assert.Equal(Green, pixels[0]);
        Assert.Equal(0xFF000000u, pixels[8]);
        table[8] = 255; // The second column of slot 2 is off screen.
        Draw();
        Assert.Equal(Green, pixels[8]);
        table[4 * 32] = 32;
        table[4 * 32 + 1] = 0;
        Draw();
        Assert.Equal(0xFF000000u, pixels[32]); // Slot 32 is outside the first 32.
        table[8] = 128;
        table[512] |= 0x10; // Move slot 2 entirely off the left edge.
        Draw();
        Assert.Equal(Green, pixels[32]);
        table[8] = 0; // X = -256 counts despite producing no visible texels.
        Draw();
        Assert.Equal(0xFF000000u, pixels[32]);
        Assert.Equal(0xFF000000u, pixels[8]);
    }

    [Fact]
    public void FadeRoundsBeforeExpansionAndClearsThePreviousDisplay()
    {
        var display = new X2Mode1Display();
        display.Draw(pixels, video, colors, table, 0, 0, 0, 0, 8);
        Assert.Equal(SnesTileRenderer.Color(17 << 5), pixels[0]);
        display.Draw(pixels, video, colors, table, 0, 0, 0, 0, 0);
        Assert.All(pixels, p => Assert.Equal(0xFF000000u, p));
        Assert.Throws<ArgumentException>(() => display.Draw(pixels, video, colors, table.AsSpan(0, 543), 0, 0, 0, 0, 0));
        Assert.Throws<ArgumentException>(() => display.Draw(pixels, video.AsSpan(0, 65535), colors, table, 0, 0, 0, 0, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => display.Draw(pixels, video, colors, table, 0, 0, 0, 0, 16));
    }
}
