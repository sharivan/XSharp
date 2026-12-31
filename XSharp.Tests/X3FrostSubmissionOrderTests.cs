using System.Buffers.Binary;
using System.Text.Json;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3FrostSubmissionOrderTests
{
    private sealed class FrostOrderFact : FactAttribute
    {
        public FrostOrderFact()
        {
            if (!File.Exists(MoviePath) || !File.Exists(ClockPath) || !File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_MOVIES, XSHARP_TEST_X3_CLOCK and XSHARP_TEST_ROM_X3 for the private replay and CPU export.";
        }
    }

    private static string MoviePath => Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES") ?? "", "Frost Shield.bk2");
    private static string ClockPath => Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CLOCK") ?? "", "Frost Shield", "continuous.jsonl");
    private sealed record TaskLists(int Sample, byte[] Memory);

    // $03:8EB3, then the fixed armor and player, then $03:8EF9.
    // The armor layers are part of XSharp's player sprite in this check.
    private static IEnumerable<ushort> Submissions(byte[] memory)
    {
        for (int group = 0; group < 6; group++)
        {
            if (group == 3 && memory[0x9E6] != 0) yield return 0x09D8;
            for (int n = 0; n < memory[0xE8 + group]; n++)
                yield return BinaryPrimitives.ReadUInt16LittleEndian(memory.AsSpan(0x700 + group * 64 + n * 2));
        }
    }

    private readonly record struct Actor(ushort Slot, Sprite Sprite);

    // Trimmed XSharp animations store a sequence step rather than the
    // sheet's SNES image number. Only map the sequences used by this run.
    private static Cx4SpriteRecord Geometry(Sprite sprite)
    {
        int frame = sprite.CurrentAnimation?.CurrentFrame ?? 0;
        ReadOnlySpan<byte> explosion = [5, 6, 6, 5, 5, 5, 7, 7, 7, 8, 8, 8, 9, 9, 9, 10, 10, 10, 11, 11, 13, 13];
        ReadOnlySpan<byte> health = [7, 8, 8, 9, 9, 8, 8, 7];
        var (sheet, image) = sprite switch
        {
            Player player => (0, (int)player.X3Followers.Arms.Pose.Image!.Value),
            ChargingEffect particles => (0x6F, particles.NativeParticleImage),
            EarthCommanderSprite => (9, frame),
            Crablaster or CrablasterShot or CrablasterShellPiece => (0x20, frame),
            X3FrostShieldWeapon or X3FrostFragment => (0x10, frame),
            X3SmallExplosionEffect => (8, explosion[frame]),
            X3DashDust => (0x17, frame switch { 0 => 3, 4 => 4, 9 => 5, 14 => 6, 17 => 7, 20 => 31,
                _ => throw new InvalidDataException("Unexpected dash dust step.") }),
            X3GroundDashSpark spark => (0x60, spark.Image),
            BigHealthRecover { CurrentAnimation.Name: "BigHealthRecoverDropping" } => (0x12, 2),
            SmallHealthRecover { CurrentAnimation.Name: "SmallHealthRecoverDropping" } => (0x12, 6),
            SmallHealthRecover { CurrentAnimation.Name: "SmallHealthRecoverIdle" } => (0x12, health[frame]),
            _ => throw new InvalidDataException($"Unreviewed OBJ {sprite.GetType()}.")
        };
        bool right = sprite.Direction == Direction.RIGHT && sprite is not (Item or X3SmallExplosionEffect);
        int flags = (right ? 64 : 0) | (sprite.UpsideDown ? 128 : 0);
        return new((byte)sheet, (byte)image, (byte)flags, (ushort)sprite.Origin.Y.Floor());
    }

    private static IEnumerable<(ushort Slot, Cx4SpriteRecord Record)> Project(Actor[] actors)
    {
        foreach (var (slot, sprite) in actors)
        {
            if (sprite is Player player)
            {
                var armor = player.X3Followers;
                foreach (var part in new[] { armor.Body, armor.Legs, armor.Arms })
                {
                    if (part.Submitted)
                        yield return (part.Address, new(part.Sheet, part.Pose.Image!.Value,
                            (byte)(part.Pose.Attributes & 0xC0), (ushort)part.Pose.Y));
                }
            }
            yield return (slot, Geometry(sprite));
        }
    }

    private static int CheckDeviceWork(int sample, byte[] image, BaseEngine game, Actor[] actors, byte[] memory)
    {
        ushort camera = (ushort)game.Camera.Top.Floor();
        Assert.Equal(camera, BinaryPrimitives.ReadUInt16LittleEndian(memory.AsSpan(0x1E60)));
        // The export precedes both HUD calls. $03:9194 reserves 16
        // entries for life mode zero before the lists reach the CX4.
        Assert.Equal(0, memory[0xE4]);
        Assert.Equal(0, memory[0x1F22]);
        const int reserved = 16;
        var submitted = Project(actors).ToArray();
        var measured = new Cx4SpriteRecord[submitted.Length];
        for (int index = 0; index < submitted.Length; index++)
        {
            var (slot, actual) = submitted[index];
            measured[index] = new(memory[slot + 22], (byte)(memory[slot + 23] & 127), (byte)(memory[slot + 17] & 0xC0),
                BinaryPrimitives.ReadUInt16LittleEndian(memory.AsSpan(slot + 8)));
            Assert.True(measured[index] == actual, $"Sample {sample} / ${slot:X4}. Expected {measured[index]}, observed {actual}.");
        }
        var work = Cx4SpriteWork.Measure(image, camera, reserved, submitted.Select(item => item.Record).ToArray());
        Assert.Equal(Cx4SpriteWork.Measure(image, camera, reserved, measured), work);
        if (sample is 722 or 733)
        {
            Assert.Equal(sample == 722 ? 7948 : 8899, work.DeviceCycles);
            var queues = actors.Where(item => item.Sprite != game.Player)
                .ToDictionary(item => item.Slot, item => item.Sprite.ReleasedQueue!.Value);
            X3TaskClockCaptureTests.CheckFrostVideoTask(sample, image, camera, submitted, queues);
        }
        return submitted.Length;
    }

    private static IEnumerable<Actor> FrontToBack(BaseEngine game, Dictionary<Sprite, BaseEngine.MovieDraw> queues)
    {
        game.ObserveMovieDrawQueues(queues);
        var pools = game.Entities.OfType<SnesObjectPoolController>()
            .Where(p => p.BelongsToGame(OriginalGame.X3) && p.StartAddress is >= 0xB48 and < 0x1D18).ToArray();
        foreach (var (sprite, entry) in queues.OrderByDescending(pair => pair.Value.Order))
        {
            if (!sprite.Alive || !sprite.Visible || entry.Group != "actors") continue;
            if (sprite == game.Player)
            {
                Assert.Equal(0, entry.Layer);
                yield return new(0x09D8, sprite);
                continue;
            }
            foreach (var pool in pools)
            {
                if (!pool.Pool.TryGetOwnedSlot(sprite.Index, out var record)) continue;
                Assert.Equal(0, entry.Layer);
                yield return new(record.Address, sprite);
            }
        }
    }

    [FrostOrderFact]
    public void ManagedActorsMatchTheSixQueuesOnTheWayToTheFirstInterruption()
    {
        byte[] image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        var movie = Bk2MovieFile.Read(MoviePath);
        using var stage = new PackagedStage(true);
        stage.LoadMovie(MovieSceneTrace.RequireStartup(movie));
        var game = stage.Game;
        MovieSceneTrace.WaitForStand(game, 1200);
        game.Demo.StartPartialPlayback(movie);
        try
        {
            var queues = new Dictionary<Sprite, BaseEngine.MovieDraw>();
            int sample = 13, emitted = 0;
            foreach (string row in File.ReadLines(ClockPath))
            {
                var reference = JsonSerializer.Deserialize<TaskLists>(row)!;
                Assert.Equal(sample, reference.Sample);
                for (int steps = sample == 13 ? 13 : 1; steps > 0; steps--) game.AdvanceMovieLogic();
                Assert.Equal(sample, game.Demo.Position);
                ushort[] expected = Submissions(reference.Memory).ToArray();
                var actors = FrontToBack(game, queues).ToArray();
                ushort[] actual = actors.Select(actor => actor.Slot).ToArray();
                Assert.True(expected.SequenceEqual(actual),
                    $"Sample {sample}. Expected {string.Join(',', expected.Select(slot => slot.ToString("X4")))}. " +
                    $"Observed {string.Join(',', actual.Select(slot => slot.ToString("X4")))}.");
                emitted += CheckDeviceWork(sample, image, game, actors, reference.Memory);
                if (sample++ == 733) break;
            }
            Assert.Equal(734, sample);
            Assert.Equal(5220, emitted);
        }
        finally
        {
            game.Demo.StopPlayback();
        }
    }
}

public sealed partial class X3TaskClockCaptureTests
{
    // The clock still receives the measured pre-camera CPU task and
    // video phase. Replace the six lists and all CX4 geometry inputs
    // with independent gameplay observations before resuming.
    internal static void CheckFrostVideoTask(int sample, byte[] image, ushort camera,
        (ushort Slot, Cx4SpriteRecord Record)[] records, IReadOnlyDictionary<ushort, byte> selectors)
    {
        var input = Read("Frost Shield", "visits.jsonl").Single(row => row.Sample == sample);
        byte[] ram = (byte[])input.Memory.Clone();
        ram.AsSpan(0x700, 6 * 64).Clear();
        ram.AsSpan(0xE8, 6).Clear();
        ram[0xE4] = ram[0x9E6] = ram[0xAE8] = ram[0xB08] = ram[0xB28] = 0;
        BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(0x1E60), camera);
        foreach (var (slot, record) in records)
        {
            if (slot == 0x9D8) ram[0x9E6] = 1;
            else if (slot < 0xB48) ram[slot] = ram[slot + 14] = 1;
            else
            {
                int group = Sprite.ObjectDrawGroup(selectors[slot])!.Value;
                int list = group < Sprite.PlayerDrawGroup ? group : group - 1;
                int at = 0x700 + 64 * list + 2 * ram[0xE8 + list]++;
                BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(at), slot);
            }
            BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(slot + 8), record.Y);
            ram[slot + 17] = (byte)((ram[slot + 17] & 63) | record.Flags);
            ram[slot + 22] = record.Group;
            ram[slot + 23] = (byte)((ram[slot + 23] & 128) | record.Frame);
        }
        var clock = FromCounter(input.Start, input.H, input.V, input.Odd);
        var result = Run(input with { Memory = ram }, clock, image);
        Assert.Equal(records.Select(item => (int)item.Slot), result.Records.Select(call => call.Slot));
        Assert.Equal(input.Held, result.Task.DiscardedPost.HasValue);
        Assert.Equal(sample == 733, result.Task.DiscardedPost.HasValue);
        var vector = result.Task.Acknowledgement.Interrupt ?? result.Task.NormalInterrupt;
        Assert.Equal((input.Pc, input.Stack, input.Vector - 62, input.Next),
            (vector.ResumePc, vector.StackPointer, vector.AcceptedAt, clock.MasterCycles));
        var command = result.Command!.Value;
        Assert.Equal((input.Pages, input.Reads, input.Poll + 36),
            (command.PageReads, command.CommandReads, command.FinalStrobe));
    }
}
