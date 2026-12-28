using System.Buffers.Binary;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Flammingle;
using XSharp.Engine.Entities.Enemies.Snowball;
using XSharp.Engine.Entities.Enemies.SnowShooter;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Enemies.Common.Native;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1PenguinEndingRouteTests
{
    private const int Size = 8192;

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern BizHawkStart Start(OriginalGame game, ReadOnlySpan<byte> ram);

    private static int Word(ReadOnlySpan<byte> ram, int address) =>
        BinaryPrimitives.ReadUInt16LittleEndian(ram[address..]);

    private static int Coordinate(ReadOnlySpan<byte> ram, int address) =>
        (Word(ram, address + 1) << 8) | ram[address];

    private static Keys Buttons(int raw)
    {
        ReadOnlySpan<Keys> buttons = [Keys.RWS, Keys.LWS, Keys.WEAPON, Keys.DASH,
            Keys.RIGHT, Keys.LEFT, Keys.DOWN, Keys.UP, Keys.START, Keys.SELECT, Keys.SHOT, Keys.JUMP];
        Keys result = Keys.NONE;
        for (int i = 0; i < buttons.Length; i++)
            if ((raw & (16 << i)) != 0)
                result |= buttons[i];
        return result;
    }

    private static DemoMovie Inputs(byte[] capture, bool capsule)
    {
        // The raw NMI port, including held video samples, is independent
        // of mapping and task dispatch. Import only the initial state.
        var pad = new Keys[capture.Length / Size - 1];
        int previous = Word(capture, 0xA7), scripted = 0;
        bool locked = false;
        for (int i = 0; i < pad.Length; i++)
        {
            var row = capture.AsSpan((i + 1) * Size, Size);
            int raw = Word(row, 0xA7);
            bool script = row[0x1F48] != 0;
            Assert.Equal(script && !locked ? 0 : previous, Word(row, 0xA9));
            Assert.Equal(raw & ~Word(row, 0xA9), Word(row, 0xAB));
            if (script)
            {
                // The capsule clears the port after X has already moved.
                // Exercise one possible last input, then leave the host
                // neutral for the entire forced walk. No recorded script
                // direction is supplied to the player.
                Assert.True(capsule);
                pad[i] = locked ? Keys.NONE : Buttons(previous);
                scripted++;
            }
            else
                pad[i] = Buttons(raw);
            previous = raw;
            locked = script;
        }
        Assert.Equal(capsule ? 662 : 0, scripted);
        return new DemoMovie(pad)
        {
            Source = DemoSource.BizHawk,
            Start = DemoStart.CoreState,
            BizHawk = Start(OriginalGame.X1, capture.AsSpan(0, Size))
        };
    }

    private static void MotionRecord(int t, ReadOnlySpan<byte> row, BaseEngine engine)
    {
        var p = engine.Player;
        Assert.Equal((t, (byte?)row[0xB9B], row[0xB9C]), (t, engine.Demo.X1TaskCounter, p.X1LogicCounter));
        Assert.Equal((t, Coordinate(row, 0xBAC), Coordinate(row, 0xBAF)),
            (t, p.Origin.X.RawValue >> 8, p.Origin.Y.RawValue >> 8));
        Assert.Equal((t, (int)(short)Word(row, 0xBC2), (int)(short)Word(row, 0xBC4)),
            (t, p.ControllerVelocity.X.RawValue >> 8, -p.ControllerVelocity.Y.RawValue >> 8));
        Assert.Equal((t, (int)row[0x1F81]), (t, (int)engine.CurrentCheckpoint.Point));
        var charge = p.X1BusterChargeState;
        Assert.Equal((t, row[0xC00], row[0xBFF], row[0xC03], row[0xC02], row[0xC2A], (row[0xC2F] & 64) != 0),
            (t, charge.Phase, charge.Countdown, charge.PaletteLevel, charge.PaletteTimer, charge.PaletteIndex, charge.SoundActive));
        // READY begins with a zero-filled player. Only a live action bank
        // can use zero at +$6F to select the firing row.
        Assert.Equal((t, row[0xBA9] != 0 && row[0xC17] == 0), (t, p.Shooting));
        if (p.Shooting)
            Assert.Equal((t, row[0xBF8]), (t, (byte)(p.X1BusterPoseTimer ?? 0xFF)));
        var camera = engine.ObserveForegroundScroll();
        Assert.Equal((t, Word(row, 0x1E4D), Word(row, 0x1E50)),
            (t, camera.X.Floor(), camera.Y.Floor()));
        Assert.Equal((t, Word(row, 0xBA6), (int)row[0xBCF]), (t, (int)engine.RNG.Value, p.Health.Floor()));
    }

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

    private static BaseEngine Begin(PackagedStage stage, byte[] capture, bool capsule = false)
    {
        var demo = Inputs(capture, capsule);
        var engine = stage.Game;
        stage.LoadX1(demo.BizHawk!.Stage, capture[0x1F81]);
        int warmup = 0;
        while (engine.Player is not { Alive: true, PlayerSpawning: false, Standing: true })
        {
            Assert.True(++warmup < 600, "Level did not reach the playable state.");
            stage.Tick();
        }
        engine.Demo.StartPartialPlayback(demo);
        engine.UseX1TransferTiming = true;
        return engine;
    }

    private static byte[] Join(params (string Folder, int Inputs)[] clips)
    {
        // Captures from the same run share one complete 8 KiB sample.
        // Require byte identity at every splice, including unowned slots.
        var capture = new byte[(1 + clips.Sum(c => c.Inputs)) * Size];
        var initial = new byte[Size];
        int offset = 0;
        foreach (var (name, inputs) in clips)
        {
            var path = Path.Combine(NativeLevelAnimationTests.Root, "docs", "parity", name, "native", "scene.bin.gz");
            using var source = new GZipStream(File.OpenRead(path), CompressionMode.Decompress);
            source.ReadExactly(initial);
            if (offset == 0)
                initial.CopyTo(capture, 0);
            else
                Assert.True(initial.AsSpan().SequenceEqual(capture.AsSpan(offset, Size)), name);
            source.ReadExactly(capture.AsSpan(offset + Size, inputs * Size));
            Assert.Equal(-1, source.ReadByte());
            offset += inputs * Size;
        }
        return capture;
    }

    [Fact]
    public void OccupiedCapsuleKeepsItsSlotAndAnimationThroughTheScriptedWalkout()
    {
        byte[] capture = Join(("penguin-stage-capsule", 1609));
        using var stage = new PackagedStage(originalSlots: true);
        var engine = Begin(stage, capture, capsule: true);
        var body = Assert.Single(engine.Entities.OfType<ArmorCapsule>(), c => c.Game == OriginalGame.X1);
        for (int t = 0; t < capture.Length / Size; t++)
        {
            if (t != 0) stage.Tick();
            var row = capture.AsSpan(t * Size, Size);
            MotionRecord(t, row, engine);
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
    }

    [Fact]
    public void OpeningAndCaveKeepBothClocksFromReady()
    {
        byte[] capture = Join(("penguin-stage-begin", 991), ("penguin-stage-cave", 2838));
        using var stage = new PackagedStage(originalSlots: true);
        var engine = Begin(stage, capture);
        for (int t = 0; t < capture.Length / Size; t++)
        {
            if (t != 0) stage.Tick();
            MotionRecord(t, capture.AsSpan(t * Size, Size), engine);
        }
    }

    [Fact]
    public void RideArmorThroughTheLastFrameOfTheVictoryFade()
    {
        byte[] capture = Join(("penguin-stage-post-capsule", 732), ("penguin-stage-ride-armor", 604),
            ("penguin-stage-ending", 838), ("penguin-fight", 3253));
        using var stage = new PackagedStage(originalSlots: true);
        var engine = Begin(stage, capture);
        // The first cleared stage record precedes the weapon demonstration.
        // The 15 samples starting with that reset belong to the next scene.
        int count = 0;
        while (capture[count * Size + 0x1F26] != 0)
        {
            if (count != 0) stage.Tick();
            var row = capture.AsSpan(count * Size, Size);
            MotionRecord(count, row, engine);
            // The block requests a wait after movement. Only the next
            // player dispatch replaces the outgoing dash cell with idle.
            const int fightStart = 732 + 604 + 838;
            int fight = count - fightStart;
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
            count++;
        }
        Assert.Equal(5413, count);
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
