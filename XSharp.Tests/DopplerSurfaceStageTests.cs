using System.Runtime.InteropServices;
using System.Security.Cryptography;

using Moq;
using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class DopplerSurfaceStageTests
{
    private sealed class WithMap : FactAttribute
    {
        public WithMap()
        {
            if (!typeof(DopplerSurfaceStageTests).Assembly.GetManifestResourceNames().Contains("Objects/X3/DopplerRise.bin"))
                Skip = "Requires the final room and BG2 transfer.";
        }
    }

    [WithMap]
    public void TheAscentReplacesTheKaiserMapInTheUpperBackgroundPass()
    {
        using var stage = new PackagedStage(true);
        stage.LoadX3(13, 0, levelTest: true);
        var game = stage.Game;
        Assert.True(game.X3RiseAvailable);
        var event20 = game.Entities.Create<DopplerSigmaAscent>().Target;
        event20.NotifySpawn();
        event20.PostSpawn();
        Assert.True(event20.UpperBackgroundOverActors);
        var control = event20.Control;
        void Step(int cameraX = 1792) => control.Advance(cameraX, 1920, 2560, 2560);
        Step();
        var mock = Mock.Get(game);
        Box[] Draw(int layer)
        {
            mock.Invocations.Clear();
            game.World.RenderBackground(layer, event20);
            return mock.Invocations.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite))
                .Select(c => Assert.IsType<Box>(c.Arguments[3])).ToArray();
        }

        Assert.Empty(Draw(0));
        Assert.Empty(Draw(1));
        for (int i = 0; i < 199; i++) Step();
        Assert.Empty(Draw(1));
        Step();
        Vector start = game.WorldCameraLeftTop.RoundToFloor();
        Assert.Equal(new Box(start + (0, 223), 256, 88), Assert.Single(Draw(1)));
        for (int i = 200; i <= 248; i++) Step();
        Assert.Empty(Draw(0));
        Assert.Equal(new Box(start + (0, 176), 256, 88), Assert.Single(Draw(1)));
        var call = mock.Invocations.Single(c => c.Method.Name == nameof(BaseEngine.RenderSprite));
        var image = Assert.IsAssignableFrom<ITexture>(call.Arguments[0]);
        Assert.Same(game.BackgroundPalette, call.Arguments[1]);
        Assert.True(Enumerable.Range(113, 7).Select(game.BackgroundPalette.GetColor).Distinct().Count() > 1);
        Assert.Equal(Format.L8, image.Format);
        Assert.Equal((256, 88), (image.Width, image.Height));
        byte[] bytes = new byte[256 * 88];
        var pixels = image.LockRectangle();
        try
        {
            for (int i = 0; i < 88; i++)
                Marshal.Copy(IntPtr.Add(pixels.DataPointer, i * pixels.Pitch), bytes, i * 256, 256);
        }
        finally { image.UnlockRectangle(); }
        Assert.Equal("9FE62BBC65FBC7874F8320F330DB3C25B46748C8A196A1C57562E950A3AB183D",
            Convert.ToHexString(SHA256.HashData(bytes)));
        game.World.BackgroundLayout.UpLayerVisible = false;
        Assert.Empty(Draw(1));
        game.World.BackgroundLayout.UpLayerVisible = true;
        Step(1810);
        var wraps = Draw(1);
        Assert.Equal(2, wraps.Length);
        Assert.Equal(new Box(start + (-18, 176), 256, 88), wraps[0]);
        Assert.Equal(new Box(start + (238, 176), 256, 88), wraps[1]);
    }
}
