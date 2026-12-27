using System.Runtime.InteropServices;
using System.Security.Cryptography;
using XSharp.Engine;
using Xunit;

namespace XSharp.Tests;

public sealed class X2StagVentArtTests
{
    [Theory]
    [InlineData(0, 32, 16, 64, 24, "51CC683B8E280F3FA9DBC96246892B158E1197BA139C9DA269B8413253B85E9C")]
    [InlineData(3, 8, 8, 16, 16, "B2166E7FA156C6C9DEBBC4FDC372F81013A58D92FC5FEEB55550BD68B992032C")]
    [InlineData(9, 32, 9, 16, 8, "291EAF22FFE7011311B39E73DA134F94B4A96A3718408E6E4E5D475FD3274890")]
    [InlineData(17, 17, 17, 19, 16, "5B665B3FE2A6F8381D2103C220C20AA589015E92BEC3239C8629FDA88DAF485E")]
    public void X2StagRiseUsesTheFullScatterAndOriginalPivots(int image, int x, int y, int width, int height, string digest)
    {
        using var stream = GetType().Assembly.GetManifestResourceStream("Objects/X2/StagVent.bin");
        Assert.NotNull(stream);
        using var reader = new BinaryReader(stream);
        var colors = NativeObjectArt.ReadColors(reader);
        var group = NativeObjectArt.ReadGroup(reader, "Original", 19, reader.ReadBytes(92 * 32), colors);
        Assert.Equal(stream.Length, stream.Position);
        var frame = group.Frames[image];
        Assert.Equal((x, y, width, height), (frame.X, frame.Y, frame.Width, frame.Height));
        Assert.Equal(digest, Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(frame.Pixels.AsSpan()))));
    }
}
