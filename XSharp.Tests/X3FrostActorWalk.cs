using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Parity;
using Xunit;
using static XSharp.Tests.X3EventClockTests;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    // The Catfish prefix has a single ordinary dispatch. Project each
    // $00:D957 mask at its own visit, before the camera's new placements.
    private sealed partial class FrostActorWalk(BaseEngine game, byte[] image, byte[] initial,
        ReadOnlyMemory<byte> savedEffects)
    {
        private static readonly (ushort Start, int Stride, int Count)[] Pools =
            [(0x10D8, 64, 9), (0x0B48, 32, 12), (0x1318, 64, 8), (0x1518, 48, 16),
             (0x0D18, 64, 15), (0x1818, 32, 40), (0x1D18, 16, 16), (0x0AE8, 32, 3)];

        private Dictionary<ushort, Slot> previous = Snapshot(game);
        private bool held = game.Freezing;
        public int Sweeps { get; private set; }
        public int Calls { get; private set; }

        private static Dictionary<ushort, Slot> Snapshot(BaseEngine game)
        {
            var slots = new Dictionary<ushort, Slot> { [0x09D8] = Capture(0, game.Player) };
            foreach (var controller in game.Entities.OfType<SnesObjectPoolController>())
            {
                if (!controller.BelongsToGame(OriginalGame.X3)) continue;
                var (start, stride, count) = Pools.FirstOrDefault(p => p.Start == controller.StartAddress);
                for (int i = 0; i < count; ++i)
                {
                    ushort page = (ushort)(start + i * stride);
                    if (!controller.Pool.TryGetOwner(page, out int owner)) continue;
                    var entity = game.Entities[owner];
                    byte family;
                    if (start == 0x1D18)
                    {
                        var origin = entity.ProximitySpawnOrigin;
                        family = Catfish.Single(e => e.Family == 2 && e.X == origin.X.Floor() &&
                            e.Y == origin.Y.Floor()).Selector;
                    }
                    else family = entity switch
                    {
                        X3GravityWellPlatform => 0x37,
                        PaletteAnimation => 0x33,
                        Sprite sprite => X3FrostSubmissionOrderTests.Event(sprite),
                        _ => throw new InvalidDataException($"Unexpected actor in slot ${page:X4}.")
                    };
                    var slot = Capture(family, entity);
                    if (start == 0x1818)
                        slot = slot with { Limit = controller.Pool.ReadRetainedWord(owner, 0x0C) };
                    slots.Add(page, slot);
                }
            }
            var armor = game.Player.X3Followers;
            if (armor != null)
                foreach (var part in armor.Active)
                    slots.Add(part.Address, new(0, Equipment: Equipment(part)));
            return slots;
        }

        public SweepInput Project(CameraInput? camera, SweepInput? restricted, FrostTerrainContacts terrain, ushort pad,
            byte[] observed, byte health)
        {
            var sweep = camera?.Sweep ?? restricted;
            Assert.NotNull(sweep);
            var before = previous;
            SampleVacancies(before);
            ActiveWeapons = (byte)before.Keys.Count(page => page is >= 0x10D8 and < 0x1318);
            var after = Snapshot(game);
            previous = after;
            sweep = ProjectTicks(sweep, before, after);
            sweep = ProjectMotion(terrain.Project(sweep), before, after, (byte)(pad >> 8));
            sweep = ProjectArmor(sweep, before, after, observed);
            sweep = ProjectWindows(sweep, before, after);
            sweep = ProjectFragments(sweep, before, after);
            sweep = ProjectParticles(sweep, after);
            sweep = ProjectServices(sweep, camera, observed);
            sweep = ProjectCollisions(sweep, before, after);
            sweep = ProjectEnvironment(sweep, after, health);
            sweep = ProjectGroundEffects(sweep, before, after);
            sweep = ProjectShields(sweep, before, after);
            sweep = ProjectEnemyActors(sweep, before, after);
            bool recovery = held || game.Freezing;
            held = game.Freezing;
            if (recovery)
            {
                Assert.Empty(sweep.Visits);
                Assert.Null(sweep.Wrappers);
                return sweep;
            }

            Assert.NotNull(camera);
            Assert.Null(restricted);
            Assert.Null(sweep.Repeated);
            Assert.NotNull(sweep.Wrappers);
            var visits = new ulong[Pools.Length];
            var calls = new List<WrapperCall>();
            for (byte pool = 0; pool < Pools.Length; ++pool)
            {
                var (start, stride, count) = Pools[pool];
                for (int i = 0; i < count; ++i)
                {
                    ushort page = (ushort)(start + i * stride);
                    // The player can reserve a weapon or charge companion
                    // before either pass. Effects run after the enemies.
                    // A slot cleared during its own call was still visited.
                    bool had = before.TryGetValue(page, out var old);
                    bool has = after.TryGetValue(page, out var current);
                    bool visit = pool switch
                    {
                        0 or 1 or 5 => had || has,
                        7 => has,
                        _ => had
                    };
                    if (!visit) continue;
                    if (had && has) Assert.Equal(old.Family, current.Family);
                    byte family = had ? old.Family : current.Family;
                    visits[pool] |= 1UL << i;
                    var stub = new X3ActorWrapperClock(pool, family).Dispatch(image.AsSpan(0, 0x8000), out _);
                    calls.Add(new(pool, family, stub.Stub, stub.Entry));
                }
            }
            Assert.Equal(sweep.Visits, visits);
            Assert.Equal(sweep.Wrappers.Calls, calls);
            ++Sweeps;
            Calls += calls.Count;
            return sweep with { Visits = visits, Wrappers = sweep.Wrappers with { Calls = calls.ToArray() } };
        }
    }
}
