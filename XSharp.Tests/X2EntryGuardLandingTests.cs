using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2EntryGuardLandingTests
{
    [Theory]
    [InlineData(false, 0, 16590, 7966, 10430)]
    [InlineData(true, 1, 16574, 7944, 10408)]
    public void TheEntranceRunsTheFloorProbeOnlyOnImpactAndReturnsToTheGuard(
        bool right, int playerOffset, int impact, int recovering, int resume)
    {
        var player = new X2PlayerDispatchState { Descriptor20 = 0xB045, Flags11 = 66,
            Motion = new X2PlayerDispatchMotion { XRaw = (721 - playerOffset) << 8, YRaw = 790 << 8 } };
        int reads = 0;
        var work = X2DiskBoyHopWork.Land(720, (885 << 8) + 160 + 1145, -1145, right, true, 0, 578, 700,
            player, [], (x, y) =>
            {
                Assert.Equal((720, 912), ((int)x, (int)y));
                ++reads;
                return 0x3B;
            }, [], out ushort floor);
        Assert.Equal(893, floor);
        Assert.Equal(1, reads);
        Assert.Equal(impact, work.HandlerMasterCycles);
        for (int tick = 0; tick < 16; ++tick)
        {
            Assert.Equal(tick < 4 ? 0xF2FE : 0xF301, work.Animation.ScriptAddress);
            Assert.Equal((tick < 4 ? 4 : 16) - tick, work.Animation.Remaining);
            var sprite = Assert.IsType<X2Cx4SpriteRecord>(work.Sprite);
            Assert.Equal(893, sprite.Y);
            if (tick > 0) Assert.Equal(recovering + (tick == 4 ? 574 : 0), work.HandlerMasterCycles);
            work = X2DiskBoyHopWork.Recover(720, floor, right, true, 578, 700, player, [], work.Animation, []);
        }
        Assert.Equal(resume, work.HandlerMasterCycles);
        Assert.Equal(new X2PlayerAnimationState(127, 128, 142, 0xF346), work.Animation);
    }
}
