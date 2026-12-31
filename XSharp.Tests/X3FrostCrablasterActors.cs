using XSharp.Enemies.X3;
using XSharp.Engine.Parity;
using XSharp.Engine.Entities.Weapons;
using Xunit;
using static XSharp.Tests.X3EventClockTests;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed partial class FrostActorWalk
    {
        public int CrabVisits { get; private set; }
        public int CrabClocks { get; private set; }

        // $00:B1FC. The stage and object-list offsets are both relative
        // to $08:8623. $02:E19B uses the last binding for an object ID.
        private X3CrablasterGraphics LoadCrabGraphics(byte resource)
        {
            const int root = 8 * 0x8000 + 0x623;
            int sets = root + ActorWord(image, root + 2 * initial[0x1FAE]);
            int start = root + ActorWord(image, sets + 2 * initial[0x1F18]);
            X3CrablasterGraphics? binding = null;
            for (int at = start; image[at] != 0xFF; at += 6)
            {
                if (image[at] != resource) continue;
                int tile = ActorWord(image, at + 1) >> 4;
                binding = new((byte)tile, (byte)(tile >> 8 | image[at + 5] >> 3 | 32));
            }
            return binding ?? throw new InvalidDataException("Missing X3 resource binding.");
        }

        private SweepInput ProjectCrabs(SweepInput sweep, Dictionary<ushort, Slot> before,
            Dictionary<ushort, Slot> after, byte cursor)
        {
            var calls = new List<CrablasterCall>();
            foreach (var (page, old) in before.OrderBy(p => p.Key))
            {
                if (old.Owner is not Crablaster || game.Freezing) continue;
                var start = ActorRecord(page, 64);
                if (start[1] == 4 && start[10] == old.Family)
                {
                    sweep = ProjectBreak(sweep, page, start, before, after, cursor);
                    continue;
                }

                var links = new ActorLinks(sweep, page);
                X3CrablasterGraphics? graphics = null;
                if (start[0] == 0)
                {
                    var origin = old.Owner.ProximitySpawnOrigin;
                    int i = Array.FindIndex(Catfish, e => e.Family == 3 && e.Selector == old.Family &&
                        e.X == origin.X.Floor() && e.Y == origin.Y.Floor());
                    Assert.True(i >= 0);
                    start[0] = 1;
                    start[10] = old.Family;
                    start[11] = Catfish[i].Parameter;
                    ActorWord(start, 12, 0xFA02 + 5 * i);
                    ActorWord(start, 34, Catfish[i].X);
                    ActorWord(start, 36, Catfish[i].Y);
                    graphics = LoadCrabGraphics(old.Family);
                }
                ActorPosition(start, old.Motion);
                // The projectile pass already freed retiring slots. A
                // later commander cannot reserve a slot ahead of the crab.
                byte shots = 0;
                for (int i = 0; i < 8; i++)
                {
                    ushort address = (ushort)(0x1318 + 64 * i);
                    if (before.TryGetValue(address, out var prior) && after.TryGetValue(address, out var now) &&
                        ReferenceEquals(prior.Owner, now.Owner)) shots |= (byte)(1 << i);
                }
                X3ActorCollider? frost = null;
                X3PairResult? overlap = null;
                CrablasterWeapon? weapon = null;
                if (links.Weapon is > 0 and ushort slot)
                {
                    var pair = sweep.Collisions!.Pairs[links.Pair!.Value];
                    frost = pair.Before.Second;
                    overlap = pair.Result;
                    var shield = sweep.Shields!.Calls.Single(c => c.Page == slot);
                    // $04:D781 latches the contact separately from the
                    // still-moving weapon. The later burst uses its origin.
                    damageColumn = shield.After[10];
                    var point = NormalControl(Assert.IsType<X3FrostShieldWeapon>(after[slot].Owner)).ReflectionOrigin;
                    weapon = new(slot, shield.After[1], shield.After[2], shields[slot].Routine,
                        (ushort)point.X.Floor(), (ushort)point.Y.Floor());
                }
                ushort playerX = (ushort)(after[0x09D8].Motion.X >> 8);
                var clock = new X3CrablasterClock(page, playerX, shots, cursor);
                var end = (byte[])start.Clone();
                var result = clock.Advance(end, graphics, links.Animation?.After, frost, overlap,
                    image.AsSpan(6 * 0x8000, 0x8000), image.AsSpan(0x3F * 0x8000, 0x8000));
                RememberActor(page, end);
                CrabClocks += result.CpuMasterCycles;
                var spawns = new[] { result.First, result.Second }.OfType<X3CrablasterSpark>().ToArray();
                foreach (var spawn in spawns)
                {
                    var shot = after[spawn.Page];
                    Assert.IsType<CrablasterShot>(shot.Owner);
                    Assert.Equal((spawn.X, spawn.Y), ((ushort)(shot.Motion.X >> 8), (ushort)(shot.Motion.Y >> 8)));
                }
                var commands = Enumerable.Repeat((ushort)0x38, spawns.Length).ToArray();
                var call = new CrablasterCall(page, start, end, playerX, shots, result.Occupied, cursor,
                    result.Queue, commands, spawns, graphics?.Texture, graphics?.Flags, links.Window,
                    links.Tick, links.Scan, links.Pair, weapon);
                var expected = sweep.Crabs!.Calls[calls.Count];
                Assert.Equal(expected.Commands, commands);
                Assert.Equal(expected.Spawns, spawns);
                CheckActor(expected.Before, start, (0, 4), (5, 7), (8, 15), (34, 38));
                if (start[1] != 0)
                    CheckActor(expected.Before, start, (15, 25), (32, 34), (38, 41), (55, 60));
                CheckActor(expected.After, end, (0, 4), (5, 7), (8, 25), (26, 41), (55, 60));
                Assert.Equal(expected with { Before = start, After = end, Commands = commands, Spawns = spawns }, call);
                calls.Add(call);
            }
            Assert.Equal(sweep.Crabs?.Calls.Length ?? 0, calls.Count);
            CrabVisits += calls.Count;
            return sweep with { Crabs = calls.Count == 0 ? null : new(calls.ToArray(), 0, sweep.Crabs!.Other) };
        }
    }
}
