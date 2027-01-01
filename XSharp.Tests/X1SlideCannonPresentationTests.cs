using System.Security.Cryptography;
using Moq;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Graphics;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1SlideCannonPresentationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CannonAndDeckUseBothRowsOfTheScatteredTransfer(bool deck)
    {
        var definition = deck ? SlideCannonBase.Data : SlideCannon.Data;
        var frames = definition.Art.Frames;
        Assert.Equal(10, frames.Length);
        using var texture = new LevelReaderTests.MemoryTexture(640, 64, Format.A8R8G8B8);
        Array.Fill(texture.Bytes, (byte)0xAD);
        definition.PrepareTexture!(texture);
        using var digest = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach (var frame in frames)
        {
            for (int y = 0; y < frame.Height; y++)
                digest.AppendData(texture.Bytes, (frame.Top + y) * texture.Pitch + frame.Left * 4, frame.Width * 4);
        }

        // Independent BGRA composition of $69 with the $86:F45E layout.
        Assert.Equal("827014409B22819E253AAAD07464325A1A445983E326AA3BD509E39E7F945950",
            Convert.ToHexString(digest.GetHashAndReset()));
        for (int y = 0; y < texture.Height; y++)
            Assert.Equal(0xAD, texture.Bytes[(y + 1) * texture.Pitch - 1]);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void RightFacingSlideCannonAdvancesFromBehindTheTowerWall(bool withMask)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX1(7, 0);
        var game = stage.Game;
        var player = game.Player;
        for (int i = 0; i < 500 && (!player.Alive || player.PlayerSpawning || player.InputLocked); i++)
            stage.Tick();
        for (int i = 0; i < 120; i++) stage.Tick();
        game.Camera.FocusOn = null!;
        game.Camera.NoConstraints = true;
        game.Camera.StopMoving();
        game.Camera.LeftTop = (1520, 1296);
        player.NoClip = player.Invincible = true;
        player.Origin = (1640, 1380);
        game.Entities.OfType<CameraEventSpawner>().Single().RestartScan();
        game.CompleteGameplaySpawns();
        var renderer = Mock.Get(game);
        renderer.Setup(t => t.TryRenderRegion(It.IsAny<ITexture>(), It.IsAny<Palette>(),
            It.IsAny<FadingControl>(), It.IsAny<Box>(), It.IsAny<Vector>(),
            It.IsAny<XSharp.Math.Geometry.Matrix>())).Returns(true);
        for (int t = 0; t <= 170; t++)
        {
            stage.Tick();
            if (t is not (5 or 156 or 170)) continue;
            var gun = Assert.Single(game.Entities.OfType<SlideCannon>(), e => e.Alive && e.Origin.Y == 1332);
            var deck = Assert.Single(game.Entities.OfType<SlideCannonBase>(), e => e.Alive && e.Origin.Y == 1348);
            Assert.Equal(t == 5 ? 1516 : t == 156 ? 1581 : 1584, gun.Origin.X.Floor());
            Assert.Equal(gun.Origin + (16, 16), deck.Origin);
            Assert.Equal(0, gun.Layer);
            Assert.Equal(0, deck.Layer);
            if (!withMask && t == 5)
            {
                Assert.Single(game.Entities.OfType<SlideCannonAnchor>(), a => a.Alive && a.Origin.Y == 1340).Kill();
                Draw(gun, 32);
                Draw(deck, 64);
                return;
            }
            Draw(gun, t == 5 ? 0 : t == 156 ? 29 : 32);
            Draw(deck, t == 5 ? 0 : t == 156 ? 61 : 64);
        }

        void Draw(SlideCannonPart part, int visibleWidth)
        {
            Assert.Equal((byte)2, part.OriginalObjectPriority);
            var calls = renderer.Invocations;
            calls.Clear();
            part.Render(null!);
            var regions = calls.Where(c => c.Method.Name == nameof(BaseEngine.TryRenderRegion)).ToArray();
            var full = calls.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite)).ToArray();
            if (visibleWidth == part.CurrentAnimation.CurrentFrameBoundingBox.Width)
                Assert.NotEmpty(full);
            else
                Assert.Empty(full);
            if (visibleWidth is 29 or 61)
                Assert.Equal(new Box(0, 0, visibleWidth, 16), (Box)Assert.Single(regions).Arguments[3]);
            else
                Assert.Empty(regions);
        }
    }
}
