using XSharp.Enemies.X1;
using Xunit;

namespace XSharp.Tests;

public sealed class AmenhopperDamageDropTests
{
    [Theory]
    [InlineData(0, new[] { 207, 16, 16, 8, 8, 1 })]
    [InlineData(1, new[] { 158, 32, 32, 16, 16, 2 })]
    [InlineData(3, new[] { 128, 64, 64, 0, 0, 0 })]
    [InlineData(255, new[] { 62, 6, 98, 31, 59, 0 })]
    public void EveryRandomBytePreservesTheNativeUnnormalizedDropBands(byte argument, int[] expected)
    {
        int[] counts = new int[6];
        for (int random = 0; random < 256; random++)
            counts[(int) AmenhopperDrops.Select(argument, (byte) random)]++;
        Assert.Equal(expected, counts);
    }

    [Fact]
    public void RealBusterReceiversPreserveDamageAudioDropArgumentsAndSourceOrder()
    {
        var lines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Fixtures/Enemies/amenhopper-damage-events.csv"));
        var header = lines[0].Split(',');
        var rows = lines.Skip(1).Where(l => l.Length > 0).Select(l =>
            l.Split(',').Select((v, i) => (header[i], v)).ToDictionary(x => x.Item1, x => x.Item2)).ToArray();
        Assert.Equal(new[] { 1, 255 }, Values(1, "receiver"));
        Assert.Equal(new[] { 255 }, Values(2, "receiver"));
        Assert.Equal(new[] { 2, 1 }, Values(1, "contactSuppliedCarry", "hp"));
        Assert.Equal(new[] { 129, 128 }, Values(1, "receiver", "hp"));
        Assert.Equal(new[] { 1 }, Values(2, "contactSuppliedCarry", "hp"));
        Assert.Equal(new[] { 128 }, Values(2, "receiver", "hp"));
        Assert.Equal(new[] { 0x11, 0x23 }, Values(1, "cue"));
        Assert.Equal(new[] { 0x23 }, Values(2, "cue"));
        foreach (var group in rows.GroupBy(r => r["case"]))
        {
            int which = int.Parse(group.Key);
            var sequence = group.ToArray();
            var contacts = sequence.Where(r => r["kind"] == "contactSuppliedCarry").ToArray();
            Assert.All(contacts, r => { Assert.Equal("0", r["weaponId"]); Assert.Equal("2", r["weaponMode"]); Assert.NotEqual("0", r["weaponCollider"]); });
            Assert.Equal(which == 1 ? 2 : 1, contacts.Length);
            int argument = Assert.Single(Values(which, "dropArgument")), random = Assert.Single(Values(which, "dropRng"));
            Assert.Equal(which == 1 ? 1 : 255, argument);
            Assert.Equal(which == 1 ? 7 : 247, Assert.Single(Values(which, "dropStartIndex")));
            Assert.Equal(Assert.Single(Values(which, "dropChoice")), (int) AmenhopperDrops.Select((byte) argument, (byte) random));
            int explosion = Array.FindIndex(sequence, r => r["kind"] == "cue" && r["value"] == "35");
            int drop = Array.FindIndex(sequence, r => r["kind"] == "dropArgument");
            Assert.True(which == 1 ? explosion < drop : drop < explosion);
            Assert.Single(Values(which, "cleanup"));
        }
        Assert.Equal(new[] { 1 }, Values(2, "itemType"));
        Assert.Equal(new[] { 0 }, Values(2, "itemSubtype"));
        int slot = Assert.Single(Values(2, "allocatedItemSlot"));
        Assert.InRange(slot, 0x1628, 0x1927);
        Assert.Equal(0, (slot - 0x1628) % 48);
        Assert.Equal(new[] { 1 }, Values(2, "allocatedItemType"));
        Assert.Equal(new[] { 0 }, Values(2, "allocatedItemSubtype"));
        Assert.Equal(new[] { 182, 176, 78, 47 }, Values(2, "dropResidual"));
        Assert.Equal(new[] { 248, 249, 250, 251 }, Values(2, "dropIndexBeforeIncrement"));
        int[] Values(int which, string kind, string field = "value") => rows.Where(r => int.Parse(r["case"]) == which && r["kind"] == kind).Select(r => int.Parse(r[field])).ToArray();
    }
}
