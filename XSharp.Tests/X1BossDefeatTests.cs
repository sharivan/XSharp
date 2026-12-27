using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class X1DefeatProbe : Boss { }

    private readonly record struct X1DefeatVisit(int Tick, int Clock, int Draws, int Seed,
        int SmokeSlot, Vector Smoke, int BurstSlot, Vector Burst);

    // X1 USA, $84:A66D. The 2,208 independent visits in
    // 1b09fbe2:docs/parity/native-boss-scatter/native.csv have five outcomes.
    // The CPU trace ends at slot selection, before a successful burst is initialized.
    [Theory]
    [InlineData(0, 0)]
    [InlineData(0, 1)]
    [InlineData(0, 2)]
    [InlineData(1, 0)]
    [InlineData(1, 1)]
    [InlineData(1, 2)]
    [InlineData(2, 0)]
    [InlineData(2, 1)]
    [InlineData(2, 2)]
    [InlineData(3, 0)]
    [InlineData(3, 1)]
    [InlineData(3, 2)]
    public void X1BossDefeatMatchesNativeSmokeAndScatterVisits(int phase, int free)
    {
        PrepareExplosionSlotFixture();
        PrepareFacingSprite<X1BossSmoke>("TombotDust", "Expand", 6);
        engine.UseOriginalObjectSlots = true;
        Assert.Equal(OriginalGame.X1, engine.CurrentGame);
        var player = Target();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        for (int slot = free; slot < 31; slot++)
            Assert.True(pool.TryAllocateAt(5000 + slot, slot, out _));

        var boss = new X1DefeatProbe { Origin = (150, 70), Direction = Direction.LEFT };
        var counter = typeof(Boss).GetProperty(nameof(Boss.ExplodingFrameCounter))!;
        var visit = typeof(Boss).GetMethod("AdvanceX1Explosions", BindingFlags.Instance | BindingFlags.NonPublic)!
            .CreateDelegate<Action>(boss);
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;

        // First and last gated visits in the trace, and the last admitted smoke
        // with a vacant slot. Each phase advances in steps of four.
        var (first, last, lastSmoke) = phase switch
        {
            0 => (132, 312, -1),
            1 => (131, 311, 191),
            2 => (134, 310, -1),
            3 => (133, 313, 189),
            _ => throw new ArgumentOutOfRangeException(nameof(phase))
        };
        for (int tick = 131; tick <= 314; tick++)
        {
            Assert.Equal(free, pool.FreeCount);
            byte clock = unchecked((byte)(tick + phase));
            player.AlignX1LogicClock(clock);
            counter.SetValue(boss, tick);
            engine.RNG.UpdateSeed(0x1234);
            draws = 0;
            visit();

            bool gated = tick >= first && tick <= last && (tick - first) % 4 == 0;
            X1DefeatVisit expected = (gated, free, tick <= lastSmoke) switch
            {
                (false, _, _) => new(tick, clock, 0, 0x1234, -1, default, -1, default),
                (true, 0, _) => new(tick, clock, 3, 0xE9F6, -1, default, -1, default),
                (true, _, false) => new(tick, clock, 3, 0xE9F6, -1, default, 0, (132, 93)),
                (true, 1, true) => new(tick, clock, 5, 0x39EC, 0, (155, 64), -1, default),
                _ => new(tick, clock, 5, 0x39EC, 0, (155, 64), 1, (170, 83))
            };
            var smoke = engine.Entities.OfType<X1BossSmoke>().SingleOrDefault(e => e.Spawning && !e.MarkedToRemove);
            var burst = engine.Entities.OfType<ExplosionEffect>().SingleOrDefault(e => e.Spawning && !e.MarkedToRemove);
            Assert.Equal(expected, new X1DefeatVisit(tick, player.X1LogicCounter, draws, engine.RNG.Value,
                smoke?.NativeSlot ?? -1, smoke?.Origin ?? default,
                burst == null ? -1 : Assert.IsAssignableFrom<IX1SmallPoolEffect>(burst).NativeSlot,
                burst?.Origin ?? default));
            smoke?.Kill();
            burst?.Kill();
        }
    }
}
