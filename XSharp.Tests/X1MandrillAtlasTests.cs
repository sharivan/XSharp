using System.Security.Cryptography;
using XSharp.Bosses.X1;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class X1MandrillAtlasTests
{
    [Fact]
    public void BodySparkAndThawPosesUseTheIndexedSheet()
    {
        using var source = typeof(MandrillAtlas).Assembly.GetManifestResourceStream("XSharp.Bosses.X1.Assets.Mandrill.png");
        Assert.NotNull(source);
        var image = CommonEnemyArtTests.ReadPng(source);
        Assert.Equal((728, 364), (image.Width, image.Height));
        Assert.Equal(31, MandrillArt.Frames.Length);
        foreach (var cut in MandrillArt.Frames)
        {
            Assert.InRange(cut.X, 0, image.Width - cut.Width);
            Assert.InRange(cut.Y, 0, image.Height - cut.Height);
        }
        Assert.Equal("9B2434D2F820F12E0FA1F18FA3216C8AFB9CC91A662FDE8332B10BD89367FEF5",
            Convert.ToHexString(SHA256.HashData(MandrillArt.Palettes)));
        for (int row = 0; row < 2; row++)
        {
            var palette = MandrillAtlas.Palette(row);
            var colors = GraphicsDecoder.Palette(MandrillArt.Palettes.Slice(32 * row, 32).ToArray());
            Assert.Equal(0, palette[0].A);
            for (int i = 1; i < 16; i++)
                Assert.Equal(colors[i], new Rgba(palette[i].R, palette[i].G, palette[i].B, palette[i].A));
        }
    }

    [Fact]
    public void EverySelectorMatchesTheFirst512ScriptUpdatesIncludingRelativeLoops()
    {
        using var actual = new MemoryStream();
        var animation = new XSharp.Enemies.Common.Native.NativeSpriteAnimation();
        for (int selector = 0; selector < 19; selector++)
        {
            animation.Set(MandrillAtlas.Scripts, selector, MandrillAtlas.Read);
            for (int age = 0; age < 512; age++)
            {
                animation.Advance(0xAF0000, MandrillAtlas.Read);
                Assert.InRange((int)animation.Frame, 0, MandrillArt.Frames.Length - 1);
                actual.WriteByte(animation.Frame);
                actual.WriteByte(animation.Flags);
                actual.WriteByte(animation.Remaining);
            }
        }
        Assert.Equal("1C552B11E26B649714004B9480926D243A1BC3AFD8B5A2E7EEFBCB37BA1594F5",
            Convert.ToHexString(SHA256.HashData(actual.ToArray())));
    }

    [SourceFact]
    public void ContactAndWeaponRowsMatchTheSource()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        Assert.Equal("449A00631208FBCC8D58209E66D0D488674B7FB1", rom.Sha1);
        Assert.Equal(rom.Read(0x86CF75, 31), MandrillContact.Shapes.ToArray());
        Assert.Equal(rom.Read(0x86CF94, 36), MandrillContact.Boxes.ToArray().Select(b => unchecked((byte)b)).ToArray());
        Assert.Equal(rom.Read(0x86F08B, 30), MandrillContact.Damage.ToArray());
        Verify(0x86CFB8, MandrillContact.Collider(SparkMandrillState.ArrivalFall, 0));
        for (byte marker = 0; marker < 4; marker++)
            Verify(0x86CFBD + marker * 5, MandrillContact.Collider(SparkMandrillState.Traverse, (byte)(128 | marker)));
        Verify(0x86CFD1, MandrillContact.Collider(SparkMandrillState.DashRun, 0));
        Verify(0x86C3CE, MandrillContact.Spark);

        void Verify(int address, XSharp.Enemies.X1.X1TerrainCollider c) =>
            Assert.Equal(rom.Read(address, 5), new byte[] { unchecked((byte)c.X), unchecked((byte)c.Y), c.HalfWidth, c.HalfHeight, c.Inset });
    }

    [SourceFact]
    public void BothRoomsRegenerateThePackagedResourcesFromTheSameLoadRecord()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        Assert.Equal(rom.Read(0x86B386, 6), rom.Read(0x86B06D, 6));
        Assert.Equal(rom.Read(0x85C840, 64), MandrillArt.Palettes.ToArray());
        Assert.Equal(rom.Read(0xAFDE6B, 0xE013 - 0xDE6B), MandrillArt.Scripts.ToArray());
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            X1MandrillArtExporter.Export(rom, directory.FullName);
            using var rebuilt = File.OpenRead(Path.Combine(directory.FullName, "Mandrill.png"));
            using var embedded = typeof(MandrillAtlas).Assembly.GetManifestResourceStream("XSharp.Bosses.X1.Assets.Mandrill.png");
            Assert.NotNull(embedded);
            Assert.Equal(CommonEnemyArtTests.ReadPng(embedded).Pixels, CommonEnemyArtTests.ReadPng(rebuilt).Pixels);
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
