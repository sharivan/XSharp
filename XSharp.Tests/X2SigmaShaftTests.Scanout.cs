using System.Security.Cryptography;
using Moq;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Zero = XSharp.Bosses.X2.X2FinalZeroControl.Phase;

namespace XSharp.Tests;

public sealed partial class X2SigmaShaftTests
{
    [Theory]
    [InlineData("Walking", "167492979a187c67a3365c57ffd01b8c92f416a25cc4738017af930d33dfbcb8")]
    [InlineData("ShootWalking", "4ce639f030bd8a629aa76660dfd16c7fa50305089bde623505effba1ea1c1fa7")]
    public void BlueWalkingCellsMatchTheOriginalIndices(string name, string expected)
    {
        using var stage = new PackagedStage(true, keepFrames: true);
        stage.LoadX2(5, 0, variant: StageVariant.X2Final);
        for (int i = 0; i < 370; i++) stage.Tick();
        var game = stage.Game;
        var player = game.Player;
        var sequence = player.SpriteSheet.GetFrameSequence(name);
        var calls = Mock.Get(game).Invocations;
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        // Ten distinct images from $05:9609, right-facing, with the
        // dimensions before each tightly packed row-major index buffer.
        foreach (int index in new[] { 0, 1, 3, 6, 9, 12, 14, 16, 19, 22 })
        {
            calls.Clear();
            Assert.True(game.RenderPlayerArmor(player.CurrentAnimation, null!, sequence[index]));
            var draw = Assert.Single(calls, c => c.Method.Name == nameof(BaseEngine.RenderSprite));
            var image = Assert.IsType<LevelReaderTests.MemoryTexture>(draw.Arguments[0]);
            hash.AppendData(new byte[] { checked((byte)image.Width), checked((byte)image.Height) });
            for (int y = 0; y < image.Height; y++)
                hash.AppendData(image.Bytes, y * image.Pitch, image.Width);
        }
        Assert.Equal(expected, Convert.ToHexStringLower(hash.GetHashAndReset()));
    }

    [ShaftVideoFact]
    public void PackagedDispatchesProduceTheShaftFromReleaseThroughTheFinalPair()
    {
        string root = Environment.GetEnvironmentVariable("XSHARP_TEST_X2_SHAFT_VIDEO")!;
        byte[] index = File.ReadAllBytes(Path.Combine(root, "index.bin"));
        Assert.Equal("2fad8ceca25f79aa9256fc3273f3fcfc3b76d6890443e4e545312c5ef5440785",
            Convert.ToHexStringLower(SHA256.HashData(index)));

        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        var game = stage.Game;
        var raster = X2StageRaster.Attach(game);
        stage.LoadX2(5, 0, variant: StageVariant.X2Final);
        ((CampaignContext)game.GameManager.Context).ZeroParts = X2ZeroParts.All;
        var zero = Assert.Single(game.Entities.OfType<X2FinalZero>());
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        game.HealthCapacity = 16;
        using var pass = new SnesPassCapture(game, 256, 224, logicalTarget: true);
        raster.Connect(pass);
        // Select the room before the first object preload, as in the
        // controlled entry. Earlier rooms would start unrelated palette loops.
        game.Camera.LeftTop = (3584, 272);
        X2BossRoom.SetRoom(new Box(3584, 272, 256, 224));
        for (int i = 0; i < 370; i++) stage.Tick();
        Assert.Equal((3592, 447), (game.Player.PixelOrigin.X.Floor(), game.Player.PixelOrigin.Y.Floor()));

        void Draw(Keys input)
        {
            SkipDialogue(game);
            raster.Start();
            stage.TickAndRender(input);
        }
        for (int i = 0; i < 5000 && zero.Control.State != Zero.Done; i++)
            Draw(i < 42 ? Keys.RIGHT : Keys.NONE);
        Assert.Equal(Zero.Done, zero.Control.State);
        // One image per dispatch, displayed on the next NMI. The original
        // worker contributes another 31 displays with no controller visit.
        var mismatches = new List<int>();
        for (int d = 0; d <= 983; d++)
        {
            if (d > 0) Draw(d <= 52 ? Keys.RIGHT : Keys.NONE);
            int display = d + 1 + (d >= 796 ? 31 : 0);
            if (!SHA256.HashData(raster.Scanout()).AsSpan().SequenceEqual(index.AsSpan(display * 32, 32)))
                mismatches.Add(d);
        }
        Assert.True(mismatches.Count == 0,
            $"{mismatches.Count} of 984 dispatches differ, starting at {string.Join(", ", mismatches.Take(12))}.");
    }
}
