using System.Security.Cryptography;
using XSharp.Bosses.X1;
using XSharp.Enemies.Common.Native;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class X1MammothAtlasTests
{
    [Theory]
    [InlineData(0xAFA637, 25, 71, "F3E959D7E733C834869A0B955081B3A68F0F2C42C1575231F94EC7EE263D51CE")]
    [InlineData(0xAFAA93, 3, 13, "0524F2DF585B55DEAF0A3B673F43B7112FBD50DE03DE62DE2AD851CBB9A263DD")]
    public void EveryScriptMatchesTheOriginalPosesFlagsAndDurations(int table, int count, int frames, string digest)
    {
        using var stream = new MemoryStream();
        for (int selector = 0; selector < count; selector++)
        {
            if (table == MammothAtlas.FlameScripts && selector == 1) continue;
            var animation = new NativeSpriteAnimation();
            animation.Set(table, selector, MammothAtlas.Read);
            for (int age = 0; age < 512; age++)
            {
                animation.Advance(0xAF0000, MammothAtlas.Read);
                Assert.InRange((int)animation.Frame, 0, frames - 1);
                if (table == MammothAtlas.FlameScripts)
                    Assert.Contains(animation.Frame, MammothFlameArt.NativeFrames.ToArray());
                stream.WriteByte(animation.Frame);
                stream.WriteByte(animation.Flags);
                stream.WriteByte(animation.Remaining);
            }
        }
        Assert.Equal(digest, Convert.ToHexString(SHA256.HashData(stream.ToArray())));
    }

    [Theory]
    [InlineData(false, 2, 68)]
    [InlineData(false, 3, 126)]
    [InlineData(false, 4, 12)]
    [InlineData(true, 2, 354)]
    [InlineData(true, 3, 327)]
    public void StripSelectionUsesTheRoomAndScript(bool fortress, byte script, ushort first)
    {
        var maps = MammothBelts.Maps(fortress, script);
        Assert.Equal(21, maps.Length);
        Assert.Equal(first, maps[0]);
    }

    [SourceFact]
    public void BothSheetsAndAllBeltStripsMatchTheReviewedImage()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        Assert.Equal(rom.Read(0x86B615, 12), rom.Read(0x86B0D7, 12));
        Assert.Equal(rom.Read(0x85C6C0, 32), MammothArt.Palettes.ToArray());
        Assert.Equal(rom.Read(0x85C700, 32), MammothFlameArt.Palettes.ToArray());
        Assert.Equal(rom.Read(0xAFA637, 0xA80E - 0xA637), MammothArt.Scripts.ToArray());
        Assert.Equal(rom.Read(0xAFAA93, 0xAAE1 - 0xAA93), MammothFlameArt.Scripts.ToArray());
        foreach (int stage in new[] { 4, 11 })
        {
            int table = 0x84B8A2 + rom.Number(0x84B8A2 + stage);
            for (byte script = 2; script <= (stage == 4 ? 4 : 3); script++)
            {
                int command = 0x840000 | rom.Number(table + script * 2, 2);
                int maps = command + rom.Number(command + 6, 2);
                Assert.Equal(Enumerable.Range(0, 21).Select(i => (ushort)rom.Number(maps + 2 * i, 2)),
                    MammothBelts.Maps(stage == 11, script).ToArray());
            }
        }
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            X1MammothArtExporter.Export(rom, directory.FullName);
            foreach (string name in new[] { "Mammoth.png", "MammothFlame.png" })
            {
                using var rebuilt = File.OpenRead(Path.Combine(directory.FullName, name));
                using var embedded = typeof(Mammoth).Assembly.GetManifestResourceStream("XSharp.Bosses.X1.Assets." + name);
                Assert.NotNull(embedded);
                Assert.Equal(CommonEnemyArtTests.ReadPng(embedded).Pixels, CommonEnemyArtTests.ReadPng(rebuilt).Pixels);
            }
        }
        finally { directory.Delete(true); }
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")))
                Skip = "Set XSHARP_TEST_ROM_X1 to the reviewed X1 image.";
        }
    }
}
