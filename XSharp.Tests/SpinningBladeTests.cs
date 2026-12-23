using XSharp.Engine;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [ContactSourceFact]
    public void SpinningBladeRecordsMatchTheX3Program()
    {
        var rom = XSharp.Tools.Enemies.RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal(new byte[] { 10 }, rom.Read(0x06B38F, 1));
        Assert.Equal(new byte[] { 0, 0, 13, 10 }, rom.Read(0x06B9BC, 4));
        Assert.Equal(Convert.FromHexString("020000010001020002010003020004010005020006018007E8FF"), rom.Read(0x3F8806, 26));
        using var stream = typeof(LadderGapPhysicsTests).Assembly.GetManifestResourceStream(BaseEngine.SpinningBladeResource);
        Assert.NotNull(stream);
        using var actual = new MemoryStream();
        stream.CopyTo(actual);
        var original = rom.Read(0x0CB000, 32).Concat(rom.Read(0x2CAFA0, 1024));
        for (int image = 0; image < 8; image++)
        {
            byte[] pointer = rom.Read(0x0D86BD + image * 3, 3);
            original = original.Concat(rom.Read(pointer[0] | pointer[1] << 8 | pointer[2] << 16, 13));
        }
        Assert.Equal(original.ToArray(), actual.ToArray());
    }

    [Fact]
    public void SpinningBladeUsesAllEightPosesAndMirrorsBothArcs()
    {
        using var stream = typeof(LadderGapPhysicsTests).Assembly.GetManifestResourceStream(BaseEngine.SpinningBladeResource);
        Assert.NotNull(stream);
        var poses = BaseEngine.ReadSpinningBladeFrames(stream).Frames;
        Assert.Equal(8, poses.Length);
        Assert.Equal(stream.Length, stream.Position);
        Assert.All(poses, pose => Assert.Contains(pose.Pixels, p => p != 0));
        int[] images = [0, 0, 1, 2, 2, 3, 4, 4, 5, 6, 6, 7];
        foreach (int dx in new[] { -1, 1 })
        foreach (int dy in new[] { -1, 1 })
        {
            int x = 0, y = 0, vx = 1024, vy = 0;
            for (int tick = 0; tick < 100; tick++)
            {
                var sample = X3SpinningBladeWeapon.Sample(tick, dx > 0, dy < 0);
                Assert.Equal(images[tick % images.Length], sample.Image);
                Assert.Equal(FixedSingle.FromSubpixels(dx * x), sample.Offset.X);
                Assert.Equal(FixedSingle.FromSubpixels(dy * y), sample.Offset.Y);
                Assert.Equal(FixedSingle.FromSubpixels(dx * vx), sample.Speed.X);
                Assert.Equal(FixedSingle.FromSubpixels(dy * vy), sample.Speed.Y);
                x += vx -= 32;
                y += vy += 16;
                vy = System.Math.Min(192, vy);
            }
        }
    }
}
