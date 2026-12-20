using System.Security.Cryptography;
using XSharp.Bosses.X3;
using XSharp.Tools.Enemies;
using Xunit;
using Body = XSharp.Bosses.X3.ToxicSeahorseControl;
using Row = XSharp.Bosses.X3.ToxicSeahorsePalette;

namespace XSharp.Tests;

public sealed class X3ToxicSeahorsePaletteTests
{
    private static readonly Body.Input Room = new(72, (0, 0), EntryReady: true);

    private static Body LiquidStart()
    {
        var body = new Body((80, 80));
        void Advance(int count, byte contact = 0)
        {
            for (int i = 0; i < count; i++)
                body.Step(Room with { Contact = contact }, () => 0);
        }
        Advance(2);
        Advance(62, 4);
        Advance(20 + 29 + 1 + 65);
        Assert.True(body.Step(Room, () => 0).BeginFight);
        Advance(9 + 54);
        body.Step(Room with { Contact = 4, AcceptedDamage = 17 }, () => 0);
        Advance(12);
        body.Step(Room, () => 1);
        Advance(14 + 8 + 119);
        body.Step(Room, () => 1);
        Assert.Equal(Body.Move.Liquid, body.CurrentMove);
        Assert.Equal(0, body.Substep);
        return body;
    }

    private static ushort[] Words(Row row) => Enumerable.Range(0, 16).Select(i => row[i]).ToArray();

    [Fact]
    public void BothTransitionsAdvanceOnlyEveryFourthUpdateAndWaitOneMorePoll()
    {
        var body = LiquidStart();
        var row = new Row();
        var original = Words(row);
        var fixedRow = Row.LiquidColors();
        Body.Result Step() => body.Step(Room with { PaletteComplete = row.Tick(body) }, () => 0);
        Assert.True(Step().LoadLiquidPalette);

        for (int phase = 0; phase < 2; phase++)
        {
            for (int i = 1; i <= 116; i++)
            {
                Assert.Equal(phase == 0 ? 2 : 14, (int)body.Substep);
                Assert.Equal(0x0D, body.Receiver);
                var before = Words(row);
                var result = Step();
                Assert.Equal(i % 4 == 0, result.PollPalette);
                if (i % 4 != 0 || i == 116) Assert.Equal(before, Words(row));
                if (i == 4)
                    Assert.Equal(phase == 0 ? 0x0425 : 0x0F7B, (int)row[4]);
                if (i == 59)
                    row = BossSnapshot.Restore(row);
                if (i == 112)
                {
                    if (phase == 0)
                    {
                        Assert.Equal(0x139C, row[4]);
                        Assert.Equal(0x700C, row[10]);
                        Assert.Equal(0x701C, row[11]);
                    }
                    else
                        Assert.Equal(original, Words(row));
                }
                if (i == 116 && phase == 0) Assert.Equal((byte)0x70, result.Sound);
            }
            if (phase != 0) break;
            Assert.Equal(4, body.Substep);
            var dissolved = Words(row);
            for (int i = 1; i <= 10 + 40 + 120 + 28 + 10; i++)
            {
                var result = Step();
                Assert.False(result.PollPalette);
                Assert.Equal(i == 208, result.RestorePalette);
                Assert.Equal(dissolved, Words(row));
            }
        }
        Assert.Equal(Body.Move.Jump, body.CurrentMove);
        Assert.Equal(0x15, body.Receiver);
        Assert.Equal(2, body.ContactDamage);
        Assert.Equal(fixedRow, Row.LiquidColors());
    }

    [Fact]
    public void TeardownDuringDissolveRestoresEveryWordImmediately()
    {
        var row = new Row();
        var body = LiquidStart();
        for (int i = 0; i <= 16; i++)
            body.Step(Room with { PaletteComplete = row.Tick(body) }, () => 0);
        Assert.NotEqual(0x0004, (int)row[4]);
        row.Reset();
        Assert.Equal(Words(new Row()), Words(row));
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 to the supplied X3 image.";
        }
    }

    [SourceFact]
    public void BothRoomsBindTheTwoRowsAndUseTheSameConvergenceHelper()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal("B226F7EC59283B05C1E276E2F433893F45027CAC", rom.Sha1);
        foreach (int address in new[] { 0x088BA9, 0x08905A })
        {
            Assert.Equal(0x99, rom.Number(address));
            Assert.Equal(Row.Resource, rom.Number(address + 3, 2));
            Assert.Equal(Row.PaletteOffset, rom.Number(address + 5));
        }
        var row = new Row();
        var liquid = Row.LiquidColors();
        var write = Assert.Single(X3CapsulePaletteExporter.Read(rom, Row.Resource, Row.PaletteOffset).Writes);
        Assert.Equal(Row.NormalAddress, write.SourceAddress);
        Assert.Equal(0x80 + Row.NormalSlot * 16, write.Destination);
        Assert.Equal(0x80 + Row.LiquidSlot * 16, write.Destination + 16);
        Assert.Equal(32, write.Colors.Length);
        Assert.Equal(0, liquid[0].A);
        for (int i = 0; i < 16; i++)
        {
            Assert.Equal(write.Colors[i], row[i]);
            int word = rom.Number(Row.LiquidAddress + 2 * i, 2);
            Assert.Equal(word, (int)write.Colors[16 + i]);
            if (i == 0) continue;
            Assert.Equal((word & 31) << 3, (int)liquid[i].R);
            Assert.Equal(((word >> 5) & 31) << 3, (int)liquid[i].G);
            Assert.Equal(((word >> 10) & 31) << 3, (int)liquid[i].B);
            Assert.Equal(255, liquid[i].A);
        }

        void Check(int site, string hex) =>
            Assert.Equal(hex, Convert.ToHexString(rom.Read(site, hex.Length / 2)));
        Check(0x13E57B, "BD80049FC0CD7F");
        Check(0x13E7A2, "BDA0049FC0CA7F");
        Check(0x13E857, "BFC0CD7F9FC0CA7F");
        Check(0x13E7D8, "2216E002");
        Check(0x13E889, "2216E002");
        Check(0x13E99E, "BFC0CD7F9D8004");
        Check(0x13EA2B, "A51105381869029D11");
        Assert.Equal("DB4B1895A6D2A85EB410F68095A359EE72D6A4636C1B2BEE803D55E41FF4FB3B",
            Convert.ToHexString(SHA256.HashData(rom.Read(0x02E016, 0xA4))));
    }
}
