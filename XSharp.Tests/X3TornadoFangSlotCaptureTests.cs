using System.Buffers.Binary;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // Isolated controller replay. Seed the launch pose and previous camera.
    // Receiver writes and the held player's requested pose remain inputs.
    [BizHawkCaptureTheory("XSHARP_TEST_X3_CAPTURES")]
    [InlineData("Tornado Fang")]
    public void TornadoFangSlotMatchesEveryCapturedOrdinaryAndChargedRecord(string movie)
    {
        string root = Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CAPTURES")!;
        using var file = File.OpenRead(Path.Combine(root, movie, "scene-memory.bin"));
        Span<byte> memory = stackalloc byte[8192];
        var retired = new SortedDictionary<int, X3TornadoFangControl.State>();
        int ordinaryCount = 0, heldCount = 0;
        foreach (var launch in DrillLaunches())
        {
            var drill = new X3TornadoFangControl();
            var pos = new Vector(FixedSingle.FromSubpixels(launch[8]), FixedSingle.FromSubpixels(launch[9]));
            drill.Begin(pos, launch[3] != 0, launch[10] != 0, launch[10] == 129);
            file.Position = (launch[0] - 1) * memory.Length;
            file.ReadExactly(memory);
            var slot = memory.Slice(0x10D8 + launch[1] * 64, 64);
            for (int frame = launch[0]; ; frame++)
            {
                int left = Word(memory, 0x1E5D), top = Word(memory, 0x1E60);
                byte previousClock = memory[0x09CC];
                file.ReadExactly(memory);
                if (slot[0] == 0)
                {
                    Assert.False(drill.Alive);
                    if (launch[1] == 0) retired.Add(frame, drill.Snapshot);
                    break;
                }
                Assert.Equal(0x0E, slot[10]);
                Assert.NotEqual(previousClock, memory[0x09CC]);
                if (frame > launch[0]) drill.Step(left, top);
                if (slot[1] is 6 or 8) drill.DrillContact(receiverDestroyed: slot[1] == 6);
                var s = drill.Snapshot;
                CheckSlot(frame, slot, s.X, s.Y, s.Vx, s.NativeVy, s.Image, s.Animation, s.Remaining);
                Assert.Equal(slot[1] != 10, s.Alive);
                Assert.Equal(slot[14] != 0, drill.Visible);
                Assert.Equal(slot[2], s.Phase);
                Assert.Equal(slot[3], s.MotionRow);
                Assert.Equal(slot[0x3B], s.MotionTimer);
                Assert.Equal(slot[0x37], s.Timer);
                Assert.Equal(slot[0x3A], s.Admission);
                Assert.Equal(slot[0x27], s.Contacts);
                Assert.Equal(slot[0x30], s.Disabled);
                ordinaryCount++;
            }
        }
        Assert.Equal(1152, ordinaryCount);

        var path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "X3", "charged-drill.csv");
        var rows = File.ReadLines(path).Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray());
        foreach (var hold in rows.GroupBy(row => row[0]))
        {
            var prior = retired.Last(pair => pair.Key < hold.Key).Value;
            var fraction = new Vector(FixedSingle.FromSubpixels(prior.X & 255), FixedSingle.FromSubpixels(prior.Y & 255));
            var velocity = new Vector(FixedSingle.FromSubpixels(prior.Vx), FixedSingle.FromSubpixels(-prior.NativeVy));
            var held = new X3ChargedTornadoFangControl();
            int energy = hold.First()[10];
            file.Position = hold.Key * memory.Length;
            foreach (var row in hold)
            {
                file.ReadExactly(memory);
                var slot = memory.Slice(0x10D8, 64);
                Assert.Equal(0x17, slot[10]);
                bool right = row[4] != 0;
                Assert.True(X3ChargedTornadoFangControl.TryAttachment(
                    (row[11], row[12]), (byte)row[3], right, out var gun, out byte pose));
                gun += fraction;
                if (row[1] == hold.Key) held.Begin(gun, right, pose, velocity, prior.Animation, prior.Remaining);
                held.Step(gun, right, pose, row[2] != 0 && energy > 0, row[3] == 41);
                energy = System.Math.Max(0, energy - held.EnergyDebit);
                var s = held.Snapshot;
                CheckSlot(row[1], slot, s.X, s.Y, s.Vx, s.NativeVy, s.Image, s.Animation, s.Remaining);
                Assert.Equal(slot[1] == 2, s.Attached);
                Assert.Equal(slot[0x37], s.Age);
                Assert.Equal(slot[0x3A], s.GraphicsClock);
                Assert.Equal(slot[0x3B], s.ContactClock);
                Assert.Equal(Word(slot, 0x20), held.HitboxAddress);
                Assert.Equal(row[10], energy);
                heldCount++;
            }
        }
        Assert.Equal(484, heldCount);

        static ushort Word(ReadOnlySpan<byte> bytes, int index) => BinaryPrimitives.ReadUInt16LittleEndian(bytes[index..]);

        static void CheckSlot(int frame, ReadOnlySpan<byte> slot, params int[] actual)
        {
            int[] expected = [slot[4] + 256 * Word(slot, 5), slot[7] + 256 * Word(slot, 8),
                (short)Word(slot, 0x1A), (short)Word(slot, 0x1C), slot[0x17] & 127, Word(slot, 0x14), slot[0x13]];
            Assert.True(actual.SequenceEqual(expected),
                $"Drill at {frame}: expected {string.Join(',', expected)}, got {string.Join(',', actual)}");
        }
    }

    [Fact]
    public void TornadoFangSlotRetainsInactiveRegistersInNamedSnapshotsUntilDetachment()
    {
        var drill = new X3ChargedTornadoFangControl();
        drill.Begin((128, 96), false, 12, (-9, 2), 0x8D60, 1);
        drill.Step((128, 96), false, 12, true);
        using var bytes = new MemoryStream();
        using var serializer = new BinarySerializer(bytes);
        serializer.WriteSnapshotHeader();
        serializer.WriteObject(drill);
        bytes.Position = 0;
        Assert.True(serializer.ReadSnapshotHeader());
        var restored = Assert.IsType<X3ChargedTornadoFangControl>(serializer.ReadObject());
        Assert.Equal(drill.Snapshot, restored.Snapshot);
        restored.Detach();
        Assert.Equal(new Vector(-3, -3), restored.Velocity);
        Assert.Equal(0x8DE6, restored.Snapshot.Animation);
        Assert.Equal(2, restored.Snapshot.Remaining);
        restored.Step(default, false, 0, false);
        Assert.Equal(new Vector(125, 93.25), restored.Origin);
    }
}
