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

    private static DemoMovie Inputs(byte[] capture)
    {
        // The raw NMI port, including held video samples, is independent
        // of mapping and task dispatch. Import only the initial state.
        var pad = new Keys[capture.Length / Size - 1];
        int previous = Word(capture, 0xA7);
        for (int i = 0; i < pad.Length; i++)
        {
            var row = capture.AsSpan((i + 1) * Size, Size);
            int raw = Word(row, 0xA7);
            Assert.Equal(0, row[0x1F48]);
            Assert.Equal(previous, Word(row, 0xA9));
            Assert.Equal(raw & ~previous, Word(row, 0xAB));
            pad[i] = Buttons(raw);
            previous = raw;
        }
        return new DemoMovie(pad)
        {
            Source = DemoSource.BizHawk,
            Start = DemoStart.CoreState,
            BizHawk = Start(OriginalGame.X1, capture.AsSpan(0, Size))
        };
    }

    private static void PlayerRecord(int t, ReadOnlySpan<byte> row, BaseEngine engine)
    {
        var p = engine.Player;
        Assert.Equal((t, (byte?)row[0xB9B], row[0xB9C]), (t, engine.Demo.X1TaskCounter, p.X1LogicCounter));
        Assert.Equal((t, Coordinate(row, 0xBAC), Coordinate(row, 0xBAF)),
            (t, p.Origin.X.RawValue >> 8, p.Origin.Y.RawValue >> 8));
        Assert.Equal((t, (int)(short)Word(row, 0xBC2), (int)(short)Word(row, 0xBC4)),
            (t, p.ControllerVelocity.X.RawValue >> 8, -p.ControllerVelocity.Y.RawValue >> 8));
        Assert.Equal((t, Word(row, 0x1E4D), Word(row, 0x1E50)),
            (t, engine.Camera.Left.Floor(), engine.Camera.Top.Floor()));
        Assert.Equal((t, Word(row, 0xBA6), (int)row[0xBCF]), (t, (int)engine.RNG.Value, p.Health.Floor()));
        var charge = p.X1BusterChargeState;
        Assert.Equal((t, row[0xC00], row[0xBFF], row[0xBF8]),
            (t, charge.Phase, charge.Countdown, (byte)(p.X1BusterPoseTimer ?? 0xFF)));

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

    [Fact]
    public void EndingRunsFromTheInitialStateAndRawPadAlone()
    {
        using var stream = new GZipStream(File.OpenRead(Path.Combine(AppContext.BaseDirectory,
            "Fixtures/X1/penguin-ending.bin.gz")), CompressionMode.Decompress);
        var capture = new byte[839 * Size];
        stream.ReadExactly(capture);
        Assert.Equal(-1, stream.ReadByte());
        var demo = Inputs(capture);
        using var stage = new PackagedStage(originalSlots: true);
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
    }
}
