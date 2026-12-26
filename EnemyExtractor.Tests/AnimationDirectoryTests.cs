using System.Security.Cryptography;
using XSharp.Tools.Enemies;
using Xunit;

namespace EnemyExtractor.Tests;

public class AnimationDirectoryTests
{
    private sealed class SourceTheoryAttribute : TheoryAttribute
    {
        public SourceTheoryAttribute(string game)
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_" + game)))
                Skip = $"Set XSHARP_TEST_ROM_{game} to check the native animation tables.";
        }
    }

    [SourceTheory("X1")]
    [InlineData(0x85A929, 0x06, 0x85A7B4)]
    public void X1ListCanPrecedeThePoseTable(int table, int pose, int target) =>
        CheckPose("X1", table, pose, target);

    [SourceTheory("X3")]
    [InlineData(0x05D334, 0x27, 0x05CF0E)]
    [InlineData(0x05D334, 0x28, 0x05D082)]
    [InlineData(0x05D334, 0x29, 0x05D0A6)]
    [InlineData(0x05D334, 0x2A, 0x05D14E)]
    [InlineData(0x05D334, 0x2B, 0x05D160)]
    [InlineData(0x05DB47, 0x12, 0x05D967)]
    [InlineData(0x05DB47, 0x13, 0x05D973)]
    [InlineData(0x05DB47, 0x14, 0x05D973)]
    public void X3ListCanPrecedeThePoseTable(int table, int pose, int target) =>
        CheckPose("X3", table, pose, target);

    private static void CheckPose(string game, int table, int pose, int target)
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_" + game)!);
        Assert.Equal(target, rom.RelativeWordTarget(table, pose));
        Assert.Throws<InvalidDataException>(() => rom.RelativeWordTarget(table, -1));
        Assert.Throws<InvalidDataException>(() => rom.RelativeWordTarget(table, (0x10000 - (table & 0xFFFF)) / 2));
    }

    [SourceTheory("X3")]
    [InlineData(0x33, 0x3FD09E, 37, 0x3FD296)]
    [InlineData(0x37, 0x3FD09E, 37, 0x3FD296)]
    [InlineData(0x4B, 0x3FD0E8, 32, 0x3FD240)]
    public void X3AdjacentTablesShareScriptsButHaveSeparateSelectorBounds(int group, int table, int count, int last)
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        var result = NativeAnimationExtractor.Extract(rom, group, count);
        Assert.Equal(table, result.Table);
        Assert.Equal(last, result.Entries[^1]);
        Assert.Throws<ArgumentOutOfRangeException>(() => NativeAnimationExtractor.Extract(rom, group, count + 1));
    }

    [SourceTheory("X2")]
    [InlineData(0x00)] [InlineData(0x18)] [InlineData(0x5D)] [InlineData(0x5E)] [InlineData(0x5F)]
    public void X2ReadsAll133SelectorsIncludingTheUpperFive(int group) =>
        Check("X2", group, 0x2FA222, 133, 0x2FA346, 0x2FA33E);

    // Independent directory addresses and counts from native-animation-graph
    // at 2c93aabe. Each group contributes its count, table, then entry addresses
    // as little-endian 32-bit values. These include aliases and check list
    // boundaries independently from how far each animation can be executed.
    [SourceTheory("X1")]
    [InlineData("X1", 0xAFA000, 176, 1631, "5c569da66458747c3bea8ec2f3b652bcdff6380f66294585cff0710b18dece93")]
    public void AllX1Groups(string game, int root, int groups, int pairs, string hash) =>
        CheckDirectory(game, root, groups, pairs, hash);

    [SourceTheory("X2")]
    [InlineData("X2", 0x2FA000, 182, 2432, "f993dafd9cf308f5610b1d35b23d0af70de41a9517df3f4bc9edf80ff43eef5f")]
    public void AllX2Groups(string game, int root, int groups, int pairs, string hash) =>
        CheckDirectory(game, root, groups, pairs, hash);

    [SourceTheory("X3")]
    [InlineData("X3", 0x3F8000, 215, 2892, "8ce88a950139a5fbb955d3123267c54fae1a1c061605be26fc033b30a9826629")]
    public void AllX3Groups(string game, int root, int groups, int pairs, string hash) =>
        CheckDirectory(game, root, groups, pairs, hash);

    private static void CheckDirectory(string game, int root, int groups, int pairs, string hash)
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_" + game)!);
        using var bytes = new MemoryStream();
        using var writer = new BinaryWriter(bytes);
        int total = 0;
        for (int group = 0; group < groups; group++)
        {
            int table = rom.Number(root + 3 * group, 3);
            int count = NativeAnimationExtractor.SelectorCount(rom, group);
            Assert.Throws<ArgumentOutOfRangeException>(() => NativeAnimationExtractor.Extract(rom, group, count + 1));
            writer.Write(count);
            writer.Write(table);
            for (int i = 0; i < count; i++)
                writer.Write(rom.RelativeWordTarget(table, i));
            total += count;
        }
        Assert.Throws<ArgumentOutOfRangeException>(() => NativeAnimationExtractor.SelectorCount(rom, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => NativeAnimationExtractor.SelectorCount(rom, groups));
        Assert.Throws<ArgumentOutOfRangeException>(() => NativeAnimationExtractor.Extract(rom, 0, 0));
        Assert.Equal(pairs, total);
        Assert.Equal(hash, Convert.ToHexStringLower(SHA256.HashData(bytes.ToArray())));
    }

    [SourceTheory("X3")]
    [InlineData(0x00)] [InlineData(0x18)] [InlineData(0x5D)] [InlineData(0x5E)] [InlineData(0x5F)] [InlineData(0x4A)]
    public void X3ReadsAll136SelectorsIncludingTheUpperEight(int group) =>
        Check("X3", group, group == 0x4A ? 0x3FCC74 : 0x3FCB64, 136, 0x3FCE38, 0x3FCD84);

    private static void Check(string game, int group, int table, int count, int firstHigh, int last)
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_" + game)!);
        var all = NativeAnimationExtractor.Extract(rom, group, count);
        Assert.Equal(table, all.Table);
        Assert.Equal(count, all.Entries.Length);
        Assert.Equal(firstHigh, all.Entries[128]);
        Assert.Equal(last, all.Entries[^1]);
        for (int i = 0; i < count; i++)
        {
            int offset = rom.Number(table + 2 * i, 2);
            Assert.Equal((table & 0xFF0000) | ((table + offset) & 0xFFFF), all.Entries[i]);
        }
        var prefix = NativeAnimationExtractor.Extract(rom, group, 128);
        Assert.Equal(prefix.Entries, all.Entries[..128]);
        Assert.Throws<ArgumentOutOfRangeException>(() => NativeAnimationExtractor.Extract(rom, group, count + 1));
    }
}
