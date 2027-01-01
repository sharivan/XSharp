using System.Buffers.Binary;
using System.Globalization;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Weapons;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private DiskBoyShield X2SubmissionShield()
    {
        var shield = new DiskBoyShield();
        shield.Initialize(engine.Entities.Create<DiskBoyControl>().Target, new(0x0DD8, 0, 0));
        return shield;
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void X2MothSubmissionOrdersFirstStockShieldAndDeathFlash(byte level)
    {
        var owner = PrepareX2ArmSlotHost();
        var shot = QueueX2FirstStock(owner, level);
        StartArmWeapon(shot);
        var shield = X2SubmissionShield();
        PrepareFacingSprite<X2EnemyExplosion>("X2 Enemy Explosion", "Original", 9);
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        Assert.True(effects.TryAllocate(1000, out _));
        X2ActorDispatcher.SpawnExplosionEffect(engine, (100, 100), soundHandled: true);
        var flash = Assert.Single(engine.Entities.OfType<X2EnemyExplosion>());
        Assert.Equal(0x1838, flash.NativeSlotAddress);
        Assert.Equal((byte)0, flash.ReleasedQueue);
        Assert.Equal((byte)0, shot.ReleasedQueue);

        // $00:D42A visits the first stock and shield before the new effect.
        // A later explosion can reuse the slot immediately before the first.
        LadderGapPhysicsTests.CheckX2EffectOrder([shot, shield, flash, owner]);
        effects.Release(1000, default);
        X2ActorDispatcher.SpawnExplosionEffect(engine, (100, 100), soundHandled: true);
        var earlier = Assert.Single(engine.Entities.OfType<X2EnemyExplosion>(), e => e != flash);
        Assert.Equal(0x1818, earlier.NativeSlotAddress);
        LadderGapPhysicsTests.CheckX2EffectOrder([shot, shield, earlier, flash, owner]);
        flash.Kill();
        shot.Kill();
        Assert.Null(flash.ReleasedQueue);
        Assert.Null(shot.ReleasedQueue);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2MothSubmissionUsesOnlyTheReservedHeartSlotAheadOfShieldAndSmoke(bool full)
    {
        var (heart, _) = PlaceX2Heart(0, 0, full);
        if (full)
        {
            Assert.Null(heart.ReleasedQueue);
            return;
        }
        var smoke = new NativeDashDust();
        smoke.AssignSlot(new(0x1838, 0, 0));
        TickRecoveryActor(heart);
        Assert.Equal(0x1518, heart.CameraEventSlotAddress);
        Assert.Equal((byte)0, heart.ReleasedQueue);
        LadderGapPhysicsTests.CheckX2EffectOrder([heart, X2SubmissionShield(), smoke, engine.Player]);
        heart.Kill();
        Assert.Null(heart.ReleasedQueue);
    }

    [Fact]
    public void X2MothSubmissionLeavesUnboundedShotsAndEffectsUnclassified()
    {
        var owner = PrepareX2ArmSlotHost(bounded: false);
        var shot = QueueX2FirstStock(owner);
        StartArmWeapon(shot);
        Assert.Null(shot.ReleasedQueue);
        Assert.Null(new X2EnemyExplosion().ReleasedQueue);
        Assert.Null(new HeartTank().ReleasedQueue);
    }
}

[Collection("Engine singleton")]
public sealed class X2MothSubmissionTests
{
    [BizHawkCaptureTheory("XSHARP_TEST_X2_NEONS_VIDEO")]
    [InlineData(442, 465, 56)]
    public void StoredShotShieldAndExplosion(int first, int last, int calls) =>
        CheckWindow("XSHARP_TEST_X2_NEONS_VIDEO", first, last, calls, (727, 284, 117920));

    [BizHawkCaptureTheory("XSHARP_TEST_X2_BURNER_VIDEO")]
    [InlineData(565, 598, 105)]
    public void HeartAndSmoke(int first, int last, int calls) =>
        CheckWindow("XSHARP_TEST_X2_BURNER_VIDEO", first, last, calls, (609, 224, 91072));

    [BizHawkCaptureTheory("XSHARP_TEST_X2_SLOPE_VIDEO")]
    [InlineData(690)]
    public void LinksBehindTheEnemiesAndPlayer(int calls) =>
        CheckWindow("XSHARP_TEST_X2_SLOPE_VIDEO", 1, 568, calls, (568, 262, 112576), links: true);

    // The item and effect pools reuse records. The first owner of $18D8
    // in the Burner window is a different effect, before the smoke.
    private static bool Selected(int slot, byte id, byte subtype) => slot switch
    {
        >= 0x0D18 and < 0x10D8 => id == 0x4A,
        >= 0x10D8 and < 0x1318 => id == 3,
        >= 0x1518 and < 0x1818 => id == 0x0B,
        >= 0x1818 and < 0x1D18 => id == 0x31 || id == 2 && subtype == 5,
        _ => false
    };

    // $00:D36D sees the shared DMA queue before the sprite command.
    // A blocked command may reach this site on the following display.
    // Consume one record per admitted player visit and check +$09CC.
    private sealed class BodyUploads
    {
        private const int Player = 0x9D8;
        private readonly byte[] queues;
        private readonly X2SpriteGraphicsControl graphics = new();
        private int offset, visits, requests, bytes;

        internal BodyUploads(string root, string[] rows, BizHawkStart start)
        {
            queues = File.ReadAllBytes(Path.Combine(root, "normal", "queues.bin"));
            Assert.True(queues.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(root, "paused-a", "queues.bin"))));
            int calls = rows.Count(line => int.Parse(line.Split(',')[1], CultureInfo.InvariantCulture) == 0xD36D);
            Assert.Equal(calls * 8192, queues.Length);
            // READY has its own commands before the player slot is initialized.
            while (offset < queues.Length && queues[offset + Player + 1] == 0) offset += 8192;
            graphics.Reset(start.LowRam.Span[Player + 0xA4]);
        }

        internal static void CheckScript(BaseEngine game, ReadOnlySpan<byte> current)
        {
            Assert.Equal(current[Player + 1] == 2, game.Demo.PlayerDispatched);
            var cell = game.Player.X2BodyScript;
            if (!game.Demo.PlayerDispatched)
            {
                Assert.Null(cell);
                return;
            }
            var graphics = game.Player.X2Followers;
            Assert.NotNull(graphics);
            Assert.Equal(current[Player + 0xA4], graphics.CachedFrame);
            Assert.Equal((current[Player + 23] & 128) != 0, graphics.FramePending);
            var script = Assert.IsType<XSharp.Engine.Entities.Player.X2ScriptCell>(cell);
            Assert.Equal(BinaryPrimitives.ReadUInt16LittleEndian(current[(Player + 0x14)..]), script.Address);
            Assert.Equal(current[Player + 0x0F], script.Flags);
            Assert.Equal(current[Player + 0x17] & 127, script.Image);
            Assert.Equal(cell, game.Player.X2BodyScript);
        }

        internal void Check(BaseEngine game, ReadOnlySpan<byte> current)
        {
            CheckScript(game, current);
            if (!game.Demo.PlayerDispatched) return;
            byte image = Assert.IsType<byte>(game.Player.X2TransferImage);
            Assert.Equal(current[Player + 23] & 127, image);
            if (!game.Demo.TaskHeld)
            {
                var queue = queues.AsSpan(offset, 8192);
                offset += queue.Length;
                visits++;
                Assert.Equal(2, queue[Player + 1]);
                Assert.Equal(current[0x9CC], queue[0x9CC]);
                Assert.Equal(current[Player + 23], queue[Player + 23]);
                // $08:949C skips an unchanged image even if bit 7 remains set.
                byte request = graphics.CachedFrame == image ? image : (byte)(image | 128);
                var update = graphics.Step(request, false, 0, 0x9609, 0, X2PlayerGraphicsData.Bank05);
                CheckQueue(queue, update.Transfers);
            }
            Assert.Equal(current[Player + 0xA4], graphics.CachedFrame);
        }

        private void CheckQueue(ReadOnlySpan<byte> queue, IReadOnlyList<X2SpriteTileTransfer> predicted)
        {
            Assert.Equal(0, queue[0xA4] % 8);
            int count = 0;
            for (int i = 0; i < queue[0xA4]; i += 8)
            {
                var entry = queue.Slice(0x500 + i, 8);
                ushort destination = BinaryPrimitives.ReadUInt16LittleEndian(entry[1..]);
                // The weapon page starts at $6280. Include every descriptor
                // in the body page, in order, even on weapon switch visits.
                if (destination is < 0x6000 or >= 0x6280) continue;
                ushort size = BinaryPrimitives.ReadUInt16LittleEndian(entry[3..]);
                int source = BinaryPrimitives.ReadUInt16LittleEndian(entry[5..]) | entry[7] << 16;
                Assert.Equal(new X2SpriteTileTransfer(entry[0], destination, source, size), predicted[count++]);
                requests++;
                bytes += size;
            }
            Assert.Equal(count, predicted.Count);
        }

        internal void Finish((int Visits, int Requests, int Bytes) expected)
        {
            Assert.Equal(queues.Length, offset);
            Assert.Equal(expected, (visits, requests, bytes));
        }
    }

    // Compare only the selected owners and the neighboring updates. The
    // independent host gets the initial BK2 and input stream, never the calls.
    private static void CheckWindow(string variable, int first, int last, int calls,
        (int Visits, int Requests, int Bytes) body, bool links = false)
    {
        string root = Environment.GetEnvironmentVariable(variable)!;
        string normal = Path.Combine(root, "normal");
        var rows = File.ReadAllLines(Path.Combine(normal, "calls.csv"));
        Assert.Equal(rows, File.ReadAllLines(Path.Combine(root, "paused-a", "calls.csv")));
        var memory = File.ReadAllBytes(Path.Combine(normal, "low.bin"));
        var commands = rows.Select(line => line.Split(','))
            .Where(row => int.Parse(row[1], CultureInfo.InvariantCulture) == 0xD42A)
            .ToLookup(row => int.Parse(row[0], CultureInfo.InvariantCulture), row => int.Parse(row[3], CultureInfo.InvariantCulture));
        var movie = Bk2MovieFile.Read(Path.Combine(normal, "recording.bk2"));
        var start = MovieSceneTrace.RequireStartup(movie);
        var uploads = new BodyUploads(root, rows, start);
        Assert.Equal((movie.FrameCount + 1) * 8192, memory.Length);
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadMovie(start);
        var game = stage.Game;
        MovieSceneTrace.WaitForStand(game, 1200);
        game.Demo.StartPartialPlayback(movie);
        try
        {
            BodyUploads.CheckScript(game, memory.AsSpan(0, 8192));
            var draws = new Dictionary<Sprite, BaseEngine.MovieDraw>();
            int checkedCalls = 0;
            for (int sample = 1; sample <= movie.FrameCount; sample++)
            {
                game.AdvanceMovieLogic();
                Assert.Equal(sample, game.Demo.Position);
                uploads.Check(game, memory.AsSpan(sample * 8192, 8192));
                if (sample < first || sample > last) continue;
                var expected = commands[sample].Where(slot =>
                {
                    // On link visits compare the whole command except the fixed
                    // armor records. They are part of X in the high-level host.
                    if (links) return slot == 0x09D8 || slot >= 0x0B48;
                    int address = sample * 8192 + slot;
                    return Selected(slot, memory[address + 10], memory[address + 11]);
                }).ToArray();
                game.ObserveMovieDrawQueues(draws);
                if (links && !expected.Any(slot => slot is >= 0x0B48 and < 0x0CC8 &&
                        memory[sample * 8192 + slot + 10] == 3))
                {
                    Assert.DoesNotContain(draws.Keys, actor => actor is X2StrikeChainSegment &&
                        actor.Alive && !actor.MarkedToRemove && actor.Visible);
                    continue;
                }
                var actual = new List<int>();
                foreach (var (actor, draw) in draws.OrderByDescending(entry => entry.Value.Order))
                {
                    if (!actor.Alive || actor.MarkedToRemove || !actor.Visible) continue;
                    int? slot = actor switch
                    {
                        X2StoredBuster when SnesObjectPoolController.FindX2PlayerWeapons(game)
                            ?.Pool.TryGetOwnedSlot(actor.Index, out var shot) == true => shot.Address,
                        Player when links => 0x09D8,
                        X2StrikeChainWeapon hook when links => hook.OriginalSlotAddress,
                        X2StrikeChainSegment part when links => part.NativeSlot.Address,
                        DiskBoy08 or GarakutaRobot or HangedReploid when links => X2ActorDispatcher.CameraEnemyAddress(actor),
                        DiskBoyShield => X2ActorDispatcher.CameraEnemyAddress(actor),
                        X2EnemyExplosion explosion => explosion.NativeSlotAddress,
                        HeartTank => actor.CameraEventSlotAddress,
                        NativeDashDust smoke => smoke.NativeSlotAddress,
                        _ => null
                    };
                    if (slot == null) continue;
                    // High-level actor visibility can survive setup or culling.
                    // Compare order only for native enemy bodies requesting a
                    // draw, as in objPriority. Always check every link.
                    if (links && actor is DiskBoy08 or GarakutaRobot or HangedReploid &&
                        (memory[sample * 8192 + slot.Value + 14] & 0x80) == 0)
                    {
                        Assert.DoesNotContain(slot.Value, expected);
                        continue;
                    }
                    Assert.Equal(("actors", 0), (draw.Group, draw.Layer));
                    if (actor is not Player)
                        Assert.Equal(memory[sample * 8192 + slot.Value + 18], actor.ReleasedQueue);
                    actual.Add(slot.Value);
                }
                Assert.True(expected.SequenceEqual(actual), $"Input {sample}: expected [{string.Join(',', expected)}], got [{string.Join(',', actual)}]");
                checkedCalls += actual.Count;
            }
            Assert.Equal(calls, checkedCalls);
            uploads.Finish(body);
        }
        finally
        {
            game.Demo.StopPlayback();
        }
    }
}
