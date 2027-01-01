using System.Globalization;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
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
        CheckWindow("XSHARP_TEST_X2_NEONS_VIDEO", first, last, calls);

    [BizHawkCaptureTheory("XSHARP_TEST_X2_BURNER_VIDEO")]
    [InlineData(565, 598, 105)]
    public void HeartAndSmoke(int first, int last, int calls) =>
        CheckWindow("XSHARP_TEST_X2_BURNER_VIDEO", first, last, calls);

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

    // Compare only the selected owners and the neighboring updates. The
    // independent host gets the initial BK2 and input stream, never the calls.
    private static void CheckWindow(string variable, int first, int last, int calls)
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
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadMovie(start);
        var game = stage.Game;
        MovieSceneTrace.WaitForStand(game, 1200);
        game.Demo.StartPartialPlayback(movie);
        try
        {
            var draws = new Dictionary<Sprite, BaseEngine.MovieDraw>();
            int checkedCalls = 0;
            for (int sample = 1; sample <= last; sample++)
            {
                game.AdvanceMovieLogic();
                Assert.Equal(sample, game.Demo.Position);
                if (sample < first) continue;
                var expected = commands[sample].Where(slot =>
                {
                    int address = sample * 8192 + slot;
                    return Selected(slot, memory[address + 10], memory[address + 11]);
                }).ToArray();
                game.ObserveMovieDrawQueues(draws);
                var actual = new List<int>();
                foreach (var (actor, draw) in draws.OrderByDescending(entry => entry.Value.Order))
                {
                    if (!actor.Alive || actor.MarkedToRemove || !actor.Visible) continue;
                    int? slot = actor switch
                    {
                        X2StoredBuster when SnesObjectPoolController.FindX2PlayerWeapons(game)
                            ?.Pool.TryGetOwnedSlot(actor.Index, out var shot) == true => shot.Address,
                        DiskBoyShield => X2ActorDispatcher.CameraEnemyAddress(actor),
                        X2EnemyExplosion explosion => explosion.NativeSlotAddress,
                        HeartTank => actor.CameraEventSlotAddress,
                        NativeDashDust smoke => smoke.NativeSlotAddress,
                        _ => null
                    };
                    if (slot == null) continue;
                    Assert.Equal(("actors", 0), (draw.Group, draw.Layer));
                    Assert.Equal(memory[sample * 8192 + slot.Value + 18], actor.ReleasedQueue);
                    actual.Add(slot.Value);
                }
                Assert.True(expected.SequenceEqual(actual), $"Input {sample}: expected [{string.Join(',', expected)}], got [{string.Join(',', actual)}]");
                checkedCalls += actual.Count;
            }
            Assert.Equal(calls, checkedCalls);
        }
        finally
        {
            game.Demo.StopPlayback();
        }
    }
}
