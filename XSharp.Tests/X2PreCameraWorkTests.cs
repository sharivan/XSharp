using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2PreCameraWorkTests
{
    private readonly record struct Interval(long Start, int H, int V, bool Odd,
        long FirstCall, long AfterInput, long LateCall, long AfterTerrain, long Camera);

    [Fact]
    public void OrdinaryDashAndFallMatchAllMeasuredMainIntervalsUpToTheCamera()
    {
        // gap-graphics-workload-phases.csv. Supply the phase only at $CE75.
        // The other five PCs are assertions, including the two player calls.
        Run(X2PlayerDispatchWorkPlannerTests.WalkStart, 0x180, 0x100, 3, 0,
        [
            new(4640372500, 904, 243, false, 4640373096, 4640400006, 4640417490, 4640434500, 4640434580),
            new(4640738184, 1040, 249, true, 4640738780, 4640763460, 4640780944, 4640797994, 4640798074),
            new(4641093954, 806, 248, false, 4641094550, 4641108088, 4641125572, 4641142582, 4641142662),
            new(4641438040, 1164, 238, true, 4641438636, 4641458138, 4641475582, 4641492632, 4641492712),
            new(4641804686, 898, 245, false, 4641805282, 4641818222, 4641835666, 4641852716, 4641852796),
            new(4642157902, 842, 242, true, 4642158498, 4642179416, 4642196900, 4642213950, 4642214030),
            new(4642507220, 976, 236, false, 4642507816, 4642520756, 4642538240, 4642555250, 4642555330)
        ]);
        Run(X2PlayerDispatchWorkPlannerTests.AirStart, 0x100, 0x100, 99, 8,
        [
            new(4766187080, 828, 259, false, 4766187676, 4766201872, 4766219316, 4766243920, 4766244000),
            new(4766517232, 892, 239, true, 4766517828, 4766532024, 4766549468, 4766574072, 4766574152),
            new(4766879796, 636, 243, false, 4766880392, 4766894548, 4766912032, 4766936636, 4766936716),
            new(4767227912, 932, 236, true, 4767228508, 4767243386, 4767260870, 4767285474, 4767285554),
            new(4767942656, 944, 236, true, 4767943252, 4767957448, 4767974892, 4767999496, 4767999616),
            new(4768308218, 958, 242, false, 4768308814, 4768323010, 4768340454, 4768365058, 4768365178)
        ]);
    }

    private static void Run(X2PlayerDispatchState player, ushort held, ushort previous,
        byte logicCounter, byte floorState, Interval[] intervals)
    {
        var readTile = X2LatePlayerWorkPlannerTests.WireStage();
        // The initial four active small slots and slot seven stay occupied.
        // All newly allocated effects outlive these short measured sequences.
        ulong slots = 0x8F;
        foreach (var sample in intervals)
        {
            var clock = new SnesNtscCpuClock(sample.Start, sample.H, sample.V, sample.Odd);
            clock.AdvanceCpuWork(X2MainActorWorkPlanner.NormalEntryMasterCycles);
            Assert.Equal(sample.FirstCall, clock.MasterCycles);

            var before = player.Motion;
            var input = new X2PlayerDispatchInput(held, (ushort) (held & ~previous), logicCounter++, slots);
            var control = X2PlayerDispatchWorkPlanner.MeasureNormal(player, input, readTile);
            clock.AdvanceCpuWork(control.IntrinsicMasterCycles);
            Assert.Equal(sample.AfterInput, clock.MasterCycles);
            previous = held;
            player = control.Player;
            slots = control.SmallSlots;

            ushort x = (ushort) (player.Motion.XRaw >> 8), y = (ushort) (player.Motion.YRaw >> 8);
            clock.AdvanceCpuWork(X2MainActorWorkPlanner.BetweenPlayerCalls(
                pool1318: [X2MainActorWorkPlanner.IdleWeatherLink(true, 0x19, 0)],
                pool0D18: [X2MainActorWorkPlanner.DormantObject2B(x)]));
            Assert.Equal(sample.LateCall, clock.MasterCycles);

            var terrain = X2LatePlayerWorkPlanner.Measure((ushort) (before.XRaw >> 8), (ushort) (before.YRaw >> 8),
                x, y, player.Motion.VelocityY, player.Flags11, floorState, 0, player.Descriptor20, readTile);
            clock.AdvanceCpuWork(terrain.IntrinsicMasterCycles);
            Assert.Equal(sample.AfterTerrain, clock.MasterCycles);
            Assert.Equal((x, y), (terrain.X, terrain.Y));
            Assert.Equal((byte?) player.Contacts2B, terrain.Contacts2B);
            player = player with { Contacts2B = terrain.Contacts2B ?? player.Contacts2B };

            clock.AdvanceCpuWork(X2MainActorWorkPlanner.AfterLatePlayerMasterCycles);
            Assert.Equal(sample.Camera, clock.MasterCycles);
        }
    }
}
