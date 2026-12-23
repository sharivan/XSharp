using XSharp.Engine.Games;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [ContactSourceFact]
    public void PoliceEncounterChecksMatchX3Program()
    {
        var rom = XSharp.Tools.Enemies.RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal(Convert.FromHexString("227BE202B02922FBE002C904F01AC905101DC9023019ADD91F290FCDAE1FF0082235BE042901F007ADD81F8903"),
            rom.Read(0x078F85, 45));
        Assert.Equal(Convert.FromHexString("227BE202B02722FBE002C907F018C905301BADD91F4A4A4A4ACDAE1FF0082235BE042901F007ADD81F890C"),
            rom.Read(0x3CC491, 43));
        foreach (var (officer, address, count) in new[] { (X3Officer.Bit, 0x079187, 7), (X3Officer.Byte, 0x3CC6AB, 5) })
        {
            var code = rom.Read(address, 3 + count * 4 + 8);
            Assert.Equal(new byte[] { 0xAD, 0x2F, 0x1F }, code[..3]);
            var columns = new HashSet<byte>();
            for (int i = 3; i < 3 + 4 * count; i += 4)
            {
                Assert.Equal(0xC9, code[i]);
                columns.Add(code[i + 1]);
                Assert.Equal(0xF0, code[i + 2]);
                Assert.Equal(code.Length - 2, i + 4 + code[i + 3]);
            }
            Assert.Equal(Convert.FromHexString("A901853D8002643D"), code[^8..]);
            for (int column = 0; column < 256; column++)
                Assert.Equal(columns.Contains((byte)column), X3PoliceEncounter.ResultFor(officer, column) == X3EncounterResult.Destroyed);
        }
    }

    [Theory]
    [InlineData(X3Officer.Bit, 2, 4)]
    [InlineData(X3Officer.Byte, 5, 7)]
    public void PoliceRollOnlyForEligibleRoomsAndKeepRetryStage(X3Officer officer, int first, int forced)
    {
        for (int count = 0; count <= 8; count++)
        {
            int calls = 0;
            bool eligible = count >= first && count <= forced;
            bool Enter(int roll, bool cleared = false, int last = 0, bool done = false) =>
                X3PoliceEncounter.CanEnter(officer, 3, count, cleared, last, done, () => { calls++; return roll; });
            Assert.False(Enter(1, cleared: true));
            Assert.Equal(eligible, Enter(0, last: 3));
            Assert.Equal(0, calls);
            Assert.Equal(count == forced, Enter(0, last: 2));
            Assert.Equal(eligible, Enter(1));
            Assert.False(Enter(1, done: true));
            Assert.Equal(eligible && count < forced ? 3 : 0, calls);
        }
    }
}
