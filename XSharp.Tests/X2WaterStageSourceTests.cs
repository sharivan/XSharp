using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private sealed class X2WaterSourceFactAttribute : FactAttribute
    {
        public X2WaterSourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Requires a local X2 reference ROM.";
        }
    }

    [X2WaterSourceFact]
    public void X2WaterGravityComparesUnsignedYBeforeUpdatingTheLowByte()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal("x2", rom.Profile.Game);
        Assert.Equal("200BC0", Convert.ToHexString(rom.Read(0x089445, 3)));
        Assert.Equal("C220A240201DC0F006B002A220861EE22060", Convert.ToHexString(rom.Read(0x08C00B, 18)));
        Assert.Equal("C220AD401FF002C508E22060", Convert.ToHexString(rom.Read(0x08C01D, 12)));
    }

    [X2WaterSourceFact]
    public void X2WaterPackagePreservesTheRoomMarkersDoorsAndBossPlacements()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal("x2", rom.Profile.Game);
        foreach (int stage in new[] { 3, 10, 12 })
        {
            var rows = ReadWaterPackage("X2", stage).Entries["events/native.json"];
            var water = rows.EnumerateArray().Where(r => r.GetProperty("type").GetInt32() == 1 &&
                r.GetProperty("id").GetInt32() == 0x20).Select(r => r.GetProperty("index").GetInt32());
            Assert.Equal(stage switch { 3 => new[] { 1, 9, 121, 148 }, 10 => new[] { 4 }, _ => new[] { 6 } }, water);

            void Check(int index, int address)
            {
                var item = rows[index];
                Assert.Equal(index, item.GetProperty("index").GetInt32());
                Assert.Equal(rom.Number(address) & 3, item.GetProperty("type").GetInt32());
                Assert.Equal(rom.Number(address + 1, 2), item.GetProperty("y").GetInt32());
                Assert.Equal(rom.Number(address + 3), item.GetProperty("id").GetInt32());
                Assert.Equal(rom.Number(address + 4), item.GetProperty("subtype").GetInt32());
                Assert.Equal(rom.Number(address + 5, 2) & 0x1FFF, item.GetProperty("x").GetInt32());
                Assert.Equal(rom.Number(address + 5, 2) >> 13, item.GetProperty("flags").GetInt32());
            }

            if (stage == 3)
            {
                Check(1, 0x29DE0D);
                Check(9, 0x29DE48);
                Check(117, 0x29E16E); // drain
                Check(121, 0x29E18A);
                Check(147, 0x29E24B); // door $04
                Check(148, 0x29E253);
                Check(154, 0x29E27E); // door $85
                Check(155, 0x29E286); // Bubble Crab
            }
            else if (stage == 10)
            {
                Check(4, 0x29F82C);
                Check(59, 0x29F9CE); // door $12
                Check(67, 0x29FA09); // door $93
            }
            else
            {
                Check(5, 0x29FD55); // teleporter $04
                Check(6, 0x29FD5D);
                Check(7, 0x29FD64); // Bubble Crab rematch
            }
        }
    }

    [X2WaterSourceFact]
    public void X2WaterLoadSelectsTheCrabRoomByObjectSetAndTransfersBothBg3Resources()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal("x2", rom.Profile.Game);
        // $00:9DCC. The first two stage comparisons jump straight to $9DE2.
        Assert.Equal(3, rom.Number(0x009DD0));
        Assert.Equal(0x009DE2, 0x009DD3 + rom.Number(0x009DD2));
        Assert.Equal(10, rom.Number(0x009DD4));
        Assert.Equal(0x009DE2, 0x009DD7 + rom.Number(0x009DD6));
        Assert.Equal(12, rom.Number(0x009DD8));
        Assert.Equal(0x1F18, rom.Number(0x009DDC, 2));
        int selector = rom.Number(0x009DDF);
        Assert.Equal(4, selector);
        Assert.Equal(0x009DF6, 0x009DE2 + rom.Number(0x009DE1));
        const int directory = 0x06A4C5;
        int slots = directory + rom.Number(directory + 2 * 12, 2);
        int Record(int slot) => directory + rom.Number(slots + 2 * slot, 2);
        int chosen = Assert.Single(Enumerable.Range(0, 10).Where(slot => rom.Number(Record(slot)) == selector));
        Assert.Equal(4, chosen);
        int record = Record(chosen);
        Assert.Equal(0x06AC44, record);
        Assert.Equal((304, 1088), (rom.Number(record + 4, 2), rom.Number(record + 6, 2)));
        Assert.Equal((256, 1024), (rom.Number(record + 8, 2), rom.Number(record + 10, 2)));

        void Transfer(int operand, int id, int bytes, int destination)
        {
            int list = 0x060000 | rom.Number(0x06F831 + rom.Number(operand), 2);
            Assert.Equal(id, rom.Number(list));
            Assert.Equal(bytes, rom.Number(list + 1, 2));
            Assert.Equal(destination, rom.Number(list + 3, 2) & 0x7FFF);
            Assert.Equal(bytes, rom.Number(rom.Profile.Graphics + id * 5 + 5, 2));
        }

        Transfer(0x009DE7, 0x22, 2048, 0x0800);
        Transfer(0x009DEF, 0x1C, 96, 0);
        Assert.Equal(0x09, rom.Number(0x009D71)); // BGMODE
        Assert.Equal(0x13, rom.Number(0x009DE3)); // TM before admission
        Assert.Equal(0x17, rom.Number(0x02E3A4)); // TM
        Assert.Equal(0x13, rom.Number(0x02E3A9)); // TS
        Assert.Equal(0x02, rom.Number(0x02E3AE)); // CGWSEL
        Assert.Equal(0x5F, rom.Number(0x02E3B3)); // CGADSUB on entry
    }
}
