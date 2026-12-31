using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.Json;
using Moq;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Enemies.X3;
using XSharp.Graphics;
using Xunit;
using Matrix = XSharp.Math.Geometry.Matrix;
using Texture = XSharp.Tests.LevelReaderTests.MemoryTexture;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3ZeroCellStageTests
{
    private sealed record Capture(string Body, string Blade, long Opaque, string[][] Frames);
    private static Capture Read([CallerFilePath] string file = "")
    {
        var path = Path.Combine(Path.GetDirectoryName(file)!, "..", "docs", "parity", "cloud-reviews",
            "b445-zero-cells.json");
        return JsonSerializer.Deserialize<Capture>(File.ReadAllBytes(path),
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase })!;
    }

    internal static Player Start(PackagedStage stage, bool right)
    {
        X3MacStageTests.Arrival(stage);
        var game = stage.Game;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        var owner = Assert.Single(game.Entities.OfType<X3CameraBoundsController>());
        var player = game.Player;
        player.Invincible = true;
        Assert.True(player.TryLockSceneInput(owner));
        Assert.True(player.TryEnterX3IntroZero(owner, player.PixelOrigin));
        game.Entities.Create<X3ZeroPresentation>().Target.Start(player);
        player.ReleaseSceneInput(owner);
        for (int i = 0; i < 10; i++) stage.Tick();
        Assert.True(player.PlayingX3Zero && player.Landed);
        player.Direction = right ? Direction.RIGHT : Direction.LEFT;
        return player;
    }

    internal static byte[] IndexedView(SpriteSheet.Frame frame, bool right)
    {
        var art = Assert.IsType<Texture>(frame.Texture);
        Assert.Equal(Format.L8, art.Format);
        var plane = new byte[128 * 128];
        for (int v = 0; v < art.Height; v++)
        for (int u = 0; u < art.Width; u++)
        {
            int x = u + frame.BoundingBox.Left.Floor();
            int y = v + frame.BoundingBox.Top.Floor();
            if (!right) x = -x - 1;
            plane[(64 + y) * 128 + 64 + x] = art.Bytes[v * art.Pitch + u];
        }
        return plane;
    }

    [MacRoomFact]
    public void EveryBodyAndBladeCellRetainsTheOriginalOpaquePixelsAndPivot()
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        Start(stage, true);
        var expected = Read();
        Assert.Equal(140, expected.Frames.Length);
        long count = 0;
        var differences = new List<int>();
        for (int index = 0; index < 140; index++)
        {
            bool blade = index >= 126;
            string name = blade ? Player.X3ZeroBladeSheet : Player.X3ZeroBodySheet;
            var frames = stage.Game.GetSpriteSheetByName(name).GetFrameSequence("Original");
            Assert.Equal(blade ? 14 : 126, frames.Count);
            var frame = frames[blade ? index - 126 : index];
            for (int right = 0; right <= 1; right++)
            {
                var plane = IndexedView(frame, right != 0);
                count += plane.Count(b => b != 0);
                if (expected.Frames[index][right] != Convert.ToHexString(SHA256.HashData(plane)))
                    differences.Add(2 * index + right);
            }
        }
        Assert.Equal(expected.Opaque, count);
        Assert.True(differences.Count == 0, $"{differences.Count} mismatched views. Indices = {string.Join(',', differences)}");
    }

    [MacRoomFact]
    public void ThePlayerAndBladeUseTheSeparateRowsSelectedByTheActiveCharacter()
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        Start(stage, true);
        var reference = Read();
        Check("ZeroBody", Player.X3ZeroBodySheet, reference.Body);
        Check("ZeroBlade", Player.X3ZeroBladeSheet, reference.Blade);

        void Check(string asset, string sheet, string digest)
        {
            using var stream = typeof(Mac).Assembly.GetManifestResourceStream($"Objects/X3/{asset}.bin");
            Assert.NotNull(stream);
            Assert.Equal(digest, Convert.ToHexString(SHA256.HashData(stream)));
            stream.Position = 2;
            using var reader = new BinaryReader(stream);
            var colors = stage.Game.GetPaletteByName(sheet);
            for (int i = 1; i < 16; i++)
            {
                var c = colors.GetColor(i);
                Assert.Equal(reader.ReadUInt16() & 0x7FFF, (c.R >> 3) | (c.G >> 3) << 5 | (c.B >> 3) << 10);
            }
        }
    }

    [ZeroShotTheory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void TheStoredSaberDrawsThroughRecoveryAndReleasesAfterTheLastCell(bool air, bool right)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        var player = Start(stage, right);
        var game = stage.Game;
        var renderer = Mock.Get(game);
        var body = game.GetSpriteSheetByName(Player.X3ZeroBodySheet).GetFrameSequence("Original");
        var blade = game.GetSpriteSheetByName(Player.X3ZeroBladeSheet).GetFrameSequence("Original");
        for (int n = 0; n < 211; n++) stage.Tick(Keys.SHOT);
        for (int n = 0; n < 60; n++)
            stage.Tick(n == 8 ? Keys.SHOT : air && n >= 58 ? Keys.JUMP : Keys.NONE);
        Assert.Equal(2, player.NativeBusterChargeState.SaberStored);
        int x = player.PixelOrigin.X.Floor();
        int emit = air ? 8 : 7;
        int last = air ? 47 : 44;
        for (int visit = 1; visit <= last; visit++)
        {
            stage.TickAndRender((visit == 1 ? Keys.SHOT : Keys.NONE) | (air ? Keys.JUMP : Keys.NONE));
            int tick = visit - (air ? 1 : 0);
            int image = tick switch
            {
                < 3 => 0, < 6 => 1, < 9 => 2, < 12 => 3, < 15 => 4, < 21 => 5,
                < 37 => 6, < 40 => 4, _ => visit < last - 1 ? 1 : 0
            };
            // In this jump the floor bit is set on visit 43. The change
            // back to the grounded $4B page uses the next visit.
            if (air && visit <= 43) image += 7;
            Assert.Equal((byte?)image, player.X3ZeroSaberImage);
            Assert.Equal(x, player.PixelOrigin.X.Floor());
            Assert.Equal(visit < last, player.SaberSlashing);
            var calls = renderer.Invocations.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite)).ToArray();
            var playerDraw = Assert.Single(calls, c => ReferenceEquals(c.Arguments[0], body[112 + image].Texture));
            Assert.Same(game.GetPaletteByName(Player.X3ZeroBodySheet), playerDraw.Arguments[1]);
            Assert.Equal(right ? 1f : -1f, Assert.IsType<Matrix>(playerDraw.Arguments[4]).M11);

            int age = visit - emit;
            var active = game.Entities.OfType<X3SaberWeapon>().Where(w => w.Alive && w.Visible && !w.MarkedToRemove);
            if (age is < 0 or >= 24)
            {
                Assert.Empty(active);
                continue;
            }
            var sword = Assert.Single(active);
            Assert.False(sword.Wave);
            Assert.Equal(player.PixelOrigin, sword.PixelOrigin);
            Assert.Equal((byte?)2, sword.OriginalObjectPriority);
            Assert.Equal((byte?)3, sword.OriginalObjectPalette);
            Assert.Equal((byte?)0, sword.ReleasedQueue);
            int k = Array.FindLastIndex(new[] { 0, 2, 5, 8, 11, 18, 21 }, first => first <= age);
            var texture = blade[(air ? 7 : 0) + k].Texture;
            var weaponDraw = Assert.Single(calls, c => ReferenceEquals(c.Arguments[0], texture));
            Assert.Same(game.GetPaletteByName(Player.X3ZeroBladeSheet), weaponDraw.Arguments[1]);
            Assert.Equal(right ? 1f : -1f, Assert.IsType<Matrix>(weaponDraw.Arguments[4]).M11);
            Assert.True(Array.IndexOf(calls, playerDraw) < Array.IndexOf(calls, weaponDraw));
        }
        stage.Tick();
        Assert.Null(player.X3ZeroSaberImage);
        Assert.False(player.SaberSlashing);
        Assert.Equal(0, player.NativeBusterChargeState.SaberStored);
    }
}
