using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2GroundEntryTests
{
    private static byte Air(ushort x, ushort y) => 0;

    // $08:A628 has released $22. The outgoing descent velocity is
    // still stored, the final pose is cached and the floor bit is set.
    private static X2PlayerDispatchState AfterLanding(bool recentTap) => new(
        new(128 << 8, 943 << 8, 0, -2048, 0, -1408, 64),
        new(2, (byte)(recentTap ? 15 : 16), (byte)(recentTap ? 2 : 0), (byte)(recentTap ? 7 : 0), 0, 0),
        new(255, 128, 0xBE, 0xA4B5), 62, 0, 0, 0xA153, 0x62, 4, 0x3B);

    [Theory]
    [InlineData(true, 30328, 17490, 48472, 23758, 18936, 18564, 18384,
        20036, 18282, 13462, 18280, 20210, 18398, 13462, 18304, 20520, 18282,
        13462, 18280, 20558, 18282, 13462, 18280, 20732, 18218, 13398, 18216)]
    [InlineData(false, 30248, 42898, 22952, 19580, 23986, 12780, 18962,
        19354, 18964, 12780, 18962, 19528, 19080, 12780, 18962, 19726, 19100,
        12780, 18962, 19876, 18964, 12780, 18962, 20050, 18900, 12716, 18898)]
    public void FirstStrideAndImmediateDashKeepTheIncomingCharge(bool recentTap, params int[] work)
    {
        var player = AfterLanding(recentTap);
        var charge = new X2BusterChargeControl();
        charge.Restore(new(67, 4, 4, 1, 0));
        int start = recentTap ? 2 : 1;
        ulong slots = 1;
        for (int i = 0; i < work.Length; i++)
        {
            ushort buttons = (ushort)(i < start ? 0x4100 : 0x4180);
            var input = new X2PlayerDispatchInput(buttons, (ushort)(i == start ? 0x80 : 0), (byte)(213 + i), slots);
            var queue = new X2GraphicsTransferQueue();
            var result = X2PlayerDispatchWorkPlanner.MeasureCharging(player, input, Air, charge, queue);
            Assert.Equal(work[i], result.IntrinsicMasterCycles);
            player = result.Player;
            slots = result.SmallSlots;
            Assert.Equal(68 + i, charge.Snapshot.Counter);
            Assert.Equal(i < 12 ? 4 : 6, charge.Snapshot.Phase);
            Assert.Equal((i & 1) == 0 ? 1 : 0, queue.PlayerPaletteRequests);
            Assert.Equal(i < start ? 2 : 0x14, player.Mode);
            Assert.Equal(i == 0 ? 0 : i < start ? 2 : 1, player.Substate);
            Assert.Equal((128 << 8) + (i > 0 && recentTap ? 256 : 0) +
                System.Math.Max(0, i - start + 1) * 0x375, player.Motion.XRaw);
            if (i == 0)
            {
                Assert.Equal(new X2PlayerAnimationState(80, 0, 0, 0xA4D1), player.Animation);
                Assert.Equal(0, player.Motion.VelocityY);
            }
            if (i == start) Assert.Equal(2, player.Wall.Probe81);
        }
        Assert.Equal(0xFFUL, slots);
    }
}
