using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Objects;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed partial class FrostActorWalk
    {
        private readonly Dictionary<ushort, (int Base, byte[] Record)> programs = ResumePalettes(game, savedEffects);
        private byte[]? deck;
        public int ProgramVisits { get; private set; }
        public int PlatformVisits { get; private set; }
        public int EnvironmentClocks { get; private set; }

        // $00:CB54 restores gameplay effects over the pause menu before
        // any of their scripts run. Each palette row occupies three bytes.
        private static Dictionary<ushort, (int, byte[])> ResumePalettes(BaseEngine game, ReadOnlyMemory<byte> saved)
        {
            var result = new Dictionary<ushort, (int, byte[])>();
            foreach (var cycle in game.Entities.OfType<PaletteAnimation>())
            {
                ushort page = cycle.CameraEventSlotAddress;
                if (!cycle.Alive || cycle.UseControllerSlot || page is < 0x1818 or >= 0x1D18) continue;
                byte[] row = saved.Slice(page - 0x1818, 32).ToArray();
                Assert.Equal(cycle.Remaining, row[19]);
                int cursor = BinaryPrimitives.ReadUInt16LittleEndian(row.AsSpan(20));
                result.Add(page, (cursor - 3 * cycle.AnimationFrame, row));
            }
            return result;
        }

        private SweepInput ProjectEnvironment(SweepInput sweep, Dictionary<ushort, Slot> after, byte health)
        {
            Assert.NotNull(sweep.Environment);
            var calls = new List<EnvironmentCall>();
            var player = after[0x09D8].Motion;
            foreach (var (page, slot) in after.OrderBy(entry => entry.Key))
            {
                if (slot.Owner is X3GravityWellPlatform && !game.Freezing)
                {
                    // Collision uses the provisional player position.
                    // Terrain pushes X out later, before the palette pass.
                    var pairs = sweep.Collisions!.Pairs;
                    int pair = Array.FindIndex(pairs, visit => visit.Before.Page == page);
                    var target = pairs[pair].Before.Second;
                    int window = Array.FindIndex(sweep.Visibility!.Checks, check => check.Entry.Page == page);
                    int tick = Array.FindIndex(sweep.Display!.Ticks, call => call.Before.Page == page);
                    var start = deck ?? initial[page..(page + 64)];
                    var end = start.ToArray();
                    var script = scripts[page];
                    end[14] = slot.Visible ? (byte)0x81 : (byte)0;
                    end[15] = script.Flags;
                    end[19] = script.Timer;
                    BinaryPrimitives.WriteUInt16LittleEndian(end.AsSpan(20), script.Pointer);
                    end[23] = script.Pose;
                    deck = end;
                    var call = new EnvironmentCall(page, start, end, target.X, target.Y, health, tick, window, pair);
                    calls.Add(call);
                    EnvironmentClocks += PlatformWork(call, sweep);
                    ++PlatformVisits;
                }
                if (slot.Owner is PaletteAnimation cycle)
                {
                    var (origin, start) = programs[page];
                    var end = start.ToArray();
                    end[19] = checked((byte)cycle.Remaining);
                    BinaryPrimitives.WriteUInt16LittleEndian(end.AsSpan(20),
                        checked((ushort)(origin + 3 * cycle.AnimationFrame)));
                    programs[page] = (origin, end);
                    var call = new EnvironmentCall(page, start, end, (ushort)(player.X >> 8),
                        (ushort)(player.Y >> 8), health, null, null, null);
                    calls.Add(call);
                    EnvironmentClocks += PaletteWork(call, image);
                    ++ProgramVisits;
                }
            }

            var source = sweep.Environment;
            Assert.Equal(0, source.Skipped);
            Assert.Equal(source.Calls.Length, calls.Count);
            for (int i = 0; i < calls.Count; ++i)
            {
                var expected = source.Calls[i];
                Assert.Equal(expected.Before, calls[i].Before);
                Assert.Equal(expected.After, calls[i].After);
                Assert.Equal(expected, calls[i] with { Before = expected.Before, After = expected.After });
            }
            int[]? direct = held || game.Freezing
                ? calls.Select(call => call.Before.Length == 32 ? 0x02FE6C : 0x01CBA9).ToArray() : null;
            Assert.Equal(source.DirectEntries, direct);
            return sweep with { Environment = new(calls.ToArray(), 0, source.Other, direct) };
        }
    }
}
