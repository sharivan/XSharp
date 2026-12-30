using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed class PararoidS38DebrisTests
{
    [Fact]
    public void NativeFragmentsMatchFlightAnimationAndDrawWindows()
    {
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Enemies", "pararoid-s38-debris.csv"))
            .Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray()).ToArray();
        Assert.Equal(1819, rows.Length);
        var fragments = new Dictionary<int, X2DebrisMotion>();
        int initialized = 0;
        foreach (var row in rows)
        {
            int slot = row[1];
            if (row[9] == 0)
            {
                var motion = new X2DebrisMotion();
                motion.InitializePararoid((FixedSingle.FromSubpixels(row[4]), FixedSingle.FromSubpixels(row[5])),
                    (byte) ((row[14] & 127) - 44), unchecked((short) row[6]), unchecked((short) row[7]));
                fragments[slot] = motion;
                initialized++;
            }
            else
            {
                // Video samples can repeat while the original game misses a logic update.
                int updates = unchecked((byte) (row[9] - fragments[slot].Counter));
                Assert.InRange(updates, 0, 2);
                for (int update = 0; update < updates; update++)
                    Assert.True(fragments[slot].Step(row[18], row[19], gravity: 64));
            }
            var actual = fragments[slot];
            int[] expected = [row[4], row[5], row[6], row[7], row[9], row[12], row[13], row[14] & 127, row[15]];
            int[] result = [Raw(actual.Origin.X), Raw(actual.Origin.Y), unchecked((ushort)actual.VelocityX),
                unchecked((ushort)actual.VelocityY), actual.Counter, actual.Animation.ScriptAddress,
                actual.Animation.Remaining, actual.Animation.Frame, actual.Animation.Flags];
            Assert.True(expected.SequenceEqual(result),
                $"Frame {row[0]}, slot {slot:X4}, expected [{string.Join(", ", expected)}], actual [{string.Join(", ", result)}]");
            if (row[9] != 0)
                Assert.Equal((row[17] & 128) != 0, actual.RequestsDraw((ushort) slot, row[18], row[19]));
        }
        Assert.Equal(35, initialized);
    }

    private static int Raw(FixedSingle value)
    {
        return value.RawValue >> (FixedSingle.FIXED_BITS_COUNT - 8);
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void PararoidDebrisAllocatesBeforeRngAndReusesNativeFractions()
    {
        engine.UseOriginalObjectSlots = true;
        foreach (var type in new[] { typeof(X2ActorDispatcher), typeof(SnesObjectPoolController), typeof(PararoidS38Debris) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
                new PrecacheAction(type) { Called = true };
        var sheet = new MemorySheet();
        var sequence = sheet.AddFrameSquence("Original");
        sequence.AddFrame(4, 4, 97, 138, 8, 8, 1, true);
        sequence.AddFrame(10, 10, 105, 131, 16, 16);
        sequence.AddFrame(7, 8, 125, 132, 16, 16);
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string, int>>("spriteSheetsByName")["Pararoid S-38 Debris"] = sheets.Count;
        sheets.Add(sheet);
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40; i++)
            Assert.True(pool.TryAllocate(14000 + i, out _));
        ushort seed = engine.RNG.Value;
        int entities = engine.Entities.Count;
        Assert.False(dispatcher.SpawnPararoidDebris((100, 100)));
        Assert.False(dispatcher.SpawnPararoidDust((100, 100)));
        dispatcher.SpawnPararoidGlass((100, 100));
        Assert.Equal(seed, engine.RNG.Value);
        Assert.Equal(entities, engine.Entities.Count);

        pool.Release(14003, (10.25, 20.75));
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        Assert.True(dispatcher.SpawnPararoidDebris((100.5, 100.5)));
        CompleteSpawns();
        var debris = engine.Entities.OfType<PararoidS38Debris>().Single();
        Assert.Equal(2, draws);
        Assert.Equal(0x1878, debris.NativeSlotAddress);
        Assert.Equal(64, (debris.Origin.X.RawValue >> 8) & 255);
        Assert.Equal(192, (debris.Origin.Y.RawValue >> 8) & 255);
        Assert.False(debris.CheckCollisionWithWorld);
        Assert.False(debris.CheckTouchingEntities);
        Assert.InRange(debris.CurrentAnimation.CurrentFrame, 0, 2);
        Assert.False(pool.HasFree);
        debris.Kill();
        Assert.True(pool.HasFree);
    }
}
