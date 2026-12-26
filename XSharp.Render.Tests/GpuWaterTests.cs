using System.Runtime.InteropServices;
using XSharp.Engine;
using XSharp.Graphics.Snes;
using XSharp.Rendering;
using Xunit;
using static SDL2.SDL;
using Color = XSharp.Graphics.Color;
using Rectangle = System.Drawing.Rectangle;

namespace XSharp.Render.Tests;

public partial class RenderTests
{
    [Theory]
    [InlineData("direct3d11", 32, 32)]
    [InlineData("direct3d11", 57, 43)]
    [InlineData("opengl", 32, 32)]
    [InlineData("opengl", 57, 43)]
    public void WaterLookupClipsActorsAndWorldWithoutReadingOrRecoloringTheHud(string driver, int width, int height)
    {
        WithDevice(driver, device =>
        {
            Assert.True(device.SupportsColorLookup);
            using var stage = device.CreateTexture(width, height, target: true);
            using var scratch = device.CreateTexture(width, height, target: true);
            var original = new int[width * height];
            for (int i = 0; i < original.Length; i++)
            {
                // A vertical actor straddling the surface, over a world with every alpha value.
                original[i] = i % width is >= 14 and < 18
                    ? new Color(249, 122, 39).ToBgra()
                    : new Color(i & 255, (i * 17) & 255, (i * 31) & 255, (i * 19) & 255).ToBgra();
            }

            var wet = new Rectangle(3, 11, width - 7, height - 15);
            var hud = new Rectangle(15, 13, 2, 4);
            var hudColor = new Color(91, 199, 253);
            var hudVertices = new[]
            {
                SdlRenderDevice.Vertex(hud.Left, hud.Top, 0, 0, hudColor),
                SdlRenderDevice.Vertex(hud.Right, hud.Top, 0, 0, hudColor),
                SdlRenderDevice.Vertex(hud.Right, hud.Bottom, 0, 0, hudColor),
                SdlRenderDevice.Vertex(hud.Left, hud.Top, 0, 0, hudColor),
                SdlRenderDevice.Vertex(hud.Right, hud.Bottom, 0, 0, hudColor),
                SdlRenderDevice.Vertex(hud.Left, hud.Bottom, 0, 0, hudColor)
            };

            long reads = device.RenderTargetReadbackCount, created = device.TextureCreationCount;
            long lookups = device.ColorLookupDrawCount;
            SnesWaterColor[] frames =
            [
                new(new Color(40, 88, 168)),
                BaseEngine.SurfaceRow(2, new Color(16, 48, 80), new Color(0, 16, 48), new Color(48, 184, 240)),
                new(new Color(0, 16, 48))
            ];
            foreach (var tone in frames)
            {
                device.SetTarget(scratch);
                device.Clear(Color.Red);
                var data = stage.LockRectangle(discard: true);
                try { Marshal.Copy(original, 0, data.DataPointer, original.Length); }
                finally { stage.UnlockRectangle(); }

                device.DrawWaterRegion(stage, wet, null);
                device.SetTarget(stage);
                device.DrawWaterRegion(scratch, wet, tone);
                device.Draw(null, hudVertices);
                Assert.Equal(++lookups, device.ColorLookupDrawCount);
                Assert.Equal(reads, device.RenderTargetReadbackCount);
                Assert.Equal(created, device.TextureCreationCount);

                int[] actual = device.ReadPixels(width, height);
                for (int i = 0; i < actual.Length; i++)
                {
                    int x = i % width, y = i / width;
                    int expected = hud.Contains(x, y) ? hudColor.ToBgra()
                        : wet.Contains(x, y) ? tone.Apply(Color.FromBgra(original[i])).ToBgra()
                        : original[i];
                    Assert.Equal(expected, actual[i]);
                }
            }
            device.SetTarget(null);
        });
    }

    [Theory]
    [InlineData("direct3d11", true)]
    [InlineData("direct3d11", false)]
    [InlineData("opengl", true)]
    [InlineData("opengl", false)]
    public void WaterRunsShareOneLookupPerBatchAndRestoreRenderState(string driver, bool lookup)
    {
        WithDevice(driver, device =>
        {
            Assert.True(device.SupportsColorLookup);
            if (!lookup)
                typeof(SdlRenderDevice).GetProperty(nameof(device.SupportsColorLookup))!.SetValue(device, false);

            const int width = 151, height = 29;
            using var source = device.CreateTexture(width, height, target: true);
            using var destination = device.CreateTexture(width, height, target: true);
            var pixels = new int[width * height];
            for (int i = 0; i < pixels.Length; i++)
                pixels[i] = new Color(i & 255, (i * 17) & 255, (i * 31) & 255, (i * 19) & 255).ToBgra();
            var data = source.LockRectangle(discard: true);
            try { Marshal.Copy(pixels, 0, data.DataPointer, pixels.Length); }
            finally { source.UnlockRectangle(); }

            var runs = new Rectangle[49 * 13];
            for (int i = 0; i < runs.Length; i++)
                runs[i] = new Rectangle(1 + 3 * (i % 49), 1 + 2 * (i / 49), 1 + i % 2, 1);
            var clear = new Color(11, 49, 71, 192);
            var tone = new SnesWaterColor(new Color(48, 184, 240));
            var tint = tone.Apply(Color.Black);
            device.SetTarget(destination);
            var texture = source.GetHandle(null, null);
            SdlRenderDevice.Check(SDL_SetTextureBlendMode(texture, SDL_BlendMode.SDL_BLENDMODE_ADD));
            SdlRenderDevice.Check(SDL_SetTextureScaleMode(texture, SDL_ScaleMode.SDL_ScaleModeLinear));
            SdlRenderDevice.Check(SDL_SetRenderDrawBlendMode(device.Renderer, SDL_BlendMode.SDL_BLENDMODE_ADD));
            long reads = device.RenderTargetReadbackCount, created = device.TextureCreationCount;
            long lookups = device.ColorLookupDrawCount;

            // Use a shorter group after the oversized one to expose stale vertices.
            foreach (int count in new[] { 127, runs.Length, 1, 0 })
            {
                device.Clear(clear);
                device.DrawWaterRegions(source, runs.AsSpan(0, count), tone);
                if (lookup) lookups += (count + 511) / 512;
                Assert.Equal(lookups, device.ColorLookupDrawCount);
                Assert.Equal(reads, device.RenderTargetReadbackCount);
                Assert.Equal(created, device.TextureCreationCount);
                SdlRenderDevice.Check(SDL_GetTextureBlendMode(texture, out var blend));
                SdlRenderDevice.Check(SDL_GetTextureScaleMode(texture, out var scale));
                SdlRenderDevice.Check(SDL_GetRenderDrawBlendMode(device.Renderer, out var drawBlend));
                Assert.Equal(SDL_BlendMode.SDL_BLENDMODE_ADD, blend);
                Assert.Equal(SDL_ScaleMode.SDL_ScaleModeLinear, scale);
                Assert.Equal(SDL_BlendMode.SDL_BLENDMODE_ADD, drawBlend);

                var covered = new bool[pixels.Length];
                foreach (var run in runs.AsSpan(0, count))
                    for (int x = run.Left; x < run.Right; x++)
                        covered[run.Top * width + x] = true;

                int[] actual = device.ReadPixels(width, height);
                for (int i = 0; i < actual.Length; i++)
                {
                    if (!covered[i])
                    {
                        Assert.Equal(clear.ToBgra(), actual[i]);
                        continue;
                    }
                    var world = Color.FromBgra(pixels[i]);
                    if (lookup) Assert.Equal(tone.Apply(world).ToBgra(), actual[i]);
                    else
                    {
                        // Conventional blending rounds differently between GPU drivers.
                        var color = Color.FromBgra(actual[i]);
                        Assert.Equal(world.A, color.A);
                        CheckTint(world.R, tint.R, color.R);
                        CheckTint(world.G, tint.G, color.G);
                        CheckTint(world.B, tint.B, color.B);
                    }
                }
            }
            device.SetTarget(null);
        });

        static void CheckTint(int world, int tint, int actual)
        {
            int expected = (world * 127 + 2 * tint * 128 + 127) / 255;
            Assert.InRange(actual, expected - 1, expected + 1);
        }
    }
}
