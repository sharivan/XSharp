using System.IO.Compression;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.AxeMax;
using XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin;
using XSharp.Engine.Entities.Enemies.Flammingle;
using XSharp.Engine.Entities.Enemies.Snowball;
using XSharp.Engine.Entities.Enemies.SnowShooter;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Entities.Weapons;
using XSharp.Enemies.Common.Native;
using XSharp.Engine.Players;
using Xunit;
using static XSharp.Tests.X1PortReplay;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1PenguinEndingRouteTests
{
    private static void PlayerRecord(int t, ReadOnlySpan<byte> row, BaseEngine engine)
    {
        MotionRecord(t, row, engine);
        var p = engine.Player;
        Assert.Equal((t, row[0xBF8]), (t, (byte)(p.X1BusterPoseTimer ?? 0xFF)));

        // Control is shared with the panel. During crossing X retains the
        // outgoing air cell, including the request to close at the far edge.
        int action = p.CrossingBossDoor
            ? engine.Entities.OfType<BossDoor>().Single(d => d.State != BossDoorState.READY).State switch
            {
                BossDoorState.OPENING => 0x18,
                BossDoorState.OPEN when p.State == PlayerState.DOOR_HOLD => 0x18,
                BossDoorState.OPEN => 0x1C,
                BossDoorState.CLOSING => 0x1E,
                _ => throw new InvalidDataException()
            }
            : p.State switch
            {
                PlayerState.STAND => 0,
                PlayerState.PRE_WALK => 2,
                PlayerState.WALK => 4,
                PlayerState.JUMP or PlayerState.GOING_UP => 6,
                PlayerState.FALL => 8,
                PlayerState.LAND => 10,
                PlayerState.PRE_DASH or PlayerState.DASH => 20,
                _ => throw new InvalidDataException($"Unexpected state at {t}: {p.State}")
            };
        Assert.Equal((t, (int)row[0xBAA]), (t, action));
        var stand = p.X1StandPresentation;
        var air = p.X1AirPresentation;
        var land = p.X1LandingPresentation;
        var dash = p.HorizontalDashPresentation;
        byte? image = p.X1RequestPresentation?.Image ?? stand?.Image ?? air?.Image ?? land?.Image ?? dash?.Image;
        byte? ticks = p.X1MovementRequestTicks ?? stand?.Ticks ?? air?.Ticks ?? land?.Ticks ?? dash?.Ticks;
        if (image == null && p.X1WalkingPresentationIndex is int atlas)
        {
            ReadOnlySpan<int> frames = [0, 1, 3, 6, 9, 12, 14, 16, 19, 22];
            int index = frames.IndexOf(atlas);
            Assert.InRange(index, 0, frames.Length - 1);
            image = (byte)((p.Shooting ? 13 : 3) + index);
            ticks = p.X1WalkingPresentationTicks;
        }
        if (image == null && p.PreWalking)
        {
            image = 0x51;
            ticks = p.X1PreWalkTicks;
        }
        Assert.Equal((t, (byte?)row[0xBBF], (byte?)row[0xBBB]), (t, image, ticks));
    }

    private static int ActorRecords(int t, ReadOnlySpan<byte> row, BaseEngine engine)
    {
        // Read occupied slots, including uninitialized reservations,
        // independently from the expected occupancy bytes.
        var owners = new Dictionary<int, Entity>();
        foreach (var bank in engine.Entities.OfType<SnesObjectPoolController>())
        {
            if (bank.StartAddress is not (0xE68 or 0x1228 or 0x1428))
                continue;
            foreach (var actor in engine.Entities.OfType<Entity>())
                if ((actor.Alive || actor.Spawning || actor.MarkedToRemove) &&
                    bank.Pool.TryGetOwnedSlot(actor.Index, out var slot))
                    owners.Add(slot.Address, actor);
        }
        for (int k = 0xE68; k < 0x1628; k += 64)
        {
            Assert.Equal((t, k, row[k] != 0), (t, k, owners.TryGetValue(k, out var actor)));
            if (actor == null) continue;
            int id = actor switch
            {
                Flammingle => 4,
                Igloo => 0x57,
                SnowShooter => 0x53,
                Snowball => 0x54,
                SnowShooterShot => 0x23,
                BusterLemon lemon => lemon.DashLemon ? 6 : 0,
                BusterSemiCharged => 1,
                X1FullCharge => 3,
                _ => throw new InvalidDataException($"Unexpected owner at {t}, slot {k:X}: {actor.GetType()}")
            };
            Assert.Equal((t, k, (int)row[k + 10], row[k + 1] == 0), (t, k, id, actor.Spawning));
            Assert.Equal((t, k, Coordinate(row, k + 4), Coordinate(row, k + 7)),
                (t, k, actor.Origin.X.RawValue >> 8, actor.Origin.Y.RawValue >> 8));
            if (actor.Spawning) continue;
            if (actor is Sprite sprite)
                Assert.Equal((t, k, (row[k + 14] & 128) != 0), (t, k, sprite.Visible));
            switch (actor)
            {
                case Igloo hut:
                    var spawner = hut.OriginalSpawner;
                    Assert.Equal((t, k, row[k + 1], Word(row, k + 0x33), row[k + 0x35]),
                        (t, k, spawner.Phase, (int)spawner.Remaining, spawner.SpawnCounter));
                    break;
                case Flammingle bird:
                    Assert.Equal((t, k, row[k + 2]), (t, k, bird.OriginalControl.Phase));
                    CheckAnimation(t, k, row, bird.OriginalControl.Animation);
                    break;
                case SnowShooter shooter:
                    Assert.Equal((t, k, row[k + 1]), (t, k, shooter.OriginalControl.Phase));
                    CheckAnimation(t, k, row, shooter.OriginalControl.Animation);
                    break;
                case SnowShooterShot shot:
                    CheckAnimation(t, k, row, shot.OriginalControl.Animation);
                    break;
                case Snowball ball:
                    var b = ball.OriginalControl.Snapshot;
                    Assert.Equal((t, k, row[k + 1] == 4 ? 4 : row[k + 2], row[k + 23] & 127, row[k + 19]),
                        (t, k, (int)b.Phase, (int)b.Image, b.Remaining));
                    Assert.Equal((t, k, (short)Word(row, k + 26), (short)Word(row, k + 28)),
                        (t, k, b.Horizontal, b.Upward));
                    break;
            }
        }
        return owners.Count;
    }

    private static void CheckAnimation(int t, int k, ReadOnlySpan<byte> row, NativeSpriteAnimation animation) =>
        Assert.Equal((t, k, row[k + 23] & 127, row[k + 19], Word(row, k + 20)),
            (t, k, (int)animation.Frame, animation.Remaining, (int)animation.ScriptAddress));

    private static void CameraLimits(int t, ReadOnlySpan<byte> row, BaseEngine engine)
    {
        if (row[0x1E49] != 2) return; // The scroll work area is still being initialized.
        var follow = engine.Camera.FollowSnapshot;
        var request = engine.CameraConstraintsBox;
        Assert.Equal((t, Word(row, 0x1E5E), Word(row, 0x1E60), Word(row, 0x1E68), Word(row, 0x1E6E)),
            (t, request.Left.Floor(), request.Right.Floor() - 256, request.Top.Floor(), request.Bottom.Floor() - 224));
        Assert.Equal((t, Word(row, 0x1E56), Word(row, 0x1E58), Word(row, 0x1E5A), Word(row, 0x1E5C)),
            (t, follow.Left ?? request.Left.Floor(), follow.Right ?? request.Right.Floor() - 256,
                follow.Top?.Floor() ?? -1, (follow.Bottom?.Floor() ?? 0) - 224));
    }

    private static void CapsuleAction(int t, ReadOnlySpan<byte> row, BaseEngine engine)
    {
        PlayerState? expected = (row[0xBAA], row[0xBAB]) switch
        {
            (0x1E, 0) => PlayerState.CAPSULE_WAIT_REQUEST,
            (0x1E, 2) => PlayerState.CAPSULE_AIR_WAIT,
            (0x1E, 4) => PlayerState.CAPSULE_WAIT,
            (0x38, 0) => PlayerState.CAPSULE_CELEBRATION_REQUEST,
            (0x38, 1) => PlayerState.CAPSULE_CELEBRATION,
            _ => null
        };
        if (expected.HasValue)
            Assert.Equal((t, expected.Value), (t, engine.Player.State));
        else
            Assert.False(engine.Player.State is PlayerState.CAPSULE_WAIT_REQUEST or PlayerState.CAPSULE_AIR_WAIT or
                PlayerState.CAPSULE_WAIT or PlayerState.CAPSULE_CELEBRATION_REQUEST or PlayerState.CAPSULE_CELEBRATION,
                $"Capsule retained X at sample {t}");
    }

    [Fact]
    public void OccupiedCapsuleKeepsItsSlotAndAnimationThroughTheScriptedWalkout()
    {
        byte[] capture = Join(("penguin-stage-capsule", 1609));
        ArmorCapsule? body = null;
        Replay("capsule", capture, (t, engine) =>
        {
            body ??= Assert.Single(engine.Entities.OfType<ArmorCapsule>(), c => c.Game == OriginalGame.X1);
            var row = capture.AsSpan(t * Size, Size);
            CameraLimits(t, row, engine);
            CapsuleAction(t, row, engine);
            CapsuleRecord(t, body, row);
        }, capsule: true);
    }

    private static void CapsuleRecord(int t, ArmorCapsule body, ReadOnlySpan<byte> row)
    {
        const int k = 0xE68;
        Assert.True(body.Alive && !body.Spawning && !body.MarkedToRemove);
        Assert.Equal(k, body.CameraEventSlotAddress);
        Assert.Equal((t, Coordinate(row, k + 4), Coordinate(row, k + 7)),
            (t, body.Origin.X.RawValue >> 8, body.Origin.Y.RawValue >> 8));
        var state = body.X1ControlState!.Value;
        int code = state.Phase switch
        {
            X1ArmorCapsuleWorldControl.Phase.Idle => 2,
            X1ArmorCapsuleWorldControl.Phase.WaitForCamera or
                X1ArmorCapsuleWorldControl.Phase.OpeningStart or X1ArmorCapsuleWorldControl.Phase.Opening => 4,
            X1ArmorCapsuleWorldControl.Phase.Open => 6,
            X1ArmorCapsuleWorldControl.Phase.Acquiring or X1ArmorCapsuleWorldControl.Phase.WaitForDespawn => 8,
            _ => throw new InvalidDataException($"Unexpected capsule state at {t}")
        };
        int script = state.Animation switch { 0 => 0xB6E5, 1 => 0xB6F3, 2 => 0xB70A,
            _ => throw new InvalidDataException($"Unexpected capsule script at {t}") };
        Assert.Equal((t, (int)row[k + 2], Word(row, k + 20), (int)row[k + 19]),
            (t, code, script + 3 * state.Entry, (int)state.AnimationRemaining));
        Assert.Equal((t, (row[k + 14] & 128) != 0, row[k + 23] & 127),
            (t, body.Visible, body.CurrentAnimation!.CurrentFrame));
    }

    [Fact]
    public void OpeningAndCaveKeepBothClocksFromReady()
    {
        byte[] capture = Join(("penguin-stage-begin", 991), ("penguin-stage-cave", 2838));
        int retained = 0;
        Replay("opening", capture, (t, engine) =>
        {
            var row = capture.AsSpan(t * Size, Size);
            CameraLimits(t, row, engine);
            CapsuleAction(t, row, engine);
            // +$2D survives a placement without a horizontal probe. Compare
            // the selected slot, including offscreen visits and reuse.
            for (int k = 0xE68; k < 0x1228; k += 64)
            {
                // $81:D046 retires the target, but the pile still owns
                // the enemy record until the camera removes it.
                if (row[k] != 0 && row[k + 10] == 0x0B && row[k + 1] == 6)
                {
                    var axe = Assert.Single(engine.Entities.OfType<AxeMax>(),
                        a => a.Alive && !a.MarkedToRemove && a.CameraEventSlotAddress == k);
                    var state = JsonSerializer.SerializeToElement(MovieSceneActors.Describe(OriginalGame.X1, axe));
                    Assert.Equal(JsonValueKind.Object, state.ValueKind);
                    Assert.Equal((t, k, (int)row[k + 1], (int)row[k + 2], (int)row[k + 0x3B], (int)row[k + 11]),
                        (t, k, state.GetProperty("Phase").GetInt32(), state.GetProperty("Subphase").GetInt32(),
                            state.GetProperty("actionTimer").GetInt32(), state.GetProperty("regenerationTimer").GetInt32()));
                    Assert.Equal((row[k + 0x27] & 0x7F) << 16, state.GetProperty("bodyHealth").GetInt32());
                    var position = state.GetProperty("bodyPosition");
                    Assert.Equal((Coordinate(row, k + 4), Coordinate(row, k + 7)),
                        (position[0].GetInt32() >> 8, position[1].GetInt32() >> 8));
                    retained++;
                }
                if (row[k] == 0 || row[k + 1] == 0 || row[k + 10] != 0x15)
                    continue;
                var wheel = Assert.Single(engine.Entities.OfType<Spiky>(),
                    actor => actor.CameraEventSlotAddress == k && actor.Alive && !actor.MarkedToRemove);
                Assert.Equal((t, k, row[k + 0x2D]), (t, k, wheel.OriginalControl.Side));
                Assert.Equal((t, k, (row[k + 0x27] & 0x80) != 0), (t, k, wheel.HitMarker));
            }
        });
        Assert.Equal(285, retained);
    }

    private static void DashDust(int t, ReadOnlySpan<byte> row, BaseEngine engine)
    {
        // $80:D380 runs after the door and its blocking entry call.
        // The first resumed visit consumes the old speed and image once.
        var live = engine.Entities.OfType<X1DashDust>()
            .Where(dust => dust.Alive && !dust.MarkedToRemove).ToArray();
        int occupied = 0;
        for (int k = 0x1928; k < 0x1D08; k += 32)
        {
            if (row[k] == 0 || row[k + 10] != 0x31 || row[k + 11] != 0) continue;
            occupied++;
            var dust = Assert.Single(live, owner => 0x1928 + owner.NativeSlot * 32 == k);
            Assert.Equal((t, k, Coordinate(row, k + 4), Coordinate(row, k + 7)),
                (t, k, dust.Origin.X.RawValue >> 8, dust.Origin.Y.RawValue >> 8));
            Assert.Equal((t, k, (short)Word(row, k + 26), (short)Word(row, k + 28)),
                (t, k, dust.Velocity.X.RawValue >> 8, -(dust.Velocity.Y.RawValue >> 8)));
            Assert.Equal((t, k, row[k + 23] & 127, (int)row[k + 19], Word(row, k + 20), (row[k + 14] & 128) != 0),
                (t, k, dust.Image, dust.Remaining, dust.Cursor, dust.Visible));
        }
        Assert.Equal((t, occupied), (t, live.Length));
    }

    private static void PenguinChildren(int t, ReadOnlySpan<byte> row, BaseEngine engine)
    {
        // Both $1A subtypes share the eight hostile shot slots with $06.
        // Include reservations from the previous enemy pass.
        var live = engine.Entities.OfType<Sprite>().Where(s =>
            s is PenguinSnow or PenguinSculpture or PenguinIce &&
            (s.Spawning || s.Alive) && !s.MarkedToRemove).ToArray();
        int occupied = 0;
        for (int k = 0x1428; k < 0x1628; k += 64)
        {
            if (row[k] == 0 || row[k + 10] is not (6 or 0x1A)) continue;
            occupied++;
            var actor = Array.Find(live, s => s.CameraEventSlotAddress == k);
            Assert.True(actor != null, $"Unowned Penguin projectile at {t}, ${k:X4}, ID ${row[k + 10]:X2}");
            var pool = Assert.Single(engine.Entities.OfType<SnesObjectPoolController>(), p => p.StartAddress == 0x1428).Pool;
            Assert.True(pool.TryGetOwnedSlot(actor!.Index, out var slot));
            Assert.Equal(k, slot.Address);
            int selector = actor switch { PenguinSnow => 0x1A, PenguinSculpture => 0x11A, _ => 6 };
            Assert.Equal((t, k, (int)Word(row, k + 10)), (t, k, selector));
            Assert.Equal((t, k, row[k + 1] == 0), (t, k, actor.Spawning));
            Assert.Equal((t, k, Coordinate(row, k + 4), Coordinate(row, k + 7)),
                (t, k, actor.Origin.X.RawValue >> 8, actor.Origin.Y.RawValue >> 8));
            if (!actor.Spawning)
                Assert.Equal((t, k, (row[k + 14] & 128) != 0, (byte?)row[k + 18]),
                    (t, k, actor.Visible, actor.ReleasedQueue));
        }
        Assert.Equal((t, occupied), (t, live.Length));
    }

    private static void PenguinIceEffects(int t, ReadOnlySpan<byte> row, BaseEngine engine)
    {
        // $81:BE11 shares the same $08 record for the attached ice and
        // all four shards. A lower slot can still be pending for one visit.
        var live = engine.Entities.OfType<Sprite>().Where(sprite =>
            sprite is PenguinIceExplosionEffect or PenguinFrozenBlock &&
            (sprite.Alive || sprite.Spawning) && !sprite.MarkedToRemove).ToArray();
        int occupied = 0;
        for (int k = 0x1928; k < 0x1D08; k += 32)
        {
            if (row[k] == 0 || row[k + 10] != 8) continue;
            occupied++;
            var actor = live.SingleOrDefault(s => s is IX1SmallPoolEffect effect && 0x1928 + effect.NativeSlot * 32 == k);
            Assert.True(actor != null, $"Unowned ice effect at {t}, ${k:X4}, subtype {row[k + 11]}");
            var pool = Assert.Single(engine.Entities.OfType<SnesObjectPoolController>(), p => p.StartAddress == 0x1928).Pool;
            Assert.True(pool.TryGetOwnedSlot(actor!.Index, out var slot));
            Assert.Equal(k, slot.Address);
            Assert.Equal(Word(row, k + 10), pool.ReadRetainedWord(actor.Index, 10));
            Assert.Equal(Word(row, k + 12), pool.ReadRetainedWord(actor.Index, 12));
            Assert.Equal((t, k, Coordinate(row, k + 4), Coordinate(row, k + 7)),
                (t, k, actor.Origin.X.RawValue >> 8, actor.Origin.Y.RawValue >> 8));
            Assert.Equal((t, k, row[k + 1] == 0), (t, k, actor.Spawning));
            if (row[k + 11] == 0)
            {
                var block = Assert.IsType<PenguinFrozenBlock>(actor);
                Assert.Equal((t, k, Word(row, k + 26)), (t, k, block.Remaining));
            }
            else
            {
                var shard = Assert.IsType<PenguinIceExplosionEffect>(actor);
                Assert.Equal((t, k, (short)Word(row, k + 26), (short)Word(row, k + 28)),
                    (t, k, shard.Velocity.X.RawValue >> 8, -(shard.Velocity.Y.RawValue >> 8)));
            }
            if (!actor.Spawning)
            {
                Assert.Equal((t, k, (row[k + 14] & 128) != 0), (t, k, actor.Visible));
                for (int field = 17; field <= 24; field++)
                    Assert.Equal((t, k, field, row[k + field]), (t, k, field, pool.ReadRetainedByte(actor.Index, field)));
            }
        }
        Assert.Equal((t, occupied), (t, live.Length));
    }

    private static void SnowballFragments(int t, ReadOnlySpan<byte> row, BaseEngine engine)
    {
        // $87:E213 copies only integer pixels. Even hidden $2B fragments
        // own their record until the retirement test before movement.
        var live = engine.Entities.OfType<SnowballDebrisEffect>()
            .Where(piece => piece.Alive && !piece.MarkedToRemove).ToArray();
        int occupied = 0;
        for (int k = 0x1928; k < 0x1D08; k += 32)
        {
            if (row[k] == 0 || row[k + 10] != 0x2B || row[k + 22] != 0x8B) continue;
            occupied++;
            var actor = Assert.Single(live, piece => 0x1928 + piece.NativeSlot * 32 == k);
            var pool = Assert.Single(engine.Entities.OfType<SnesObjectPoolController>(), p => p.StartAddress == 0x1928).Pool;
            Assert.True(pool.TryGetOwnedSlot(actor.Index, out var slot), $"Unowned fragment at {t}, ${k:X4}");
            Assert.Equal(k, slot.Address);
            var state = actor.OriginalControl;
            Assert.Equal((t, k, Coordinate(row, k + 4), Coordinate(row, k + 7)),
                (t, k, actor.Origin.X.RawValue >> 8, actor.Origin.Y.RawValue >> 8));
            Assert.Equal((t, k, (short)Word(row, k + 26), (short)Word(row, k + 28)),
                (t, k, (short)(actor.Velocity.X.RawValue >> 8), (short)(-actor.Velocity.Y.RawValue >> 8)));
            Assert.Equal((t, k, row[k + 11], row[k + 16], (row[k + 14] & 128) != 0),
                (t, k, state.Parity, state.Tick, actor.Visible));
            Assert.Equal((t, k, row[k + 23] & 127, row[k + 19], Word(row, k + 20), row[k + 15]),
                (t, k, (int)state.Image, state.Remaining, (int)state.Script, state.Flags));
        }
        Assert.Equal((t, occupied), (t, live.Length));
    }

    private static void ReusedCapsuleSlot(int count, ReadOnlySpan<byte> row, BaseEngine engine)
    {
        // The original allocator writes integer pixels at +5 and +8.
        // Check both fractions even between successive live owners.
        const int k = 0xE68;
        var bank = Assert.Single(engine.Entities.OfType<SnesObjectPoolController>(), p => p.StartAddress == k).Pool;
        Assert.Equal((count, row[k] == 0), (count, bank.IsVacant(0)));
        if (row[k] == 0)
        {
            var vacant = bank.VacantRecord(0);
            Assert.Equal((count, row[k + 4], row[k + 7]), (count, vacant[4], vacant[7]));
            return;
        }
        var actor = Assert.Single(engine.Entities.OfType<Entity>(),
            a => bank.TryGetOwnedSlot(a.Index, out var slot) && slot.Address == k);
        int selector = actor switch
        {
            ArmorCapsule => 0x4D,
            Jamminger => 0x36,
            Flammingle => 4,
            ChillPenguin => 2,
            _ => throw new InvalidDataException($"Unexpected owner at {count}, slot {k:X}: {actor.GetType()}")
        };
        Assert.Equal((count, (int)row[k + 10], Coordinate(row, k + 4), Coordinate(row, k + 7)),
            (count, selector, actor.Origin.X.RawValue >> 8, actor.Origin.Y.RawValue >> 8));
    }

    private static void LeverRecord(int count, ReadOnlySpan<byte> row, BaseEngine engine)
    {
        // The item can be admitted in any free slot. Its phase-zero
        // image still belongs to the previous occupant.
        int expected = 0;
        for (int k = 0x1628; k < 0x1928; k += 48)
        {
            if (row[k] == 0 || row[k + 10] != 0x12) continue;
            expected++;
            var lever = Assert.Single(engine.Entities.OfType<PenguinLever>(), e => e.CameraEventSlotAddress == k);
            Assert.Equal((count, Coordinate(row, k + 4), Coordinate(row, k + 7)),
                (count, lever.Origin.X.RawValue >> 8, lever.Origin.Y.RawValue >> 8));
            Assert.Equal((count, (int)row[k + 1], row[k + 1] == 0), (count, lever.ItemPhase, lever.Spawning));
            Assert.Equal((count, row[k + 14] >= 128, (byte?)row[k + 18]), (count, lever.Visible, lever.ReleasedQueue));
            int boss = Word(row, k + 12);
            Assert.Single(engine.Entities.OfType<ChillPenguin>(), b => b.CameraEventSlotAddress == boss);
            if (lever.Spawning) continue;
            Assert.Equal((count, (int)row[k + 0x1A], row[k + 0x1B] != 0, (int)row[0x1F3F]),
                (count, lever.TravelTicks, lever.PullRequested, lever.StormTicks));
            Assert.Equal((count, (row[k + 0x11] & 64) != 0), (count, lever.Direction == Direction.RIGHT));
            Assert.Equal((0x67, 23, 0xD0A1, 4),
                ((int)row[k + 0x16], row[k + 0x17] & 127, Word(row, k + 0x14), (int)row[k + 0x13]));
            Assert.Equal(("Lever", 0), (lever.CurrentAnimation.Name, lever.CurrentAnimation.CurrentFrame));
        }
        Assert.Equal((count, expected), (count, engine.Entities.OfType<PenguinLever>()
            .Count(e => e.CameraEventSlotAddress != 0)));
    }

    [Fact]
    public void RideArmorThroughTheLastFrameOfTheVictoryFade()
    {
        byte[] capture = Join(("penguin-stage-post-capsule", 732), ("penguin-stage-ride-armor", 604),
            ("penguin-stage-ending", 838), ("penguin-fight", 3253));
        // The first cleared stage record precedes the weapon demonstration.
        // The 15 samples starting with that reset belong to the next scene.
        const int states = 5413;
        Assert.Equal(0, capture[states * Size + 0x1F26]);
        Array.Resize(ref capture, states * Size);
        Replay("ride", capture, (count, engine) =>
        {
            var row = capture.AsSpan(count * Size, Size);
            Assert.NotEqual(0, row[0x1F26]);
            ReusedCapsuleSlot(count, row, engine);
            SnowballFragments(count, row, engine);
            PenguinIceEffects(count, row, engine);
            PenguinChildren(count, row, engine);
            // Door release, four blocked displays, return and first new visits.
            if (count is >= 2510 and <= 2518)
                DashDust(count, row, engine);
            LeverRecord(count, row, engine);
            // Script dispatch and high-level movement are independent.
            // Holds belonging to a pickup or boss keep their own mapping.
            var scripted = engine.Player.X1ScriptedAction;
            bool expected = row[0xBAA] switch
            {
                0x1A or 0x1E => true,
                0x1C => row[0xBAB] == 2,
                0x18 => row[0xBAB] == 0,
                _ => false
            };
            Assert.Equal((count, expected), (count, scripted.HasValue));
            if (scripted is { } selected)
                Assert.Equal((count, row[0xBAA], row[0xBAB]), (count, selected.Action, selected.Step));
            Assert.Equal((count, row[0xBAA] == 0x2C), (count, engine.Player.State == PlayerState.RIDE_ARMOR));
            // $2F/01 is a one-visit enemy placement. The fixed vehicle
            // gets integer coordinates of its own on the following pass.
            if (count is >= 588 and <= 592)
            {
                const int slot = 0xF28;
                var armor = Assert.Single(engine.Entities.OfType<XSharp.Objects.X1.RideArmor>(),
                    a => a.NativeEventPlacement && a.ProximitySpawnOrigin.X.Floor() == 4608);
                var pool = Assert.Single(engine.Entities.OfType<SnesObjectPoolController>(),
                    c => c.StartAddress == 0xE68).Pool;
                Assert.Equal((count, row[slot] != 0), (count, pool.TryGetOwnedSlot(armor.Index, out var occupied)));
                if (count == 589)
                {
                    Assert.True(armor.Spawning);
                    Assert.Equal(slot, occupied.Address);
                    Assert.Equal(slot, armor.CameraEventSlotAddress);
                    Assert.Equal((Coordinate(row, slot + 4), Coordinate(row, slot + 7)),
                        (armor.Origin.X.RawValue >> 8, armor.Origin.Y.RawValue >> 8));
                }
                if (count >= 590)
                {
                    Assert.True(armor.Alive && !armor.Spawning);
                    Assert.Equal(0, armor.CameraEventSlotAddress);
                    Assert.Equal((Coordinate(row, 0xE1C), Coordinate(row, 0xE1F)),
                        (armor.Origin.X.RawValue >> 8, armor.Origin.Y.RawValue >> 8));
                    var free = pool.VacantRecord(3);
                    Assert.Equal(row.Slice(slot, 64).ToArray(), free.ToArray());
                }
            }
            if (count is >= 873 and <= 955)
            {
                Assert.False(engine.Player.Invincible);
                Assert.Equal((count, (int)row[0xC13]), (count, engine.Player.RemainingInvincibilityFrames));
            }
            if (count <= 35)
            {
                var body = Assert.Single(engine.Entities.OfType<ArmorCapsule>(), c => c.Game == OriginalGame.X1);
                if (count == 35)
                {
                    Assert.False(body.Alive && !body.MarkedToRemove);
                    Assert.Equal(0, row[0xE68]);
                }
                else
                {
                    Assert.Equal(X1ArmorCapsuleWorldControl.Phase.WaitForDespawn, body.X1ControlState?.Phase);
                    Assert.False(body.Acquiring || body.PlayerControlled);
                    Assert.Equal(0x10, row[0xE6B]);
                    CapsuleRecord(count, body, row);
                }
            }
            // The block requests a wait after movement. Only the next
            // player dispatch replaces the outgoing dash cell with idle.
            const int fightStart = 732 + 604 + 838;
            int fight = count - fightStart;
            // The reserved Heart Tank exposes the last drop's speed
            // before setup. $81:E9E8 clears it on the following visit.
            if (count is >= 955 and <= 957)
            {
                const int slot = 0x1658;
                var tank = Assert.Single(engine.Entities.OfType<XSharp.Engine.Entities.Items.HeartTank>(),
                    item => item.CameraEventSlotAddress == slot);
                Assert.Equal((count, (int)(short)Word(row, slot + 26), -(short)Word(row, slot + 28)),
                    (count, tank.Velocity.X.RawValue >> 8, tank.Velocity.Y.RawValue >> 8));
                Assert.Equal(row[slot + 1] == 0, tank.Spawning);
            }
            // $80:DD73 allocates type 0 placements in the same bank as
            // the drops. $84:A26F clears that bank on contact, then
            // $81:E757 revives just the current door at its old address.
            if (count is >= 81 and <= 2512)
            {
                for (int slot = 0x1628; slot <= 0x1688; slot += 0x60)
                {
                    var owner = engine.Entities.SingleOrDefault(e => e.CameraEventSlotAddress == slot);
                    Assert.Equal((count, slot, row[slot] != 0), (count, slot, owner != null));
                    if (owner == null)
                        continue;
                    Assert.Equal((count, Coordinate(row, slot + 4), Coordinate(row, slot + 7)),
                        (count, owner.Origin.X.RawValue >> 8, owner.Origin.Y.RawValue >> 8));
                    if (row[slot + 10] == 0)
                    {
                        var marker = Assert.IsType<X1StageSlotMarker>(owner);
                        Assert.Equal(Word(row, slot + 12), marker.EventLink);
                    }
                    else
                    {
                        var door = Assert.IsType<X1VerticalDoor>(owner);
                        Assert.Equal((count, row[slot + 1], row[slot + 11], Word(row, slot + 12)),
                            (count, (byte)door.Phase, door.Parameter, (int)door.EventLink));
                        Assert.Equal((count, row[slot + 1] == 0), (count, door.Spawning));
                    }
                    var bank = Assert.Single(engine.Entities.OfType<SnesObjectPoolController>(),
                        c => c.StartAddress == 0x1628).Pool;
                    foreach (int offset in new[] { 0x1A, 0x1C, 0x22, 0x24 })
                        Assert.Equal((count, slot, offset, Word(row, slot + offset)),
                            (count, slot, offset, (int)bank.ReadRetainedWord(owner.Index, offset)));
                }
            }
            // Type 2 records retain their reservation while $1F18 is
            // set. Scan the two locks, checkpoint and tile change together.
            if (count is >= 1843 and <= 2513)
            {
                for (int index = 0; index < 4; ++index)
                {
                    int address = 0x1D08 + 16 * index;
                    var owner = engine.Entities.SingleOrDefault(e => e.CameraEventSlotAddress == address);
                    Assert.Equal((count, address, row[address] != 0), (count, address, owner != null));
                    if (owner == null)
                        continue;
                    Assert.Equal((count, address, row[address + 1] == 0), (count, address, owner.Spawning));
                    if (index < 2)
                    {
                        var region = Assert.IsType<CameraLockTrigger>(owner);
                        Assert.Equal(row[address + 11], region.X1RegionIndex);
                    }
                    else if (index == 2)
                        Assert.IsType<CheckpointTriggerOnce>(owner);
                    else
                    {
                        var line = Assert.IsType<ChangeDynamicPropertyTrigger>(owner);
                        Assert.Equal((count, row[address + 1] != 0), (count, line.LastObservedSide(engine.Player).HasValue));
                    }
                }
            }
            // $84:AA15 records a clear before the departure request. It
            // preserves energy and the weapon X had selected at the time.
            var inventory = engine.GameManager.Context;
            bool cleared = (row[0x1F96] & 64) != 0;
            Assert.Equal((count, cleared), (count, inventory.WeaponEnergy.ContainsKey("shotgun_ice")));
            if (cleared)
            {
                Assert.Equal(0, inventory.WeaponEnergy["shotgun_ice"]);
                Assert.Null(inventory.SelectedWeaponId);
            }
            // $80:8995 waits until the countdown expires and changes
            // brightness once every two visits. Apply that limit only once.
            if (count >= 5320)
            {
                Assert.Equal((count, row[0xB3] & 15), (count, engine.GameplayBrightness));
                Assert.Equal(0, engine.FadingControl.FadingLevel.X);
            }
            if (fight is >= 1855 and <= 1976)
            {
                const int block = 0x1948;
                var owner = Assert.Single(engine.Entities.OfType<PenguinFrozenBlock>());
                bool attached = row[block] != 0 && row[block + 10] == 8 && row[block + 11] == 0;
                Assert.Equal((count, attached), (count, owner.Alive && !owner.MarkedToRemove));
                if (attached)
                    Assert.Equal((count, Word(row, block + 26)), (count, owner.Remaining));
            }
            if (fight is >= 1856 and < 1975)
            {
                Assert.True(engine.Player.InputLocked && engine.Player.Standing);
                Assert.Equal(PlayerState.TAKING_DAMAGE, engine.Player.ForcedStateException);
            }
            if (fight == 1856)
            {
                var dash = engine.Player.HorizontalDashPresentation;
                Assert.True(dash.HasValue);
                Assert.Equal((count, row[0xBBF], (byte?)row[0xBBB]), (count, dash.Value.Image, dash.Value.Ticks));
            }
            if (fight is >= 1857 and < 1975)
            {
                var idle = engine.Player.X1StandPresentation;
                Assert.True(idle.HasValue);
                Assert.Equal((count, row[0xBBF], row[0xBBB]), (count, idle.Value.Image, idle.Value.Ticks));
            }
        });
    }

    [Fact]
    public void EndingRunsFromTheInitialStateAndRawPadAlone()
    {
        using var stream = new GZipStream(File.OpenRead(Path.Combine(AppContext.BaseDirectory,
            "Fixtures/X1/penguin-ending.bin.gz")), CompressionMode.Decompress);
        var capture = new byte[839 * Size];
        stream.ReadExactly(capture);
        Assert.Equal(-1, stream.ReadByte());
        using var stage = new PackagedStage(originalSlots: true);
        var engine = Begin(stage, capture);
        var holds = new List<int>();
        int actors = 0;
        for (int t = 0; t < capture.Length / Size; t++)
        {
            var row = capture.AsSpan(t * Size, Size);
            var p = engine.Player;
            int last = p.X1LogicCounter;
            if (t > 0)
            {
                stage.Tick();
                if (p.X1LogicCounter == last)
                    holds.Add(t);
            }
            PlayerRecord(t, row, engine);
            actors += ActorRecords(t, row, engine);
        }
        Assert.Equal(new[] { 72, 286, 290, 292, 316, 371, 382, 527 }, holds);
        Assert.Equal(4326, actors);

        // Exercise a real retry independently of the captured inputs.
        engine.Demo.StopPlayback();
        var defeated = engine.Player;
        defeated.Lives = 1;
        defeated.Die();
        for (int i = 0; i < 640; i++)
        {
            stage.Tick();
            if (engine.Player is { Alive: true, PlayerSpawning: true }) break;
        }
        Assert.True(engine.Player.Alive && engine.Player.PlayerSpawning);
        Assert.Equal(2, engine.CurrentCheckpoint.Point);
        Assert.Equal(7552, engine.Player.Origin.X.Floor());
        Assert.Equal(256, engine.CurrentCheckpoint.CharacterPos.Y.Floor());
        Assert.Equal(264, engine.Player.Origin.Y.Floor()); // First eight-pixel teleport step.
        Assert.Equal(0, engine.Player.Lives);
        Assert.Equal(16, engine.Player.Health);
    }
}
