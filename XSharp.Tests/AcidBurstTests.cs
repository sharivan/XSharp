using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [ContactSourceFact]
    public void AcidBurstMatchesNativeLaunchFragmentsAndProgram()
    {
        var rom = XSharp.Tools.Enemies.RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        int Signed(int address) => BitConverter.ToInt16(rom.Read(address, 2));
        Assert.Equal(7, rom.Read(0x06B38C, 1)[0]);
        Assert.Equal(16, rom.Read(0x06B397, 1)[0]);
        Assert.Equal(256, Signed(0x06B354));
        Assert.Equal(256, Signed(0x06B36A));
        for (int i = 0; i < 4; i++)
        {
            var pair = (Signed(0x06B893 + 4 * i), -Signed(0x06B895 + 4 * i));
            Assert.Equal(pair, X3AcidBurstWeapon.Launch(i == 1, i == 2, i == 3));
            if (i is 1 or 2) Assert.Equal(pair, X3AcidBurstWeapon.Launch(i == 1, i == 2, true));
        }
        for (int i = 0; i < 12; i++)
        {
            var offset = new Vector(Signed(0x06B8AD + 2 * i), Signed(0x06B8C5 + 2 * i));
            Assert.Equal((offset, Signed(0x06B8DD + 2 * i), -Signed(0x06B8F5 + 2 * i)),
                X3AcidBurstWeapon.Fragment((AcidSurface)(i / 4), i % 4));
        }
        using var stream = typeof(LadderGapPhysicsTests).Assembly.GetManifestResourceStream(BaseEngine.AcidBurstResource);
        Assert.NotNull(stream);
        using var reader = new BinaryReader(stream);
        Assert.Equal(rom.Read(0x0CAFA0, 32), reader.ReadBytes(32));
        for (int address = 0x06998D; address < 0x0699A9; address += 7)
        {
            int bytes = Signed(address);
            int source = BitConverter.ToInt32(rom.Read(address + 4, 4)) & 0xFFFFFF;
            Assert.Equal(bytes, reader.ReadByte() * 16);
            Assert.Equal(Signed(address + 2), reader.ReadUInt16());
            Assert.Equal(rom.Read(source, bytes), reader.ReadBytes(bytes));
        }
        stream.Position = 0;
        BaseEngine.ReadX3WeaponPoses(stream, 57);
        Assert.Equal(rom.Read(0x3F836B, 238), reader.ReadBytes(238));
        Assert.Equal(stream.Length, stream.Position);
    }

    [Fact]
    public void AcidBurstAdvancesBeforeClampingAndPreservesLowByte()
    {
        Assert.Equal((-608, -608), X3AcidBurstWeapon.AdvanceVertical(AcidPart.Normal, -640));
        Assert.Equal((1552, 1296), X3AcidBurstWeapon.AdvanceVertical(AcidPart.Droplet, 1504));
        Assert.Equal((-1224, -1224), X3AcidBurstWeapon.AdvanceVertical(AcidPart.High, -1280));
        Assert.Equal((1320, 1064), X3AcidBurstWeapon.AdvanceVertical(AcidPart.Low, 1264));
    }

    [Fact]
    public void AcidBurstUsesOriginalPosesAndTimedImpactMarkers()
    {
        using var stream = typeof(LadderGapPhysicsTests).Assembly.GetManifestResourceStream(BaseEngine.AcidBurstResource);
        Assert.NotNull(stream);
        var frames = BaseEngine.ReadX3WeaponPoses(stream, 57).Frames;
        byte[] script = new byte[238];
        stream.ReadExactly(script);
        int Read(int a, bool single) => single ? script[a - 0x3F836B] : BitConverter.ToUInt16(script, a - 0x3F836B);
        var animation = new NativeSpriteAnimation();
        foreach (var (selector, firstMarker) in new[] { (7, 21), (10, 8), (11, 7) })
        {
            animation.Set(0x3F836B, selector, Read);
            for (int tick = 1; tick <= firstMarker; tick++)
            {
                Assert.Equal(tick == firstMarker, (animation.Flags & 1) != 0);
                animation.Advance(0x3F0000, Read);
            }
        }
        animation.Set(0x3F836B, 12, Read);
        for (int tick = 0; tick <= 24; tick++)
        {
            Assert.Equal(20 - tick / 6 * 5, animation.Frame);
            animation.Advance(0x3F0000, Read);
        }
        foreach (var frame in frames) Assert.Contains(frame.Pixels, p => p != 0);
    }
}
