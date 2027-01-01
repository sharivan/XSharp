using System.Buffers.Binary;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Players;
using Xunit;
using Command = XSharp.Engine.Players.X3CapsuleDialogueTextControl.Command;
using Kind = XSharp.Engine.Players.X3CapsuleDialogueTextControl.CommandKind;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3CapsuleWindowDisplayTests
{
    [Fact]
    public void ASceneSaveBetweenPrintAndDisplayRetainsThePendingGlyphs()
    {
        using var stage = new PackagedStage(true, keepFrames: true);
        stage.LoadX3(4, 0);
        var game = stage.Game;
        MovieSceneTrace.WaitForStand(game, 1200);
        game.PrecacheEntityAssets<X3CapsuleDialogueHUD>();
        var hud = game.Entities.Create<X3CapsuleDialogueHUD>().Target;
        hud.CameraEventSlotAddress = 0x1818;
        hud.InitialMessageId = 13;
        hud.InputOverride = Keys.START;
        hud.Spawn();
        for (int i = 0; i < 120 && hud.TextState?.Phase != X3CapsuleDialogueTextControl.Phase.CharacterWait; i++)
        {
            stage.Tick();
            if (hud.WindowState?.HalfHeight == 1) Assert.False(hud.Visible);
            if (hud.WindowState?.HalfHeight == 2) Assert.True(hud.Visible);
        }
        Assert.Equal(X3CapsuleDialogueTextControl.Phase.CharacterWait, hud.TextState?.Phase);
        byte[] Draw()
        {
            var window = Assert.Single(game.Entities.OfType<X3CapsuleDialogueHUD>().Where(h => h.Alive));
            window.Render(game);
            return Assert.IsType<LevelReaderTests.MemoryTexture>(window.SpriteSheet.GetFrame(0).Texture).Bytes.ToArray();
        }
        var before = Draw();
        Assert.Equal(before, Draw());
        var host = (IDemoStateHost)game;
        var saved = host.CaptureDemoState();
        stage.Tick();
        var after = Draw();
        Assert.False(before.AsSpan().SequenceEqual(after));

        Assembly? ResolveHost(object? _, ResolveEventArgs e) =>
            e.Name == game.GetType().Assembly.FullName ? game.GetType().Assembly : null;
        AppDomain.CurrentDomain.AssemblyResolve += ResolveHost;
        try { host.RestoreDemoState(saved); }
        finally { AppDomain.CurrentDomain.AssemblyResolve -= ResolveHost; }
        Assert.Equal(before, Draw());
        stage.Tick();
        Assert.Equal(after, Draw());
    }

    [BizHawkCaptureTheory("XSHARP_TEST_X3_CAPTURES")]
    [InlineData("Catfish Stage (climbing to body armor)")]
    public void TheHudDrawsThePublishedWindowAndMessageAfterAdvancingTheScene(string title)
    {
        string root = Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CAPTURES")!, title);
        var movie = Bk2MovieFile.Read(Path.Combine(root, "recording.bk2"));
        var memory = File.ReadAllBytes(Path.Combine(root, "scene-memory.bin"));
        Assert.Equal("8CDC4C7D5EB87E242F32628E42290283900E7D37C261E7BA64A7DC842FAFBCDB",
            Convert.ToHexString(SHA256.HashData(memory)));
        using var stage = new PackagedStage(true, keepFrames: true);
        stage.LoadMovie(MovieSceneTrace.RequireStartup(movie));
        var game = stage.Game;
        MovieSceneTrace.WaitForStand(game, 1200);
        game.Demo.StartPartialPlayback(movie);
        try
        {
            var pixels = new uint[256 * 224];
            X3CapsuleDialogueCanvas? text = null;
            int examined = 0, shown = 0, tiles = 0, rows = 0;
            var masks = new List<int>();
            var glyphs = new List<int>();
            for (int n = 1; n <= movie.FrameCount; n++)
            {
                var previous = memory.AsSpan((n - 1) * 8192, 8192);
                var current = memory.AsSpan(n * 8192, 8192);
                if (current[0xC4] != 0)
                    stage.TickAndRender(Keys.NONE);
                else
                    game.AdvanceMovieLogic();
                Assert.Equal(n, game.Demo.Position);
                var hud = game.Entities.OfType<X3CapsuleDialogueHUD>().SingleOrDefault(e => e.Alive && !e.MarkedToRemove);
                if (current[0xC4] == 0)
                {
                    Assert.False(hud?.Visible == true);
                    continue;
                }
                Assert.NotNull(hud);
                Assert.Equal(0xC0, current[0xC4]);
                if (text == null)
                {
                    var data = X3CapsuleDialoguePresentation.Get(game);
                    text = new(data.Font, data.Palette);
                }
                examined++;
                var left = Edges(previous[0x8D1..], current, 0x26);
                var right = Edges(previous[0x8D8..], current, 0x27);
                var commands = new List<Command> { new(Kind.Scroll, 0, (ushort)(Word(previous[0xBF..]) + 1)) };
                for (int i = 0; i < previous[0xA5]; )
                {
                    var packet = previous[(0x600 + i)..];
                    Assert.Equal(0x80, packet[0]);
                    ushort address = Word(packet[1..]);
                    if (packet[3] == 2)
                    {
                        commands.Add(new(Kind.WriteTile, address, Word(packet[4..])));
                        tiles++;
                    }
                    else
                    {
                        Assert.Equal(64, packet[3]);
                        Assert.True(packet.Slice(4, 64).IndexOfAnyExcept((byte)0) < 0);
                        commands.Add(new(Kind.ClearRow, address, 0));
                        rows++;
                    }
                    i += packet[3] + 4;
                    Assert.True(i <= previous[0xA5]);
                }
                text.Apply(commands);
                text.Render(pixels);

                LevelReaderTests.MemoryTexture? texture = null;
                if (hud.Visible)
                {
                    shown++;
                    texture = Assert.IsType<LevelReaderTests.MemoryTexture>(hud.SpriteSheet.GetFrame(0).Texture);
                    Assert.Contains(Moq.Mock.Get(game).Invocations,
                        call => call.Method.Name == nameof(BaseEngine.RenderSprite) && ReferenceEquals(call.Arguments[0], texture));
                }
                bool maskError = false, glyphError = false;
                for (int y = 0; y < 224; y++)
                {
                    var line = texture == null ? default : MemoryMarshal.Cast<byte, uint>(texture.Bytes.AsSpan(y * texture.Pitch, 1024));
                    for (int x = 0; x < 256; x++)
                    {
                        uint actual = texture == null ? 0 : line[x];
                        bool inside = x >= left[y] && x <= right[y];
                        if ((actual != 0) != inside) maskError = true;
                        else if (inside)
                        {
                            uint expected = pixels[y * 256 + x];
                            if (actual != (expected == 0 ? 0xFF000000 : expected)) glyphError = true;
                        }
                    }
                }
                if (maskError) masks.Add(n);
                if (glyphError) glyphs.Add(n);
            }
            Assert.Equal((307, 305, 181, 32), (examined, shown, tiles, rows));
            Assert.True(masks.Count == 0 && glyphs.Count == 0,
                $"Mask errors {masks.Count} from {masks.FirstOrDefault()}, glyph errors {glyphs.Count} from {glyphs.FirstOrDefault()}.");
        }
        finally { game.Demo.StopPlayback(); }
    }

    private static ushort Word(ReadOnlySpan<byte> data) => BinaryPrimitives.ReadUInt16LittleEndian(data);

    private static byte[] Edges(ReadOnlySpan<byte> descriptor, ReadOnlySpan<byte> ram, byte register)
    {
        Assert.Equal((1, 0, register), (descriptor[0], descriptor[1], descriptor[2]));
        int index = Word(descriptor[3..]), line = 0;
        byte[] values = new byte[224];
        byte value = 0;
        while (ram[index] != 0)
        {
            int count = ram[index++];
            Assert.InRange(count, 1, 127);
            value = ram[index++];
            values.AsSpan(line, count).Fill(value);
            line += count;
        }
        values.AsSpan(line).Fill(value);
        return values;
    }
}
