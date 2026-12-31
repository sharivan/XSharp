using System.Buffers.Binary;
using System.Security.Cryptography;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X3ArmorFollowerTests
{
    private static ArmorLoadout Loadout(int mask) =>
        BizHawkStart.DecodeArmor(OriginalGame.X3, (byte)mask, 0);

    [Theory]
    [InlineData((byte)40)]
    [InlineData((byte)41)]
    public void TheLateDrillWriteKeepsThePrecedingTransferKeyForOneVisit(byte image)
    {
        var parts = new X3ArmorFollowers();
        parts.Seed(Loadout(2));
        parts.Advance((5, 6), true, true, 44, 1, false, false);
        parts.Advance((5, 6), true, false, image, 6, false, false, drillRewrite: true);
        Assert.Equal(new X3ArmorPose(5, 6, 1, 0x22, image, true, 0), parts.Arms.Pose);
        parts.Advance((5, 6), true, false, image, 5, false, false);
        Assert.False(parts.Arms.Pose.Pending);
        // A repeated cell without a late rewrite retains its pending bit.
        parts.Advance((5, 6), true, false, image, 6, false, false);
        parts.Advance((5, 6), true, false, image, 5, false, false);
        Assert.True(parts.Arms.Pose.Pending);
    }

    [Fact]
    public void AllLowerMasksEnableOnlyTheOriginalFixedComponents()
    {
        for (int mask = 0; mask < 16; mask++)
        {
            var parts = new X3ArmorFollowers();
            parts.Seed(Loadout(mask));
            parts.Reward(ArmorParts.Helmet);
            parts.Advance((9, 27), true, true, 25, 4, false, false);
            int active = 0;
            foreach (var part in parts.Active)
            {
                Assert.Equal(0xAE8 + part.Ordinal * 32, part.Address);
                Assert.Equal(1, part.Activation);
                Assert.Equal(1, part.Initialization);
                Assert.Equal(0x5D + part.Ordinal, part.Sheet);
                Assert.True(part.Submitted);
                active |= 2 << part.Ordinal;
            }
            Assert.Equal(mask & 14, active);
            parts.Reward(ArmorParts.Arms);
            Assert.Equal((mask & 2) != 0 ? 2 : 1, parts.Arms.Activation);
            Assert.Equal(0, parts.Arms.Initialization);
            parts.Clear();
            Assert.Empty(parts.Active);
        }
    }

    [Theory]
    [InlineData(0x80)]
    [InlineData(0xFF)]
    public void SuppressedBodyKeepsTheLastPoseUntilTheAssemblyIsRebound(byte control)
    {
        var ram = new byte[8192];
        var body = ram.AsSpan(0xB08, 32);
        body[0] = 0x80;
        body[1] = control;
        body[4] = 19;
        body[7] = 27;
        body[11] = body[14] = 1;
        body[16] = 0x5D;
        body[22] = 0x5E;
        body[23] = 0x8D;
        body[24] = 0xAA;
        body[25] = 0xC8;
        var parts = X3ArmorFollowers.Import(ram, Loadout(4));
        var before = parts.Body.Pose;
        ram.AsSpan().Clear();
        parts.Advance((-27, 45), true, true, 22, 2, false, false);
        Assert.Equal(before with { DrawGate = 0 }, parts.Body.Pose);
        Assert.Equal(0xAA, parts.Body.Scratch18);
        Assert.False(parts.Body.Submitted);
        parts.Advance((-27, 45), true, true, 22, 1, true, false);
        Assert.Equal(0x36, parts.Body.Sheet);
        Assert.Equal(0x35, parts.Legs.BaseSheet);
        Assert.False(parts.Legs.Active);
        Assert.True(parts.Body.Submitted);
        Assert.Equal((-27 << 16) | (19 << 8), parts.Body.X);
        Assert.Equal((45 << 16) | (27 << 8), parts.Body.Y);
        Assert.Equal(0, parts.Body.Scratch18);
        Assert.Equal(0, parts.Body.Pose.Field19);
        Assert.False(parts.Body.Pose.Pending);
    }

    [Fact]
    public void TheActivationByteWrapsAndAForeignRecordNeverClaimsTheSlot()
    {
        var ram = new byte[8192];
        ram[0xAE8] = 0xFF;
        ram[0xAE9] = 7;
        ram[0xAF8] = 0x5D;
        ram[0xAFE] = 0x5D;
        ram[0xB00] = 12;
        var parts = X3ArmorFollowers.Import(ram, Loadout(2));
        parts.Advance((15, 9), true, false, 0, 55, false, false);
        Assert.Equal(7, parts.Arms.Initialization);
        Assert.Equal(12, parts.Arms.Scratch18);
        parts.Reward(ArmorParts.Arms);
        Assert.Empty(parts.Active);
        Assert.Empty(X3ArmorFollowers.Import(ram, new ArmorLoadout { Arms = new(OriginalGame.X2) }).Active);
        foreach (int address in new[] { 0xAF2, 0xAF3, 0xAF8 })
        {
            ram[address]++;
            Assert.Empty(X3ArmorFollowers.Import(ram, Loadout(2)).Active);
            ram[address]--;
        }
        Assert.Throws<ArgumentException>(() => X3ArmorFollowers.Import(ram.AsSpan(0, 8191), Loadout(2)));
    }

    [Fact]
    public void SnapshotPreservesTheSheetCacheAndThreeIndependentPauseGates()
    {
        var ram = new byte[8192];
        ram[0x1EFB] = 0x80;
        ram[0x1EFD] = 0x03;
        var parts = X3ArmorFollowers.Import(ram, Loadout(14));
        parts.Seed(Loadout(14));
        parts.Advance((5, 6), false, false, 55, 1, false, false);
        using var bytes = new MemoryStream();
        using var serializer = new BinarySerializer(bytes) { MemberMetadata = true };
        serializer.WriteObject(parts);
        bytes.Position = 0;
        var restored = Assert.IsType<X3ArmorFollowers>(serializer.ReadObject());
        serializer.Resolve();
        restored.RestoreGates();
        Assert.Equal(0x80, restored.Arms.Pose.DrawGate);
        Assert.False(restored.Body.Submitted);
        Assert.Equal(3, restored.Legs.Pose.DrawGate);
        Assert.False(parts.Arms.Submitted);
        restored.Advance((6, 7), true, false, 55, 1, false, true);
        Assert.True(restored.Arms.Pose.Pending);
        restored.Advance((6, 7), true, false, 55, 1, true, false);
        Assert.False(restored.Arms.Pose.Pending);
        restored.Advance((6, 7), true, false, null, null, false, false);
        Assert.Null(restored.Arms.Pose.Image);
        Assert.Null(restored.Arms.Pose.Pending);
    }

    // Component-only control. Supply the measured player and visit clock,
    // but never copy a later follower register into a managed component.
    [BizHawkCaptureTheory("XSHARP_TEST_X3_CAPTURES")]
    [InlineData("Catfish Stage (begin)", 1355, 2230, 1108, 0, 0, "7BDFE0954EF5B120654354F0AF9C45D123D761742EFCE3FE94664966C0D194AB")]
    [InlineData("Catfish Stage (climbing to body armor)", 1364, 2728, 1355, 63, 0, "8CDC4C7D5EB87E242F32628E42290283900E7D37C261E7BA64A7DC842FAFBCDB")]
    [InlineData("Catfish Stage (heart tank)", 482, 964, 481, 0, 0, "1287DB69CA97760A820B49A9CEAA895EF07670C69D87D690E1398E6C5B8C5D62")]
    [InlineData("Catfish Stage (neons to heart tank)", 702, 1404, 701, 134, 0, "19AD540E9F2F1E0BCA3E0006D7050A4F4B5A33855BC536281973AA3A42B5F636")]
    [InlineData("Frost Shield", 5516, 11032, 5482, 0, 1, "685901FC2DD07054A381FDEE2260039C13EE5246DEFDCA05A6296598FA93AC5C")]
    [InlineData("Tornado Fang", 2036, 4072, 2035, 0, 0, "2DAF55675739638AC12762E83FF28794C4A9173BAA2CAB07CD8E3FAECD4157D4")]
    public void EveryCapturedSlotMatchesAcrossAssemblyChangesAndMenuHolds(string title, int states,
        int occupied, int sweeps, int alternate, int gateRestores, string digest)
    {
        using var file = File.OpenRead(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CAPTURES")!,
            title, "scene-memory.bin"));
        Assert.Equal(digest, Convert.ToHexString(SHA256.HashData(file)));
        file.Position = 0;
        var ram = new byte[8192];
        file.ReadExactly(ram);
        var equipment = BizHawkStart.DecodeArmor(OriginalGame.X3, ram[0x1FD1], ram[0x1FD7]);
        var parts = X3ArmorFollowers.Import(ram, equipment);
        int checkedRows = 0, visits = 0, changedSheet = 0, restored = 0;
        for (int i = 0; i < states; i++)
        {
            if (i != 0)
            {
                byte clock = ram[0x9CC], pause = ram[0x1F37], control = ram[0x9D9], sheet = ram[0x9EE];
                file.ReadExactly(ram);
                if (pause == 1 && ram[0x1F37] == 0x80)
                {
                    parts.RestoreGates();
                    restored++;
                }
                if (clock != ram[0x9CC] && ram[0x9D9] != 0)
                {
                    if (control == 0) parts.Seed(equipment);
                    if (sheet != ram[0x9EE]) parts.Select(ram[0x9EE] is 0x33 or 0x34);
                    parts.Visit(X3ArmorPose.Read(ram.AsSpan(0x09D8)));
                    visits++;
                }
            }
            if (ram[0x9EE] is 0x33 or 0x34) changedSheet++;
            foreach (var part in new[] { parts.Arms, parts.Body, parts.Legs })
            {
                var row = ram.AsSpan(part.Address, 32);
                Assert.Equal(row[0], part.Activation);
                if (!part.Active) continue;
                CheckActive(part, row);
                checkedRows++;
            }
        }
        Assert.Equal((occupied, sweeps, alternate, gateRestores), (checkedRows, visits, changedSheet, restored));
        Assert.Equal(file.Length, file.Position);
    }

    internal static void CheckActive(X3ArmorFollower part, ReadOnlySpan<byte> row)
    {
        Assert.Equal(row[1], part.Initialization);
        Assert.Equal(row[10], part.Dispatch);
        Assert.Equal(row[11], part.Ordinal);
        Assert.Equal(row[16], part.BaseSheet);
        Assert.Equal(row[22], part.Sheet);
        Assert.Equal(row[24], part.Scratch18);
        Assert.Equal(BinaryPrimitives.ReadInt32LittleEndian(row[3..]) & ~255, part.X);
        Assert.Equal(BinaryPrimitives.ReadInt32LittleEndian(row[6..]) & ~255, part.Y);
        Assert.Equal(X3ArmorPose.Read(row), part.Pose);
    }
}
