using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Parity;
using XSharp.Gameplay;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed partial class FrostActorWalk
    {
        private readonly Dictionary<ushort, byte[]> groundRows = new();
        public int DustVisits { get; private set; }
        public int SparkVisits { get; private set; }
        public int DustClocks { get; private set; }
        public int SparkClocks { get; private set; }

        // Preserve the fields used by $01:FE20 and $01:F5BC. The integer
        // position of a newly allocated spark is stale until the owner
        // sample. Both services preserve the pool's fractional coordinates.
        private static void GroundPosition(byte[] row, X3ActorMotion motion, bool dust, bool newSpark = false)
        {
            row[4] = (byte)motion.X;
            row[7] = (byte)motion.Y;
            if (!newSpark)
            {
                BinaryPrimitives.WriteUInt16LittleEndian(row.AsSpan(5), (ushort)(motion.X >> 8));
                BinaryPrimitives.WriteUInt16LittleEndian(row.AsSpan(8), (ushort)(motion.Y >> 8));
            }
            if (!dust) return;
            BinaryPrimitives.WriteInt16LittleEndian(row.AsSpan(26), motion.Vx);
            BinaryPrimitives.WriteInt16LittleEndian(row.AsSpan(28), motion.Vy);
        }

        private static void CheckGroundFields(byte[] expected, byte[] actual, bool dust)
        {
            Assert.Equal(expected[..2], actual[..2]);
            bool fresh = actual[0] == 1 && actual[1] == 0;
            Assert.Equal((expected[4], expected[7]), (actual[4], actual[7]));
            if (dust || !fresh) Assert.Equal(expected[4..10], actual[4..10]);
            Assert.Equal(expected[10..12], actual[10..12]);
            Assert.Equal(expected[14..16], actual[14..16]);
            Assert.Equal(expected[17], actual[17]);
            if (fresh) return;
            Assert.Equal(expected[18..24], actual[18..24]);
            if (dust) Assert.Equal(expected[26..32], actual[26..32]);
        }

        private SweepInput ProjectGroundEffects(SweepInput sweep, Dictionary<ushort, Slot> before,
            Dictionary<ushort, Slot> after)
        {
            var dustCalls = new List<DustCall>();
            var sparkCalls = new List<SparkCall>();
            var player = after[0x09D8].Motion;
            byte action = held ? (byte)0x18 : game.Player.ArmorAirDashAction ?? FrostDisplayState.Movement(game.Player.State);
            for (ushort page = 0x1818; page < 0x1D18; page += 32)
            {
                bool had = before.TryGetValue(page, out var old);
                bool has = after.TryGetValue(page, out var current);
                var slot = had ? old : current;
                if (slot.Owner is not (X3DashDust or X3GroundDashSpark)) continue;
                bool dust = slot.Owner is X3DashDust;
                // Held recovery visits the priority spark but suspends
                // ordinary dust from pickup through the last frozen pass.
                if (dust && game.Freezing) continue;

                byte[] row;
                if (had)
                {
                    row = groundRows[page];
                    GroundPosition(row, old.Motion, dust);
                }
                else
                {
                    row = new byte[32];
                    row[0] = 1;
                    row[10] = slot.Family;
                    row[11] = slot.Owner is X3GroundDashSpark spark ? spark.Subtype : (byte)0;
                    int direction = ((Sprite)slot.Owner).Direction == Direction.RIGHT ? 0x60 : 0x20;
                    row[17] = (byte)(direction | (dust ? 2 : 0));
                    GroundPosition(row, current.Motion, dust, !dust);
                }

                byte[] end = (byte[])row.Clone();
                int? tick = null, move = null, window = null;
                if (has)
                {
                    GroundPosition(end, current.Motion, dust);
                    end[0] = (byte)(dust ? 1 : 0x81);
                    end[1] = 1;
                    end[14] = (byte)(current.Visible ? 0x81 : 0);
                    end[17] = (byte)((row[17] & 0x70) | (dust ? 4 : 2));
                    end[18] = (byte)(dust ? 0 : 2);
                    var script = scripts[page];
                    end[15] = script.Flags;
                    end[19] = script.Timer;
                    BinaryPrimitives.WriteUInt16LittleEndian(end.AsSpan(20), script.Pointer);
                    end[22] = slot.Owner is X3GroundDashSpark effect ? effect.Sheet : (byte)0x17;
                    end[23] = script.Pose;
                    if (dust) end[30] = 16;
                    if (had || slot.Owner is X3GroundDashSpark { SubmitOnSpawn: true })
                    {
                        tick = Array.FindIndex(sweep.Display!.Ticks, c => c.Before.Page == page);
                        window = Array.FindIndex(sweep.Visibility!.Checks, c => c.Entry.Page == page);
                        if (dust) move = Array.FindIndex(sweep.Motion!.Moves, c => c.Entry.Page == page);
                    }
                    var next = (byte[])end.Clone();
                    next[14] &= 0x7F;
                    groundRows[page] = next;
                }
                else
                {
                    end[0] = end[1] = end[14] = end[15] = 0;
                    Assert.True(groundRows.Remove(page));
                }

                if (dust)
                {
                    var cost = new X3DashDustClock(page, row[1], row[11], row[15]);
                    DustClocks += cost.Work(out byte routine);
                    Assert.Equal(end[1], routine);
                    var call = new DustCall(page, row, end, tick, move, window);
                    var expected = sweep.Dust!.Calls[dustCalls.Count];
                    CheckGroundFields(expected.Before, row, dust);
                    CheckGroundFields(expected.After, end, dust);
                    Assert.Equal(expected with { Before = row, After = end }, call);
                    dustCalls.Add(call);
                }
                else
                {
                    var cost = new X3MovementSparkClock(page, row[1], row[11], row[15]).Advance(action);
                    SparkClocks += cost.CpuMasterCycles;
                    Assert.Equal(has, cost.Alive);
                    var call = new SparkCall(page, row, end, action, (ushort)(player.X >> 8), (ushort)(player.Y >> 8),
                        tick, window);
                    var expected = sweep.Sparks!.Calls[sparkCalls.Count];
                    CheckGroundFields(expected.Before, row, dust);
                    CheckGroundFields(expected.After, end, dust);
                    Assert.Equal(expected with { Before = row, After = end }, call);
                    sparkCalls.Add(call);
                }
            }

            Assert.Equal(sweep.Dust?.Calls.Length ?? 0, dustCalls.Count);
            Assert.Equal(sweep.Sparks?.Calls.Length ?? 0, sparkCalls.Count);
            DustVisits += dustCalls.Count;
            SparkVisits += sparkCalls.Count;
            return sweep with
            {
                Dust = dustCalls.Count == 0 ? null : new(dustCalls.ToArray(), 0, sweep.Dust!.Other),
                Sparks = sparkCalls.Count == 0 ? null : new(sparkCalls.ToArray(), 0, sweep.Sparks!.Other)
            };
        }
    }
}
