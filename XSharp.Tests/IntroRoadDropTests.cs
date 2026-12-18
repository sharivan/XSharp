using System.Reflection;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(159, typeof(SmallHealthRecover))]
    [InlineData(198, typeof(BigHealthRecover))]
    [InlineData(223, typeof(SmallAmmoRecover))]
    [InlineData(243, typeof(BigAmmoRecover))]
    public void RoadAttackerDropsHoldTheirLandingSpeedOnlyWhileSupported(ushort seed, Type type)
    {
        PrepareEventSpawning();
        PrepareBusterSheet();
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        Floor();
        Target().Origin = (30, 175);
        engine.UpdatePlayerPhysicsBeforeActors = true;
        engine.RNG.UpdateSeed(seed);
        engine.DropOriginalX1Item((152, 170), 1);
        var item = Assert.Single(engine.Entities.OfType<Item>());
        Assert.IsType(type, item);
        engine.spawnedEntities.Remove(item);
        FinishSpawn(item);
        for (int i = 0; i < 80 && item.DurationFrameCounter < 2; i++)
            TickRecoveryActor(item);
        Assert.Equal(2, item.DurationFrameCounter);
        var (position, speed) = (item.Origin, item.Velocity);
        Assert.True(speed.Y > 0);
        TickRecoveryActor(item);
        Assert.Equal(position, item.Origin);
        Assert.Equal(speed, item.Velocity);

        // $81:DFD0 clears both speed bytes on the first unsupported check.
        var layout = engine.World.ForegroundLayout;
        layout.SetMapLocal((144, 192), layout.AddMap(XSharp.Engine.Collision.CollisionData.NONE));
        TickRecoveryActor(item);
        Assert.Equal(position, item.Origin);
        Assert.Equal(Vector.NULL_VECTOR, item.Velocity);
        TickRecoveryActor(item);
        Assert.Equal(position + (0, FixedSingle.FromSubpixels(0x37)), item.Origin);
    }

    private static void TickRecoveryActor(Entity entity)
    {
        entity.PreThink();
        entity.DoFrame();
        entity.PostThink();
    }

    [Fact]
    public void RoadAttackerDropsFollowTheItemSlotAcrossCarsAndVile()
    {
        PrepareEventSpawning();
        Prepare(typeof(RoadAttacker));
        PrepareEnemyExplosion();
        PrepareBusterSheet();
        foreach (var type in new[] { typeof(BigAmmoRecover), typeof(BigHealthRecover) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        Floor();
        var player = Target();
        engine.UseOriginalObjectSlots = engine.UpdatePlayerPhysicsBeforeActors = true;
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x1628, 48, 16).Pool;
        // Clip 4, frame 965. The prior occupant left fractions 00/8E.
        Assert.True(slots.TryAllocate(5000, out _));
        slots.Release(5000, new Vector(0, FixedSingle.FromSubpixels(142)));
        Vector offset = (6912, 256);
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;

        RoadAttacker BeginDestruction(int[] row)
        {
            // Start the actual destruction controller at its first burst.
            var car = (RoadAttacker)Spawn(typeof(RoadAttacker));
            var motion = (RoadAttackerMotion)typeof(RoadAttacker)
                .GetField("motion", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(car)!;
            car.Origin = motion.Origin = new Vector(FixedSingle.FromSubpixels(row[4]), FixedSingle.FromSubpixels(row[5])) - offset;
            motion.Phase = 8;
            motion.HP = 0;
            return car;
        }

        var retirements = new List<int>();
        int samples = 0, draws = 0, deliveries = 0, credits = 0;
        RoadAttacker? car = null;
        bool delivered = false;
        var flight = new RoadCarrierMotion(7040, 256);
        static IEnumerable<int[]> Rows(string file) =>
            File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", file)).Skip(1)
                .Select(line => Array.ConvertAll(line.Split(','), int.Parse));
        var carriers = Rows("carrier.csv").ToDictionary(c => (c[0], c[1]));
        var rows = Rows("road-drops.csv").ToArray();
        engine.RNG.UpdateSeed((ushort)rows[0][6]);
        engine.RNG.Advanced += (_, _) => draws++;
        foreach (var r in rows)
        {
            int frame = r[0] switch { 4 => r[1] - 1170, 5 => r[1], _ => 489 + r[1] };
            clock.SetValue(engine, (long)frame + 1170);
            Assert.Equal(r[6], engine.RNG.Value);
            engine.RNG.NextValue();
            // Carrier turns share the gameplay RNG with the destruction pass.
            // No timer or seed is supplied after the initial state.
            if (carriers.Remove((r[0], r[1]), out var c))
            {
                flight.Advance(c[3], (c[2] & 1) == 0, () => engine.RNG.NextValue(),
                    _ => deliveries++, credits, _ => throw new InvalidOperationException());
                Assert.Equal((c[5], c[6], c[7]), (flight.Phase, flight.TurnTimer, flight.DropTimer));
                Assert.Equal(new Vector(FixedSingle.FromSubpixels(c[8]), FixedSingle.FromSubpixels(c[9])), flight.Position);
            }
            engine.Camera.SetOrigin(new Vector(r[2] + 128, r[3] + 112) - offset, false);
            player.Origin = (frame < 236 ? 360 : 420, 175);
            var previous = engine.Entities.OfType<Item>().SingleOrDefault(i => !i.MarkedToRemove);
            bool retired = false;
            if (car != null)
            {
                TickRecoveryActor(car);
                if (car.MarkedToRemove)
                {
                    retired = true;
                    retirements.Add(r[1]);
                    if (delivered)
                        credits++;
                    car = null;
                }
            }
            Assert.Equal(r[17] == 1, retired);
            if (r[4] != 0)
            {
                Assert.Null(car);
                car = BeginDestruction(r);
                delivered = r[16] != 0;
            }
            if (previous != null)
            {
                if (previous.Spawning)
                {
                    engine.spawnedEntities.Remove(previous);
                    FinishSpawn(previous);
                }
                TickRecoveryActor(previous);
            }

            Assert.True(r[7] == engine.RNG.Value, $"Random sequence diverged at {r[0]}/{r[1]}.");
            var item = engine.Entities.OfType<Item>().SingleOrDefault(i => !i.MarkedToRemove);
            if (r[8] == 0)
            {
                Assert.Null(item);
                Assert.Equal(16, slots.FreeCount);
                continue;
            }
            Assert.NotNull(item);
            Assert.Equal(r[8] == 1 ? typeof(BigAmmoRecover) : typeof(BigHealthRecover), item.GetType());
            Assert.True(slots.TryGetOwnedSlot(item.Index, out var slot));
            Assert.Equal(0x1628, slot.Address);
            Assert.Equal(r[9] == 0, item.Spawning);
            var world = item.Origin + offset;
            Assert.Equal(r[11], world.X.RawValue >> 8);
            Assert.Equal(r[12], world.Y.RawValue >> 8);
            if (r[8] == 1 && !item.Spawning)
            {
                if (frame >= 238)
                    Assert.Equal(r[13], -item.Velocity.Y.RawValue >> 8);
                if (r[10] == 4)
                    Assert.Equal(r[14], item.DurationFrames - (item.DurationFrameCounter - 2));
                Assert.True((r[15] == 1) == !item.InvisibleOnNextFrame, $"Draw mismatch at {r[0]}/{r[1]}.");
            }
            samples++;
        }
        Assert.Empty(carriers);
        Assert.Equal(2, deliveries);
        Assert.Equal(2, credits);
        Assert.Equal(714 + 6 + 4, draws);
        Assert.Equal(new[] { 1136, 43, 236, 475 }, retirements);
        Assert.Equal(276, samples);
    }
}
