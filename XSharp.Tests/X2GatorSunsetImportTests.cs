using System.Buffers.Binary;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private PaletteAnimation WarmGatorSunset(bool bounded)
    {
        PrepareX2PaletteStage(bounded);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)8);
        Target().Origin = (128, 512);
        engine.Camera.SetOrigin(128, 640, false);
        engine.ForegroundPalette = engine.BackgroundPalette = new AnimationPalette();
        const string program = "animations/gator-sunset.json";
        using var package = ZipFile.OpenRead(Path.Combine(NativeLevelAnimationTests.Root,
            "XSharp.LevelSandbox/Assets/Levels/X2/08.xlevel"));
        var data = JsonSerializer.Deserialize<PaletteAnimationData>(package.GetEntry(program)!.Open())!;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(PaletteAnimation).AssemblyQualifiedName!] =
            new(typeof(PaletteAnimation)) { Called = true };
        var actor = engine.Entities.Create<PaletteAnimation>(new
        {
            Origin = new Vector(128, 656),
            Program = program,
            InitialDelay = 4800,
            UseControllerSlot = true
        }).Target;
        actor.Prepare(data);
        actor.Place(respawnable: false);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        Assert.True(actor.Alive);
        for (int i = 0; i < 41; i++) TickPalette(actor);
        Assert.Equal(-4759, actor.Remaining);
        return actor;
    }

    private static byte[] GatorSunsetSlot()
    {
        var ram = GatorReady();
        // $1D18+4..6 is placement data until $04:DDB0 initializes the timer.
        ram[0x1D18] = 1;
        GatorWord(ram, 0x1D1D, 128);
        GatorWord(ram, 0x1D20, 656);
        ram[0x1D22] = 0x12;
        return ram;
    }

    private string GatorColors()
    {
        Span<byte> bytes = stackalloc byte[64];
        for (int i = 0; i < 32; i++)
        {
            var color = engine.ForegroundPalette.GetColor(80 + i);
            ushort raw = (ushort)((color.R >> 3) | ((color.G >> 3) << 5) | ((color.B >> 3) << 10));
            BinaryPrimitives.WriteUInt16LittleEndian(bytes[(2 * i)..], raw);
        }
        return Convert.ToHexString(SHA256.HashData(bytes));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2GatorSunsetRewindsTheHostAndMatchesEveryObservedCountdownAndWrite(bool bounded)
    {
        var actor = WarmGatorSunset(bounded);
        var ram = GatorSunsetSlot();
        if (Environment.GetEnvironmentVariable("XSHARP_TEST_X2_MOVIES") is { Length: > 0 } root)
            ram = Bk2MovieFile.Read(Path.Combine(root, "Gator Capsule.bk2")).BizHawk!.LowRam.ToArray();
        engine.RestoreX2Palettes(ram, opening: true);
        Assert.Equal(-4800, actor.Remaining);
        Assert.Equal(bounded ? 0x1D18 : 0, actor.CameraEventSlotAddress);
        int ready = X2StageOpening.ReadRemaining(ram);
        for (int remaining = ready - 1; remaining >= -1; remaining--)
        {
            engine.AdvanceX2OpeningPalettes(remaining);
            Assert.Equal(-4800, actor.Remaining);
        }

        // docs/parity/gator-capsule-source.json. Hash $1D1C..1E from the
        // first initialized controller through the last input, inclusive.
        using var trace = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        Span<byte> record = stackalloc byte[3];
        var writes = new List<(int Frame, string Digest)>();
        for (int frame = ready + 1; frame <= 7395; frame++)
        {
            if (frame == ready + 2) engine.AdvanceX2OpeningPalettes(-2);
            else if (frame > ready + 2) TickPalette(actor);
            bool started = actor.Remaining > 0;
            int timer = started ? actor.Remaining - 1 : -actor.Remaining;
            BinaryPrimitives.WriteUInt16LittleEndian(record, checked((ushort)timer));
            record[2] = checked((byte)(2 * (actor.AnimationFrame + (started ? 1 : 0))));
            trace.AppendData(record);
            if (actor.Remaining == 1201) writes.Add((frame, GatorColors()));
        }
        Assert.Equal("A77504A4830D24A946B96E88F929EA2E8FEB69FAA6FA071ADBCA86E4AB10B424",
            Convert.ToHexString(trace.GetHashAndReset()));
        Assert.Equal(new[]
        {
            (4944, "45FC5238D0419BE0DF844E43F081157C1EA0C534388007FDFE1441876E60035D"),
            (6145, "9AC0005E3806EF256B9961ECD1AEA1C52DBCC46F9AE68F17F837E85594253443"),
            (7346, "A1DF602913FF776D80A2C040B1F4C74D1D0DE4749B5C0D62292CA1BA46F441E0")
        }, writes);
        if (!bounded) return;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1D18, 16, 16, OriginalGame.X2).Pool;
        Assert.Equal(15, pool.FreeCount);
        actor.Kill();
        Assert.Equal(16, pool.FreeCount);
    }

    [Theory]
    [InlineData(1, 0, -1, 0, 0)]
    [InlineData(0, 0, 0, 0, 1201)]
    [InlineData(0, 2, 1, 1, 1201)]
    [InlineData(1200, 4, 1201, 1, 1200)]
    public void X2GatorSunsetRestoresTheZeroBeforeDecrementBoundary(
        ushort timer, byte cursor, int before, int nextFrame, int after)
    {
        var actor = WarmGatorSunset(true);
        var ram = GatorSunsetSlot();
        ram[0x1D19] = 1;
        GatorWord(ram, 0x1D1C, timer);
        ram[0x1D1E] = cursor;
        ram[0x3A2] = 17;
        engine.RestoreX2Palettes(ram);
        Assert.Equal(new Vector(128, 656), actor.Origin);
        Assert.Equal(before, actor.Remaining);
        if (cursor > 0) Assert.Equal(136, engine.ForegroundPalette.GetColor(81).R);
        TickPalette(actor);
        Assert.Equal((nextFrame, after), (actor.AnimationFrame, actor.Remaining));
    }

    [Theory]
    [InlineData(4801, 0)]
    [InlineData(1201, 2)]
    [InlineData(100, 1)]
    [InlineData(100, 24)]
    public void X2GatorSunsetRejectsMalformedTimersAndDirectoryCursors(ushort timer, byte cursor)
    {
        var actor = WarmGatorSunset(true);
        var ram = GatorSunsetSlot();
        ram[0x1D19] = 1;
        GatorWord(ram, 0x1D1C, timer);
        ram[0x1D1E] = cursor;
        engine.RestoreX2Palettes(ram);
        Assert.Equal(-4759, actor.Remaining);
        Assert.Equal(0x1D18, actor.CameraEventSlotAddress);
    }
}
