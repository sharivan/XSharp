using XSharp.Engine;
using XSharp.Engine.Entities.Weapons;
using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [ContactSourceFact]
    public void ParasiticBombUsesNativeSourceAndTimings()
    {
        var rom = XSharp.Tools.Enemies.RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal(new byte[] { 8 }, rom.Read(0x06B38D, 1));
        Assert.Equal(new byte[] { 17 }, rom.Read(0x06B398, 1));
        Assert.Equal(new byte[] { 0, 1 }, rom.Read(0x06B356, 2));
        Assert.Equal(new byte[] { 0, 0 }, rom.Read(0x06B36C, 2));
        Assert.Equal(new byte[] { 0, 0, 13, 12 }, rom.Read(0x06B925, 4));
        Assert.Equal(new byte[] { 0, 0, 16, 16 }, rom.Read(0x06B92F, 4));
        Assert.Equal(new byte[] { 0, 240, 240 }, rom.Read(0x06B939, 3));
        Assert.Equal(new byte[] { 0, 0, 8, 8, 1, 254, 8, 9 }, rom.Read(0x06BA5A, 8));
        using var stream = typeof(LadderGapPhysicsTests).Assembly.GetManifestResourceStream(BaseEngine.BombResource);
        Assert.NotNull(stream);
        using var reader = new BinaryReader(stream);
        Assert.Equal(rom.Read(0x0CAFC0, 32), reader.ReadBytes(32));
        stream.Position = 0;
        BaseEngine.ReadX3WeaponPoses(stream, 49);
        Assert.Equal(rom.Read(0x3F8459, 240), reader.ReadBytes(240));
        Assert.Equal(rom.Read(0x06E10E, 256), reader.ReadBytes(256));
        Assert.Equal(stream.Length, stream.Position);
    }

    [Fact]
    public void ParasiticBombDecodesPosesWrapsOnceAndSeeksInNativeDirections()
    {
        using var stream = typeof(LadderGapPhysicsTests).Assembly.GetManifestResourceStream(BaseEngine.BombResource);
        Assert.NotNull(stream);
        var poses = BaseEngine.ReadX3WeaponPoses(stream, 49).Frames;
        byte[] script = new byte[496];
        stream.ReadExactly(script);
        int Read(int a, bool single) => single ? script[a - 0x3F8459] : BitConverter.ToUInt16(script, a - 0x3F8459);
        var anim = new NativeSpriteAnimation();
        foreach (int selector in new[] { 0, 1, 2, 8, 10, 12 })
        {
            anim.Set(0x3F8459, selector, Read);
            for (int i = 0; i < 64; i++)
            {
                if (selector == 0) Assert.Equal(i / 4 % 4, anim.Frame);
                if (selector == 1 && i <= 27) Assert.Equal(i == 27 ? 16 : 4 + i / 3, anim.Frame);
                if (selector == 2) Assert.Equal(13 + i / 3 % 4, anim.Frame);
                if (anim.Frame != 16) Assert.Contains(poses[anim.Frame].Pixels, p => p != 0);
                anim.Advance(0x3F0000, Read);
            }
        }
        Assert.Equal(new Vector(4, 0), BaseEngine.BombVelocity(script, 8, true));
        Assert.Equal(new Vector(0, -4), BaseEngine.BombVelocity(script, 0, true));
        Assert.Equal(new Vector(-4, 0), BaseEngine.BombVelocity(script, 24, true));
        Assert.True(X3ParasiticBombWeapon.Improves(100, 4, 5, 5));
        Assert.False(X3ParasiticBombWeapon.Improves(5, 5, 5, 5));
    }
}
