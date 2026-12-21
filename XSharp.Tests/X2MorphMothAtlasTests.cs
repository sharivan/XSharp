using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Moq;
using XSharp.Bosses.X2;
using XSharp.Graphics;
using Xunit;

namespace XSharp.Tests;

public sealed class X2MorphMothAtlasTests
{
    [Fact]
    public void EmbeddedSheetCoversEveryScriptPoseAndRetainsVerifiedPixelsAndPivots()
    {
        using var stream = typeof(MorphMothAtlas).Assembly.GetManifestResourceStream("XSharp.Bosses.X2.Assets.MorphMoth.png");
        Assert.NotNull(stream);
        var pixels = RgbSheetReader.Read(stream, 315, 701);
        var texture = new Mock<ITexture>();
        texture.SetupGet(t => t.Width).Returns(315);
        texture.SetupGet(t => t.Height).Returns(701);
        var pinned = GCHandle.Alloc(pixels, GCHandleType.Pinned);
        try
        {
            texture.Setup(t => t.LockRectangle(false)).Returns(new DataRectangle(pinned.AddrOfPinnedObject(), 315 * 4));
            typeof(MorphMothAtlas).GetMethod("PrepareCrops", BindingFlags.Static | BindingFlags.NonPublic)!
                .Invoke(null, [texture.Object]);
            texture.Verify(t => t.UnlockRectangle(), Times.Once());
        }
        finally { pinned.Free(); }

        using var verified = new MemoryStream();
        using var writer = new BinaryWriter(verified);
        foreach (var (group, scripts, count) in new[] { (0x4E, 7, 10), (0x4F, 16, 16), (0x50, 12, 23), (0x69, 2, 5) })
        {
            Assert.NotEmpty(MorphMothAtlas.Sequence(group));
            Assert.Equal(MorphMothAtlas.Sheet, MorphMothAtlas.Palette(group));
            for (int script = 0; script < scripts; ++script)
                for (int age = 0; age < 128; ++age)
                    Assert.InRange(MorphMothAnimation.Pose(group, script, age), 0, count - 1);

            for (int pose = 0; pose < count; ++pose)
            {
                var cut = MorphMothAtlas.Body(group, pose);
                Assert.InRange(cut.X, 0, 315 - cut.Width);
                Assert.InRange(cut.Y, 0, 701 - cut.Height);
                // Keep the native reference independent of the sheet's approximate poses.
                bool exact = group is 0x4F or 0x69 || group == 0x50 && pose is <= 4 or 6 or 9 or 10 or 11 or 12 or 15;
                if (exact)
                {
                    writer.Write(cut.Width);
                    writer.Write(cut.Height);
                    writer.Write(cut.HotspotX);
                    writer.Write(cut.HotspotY);
                }
                int visible = 0;
                for (int y = cut.Y; y < cut.Y + cut.Height; ++y)
                    for (int x = cut.X; x < cut.X + cut.Width; ++x)
                    {
                        int rgb = pixels[315 * y + x];
                        if (rgb is 0x8888D8 or 0xFF00FF)
                            rgb = 0;
                        else
                            ++visible;
                        if (exact)
                            writer.Write(rgb);
                    }
                Assert.True(visible > 0);
            }
        }

        // Independently decoded X2 $4A, $4B and $73 resources. See review/morph-moth/Art.md.
        Assert.Equal("F335E6CC82F27FB615C1D8E0FB70FBBD010B102E2AB67E01F2CE8F33110BA4D2",
            Convert.ToHexString(SHA256.HashData(verified.ToArray())));
    }
}
