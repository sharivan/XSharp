using System.Security.Cryptography;
using XSharp.Bosses.X1;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class X1RangdaTests
{
    [Fact]
    public void EyeActionsAreChosenBySideAndTheSurvivingEyeUsesItsOwnTable()
    {
        Assert.Equal(RangdaAttack.Chase, RangdaPattern.Attack(0, false, false));
        Assert.Equal(RangdaAttack.Single, RangdaPattern.Attack(0, true, false));
        Assert.Equal(RangdaAttack.Split, RangdaPattern.Attack(4, false, false));
        Assert.Equal(RangdaAttack.Volley, RangdaPattern.Attack(8, true, false));
        foreach (bool right in new[] { true, false })
        {
            Assert.Equal(RangdaAttack.Split, RangdaPattern.Attack(254, right, true));
            Assert.Equal(RangdaAttack.Volley, RangdaPattern.Attack(255, right, true));
        }
    }

    [Fact]
    public void QuantizedEyeShotUsesTwoPixelCardinalSpeedsAndWrapsAcrossNorth()
    {
        Vector eye = (5192, 83);
        Assert.Equal(new Vector(2, 0), RangdaPattern.Aim(eye, (5300, 83), 0));
        Assert.Equal(new Vector(0, 2), RangdaPattern.Aim(eye, (5192, 190), 0));
        Assert.Equal(new Vector(0, -2), RangdaPattern.Aim(eye, (5192, 20), 0));
        Assert.Equal(RangdaPattern.Aim(eye, (5192, 20), 30), RangdaPattern.Aim(eye, (5192, 20), -2));
    }

    [Theory]
    [InlineData(-8, -8, true)]
    [InlineData(7, 7, true)]
    [InlineData(8, 0, false)]
    [InlineData(0, 8, false)]
    [InlineData(-9, 0, false)]
    [InlineData(0, -9, false)]
    public void NoseChecksBothAxesBeforeReturning(int x, int y, bool inside) =>
        Assert.Equal(inside, RangdaPattern.NearSocket(new Vector(x, y)));

    private sealed class SourceRomFactAttribute : FactAttribute
    {
        public SourceRomFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")))
                Skip = "Set XSHARP_TEST_ROM_X1 to the pinned X1 source.";
        }
    }

    [SourceRomFact]
    public void RoomPartsAttacksAndMapCommandsMatchX1Usa()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        Assert.Equal("449A00631208FBCC8D58209E66D0D488674B7FB1", rom.Sha1);
        void Verify(int start, int length, string hash) =>
            Assert.Equal(hash, Convert.ToHexString(SHA256.HashData(rom.Read(start, length))));
        Verify(0x88A985, 0x486, "5487471958E6CDA6111E2DF07FEAE5BCC0C2DA4E27624F31B78602F6F4D3F9DF");
        Verify(0x88AE0B, 0x40B, "0EACC25669B8FEDBDC96A66EAD179C08C7464D75830C25F0F70EC28E58534B52");
        Verify(0x88B216, 0x23C, "5810A2EC1402ECB668F2089622A23E52FF4922A33C3DC4AE20DA582F42C2B930");
        Verify(0x88B452, 0x237, "874FC0AC6630195C03BDDC19C3676E52FDC606245C4999DD4CE9EDC6D180A4C9");
        Verify(0x888000, 0x3C, "C2172CBA1B1045538E6307BB3A4DA80961D56658A32CD175F40241D24FB59363");
        for (int i = 0; i < 256; i++)
        {
            Assert.Equal(rom.Number(0x86D4F4 + (i & 15), 1), RangdaPattern.Rounds(i));
            foreach (bool east in new[] { false, true })
            {
                Assert.Equal(rom.Number(0x86D504 + (i & 30) + (east ? 1 : 0), 1),
                    2 * (int)RangdaPattern.Attack(i, east, false));
                Assert.Equal(rom.Number(0x86D524 + (i & 1), 1), 2 * (int)RangdaPattern.Attack(i, east, true));
            }
            for (int entry = 0; entry < 3; entry++)
                Assert.Equal(unchecked((sbyte)rom.Number(0x86D53B + (i & 28) + entry, 1)), RangdaPattern.Offset(i, entry));
        }
        for (byte angle = 0; angle < 32; angle++)
        {
            Assert.Equal((short)rom.Number(0x86EEB7 + 4 * angle, 2), X1FlammingleData.Horizontal(angle));
            Assert.Equal((short)rom.Number(0x86EEB9 + 4 * angle, 2), X1FlammingleData.Upward(angle));
        }
        for (int i = 0; i < 64; i++)
            Assert.Equal(rom.Number(0x85F880 + i * 2, 2), RangdaPattern.Colors[i]);
        for (int column = 1; column <= 4; column++)
        {
            int command = 0x840000 + rom.Number(0x84B953 + 2 * (8 - column), 2);
            int data = command + rom.Number(command + 6, 2);
            for (int row = 0; row < 22; row++)
                Assert.Equal(rom.Number(data + 2 * row, 2), RangdaWall.RestoredMap(column, row >= 11, row % 11));
        }
    }
}
