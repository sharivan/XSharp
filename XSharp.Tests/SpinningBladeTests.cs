using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using XSharp.Engine.Players;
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
        using var reader = new BinaryReader(stream);
        Assert.Equal(rom.Read(0x0CB000, 32), reader.ReadBytes(32));
        Assert.Equal(new byte[] { 19 }, rom.Read(0x06B39A, 1));
        Assert.Equal(new byte[] { 0, 0, 13, 10 }, rom.Read(0x06BA82, 4));
        Assert.Equal(new byte[] { 0, 2 }, rom.Read(0x06B370, 2));
        Assert.Equal(rom.Read(0x06BA86, 64), X3ChargedBladeControl.Orbit.ToArray().Select(v => (byte)v).ToArray());
        Assert.Equal(rom.Read(0x06E18E, 128), X3ChargedBladeControl.Launch.ToArray().SelectMany(BitConverter.GetBytes).ToArray());
        int Pointer(int address)
        {
            byte[] p = rom.Read(address, 3);
            return p[0] | p[1] << 8 | p[2] << 16;
        }
        for (int image = 0; image < 74; image++)
        {
            int transfer = 0x05E0E4 + BitConverter.ToUInt16(rom.Read(0x05E0E4 + image * 2, 2));
            while (true)
            {
                byte length = rom.Read(transfer, 1)[0];
                if (length == 0) break;
                Assert.Equal(length, reader.ReadByte());
                ushort dest = BitConverter.ToUInt16(rom.Read(transfer + 4, 2));
                Assert.Equal(dest, reader.ReadUInt16());
                Assert.Equal(rom.Read(Pointer(transfer + 1), length * 16), reader.ReadBytes(length * 16));
                if (dest >= 0x8000) break;
                transfer += 6;
            }
            Assert.Equal(0, reader.ReadByte());
            int parts = Pointer(0x0D86BD + image * 3);
            int size = 1 + rom.Read(parts, 1)[0] * 4;
            Assert.Equal(rom.Read(parts, size), reader.ReadBytes(size));
        }
        Assert.Equal(stream.Length, stream.Position);
    }

    [Fact]
    public void BladeSpriteOriginsColorsAndPrioritiesMatchIndependentX3Decode()
    {
        using var stream = typeof(LadderGapPhysicsTests).Assembly.GetManifestResourceStream(BaseEngine.SpinningBladeResource);
        Assert.NotNull(stream);
        var frames = BaseEngine.ReadSpinningBladeFrames(stream).Frames;
        // Source OBJ order, transparent palette entry 0, centered at (96,96).
        Check(0, 8, "9F37251CBD672862A94BB5D08CB0377CFCAC1852EA9AA9FA306774FA05F3DA39");
        Check(8, 18, "E42A27283AE7944E847069288CBA221210A0EB68A5799E32E705A9243E7ADF65");
        Check(18, 30, "8900C618D29951B21D6EFEFC51F9829CFDFE85899169052835210CB492A21710");
        Check(30, 42, "1816F9486C1043645D3991B09BD87B36751D1A19E135ED61961A76FAEAA1F6CE");
        Check(42, 74, "19BB47D76777E143D1E70809242D00CBBEB399CCD7077AEB05DF3F0D999E47D0");

        void Check(int start, int end, string expected)
        {
            using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            var canvas = new int[192 * 192];
            foreach (var frame in frames[start..end])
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
    public void ChargedBladeTurnsBothWaysThenRetractsOrReleasesFromTheCurrentAngle()
    {
        foreach (bool right in new[] { false, true })
        foreach (bool up in new[] { false, true })
        {
            var blade = new X3ChargedBladeControl();
            blade.Begin((100, 100), right);
            for (int i = 1; i <= 21; i++)
            {
                blade.Step((100, 100), false, false);
                Assert.Equal((FixedSingle)(100 + (right ? 8 : -8) * System.Math.Min((i + 1) / 2, 10)), blade.Origin.X);
            }
            Assert.Equal(X3ChargedBladeControl.Phase.Wait, blade.State);
            blade.Step((100, 100), up, !up);
            Assert.Equal(right ? 50 : 66, blade.CableImage);
            for (int i = 0; i < 16; i++) blade.Step((111, 111), false, false);
            Assert.Equal((FixedSingle)111, blade.Origin.X);
            Assert.Equal((FixedSingle)(up ? 31 : 191), blade.Origin.Y);
            Assert.Equal(up ? 42 : 58, blade.CableImage);
            if (!right)
            {
                blade.Step((111, 111), false, false);
                blade.Step(null, false, false);
                Assert.Equal(X3ChargedBladeControl.Phase.Free, blade.State);
                Assert.Equal(FixedSingle.FromSubpixels(248), blade.Velocity.X);
                Assert.Equal(FixedSingle.FromSubpixels(up ? -992 : 992), blade.Velocity.Y);
                var position = blade.Origin;
                blade.Step(null, false, false);
                Assert.Equal(position + blade.Velocity, blade.Origin);
                continue;
            }
            for (int i = 0; i < 47; i++) blade.Step((111, 111), false, false);
            Assert.Equal(X3ChargedBladeControl.Phase.Retract, blade.State);
            Assert.Equal((FixedSingle)188, blade.Origin.X);
            for (int i = 0; i < 22; i++) blade.Step((111, 111), false, false);
            Assert.Equal(X3ChargedBladeControl.Phase.Done, blade.State);
        }
    }

    [Fact]
    public void ChargedBladeTimesOutAfter120WaitingUpdates()
    {
        var blade = new X3ChargedBladeControl();
        blade.Begin((120, 75), false);
        for (int i = 0; i < 140; i++) blade.Step((120, 75), false, false);
        Assert.Equal(X3ChargedBladeControl.Phase.Wait, blade.State);
        blade.Step((120, 75), true, false);
        Assert.Equal(X3ChargedBladeControl.Phase.Retract, blade.State);
        blade.Step(null, false, false);
        Assert.Equal(X3ChargedBladeControl.Phase.Free, blade.State);
        Assert.Equal((FixedSingle)(-8), blade.Velocity.X);
    }

    [Fact]
    public void SpinningBladeDecodesAllPosesAndMirrorsBothNormalArcs()
    {
        using var stream = typeof(LadderGapPhysicsTests).Assembly.GetManifestResourceStream(BaseEngine.SpinningBladeResource);
        Assert.NotNull(stream);
        var poses = BaseEngine.ReadSpinningBladeFrames(stream).Frames;
        Assert.Equal(74, poses.Length);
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
