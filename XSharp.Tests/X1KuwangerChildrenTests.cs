using System.Security.Cryptography;
using XSharp.Bosses.X1;
using XSharp.Engine.Parity;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class X1KuwangerChildrenTests
{
    private static readonly KuwangerInput Room = new(1100, 128, 1024, OddFrame: true);

    private static BoomerKuwangerControl Dash()
    {
        var body = new BoomerKuwangerControl(1200, 24);
        for (int i = 0; i < 300; i++)
            if (body.Advance(Room, () => 0).HasFlag(KuwangerEvent.RequestTrail))
                return body;
        throw new InvalidOperationException("No dash.");
    }

    private static BoomerKuwangerControl Throw(bool free = true)
    {
        var body = Dash();
        for (int i = 0; i < 100; i++)
        {
            var signal = body.Advance(Room with { HornSlotFree = free }, () => 0);
            if (body.Phase != KuwangerPhase.Throw || body.AnimationAge != 38) continue;
            Assert.Equal(free, signal.HasFlag(KuwangerEvent.SpawnHorn));
            return body;
        }
        throw new InvalidOperationException("No horn marker.");
    }

    [Theory]
    [InlineData(true, -16)]
    [InlineData(false, 16)]
    public void FourthTrailUpdateStartsAlternatingSingleImage(bool right, int offset)
    {
        var child = new KuwangerChildren();
        for (int i = 1; i <= 3; i++)
        {
            Assert.True(child.AdvanceTrail(right, active: true));
            Assert.False(child.Visible);
        }
        var restored = BossSnapshot.Restore(child);
        foreach (var actor in new[] { child, restored })
        {
            foreach (int x in new[] { offset, offset * 2, offset })
            {
                Assert.True(actor.AdvanceTrail(right, active: true));
                Assert.True(actor.Visible);
                Assert.Equal(x, actor.OffsetX);
            }
            Assert.False(actor.AdvanceTrail(right, active: false));
            Assert.False(actor.Visible);
        }
    }

    [Fact]
    public void SameTickHitLeavesTheEffectHiddenUntilItsFirstOwnerCheck()
    {
        var body = new BoomerKuwangerControl(1200, 24);
        for (int i = 0; i < 300 && body.Phase != KuwangerPhase.WindUp; i++)
            body.Advance(Room, () => 0);
        for (int i = 0; i < 5; i++) body.Advance(Room, () => 0);
        var signals = body.Advance(Room with { Damage = 1 }, () => 0);
        Assert.True(signals.HasFlag(KuwangerEvent.RequestTrail | KuwangerEvent.Hit));
        var child = new KuwangerChildren();
        for (int i = 1; i <= 4; i++)
        {
            Assert.Equal(i < 4, child.AdvanceTrail(body.FacingRight, body.Phase == KuwangerPhase.Dash));
            Assert.False(child.Visible);
        }
    }

    [Fact]
    public void HornSlotPressureAndFactoryRejectionConsumeJustTheMarker()
    {
        var pool = new ContentObjectSlotPool(0x1428, 64, 8, true);
        for (int i = 0; i < 8; i++) Assert.True(pool.TryAllocate(i, out _));
        var body = Throw(pool.HasFree);
        Assert.False(body.HornAway);
        pool.Release(2, (0, 0));
        Assert.True(pool.HasFree);
        for (int i = 0; i < 20; i++)
            Assert.False(body.Advance(Room, () => 0).HasFlag(KuwangerEvent.SpawnHorn));
        Assert.Equal(0, body.Animation);
        body = Throw();
        body.CancelHornLaunch();
        Assert.False(body.HornAway);
        body.AdvanceHorn(1100, 128);
        Assert.Equal(0, body.Outbound);
    }

    [Fact]
    public void HornPreservesFractionsAndRingsBeforeMotionThenRetiresOnCatch()
    {
        var body = Throw();
        body.RetainHornFractions(83, 129);
        var child = new KuwangerChildren();
        Assert.True(child.AdvanceHorn(body, 1100, 128));
        Assert.Equal((1200 * 256 + 83, 128 * 256 + 129, 40), (body.HornX, body.HornY, body.Outbound));
        for (int i = 1; i < 16; i++)
        {
            Assert.True(child.AdvanceHorn(body, 1100, 128));
            Assert.False(child.Sound);
        }
        var clone = BossSnapshot.Restore(child);
        var restored = body.Snapshot();
        for (int i = 16; i <= 200; i++)
        {
            bool flying = child.AdvanceHorn(body, 1100, 128);
            Assert.Equal(flying, clone.AdvanceHorn(restored, 1100, 128));
            Assert.Equal(i % 16 == 0, child.Sound);
            Assert.Equal((body.HornX, body.HornY, child.Age, child.Sound),
                (restored.HornX, restored.HornY, clone.Age, clone.Sound));
            if (i == 40) Assert.Equal((266323, 32897, (byte)24), (body.HornX, body.HornY, body.Heading));
            if (i == 48) Assert.Equal((261559, 38685, (byte)16), (body.HornX, body.HornY, body.Heading));
            if (i == 80) Assert.Equal((291155, 37497, (byte)7), (body.HornX, body.HornY, body.Heading));
            if (!flying)
            {
                Assert.Equal(95, i);
                Assert.Equal((306227, 35265, (byte)8), (body.HornX, body.HornY, body.Heading));
                break;
            }
        }
        Assert.True(body.HornCaught && body.HornAway);
        body.Advance(Room, () => 0);
        Assert.False(body.HornAway);
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")))
                Skip = "Set XSHARP_TEST_ROM_X1 for X1 USA.";
        }
    }

    [SourceFact]
    public void SourceCoversPoolSelectionTrailAlternationLaunchCatchAndPriorEndCue()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        Assert.Equal("449A00631208FBCC8D58209E66D0D488674B7FB1", rom.Sha1);
        Assert.Equal(0xF54F, rom.Number(0x80F3CF + 2 * 0x34, 2));
        Assert.Equal(0x87F3C0, rom.Number(0x80F550, 3));
        Assert.Equal(new byte[] { 0, 0, 5, 5, 0 }, rom.Read(0x86C319, 5));
        Check(0x87F3C0, 106, "A4E5579E39D7E5815DF3688FF992003C2869C8F36844ADDEC9EC6230DEEF976D");
        Check(0x83AB58, 274, "191F8C5CA58CC3B0FFB50DEEA9436688EECBD7C4D93CAD22D4C2AB8A817A7AD0");
        Check(0x878D79, 24, "F8D94BFC74A1F2CC22E0988CBDFE1AE9CA93D0D1DEBCF304E594F9272A75D229");
        Check(0x878E15, 39, "F060BBE3217B548BCCA444FD64AE93E0882A5AAE164A11E73DD3159484A8711B");
        Check(0xAFD40D, 29, "F784FBF8282F1998E4C234B203D3170D0F958991BA6A6C43D2C8CFD39EB1DE00");
        Check(0x878C23, 22, "DE3F2239549BB9681A0B1073946FEB605B9E6813207D18637B1DA14A5F416379");

        void Check(int address, int size, string digest) =>
            Assert.Equal(digest, Convert.ToHexString(SHA256.HashData(rom.Read(address, size))));
    }
}
