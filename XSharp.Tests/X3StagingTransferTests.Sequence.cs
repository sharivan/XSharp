using System.Buffers.Binary;

using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3StagingTransferTests
{
    // Discard both scheduler descriptors, the transfer and decoder
    // variables, and the two stacks. Only the marker starts the group.
    private static byte[] WithoutLoader(byte[] source)
    {
        var ram = source.ToArray();
        ram.AsSpan(0x40, 16).Clear();
        ram.AsSpan(0x90, 16).Clear();
        ram.AsSpan(0xEE, 4).Clear();
        ram.AsSpan(0xF5, 11).Clear();
        ram.AsSpan(0x140, 64).Clear();
        ram.AsSpan(0x280, 64).Clear();
        ram[0x1F18] = 0;
        return ram;
    }

    [Fact]
    public void ARejectedPostDoesNotConsumeAnyOfTheNewGroup()
    {
        var (initial, image) = Setup();
        var ram = WithoutLoader(initial);
        var sequence = new X3TaskReturnClock.StagingSequence(new(image), 0, 0);
        ram[0x9D3] = 2;
        Assert.Throws<NotSupportedException>(() => sequence.Advance(0, ram, [], default));
        Assert.Null(sequence.NextPlayerAt);
        Assert.Equal((4, -1, 0, 0), (sequence.Cursor, sequence.Request, sequence.Produced, sequence.Remaining));
        ram[0x9D3] = 0;
        var first = sequence.Advance(0, ram, [], default);
        Assert.NotNull(first.GrantedAt);
        Assert.Equal((4, 7, 96, 0), (sequence.Cursor, sequence.Request, sequence.Produced, sequence.Remaining));
        Assert.Throws<ArgumentException>(() => sequence.Advance(0, ram, [], default));
        Assert.Throws<ArgumentException>(() => sequence.Advance(first.NextPlayerAt + 357368, ram, [], default));
        for (int i = 0; i < 3; i++)
        {
            var visit = sequence.Advance(sequence.NextPlayerAt!.Value + 60000, ram, [], default);
            Assert.Equal((i + 1) * 32, visit.Transfer!.Consumed);
            Assert.Equal(8, visit.Transfer.Queue.Length);
        }
        Assert.False(sequence.Released);
        var release = sequence.Advance(sequence.NextPlayerAt!.Value + 60000, ram, [], default);
        Assert.Equal(X3StagingBoundary.Released, release.Transfer!.Boundary);
        Assert.True(sequence.Released);
        Assert.Throws<InvalidOperationException>(() =>
            sequence.Advance(release.NextPlayerAt + 60000, ram, [], default));
    }

    [Fact]
    public void RetryAfterPartialWorkKeepsTheSameDecoderPosition()
    {
        var (initial, image) = Setup();
        var ram = WithoutLoader(initial);
        // Literal groups, long enough to force a suspension before retirement.
        image[0x37732 + 5 * 7 + 4] = 8;
        var sequence = new X3TaskReturnClock.StagingSequence(new(image), 0, 0);
        var first = sequence.Advance(0, ram, [], default);
        int remaining = sequence.Remaining;
        Assert.InRange(remaining, 1, 2143);
        long next = first.NextPlayerAt + 60000;
        ram[0x9D3] = 2;
        Assert.Throws<NotSupportedException>(() => sequence.Advance(next, ram, [], default));
        Assert.Equal(remaining, sequence.Remaining);
        Assert.Equal(first.NextPlayerAt, sequence.NextPlayerAt);
        ram[0x9D3] = 0;
        var retry = sequence.Advance(next, ram, [], default);
        var control = new X3TaskReturnClock.StagingSequence(new(image), 0, 0);
        control.Advance(0, ram, [], default);
        var ordinary = control.Advance(next, ram, [], default);
        Assert.Equal((ordinary.Interrupt, ordinary.NextPlayerAt, control.Remaining),
            (retry.Interrupt, retry.NextPlayerAt, sequence.Remaining));
    }

    // $9987 on the following pass from native_x3_catfish_cpu.replay.
    // Only visits with a worker grant need these additional assertions.
    private static long[] WorkerReturns(string key) => key switch
    {
        "HC" =>
        [
            4_909_110_324L, 4_909_457_266L, 4_909_816_394L, 4_910_186_248L,
            4_910_543_798L, 4_910_886_926L, 4_911_257_110L, 4_913_042_348L,
            4_913_395_876L, 4_913_744_924L, 4_914_478_026L, 4_914_824_278L,
            4_915_180_878L, 4_915_532_870L,
        ],
        "NC" =>
        [
            4_667_175_036L, 4_667_526_124L, 4_667_890_468L, 4_668_235_514L,
            4_668_605_398L, 4_668_963_752L, 4_669_321_930L, 4_669_665_558L,
            4_670_022_880L, 4_670_397_524L, 4_670_737_138L, 4_672_177_328L,
            4_672_524_730L, 4_672_890_834L, 4_673_610_612L, 4_673_953_130L,
            4_674_321_838L, 4_734_006_238L, 4_734_347_192L,
        ],
        "AC" =>
        [
            5_160_699_880L, 5_161_043_316L, 5_161_772_218L, 5_162_121_236L,
            5_162_474_560L, 5_162_829_072L, 5_163_562_010L, 5_163_904_744L,
            5_164_258_496L,
        ],
        _ => throw new InvalidDataException("Unknown worker group.")
    };

    [PrivateTransferFact(grants: true)]
    public void FourRequestsCarryAllLoaderAndWorkerContinuationsFromTheFirstScan()
    {
        var image = ReadImage();
        var grants = ReadVisits(Grants, "EA6750683BE2C51A680E3E55749BFBA91E51040F8E21C4F1CAA9141FA1D4F7D8");
        int requests = 0, count = 0, suspensions = 0, retired = 0, transferred = 0;
        foreach (var group in grants.Concat(TransferVisits()).GroupBy(row => row.Key))
        {
            var (scene, movie) = ReadRecording(group.Key);
            var returns = new Queue<long>(WorkerReturns(group.Key));
            var rows = group.OrderBy(row => row.Sample).ToArray();
            X3TaskReturnClock.StagingSequence? sequence = null;
            for (int i = 0; i < rows.Length; i++)
            {
                var row = rows[i];
                if (sequence is null || sequence.Released)
                {
                    requests++;
                    Assert.Equal(1, row.Memory[0x40]);
                    sequence = new(new(image), row.Memory[0x1FAE], row.Memory[0x1F18]);
                }
                else
                    Assert.Equal(rows[i - 1].Sample + 1, row.Sample);

                var markers = X3EventClockTests.Catfish;
                Assert.Equal(markers.Length, row.Links.Length);
                var live = markers.Select((entry, n) => entry with { Linked = row.Links[n] != 0 }).ToArray();
                ushort joy = (ushort)X2OpeningCapture.Joy(movie[row.Sample]);
                var result = sequence.Advance(row.Camera, WithoutLoader(row.Memory), live, new(joy), portReady: true);
                Assert.Equal((row.Device, row.Pages, row.Reads),
                    (result.Command.Work.DeviceCycles, result.Command.PageReads, result.Command.CommandReads));
                Assert.Equal((row.Yield, row.Clear, row.Grant, row.Grant.HasValue ? returns.Dequeue() : row.Next),
                    (result.YieldAt, result.ClearedAt, result.GrantedAt, result.NextPlayerAt));

                int at = row.Sample * 8192;
                int Word(int offset) => BinaryPrimitives.ReadUInt16LittleEndian(scene.AsSpan(at + offset));
                Assert.Equal((scene[at + 0x40] == 0, (int)scene[at + 0x98], Word(0xF9)),
                    (sequence.Released, sequence.Request, sequence.Produced));
                Assert.Equal(Word(Word(0x44) == 0x174 ? 0x178 : 0x17B), sequence.Cursor);
                if (result.Transfer is { } transfer)
                {
                    int start = row.Memory[0xA4], end = scene[at + 0xA4];
                    Assert.Equal(scene.AsSpan(at + 0x500 + start, end - start).ToArray(), transfer.Queue.ToArray());
                    transferred++;
                }
                else if (sequence.Remaining != 0)
                {
                    // The decoder continues to BIT after RTI. The saved
                    // remaining count at the next scan includes that work.
                    Assert.Equal(3, scene[at + 0x90]);
                    Assert.Equal(sequence.Remaining, BinaryPrimitives.ReadUInt16LittleEndian(
                        rows[i + 1].Memory.AsSpan(0xFB)));
                    suspensions++;
                }
                else
                {
                    Assert.Equal(0, scene[at + 0x90]);
                    retired++;
                }
                at += 8192;
                Assert.Equal((scene[at + 0x9CB], scene[at + 0x9CF]), (result.TaskCounter, result.Handler.VideoCounter));
                Assert.Equal(new X3Pad((ushort)Word(0xA8), (ushort)Word(0xAA), (ushort)Word(0xAC)), result.Handler.First);
                Assert.Equal(new X3Pad((ushort)Word(0xAE), (ushort)Word(0xB0), (ushort)Word(0xB2)), result.Handler.Second);
                count++;
            }
            Assert.True(sequence!.Released);
            Assert.Empty(returns);
        }
        Assert.Equal((4, 61, 32, 10, 19), (requests, count, suspensions, retired, transferred));
    }
}
