using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X2AirborneSearchTests
{
    private const ulong SmallPool = (1UL << 40) - 1;

    [Theory]
    [InlineData(-65, 0, 966)]
    [InlineData(-64, -65, 1114)]
    [InlineData(-64, -64, null)]
    [InlineData(-64, 287, null)]
    [InlineData(319, 287, null)]
    [InlineData(320, -65, 966)]
    [InlineData(0, 288, 1114)]
    [InlineData(320, 0, 966)]
    public void UnlinkedFragmentLeavesBeforeMovingOrDrawing(int dx, int dy, int? clocks)
    {
        foreach (ushort camera in new ushort[] { 0, 600, 0xFFF0 })
        {
            var x = unchecked((ushort)(camera + dx));
            var y = unchecked((ushort)(camera + dy));
            Assert.Equal(clocks, X2ReploidWork.FragmentRetirement(x, y, camera, camera) + 104);
        }
    }

    [Fact]
    public void FlashReservesOneSlotAndKeepsThePositionedCueEvenAtCapacity()
    {
        foreach (var (delta, work) in new[]
        {
            (-255, 3506), (-254, 3466), (-1, 3466), (0, 3448), (253, 3448), (254, 3466)
        })
        {
            Assert.Equal(work, X2ReploidWork.BeginBurst(662, (ushort)(662 - delta), 0, out int? slot));
            Assert.Equal(0, slot);
        }
        Assert.Equal(3622, X2ReploidWork.BeginBurst(662, 662, 1, out int? second));
        Assert.Equal(1, second);
        Assert.Equal(10234, X2ReploidWork.BeginBurst(662, 662, SmallPool >> 1, out int? last));
        Assert.Equal(39, last);
        Assert.Equal(9878, X2ReploidWork.BeginBurst(662, 662, SmallPool, out int? none));
        Assert.Null(none);
        Assert.Equal(9936, X2ReploidWork.BeginBurst(662, 917, SmallPool, out none));
        Assert.Null(none);
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            X2ReploidWork.BeginBurst(0, 0, SmallPool + 1, out _));
    }

    [Fact]
    public void AllSixReservationsRunEvenAfterTheFirstFailure()
    {
        foreach (var (free, work) in new[]
        {
            (0x3FUL, 8886), (0xFCUL, 10974), (0xAAAUL, 12540), (1UL, 37966),
            (1UL << 39, 44752), (0x2AUL, 26856), (0UL, 44304)
        })
        foreach (bool linked in new[] { true, false })
        {
            int cost = X2ReploidWork.EndBurst(linked, SmallPool ^ free, out ulong chips);
            Assert.Equal(work - (linked ? 0 : 148), cost);
            Assert.Equal(free, chips);
        }
        Assert.Equal(8886, X2ReploidWork.EndBurst(true, 0, out ulong prefix));
        Assert.Equal(0x3FUL, prefix);
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            X2ReploidWork.EndBurst(true, SmallPool + 1, out _));
    }

    [CartridgeFact]
    public void BurstPiecesInitializeWithoutDrawingAndFlashRetiresBeforeTheRepeatedCell()
    {
        var image = BootstrapGraphicsSource.ReadImage();
        var bank = image.AsSpan(0x2F * 32768, 32768);
        foreach (var (subtype, frame) in new[]
        {
            (0x99, 6), (0x98, 23), (0x97, 22), (0x96, 20), (0x95, 19), (0x94, 18)
        })
        {
            var chip = X2ReploidWork.StartFragment((byte)subtype, bank);
            Assert.Equal(3694, chip.HandlerMasterCycles);
            Assert.Equal(128 | frame, chip.Animation.FrameFlags);
            Assert.Equal(8, chip.Animation.Remaining);
            Assert.Null(chip.Sprite);
        }

        X2PlayerAnimationState? pose = null;
        int[] work = [2358, 1886, 1312, 1886, 1312, 1312, 1886, 1312, 1312, 1886, 1312, 1312,
            1886, 1312, 1312, 1886, 1312, 1312, 1886, 1312, 1886, 1312, 1252];
        for (int i = 0; i < work.Length; i++)
        {
            var light = X2ReploidWork.VisitFlash(662, 866, 545, 736, 0x24, pose, bank);
            Assert.Equal(work[i], light.HandlerMasterCycles);
            Assert.Equal(i < work.Length - 1, light.Sprite.HasValue);
            if (i == work.Length - 1)
            {
                Assert.Equal(0xA99D, light.Animation.ScriptAddress);
                Assert.Equal(pose!.Value.FrameFlags, light.Animation.FrameFlags);
            }
            pose = light.Animation;
        }
    }
}
