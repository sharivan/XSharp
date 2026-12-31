using System.Buffers.Binary;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    // $04:C0F7 runs after movement and before the floor/ceiling correction.
    // Preserve the previous controller fields independently of the CPU rows.
    private sealed class FrostTerrainContacts(BaseEngine game, byte[] image)
    {
        private readonly record struct Body(Vector Origin, FixedSingle Speed, bool Right,
            PlayerState State = default, byte Routine = 0, byte Phase = 0, long Age = 0, int Support = 0);

        private static ushort Word(byte[] data, int offset) => BinaryPrimitives.ReadUInt16LittleEndian(data.AsSpan(offset));

        private Dictionary<ushort, Body> previous = Snapshot(game);
        private bool held = game.Freezing;
        private bool ceiling;
        public int Contacts { get; private set; }
        public int Indexed { get; private set; }
        public int Direct { get; private set; }

        private static Dictionary<ushort, Body> Snapshot(BaseEngine game)
        {
            var player = game.Player;
            var result = new Dictionary<ushort, Body>
            {
                [0x09D8] = new(player.Origin, player.Velocity.Y, player.Direction == Direction.RIGHT, player.State)
            };
            foreach (var pool in game.Entities.OfType<SnesObjectPoolController>())
            {
                if (!pool.BelongsToGame(OriginalGame.X3) || pool.StartAddress is not (0x10D8 or 0x1518))
                    continue;
                for (int i = 0; i < pool.Capacity; ++i)
                {
                    ushort page = (ushort)(pool.StartAddress + pool.SlotSize * i);
                    if (!pool.Pool.TryGetOwner(page, out int owner)) continue;
                    result[page] = game.Entities[owner] switch
                    {
                        X3FrostShieldWeapon { TraceController: { } s } shot =>
                            new(shot.Origin, shot.Velocity.Y, shot.Direction == Direction.RIGHT,
                                Routine: s.Routine, Phase: s.Phase, Age: shot.FrameCounter),
                        Item item => new(item.Origin, item.Velocity.Y, false, Age: item.FrameCounter,
                            Support: item.DurationFrameCounter, Phase: (byte)(item is BigHealthRecover ? 1 : 0)),
                        _ => throw new InvalidDataException($"Unreviewed terrain actor at ${page:X4}.")
                    };
                }
            }
            return result;
        }

        private void PlayerQueries(Body old, List<X3TerrainLookupClock> queries)
        {
            // Three common reads at $04:B5B3, even on a recovery pass.
            queries.Add(new(true, false, 0, 8));
            queries.Add(new(true, false, 0, 8));
            queries.Add(new(true, false, 0, -8));
            if (game.Freezing) return;

            var player = game.Player;
            // $04:CA04 tests the side X was facing before the turn.
            if (old.State == PlayerState.STAND && (player.Walking || player.NormalJumping) ||
                old.State == PlayerState.WALK && player.Dashing)
            {
                sbyte x = old.Right ? (sbyte)7 : (sbyte)-7;
                queries.Add(new(true, true, x, 8));
                queries.Add(new(true, true, x, -10));
            }
            // In this dry corridor every successful $B42F emission
            // follows both mud checks. Count only newborn effects.
            foreach (var dust in game.Entities.OfType<X3DashDust>())
            {
                if (!dust.Alive || dust.FrameCounter != 0) continue;
                queries.Add(new(true, false, 0, 34));
                queries.Add(new(true, false, 0, 16));
            }
            if (old.State != PlayerState.JUMP && player.NormalJumping)
            {
                queries.Add(new(true, true, 0, -20));
                queries.Add(new(true, true, 6, -20));
                queries.Add(new(true, true, -6, -20));
            }
        }

        public SweepInput Project(SweepInput sweep)
        {
            var before = previous;
            var after = Snapshot(game);
            var contacts = new List<ContactInput>();
            var queries = new List<X3TerrainLookupClock>();
            void Contact(ushort page, ushort descriptor, byte reach, bool moving)
            {
                var old = before[page];
                var now = after[page];
                byte control = page == 0x09D8 ? (byte)128 : (byte)0;
                int x = now.Origin.X.Floor();
                int y = (moving ? old.Origin.Y + now.Speed : now.Origin.Y).Floor();
                byte[] body = new byte[48];
                void Put(int at, int value) => BinaryPrimitives.WriteUInt16LittleEndian(body.AsSpan(at), unchecked((ushort)value));
                Put(5, x);
                Put(8, y);
                body[17] = (byte)(now.Right ? 64 : 0);
                Put(28, -(now.Speed.RawValue >> 8));
                Put(32, descriptor);
                Put(34, old.Origin.X.Floor());
                Put(36, old.Origin.Y.Floor());
                if (page >= 0x1518)
                {
                    // A fresh recovery starts with the support bit.
                    // Its first air contact clears it until landing.
                    body[10] = 2;
                    body[11] = (byte)(old.Phase == 0 ? 2 : 0);
                    body[43] = (byte)(old.Age == 2 || old.Support > 0 ? 4 : 0);
                }
                body[47] = reach;
                var result = X3TerrainContactClock.Advance(page, body, control, image.AsSpan(6 * 0x8000, 0x8000),
                    Material.Value, queries.Add);
                Assert.Equal((now.Origin.X.Floor(), now.Origin.Y.Floor()), ((int)result.X, (int)result.Y));
                contacts.Add(new(page, body, control, result.X, result.Y, result.Flags));
                if (page == 0x09D8) ceiling = (result.Flags & 8) != 0;
            }

            PlayerQueries(before[0x09D8], queries);
            // The early pools run on the pickup visit. They resume
            // one visit after the player and camera leave the hold.
            if (!held)
            {
                foreach (var page in after.Keys.Where(p => p is >= 0x10D8 and < 0x1318).Order())
                {
                    // $01:A6B6 and the first $01:A72E read the origin.
                    // Later windup visits use the retained corner offsets.
                    if (!before.TryGetValue(page, out var old) || old.Age == 1)
                        queries.Add(new(true, false, 0, 0));
                    else if (old.Routine == 2 && old.Phase == 0)
                        queries.Add(new(true, false, 5, 5));
                    if (old.Routine != 2) continue;
                    ushort descriptor = old.Phase switch { 2 => 0xB9F4, 10 => 0xBA08, _ => 0xB9EA };
                    Contact(page, descriptor, 0, old.Phase < 6);
                }
                // $04:F104 follows the sparks' first motion.
                foreach (var shot in game.Entities.OfType<CrablasterShot>())
                    if (shot.Alive && !shot.MarkedToRemove && shot.Side != 0 && shot.FrameCounter > 1)
                        queries.Add(new(true, false, 0, 0));
                foreach (var (page, old) in before.Where(pair => pair.Key >= 0x1518).OrderBy(pair => pair.Key))
                {
                    // $01:D75A skips the apex. The first support
                    // transition still integrates the new speed.
                    if (!after.TryGetValue(page, out var now) || old.Age < 2 || old.Speed < 0 && now.Speed == 0) continue;
                    Contact(page, old.Phase != 0 ? (ushort)0xD4D5 : (ushort)0xD4CB,
                        old.Support == 0 ? (byte)0x24 : (byte)0, old.Support < 2);
                }
            }
            held = game.Freezing;
            if (held)
                after[0x09D8] = before[0x09D8];
            else
            {
                var old = before[0x09D8];
                var speed = after[0x09D8].Speed;
                bool dash = game.Player.Dashing || game.Player.PostDashing && old.State == PlayerState.DASH;
                // Takeoff and the immediate ceiling response keep Y.
                Contact(0x09D8, dash ? (ushort)0xB418 : (ushort)0xB404, speed == 0 ? (byte)0 : (byte)8,
                    speed >= 0 || old.Speed != 0 && !ceiling);
            }
            previous = after;

            var terrain = sweep.Terrain;
            Assert.NotNull(terrain);
            Assert.Equal(terrain.Queries, queries);
            Indexed += queries.Count(q => !q.Direct);
            Direct += queries.Count(q => q.Direct);
            terrain = terrain with { Queries = queries.ToArray() };
            if (contacts.Count == 0)
            {
                Assert.Null(terrain.Contacts);
                return sweep with { Terrain = terrain };
            }
            Assert.NotNull(terrain.Contacts);
            Assert.Equal(terrain.Contacts.Length, contacts.Count);
            for (int i = 0; i < contacts.Count; ++i)
            {
                var expected = terrain.Contacts[i];
                var actual = contacts[i];
                Assert.Equal((expected.Page, expected.Control, expected.X, expected.Y, expected.Flags),
                    (actual.Page, actual.Control, actual.X, actual.Y, actual.Flags));
                foreach (int offset in new[] { 5, 8, 28, 32, 34, 36 })
                    Assert.Equal(Word(expected.Actor, offset), Word(actual.Actor, offset));
                Assert.Equal(expected.Actor[17] & 64, actual.Actor[17]);
                Assert.Equal(expected.Actor[47], actual.Actor[47]);
            }
            Contacts += contacts.Count;
            return sweep with { Terrain = terrain with { Contacts = contacts.ToArray() } };
        }
    }
}
