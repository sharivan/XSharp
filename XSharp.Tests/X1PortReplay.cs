using System.Buffers.Binary;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

// Replay the controller port recovered from small X1 WRAM captures. This
// exercises the normal engine update without claiming a complete BK2 input log.
internal static class X1PortReplay
{
    internal const int Size = 8192;

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern BizHawkStart Start(OriginalGame game, ReadOnlySpan<byte> ram);

    internal static int Word(ReadOnlySpan<byte> ram, int address) =>
        BinaryPrimitives.ReadUInt16LittleEndian(ram[address..]);

    internal static int Coordinate(ReadOnlySpan<byte> ram, int address) =>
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

    internal static DemoMovie Inputs(byte[] capture, bool capsule)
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

    internal static void MotionRecord(int t, ReadOnlySpan<byte> row, BaseEngine engine)
    {
        var p = engine.Player;
        if (row[0xBA9] == 2)
        {
            Assert.Equal((t, row[0xBB9] >> 4 & 3), (t, p.Layer + 2));
            Assert.Same(p, engine.GetSprites(p.Layer)[p.Priority]);
        }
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

    internal static BaseEngine Begin(PackagedStage stage, byte[] capture) =>
        Begin(stage, Inputs(capture, false), capture[0x1F81], levelTest: false);

    internal static BaseEngine Begin(PackagedStage stage, DemoMovie demo, ushort checkpoint, bool levelTest,
        Action<BaseEngine, BizHawkStart>? configure = null)
    {
        var engine = stage.Game;
        stage.LoadX1(demo.BizHawk!.Stage, checkpoint, levelTest);
        int warmup = 0;
        while (engine.Player is not { Alive: true, PlayerSpawning: false, Standing: true })
        {
            Assert.True(++warmup < 600, "Level did not reach the playable state.");
            stage.Tick();
        }
        configure?.Invoke(engine, demo.BizHawk!);
        engine.Demo.StartPartialPlayback(demo);
        engine.UseX1TransferTiming = true;
        return engine;
    }

    internal static void Replay(string route, byte[] capture, Action<int, BaseEngine>? check = null,
        bool capsule = false, Action<BaseEngine, BizHawkStart>? configure = null)
    {
        var demo = Inputs(capture, capsule);
        using var stage = new PackagedStage(originalSlots: true);
        var engine = Begin(stage, demo, capture[0x1F81], levelTest: true, configure);
        int samples = 0;
        void Observe(int t)
        {
            Assert.Equal(samples++, t);
            MotionRecord(t, capture.AsSpan(t * Size, Size), engine);
            check?.Invoke(t, engine);
        }

        Observe(0);
        var folder = Environment.GetEnvironmentVariable("XSHARP_TEST_X1_PORT_DIR");
        if (string.IsNullOrEmpty(folder))
        {
            for (int t = 1; t <= demo.FrameCount; t++)
            {
                stage.Tick();
                Observe(t);
            }
        }
        else
        {
            // Export a diagnostic for the shared offline readers. Its hash
            // identifies the uncompressed WRAM samples. It is not a BK2.
            string path = Path.Combine(folder, route + ".jsonl.gz");
            using var file = File.Open(path, FileMode.CreateNew, FileAccess.Write);
            using var output = new GZipStream(file, CompressionLevel.Fastest);
            void AfterInput(DemoFrame sample) => Observe(sample.MovieFrame + 1);
            engine.DemoFrameCompleted += AfterInput;
            try
            {
                string digest = Convert.ToHexStringLower(SHA256.HashData(capture));
                Assert.Equal(capture.Length / Size, MovieSceneTrace.WriteFrames(engine, demo, digest, output));
            }
            finally
            {
                engine.DemoFrameCompleted -= AfterInput;
            }
        }
        Assert.Equal(capture.Length / Size, samples);
    }

    internal static byte[] Join(params (string Folder, int Inputs)[] clips)
    {
        // Captures from the same run share one complete 8 KiB sample.
        // Require byte identity at every splice, including unowned slots.
        var capture = new byte[(1 + clips.Sum(c => c.Inputs)) * Size];
        var initial = new byte[Size];
        int offset = 0;
        foreach (var (name, inputs) in clips)
        {
            var path = Path.Combine(NativeLevelAnimationTests.Root, "docs", "parity", name,
                name == "x1-collision-regression" ? "native-scene.bin.gz" : "native/scene.bin.gz");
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
}
