using System.Runtime.InteropServices;
using System.Security.Cryptography;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using XSharp.Tools.Enemies;
using System.Text.Json;
using Xunit;

namespace XSharp.Tests;

public sealed class NativeSpecialWeaponArtTests
{
    [Theory]
    [InlineData("X1", "HomingTorpedo", "homing-torpedo", 128, 768)]
    [InlineData("X1", "FireWave", "fire-wave", 16, 768)]
    [InlineData("X1", "StormTornado", "storm-tornado", 256, 512)]
    [InlineData("X1", "ElectricSpark", "electric-spark", 256, 512)]
    [InlineData("X2", "SilkShot", "silk-shot", 256, 768)]
    [InlineData("X2", "SonicSlicer", "sonic-slicer", 128, 512)]
    [InlineData("X2", "MagnetMine", "magnet-mine", 256, 768)]
    public void OriginalPackageIncludesBothLaunches(string game, string name, string slug, int ordinary, int charged)
    {
        using var stream = GetType().Assembly.GetManifestResourceStream($"Weapons/{game}/{name}.bin");
        Assert.NotNull(stream);
        string root = NativeLevelAnimationTests.Root;
        using var profile = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root, "XSharp.Assets." + game, "Profiles", slug + ".json")));
        var data = profile.RootElement;
        Assert.Equal(slug.Replace('-', '_'), data.GetProperty("id").GetString());
        Assert.Equal(game, data.GetProperty("sourceGame").GetString());
        Assert.Equal(game, data.GetProperty("chargeGame").GetString());
        Assert.Equal(28 * 256, data.GetProperty("energyCapacity").GetInt32());
        Assert.Equal(256, data.GetProperty("minimumShotEnergy").GetInt32());
        Assert.True(data.GetProperty("nativeEnergyCosts").GetBoolean());
        Assert.Equal(ordinary, data.GetProperty("shotCost").GetInt32());
        Assert.Equal(charged, data.GetProperty("chargedShotCost").GetInt32());
    }

    // Independently decoded in selector order, including inherited rows and
    // transparent frames. Each image contributes its pivot, extent and ARGB.
    [Theory]
    [InlineData(OriginalGame.X1, "HomingTorpedo", 2, 32, "4E9B4475F6E7DBA870430444C69D0AB3B79D02F7C67B2DB9C0310BC7F985F7DD")]
    [InlineData(OriginalGame.X1, "FireWave", 8, 26, "BF8DD3C1C4418CC84C0EE4BB2E310366592517B581EF221DF4092FA5195F7E16")]
    [InlineData(OriginalGame.X1, "StormTornado", 10, 58, "32919A24101165502DFF487A54A609BFCEDF2241EF2FB91BB9AE2E8944C499E9")]
    [InlineData(OriginalGame.X1, "ElectricSpark", 12, 13, "3752357BE961A001570BA6E037339DECF3A883C731C1E8013333948780F32F81")]
    [InlineData(OriginalGame.X2, "SilkShot", 6, 30, "A5213E43C0F3EE6223B89D15EA164ED2DA6DB669DE075FD28B697A635DBFA866")]
    [InlineData(OriginalGame.X2, "SonicSlicer", 10, 42, "9544689167FF4738E3C995396E1E212737552C13274674EE4AFE99B456126B29")]
    [InlineData(OriginalGame.X2, "MagnetMine", 14, 28, "EFBA551C38DCC66F96B6307CA12CA637A1580F3CFCB44AA30432B6D46E8A5587")]
    public void EveryComposedImageRetainsItsPivotAndTileOrder(OriginalGame game, string name, int selection, int count, string expected)
    {
        using var stream = GetType().Assembly.GetManifestResourceStream($"Weapons/{game}/{name}.bin");
        Assert.NotNull(stream);
        var art = new NativeSpecialWeaponArt(stream, game, selection);
        Assert.Equal(32, art.PlayerPalette.Length);
        Assert.Equal(count, art.Poses.Frames.Length);
        using var sha = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach (var frame in art.Poses.Frames)
        {
            int[] box = [frame.X, frame.Y, frame.Width, frame.Height];
            sha.AppendData(MemoryMarshal.AsBytes(box.AsSpan()));
            sha.AppendData(MemoryMarshal.AsBytes(frame.Pixels.AsSpan()));
        }
        Assert.Equal(expected, Convert.ToHexString(sha.GetHashAndReset()));
    }

    [Fact]
    public void WrongGameWrongSelectionAndUnreadableProgramAreRejected()
    {
        using var stream = GetType().Assembly.GetManifestResourceStream("Weapons/X2/SonicSlicer.bin")!;
        using var bytes = new MemoryStream();
        stream.CopyTo(bytes);
        bytes.Position = 0;
        Assert.Throws<InvalidDataException>(() => new NativeSpecialWeaponArt(bytes, OriginalGame.X1, 10));
        bytes.Position = 0;
        Assert.Throws<InvalidDataException>(() => new NativeSpecialWeaponArt(bytes, OriginalGame.X2, 12));
        bytes.Position = 0;
        bytes.SetLength(bytes.Length - 1);
        Assert.Throws<EndOfStreamException>(() => new NativeSpecialWeaponArt(bytes, OriginalGame.X2, 10));
    }

    private sealed class SourceTheoryAttribute : TheoryAttribute
    {
        public SourceTheoryAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")) ||
                !File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X1 and XSHARP_TEST_ROM_X2 to the supported local images.";
        }
    }

    [SourceTheory]
    [InlineData(OriginalGame.X1, "HomingTorpedo", 2, 0x10, 0x93)]
    [InlineData(OriginalGame.X1, "FireWave", 8, 0x46, 0x8C)]
    [InlineData(OriginalGame.X1, "StormTornado", 10, 0x87, 0x41)]
    [InlineData(OriginalGame.X1, "ElectricSpark", 12, 0x47, 0x00)]
    [InlineData(OriginalGame.X2, "SilkShot", 6, 0x48, 0x00)]
    [InlineData(OriginalGame.X2, "SonicSlicer", 10, 0x41, 0x87)]
    [InlineData(OriginalGame.X2, "MagnetMine", 14, 0x0F, 0x13)]
    public void EachSelectorRunsThroughItsLastJumpAndRepeats(OriginalGame game, string name, int selection, byte normal, byte charged)
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_" + game)!);
        using var stream = GetType().Assembly.GetManifestResourceStream($"Weapons/{game}/{name}.bin")!;
        var art = new NativeSpecialWeaponArt(stream, game, selection);
        Assert.Equal(SpriteExtractor.ReadPalette(rom, selection + 0x100).Raw, art.PlayerPalette);
        var animation = new NativeWeaponAnimation();
        int start = 0;
        foreach (byte sheet in new[] { normal, charged }.Where(id => id != 0))
        {
            int size = NativeAnimationExtractor.SelectorCount(rom, sheet);
            var table = NativeAnimationExtractor.Extract(rom, sheet, size);
            for (byte selector = 0; selector < size; selector++)
            {
                animation.Set(art, sheet, selector);
                int address = table.Entries[selector];
                Assert.Equal((ushort)address, art.Animation(sheet, selector).Address);
                var seen = new HashSet<int>();
                bool revisit;
                do
                {
                    Assert.True(seen.Add(address));
                    int duration = rom.Number(address);
                    int flags = rom.Number(address + 1);
                    int image = start + rom.Number(address + 2);
                    address += 3;
                    if ((flags & 128) != 0)
                        address += (short)rom.Number(address, 2);
                    revisit = seen.Contains(address);
                    for (int time = duration; time > 0; time--)
                    {
                        animation.Set(art, sheet, selector);
                        Assert.Equal((image, flags, time), ((int)animation.Image, (int)animation.Flags, (int)animation.Remaining));
                        Assert.Equal(revisit && time == 1, animation.Advance(art));
                    }
                } while (!revisit);
                Assert.Equal(start + rom.Number(address + 2), animation.Image);
                animation.Set(art, sheet, selector, true);
                Assert.Equal(0, animation.Row);
                Assert.Equal(rom.Number(table.Entries[selector]), animation.Remaining);
            }
            start += SpriteExtractor.Frames(rom, sheet).Frames.Count;
        }
        Assert.Equal(start, art.Poses.Frames.Length);
    }
}
