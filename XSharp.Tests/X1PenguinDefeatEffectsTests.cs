using System.Buffers.Binary;
using System.IO.Compression;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    // One entry snapshot, immediately before the first $84:AA8F smoke.
    // The slot history before that point belongs to the full approach replay.
    // Exercise the real emitter, allocation, smoke and explosion lifetimes
    // against Rev 1 WRAM. Synthetic sheets supply clocks, not original art.
    [Fact]
    public void PenguinDefeatEffectsReuseNativeSlotsThroughTheLastExplosion()
    {
        PrepareEventSpawning();
        PrepareFacingSprite<X1BossSmoke>("TombotDust", "Expand", 6);
        PrepareFacingSprite<X1SmallExplosionEffect>("Explosion", "Explosion", 22);
        engine.UseOriginalObjectSlots = engine.UpdatePlayerPhysicsBeforeActors = true;
        var player = Target();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        using var source = new GZipStream(File.OpenRead(Path.Combine(
            AppContext.BaseDirectory, "Fixtures/X1/penguin-fight.bin.gz")), CompressionMode.Decompress);
        var ram = new byte[8192];
        for (int i = 0; i <= 2232; i++)
            source.ReadExactly(ram);

        static int Word(ReadOnlySpan<byte> data, int offset) =>
            BinaryPrimitives.ReadUInt16LittleEndian(data[offset..]);
        static Vector Position(ReadOnlySpan<byte> record) => new(
            FixedSingle.FromPixelsAndSubPixels(Word(record, 5), record[4]),
            FixedSingle.FromPixelsAndSubPixels(Word(record, 8), record[7]));

        var camera = new Vector(Word(ram, 0x1E4D), Word(ram, 0x1E50));
        var boss = new X1DefeatProbe
        {
            Origin = Position(ram.AsSpan(0x0E68)) - camera,
            Direction = (ram[0x0E68 + 17] & 64) == 0 ? Direction.LEFT : Direction.RIGHT
        };
        pool.RestoreVacantRecords(ram);
        player.AlignX1LogicClock(ram[0x0B9C]);
        engine.RNG.UpdateSeed((ushort)Word(ram, 0x0BA6));
        var frame = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        var counter = typeof(Boss).GetProperty(nameof(Boss.ExplodingFrameCounter))!;
        var visit = typeof(Boss).GetMethod("AdvanceX1Explosions", BindingFlags.Instance | BindingFlags.NonPublic)!
            .CreateDelegate<Action>(boss);
        var active = new Dictionary<int, Sprite>();
        int puffs = 0, bursts = 0, samples = 0;
        // 2233 through 2567, including the first vacant visit after the
        // last $02/$05. Each allocation precedes this update's effect sweep.
        for (int tick = 0; tick <= 334; tick++)
        {
            frame.SetValue(engine, tick + 1L);
            counter.SetValue(boss, tick);
            engine.RNG.NextValue();
            visit();
            foreach (var previous in active.Values)
                StepScenery(previous);
            engine.CompleteGameplaySpawns();
            active = engine.Entities.OfType<Sprite>()
                .Where(s => s is IX1SmallPoolEffect && s.Alive && !s.MarkedToRemove)
                .ToDictionary(s => ((IX1SmallPoolEffect)s).NativeSlot);
            foreach (var effect in active.Values)
                effect.PostThink();

            source.ReadExactly(ram);
            Assert.Equal(Word(ram, 0x0BA6), (int)engine.RNG.Value);
            Assert.Equal(ram[0x0B9C], player.X1LogicCounter);
            for (int slot = 0; slot < 31; slot++)
            {
                var record = ram.AsSpan(0x1928 + slot * 32, 32);
                Assert.Equal(record[0] == 0, pool.IsVacant(slot));
                Assert.Equal(record[0] != 0, active.TryGetValue(slot, out var effect));
                if (effect == null)
                    continue;

                samples++;
                Assert.Equal(Position(record), effect.Origin + camera);
                Assert.Equal((record[14] & 128) != 0, effect.Visible);
                if (record[10] == 9)
                {
                    var smoke = Assert.IsType<X1BossSmoke>(effect);
                    if (smoke.FrameCounter == 0)
                        puffs++;
                    Assert.Equal(0x80, record[11]);
                    Assert.Equal(new Vector(FixedSingle.FromSubpixels((short)Word(record, 26)),
                        FixedSingle.FromSubpixels(-(short)Word(record, 28))), smoke.Velocity);
                    Assert.Equal((Word(record, 20), (int)record[19], record[23] & 127),
                        (smoke.Cursor, smoke.Remaining, smoke.Image));
                }
                else
                {
                    Assert.IsType<X1SmallExplosionEffect>(effect);
                    if (effect.FrameCounter == 0)
                        bursts++;
                    Assert.Equal((2, 5), ((int)record[10], (int)record[11]));
                    ReadOnlySpan<int> ends = [1, 3, 6, 9, 12, 15, 18, 20, 22];
                    int index = (Word(record, 20) - 0xA85D) / 3;
                    Assert.Equal((long)(ends[index] - record[19]), effect.FrameCounter);
                }
            }
        }
        Assert.Equal((33, 79, 2794), (puffs, bursts, samples));
        // The submitted image outlives its pool record by one frame.
        var last = Assert.IsType<X1SmallExplosionEffect>(Assert.Single(active).Value);
        Assert.Equal(-1, last.NativeSlot);
        Assert.True(last.Visible);
        frame.SetValue(engine, 336L);
        StepScenery(last);
        Assert.True(last.MarkedToRemove || !last.Alive);
    }
}
