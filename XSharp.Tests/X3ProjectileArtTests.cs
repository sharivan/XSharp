using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class X3ProjectileArtTests
{
    [Theory]
    [InlineData("GravityWell", "9B9AD8E9BE213B697D7028577D806D20985C51AD2EB7D65224BFD109B10CE026")]
    [InlineData("FrostShield", "2A8447711E40471D16E1F50B8825E7A2369FDE75FEAA84B8102F772E5A88F2C9")]
    public void PackageIncludesOriginalTransfersAndObjLists(string weapon, string hash)
    {
        using var stream = typeof(X3ProjectileArtTests).Assembly.GetManifestResourceStream($"Weapons/X3/{weapon}.bin");
        Assert.NotNull(stream);
        Assert.Equal(hash, Convert.ToHexString(SHA256.HashData(stream)));
    }

    // Independent decoding of the supplied X3 data, centered on the actor origin.
    // Keep boundaries at the transfer changes to localize stale tile regressions.
    [Theory]
    [InlineData("GravityWell", 31, 0, 15, "93B2D6B118B67567E88DC91A44EB879E4E0519DC3561C987500B23981E1D66D2")]
    [InlineData("GravityWell", 31, 15, 22, "9785302EDF4F57BC5A84185706105FAC924E5668DF3DBC1D86A7C54B73E685EF")]
    [InlineData("GravityWell", 31, 22, 31, "12E0FDDF3ED30B3B1B2A605B8163DBF3F15C8404F08F66C908C67AE29C7E2A65")]
    [InlineData("FrostShield", 63, 0, 24, "00968DAE6FE7EFBE69253D78698A669D4C14E17F7CF1FF3000963D2C4C0091FB")]
    [InlineData("FrostShield", 63, 24, 41, "F19A9C5CFC77B2941FE4A4C551AC41F4DE94A04E2A7BFDA4417252767077CDFD")]
    [InlineData("FrostShield", 63, 41, 50, "081E10BC42278AF9AAF2700B44CFF687EEA00823EA607A5C83AFFC95EEFDFAE8")]
    [InlineData("FrostShield", 63, 50, 58, "D42380F793C23989FE44750C2ED5C29B24D6CEC4433DA7E47270E830AC2A893A")]
    [InlineData("FrostShield", 63, 58, 63, "6CC5BA9D7E49CB79451E88DE829772495DB29DAF631B7207C9507950D52812FE")]
    public void ProjectileFramesKeepTheirOriginColorsAndPriority(string weapon, int count, int first, int end, string expected)
    {
        using var stream = typeof(X3ProjectileArtTests).Assembly.GetManifestResourceStream($"Weapons/X3/{weapon}.bin");
        Assert.NotNull(stream);
        var group = NativeObjectArt.ReadProjectile(stream, count);
        Assert.Equal("Original", group.Name);
        Assert.Equal(count, group.Frames.Length);
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var canvas = new int[192 * 192];
        foreach (var frame in group.Frames[first..end])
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

    [Theory]
    [InlineData("01")] // Image index past the end of a single-frame sequence.
    [InlineData("000101002000")] // Misaligned destination.
    [InlineData("000100202000")] // Outside the OBJ page.
    [InlineData("000100000000")] // Empty transfer.
    [InlineData("00000100000030")] // OBJ refers to a tile that was never loaded.
    public void RejectInvalidProjectileData(string payload)
    {
        using var stream = new MemoryStream([.. new byte[32], .. Convert.FromHexString(payload)]);
        Assert.Throws<InvalidDataException>(() => NativeObjectArt.ReadProjectile(stream, 1));
    }
}

public sealed partial class LadderGapPhysicsTests
{
    [ContactSourceFact]
    public void X3ProjectileArtMatchesTransfersInAnimationOrder()
    {
        var rom = XSharp.Tools.Enemies.RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        // Exercise the original script order independently of the packet's packing order.
        Check(false, [0, 1, 2, 2, 3, 0]);
        Check(false, [4, 5, 6, 7, 8]);
        Check(true, [0, 1, 4, 5, 6, 7]);
        Check(true, [2, 3, 4, 5, 8, 9]);
        Check(true, [10, 12, 15, 16, 14]);
        Check(true, [10, 13, 17]);
        Check(true, [10, 11]);

        void Check(bool frost, byte[] selectors)
        {
            string name = frost ? "FrostShield" : "GravityWell";
            using var packet = typeof(X3ProjectileArtTests).Assembly.GetManifestResourceStream($"Weapons/X3/{name}.bin");
            Assert.NotNull(packet);
            var frames = NativeObjectArt.ReadProjectile(packet, frost ? 63 : 31).Frames;
            int table = frost ? 0x05E485 : 0x05E31D;
            int obj = rom.Number(0x0D8000 + (frost ? 16 : 15) * 3, 3);
            using var palette = new BinaryReader(new MemoryStream(rom.Read(frost ? 0x0CB060 : 0x0CB040, 32)));
            var colors = NativeObjectArt.ReadColors(palette);
            byte[] tiles = new byte[128 * 32];
            if (!frost)
                rom.Read(0x2CC640, 128).CopyTo(tiles, 0x58 * 32);
            else if (selectors[0] != 10)
            {
                rom.Read(0x2CDE20, 0x700).CopyTo(tiles, 0x30 * 32);
                rom.Read(0x2CE520, 0x100).CopyTo(tiles, 0x70 * 32);
            }

            foreach (byte selector in selectors)
            {
                var script = frost ? X3FrostShieldData.Get(selector) : X3GravityWellData.Get(selector);
                foreach (var entry in script.Entries)
                {
                    int image = entry.Frame;
                    int record = table + rom.Number(table + 2 * image, 2);
                    for (; rom.Number(record) != 0; record += 6)
                    {
                        int dest = rom.Number(record + 4, 2);
                        int size = rom.Number(record) * 16;
                        rom.Read(rom.Number(record + 1, 3), size).CopyTo(tiles, ((dest & 0x7FFF) - 0x6000) * 2);
                        if ((dest & 0x8000) != 0) break;
                    }
                    int address = rom.Number(obj + 3 * image, 3);
                    using var parts = new BinaryReader(new MemoryStream(rom.Read(address, 1 + 4 * rom.Number(address))));
                    var live = NativeObjectArt.ReadFrame(parts, tiles, colors, 192, 192);
                    var packed = frames[image];
                    Assert.Equal((live.X, live.Y, live.Width, live.Height), (packed.X, packed.Y, packed.Width, packed.Height));
                    Assert.Equal(live.Pixels, packed.Pixels);
                }
            }
        }
    }
}
