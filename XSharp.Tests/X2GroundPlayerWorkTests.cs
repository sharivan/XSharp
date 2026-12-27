using System.Buffers.Binary;
using System.Security.Cryptography;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2GroundPlayerWorkTests
{
    private static X2PlayerDispatchState Standing => new(
        new(1386938, 110455, 0, 0, 376, -1408, 0),
        new(0, 0, 0, 0, 11, 6, 3, 0, 1),
        new(4, 0, 0, 0xA4D1), 0, 0, 2, 0xA153, 0x62, 4, 0x3B, Wall: new(0, 0, -512), Ladder: new(0xF8));

    private static byte Dry(ushort x, ushort y) => 0;

    [Fact]
    public void IdleAnimationCanReachAnEmptyTransferListBeforeWalking()
    {
        var player = Standing;
        for (int i = 1; i <= 65; i++)
        {
            var work = X2PlayerDispatchWorkPlanner.MeasureNormal(player, new(0, 0, 0, 0), Dry);
            // Per-instruction sums for the ordinary countdown, a two-part
            // upload, and the zero-length descriptor at the blink.
            int expected = i switch { 4 or 16 or 20 => 15272, 8 => 13170, _ => 11660 };
            Assert.Equal(expected, work.IntrinsicMasterCycles);
            Assert.Equal(i is 4 or 16 or 20 ? 1024 : 0, work.Transfers.Sum(t => (int) t.ByteCount));
            player = work.Player;
        }
        Assert.Equal(new X2PlayerAnimationState(3, 0, 0, 0xA4DD), player.Animation);
        Assert.Equal(Standing.Motion, player.Motion);

        // $970C changes the dispatch without moving. Four one-pixel
        // steps follow, then $97A6 switches to walk without advancing
        // motion or the script on that pass.
        int[] clocks = [17658, 17250, 12180, 12180, 12180, 11340, 18372, 16772];
        int[] moved = [0, 256, 512, 768, 1024, 1024, 1400, 1776];
        int[] sizes = [0, 992, 0, 0, 0, 0, 768, 896];
        for (int i = 0; i < clocks.Length; i++)
        {
            var work = X2PlayerDispatchWorkPlanner.MeasureNormal(player,
                new(0x100, (ushort) (i == 0 ? 0x100 : 0), 0, 0), Dry);
            player = work.Player;
            Assert.Equal(clocks[i], work.IntrinsicMasterCycles);
            Assert.Equal(Standing.Motion.XRaw + moved[i], player.Motion.XRaw);
            Assert.Equal(sizes[i], work.Transfers.Sum(t => (int) t.ByteCount));
        }
        Assert.Equal(new X2PlayerDispatchTimers(2, 13, 2, 5, 11, 6, 0, 0, 1), player.Timers);
        Assert.Equal(new X2PlayerAnimationState(2, 1, 4, 0xA4FA), player.Animation);
        Assert.Equal(4, player.Mode);
        Assert.Equal(2, player.Substate);
        var dash = X2PlayerDispatchWorkPlanner.MeasureNormal(player, new(0x180, 0x80, 40, 0), Dry);
        Assert.Equal(0x14, dash.Player.Mode);
        Assert.Equal(1389599, dash.Player.Motion.XRaw);
        Assert.Equal(0, dash.DustSlot);
    }

    [Fact]
    public void ALeftStepUsesSignedVelocityAndNegativeTerrainOffsets()
    {
        var start = Standing with { Flags11 = 0x22 };
        var probes = new List<(ushort X, ushort Y)>();
        byte Probe(ushort x, ushort y)
        {
            probes.Add((x, y));
            return 0;
        }
        var press = X2PlayerDispatchWorkPlanner.MeasureNormal(start, new(0x200, 0x200, 0, 0), Probe);
        Assert.Equal(2, press.Player.Timers.TapDirection);
        Assert.Equal(2, press.Player.Mode);
        int x = start.Motion.XRaw >> 8, y = start.Motion.YRaw >> 8;
        Assert.Contains(((ushort) (x - 7), (ushort) (y - 10)), probes);
        var step = X2PlayerDispatchWorkPlanner.MeasureNormal(press.Player, new(0x200, 0, 0, 0), Dry);
        Assert.Equal(start.Motion.XRaw - 256, step.Player.Motion.XRaw);
        Assert.Equal(-256, step.Player.Motion.VelocityX);
    }

    [Fact]
    public void UnknownGroundTransitionsDoNotBorrowTheWalkCost()
    {
        static void Reject(X2PlayerDispatchState player, X2PlayerDispatchInput pad) =>
            Assert.Throws<NotSupportedException>(() => X2PlayerDispatchWorkPlanner.MeasureNormal(player, pad, Dry));

        Reject(Standing with { Contacts2B = 0 }, default);
        Reject(Standing with { Timers = Standing.Timers with { WalkGrace = 2 } }, new(0x100, 0x100, 0, 0));
        Reject(Standing with { Timers = Standing.Timers with { Tap = 2 } }, new(0x100, 0x100, 0, 0));
        Reject(Standing, new(0x200, 0x200, 0, 0));
        Reject(X2PlayerDispatchWorkPlannerTests.WalkStart, default);
        Assert.Throws<NotSupportedException>(() =>
            X2PlayerDispatchWorkPlanner.MeasureNormal(Standing, new(0x100, 0x100, 0, 0), (x, y) => 0x33));
    }

    [SceneFact]
    public void InitialGroundSequenceCarriesNativePlayerStateWithoutIntermediateImports()
    {
        using var stream = File.OpenRead(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_GAP_SCENE")!);
        Assert.Equal("3DFE1ABA99C90586329A32C0422C949CD2B7FD7D45F0442892B4042B6F0936A8",
            Convert.ToHexString(SHA256.HashData(stream)));
        stream.Position = 0;
        byte[] memory = new byte[X2SceneMemory.BytesPerFrame];
        stream.ReadExactly(memory);
        var running = X2NormalGameplayClock.FromInitialState(new(), new(), new(), memory, [0x40, 0x80, 0x20, 8, 4, 1]);
        var player = running.Player;
        Assert.Equal(Standing, player);
        ushort held = running.Held;
        byte logic = running.LogicCounter;
        var tile = X2LatePlayerWorkPlannerTests.WireStage();
        const int p = X2SceneMemory.PlayerAddress;
        ushort Word(int address) => BinaryPrimitives.ReadUInt16LittleEndian(memory.AsSpan(address));
        for (int i = 0; i < 73; i++)
        {
            ushort pad = (ushort) (i < 65 ? 0 : 0x100);
            logic = unchecked((byte) (logic + 1));
            var control = X2PlayerDispatchWorkPlanner.MeasureNormal(player, new(pad, (ushort) (pad & ~held), logic, 0), tile);
            player = control.Player;
            held = pad;
            stream.ReadExactly(memory);
            Assert.Equal(logic, memory[0x9CC]);
            Assert.Equal(Word(p + 0x36), pad);
            Assert.Equal(memory[p + 4] | Word(p + 5) << 8, player.Motion.XRaw);
            Assert.Equal(memory[p + 7] | Word(p + 8) << 8, player.Motion.YRaw);
            Assert.Equal(unchecked((short) Word(p + 26)), player.Motion.VelocityX);
            Assert.Equal((memory[p + 2], memory[p + 3]), (player.Mode, player.Substate));
            Assert.Equal(new X2PlayerDispatchTimers(memory[p + 0x7F], memory[p + 0x80], memory[p + 0x54],
                memory[p + 0x51], memory[p + 0x52], memory[p + 0x75], memory[p + 0x4E], memory[p + 0x4F],
                memory[p + 0x53]), player.Timers);
            Assert.Equal(new X2PlayerAnimationState(memory[p + 19], memory[p + 15], memory[p + 23], Word(p + 20)),
                player.Animation);
            Assert.Equal(new X2PlayerLadderState(memory[p + 0x86], memory[p + 0x64],
                (memory[0x1FD0] & 0x0A) == 0x0A), player.Ladder);
            Assert.Equal(memory[p + 0xA4], player.CachedFrame);
            Assert.Equal(memory[0xA4] / 8, control.Transfers.Count);
            for (int j = 0; j < control.Transfers.Count; j++)
                Assert.Equal(Word(0x503 + 8 * j), control.Transfers[j].ByteCount);
        }
    }

    private sealed class SceneFactAttribute : FactAttribute
    {
        public SceneFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_GAP_SCENE")))
                Skip = "Set XSHARP_TEST_X2_GAP_SCENE to compare the initial ground sequence.";
        }
    }
}
