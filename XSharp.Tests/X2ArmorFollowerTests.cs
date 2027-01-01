using System.Buffers.Binary;
using System.Security.Cryptography;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X2ArmorFollowerTests
{
    private static readonly ArmorPartEquipment Part = new(OriginalGame.X2);
    private static readonly ArmorLoadout Full = new() { Helmet = Part, Arms = Part, Body = Part, Legs = Part };

    [Fact]
    public void HelmetSelectsTheSharedPlayerDirectoryAndDoesNotAllocateAnArmorSlot()
    {
        var followers = new X2ArmorFollowers();
        followers.Seed(new() { Helmet = Part, Body = new(OriginalGame.X3) });
        followers.Reward(ArmorParts.Helmet, 1);
        followers.Reward(ArmorParts.Arms, 11);
        Assert.Empty(followers.Active);

        var memory = new byte[8192];
        var x = memory.AsSpan(0x9D8);
        x[0x10] = x[0x50] = 255;
        x[0x13] = 2;
        x[0x14] = 0xD1;
        x[0x15] = 0xA4;
        x[0x31] = 9;
        x[0x32] = 0x96;
        x[0x6F] = 73;
        var ordinary = new X2PlayerAnimationControl();
        ordinary.ImportInitialState(memory);
        var helmet = new X2PlayerAnimationControl();
        x[0x16] = 0x18;
        Assert.Throws<ArgumentException>(() => helmet.ImportInitialState(memory));
        memory[0x1FD0] = 0x6F;
        helmet.ImportInitialState(memory);
        for (int tick = 0; tick < 10; tick++)
        {
            Assert.Equal(ordinary.State, helmet.State);
            Assert.Equal(ordinary.CachedFrame, helmet.CachedFrame);
            Assert.Equal(ordinary.LastTransfers, helmet.LastTransfers);
            X2PlayerAnimationInput input = new(PlayerState.STAND, PlayerState.STAND,
                0, 0, false, true, false, 0, false);
            ordinary.Step(input);
            helmet.Step(input);
        }
        x[0x16] = 0x19;
        Assert.Throws<ArgumentException>(() => helmet.ImportInitialState(memory));
        x[0x16] = 0x18;
        x[0x18] = 1;
        Assert.Throws<ArgumentException>(() => helmet.ImportInitialState(memory));
    }

    [Fact]
    public void BaseBodyRetainsARepeatedImageRequestWithoutAnyArmorSlots()
    {
        var followers = new X2ArmorFollowers();
        Assert.Empty(followers.Active);
        followers.Advance(default, true, true, 55, 1, false);
        Assert.Equal((byte)55, followers.CachedFrame);
        Assert.False(followers.FramePending);
        followers.Advance(default, true, true, 55, 1, true);
        Assert.True(followers.FramePending);
        followers.Advance(default, true, true, 55, 1, false);
        Assert.True(followers.FramePending);
        followers.Advance(default, true, true, 56, 1, false);
        Assert.Equal((byte)56, followers.CachedFrame);
        Assert.False(followers.FramePending);
        followers.Advance(default, true, true, 25, 3, false, 0xA51D);
        Assert.False(followers.FramePending);
        followers.Advance(default, true, true, 25, 3, false, 0xA52A);
        Assert.True(followers.FramePending);
        followers.Advance(default, true, true, 35, 3, false, 0xA5D6);
        Assert.False(followers.FramePending);
        followers.RequestFrame();
        followers.Advance(default, true, true, 35, 2, false, 0xA5D6);
        Assert.True(followers.FramePending);
        followers.Advance(default, true, true, null, null, false);
        Assert.Null(followers.CachedFrame);
        Assert.Null(followers.FramePending);
        followers.Advance(default, true, true, 56, 1, false);
        Assert.Equal((byte)56, followers.CachedFrame);
        Assert.Null(followers.FramePending);
        Assert.Empty(followers.Active);
    }

    [Fact]
    public void CapsuleMarkersIncrementAnExistingBodyAndEachVisitCopiesAllPoseBits()
    {
        var followers = new X2ArmorFollowers();
        followers.Seed(Full with { Body = null });
        Assert.Equal(new int[] { 0xAE8, 0xB28 }, followers.Active.Select(x => (int)x.Address));
        int rewards = 0;
        var overlay = new X2ArmorCapsuleOverlayControl(ArmorParts.Body);
        for (int tick = 0; tick < 200 && overlay.Active; tick++)
        {
            if (!overlay.Advance().RequestReward) continue;
            followers.Reward(ArmorParts.Body, 1);
            Assert.Equal(++rewards, followers.Body.Activation);
            Assert.Equal(0, followers.Body.Initialization);
            followers.Visit(new(-1, 80, 0, 0x62, 25, true, 3));
            Assert.False(followers.Body.Submitted);
        }
        Assert.Equal(2, rewards);
        Assert.Equal(new int[] { 0x5D, 0x5E, 0x5F }, followers.Active.Select(x => (int)x.Sheet));
        followers.RefreshSheets();
        Assert.All(followers.Active, f => Assert.Equal(0, f.Initialization));
        followers.Visit(new(100, 0, 1, 0x22, 16, false, 7));
        Assert.Equal(2, followers.Body.Activation);
        Assert.All(followers.Active, f =>
        {
            Assert.True(f.Submitted);
            Assert.Equal(1, f.Initialization);
            Assert.Equal(100 << 16, f.X);
            Assert.Equal(0, f.Y);
            Assert.Equal(0x22, f.Pose.Attributes);
            Assert.Equal<byte?>(16, f.Pose.Image);
            Assert.False(f.Pose.Pending);
            Assert.Equal(7, f.Pose.Field19);
        });
        followers.Clear();
        Assert.Empty(followers.Active);
        followers.Seed(Full);
        Assert.All(followers.Active, f => Assert.Equal(1, f.Activation));
    }

    [Fact]
    public void ImportRequiresAReviewedOwnerAndLeavesUnallocatedSlotsEmpty()
    {
        byte[] ram = new byte[8192];
        var body = ram.AsSpan(0xB08, 32);
        body[0] = 255;
        body[1] = body[11] = 1;
        body[4] = 0x40;
        body[7] = 0xAB;
        body[16] = 0x5D;
        body[22] = 0x5E;
        body[24] = 21;
        var followers = X2ArmorFollowers.Import(ram, Full);
        Assert.Same(followers.Body, Assert.Single(followers.Active));
        followers.Visit(new(-3, 12, 1, 0x62, 25, true, 0));
        Assert.Equal((-3 << 16) | (0x40 << 8), followers.Body.X);
        Assert.Equal((12 << 16) | (0xAB << 8), followers.Body.Y);
        Assert.Equal(21, followers.Body.Scratch18);
        followers.RefreshSheets();
        followers.Visit(default);
        Assert.Equal(0, followers.Body.Scratch18);
        followers.Reward(ArmorParts.Body, 1);
        Assert.Empty(followers.Active);
        Assert.Empty(X2ArmorFollowers.Import(ram, Full with { Body = null }).Active);
        foreach (var offset in new[] { 1, 10, 11, 16, 22 })
        {
            body[offset]++;
            Assert.Empty(X2ArmorFollowers.Import(ram, Full).Active);
            body[offset]--;
        }
    }

    [Fact]
    public void VacantBodyFractionsAndActivationSurviveTheNextNamedSnapshot()
    {
        var ram = new byte[8192];
        ram[0xB08 + 4] = 12;
        ram[0xB08 + 7] = 34;
        var followers = X2ArmorFollowers.Import(ram, Full with { Body = null });
        followers.Reward(ArmorParts.Body, 1);
        followers.Advance((13, 21), true, true, 25, 1, false);
        using var bytes = new MemoryStream();
        using var serializer = new BinarySerializer(bytes) { MemberMetadata = true };
        serializer.WriteObject(followers);
        bytes.Position = 0;
        var restored = Assert.IsType<X2ArmorFollowers>(serializer.ReadObject());
        serializer.Resolve();
        restored.Reward(ArmorParts.Body, 1);
        restored.Advance((19, 28), true, false, 25, 4, false);
        var part = Assert.Single(restored.Active);
        Assert.Equal(ArmorParts.Body, part.Part);
        Assert.Equal(2, part.Activation);
        Assert.Equal((19 << 16) | (12 << 8), part.X);
        Assert.Equal((28 << 16) | (34 << 8), part.Y);
        Assert.True(part.Pose.Pending);
        Assert.Equal(1, followers.Body.Activation);
    }

    [Fact]
    public void CacheHitsPreserveThePendingBitOnlyAfterARealRebind()
    {
        var followers = new X2ArmorFollowers();
        followers.Seed(Full);
        void Step(byte image, byte ticks, bool rebind = false) =>
            followers.Advance((11, 14), visible: true, right: true, image, ticks, rebind);
        Step(25, 2);
        Assert.False(followers.Arms.Pose.Pending);
        Step(25, 1);
        Assert.False(followers.Arms.Pose.Pending);
        Step(25, 4);
        Assert.True(followers.Arms.Pose.Pending);
        Step(25, 3);
        Assert.True(followers.Arms.Pose.Pending);
        Step(34, 2);
        Assert.False(followers.Arms.Pose.Pending);
        Step(34, 1, true);
        Assert.True(followers.Arms.Pose.Pending);
        followers.Advance((12, 15), visible: false, right: false, null, null, false);
        Assert.Null(followers.Arms.Pose.Image);
        Assert.Null(followers.Arms.Pose.Pending);
        Assert.False(followers.Arms.Submitted);
        Assert.Equal(0x22, followers.Arms.Pose.Attributes);
    }

    // Component audit only. Supply the measured player to $01:82FA and
    // compare all three follower outputs. The movie runner uses managed X.
    [BizHawkCaptureTheory("XSHARP_TEST_X2_CAPTURES")]
    [InlineData("Moth Stage (slope jumps)", 569, "37490F70940F29C7F1EFF1839DCFE05AD5F9279A593C8CD7F88BE2916D26ED24")]
    public void OccupiedArmorComponentsMatchEveryCapturedPlayerVisit(string folder, int states, string digest)
    {
        using var file = File.OpenRead(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_CAPTURES")!,
            folder, "scene-memory.bin"));
        Assert.Equal(digest, Convert.ToHexString(SHA256.HashData(file)));
        file.Position = 0;
        var ram = new byte[8192];
        file.ReadExactly(ram);
        var followers = X2ArmorFollowers.Import(ram, Full);
        int compared = 0;
        for (int i = 0; i < states; i++)
        {
            if (i > 0)
            {
                file.ReadExactly(ram);
                followers.Visit(X2ArmorPose.Read(ram.AsSpan(0x09D8)));
            }
            foreach (var part in followers.Active)
            {
                var row = ram.AsSpan(part.Address, 32);
                Assert.Equal(row[0], part.Activation);
                Assert.Equal(row[1], part.Initialization);
                Assert.Equal(row[10], part.Dispatch);
                Assert.Equal(row[11], part.Ordinal);
                Assert.Equal(row[16], part.BaseSheet);
                Assert.Equal(row[22], part.Sheet);
                Assert.Equal(row[24], part.Scratch18);
                Assert.Equal(BinaryPrimitives.ReadInt32LittleEndian(row[3..]) & ~255, part.X);
                Assert.Equal(BinaryPrimitives.ReadInt32LittleEndian(row[6..]) & ~255, part.Y);
                Assert.Equal(X2ArmorPose.Read(row), part.Pose);
                compared++;
            }
        }
        Assert.Equal(3 * states, compared);
        Assert.Equal(file.Length, file.Position);
    }
}
