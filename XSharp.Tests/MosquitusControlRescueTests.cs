using System.Security.Cryptography;
using XSharp.Enemies.X3;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class MosquitusControlTests
{
    [ProgramFact]
    public void TheFixedOwnerOutlivesTheBodyAndGrantsTheSaberAfterDeparture()
    {
        var read = Program();
        var rescue = new MosquitusRescueControl();
        using var output = new MemoryStream();
        using var writer = new BinaryWriter(output);
        for (int t = 295; t <= 1813; t++)
        {
            // $0CC8 reads the previous enemy pass. Hold the window
            // while it prints and closes. Its mouth is tested separately.
            rescue.Advance((2610, 1943), Camera, t is >= 968 and <= 1027,
                t >= 1117, t < 1784, false, read);
            Assert.Equal(t == 1087, rescue.BeginArrival);
            Assert.Equal(t == 1117, rescue.RequestDialogue);
            if (t == 1027) Assert.Equal(60, rescue.Timer);
            if (t == 1087) Assert.Equal(new Vector(2658, 1792), rescue.Arrival);
            if (t == 1812) Assert.Equal(MosquitusRescueControl.State.Release, rescue.Phase);
            if (t == 1813) break;
            Assert.InRange(rescue.SheetImage, 0, 12);
            if (t > 1117 && t < 1784) continue;
            writer.Write((byte)rescue.Phase);
            writer.Write((byte)(rescue.Origin.X.RawValue >> 8));
            writer.Write((ushort)rescue.Origin.X.Floor());
            writer.Write((byte)(rescue.Origin.Y.RawValue >> 8));
            writer.Write((ushort)rescue.Origin.Y.Floor());
            writer.Write((byte)rescue.Flags);
            writer.Write((byte)(rescue.FacingRight ? 0x6C : 0x2C));
            writer.Write((byte)rescue.Remaining);
            writer.Write((ushort)rescue.Script);
            writer.Write((byte)rescue.Group);
            writer.Write((byte)rescue.Image);
            writer.Write((byte)rescue.Timer);
            if (t == 1117) Assert.Equal("4487121C1DF44BBADEC9799AEE0B3E6159DB853B32A0CFF7E702E77C6155DEC5",
                Convert.ToHexString(SHA256.HashData(output.ToArray())));
        }
        Assert.Equal(MosquitusRescueControl.State.Complete, rescue.Phase);
        Assert.Equal("D47D8F0130B0221B6071D3F10935717BB0CC6046E20751B91BAAAFC3DF577088",
            Convert.ToHexString(SHA256.HashData(output.ToArray())));
    }

    [ProgramFact]
    public void ThePartnerFacesTowardTheCenterAndWaitsForTheWindowAndTheTerminalMarker()
    {
        var read = Program();
        var rescue = new MosquitusRescueControl();
        for (int t = 0; t < 500; t++)
            rescue.Advance((2700, 1943), Camera, false, true, false, false, read);
        Assert.Equal(120, rescue.Timer);
        Assert.False(rescue.FacingRight);
        for (int t = 0; t < 120; t++)
            rescue.Advance(Player, Camera, true, false, false, false, read);
        Assert.Equal(new Vector(2652, 1792), rescue.Arrival);
        rescue.Advance(Player, Camera, true, true, false, false, read);
        Assert.True(rescue.RequestDialogue);
        for (int i = 0; i < 6; i++)
            rescue.Advance(Player, Camera, true, true, true, true, read);
        Assert.Equal(17, rescue.Image);
        for (int i = 0; i < 100; i++)
            rescue.Advance(Player, Camera, true, true, true, false, read);
        Assert.Equal(14, rescue.Image);
        Assert.Equal(MosquitusRescueControl.State.Dialogue, rescue.Phase);
    }
}
