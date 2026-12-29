using System.Buffers.Binary;
using System.Security.Cryptography;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class X3ChargeParticleTests
{
    [Theory]
    [InlineData(0, 80, true, 79, 1, 0)]
    [InlineData(0, 81, false, 80, 2, 4)]
    [InlineData(0, 82, true, 81, 1, 0)]
    [InlineData(14, 80, true, 80, 2, 4)]
    [InlineData(14, 81, true, 81, 1, 0)]
    [InlineData(14, 139, true, 139, 1, 0)]
    [InlineData(14, 140, true, 140, 3, 4)]
    [InlineData(14, 141, false, 140, 1, 0)]
    [InlineData(14, 201, true, 140, 3, 4)]
    [InlineData(0, 0, true, 255, 1, 0)]
    [InlineData(0, 140, true, 139, 1, 0)]
    [InlineData(0, 141, true, 140, 3, 4)]
    public void WeaponChangesUseTheSavedSelectionAndExactThresholds(byte weapon, byte counter, bool upgraded,
        byte sample, byte stage, byte flags)
    {
        var particle = X3ChargeParticleState.Start(0);
        Assert.Equal(new X3ChargeParticleState(stage, flags, sample, weapon),
            particle.Advance(12, weapon, counter, 4, upgraded, false));
    }

    [Fact]
    public void AStoredSaberClearsTheFlagsWhileASpentChargeReleasesTheSlot()
    {
        var value = new X3ChargeParticleState(3, 4, 140, 0);
        Assert.Equal(new X3ChargeParticleState(3, 0, 200, 0), value.Advance(1, 0, 201, 10, true, true));
        Assert.Equal(new X3ChargeParticleState(3, 4, 200, 0), value.Advance(1, 0, 201, 10, true, false));
        Assert.False(value.Advance(128, 0, 81, 6, true, false).Active);
        Assert.False(value.Advance(1, 0x12, 81, 6, true, false).Active);
        Assert.False(value.Advance(1, 0, 81, 2, true, false).Active);
        Assert.False(value.Advance(1, 0, 81, 12, true, false).Active);
    }

    [Fact]
    public void OccupancyAloneCannotRestoreAChargedStart()
    {
        var source = new byte[32];
        source[0] = 255;
        source[1] = 1;
        source[10] = 1;
        source[16] = 4;
        source[18] = 2;
        source[19] = 1;
        source[22] = 0x70;
        source[23] = 0x90;
        source[30] = 100;
        source[31] = 14;
        BinaryPrimitives.WriteUInt16LittleEndian(source.AsSpan(20), 0xDAB9);
        Assert.Equal(new X3ChargeParticleState(2, 4, 100, 14), X3ChargeParticleState.Import(source));
        foreach (int at in new[] { 0, 1, 10, 16, 18, 19, 20, 21, 22, 23 })
        {
            source[at] ^= 64;
            Assert.False(X3ChargeParticleState.Import(source).Active);
            source[at] ^= 64;
        }
        Assert.False(X3ChargeParticleState.Import(source.AsSpan(0, 31)).Active);
    }

    // Supply the player registers and the admitted effect pass. Restore
    // +1F, the family and image only at the boundary. The particle advances
    // its clock and selects its own family through all later observations.
    [BizHawkCaptureTheory("XSHARP_TEST_X3_CAPTURES")]
    [InlineData("Catfish Stage (begin)", 1355, 22, "7BDFE0954EF5B120654354F0AF9C45D123D761742EFCE3FE94664966C0D194AB")]
    [InlineData("Catfish Stage (climbing to body armor)", 1364, 283, "8CDC4C7D5EB87E242F32628E42290283900E7D37C261E7BA64A7DC842FAFBCDB")]
    [InlineData("Catfish Stage (heart tank)", 482, 383, "1287DB69CA97760A820B49A9CEAA895EF07670C69D87D690E1398E6C5B8C5D62")]
    [InlineData("Catfish Stage (neons to heart tank)", 702, 244, "19AD540E9F2F1E0BCA3E0006D7050A4F4B5A33855BC536281973AA3A42B5F636")]
    [InlineData("Frost Shield", 5516, 1627, "685901FC2DD07054A381FDEE2260039C13EE5246DEFDCA05A6296598FA93AC5C")]
    [InlineData("Tornado Fang", 2036, 249, "2DAF55675739638AC12762E83FF28794C4A9173BAA2CAB07CD8E3FAECD4157D4")]
    public void TheOriginalFamilyFlagsAndEveryCellContinueOnAllSixRoutes(string title, int states,
        int expected, string digest)
    {
        using var input = File.OpenRead(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CAPTURES")!,
            title, "scene-memory.bin"));
        Assert.Equal(digest, Convert.ToHexString(SHA256.HashData(input)));
        input.Position = 0;
        var ram = new byte[8192];
        input.ReadExactly(ram);
        var row = ram.AsSpan(0x0B48, 32);
        var x = ram.AsSpan(0x09D8, 192);
        var value = X3ChargeParticleState.Import(row);
        int count = 0, image = row[23] & 127;
        for (int t = 0; t < states; t++)
        {
            if (t > 0)
            {
                byte clock = ram[0x09CC], phase = x[0x58];
                input.ReadExactly(ram);
                if (clock != ram[0x09CC])
                {
                    if (phase == 2 && x[0x58] == 4)
                    {
                        value = X3ChargeParticleState.Start(value.Selection);
                        image = 0;
                    }
                    if (value.Active)
                    {
                        value = value.Advance(x[0x27], x[0x33], x[0x57], x[0x58],
                            x[0xB6] != 0 || (ram[0x1FD1] & 2) != 0, x[0xB7] != 0);
                        image = NativeChargeParticles.Image(image);
                    }
                }
            }

            Assert.Equal(row[0] != 0, value.Active);
            if (!value.Active) continue;
            Assert.Equal(0xFF, row[0]);
            Assert.Equal(1, row[1]);
            Assert.Equal(1, row[10]);
            Assert.Equal(2, row[18]);
            Assert.Equal(1, row[19]);
            Assert.Equal(row[16], value.Flags);
            Assert.Equal(row[17], (x[17] & 0x70) | value.Flags);
            Assert.Equal(row[22], value.Stage + 0x6E);
            Assert.Equal(row[30], value.Sample);
            Assert.Equal(row[31], value.Selection);
            Assert.Equal(row[23] & 127, image);
            Assert.Equal(BinaryPrimitives.ReadUInt16LittleEndian(row[20..]), X3ChargeParticleState.Cursor(image));
            count++;
        }
        Assert.Equal(expected, count);
        Assert.Equal(input.Length, input.Position);
    }
}
