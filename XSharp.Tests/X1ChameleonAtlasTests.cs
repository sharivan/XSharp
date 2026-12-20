using System.Security.Cryptography;
using XSharp.Bosses.X1;
using XSharp.Enemies.Common.Native;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class X1ChameleonAtlasTests
{
    [Fact]
    public void EveryScriptMatchesTheOriginalPosesFlagsAndDurations()
    {
        const int table = 0xAFB44B, count = 22, frames = 50;
        const string digest = "612EDAED7B0B52CD1D4254C771C7A7DB776AE5C966FD6ECD1E926EC2EDD1816A";
        using var stream = new MemoryStream();
        for (int selector = 0; selector < count; selector++)
        {
            var animation = new NativeSpriteAnimation();
            animation.Set(table, selector, ChameleonAtlas.Read);
            for (int age = 0; age < 512; age++)
            {
                animation.Advance(0xAF0000, ChameleonAtlas.Read);
                Assert.InRange((int)animation.Frame, 0, frames - 1);
                stream.WriteByte(animation.Frame);
                stream.WriteByte(animation.Flags);
                stream.WriteByte(animation.Remaining);
            }
        }
        Assert.Equal(digest, Convert.ToHexString(SHA256.HashData(stream.ToArray())));
    }

    [SourceFact]
    public void PackagedSheetsAndMetadataMatchTheTwoRooms()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        Assert.Equal(rom.Read(0x86B45B, 7), rom.Read(0x86B053, 7));
        Assert.Equal(rom.Read(0x85BA60, 32), ChameleonArt.Palettes.ToArray());
        Assert.Equal(rom.Read(0xAFB44B, 0xB638 - 0xB44B), ChameleonArt.Scripts.ToArray());
        Assert.Equal(rom.Read(0x86C71F, 50), ChameleonContact.Shapes.ToArray());
        Assert.Equal(rom.Read(0x86C751, 32), ChameleonContact.Boxes.ToArray().Select(x => (byte)x));
        Assert.Equal(rom.Read(0x86C77B, 36), ChameleonContact.Tongues.ToArray().Select(x => (byte)x));
        Assert.Equal(rom.Read(0x86F013, 30), ChameleonContact.Damage.ToArray());
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            X1ChameleonArtExporter.Export(rom, directory.FullName);
            using var rebuilt = File.OpenRead(Path.Combine(directory.FullName, "Chameleon.png"));
            using var embedded = typeof(Chameleon).Assembly.GetManifestResourceStream("XSharp.Bosses.X1.Assets.Chameleon.png");
            Assert.NotNull(embedded);
            Assert.Equal(CommonEnemyArtTests.ReadPng(embedded).Pixels, CommonEnemyArtTests.ReadPng(rebuilt).Pixels);
        }
        finally { directory.Delete(true); }
    }

    [Theory]
    [InlineData(false, 1, -21, 15, 8, 20)]
    [InlineData(true, 1, 21, 15, 8, 20)]
    [InlineData(false, 8, -80, -12, 23, 4)]
    [InlineData(true, 8, 80, -12, 23, 4)]
    [InlineData(true, 0, 46, -2, 33, 4)]
    [InlineData(false, 0, -46, -2, 33, 4)]
    public void TongueIsMirroredExactlyOnce(bool right, int marker, int x, int y, int w, int h)
    {
        var box = ChameleonContact.Tongue(marker > 0, marker, right);
        Assert.Equal(x - w, box.Left.Floor());
        Assert.Equal(x + w, box.Right.Floor());
        Assert.Equal(y - h, box.Top.Floor());
        Assert.Equal(y + h, box.Bottom.Floor());
    }

    [Fact]
    public void SpikeConsumesTwoDrawsOnlyWithLiveOwnerAndRetainsSlotFractions()
    {
        var batch = new StingChameleonControl.ShotBatch(1, true, 0, 0, 0);
        var draws = new Queue<byte>([21, 2]);
        Assert.Null(batch.Spawn(0, false, 32, 16, draws.Dequeue));
        var spike = batch.Spawn(0, true, 32, 16, draws.Dequeue, 27, 223)!;
        Assert.Empty(draws);
        Assert.Equal(0x7A, spike.Cue);
        Assert.Equal((53 << 8) + 27, spike.RawX);
        Assert.Equal((24 << 8) + 223, spike.RawY);
        int predicted = spike.NextRawY;
        Assert.True(spike.Step(true, false));
        Assert.Equal(predicted, spike.RawY);
        Assert.True(spike.Removed);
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
