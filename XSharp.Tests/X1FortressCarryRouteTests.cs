using System.Security.Cryptography;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X1FortressCarryTests
{
    [Theory]
    [InlineData(2735, 2864, 62, "B56A19EFA1CF986CD07F8E297E7D20CDB309C63742A8DA55102FE17DD6074DE3")]
    [InlineData(2735, 2863, 62, "47AEBBACE94CF22ADB2CF39CCE1CE4756FA03C405ADA194588F64BC46C564BE2")]
    [InlineData(2736, 2864, 367, "10755A18C77E502D25EED0175A9EC0A67B1D8CCFCCD18AE1BEA4834DEB76CF3F")]
    [InlineData(2816, 2864, 367, "887FF238BB9E72362CB386DFA7E03BEFF5BCAADC0916F4C5F4516101E6AC94CA")]
    [InlineData(2831, 2864, 367, "EEFD743961E646286A77456640D1A601FF33F26459825AC548146E15D732867F")]
    [InlineData(2832, 2864, 367, "4681BA2AD8458A42E44C7E6C2C9E120470F567404F0968E334FF1DE209C6D072")]
    public void CaptureRunsThroughTheReturnStepAndWaitsForThePartner(
        int playerX, int bodyX, int signal, string expected)
    {
        var armor = Stunned(playerX, bodyX);
        var player = new Vector(playerX, 1439);
        using var bytes = new MemoryStream();
        using var writer = new BinaryWriter(bytes);
        for (int visit = 1; visit <= signal; visit++)
        {
            var request = armor.Fight(player.X.Floor(), 16, true,
                () => throw new InvalidOperationException(), Room, null, null);
            Assert.Equal(visit == signal, request.Signal);
            Assert.False(armor.Retired);
            if (request.Attachment is Vector attachment)
                player = attachment;
            var combat = armor.Combat;
            writer.Write((byte)armor.Action);
            writer.Write((byte)armor.Step);
            writer.Write(combat.Position.X.RawValue >> 8);
            writer.Write(combat.Position.Y.RawValue >> 8);
            writer.Write((short)combat.Horizontal);
            writer.Write((short)combat.Upward);
            writer.Write((byte)combat.Image);
            writer.Write((byte)combat.ImageTime);
            writer.Write((byte)(combat.Right ? 64 : 0));
            writer.Write(armor.Queue);
            writer.Write(armor.Hold);
            writer.Write(armor.Delay);
            writer.Write((ushort)player.X.Floor());
            writer.Write((ushort)player.Y.Floor());
            writer.Write((byte)(request.Grip ? 48 : request.SetDown ? 60 : 0));
            writer.Write(request.Attachment.HasValue);
            writer.Write((byte)(request.Signal ? 16 : 0));
        }
        Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(bytes.ToArray())));
        Assert.Equal(16, armor.Step);
        Assert.Equal(default, armor.Fight(player.X.Floor(), 16, true, null, Room, null, null));
        Assert.False(armor.Retired);
        Assert.Equal(default, armor.Fight(player.X.Floor(), 16, true, null, Room, null, null, partnerDone: true));
        Assert.True(armor.Retired);
    }
}
