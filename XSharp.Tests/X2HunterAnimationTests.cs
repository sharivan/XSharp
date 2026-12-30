using System.Security.Cryptography;
using XSharp.Bosses.X2;
using XSharp.Engine;
using Xunit;

namespace XSharp.Tests;

public sealed class X2HunterAnimationTests
{
    [Theory]
    [InlineData("AgileBody", 224, 18, 8, 92, 116, "BB7B5C4720F17AF8F003D864D8F94A49CB5C6CDF5BC6634FDD2D76422C704552")]
    [InlineData("AgileBlade", 22, 14, 2, 24, 112, "BCCFD883D14B0AE4D8DD28D06F25E23D9AF2A727E4900A6D3B99D0F173A136F8")]
    [InlineData("SergesBody", 174, 28, 14, 50, 55, "D3E4861E903B98E8091019D042EB72154B5A51A5AB4A293C90601ACD06B17F28")]
    [InlineData("X2FinalZero", 128, 54, 26, 67, 64, "4102416F6A386C7C3D307BFCAC4E8AF98F2B32D665A142AD0BCDB98066CAD1C4")]
    [InlineData("X2FinalDebris", 14, 9, 9, 16, 16, "533E9382A6B6200F2B14C8380E18EAD01A73953B93EC5544EDD3F2C94DB3E447")]
    [InlineData("X2NeoSigma", 208, 36, 18, 88, 112, "E2E23A5B9D8162A135F5A3BC0059DE105A8501E9B2DE4153D7A6D850EBF8F585")]
    public void X2HunterSheetsUseOnlyResidentTilesAndMatchEveryAnimationSelector(string name, int count, int poses,
        int selectors, int width, int height, string digest)
    {
        using var stream = GetType().Assembly.GetManifestResourceStream("Objects/X2/" + name + ".bin");
        if (stream == null && !File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2"))) return;
        Assert.NotNull(stream);
        using var reader = new BinaryReader(stream);
        var colors = NativeObjectArt.ReadColors(reader);
        _ = NativeObjectArt.ReadColors(reader);
        if (name == "X2FinalZero") _ = NativeObjectArt.ReadColors(reader);
        var tiles = reader.ReadBytes(count * 32);
        Assert.Equal(count * 32, tiles.Length);
        var resident = Enumerable.Repeat(true, count).ToArray();
        if (name == "AgileBlade")
            Array.Fill(resident, false, 11, 5);

        var frames = new NativeObjectArt.Frame[poses];
        for (int i = 0; i < poses; i++)
            frames[i] = NativeObjectArt.ReadFrame(reader, tiles, colors, width, height, resident);
        Assert.Equal(width, frames.Max(f => f.Width));
        Assert.Equal(height, frames.Max(f => f.Height));
        var bank = new X2HunterAnimation(reader.ReadBytes((int)(stream.Length - stream.Position)), selectors, poses);
        using var trace = new MemoryStream();
        for (int selector = 0; selector < selectors; selector++)
        {
            var cursor = bank.Select(selector);
            for (int i = 0; i < 320; i++)
            {
                trace.WriteByte(cursor.Remaining);
                trace.WriteByte(cursor.Flags);
                trace.WriteByte(cursor.Pose);
                Assert.InRange((int)cursor.Pose, 0, poses - 1);
                cursor = bank.Advance(cursor);
            }
        }
        Assert.Equal(digest, Convert.ToHexString(SHA256.HashData(trace.ToArray())));
    }

    [Fact]
    public void X2HunterAnimationHandlesZeroCountdownAndRejectsBadRestartsOrPoses()
    {
        var bank = new X2HunterAnimation([1, 2, 1, 0, 1, 0, 2, 128, 1], 1, 2);
        var cursor = bank.Select(0);
        for (int i = 0; i < 256; i++)
        {
            Assert.Equal((byte)0, cursor.Pose);
            Assert.False(cursor.Marker);
            cursor = bank.Advance(cursor);
        }
        Assert.True(cursor.Marker);
        Assert.Equal((byte)1, cursor.Pose);
        Assert.Equal(cursor, bank.Advance(bank.Advance(cursor)));
        Assert.Throws<InvalidDataException>(() => new X2HunterAnimation([1, 1, 1, 2, 128, 0], 1, 2));
        Assert.Throws<InvalidDataException>(() => new X2HunterAnimation([1, 1, 0, 2, 128, 2], 1, 2));
        Assert.Throws<InvalidDataException>(() => new X2HunterAnimation([1, 1, 0, 2, 128], 1, 2));
    }
}
