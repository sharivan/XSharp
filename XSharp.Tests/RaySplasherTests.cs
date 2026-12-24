using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private static Stream RayAsset() => typeof(LadderGapPhysicsTests).Assembly
        .GetManifestResourceStream(BaseEngine.RaySplasherResource)!;

    [ContactSourceFact]
    public void RaySplasherProgramMatchesTheOriginalTransfersAnglesAndThrow()
    {
        var rom = XSharp.Tools.Enemies.RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        using var stream = RayAsset();
        using var reader = new BinaryReader(stream);
        Assert.Equal(rom.Read(0x0CB020, 32), reader.ReadBytes(32));
        Assert.Equal(0x600, reader.ReadByte() * 16);
        Assert.Equal(0x6300, reader.ReadUInt16());
        Assert.Equal(rom.Read(0x2CBF20, 0x600), reader.ReadBytes(0x600));
        stream.Position = 0;
        BaseEngine.ReadX3WeaponPoses(stream, 32);
        long start = stream.Position;
        Assert.Equal(rom.Read(0x3F8982, 182), reader.ReadBytes(182));
        Assert.Equal(rom.Read(0x06B9C8, 24), reader.ReadBytes(24));
        Assert.Equal(rom.Read(0x06E18E, 128), reader.ReadBytes(128));
        Assert.Equal(rom.Read(0x3FD26A, 79), reader.ReadBytes(79));
        Assert.Equal(stream.Length, stream.Position);
        stream.Position = start;
        var program = new X3RayProgram(stream);
        int Speed(int offset) => BitConverter.ToInt16(rom.Read(0x06E18E + offset, 2)) * 8;
        for (int i = 0; i < 24; i++)
        foreach (bool right in new[] { true, false })
        {
            int direction = rom.Read(0x06B9C8 + i, 1)[0];
            if (i < 8 && !right) direction ^= 16;
            var expected = new Vector(FixedSingle.FromSubpixels(Speed(direction * 4)),
                FixedSingle.FromSubpixels(-Speed(direction * 4 + 2)));
            Assert.Equal(expected, program.Speed(i >= 8, right, i < 8 ? i : i - 8));
        }
        Assert.Equal(256, BitConverter.ToUInt16(rom.Read(0x06B35C, 2)));
        Assert.Equal(384, BitConverter.ToUInt16(rom.Read(0x06B372, 2)));
        Assert.Equal(new byte[] { 0, 0, 8, 8 }, rom.Read(0x06B9C4, 4));
        Assert.Equal(new byte[] { 0, 0, 16, 8 }, rom.Read(0x06BAC6, 4));
    }

    [Fact]
    public void RaySplasherResolvesTheArmOrbRayTrailAndBurstPoses()
    {
        using var stream = RayAsset();
        var poses = BaseEngine.ReadX3WeaponPoses(stream, 32).Frames;
        var program = new X3RayProgram(stream);
        var animation = new NativeSpriteAnimation();
        for (int selector = 0; selector <= 10; selector++)
        {
            animation.Set(X3RayProgram.Table, selector, program.Read);
            for (int i = 0; i < 60; i++)
            {
                Assert.Contains(poses[animation.Frame].Pixels, p => p != 0);
                if (selector == 0) Assert.Equal(i / 3 % 8, animation.Frame);
                if (selector == 1) Assert.Equal(8 + i / 2 % 4, animation.Frame);
                if (selector is 3 or 4 or 5) Assert.Equal(10 + selector, animation.Frame);
                if (selector is 7 or 8) Assert.Equal(17 + selector, animation.Frame);
                animation.Advance(0x3F0000, program.Read);
            }
        }
    }

    [Theory]
    [InlineData(true, 36, 38, 39, 65)]
    [InlineData(false, 25, 47, 40, 51)]
    public void RaySplasherUsesPlayerScriptMarkers(bool ground, int launch, int raised, int final, int end)
    {
        using var stream = RayAsset();
        BaseEngine.ReadX3WeaponPoses(stream, 32);
        var program = new X3RayProgram(stream);
        for (int i = 0; i <= end; i++)
        {
            var (image, flags) = program.Cast(ground, i);
            Assert.Equal(i == launch, (flags & 64) != 0);
            if (i == launch) Assert.Equal(raised, image);
            Assert.Equal(i == end, (flags & 128) != 0);
            if (i == end) Assert.Equal(final, image);
        }
    }
}
