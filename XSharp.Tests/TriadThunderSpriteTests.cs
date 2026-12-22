using System.Security.Cryptography;
using XSharp.Engine;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [ContactSourceFact]
    public void TriadThunderSelectionAndShotUploadsMatchTheX3ProgramTable()
    {
        var rom = XSharp.Tools.Enemies.RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal(Convert.FromHexString("18693EA8222F8700"), rom.Read(0x04DCD9, 8));
        Assert.Equal(Convert.FromHexString("A038222F8700"), rom.Read(0x019A56, 6));
        Assert.Equal(Convert.FromHexString("A03A222F8700"), rom.Read(0x01B18D, 6));
        Assert.Equal(Convert.FromHexString("0003006500AB2C4000006700AE2C"), rom.Read(0x0699C7, 14));
        Assert.Equal(Convert.FromHexString("0004006300A72CFF"), rom.Read(0x069976, 8));
        Assert.Equal(Convert.FromHexString("E000006340AE2C8000006420AF2CFF"), rom.Read(0x06997E, 15));
        Assert.Equal(Convert.FromHexString("10E0AF8000"), rom.Read(0x06842D, 5));
    }

    [Fact]
    public void TriadThunderPreservesEveryObjOriginColorAndPriority()
    {
        using var stream = typeof(LadderGapPhysicsTests).Assembly.GetManifestResourceStream(BaseEngine.TriadThunderResource);
        Assert.NotNull(stream);
        var group = BaseEngine.ReadTriadThunderFrames(stream);
        Assert.Equal(stream.Length, stream.Position);
        Assert.Equal("Original", group.Name);
        Assert.Equal(48, group.Frames.Length);
        // Independent direct ROM decode on a 192 x 192 canvas centered on the actor.
        Check(0, 10, "09B48820DA3AECDD2595066378D26254F66136C6FBEEB9525D67BC5B8D7AC058");
        Check(10, 40, "0E147095BA8A6670470BD8113ED02BF9832473B5277EA4D09DC4287E8A9837BF");
        Check(40, 44, "CEE6AEF4C9BE89DDD7073FDDBE50C88736B6A84E6D92BBB210DD9928EA656E1E");
        Check(44, 48, "86B4CB577055FD58096999BAB58772C1B6155286DFB754546EEE2F0D27FD9F29");

        void Check(int start, int end, string expected)
        {
            using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            var canvas = new int[192 * 192];
            foreach (var frame in group.Frames[start..end])
            {
                Array.Clear(canvas);
                Assert.InRange(96 - frame.X, 0, 192 - frame.Width);
                Assert.InRange(96 - frame.Y, 0, 192 - frame.Height);
                for (int y = 0; y < frame.Height; y++)
                    Array.Copy(frame.Pixels, y * frame.Width, canvas, (96 - frame.Y + y) * 192 + 96 - frame.X, frame.Width);
                hash.AppendData(System.Runtime.InteropServices.MemoryMarshal.AsBytes(canvas.AsSpan()));
            }
            Assert.Equal(expected, Convert.ToHexString(hash.GetHashAndReset()));
        }
    }

    [Fact]
    public void TriadThunderIncludesOriginalProjectileData()
    {
        using var stream = typeof(LadderGapPhysicsTests).Assembly.GetManifestResourceStream("Weapons/X3/TriadThunder.bin");
        Assert.NotNull(stream);
        Assert.Equal(3164, stream.Length);
        Assert.Equal("A46592C7F8864D8F7A471843AA29BEAFAA08BDD1691B782410C3433032AA3201",
            Convert.ToHexString(SHA256.HashData(stream)));
    }
}
