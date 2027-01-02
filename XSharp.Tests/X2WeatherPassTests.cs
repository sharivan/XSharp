using System.Runtime.InteropServices;
using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Levels;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2WeatherPassTests
{
    private sealed class Sky : Entity, IX2SkyDisplay, IX2StormDisplay, IX2SpotlightColor
    {
        protected override Box GetHitbox() => Box.EMPTY_BOX;
        public byte? AlarmRed { get; set; }
        public X2SkyFrame? SkyFrame { get; set; }
        public X2StormFrame? StormFrame { get; set; }
    }

    [Theory]
    [InlineData("rain")]
    [InlineData("fog")]
    [InlineData("sun")]
    [InlineData("alarm")]
    public void NativeStageTransfersOneSamplePerConsolePixel(string climate)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX2((byte)(climate == "alarm" ? 5 : 2), 0, levelTest: true, variant: StageVariant.Original);
        var game = stage.Game;
        if (climate != "alarm") game.PrepareStormRain();
        Sky sky = game.Entities.Create<Sky>();
        if (climate == "alarm") sky.AlarmRed = 15;
        else if (climate == "rain") sky.StormFrame = new(13, 18, 12, false, 2);
        else sky.SkyFrame = new(climate == "fog", 9, 1, false, 27);
        sky.Spawn();
        game.CompleteGameplaySpawns();
        game.StageSize = (1024, 896);
        game.DrawScale = 4;
        bool fast = false;
        Mock.Get(game).Protected().SetupGet<bool>("UsesNativeStageSize").Returns(() => fast);
        var original = new List<int[]>();
        int read = 0, uploads = 0;
        void Read(ITexture texture, int[] pixels)
        {
            int scale = fast ? 1 : 4;
            Assert.Equal(256 * scale, texture.Width);
            Assert.Equal(224 * scale, texture.Height);
            // Identical console texels, including transparent holes and the
            // separate right-hand sample required by the heat shimmer.
            int width = texture.Width, height = texture.Height;
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    int value = (x / scale + y / scale * 17 + read * 13) & 255;
                    pixels[y * width + x] = value % 7 == 0 ? 0 : -16777216 | value * 0x10101;
                }
            read++;
        }
        void Upload(ITexture texture)
        {
            Assert.Equal(fast ? 256 : 1024, texture.Width);
            Assert.Equal(fast ? 224 : 896, texture.Height);
            var pixels = new int[texture.Width * texture.Height];
            var data = texture.LockRectangle();
            try
            {
                int width = texture.Width, height = texture.Height;
                for (int y = 0; y < height; y++)
                    Marshal.Copy(data.DataPointer + y * data.Pitch, pixels, y * width, width);
            }
            finally { texture.UnlockRectangle(); }
            if (!fast) original.Add(pixels);
            else
            {
                var baseline = original[uploads];
                for (int y = 0; y < 896; y++)
                    for (int x = 0; x < 1024; x++)
                        if (baseline[y * 1024 + x] != pixels[y / 4 * 256 + x / 4])
                            Assert.Fail($"Pass {uploads} differs at ({x},{y})");
            }
            uploads++;
        }

        void Render(int width, int height)
        {
            Mock.Get(game).SetupGet(g => g.ClientSize).Returns(new XSharp.Math.Geometry.Size2F(width, height));
            game.ConfigureStageScale(4);
            game.UpdateScale();
            Assert.Equal(fast ? 1 : 4, game.DrawScale.Floor());
            Assert.Equal((float)width, game.RenderRectangle.Width);
            Assert.Equal((float)height, game.RenderRectangle.Height);
            using var capture = new SnesPassCapture(game, game.StageSize.X.Floor(), game.StageSize.Y.Floor(), logicalTarget: true);
            capture.Read = Read;
            capture.Upload = Upload;
            Assert.True((bool)capture.Call("RenderStageColor", Color.Black)!);
        }

        Render(1024, 896);
        int baselineReads = read;
        Assert.NotEmpty(original);
        Assert.True(baselineReads >= original.Count);
        fast = true;
        foreach (var (width, height) in new[] { (256, 224), (1024, 896), (937, 701) })
        {
            read = uploads = 0;
            Render(width, height);
            Assert.Equal(baselineReads, read);
            Assert.Equal(original.Count, uploads);
        }
    }
}
